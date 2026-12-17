using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // One floor. Grid x,y correspond to world X,Z. Walls live on edges, outside occupancy.
    public sealed class TileGrid
    {
        readonly bool[,] occupied;
        public int Width => occupied.GetLength(0);
        public int Depth => occupied.GetLength(1);

        public TileGrid(int width, int depth)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (depth <= 0) throw new ArgumentOutOfRangeException(nameof(depth));
            occupied = new bool[width, depth];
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

        public bool IsFree(RectInt area)
        {
            if (!Contains(area)) return false;
            foreach (Vector2Int cell in area.allPositionsWithin)
                if (occupied[cell.x, cell.y]) return false;
            return true;
        }

        public void Occupy(RectInt area)
        {
            if (!IsFree(area)) throw new InvalidOperationException("The entire area must be free and in bounds.");
            foreach (Vector2Int cell in area.allPositionsWithin)
                occupied[cell.x, cell.y] = true;
        }

        public void Release(RectInt area)
        {
            if (!Contains(area)) throw new ArgumentOutOfRangeException(nameof(area));
            foreach (Vector2Int cell in area.allPositionsWithin)
                occupied[cell.x, cell.y] = false;
        }
    }
}
