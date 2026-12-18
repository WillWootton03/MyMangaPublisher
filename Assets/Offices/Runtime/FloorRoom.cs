using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // A geometric room is an area reachable without crossing a wall. Room type,
    // equipment and staffing do not affect where flooring can be applied.
    public sealed class FloorRoom
    {
        public IReadOnlyList<Vector2Int> Tiles { get; }
        public IReadOnlyList<WallFace> WallFaces { get; }
        public RectInt Bounds { get; }

        internal FloorRoom(TileGrid grid, Vector2Int start, FloorRoom[,] rooms)
        {
            var faces = new List<WallFace>();
            var tiles = new List<Vector2Int> { start };
            rooms[start.x, start.y] = this;
            var min = start;
            var max = start;

            // The growing tile list doubles as a flood-fill queue. Mark tiles on entry
            // so each one is visited once, even when there are several paths to it.
            void Visit(Vector2Int next, Vector2Int edge, bool horizontal)
            {
                // Record this side even if both tiles are reachable around a partition.
                if (grid.HasWall(edge, horizontal))
                {
                    faces.Add(new WallFace(edge, horizontal, next != edge));
                    return;
                }
                if (rooms[next.x, next.y] != null) return;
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
            WallFaces = faces.AsReadOnly();
            Bounds = new RectInt(min, max - min + Vector2Int.one);
        }
    }
}
