using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class TileGrid
    {
        // Room designations survive a rebuild of the geometric floor regions.
        readonly Dictionary<RectInt, BuildRoom> roomPlans = new();
        // Only a non-rectangular room needs a tile mask. Freeze its footprint
        // at the moment of assignment so later wall edits never repaint it.
        readonly Dictionary<RectInt, HashSet<Vector2Int>> roomMasks = new();
        // Rebuilt with the view after each edit. Save files use the footprint itself.
        internal byte ZoneId(RectInt area) => area.width == 0 ? (byte)0 : (byte)(builtRooms.IndexOf(area) + 1);
        internal bool InPlan(RectInt area, Vector2Int tile) =>
            area.Contains(tile) && (!roomMasks.TryGetValue(area, out var mask) || mask.Contains(tile));

        // A designation edits only the painted tiles. Masks are immutable after commit,
        // so undo can keep the old references even for a group of joined rooms.
        internal sealed class RoomEdit
        {
            internal readonly List<(int index, RectInt area, HashSet<Vector2Int> mask)> Previous = new();
            internal RectInt Area;
            internal HashSet<Vector2Int> Mask;
            internal BuildRoom Type;
        }

        internal RoomEdit PlanRoom(RectInt area, BuildRoom type, FloorRoom fill = null)
        {
            if (!RoomInspection.Selectable(type) || !Contains(area)) return null;
            var cells = new HashSet<Vector2Int>();
            if (fill != null) cells.UnionWith(fill.Tiles);
            else foreach (var tile in area.allPositionsWithin) cells.Add(tile);

            var joins = new HashSet<RectInt>();
            void Join(Vector2Int next, Vector2Int edge, bool horizontal)
            {
                if (cells.Contains(next) || HasWall(edge, horizontal)) return;
                var other = BuiltRoomAt(next);
                if (roomPlans.TryGetValue(other, out var match) && match == type) joins.Add(other);
            }
            foreach (var tile in cells)
            {
                var existing = BuiltRoomAt(tile);
                if (existing.width > 0)
                {
                    if (roomPlans[existing] != type) return null;
                    joins.Add(existing);
                }
                Join(tile + Vector2Int.left, tile, false);
                Join(tile + Vector2Int.right, tile + Vector2Int.right, false);
                Join(tile + Vector2Int.down, tile, true);
                Join(tile + Vector2Int.up, tile + Vector2Int.up, true);
            }

            if (joins.Count == 0 && (area.width < 3 || area.height < 3 || cells.Count < 9)) return null;
            var edit = new RoomEdit { Type = type };
            var lo = area.min;
            var hi = area.max;
            int previousCount = 0;
            for (int i = 0; i < builtRooms.Count; i++)
            {
                var other = builtRooms[i];
                if (!joins.Contains(other)) continue;
                roomMasks.TryGetValue(other, out var mask);
                edit.Previous.Add((i, other, mask));
                // Older saves can have nested plans. Never repaint another zone's cutout.
                foreach (var cell in other.allPositionsWithin)
                {
                    if (!BuiltRoomAt(cell).Equals(other)) continue;
                    cells.Add(cell);
                    previousCount++;
                    lo = Vector2Int.Min(lo, cell);
                    hi = Vector2Int.Max(hi, cell + Vector2Int.one);
                }
            }
            if (joins.Count == 1 && previousCount == cells.Count) return null;
            edit.Area = new RectInt(lo, hi - lo);
            // Layout saves use the bounding rectangle as the key for a footprint.
            if (roomPlans.ContainsKey(edit.Area) && !joins.Contains(edit.Area)) return null;
            if (cells.Count != edit.Area.width * edit.Area.height) edit.Mask = cells;
            return edit;
        }

        bool ApplyRoom(RoomEdit edit)
        {
            if (edit == null) return false;
            void Remove(int index)
            {
                var area = builtRooms[index];
                roomPlans.Remove(area);
                roomMasks.Remove(area);
                builtRooms.RemoveAt(index);
            }
            void Add(int index, RectInt area, HashSet<Vector2Int> mask)
            {
                builtRooms.Insert(index, area);
                roomPlans.Add(area, edit.Type);
                if (mask != null) roomMasks.Add(area, mask);
            }
            void Apply()
            {
                for (int i = edit.Previous.Count - 1; i >= 0; i--) Remove(edit.Previous[i].index);
                Add(builtRooms.Count, edit.Area, edit.Mask);
                WallsChanged?.Invoke();
            }
            void Undo()
            {
                Remove(builtRooms.Count - 1);
                foreach (var old in edit.Previous) Add(old.index, old.area, old.mask);
                WallsChanged?.Invoke();
            }
            Apply();
            History?.Record(Undo, Apply);
            StructurePlaced?.Invoke(BuildTool.Room);
            return true;
        }

        internal bool TryFillRoom(Vector2Int tile, BuildRoom type)
        {
            var region = RoomAt(tile);
            return region != null && ApplyRoom(PlanRoom(region.Bounds, type, region));
        }

        public bool TryDesignateRoom(RectInt area, BuildRoom type, bool erase = false)
        {
            if (!erase) return ApplyRoom(PlanRoom(area, type));
            if (!roomPlans.ContainsKey(area)) return false;
            CommitWalls(new List<WallRun>(), 0, true, area);
            return true;
        }

        internal bool RemoveRoomAt(Vector2Int cell) =>
            TryDesignateRoom(BuiltRoomAt(cell), BuildRoom.All, true);

        public BuildRoom RoomTypeAt(Vector2Int tile) =>
            roomPlans.TryGetValue(BuiltRoomAt(tile), out var plan) ? plan : BuildRoom.All;

        public Vector2Int? Entrance { get; private set; }
        internal bool IsEntrance(WallFace face) => face.Horizontal && Entrance == face.Origin;

        internal bool InstallStarterOffice(RectInt area, WallFace? threshold = null)
        {
            if (Entrance.HasValue || builtRooms.Count != 0 || History != null) return false;
            var edits = new List<WallRun>();
            int count = RoomChanges(area, false, edits, out var block);
            if (block != WallBlock.None) return false;
            CommitWalls(edits, count, false, area, BuildRoom.Office);
            var entrance = threshold ?? new WallFace(new Vector2Int((Width - 1) / 2, 0), true, true);
            Entrance = entrance.Origin;
            CommitDoor(null, new DoorPlacement(entrance, false, purchasePrice: 0));
            CommitDoor(null, new DoorPlacement(new WallFace(area.min + Vector2Int.right * ((area.width - 1) / 2), true, true), false, purchasePrice: 0));
            return true;
        }

        internal Func<string, BuildCatalogue.Entry> FindCard;
        internal bool FitsRoom(Vector2Int tile, string assetId)
        {
            if (FindCard == null || assetId == null) return true;
            var card = FindCard(assetId);
            var type = RoomTypeAt(tile);
            return card == null || card.Matches(type, BuildCategory.All) ||
                (type is BuildRoom.Office or BuildRoom.Research && RoomInspection.Extra(card.propKind,card));
        }

        internal Func<string,int> EquipmentLevel;
        internal Dictionary<RectInt,RoomInspection> InspectRooms(IEnumerable<PlacedItem> items, OfficeRoutes routes = null)
        {
            // Reachability belongs to the marked tiles. Neighbouring zones
            // can share the same open floor without sharing their equipment.
            var result = new Dictionary<RectInt,RoomInspection>();
            foreach (var area in builtRooms)
                result.Add(area,new RoomInspection(roomPlans[area]));
            foreach (var item in items)
            {
                Vector2Int tile = item is WallItem wall ? wall.Face.AdjacentTile : item.Placement.Area.min;
                if (result.TryGetValue(BuiltRoomAt(tile),out var info))
                    info.Include(item,this);
            }
            foreach (var window in Windows)
                if (result.TryGetValue(BuiltRoomAt(window.AdjacentTile), out var zone))
                    zone.Windows = Math.Min(3, zone.Windows + 1);

            routes ??= new OfficeRoutes(this);
            foreach (var area in builtRooms)
            {
                var info = result[area];
                bool accessible = false;
                foreach (var tile in area.allPositionsWithin)
                {
                    if (!BuiltRoomAt(tile).Equals(area)) continue;
                    accessible |= routes.CanReach(tile);
                    info.Tiles++;
                }
                if (info.Tiles != area.width * area.height)
                    info.TraceOutline(this, area);
                info.Finish(accessible);
            }
            return result;
        }
    }

    // Check the room's actual contents. A loose chair or an unattached computer
    // cannot satisfy the workstation requirement.
    internal sealed class RoomInspection
    {
        public readonly BuildRoom Type;
        public readonly string Name, Caption;
        public bool Ready { get; private set; }
        public string Summary { get; private set; }
        readonly Dictionary<string, int> furnished = new();
        public IReadOnlyList<string> Required => Requirements[Index(Type)];
        public int Count(string item) => furnished.TryGetValue(item, out int n) ? n : 0;
        void Add(string item) => furnished[item] = Count(item) + 1;
        public int Items { get; private set; }
        public int Tiles, Windows;
        public List<WallRun> Outline { get; private set; }

        // Trace cutouts once per inspection, outside of the repaint loop.
        internal void TraceOutline(TileGrid grid, RectInt area)
        {
            Outline = new List<WallRun>();
            foreach (var cell in area.allPositionsWithin)
            {
                if (!grid.BuiltRoomAt(cell).Equals(area)) continue;
                var tile = new RectInt(cell, Vector2Int.one);
                if (!grid.BuiltRoomAt(cell + Vector2Int.down).Equals(area)) Outline.Add(WallRun.Side(tile, 0));
                if (!grid.BuiltRoomAt(cell + Vector2Int.up).Equals(area)) Outline.Add(WallRun.Side(tile, 1));
                if (!grid.BuiltRoomAt(cell + Vector2Int.left).Equals(area)) Outline.Add(WallRun.Side(tile, 2));
                if (!grid.BuiltRoomAt(cell + Vector2Int.right).Equals(area)) Outline.Add(WallRun.Side(tile, 3));
            }
        }

        public int WorkstationPoints { get; private set; }
        public int SupplementalPoints { get; private set; }
        public int Workstations { get; private set; }
        public int Bookshelves { get; private set; }
        public IReadOnlyList<string> Missing { get; private set; }
        public bool Accessible { get; private set; }
        public bool Workroom => Type is BuildRoom.Office or BuildRoom.Research;
        public bool MoodReady => Ready && furnished.ContainsKey("water cooler") && furnished.ContainsKey("trash can");
        public float ResearchFactor => Type==BuildRoom.Research && Ready
            ? 1f+.05f*(Math.Min(2,Bookshelves)+(Workstations>=2 ? 1 : 0)) : 1f;
        public static bool Selectable(BuildRoom type) =>
            type is BuildRoom.Office or BuildRoom.Research or BuildRoom.Kitchen or BuildRoom.Bathroom;

        public float StationMood(int tier) => Math.Min(60f,WorkstationPoints*4f/Math.Max(1,tier));
        public float ExtraMood(int tier) => Math.Min(40f,SupplementalPoints*4f/Math.Max(1,tier));
        public float SharedMood(int tier) => MoodReady && Workroom ? StationMood(tier)+ExtraMood(tier) : 0f;

        internal static bool Extra(FurnitureKind kind, BuildCatalogue.Entry entry) =>
            kind is FurnitureKind.FloorPlant or FurnitureKind.WaterCooler or FurnitureKind.Bookshelf or
                FurnitureKind.MangaRack or FurnitureKind.Sofa or FurnitureKind.SurfaceItem ||
            entry?.label=="Copier / printer" || entry?.category is BuildCategory.Plants or BuildCategory.WallArt;

        static readonly string[] Station = { "desk", "computer", "chair" };
        static readonly string[][] Requirements =
        {
            Array.Empty<string>(), Station, Station, new[] { "meeting table" },
            new[] { "sofa", "TV or arcade machine" }, new[] { "fridge", "microwave" },
            new[] { "dining table with chairs" }, new[] { "toilet", "shower", "sink" },
            new[] { "bookshelf", "reading chair" }, new[] { "reception desk" }
        };

        static int Index(BuildRoom type)
        {
            int index = 0;
            for (int mask = (int)type; mask != 0; mask >>= 1) index++;
            return index;
        }

        public RoomInspection(BuildRoom type)
        {
            Type = type;
            Name = BuildFilter.Rooms[Index(type)];
            Caption = type == BuildRoom.Research ? "Research" : Name;
        }

        internal static bool CompleteDesk(PlacedItem item) =>
            item.Kind == FurnitureKind.Desk && item.ConnectedChair != null && item.ConnectedComputer != null;

        internal static bool SameZone(PlacedItem desk, PlacedItem attachment) =>
            attachment != null && desk.Owner.BuiltRoomAt(desk.Placement.Area.min)
                .Equals(desk.Owner.BuiltRoomAt(attachment.Placement.Area.min));

        internal static bool CompleteInZone(PlacedItem desk) =>
            CompleteDesk(desk) && SameZone(desk, desk.ConnectedChair) && SameZone(desk, desk.ConnectedComputer);

        internal void Include(PlacedItem item, TileGrid grid)
        {
            Items++;
            var entry=item.AssetId==null ? null : grid.FindCard?.Invoke(item.AssetId);
            int Level(PlacedItem part) => part.AssetId==null ? 1 : Math.Clamp(grid.EquipmentLevel?.Invoke(part.AssetId) ?? 1,1,5);
            if (item.Kind == FurnitureKind.Desk)
            {
                Add("desk");
                bool computer = SameZone(item, item.ConnectedComputer);
                bool chair = SameZone(item, item.ConnectedChair);
                if (computer) Add("computer");
                if (chair) Add("chair");
                if (computer && chair)
                {
                    Workstations++;
                    WorkstationPoints += 5 * Math.Min(Level(item), Math.Min(Level(item.ConnectedComputer), Level(item.ConnectedChair)));
                }
            }
            else if (Extra(item.Kind,entry)) SupplementalPoints+=5*Level(item);
            if (item.Kind==FurnitureKind.WaterCooler) Add("water cooler");
            if (item.Kind==FurnitureKind.Bin) Add("trash can");
            if (item.Kind==FurnitureKind.Bookshelf && entry?.label=="Reference shelf") Bookshelves++;
            if (entry?.tool == BuildTool.MeetingTable) Add("meeting table");
            if (entry?.label == "Microwave") Add("microwave");
            if (entry?.label == "Arcade machine") Add("TV or arcade machine");
            switch (item.Kind)
            {
                case FurnitureKind.Sofa: Add("sofa"); break;
                case FurnitureKind.Television: Add("TV or arcade machine"); break;
                case FurnitureKind.Fridge: Add("fridge"); break;
                case FurnitureKind.DiningTable when item.HasChairs: Add("dining table with chairs"); break;
                case FurnitureKind.Toilet: Add("toilet"); break;
                case FurnitureKind.Shower: Add("shower"); break;
                case FurnitureKind.BathroomSink: Add("sink"); break;
                case FurnitureKind.Bookshelf: Add("bookshelf"); break;
                case FurnitureKind.ReadingChair: Add("reading chair"); break;
                case FurnitureKind.ReceptionDesk: Add("reception desk"); break;
            }
        }

        internal void Finish(bool accessible)
        {
            Accessible = accessible;
            var missing = new List<string>();
            if (Tiles < 9) missing.Add("3 × 3 space");
            if (!accessible) missing.Add("Accessibility");
            foreach (var requirement in Requirements[Index(Type)])
                if (!furnished.ContainsKey(requirement))
                    missing.Add(char.ToUpperInvariant(requirement[0]) + requirement.Substring(1));
            // A computer on one desk and a chair on another cannot seat an employee.
            if (Workroom && Workstations == 0 && furnished.ContainsKey("computer") && furnished.ContainsKey("chair"))
                missing.Add("Chair at computer desk");
            Missing = missing;
            Ready = missing.Count == 0;
            Summary = Name + (Ready ? "   ·   Ready" : "   ·   Required    " + string.Join(", ", missing));
        }
    }

}
