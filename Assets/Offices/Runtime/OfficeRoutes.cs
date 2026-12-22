using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // A single flood from the front door supplies both room readiness and the
    // shortest walk to any chair. Rebuild only when the floor layout changes.
    internal sealed class OfficeRoutes
    {
        readonly TileGrid grid;
        readonly Dictionary<Vector2Int, Vector2Int> previous = new();
        readonly List<Vector2Int> tiles = new();
        internal readonly HashSet<FloorRoom> Rooms = new();
        internal readonly Vector2Int Entry;

        internal OfficeRoutes(TileGrid grid)
        {
            this.grid = grid;
            if (!grid.Entrance.HasValue) return;
            var edge = grid.Entrance.Value;
            Entry = edge.y == grid.Depth ? edge - Vector2Int.up : edge;
            if (!grid.Walkable(Entry) || !grid.HasDoor(edge, true)) return;
            previous.Add(Entry, Entry);
            tiles.Add(Entry);
            for (int i = 0; i < tiles.Count; i++)
            {
                var tile = tiles[i];
                Rooms.Add(grid.RoomAt(tile));
                Visit(tile, Vector2Int.right);
                Visit(tile, Vector2Int.left);
                Visit(tile, Vector2Int.up);
                Visit(tile, Vector2Int.down);
            }
        }

        bool Open(Vector2Int a, Vector2Int b)
        {
            var edge = Vector2Int.Max(a, b);
            bool horizontal = a.y != b.y;
            return !grid.HasWall(edge, horizontal) || grid.HasDoor(edge, horizontal);
        }

        void Visit(Vector2Int from, Vector2Int step)
        {
            var tile = from + step;
            if (previous.ContainsKey(tile) || !grid.Walkable(tile) || !Open(from, tile)) return;
            previous.Add(tile, from);
            tiles.Add(tile);
        }

        // Enter from the side if possible, otherwise from behind. Only the last
        // step may enter the occupied chair row. Never cross another desk.
        internal bool Approach(PlacedItem chair, out Vector2Int from, out Vector2Int seat)
        {
            Vector2Int back = -chair.Placement.Forward;
            Vector2Int side = new(back.y, -back.x);
            var row = chair.OccupiedArea;
            foreach (var step in new[] { side, -side, back })
                foreach (var tile in row.allPositionsWithin)
                {
                    var approach = tile + step;
                    if (!previous.ContainsKey(approach) || !Open(approach, tile)) continue;
                    from = approach;
                    seat = tile;
                    return true;
                }
            from = seat = default;
            return false;
        }

        // Unassigned staff wait in separate free spots, away from the entry.
        internal bool WaitingSpot(int index, out Vector2Int spot, HashSet<Vector2Int> aisles = null)
        {
            foreach (var tile in tiles)
            {
                if (aisles?.Contains(tile) == true || (tile - Entry).sqrMagnitude < 4 ||
                    grid.HasDoor(tile, true) || grid.HasDoor(tile, false) ||
                    grid.HasDoor(tile + Vector2Int.up, true) || grid.HasDoor(tile + Vector2Int.right, false)) continue;
                if (index-- != 0) continue;
                spot = tile;
                return true;
            }
            spot = default;
            return false;
        }

        internal List<Vector2Int> Steps(Vector2Int end)
        {
            var path = new List<Vector2Int>();
            for (var tile = end; ; tile = previous[tile])
            {
                path.Add(tile);
                if (tile == Entry) break;
            }
            path.Reverse();
            return path;
        }
    }
}
