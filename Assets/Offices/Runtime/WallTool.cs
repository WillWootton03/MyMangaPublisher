using UnityEngine;

namespace MyMangaPublisher.Offices
{
    internal sealed class WallTool
    {
        readonly TileGrid grid;
        readonly WallView view;
        Vector2? anchor;
        WallRun? last;
        bool erasing;
        public bool Drawing => anchor.HasValue;
        public string Hint { get; private set; }

        public WallTool(TileGrid grid, WallView view)
        {
            this.grid = grid;
            this.view = view;
            Cancel();
        }

        public void Cancel()
        {
            anchor = null;
            ClearPreview();
        }

        void ClearPreview()
        {
            last = null;
            view.Hide();
            Hint = "Click an edge or drag a line   ·   Shift to erase   ·   Esc to exit";
        }

        // A stroke is committed in one operation, and only when released on the board.
        public bool PointAt(Vector2? point, bool down, bool up, bool shift)
        {
            if (!point.HasValue || point.Value.x < -.1f || point.Value.y < -.1f ||
                point.Value.x > grid.Width + .1f || point.Value.y > grid.Depth + .1f)
            {
                if (up) anchor = null;
                ClearPreview();
                return false;
            }
            var p = Vector2.Max(Vector2.zero, Vector2.Min(point.Value, new Vector2(grid.Width, grid.Depth)));
            if (!Drawing && erasing != shift)
            {
                erasing = shift;
                last = null;
            }
            if (down) anchor = p;
            var run = WallRun.Snap(anchor ?? p, p);
            if (up && Drawing)
            {
                Cancel();
                if (!grid.TryEditWalls(run, erasing)) return false;
                view.Rebuild(grid);
                return true;
            }

            if (last.HasValue && last.Value.Start == run.Start && last.Value.End == run.End) return false;
            last = run;
            int count = grid.WallChanges(run, erasing, out var block);
            if (block == WallBlock.Boundary)
            {
                view.Hide();
                Hint = "Exterior walls are fixed   ·   Drag inward from an intersection";
                return false;
            }
            if (count == 0 && run.Length == 1 && (erasing || block == WallBlock.Overlap))
            {
                view.Hide();
                Hint = erasing ? "No interior wall here" : "Existing wall   ·   Hold Shift and drag to erase";
                return false;
            }
            view.Show(run, count > 0, erasing);
            if (count == 0)
            {
                Hint = block switch
                {
                    WallBlock.Overlap => "Wall overlaps an existing edge   ·   Start at its end",
                    WallBlock.Crossing => "Walls cannot cross   ·   Stop at the existing wall",
                    WallBlock.Furniture => "Wall would split a furniture footprint",
                    _ => "No interior wall here"
                };
                return false;
            }
            string unit = count == 1 ? "edge" : "edges";
            Hint = erasing ? $"Erase   ·   {count} {unit}   ·   Release to remove"
                : $"Build   ·   {count} {unit}   ·   ${count * TileGrid.WallPrice:0}   ·   Shift to erase   ·   Esc to exit";
            return false;
        }
    }
}
