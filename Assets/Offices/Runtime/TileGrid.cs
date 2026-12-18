using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public readonly struct PlacementPlan
    {
        public bool Valid { get; }
        public RectInt Area { get; }
        public PlacedItem TargetDesk { get; }

        internal PlacementPlan(bool valid, RectInt area, PlacedItem targetDesk = null)
        {
            Valid = valid;
            Area = area;
            TargetDesk = targetDesk;
        }
    }

    internal enum WallBlock { None, Boundary, Overlap, Crossing, Furniture }

    // One floor. Grid x,y correspond to world X,Z. Walls live on edges, outside occupancy.
    public sealed class TileGrid
    {
        readonly PlacedItem[,] occupied;
        FloorRoom[,] rooms;
        // Each shared edge is keyed once by its left or lower corner and direction.
        enum WallSource { Exterior, Individual, Room }
        readonly Dictionary<(Vector2Int origin, bool horizontal), WallSource> walls =
            new Dictionary<(Vector2Int, bool), WallSource>();
        internal IEnumerable<(Vector2Int origin, bool horizontal)> Walls => walls.Keys;
        public const decimal WallPrice = 20m;
        public int WallCount => walls.Count;
        public FloorPainting Flooring { get; }
        public WallPainting WallFinishes { get; }
        internal BuildHistory History { get; private set; }
        internal event Action<PlacedItem> ItemChanged;
        internal event Action WallsChanged;

        // Scene setup is not a player action. Start tracking on the first menu open.
        public BuildHistory StartBuildHistory() => History ??= new BuildHistory();

        public decimal AssetCost { get; private set; }
        public int Width => occupied.GetLength(0);
        public int Depth => occupied.GetLength(1);

        public TileGrid(int width, int depth)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (depth <= 0) throw new ArgumentOutOfRangeException(nameof(depth));
            occupied = new PlacedItem[width, depth];
            Flooring = new FloorPainting(this);
            WallFinishes = new WallPainting(this);
            for (int x = 0; x < width; x++)
            {
                walls.Add((new Vector2Int(x, 0), true), WallSource.Exterior);
                walls.Add((new Vector2Int(x, depth), true), WallSource.Exterior);
            }
            for (int z = 0; z < depth; z++)
            {
                walls.Add((new Vector2Int(0, z), false), WallSource.Exterior);
                walls.Add((new Vector2Int(width, z), false), WallSource.Exterior);
            }
        }

        // Resolve each region on first use. Subsequent hovers are a single lookup.
        public FloorRoom RoomAt(Vector2Int tile)
        {
            if (tile.x < 0 || tile.y < 0 || tile.x >= Width || tile.y >= Depth) return null;
            rooms ??= new FloorRoom[Width, Depth];
            return rooms[tile.x, tile.y] ?? new FloorRoom(this, tile, rooms);
        }

        public bool HasWall(Vector2Int origin, bool horizontal) => walls.ContainsKey((origin, horizontal));

        // A room can be built inside another, so the newest rectangle at a tile
        // is always the innermost one. Painting still uses the actual floor regions.
        readonly List<RectInt> builtRooms = new List<RectInt>();

        public RectInt BuiltRoomAt(Vector2Int tile)
        {
            for (int i = builtRooms.Count - 1; i >= 0; i--)
                if (builtRooms[i].Contains(tile)) return builtRooms[i];
            return default;
        }

        // An enclosing room can cover both tiles alongside an edge without
        // owning that wall. Only another perimeter should keep it in place.
        bool SharedBoundary(RectInt removed, Vector2Int edge, Vector2Int across)
        {
            foreach (var room in builtRooms)
                if (!room.Equals(removed) && room.Contains(edge) != room.Contains(edge - across))
                    return true;
            return false;
        }

        bool SplitsItem(Vector2Int edge, Vector2Int across)
        {
            var other = edge - across;
            return ItemAt(edge)?.GroupArea.Contains(other) == true ||
                   ItemAt(other)?.GroupArea.Contains(edge) == true;
        }

        // Collect only changed portions of each side. A partial shared wall can split
        // a side into several strips. No wall, finish or cost changes during planning.
        internal int RoomChanges(RectInt area, bool erase, List<WallRun> edits, out WallBlock block)
        {
            edits.Clear();
            block = WallBlock.Boundary;
            if (!Contains(area)) return 0;
            if (erase)
            {
                if (!builtRooms.Contains(area)) return 0;
            }
            else
            {
                block = WallBlock.Overlap;
                foreach (var room in builtRooms)
                {
                    if (!area.Overlaps(room)) continue;
                    // RectInt excludes its maximum corner. Sharing a side is legal.
                    if (area.Equals(room) || !room.Contains(area.min) ||
                        !room.Contains(area.max - Vector2Int.one)) return 0;
                }
                block = WallBlock.Crossing;
                if (CrossesWall(area)) return 0;
            }

            int count = 0;
            for (int s = 0; s < 4; s++)
            {
                var side = WallRun.Side(area, s);
                if (side.IsExterior(Width, Depth)) continue;
                var across = side.Horizontal ? Vector2Int.up : Vector2Int.right;
                int first = -1;
                for (int i = 0; i <= side.Length; i++)
                {
                    var edge = side.EdgeAt(i);
                    bool change = false;
                    if (i < side.Length)
                    {
                        if (erase)
                        {
                            change = walls[(edge, side.Horizontal)] == WallSource.Room &&
                                     !SharedBoundary(area, edge, across);
                        }
                        else if (!HasWall(edge, side.Horizontal))
                        {
                            if (SplitsItem(edge, across))
                            {
                                edits.Clear();
                                block = WallBlock.Furniture;
                                return 0;
                            }
                            change = true;
                        }
                    }
                    if (change)
                    {
                        if (first < 0) first = i;
                        count++;
                    }
                    else if (first >= 0)
                    {
                        edits.Add(new WallRun(side.EdgeAt(first), edge));
                        first = -1;
                    }
                }
            }
            block = count == 0 && !erase ? WallBlock.Boundary : WallBlock.None;
            return count;
        }

        public bool TryEditRoom(RectInt area, bool erase = false)
        {
            var edits = new List<WallRun>(4);
            int count = RoomChanges(area, erase, edits, out var block);
            if (block != WallBlock.None) return false;
            CommitWalls(edits, count, erase, area);
            return true;
        }

        // Preview and commit validate the same complete stroke before editing any edges.
        public int WallChanges(WallRun run, bool erase = false) => WallChanges(run, erase, out _);

        internal int WallChanges(WallRun run, bool erase, out WallBlock block)
        {
            block = WallBlock.Boundary;
            if (!run.Fits(Width, Depth) || run.IsExterior(Width, Depth)) return 0;
            int count = 0;
            var across = run.Horizontal ? Vector2Int.up : Vector2Int.right;
            for (int i = 0; i < run.Length; i++)
            {
                var edge = run.EdgeAt(i);
                // Low-level edge edits cannot break a room created by the room tool.
                if (BuiltRoomAt(edge).width > 0 || BuiltRoomAt(edge - across).width > 0)
                {
                    block = WallBlock.Overlap;
                    return 0;
                }
                bool exists = HasWall(edge, run.Horizontal);
                if (erase)
                {
                    if (exists) count++;
                    continue;
                }

                if (exists)
                {
                    block = WallBlock.Overlap;
                    return 0;
                }

                if (SplitsItem(edge, across))
                {
                    block = WallBlock.Furniture;
                    return 0;
                }
                count++;
            }

            if (!erase)
            {
                // Corners and T joints are legal. A four-way crossing is not, even
                // when the player tries to finish the crossing with a second stroke.
                var along = run.Horizontal ? Vector2Int.right : Vector2Int.up;
                for (int i = 0; i <= run.Length; i++)
                {
                    var corner = run.EdgeAt(i);
                    if (i == 0 && !HasWall(corner - along, run.Horizontal)) continue;
                    if (i == run.Length && !HasWall(corner, run.Horizontal)) continue;
                    if (HasWall(corner - across, !run.Horizontal) && HasWall(corner, !run.Horizontal))
                    {
                        block = WallBlock.Crossing;
                        return 0;
                    }
                }
            }

            block = WallBlock.None;
            return count;
        }

        public bool TryEditWalls(WallRun run, bool erase = false)
        {
            int count = WallChanges(run, erase);
            if (count == 0) return false;
            // Erasing a line can span gaps. Undo must restore only the original edges.
            var edits = new List<WallRun>();
            if (erase && count < run.Length)
            {
                for (int i = 0; i < run.Length; i++)
                    if (HasWall(run.EdgeAt(i), run.Horizontal))
                        edits.Add(new WallRun(run.EdgeAt(i), run.EdgeAt(i + 1)));
            }
            else edits.Add(run);
            CommitWalls(edits, count, erase, null);
            return true;
        }

        void CommitWalls(List<WallRun> edits, int count, bool erase, RectInt? room)
        {
            // Preserve the original nesting order even if an outer room was
            // removed first. Revalidating a new drag around a child would fail.
            int index = room.HasValue && erase ? builtRooms.IndexOf(room.Value) : builtRooms.Count;
            var source = room.HasValue ? WallSource.Room : WallSource.Individual;
            var paint = erase && History != null ? WallFinishes.Capture(edits) : null;

            void Apply(bool remove)
            {
                if (room.HasValue)
                {
                    if (remove) builtRooms.RemoveAt(index);
                    else builtRooms.Insert(index, room.Value);
                }
                foreach (var run in edits) ApplyRun(run, remove, source);
                if (!remove && paint != null)
                    foreach (var (face, finish) in paint) WallFinishes.Set(face, finish);
                FinishWallEdit(remove ? -count : count);
            }

            Apply(erase);
            History?.Record(() => Apply(!erase), () => Apply(erase));
        }

        void ApplyRun(WallRun run, bool erase, WallSource source)
        {
            for (int i = 0; i < run.Length; i++)
            {
                var edge = (origin: run.EdgeAt(i), run.Horizontal);
                if (erase)
                {
                    walls.Remove(edge);
                    WallFinishes.Remove(edge.origin, run.Horizontal);
                }
                else walls.Add(edge, source);
            }
        }

        void FinishWallEdit(int edgeDelta)
        {
            rooms = null;
            Flooring.Cancel();
            WallFinishes.Cancel();
            AssetCost += edgeDelta * WallPrice;
            WallsChanged?.Invoke();
        }

        // The near edges are inclusive. The far edges are outside the floor.
        public bool TryGetTile(Vector2 point, out Vector2Int tile)
        {
            if (point.x >= 0 && point.x < Width && point.y >= 0 && point.y < Depth)
            {
                tile = Vector2Int.FloorToInt(point);
                return true;
            }
            tile = default;
            return false;
        }

        bool Contains(RectInt area) =>
            area.width > 0 && area.height > 0 && area.x >= 0 && area.y >= 0 &&
            area.x <= Width - area.width && area.y <= Depth - area.height;

        public PlacedItem ItemAt(Vector2Int tile) =>
            tile.x >= 0 && tile.y >= 0 && tile.x < Width && tile.y < Depth
                ? occupied[tile.x, tile.y] : null;

        // Walls on the outside of a footprint leave its tiles available.
        bool CrossesWall(RectInt area)
        {
            foreach (var cell in area.allPositionsWithin)
                if ((cell.x > area.x && HasWall(cell, false)) ||
                    (cell.y > area.y && HasWall(cell, true))) return true;
            return false;
        }

        // A desk moving with its chair may reuse any part of their original 2×2.
        public bool IsFree(RectInt area, PlacedItem moving = null)
        {
            if (!Contains(area) || CrossesWall(area)) return false;
            foreach (var cell in area.allPositionsWithin)
            {
                var occupant = occupied[cell.x, cell.y];
                if (occupant != null && occupant != moving && occupant != moving?.ConnectedChair) return false;
            }
            return true;
        }

        // Both the hover preview and the final drop use this read-only check.
        public PlacementPlan Plan(FurnitureKind kind, FloorPlacement target, PlacedItem moving = null)
        {
            if (moving != null && (!Owns(moving) || moving.Kind != kind || moving.Placement.Size != target.Size))
                return new PlacementPlan(false, target.Area);

            if (kind == FurnitureKind.Chair)
            {
                if (target.Size != Vector2Int.one) return new PlacementPlan(false, target.Area);
                // The desk itself is the only snap target. An empty neighboring tile stays independent.
                var desk = ItemAt(target.Area.position);
                if (desk?.Kind == FurnitureKind.Desk)
                {
                    var layout = new DeskLayout(desk.Placement);
                    bool available = desk.ConnectedChair == null || desk.ConnectedChair == moving;
                    bool fits = IsFree(layout.ChairRow, moving) && !CrossesWall(layout.Footprint);
                    return new PlacementPlan(available && fits, layout.Footprint, desk);
                }
            }
            if (kind == FurnitureKind.Desk && target.Size != new Vector2Int(2, 1))
                return new PlacementPlan(false, target.Area);

            var area = moving?.ConnectedChair == null ? target.Area : new DeskLayout(target).Footprint;
            return new PlacementPlan(IsFree(area, moving), area);
        }

        public bool TryPlace(string assetId, decimal price, FloorPlacement placement, out PlacedItem item,
            FurnitureKind kind = FurnitureKind.Other)
        {
            item = kind switch
            {
                FurnitureKind.Desk => new DeskItem(assetId, price, placement),
                FurnitureKind.Chair => new ChairItem(assetId, price, placement),
                _ => new PlacedItem(assetId, price, placement)
            };
            if (TryPlace(item)) return true;
            item = null;
            return false;
        }

        // Custom items can be placed directly without registering a new furniture kind.
        public bool TryPlace(PlacedItem item)
        {
            if (item == null || item.Owner != null) return false;
            var plan = Plan(item.Kind, item.Placement);
            if (!plan.Valid) return false;
            var pose = item.Placement;
            var desk = plan.TargetDesk;
            Place(item, pose, desk, null);
            History?.Record(() => Remove(item), () => Place(item, pose, desk, null));
            return true;
        }

        void Place(PlacedItem item, FloorPlacement pose, PlacedItem desk, PlacedItem chair)
        {
            item.Owner = this;
            // Undoing desk deletion reconnects the chair left on the floor.
            if (chair != null)
            {
                chair.ConnectedDesk = item;
                item.ConnectedChair = chair;
            }
            Put(item, pose, desk);
            AssetCost += item.PurchasePrice;
            ItemChanged?.Invoke(item);
        }

        public bool TryMove(PlacedItem item, FloorPlacement target)
        {
            if (item == null) return false;
            var plan = Plan(item.Kind, target, item);
            if (!plan.Valid) return false;

            var previous = item.Placement;
            var oldDesk = item.ConnectedDesk;
            var nextDesk = plan.TargetDesk;
            // Picking up and putting back an item must not discard redo history.
            if (oldDesk == nextDesk && (oldDesk != null ||
                (previous.Area.Equals(target.Area) && previous.Rotation == target.Rotation))) return true;

            Move(item, target, nextDesk);
            History?.Record(() => Move(item, previous, oldDesk), () => Move(item, target, nextDesk));
            return true;
        }

        void Move(PlacedItem item, FloorPlacement target, PlacedItem desk)
        {
            // Validate before clearing either row. Only dragging the chair breaks a link.
            Fill(item.OccupiedArea, null);
            if (item.ConnectedChair != null) Fill(item.ConnectedChair.OccupiedArea, null);
            DisconnectChair(item);
            Put(item, target, desk);
            ItemChanged?.Invoke(item);
        }

        void Put(PlacedItem item, FloorPlacement pose, PlacedItem targetDesk)
        {
            if (targetDesk != null)
            {
                item.ConnectedDesk = targetDesk;
                targetDesk.ConnectedChair = item;
                pose = new DeskLayout(targetDesk.Placement).ChairPose;
            }
            item.Placement = pose;
            Fill(item.OccupiedArea, item);
            var chair = item.ConnectedChair;
            if (chair != null)
            {
                var layout = new DeskLayout(pose);
                chair.Placement = layout.ChairPose;
                Fill(layout.ChairRow, chair);
            }
        }

        static void DisconnectChair(PlacedItem chair)
        {
            if (chair.ConnectedDesk == null) return;
            chair.ConnectedDesk.ConnectedChair = null;
            chair.ConnectedDesk = null;
        }

        public bool TryRemove(PlacedItem item)
        {
            if (!Owns(item)) return false;
            var pose = item.Placement;
            var desk = item.ConnectedDesk;
            var chair = item.ConnectedChair;
            Remove(item);
            History?.Record(() => Place(item, pose, desk, chair), () => Remove(item));
            return true;
        }

        void Remove(PlacedItem item)
        {
            Fill(item.OccupiedArea, null);
            DisconnectChair(item);
            var chair = item.ConnectedChair;
            if (chair != null)
            {
                // Removing a desk leaves its chair on one of the two reserved tiles.
                Fill(chair.OccupiedArea, null);
                DisconnectChair(chair);
                Fill(chair.OccupiedArea, chair);
            }
            item.Owner = null;
            AssetCost -= item.PurchasePrice;
            ItemChanged?.Invoke(item);
            if (chair != null) ItemChanged?.Invoke(chair);
        }

        bool Owns(PlacedItem item) => item != null && item.Owner == this;

        void Fill(RectInt area, PlacedItem item)
        {
            foreach (var cell in area.allPositionsWithin)
                occupied[cell.x, cell.y] = item;
        }
    }
}
