using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // One edge, two finishes. Positive faces point toward +Z on horizontal
    // edges and +X on vertical edges. Origin uses TileGrid's wall coordinates.
    public readonly struct WallFace : IEquatable<WallFace>
    {
        public readonly Vector2Int Origin;
        public readonly bool Horizontal, Positive;

        public WallFace(Vector2Int origin, bool horizontal, bool positive)
        {
            Origin = origin;
            Horizontal = horizontal;
            Positive = positive;
        }

        internal Vector2Int End => Origin + (Horizontal ? Vector2Int.right : Vector2Int.up);
        public Vector2Int AdjacentTile => Positive ? Origin :
            Origin - (Horizontal ? Vector2Int.up : Vector2Int.right);

        public bool Equals(WallFace other) =>
            Origin == other.Origin && Horizontal == other.Horizontal && Positive == other.Positive;
        public override bool Equals(object obj) => obj is WallFace other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Origin, Horizontal, Positive);
    }

    public sealed class WallPainting
    {
        readonly TileGrid grid;
        readonly Dictionary<WallFace, FloorFinish> finishes = new Dictionary<WallFace, FloorFinish>();
        readonly List<WallFace> stroke = new List<WallFace>();
        WallFace? anchor, last;
        (FloorRoom room, IReadOnlyList<WallFace> walls) locked, preview;
        public bool Drawing => anchor.HasValue || locked.room != null;
        public FloorRoom PreviewRoom => preview.room;
        public IReadOnlyList<WallFace> Preview => preview.walls ?? stroke;
        public FloorFinish Brush { get; private set; }

        internal WallPainting(TileGrid grid) => this.grid = grid;
        public FloorFinish At(WallFace face) => finishes.TryGetValue(face, out var finish) ? finish : default;
        // Wallpaper belongs on both sides of a partition and the inside of the perimeter.
        // Only explicit overrides are stored, so a newly built room inherits the same finish.
        public FloorFinish VisibleFinish(WallFace face, FloorFinish? previewFinish = null)
        {
            var finish = previewFinish ?? At(face);
            if (finish.Pattern != 0) return finish;
            var cell = face.AdjacentTile;
            return cell.x >= 0 && cell.y >= 0 && cell.x < grid.Width && cell.y < grid.Depth
                ? FloorPalette.BaseWall : default;
        }

        internal event Action Changed;

        internal void Set(WallFace face, FloorFinish finish)
        {
            if (finish.Pattern == 0) finishes.Remove(face);
            else finishes[face] = finish;
        }

        // A removed edge can have a different finish on each side.
        internal List<(WallFace face, FloorFinish finish)> Capture(List<WallRun> runs)
        {
            var saved = new List<(WallFace, FloorFinish)>();
            void Save(WallFace face)
            {
                if (finishes.TryGetValue(face, out var finish)) saved.Add((face, finish));
            }
            foreach (var run in runs)
            for (int i = 0; i < run.Length; i++)
            {
                Save(new WallFace(run.EdgeAt(i), run.Horizontal, true));
                Save(new WallFace(run.EdgeAt(i), run.Horizontal, false));
            }
            return saved;
        }

        internal void Remove(Vector2Int edge, bool horizontal)
        {
            finishes.Remove(new WallFace(edge, horizontal, true));
            finishes.Remove(new WallFace(edge, horizontal, false));
        }

        // Exterior faces still block the ray, but cannot become brush targets.
        public WallFace? Pick(Vector2 top, Vector2 ground, WallVisibility visibility = default)
        {
            var hit = PickEdge(top, ground, visibility);
            return hit.HasValue && grid.TryGetTile(hit.Value.AdjacentTile, out _) ? hit : null;
        }

        // Project the cursor at wall height and ground height. Only test grid
        // lines along this short ray, nearest hit first across both axes.
        WallFace? PickEdge(Vector2 top, Vector2 ground, WallVisibility visibility) =>
            PickEdge(top, ground, visibility, out _);

        internal WallFace? PickEdge(Vector2 top, Vector2 ground, WallVisibility visibility,
            out bool atEnd, bool allowNear = true)
        {
            bool secondHalf = false;
            const float half = WallView.Thickness * .5f;
            float nearest = float.PositiveInfinity;
            WallFace? hit = null;

            void Scan(bool horizontal, float a, float b, float u, float v)
            {
                int limit = horizontal ? grid.Depth : grid.Width;
                int start = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a, b) - half));
                int end = Mathf.Min(limit, Mathf.FloorToInt(Mathf.Max(a, b) + half));
                for (int line = start; line <= end; line++)
                {
                    // The ray starts at full wall height. Skip the empty space
                    // above a lowered wall, including when looking straight down.
                    float height = visibility.HeightAt(horizontal, line, grid.Width, grid.Depth);
                    if (height <= 0) continue;
                    float topT = 1 - height / WallView.Height;
                    float offset = Mathf.Lerp(a, b, topT) - line;
                    if ((offset > half && b > line + half) || (offset < -half && b < line - half)) continue;
                    float t = topT;
                    if (Mathf.Abs(offset) > half) t += (Mathf.Abs(offset) - half) / Mathf.Abs(b - a);
                    if (t >= nearest) continue;
                    float coordinate = Mathf.Lerp(u, v, t);
                    int along = Mathf.FloorToInt(coordinate);
                    var edge = horizontal ? new Vector2Int(along, line) : new Vector2Int(line, along);
                    if (!grid.HasWall(edge, horizontal)) continue;
                    bool positive = offset >= 0;
                    if (offset == 0 && line == (horizontal ? grid.Depth : grid.Width)) positive = false;
                    hit = new WallFace(edge, horizontal, positive);
                    secondHalf = coordinate - along >= .5f;
                    nearest = t;
                }
            }

            Scan(true, top.y, ground.y, top.x, ground.x);
            Scan(false, top.x, ground.x, top.y, ground.y);
            atEnd = secondHalf;
            if (hit.HasValue || !allowNear || !grid.TryGetTile(ground, out var tile)) return hit;

            // Give narrow caps a wider click target on the adjoining floor.
            float reach = .3f;
            void Near(Vector2Int edge, bool horizontal, bool positive, float distance)
            {
                if (distance > reach || !grid.HasWall(edge, horizontal)) return;
                int line = horizontal ? edge.y : edge.x;
                if (visibility.HeightAt(horizontal, line, grid.Width, grid.Depth) <= 0) return;
                hit = new WallFace(edge, horizontal, positive);
                reach = distance;
            }
            Near(tile, true, true, ground.y - tile.y);
            Near(tile, false, true, ground.x - tile.x);
            Near(tile + Vector2Int.up, true, false, tile.y + 1 - ground.y);
            Near(tile + Vector2Int.right, false, false, tile.x + 1 - ground.x);
            if (hit.HasValue)
                atEnd = hit.Value.Horizontal ? ground.x - tile.x >= .5f : ground.y - tile.y >= .5f;
            return hit;
        }

        // Lock the exact connected group on mouse-down. Two walls can face
        // the same room without touching one another.
        public bool PointAt(Vector2? ground, Vector2? top, FloorFinish finish, bool down, bool wholeRoom,
            WallVisibility visibility = default)
        {
            (FloorRoom room, IReadOnlyList<WallFace> walls) selection = default;
            WallFace? face = null;
            if (ground.HasValue && top.HasValue)
            {
                if (Drawing ? locked.room != null : wholeRoom)
                {
                    // In angled view, a visible face can project onto the floor
                    // behind it. Prefer the room on the visible side in that case.
                    var visible = PickEdge(top.Value, ground.Value, visibility);
                    var room = grid.RoomAt(visible?.AdjacentTile ?? Vector2Int.FloorToInt(ground.Value));
                    if (room != null)
                        selection = locked.room != null ? locked : (room, room.ConnectedWalls(visible));
                }
                else face = Pick(top.Value, ground.Value, visibility);
            }
            if (down)
            {
                anchor = face;
                locked = selection;
            }
            if (Drawing && !down) finish = Brush;
            if (!down && selection.walls == preview.walls && Nullable.Equals(face, last) &&
                Brush.Pattern == finish.Pattern && Brush.Color == finish.Color) return false;
            Brush = finish;
            preview = selection;
            last = face;
            stroke.Clear();
            if (face.HasValue) Trace(anchor ?? face.Value, face.Value);
            return true;
        }

        void Trace(WallFace start, WallFace end)
        {
            bool horizontal = start.Horizontal;
            var delta = end.Origin - start.Origin;
            if (horizontal != end.Horizontal || (horizontal ? delta.y : delta.x) != 0) return;
            int length = horizontal ? delta.x : delta.y;
            var axis = horizontal ? Vector2Int.right : Vector2Int.up;
            var across = horizontal ? Vector2Int.up : Vector2Int.right;
            var step = length < 0 ? -axis : axis;
            var edge = start.Origin;
            for (int i = 0; i <= Mathf.Abs(length); i++, edge += step)
            {
                if (!grid.HasWall(edge, horizontal)) break;
                // A T on this side starts a different wall run.
                var joint = length < 0 ? edge + axis : edge;
                if (i > 0 && grid.HasWall(start.Positive ? joint : joint - across, !horizontal)) break;
                stroke.Add(new WallFace(edge, horizontal, start.Positive));
            }
        }

        public bool Release()
        {
            bool apply = Drawing && Preview.Count > 0;
            if (apply) CommitStroke();
            Cancel();
            return apply;
        }

        void CommitStroke()
        {
            var finish = Brush;
            var changed = new List<(WallFace face, FloorFinish before)>();
            foreach (var face in Preview)
            {
                var before = At(face);
                if (!before.Matches(finish)) changed.Add((face, before));
            }
            if (changed.Count == 0) return;

            void Apply(bool restore)
            {
                foreach (var (face, before) in changed) Set(face, restore ? before : finish);
                Changed?.Invoke();
            }
            Apply(false);
            grid.History?.Record(() => Apply(true), () => Apply(false));
        }

        public void Cancel()
        {
            anchor = last = null;
            locked = preview = default;
            stroke.Clear();
        }
    }
}
