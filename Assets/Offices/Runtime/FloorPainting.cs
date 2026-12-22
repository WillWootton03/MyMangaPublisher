using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Pattern 0 inherits the base floor. Other patterns use the palette's
    // one-based IDs. Color 0 keeps the imported finish in its original colors.
    public readonly struct FloorFinish
    {
        public byte Pattern { get; }
        public byte Color { get; }

        internal bool Matches(FloorFinish other) => Pattern == other.Pattern && Color == other.Color;

        public FloorFinish(byte pattern, byte color)
        {
            Pattern = pattern;
            Color = pattern == 0 ? (byte)0 : color;
        }
    }

    // Flooring is independent of tile occupancy. Previewing a brush does not
    // touch any committed finishes, including when the pointer leaves the board.
    public sealed class FloorPainting
    {
        readonly TileGrid grid;
        readonly FloorFinish[,] cells;
        internal event System.Action<RectInt> Changed;
        bool roomStroke;
        Vector2Int? anchor;
        public bool Drawing => anchor.HasValue;
        // Preview is the bounding rectangle. A room's exact shape can have holes.
        public RectInt Preview { get; private set; }
        public FloorRoom PreviewRoom { get; private set; }
        public FloorFinish Brush { get; private set; }
        public FloorFinish At(int x, int z) => cells[x, z];

        internal void Restore(int x, int z, FloorFinish finish) => cells[x, z] = finish;

        internal FloorPainting(TileGrid grid)
        {
            this.grid = grid;
            cells = new FloorFinish[grid.Width, grid.Depth];
        }

        public void PointAt(Vector2Int? tile, FloorFinish finish, bool down, bool wholeRoom = false)
        {
            if (!Drawing)
            {
                Brush = finish;
                roomStroke = wholeRoom;
            }
            PreviewRoom = null;
            if (!tile.HasValue || tile.Value.x < 0 || tile.Value.y < 0 ||
                tile.Value.x >= cells.GetLength(0) || tile.Value.y >= cells.GetLength(1))
            {
                Preview = default;
                return;
            }
            var end = tile.Value;
            if (down) anchor = end;
            var start = anchor ?? end;
            if (roomStroke)
            {
                // A click stays anchored to one room even if Shift is released first.
                PreviewRoom = grid.RoomAt(start);
                Preview = PreviewRoom.Bounds;
                return;
            }
            var min = Vector2Int.Min(start, end);
            Preview = new RectInt(min, Vector2Int.Max(start, end) - min + Vector2Int.one);
        }

        public bool Release()
        {
            bool apply = Drawing && Preview.width > 0;
            if (apply) CommitStroke();
            Cancel();
            return apply;
        }

        void CommitStroke()
        {
            var area = Preview;
            var finish = Brush;
            var changed = new List<(Vector2Int tile, FloorFinish before)>();
            void Include(Vector2Int tile)
            {
                if (grid.IsStairOpening(tile)) return;
                var before = At(tile.x, tile.y);
                if (!before.Matches(finish)) changed.Add((tile, before));
            }

            // Room bounds may contain holes. Save only cells touched by the stroke.
            if (PreviewRoom != null)
                foreach (var tile in PreviewRoom.Tiles) Include(tile);
            else
                foreach (var tile in area.allPositionsWithin) Include(tile);
            if (changed.Count == 0) return;

            void Apply(bool restore)
            {
                foreach (var (tile, before) in changed)
                    cells[tile.x, tile.y] = restore ? before : finish;
                Changed?.Invoke(area);
            }
            Apply(false);
            grid.History?.Record(() => Apply(true), () => Apply(false));
        }

        public void Cancel()
        {
            anchor = null;
            PreviewRoom = null;
            Preview = default;
        }
    }
}
