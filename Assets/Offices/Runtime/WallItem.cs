using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // A frame belongs to a face, unlike a door or window which uses the entire edge.
    public sealed class WallItem : PlacedItem
    {
        public WallFace Face { get; internal set; }
        public int Width { get; }
        public override RectInt OccupiedArea => default;

        internal WallItem(string id, decimal price, WallFace face, int width)
            : base(id, price, default, FurnitureKind.WallItem)
        {
            Face = face;
            Width = width;
        }
    }

    public sealed partial class TileGrid
    {
        readonly Dictionary<WallFace, WallItem> mounts = new Dictionary<WallFace, WallItem>();

        internal bool HasWallItems => mounts.Count != 0;
        public WallItem MountAt(WallFace face) => mounts.TryGetValue(face, out var item) ? item : null;

        bool HasWallItemEitherSide(Vector2Int edge, bool horizontal) =>
            mounts.ContainsKey(new WallFace(edge, horizontal, true)) ||
            mounts.ContainsKey(new WallFace(edge, horizontal, false));

        internal static WallFace NextFace(WallFace first) =>
            new WallFace(first.End, first.Horizontal, first.Positive);

        // A new perpendicular wall cannot interrupt the middle of an existing two-tile mount.
        bool SplitsMount(Vector2Int edge, Vector2Int across)
        {
            if (mounts.Count == 0) return false;
            bool horizontal = across == Vector2Int.right;
            bool SplitAt(Vector2Int point, bool positive)
            {
                var face = new WallFace(point, horizontal, positive);
                var item = MountAt(face);
                return item != null && !item.Face.Equals(face);
            }
            return SplitAt(edge, true) || SplitAt(edge + (horizontal ? Vector2Int.up : Vector2Int.right), false);
        }

        public bool CanMount(WallFace first, int width, WallItem moving = null)
        {
            if (width < 1 || width > 2 || (moving != null && (!Owns(moving) || moving.Width != width)))
                return false;
            for (int i = 0; i < width; i++)
            {
                var face = i == 0 ? first : NextFace(first);
                var occupant = MountAt(face);
                if (!TryGetTile(face.AdjacentTile, out _) || !HasWall(face.Origin, face.Horizontal) ||
                    HasDoor(face.Origin, face.Horizontal) || HasWindow(face.Origin, face.Horizontal) ||
                    (occupant != null && occupant != moving)) return false;
                if (i > 0 && HasWall(face.AdjacentTile, !face.Horizontal)) return false;
            }
            return true;
        }

        public bool TryMount(string id, decimal price, WallFace face, int width, out WallItem item)
        {
            item = null;
            if (!CanMount(face, width)) return false;
            item = new WallItem(id, price, face, width);
            CommitMount(item, null, face);
            return true;
        }

        public bool TryMoveMount(WallItem item, WallFace face)
        {
            if (item == null || !CanMount(face, item.Width, item)) return false;
            if (!item.Face.Equals(face)) CommitMount(item, item.Face, face);
            return true;
        }

        bool TryRemoveMount(WallItem item)
        {
            CommitMount(item, item.Face, null);
            return true;
        }

        void CommitMount(WallItem item, WallFace? from, WallFace? to)
        {
            void Apply(WallFace? destination) => SetMount(item, destination ?? item.Face, !destination.HasValue);
            Apply(to);
            History?.Record(() => Apply(from), () => Apply(to));
        }

        void SetMount(WallItem item, WallFace face, bool remove)
        {
            if (item.Owner == this)
            {
                mounts.Remove(item.Face);
                if (item.Width == 2) mounts.Remove(NextFace(item.Face));
                if (remove) AssetCost -= item.PurchasePrice;
            }
            else AssetCost += item.PurchasePrice;

            item.Owner = remove ? null : this;
            if (!remove)
            {
                item.Face = face;
                mounts.Add(face, item);
                if (item.Width == 2) mounts.Add(NextFace(face), item);
            }
            ItemChanged?.Invoke(item);
        }

        // Capture only removed edges. Shared boundaries keep their decorations, and a
        // frame spanning two removed edges is removed and restored exactly once.
        HashSet<WallItem> CaptureMounts(List<WallRun> edits)
        {
            if (mounts.Count == 0) return null;
            var result = new HashSet<WallItem>();
            foreach (var run in edits)
            for (int i = 0; i < run.Length; i++)
            {
                var edge = run.EdgeAt(i);
                if (mounts.TryGetValue(new WallFace(edge, run.Horizontal, false), out var a)) result.Add(a);
                if (mounts.TryGetValue(new WallFace(edge, run.Horizontal, true), out var b)) result.Add(b);
            }
            return result;
        }
    }
}
