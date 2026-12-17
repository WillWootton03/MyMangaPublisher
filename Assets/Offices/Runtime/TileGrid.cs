using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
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

        // A move can reuse the item's own tiles. Keep the old footprint until the whole new one fits.
        public bool IsFree(RectInt area, PlacedItem moving = null)
        {
            if (!Contains(area)) return false;
            foreach (var cell in area.allPositionsWithin)
            {
                var occupant = occupied[cell.x, cell.y];
                if (occupant != null && occupant != moving) return false;
            }
            return true;
        }

        public bool TryPlace(string assetId, decimal price, FloorPlacement placement, out PlacedItem item)
        {
            item = null;
            if (!IsFree(placement.Area)) return false;
            item = new PlacedItem(assetId, price, placement);
            Fill(placement.Area, item);
            AssetCost += price;
            return true;
        }

        public bool TryMove(PlacedItem item, FloorPlacement target)
        {
            if (!Owns(item) || item.Placement.Size != target.Size || !IsFree(target.Area, item))
                return false;

            Fill(item.Placement.Area, null);
            item.Placement = target;
            Fill(target.Area, item);
            return true;
        }

        public bool TryRemove(PlacedItem item)
        {
            if (!Owns(item)) return false;
            Fill(item.Placement.Area, null);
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
