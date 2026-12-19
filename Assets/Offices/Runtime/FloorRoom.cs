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
        public int DoorCount { get; private set; }

        // Only the first three windows contribute to this room's mood.
        public int WindowCount { get; private set; }

        internal void RefreshOpeningCounts(TileGrid grid)
        {
            // Both faces of a freestanding partition can belong to this room.
            HashSet<(Vector2Int, bool)> found = null;
            WindowCount = 0;
            if (grid.DoorCount > 0 || grid.WindowCount > 0)
            {
                foreach (var face in WallFaces)
                {
                    if (WindowCount < 3 && grid.HasWindow(face.Origin, face.Horizontal))
                        WindowCount++;
                    if (grid.HasDoor(face.Origin, face.Horizontal))
                        (found ??= new HashSet<(Vector2Int, bool)>()).Add((face.Origin, face.Horizontal));
                }
            }
            DoorCount = found?.Count ?? 0;
        }

        Dictionary<WallFace, IReadOnlyList<WallFace>> connected;
        IReadOnlyList<WallFace> enclosing;

        // One reachable floor can border several disconnected wall groups. Only
        // join faces that face this room and meet at a grid corner. TileGrid
        // discards this cache with the room whenever a wall is built or removed.
        internal IReadOnlyList<WallFace> ConnectedWalls(WallFace? hit)
        {
            if (connected == null) GroupWalls();
            return hit.HasValue ? connected[hit.Value] : enclosing;
        }

        void GroupWalls()
        {
            var joints = new Dictionary<Vector2Int, List<WallFace>>();
            void Add(Vector2Int corner, WallFace face)
            {
                if (!joints.TryGetValue(corner, out var faces))
                    joints[corner] = faces = new List<WallFace>();
                faces.Add(face);
            }
            foreach (var face in WallFaces)
            {
                Add(face.Origin, face);
                Add(face.End, face);
            }

            connected = new Dictionary<WallFace, IReadOnlyList<WallFace>>(WallFaces.Count);
            foreach (var seed in WallFaces)
            {
                if (connected.ContainsKey(seed)) continue;
                var group = new List<WallFace>();
                var view = group.AsReadOnly();
                void Visit(Vector2Int corner)
                {
                    foreach (var neighbor in joints[corner])
                        if (connected.TryAdd(neighbor, view)) group.Add(neighbor);
                }

                Visit(seed.Origin);
                for (int i = 0; i < group.Count; i++)
                {
                    var face = group[i];
                    Visit(face.Origin);
                    Visit(face.End);
                    // A wall on the leftmost extent encloses the floor. A
                    // freestanding wall inside the room cannot reach that line.
                    if (!face.Horizontal && face.Origin.x == Bounds.xMin) enclosing = view;
                }
            }
        }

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
            RefreshOpeningCounts(grid);
            Bounds = new RectInt(min, max - min + Vector2Int.one);
        }
    }
}
