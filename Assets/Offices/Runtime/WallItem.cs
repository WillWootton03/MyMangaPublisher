using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public enum WallFixture { Decoration, Cupboard, RangeHood, ToiletRoll, Urinal, Divider, Curtains, DoorSurround }

    public enum MountLevel { Full, Lower, Upper }

    public sealed class WallItem : PlacedItem
    {
        public const float LowerShelfCenter = 1f;
        public const float MinimumClearance = .1f;

        public WallFace Face { get; private set; }
        public int Width { get; private set; }
        public WallFixture Fixture { get; }
        public MountLevel Level { get; private set; }
        public bool IsShelf => Level != MountLevel.Full;
        public override SurfaceType Surface => IsShelf ? SurfaceType.WallShelf : SurfaceType.None;
        public override RectInt OccupiedArea => default;

        internal WallItem(string id, decimal price, WallFace face, int width, MountLevel level, WallFixture fixture)
            : base(id, price, default, FurnitureKind.WallItem)
        {
            Fixture = fixture;
            Width = width;
            SetPose(face, level);
        }

        internal void SetPose(WallFace face, MountLevel level, int? width = null)
        {
            Width = width ?? Width;
            Face = face;
            Level = level;
            // Shelf slots follow the wall's increasing coordinate, even on its reverse face.
            int rotation = face.Horizontal ? (face.Positive ? 0 : 180) : (face.Positive ? 90 : 270);
            Placement = new FloorPlacement(face.AdjacentTile, new Vector2Int(Width, 1), rotation);
            UpdateMounts();
        }
    }

    public sealed partial class TileGrid
    {
        // A full-height decoration reserves both levels. Each shelf reserves just one.
        readonly Dictionary<(WallFace face, MountLevel level), WallItem> mounts = new();
        // Keep wall storage out of ItemAt so picking it never grabs a floor object.
        readonly Dictionary<Vector2Int, WallItem> lowerShelves = new();
        // Index the room-facing tile only. The opposite side of the wall stays independent.
        readonly Dictionary<Vector2Int, WallItem> overhead = new();
        int shelfCount;

        static bool UsesFloorTile(WallFixture fixture) =>
            fixture is WallFixture.Cupboard or WallFixture.RangeHood or WallFixture.ToiletRoll;

        internal bool HasHood(PlacedItem oven) =>
            oven?.Kind == FurnitureKind.Oven && OverheadAt(oven.Placement.Area.min)?.Fixture == WallFixture.RangeHood;

        // Rolls stay on the wall. Only a roll at the proposed destination can constrain a toilet.
        internal bool RollConflictsWith(FloorPlacement target) =>
            OverheadAt(target.Area.min) is { Fixture: WallFixture.ToiletRoll } roll && !target.IsSideWall(roll.Face);

        internal bool CoveredCounter(RectInt area)
        {
            if (overhead.Count == 0) return false;
            foreach (var tile in area.allPositionsWithin)
                if (overhead.ContainsKey(tile)) return true;
            return false;
        }

        // Cache scaled model heights once, never query renderers during a grid check.
        // Surface props can use different scales on a desktop and a bookcase.
        Dictionary<(string id, SurfaceType host, bool sideways), float> heights = new();

        public void RegisterHeight(string id, float height, SurfaceType host = SurfaceType.None, int rotation = 0)
        {
            heights[(id, host, rotation % 180 != 0)] = height;
        }

        float HeightOf(string id, SurfaceType host = SurfaceType.None, int rotation = 0)
        {
            if (heights.TryGetValue((id, host, rotation % 180 != 0), out var height)) return height;
            // Fixed-size models such as computers use their original scale on any surface.
            if (host != SurfaceType.None && heights.TryGetValue((id, SurfaceType.None, false), out height)) return height;
            return float.PositiveInfinity; // An unmeasured object cannot be assumed to fit.
        }

        float FloorTop(string id, PlacedItem item)
        {
            float tallest = 0;
            if (item != null && item.Kind != FurnitureKind.ToiletStall)
                foreach (var prop in item.Mounts)
                    if (prop != null)
                        tallest = Mathf.Max(tallest, item.Offset(prop.MountSlot).y +
                            HeightOf(prop.AssetId, item.Surface, prop is SurfaceItem s ? s.RotationOffset : 0));
            return HeightOf(id) + tallest;
        }

        bool FitsBelow(string shelfId, float top)
        {
            float underside = WallItem.LowerShelfCenter - HeightOf(shelfId) * .5f;
            float limit = underside - WallItem.MinimumClearance;
            // Equivalent heights can differ by one float step after scaling.
            return top < limit && !Mathf.Approximately(top, limit);
        }

        bool ClearsOverhead(RectInt area, float top)
        {
            foreach (var cell in area.allPositionsWithin)
                if ((lowerShelves.TryGetValue(cell, out var shelf) && !FitsBelow(shelf.AssetId, top)) ||
                    (lightCount > 0 && LightAt(cell) is PlacedItem light && !FitsUnderLight(light.AssetId, top, FurnitureKind.Other))) return false;
            return true;
        }

        // Tall furniture reaches the upper wall. Check only the faces bordering their tiles.
        bool UpperSpaceFree(RectInt area)
        {
            if (CoveredCounter(area)) return false;
            if (lightCount > 0)
                foreach (var cell in area.allPositionsWithin)
                    if (LightAt(cell) != null) return false;
            if (!HasShelves) return true;
            foreach (var cell in area.allPositionsWithin)
                if (MountAt(new WallFace(cell, true, true), MountLevel.Upper)?.IsShelf == true ||
                    MountAt(new WallFace(cell, false, true), MountLevel.Upper)?.IsShelf == true ||
                    MountAt(new WallFace(cell + Vector2Int.up, true, false), MountLevel.Upper)?.IsShelf == true ||
                    MountAt(new WallFace(cell + Vector2Int.right, false, false), MountLevel.Upper)?.IsShelf == true)
                    return false;
            return true;
        }

        bool UnderShelf(Vector2Int tile, WallItem moving = null) =>
            lowerShelves.TryGetValue(tile, out var shelf) && shelf != moving;


        internal bool HasShelves => shelfCount > 0;
        internal bool HasOverhead => overhead.Count != 0;
        internal WallItem OverheadAt(Vector2Int tile) => overhead.TryGetValue(tile, out var fixture) ? fixture : null;
        internal bool HasWallItems => mounts.Count != 0;
        public WallItem MountAt(WallFace face, MountLevel level = MountLevel.Full)
        {
            if (level == MountLevel.Full)
                return MountAt(face, MountLevel.Lower) ?? MountAt(face, MountLevel.Upper);
            return mounts.TryGetValue((face, level), out var item) ? item : null;
        }

        bool HasWallItemEitherSide(Vector2Int edge, bool horizontal) =>
            MountAt(new WallFace(edge, horizontal, true)) != null ||
            MountAt(new WallFace(edge, horizontal, false)) != null;

        internal static WallFace NextFace(WallFace first) =>
            new WallFace(first.End, first.Horizontal, first.Positive);

        // A new perpendicular wall cannot interrupt either level of a two-tile mount.
        bool SplitsMount(Vector2Int edge, Vector2Int across)
        {
            if (!HasWallItems) return false;
            bool horizontal = across == Vector2Int.right;
            bool SplitAt(Vector2Int point, bool positive)
            {
                var face = new WallFace(point, horizontal, positive);
                var lower = MountAt(face, MountLevel.Lower);
                var upper = MountAt(face, MountLevel.Upper);
                return (lower != null && !lower.Face.Equals(face)) ||
                       (upper != null && !upper.Face.Equals(face));
            }
            return SplitAt(edge, true) || SplitAt(edge + (horizontal ? Vector2Int.up : Vector2Int.right), false);
        }

        public bool CanMount(WallFace first, int width, WallItem moving = null, MountLevel? level = null,
            string assetId = null, WallFixture fixture = WallFixture.Decoration)
        {
            if (!FitsRoom(first.AdjacentTile, moving?.AssetId ?? assetId)) return false;
            fixture = moving?.Fixture ?? fixture;
            var target = level ?? moving?.Level ?? MountLevel.Full;
            bool shelf = target != MountLevel.Full;
            if (width < 1 || width > 2 || (shelf && width != 2) ||
                (moving != null && (!CanReceive(moving) || moving.IsShelf != shelf)))
                return false;

            if (fixture is WallFixture.Curtains or WallFixture.DoorSurround)
            {
                if (width != 1 || shelf) return false;
                if (fixture == WallFixture.Curtains)
                {
                    if (!HasWindow(first.Origin, first.Horizontal)) return false;
                }
                else if (DoorAt(first) is not { IsArchway: false }) return false;
            }
            else if (UsesFloorTile(fixture))
            {
                if (width != 1 || shelf) return false;
                var tile = first.AdjacentTile;
                if (overhead.TryGetValue(tile, out var existing) && existing != moving) return false;
                var below = ItemAt(tile);
                if (fixture == WallFixture.RangeHood && below?.Kind != FurnitureKind.Oven) return false;
                // A free wall needs no toilet. The floor occupant of a furnished stall is still the stall.
                if (fixture == WallFixture.ToiletRoll && below != null &&
                    (below.Kind != FurnitureKind.Toilet || !below.Placement.IsSideWall(first))) return false;
                // Covering either half locks the entire worktop. Never hide existing contents.
                if (below?.Surface == SurfaceType.Counter && below.MountedItem != null) return false;
            }

            // Shelves can stand alone at either height. If they overlap vertically,
            // keep the two boards aligned to the same pair of wall tiles.
            var opposite = target == MountLevel.Upper ? MountLevel.Lower : MountLevel.Upper;
            bool Blocked(WallFace face, MountLevel slot)
            {
                var occupant = MountAt(face, slot);
                return occupant != null && occupant != moving;
            }

            for (int i = 0; i < width; i++)
            {
                var face = i == 0 ? first : NextFace(first);
                if (!TryGetTile(face.AdjacentTile, out _) || IsStairOpening(face.AdjacentTile) || !HasWall(face.Origin, face.Horizontal) ||
                    (fixture != WallFixture.DoorSurround && HasDoor(face.Origin, face.Horizontal)) ||
                    (fixture != WallFixture.Curtains && HasWindow(face.Origin, face.Horizontal)) ||
                    (target != MountLevel.Upper && Blocked(face, MountLevel.Lower)) ||
                    (target != MountLevel.Lower && Blocked(face, MountLevel.Upper))) return false;
                if ((shelf || UsesFloorTile(fixture)) &&
                    ItemAt(face.AdjacentTile)?.Kind.NeedsUpperClearance() == true) return false;
                if (target == MountLevel.Lower)
                {
                    var tile = face.AdjacentTile;
                    if (UnderShelf(tile, moving) || BlocksAccess(tile, null)) return false;
                    var floorItem = ItemAt(tile);
                    if (floorItem != null && !FitsBelow(assetId ?? moving?.AssetId, FloorTop(floorItem.AssetId, floorItem)))
                        return false;
                }
                if (shelf)
                {
                    var other = MountAt(face, opposite);
                    if (other != null && other != moving && !other.Face.Equals(first)) return false;
                }
                if (i > 0 && HasWall(face.AdjacentTile, !face.Horizontal)) return false;
            }
            return true;
        }

        public bool TryMount(string id, decimal price, WallFace face, int width, out WallItem item,
            MountLevel level = MountLevel.Full, WallFixture fixture = WallFixture.Decoration)
        {
            item = null;
            if (!CanMount(face, width, level: level, assetId: id, fixture: fixture)) return false;
            var placed = new WallItem(id, price, face, width, level, fixture);
            item = placed;
            Place(placed, placed.Placement, null);
            History?.Record(() => Remove(placed), () => Place(placed, placed.Placement, null));
            ItemPlaced?.Invoke(placed);
            return true;
        }

        public bool TryMoveMount(WallItem item, WallFace face, MountLevel? level = null)
        {
            if (item == null) return false;
            if (!CanMount(face, item.Width, item, level)) return false;
            var previous = item.Face;
            var before = item.Level;
            var after = level ?? before;
            if (!Owns(item))
            {
                var from = item.Owner;
                Transfer(item, default, null, -1, face, after);
                History?.Record(() => from.Transfer(item, default, null, -1, previous, before),
                    () => Transfer(item, default, null, -1, face, after), from.History);
                ItemPlaced?.Invoke(item);
                return true;
            }
            if (previous.Equals(face) && before == after) return true;
            Relocate(item, face, after);
            History?.Record(() => Relocate(item, previous, before), () => Relocate(item, face, after));
            ItemPlaced?.Invoke(item);
            return true;
        }

        void Relocate(WallItem item, WallFace destination, MountLevel level, int? width = null)
        {
            IndexMount(item, false);
            item.SetPose(destination, level, width);
            IndexMount(item, true);
            ItemChanged?.Invoke(item);
        }

        void IndexMount(WallItem item, bool add)
        {
            if (UsesFloorTile(item.Fixture))
            {
                if (add) overhead.Add(item.Face.AdjacentTile, item);
                else overhead.Remove(item.Face.AdjacentTile);
            }
            if (item.IsShelf) shelfCount += add ? 1 : -1;
            void Set(WallFace face, MountLevel level)
            {
                if (add) mounts.Add((face, level), item);
                else mounts.Remove((face, level));
            }
            for (int i = 0; i < item.Width; i++)
            {
                var face = i == 0 ? item.Face : NextFace(item.Face);
                if (item.Level == MountLevel.Lower)
                {
                    if (add) lowerShelves.Add(face.AdjacentTile, item);
                    else lowerShelves.Remove(face.AdjacentTile);
                }
                if (item.Level != MountLevel.Upper) Set(face, MountLevel.Lower);
                if (item.Level != MountLevel.Lower) Set(face, MountLevel.Upper);
            }
        }

        // Trim belongs to a face. Move both faces with their opening in one undo step.
        // Room demolition already captures mounts separately.
        Action<bool> CaptureTrim(WallFace? from, WallFace? to)
        {
            if (!from.HasValue || from.Equals(to) || !HasWallItems) return null;
            var face = from.Value;
            Action<bool> apply = null;
            Capture(face);
            Capture(new WallFace(face.Origin, face.Horizontal, !face.Positive));
            return apply;

            void Capture(WallFace side)
            {
                var trim = MountAt(side);
                if (trim == null) return;
                if (!to.HasValue) { apply += CaptureRemoval(trim); return; }
                var target = to.Value;
                var next = new WallFace(target.Origin, target.Horizontal,
                    side.Positive == face.Positive ? target.Positive : !target.Positive);
                apply += forward => Relocate(trim, forward ? next : side, MountLevel.Full);
            }
        }

        // Save each host and its contents once, even when both edges are removed.
        List<Action<bool>> CaptureMounts(List<WallRun> edits)
        {
            if (!HasWallItems) return null;
            var found = new HashSet<WallItem>();
            var result = new List<Action<bool>>();
            void Capture(WallFace face, MountLevel level)
            {
                var item = MountAt(face, level);
                if (item != null && found.Add(item)) result.Add(CaptureRemoval(item));
            }
            foreach (var run in edits)
            for (int i = 0; i < run.Length; i++)
            {
                var edge = run.EdgeAt(i);
                var a = new WallFace(edge, run.Horizontal, false);
                var b = new WallFace(edge, run.Horizontal, true);
                Capture(a, MountLevel.Lower);
                Capture(a, MountLevel.Upper);
                Capture(b, MountLevel.Lower);
                Capture(b, MountLevel.Upper);
            }
            return result;
        }
    }
}
