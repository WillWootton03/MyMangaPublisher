using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    internal sealed class WallTool
    {
        readonly TileGrid grid;
        readonly WallView view;
        readonly List<WallRun> edits = new List<WallRun>(4);
        Vector2Int? anchor;
        Vector2? corner;
        RectInt rectangle;
        bool erasing, filling, lastErase;
        public bool Manual { get; set; }
        public bool RemoveMode { get; set; }
        public BuildRoom Type { get; set; } = BuildRoom.Office;
        public bool Drawing => anchor.HasValue || corner.HasValue;
        public RectInt Preview { get; private set; }
        public FloorRoom FillPreview { get; private set; }
        public bool Blocked { get; private set; }
        public bool Removing => erasing && Preview.width > 0 && !Blocked;
        public string Hint { get; private set; }

        const string RoomHint = "Drag to designate   ·   Shift-click to fill   ·   Ctrl-click to unmark";
        const string WallHint = "Drag straight for a wall   ·   Diagonal for a rectangle   ·   Shift to remove";

        public WallTool(TileGrid grid, WallView view)
        {
            this.grid = grid;
            this.view = view;
            Cancel();
        }

        public void Cancel()
        {
            anchor = null;
            corner = null;
            ClearPreview();
        }

        void ClearPreview()
        {
            edits.Clear();
            rectangle = Preview = default;
            FillPreview = null;
            Blocked = false;
            view?.Hide();
            Hint = Manual ? WallHint : RoomHint;
        }

        // Latch modifiers on mouse-down, like floor painting. A fill stays within
        // the original enclosure even if Shift is released before the mouse.
        public bool PointAt(Vector2? point, bool down, bool up, bool shift, bool control = false)
        {
            if (Manual) return PointWall(point, down, up, shift);
            if (!point.HasValue || !grid.TryGetTile(point.Value, out var tile))
            {
                if (up) anchor = null;
                ClearPreview();
                return false;
            }
            control |= RemoveMode;
            if (!Drawing && (erasing != control || filling != (shift && !control)))
            {
                erasing = control;
                filling = shift && !control;
                ClearPreview();
            }
            if (down) anchor = tile;
            var start = anchor ?? tile;
            var region = filling ? grid.RoomAt(start) : null;
            var existing = grid.RoomTypeAt(start);
            var brush = filling && RoomInspection.Selectable(existing) ? existing : Type;
            var min = Vector2Int.Min(start, tile);
            var area = filling ? region.Bounds : erasing ? grid.BuiltRoomAt(start) :
                new RectInt(min, Vector2Int.Max(start, tile) - min + Vector2Int.one);
            bool onTarget = filling ? region == grid.RoomAt(tile) :
                !erasing || (area.Contains(tile) && grid.BuiltRoomAt(tile).Equals(area));
            if (up && Drawing)
            {
                Cancel();
                if (!onTarget) return false;
                if (erasing) return grid.RemoveRoomAt(start);
                if ((filling || start == tile) && RoomInspection.Selectable(existing))
                {
                    Type = existing;
                    if (!filling) return false;
                }
                return filling ? grid.TryFillRoom(start, brush) : grid.TryDesignateRoom(area, brush);
            }
            if (!onTarget)
            {
                ClearPreview();
                Hint = Drawing ? "Release inside the original room" : "Ctrl-click a designation to clear it";
                return false;
            }
            if (!Drawing && !erasing && !filling)
            {
                if (!Preview.Equals(area) || Blocked) ClearPreview();
                Preview = area;
                return false;
            }
            if (!down && Preview.Equals(area) && region == FillPreview) return false;
            Preview = area;
            FillPreview = region;
            Blocked = !erasing && grid.PlanRoom(area, brush, region) == null;
            if (Blocked)
                Hint = area.width < 3 || area.height < 3 || (filling && region.Tiles.Count < 9)
                    ? "Rooms need at least 3 × 3 tiles" : "No change or another room type in this area";
            else if (filling)
                Hint = $"Shift-click to fill   ·   {region.Tiles.Count} tiles";
            else
                Hint = erasing ? "Remove designation   ·   Walls and furnishings stay" :
                    $"{area.width} × {area.height}   ·   Release to designate";
            return false;
        }

        bool PointWall(Vector2? point, bool down, bool up, bool shift)
        {
            if (!point.HasValue)
            {
                if (up) Cancel();
                else ClearPreview();
                return false;
            }
            if (down) { ClearPreview(); corner = point; erasing = shift; }
            if (!corner.HasValue) erasing = shift;
            var start = corner ?? point.Value;
            var area = WallRun.Rectangle(start, point.Value);
            // Dragging the opposite corner tiles of a marked room should
            // enclose that exact plan, even near the inside edge of a tile.
            if (area.width > 0)
            {
                var first = Vector2Int.FloorToInt(start);
                var last = Vector2Int.FloorToInt(point.Value);
                var plan = grid.BuiltRoomAt(first);
                if (plan.width > 0 && plan.min == Vector2Int.Min(first, last) &&
                    plan.max == Vector2Int.Max(first, last) + Vector2Int.one)
                    area = plan;
            }
            var run = WallRun.Snap(start, point.Value);
            if (up && corner.HasValue)
            {
                Cancel();
                return area.width > 0 ? grid.TryBuildRectangle(area, erasing) : grid.TryEditWalls(run, erasing);
            }

            int count;
            WallBlock reason;
            if (area.width > 0)
            {
                if (area.Equals(rectangle)) return false;
                rectangle = area;
                count = grid.RectangleChanges(area, edits, out reason, erasing);
                if (count == 0)
                {
                    edits.Clear();
                    for (int i = 0; i < 4; i++) edits.Add(WallRun.Side(area, i));
                }
            }
            else
            {
                if (rectangle.width == 0 && edits.Count == 1 && edits[0].Start == run.Start &&
                    edits[0].End == run.End && lastErase == erasing) return false;
                rectangle = default;
                lastErase = erasing;
                count = grid.WallChanges(run, erasing, out reason);
                edits.Clear();
                edits.Add(run);
            }
            Blocked = count == 0;
            if (Blocked)
                Hint = reason switch
                {
                    WallBlock.Furniture => "Blocked by furniture or a doorway",
                    WallBlock.Crossing => "Walls cannot cross",
                    _ => WallHint
                };
            else if (erasing) Hint = $"Remove {count} wall edges   ·   Release to confirm";
            else if (area.width > 0)
                Hint = $"{area.width} × {area.height} rectangle   ·   {count} new edges   ·   ${count * TileGrid.WallPrice:0}";
            else Hint = $"{count} edges   ·   ${count * TileGrid.WallPrice:0}   ·   Drag diagonally for a rectangle";
            view?.Show(edits, !Blocked, erasing);
            return false;
        }
    }
}
