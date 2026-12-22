using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class TileGrid
    {
        // Room identity and paid price survive a rebuild of the geometric floor regions.
        readonly Dictionary<RectInt, (BuildRoom type, decimal cost)> roomPlans = new();
        public BuildRoom RoomTypeAt(Vector2Int tile) =>
            roomPlans.TryGetValue(BuiltRoomAt(tile), out var plan) ? plan.type : BuildRoom.All;

        public Vector2Int? Entrance { get; private set; }
        internal bool IsEntrance(WallFace face) => face.Horizontal && Entrance == face.Origin;

        internal bool InstallStarterOffice(RectInt area, WallFace? threshold = null)
        {
            if (Entrance.HasValue || builtRooms.Count != 0 || History != null) return false;
            var edits = new List<WallRun>();
            int count = RoomChanges(area, false, edits, out var block);
            if (block != WallBlock.None) return false;
            CommitWalls(edits, count, false, area, BuildRoom.Office, furnishedAtStart: true);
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
            return card == null || card.Matches(RoomTypeAt(tile), BuildCategory.All);
        }

        internal Dictionary<FloorRoom,RoomInspection> InspectRooms(IEnumerable<PlacedItem> items)
        {
            var result = new Dictionary<FloorRoom,RoomInspection>();
            foreach (var area in builtRooms)
            {
                foreach (var tile in area.allPositionsWithin)
                {
                    var room = RoomAt(tile);
                    if (result.ContainsKey(room)) continue;
                    var type = RoomTypeAt(tile);
                    if (type != BuildRoom.All) result.Add(room, new RoomInspection(type));
                }
            }
            foreach (var item in items)
            {
                var room = RoomAt(item.Placement.Area.min);
                if (room != null && result.TryGetValue(room, out var inspection))
                    inspection.Include(item, FindCard?.Invoke(item.AssetId));
            }
            var reachable = ReachableRooms();
            foreach (var pair in result)
                pair.Value.Finish(pair.Key, !Entrance.HasValue || reachable.Contains(pair.Key));
            return result;
        }

        // Flood the walkable tiles once for the entire floor, crossing walls only at doors.
        // No pathfinding is needed during simulation steps or between layout changes.
        internal HashSet<FloorRoom> ReachableRooms()
        {
            var result = new HashSet<FloorRoom>();
            if (!Entrance.HasValue) return result;
            var visited = new bool[Width,Depth];
            var queue = new Queue<Vector2Int>();
            void Visit(Vector2Int tile, Vector2Int edge, bool horizontal)
            {
                if (tile.x < 0 || tile.x >= Width || tile.y < 0 || tile.y >= Depth || visited[tile.x,tile.y]) return;
                if (HasWall(edge,horizontal) && !HasDoor(edge,horizontal) || !Walkable(tile)) return;
                visited[tile.x,tile.y] = true;
                queue.Enqueue(tile);
            }
            var edge = Entrance.Value;
            Visit(edge.y == Depth ? edge - Vector2Int.up : edge, edge, true);
            while (queue.Count > 0)
            {
                var tile = queue.Dequeue();
                result.Add(RoomAt(tile));
                Visit(tile + Vector2Int.right, tile + Vector2Int.right, false);
                Visit(tile + Vector2Int.left, tile, false);
                Visit(tile + Vector2Int.up, tile + Vector2Int.up, true);
                Visit(tile + Vector2Int.down, tile, true);
            }
            return result;
        }
    }

    // Check the room's actual contents. A loose chair or an unattached computer
    // cannot satisfy the workstation requirement.
    internal sealed class RoomInspection
    {
        public readonly BuildRoom Type;
        public readonly string Name;
        public bool Ready { get; private set; }
        public string Summary { get; private set; }
        readonly HashSet<string> furnished = new();

        static readonly string[] Station = { "workstation" };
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

        public static string Instructions(BuildRoom type)
        {
            var index = Index(type);
            return BuildFilter.Rooms[index] + "   ·   3 × 3 minimum   ·   Door   ·   " +
                (Requirements[index] == Station ? "Desk with chair and computer" : string.Join(" + ", Requirements[index]));
        }

        public RoomInspection(BuildRoom type)
        {
            Type = type;
            Name = BuildFilter.Rooms[Index(type)];
        }

        internal static bool CompleteDesk(PlacedItem item) =>
            item.Kind == FurnitureKind.Desk && item.ConnectedChair != null && item.ConnectedComputer != null;

        internal void Include(PlacedItem item, BuildCatalogue.Entry entry)
        {
            if (CompleteDesk(item)) furnished.Add("workstation");
            if (entry?.tool == BuildTool.MeetingTable) furnished.Add("meeting table");
            if (entry?.label == "Microwave") furnished.Add("microwave");
            if (entry?.label == "Arcade machine") furnished.Add("TV or arcade machine");
            switch (item.Kind)
            {
                case FurnitureKind.Sofa: furnished.Add("sofa"); break;
                case FurnitureKind.Television: furnished.Add("TV or arcade machine"); break;
                case FurnitureKind.Fridge: furnished.Add("fridge"); break;
                case FurnitureKind.DiningTable when item.HasChairs: furnished.Add("dining table with chairs"); break;
                case FurnitureKind.Toilet: furnished.Add("toilet"); break;
                case FurnitureKind.Shower: furnished.Add("shower"); break;
                case FurnitureKind.BathroomSink: furnished.Add("sink"); break;
                case FurnitureKind.Bookshelf: furnished.Add("bookshelf"); break;
                case FurnitureKind.ReadingChair: furnished.Add("reading chair"); break;
                case FurnitureKind.ReceptionDesk: furnished.Add("reception desk"); break;
            }
        }

        internal void Finish(FloorRoom room, bool accessible)
        {
            var missing = new List<string>();
            if (room.Bounds.width < 3 || room.Bounds.height < 3 || room.Tiles.Count < 9) missing.Add("3 × 3 space");
            if (room.DoorCount == 0) missing.Add("door");
            else if (!accessible) missing.Add("path to front door");
            foreach (var requirement in Requirements[Index(Type)])
                if (!furnished.Contains(requirement)) missing.Add(requirement);
            Ready = missing.Count == 0;
            Summary = Name + (Ready ? "   ·   Ready" : "   ·   Needs " + string.Join(", ", missing));
        }
    }

}
