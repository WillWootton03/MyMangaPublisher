using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Pattern 0 is the original unpainted board. Other patterns use the palette's
    // one-based IDs. Color 0 keeps the imported finish in its original colors.
    public readonly struct FloorFinish
    {
        public byte Pattern { get; }
        public byte Color { get; }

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
        bool roomStroke;
        Vector2Int? anchor;
        public bool Drawing => anchor.HasValue;
        // Preview is the bounding rectangle. A room's exact shape can have holes.
        public RectInt Preview { get; private set; }
        public FloorRoom PreviewRoom { get; private set; }
        public FloorFinish Brush { get; private set; }
        public FloorFinish At(int x, int z) => cells[x, z];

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
            if (apply && PreviewRoom != null)
                foreach (var cell in PreviewRoom.Tiles)
                    cells[cell.x, cell.y] = Brush;
            else if (apply)
                foreach (var cell in Preview.allPositionsWithin)
                    cells[cell.x, cell.y] = Brush;
            Cancel();
            return apply;
        }

        public void Cancel()
        {
            anchor = null;
            PreviewRoom = null;
            Preview = default;
        }
    }
}
