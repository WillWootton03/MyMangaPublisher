using System;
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

    // One floor. Grid x,y correspond to world X,Z. Walls live on edges, outside occupancy.
    public sealed class TileGrid
    {
        readonly PlacedItem[,] occupied;
        public decimal AssetCost { get; private set; }
        public int Width => occupied.GetLength(0);
        public int Depth => occupied.GetLength(1);

        public TileGrid(int width, int depth)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (depth <= 0) throw new ArgumentOutOfRangeException(nameof(depth));
            occupied = new PlacedItem[width, depth];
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

        // A desk moving with its chair may reuse any part of their original 2×2.
        public bool IsFree(RectInt area, PlacedItem moving = null)
        {
            if (!Contains(area)) return false;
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
                    return new PlacementPlan(available && IsFree(layout.ChairRow, moving), layout.Footprint, desk);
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
            item = null;
            var plan = Plan(kind, placement);
            if (!plan.Valid) return false;
            item = new PlacedItem(kind, assetId, price, placement);
            Put(item, placement, plan.TargetDesk);
            AssetCost += price;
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
            AssetCost -= item.PurchasePrice;
            return true;
        }

        bool Owns(PlacedItem item) => item != null && ItemAt(item.Placement.Area.position) == item;

        void Fill(RectInt area, PlacedItem item)
        {
            foreach (var cell in area.allPositionsWithin)
                occupied[cell.x, cell.y] = item;
        }
    }
}
