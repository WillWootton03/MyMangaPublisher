using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public enum WallMode { All, Exterior, Down }

    // Every wall on the same grid line has the same visible height. Use this
    // for both the mesh groups and the paint ray so hidden walls never pick.
    public readonly struct WallVisibility
    {
        internal enum Section { Interior, West, East, South, North }
        internal const int SectionCount = 5;
        public const float Lowered = .23f;
        // Only the centre 10% of a side keeps both adjacent walls visible.
        const int CornerPercent = 45;

        public WallMode Mode { get; }
        readonly Section hiddenX, hiddenZ;

        // Offset is measured from the plot centre in floor coordinates. The
        // centre-to-camera ray hits a side at a normalized coordinate of +/-1.
        public WallVisibility(WallMode mode, Vector2 cameraOffset, int width, int depth, bool showCloseWalls = false)
        {
            Mode = mode;
            hiddenX = hiddenZ = Section.Interior;
            if (mode == WallMode.Down || showCloseWalls) return;
            float x = 2f * Mathf.Abs(cameraOffset.x) / width;
            float z = 2f * Mathf.Abs(cameraOffset.y) / depth;
            float farthest = Mathf.Max(x, z);
            if (farthest < 1f) return; // Directly above the plot.
            // Each half of the side spans 50%. Compare in percent units to
            // include the exact cutoff without rounding a fractional threshold.
            float cutaway = farthest * CornerPercent;
            if ((farthest - x) * 50f <= cutaway)
                hiddenX = cameraOffset.x < 0 ? Section.West : Section.East;
            if ((farthest - z) * 50f <= cutaway)
                hiddenZ = cameraOffset.y < 0 ? Section.South : Section.North;
        }

        // Door and window placement can use the space above low walls. Keep the camera's
        // exterior cutaways so an invisible front wall never blocks the cursor.
        // Window aiming should also pass over lowered interior partitions.
        public WallVisibility ForOpeningPlacement(bool perimeterOnly = false) =>
            new WallVisibility(perimeterOnly && Mode != WallMode.All ? WallMode.Exterior : WallMode.All,
                hiddenX, hiddenZ);

        WallVisibility(WallMode mode, Section hiddenX, Section hiddenZ)
        {
            Mode = mode;
            this.hiddenX = hiddenX;
            this.hiddenZ = hiddenZ;
        }

        internal static Section Group(bool horizontal, int line, int width, int depth)
        {
            if (horizontal)
                return line == 0 ? Section.South : line == depth ? Section.North : Section.Interior;
            return line == 0 ? Section.West : line == width ? Section.East : Section.Interior;
        }

        internal float Height(Section group)
        {
            if (Mode == WallMode.Down) return Lowered;
            if (group == Section.Interior) return Mode == WallMode.Exterior ? Lowered : WallView.Height;
            return group == hiddenX || group == hiddenZ ? 0 : WallView.Height;
        }

        public float HeightAt(bool horizontal, int line, int width, int depth) =>
            Height(Group(horizontal, line, width, depth));

        internal bool Matches(WallVisibility other) =>
            Mode == other.Mode && hiddenX == other.hiddenX && hiddenZ == other.hiddenZ;
    }
}
