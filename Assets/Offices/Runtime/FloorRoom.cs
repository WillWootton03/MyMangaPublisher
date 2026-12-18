using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // A geometric room is an area reachable without crossing a wall. Room type,
    // equipment and staffing do not affect where flooring can be applied.
    public sealed class FloorRoom
    {
        public IReadOnlyList<Vector2Int> Tiles { get; }
        public RectInt Bounds { get; }

        internal FloorRoom(TileGrid grid, Vector2Int start, FloorRoom[,] rooms)
        {
            var tiles = new List<Vector2Int> { start };
            rooms[start.x, start.y] = this;
            var min = start;
            var max = start;

            // The growing tile list doubles as a flood-fill queue. Mark tiles on entry
            // so each one is visited once, even when there are several paths to it.
            void Visit(Vector2Int next, Vector2Int edge, bool horizontal)
            {
                if (next.x < 0 || next.y < 0 || next.x >= grid.Width || next.y >= grid.Depth ||
                    rooms[next.x, next.y] != null || grid.HasWall(edge, horizontal)) return;
                rooms[next.x, next.y] = this;
                tiles.Add(next);
                min = Vector2Int.Min(min, next);
                max = Vector2Int.Max(max, next);
            }

            for (int i = 0; i < tiles.Count; i++)
            {
                var tile = tiles[i];
                var right = tile + Vector2Int.right;
                var up = tile + Vector2Int.up;
                Visit(tile + Vector2Int.left, tile, false);
                Visit(right, right, false);
                Visit(tile + Vector2Int.down, tile, true);
                Visit(up, up, true);
            }
            Tiles = tiles.AsReadOnly();
            Bounds = new RectInt(min, max - min + Vector2Int.one);
        }
    }
}
