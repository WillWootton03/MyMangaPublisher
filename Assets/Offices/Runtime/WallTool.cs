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
        bool erasing;
        public BuildRoom Type { get; set; } = BuildRoom.Office;
        public bool Drawing => anchor.HasValue;
        public RectInt Preview { get; private set; }
        public bool Blocked { get; private set; }
        public bool Removing => erasing && Preview.width > 0 && !Blocked;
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
            Preview = default;
            Blocked = false;
            view.Hide();
            Hint = "Drag between tiles to build a room   ·   Shift-click to remove   ·   Esc to exit";
        }

        // Both endpoint tiles belong to the rectangle, just like flooring.
        // Keep the anchor while outside so dragging back onto the board still works.
        public bool PointAt(Vector2? point, bool down, bool up, bool shift)
        {
            if (!point.HasValue || !grid.TryGetTile(point.Value, out var tile))
            {
                if (up) anchor = null;
                ClearPreview();
                return false;
            }
            if (!Drawing && erasing != shift)
            {
                erasing = shift;
                ClearPreview();
            }
            if (down) anchor = tile;
            var start = anchor ?? tile;
            var min = Vector2Int.Min(start, tile);
            var area = erasing ? grid.BuiltRoomAt(start) :
                new RectInt(min, Vector2Int.Max(start, tile) - min + Vector2Int.one);
            bool onTarget = !erasing || (area.Contains(tile) && grid.BuiltRoomAt(tile).Equals(area));
            if (up && Drawing)
            {
                Cancel();
                return onTarget && (erasing || area.width >= 3 && area.height >= 3) && grid.TryEditRoom(area, erasing, Type);
            }

            if (!onTarget)
            {
                ClearPreview();
                Hint = Drawing ? "Release inside the original room to remove it" : "Shift-click inside a built room to remove it";
                return false;
            }
            if (!Drawing && !erasing)
            {
                if (!Preview.Equals(area) || Blocked) ClearPreview();
                Preview = area;
                return false;
            }
            if (!down && Preview.Equals(area)) return false;
            Preview = area;
            grid.RoomChanges(area, erasing, edits, out var block);
            bool tooSmall = !erasing && (area.width < 3 || area.height < 3);
            Blocked = tooSmall || block != WallBlock.None;
            if (Blocked)
            {
                edits.Clear();
                for (int i = 0; i < 4; i++) edits.Add(WallRun.Side(area, i));
                Hint = tooSmall ? "Rooms need at least 3 × 3 tiles" : block switch
                {
                    WallBlock.Overlap => "Place the room fully inside or alongside an existing room",
                    WallBlock.Crossing => "Room would cross an existing wall",
                    WallBlock.Furniture => "Wall would split an item",
                    _ => "This area is already enclosed"
                };
            }
            else
            {
                string size = $"{area.width} × {area.height}";
                Hint = erasing ? $"Remove room   ·   {size}   ·   Shared walls stay"
                    : $"Room   ·   {size}   ·   {area.width * area.height} tiles   ·   ${TileGrid.RoomCost(area):0}   ·   Release to build";
            }
            view.Show(edits, !Blocked, erasing);
            return false;
        }
    }
}
