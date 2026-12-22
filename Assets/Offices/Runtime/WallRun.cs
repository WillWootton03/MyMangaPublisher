using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Integer endpoints are grid corners, including the far edge at (Width, Depth).
    public readonly struct WallRun
    {
        public Vector2Int Start { get; }
        public Vector2Int End { get; }
        public bool Horizontal => Start.y == End.y;
        public int Length => Horizontal ? End.x - Start.x : End.y - Start.y;

        public WallRun(Vector2Int a, Vector2Int b)
        {
            Start = Vector2Int.Min(a, b);
            End = Vector2Int.Max(a, b);
        }

        public bool Fits(int width, int depth) =>
            Start.x >= 0 && Start.y >= 0 && End.x <= width && End.y <= depth &&
            (Horizontal || Start.x == End.x) && Start != End;

        public bool IsExterior(int width, int depth) => Horizontal
            ? Start.y == 0 || Start.y == depth
            : Start.x == 0 || Start.x == width;

        public Vector2Int EdgeAt(int index) =>
            Start + (Horizontal ? Vector2Int.right : Vector2Int.up) * index;

        internal static WallRun Side(RectInt area, int index)
        {
            var right = new Vector2Int(area.xMax, area.yMin);
            var top = new Vector2Int(area.xMin, area.yMax);
            return index switch
            {
                0 => new WallRun(area.min, right),
                1 => new WallRun(top, area.max),
                2 => new WallRun(area.min, top),
                _ => new WallRun(right, area.max)
            };
        }

        // A straight stroke keeps the existing edge snapping. A diagonal
        // includes both touched tiles, with the same tolerance near corners.
        internal static RectInt Rectangle(Vector2 a, Vector2 b)
        {
            var delta = b - a;
            if (Mathf.Abs(delta.x) < .5f || Mathf.Abs(delta.y) < .5f) return default;
            var inset = Vector2.one * .24f;
            var min = Vector2Int.FloorToInt(Vector2.Min(a, b) + inset);
            var max = Vector2Int.CeilToInt(Vector2.Max(a, b) - inset);
            if (min.x >= max.x || min.y >= max.y) return default;
            // A stroke inside one row or column still means a single run.
            if (Mathf.FloorToInt(a.x) == Mathf.FloorToInt(b.x) ||
                Mathf.FloorToInt(a.y) == Mathf.FloorToInt(b.y)) return default;
            return new RectInt(min, max - min);
        }

        // A click chooses the nearest unit edge. A drag follows its dominant axis.
        // Near an intersection snap to the corner, otherwise include the touched edge.
        public static WallRun Snap(Vector2 anchor, Vector2 pointer)
        {
            var delta = pointer - anchor;
            float dx = Mathf.Abs(delta.x), dz = Mathf.Abs(delta.y);
            bool click = Mathf.Max(dx, dz) < .35f;
            bool alongX = click
                ? Mathf.Abs(anchor.y - Mathf.Round(anchor.y)) <= Mathf.Abs(anchor.x - Mathf.Round(anchor.x))
                : dx >= dz;
            int line = Mathf.RoundToInt(alongX ? anchor.y : anchor.x);
            float a = alongX ? anchor.x : anchor.y;
            float b = alongX ? pointer.x : pointer.y;
            int first = Mathf.FloorToInt(Mathf.Min(a, b) + .24f);
            int last = Mathf.CeilToInt(Mathf.Max(a, b) - .24f);
            if (click || last <= first)
            {
                first = Mathf.FloorToInt(a);
                last = first + 1;
            }
            return alongX
                ? new WallRun(new Vector2Int(first, line), new Vector2Int(last, line))
                : new WallRun(new Vector2Int(line, first), new Vector2Int(line, last));
        }
    }
}
