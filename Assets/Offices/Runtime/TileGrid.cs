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
        readonly HashSet<(Vector2Int origin, bool horizontal)> walls = new HashSet<(Vector2Int, bool)>();
        internal IEnumerable<(Vector2Int origin, bool horizontal)> Walls => walls;
        public const decimal WallPrice = 20m;
        public int WallCount => walls.Count;
        public FloorPainting Flooring { get; }
        public WallPainting WallFinishes { get; }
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
                walls.Add((new Vector2Int(x, 0), true));
                walls.Add((new Vector2Int(x, depth), true));
            }
            for (int z = 0; z < depth; z++)
            {
                walls.Add((new Vector2Int(0, z), false));
                walls.Add((new Vector2Int(width, z), false));
            }
        }

        // Resolve each region on first use. Subsequent hovers are a single lookup.
        public FloorRoom RoomAt(Vector2Int tile)
        {
            if (tile.x < 0 || tile.y < 0 || tile.x >= Width || tile.y >= Depth) return null;
            rooms ??= new FloorRoom[Width, Depth];
            return rooms[tile.x, tile.y] ?? new FloorRoom(this, tile, rooms);
        }

        public bool HasWall(Vector2Int origin, bool horizontal) => walls.Contains((origin, horizontal));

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

                var other = edge - across;
                if (ItemAt(edge)?.GroupArea.Contains(other) == true ||
                    ItemAt(other)?.GroupArea.Contains(edge) == true)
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
            for (int i = 0; i < run.Length; i++)
            {
                var edge = (origin: run.EdgeAt(i), run.Horizontal);
                if (erase)
                {
                    walls.Remove(edge);
                    WallFinishes.Remove(edge.origin, run.Horizontal);
                }
                else walls.Add(edge);
            }
            rooms = null;
            Flooring.Cancel();
            WallFinishes.Cancel();
            AssetCost += (erase ? -count : count) * WallPrice;
            return true;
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
            item.Owner = this;
            Put(item, item.Placement, plan.TargetDesk);
            AssetCost += item.PurchasePrice;
            return true;
        }

        public bool TryMove(PlacedItem item, FloorPlacement target)
        {
            if (item == null) return false;
            var plan = Plan(item.Kind, target, item);
            if (!plan.Valid) return false;

            // Validate before clearing either row. Only dragging the chair breaks a link.
            Fill(item.OccupiedArea, null);
            if (item.ConnectedChair != null) Fill(item.ConnectedChair.OccupiedArea, null);
            DisconnectChair(item);
            Put(item, target, plan.TargetDesk);
            return true;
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
            return true;
        }

        bool Owns(PlacedItem item) => item != null && item.Owner == this;

        void Fill(RectInt area, PlacedItem item)
        {
            foreach (var cell in area.allPositionsWithin)
                occupied[cell.x, cell.y] = item;
        }
    }
}
