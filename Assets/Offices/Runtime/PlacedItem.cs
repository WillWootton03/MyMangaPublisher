using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Ordinary furniture needs only a size and a pose. The grid uses these same areas
    // for every item, including subclasses defined outside the office assembly.
    public class PlacedItem
    {
        public Guid Id { get; internal set; } = Guid.NewGuid();
        public virtual FurnitureKind Kind { get; }
        public virtual SurfaceType Surface => Kind.Provides();
        public virtual SurfaceType AllowedSurfaces => Kind.AllowedSurfaces();
        public string AssetId { get; internal set; }
        public decimal PurchasePrice { get; }
        public FloorPlacement Placement { get; internal set; }
        internal TileGrid Owner { get; set; }

        public PlacedItem AttachedTo { get; internal set; }
        // Slot zero is reserved for a desk device, TV or enclosed toilet.
        // A stall has no accessory surface and accepts only its dedicated slot.
        internal int FirstAccessory => Surface is SurfaceType.Desk or SurfaceType.TVStand ||
            Kind == FurnitureKind.ToiletStall ? 1 : 0;
        Vector3[] offsets = Array.Empty<Vector3>();
        internal PlacedItem[] Mounts { get; private set; } = Array.Empty<PlacedItem>();
        // Seating uses the same attachment history as surface objects, but owns floor cells.
        internal int AttachmentSlot { get; set; } = -1;
        public int MountSlot => this is ChairItem ? -1 : AttachmentSlot;
        internal PlacedItem[] Seats { get; private set; } = Array.Empty<PlacedItem>();
        public PlacedItem ChairAt(int side) => side >= 0 && side < Seats.Length ? Seats[side] : null;
        public bool HasChairs => Array.Exists(Seats, chair => chair != null);
        public PlacedItem PrimaryMount => Mounts.Length > 0 ? Mounts[0] : null;
        public PlacedItem SecondaryMount => Mounts.Length > 1 ? Mounts[1] : null;
        public PlacedItem MountedItem => Array.Find(Mounts, item => item != null);
        public bool IsMounted => MountSlot >= 0;

        internal void PrepareSlots()
        {
            if (Seats.Length == 0 && Kind is FurnitureKind.Desk or FurnitureKind.DiningTable)
                Seats = new PlacedItem[Kind == FurnitureKind.Desk ? 1 : SeatLayout.DiningSides];
            if (Mounts.Length != 0 || (Surface == SurfaceType.None && FirstAccessory == 0)) return;
            // Use the unrotated width so turning an island never loses its second slot.
            offsets = Owner.Slots.For(Surface, Placement.Size.x);
            Mounts = new PlacedItem[FirstAccessory + offsets.Length];
        }

        internal Vector3 Offset(int slot) => slot < FirstAccessory ? Vector3.zero :
            offsets[slot - FirstAccessory];

        internal int NearestSlot(Vector3 local)
        {
            int nearest = -1;
            float best = float.PositiveInfinity;
            for (int i = FirstAccessory; i < Mounts.Length; i++)
            {
                float distance = (local - Offset(i)).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                nearest = i;
            }
            return nearest;
        }

        internal int SlotAt(Vector2Int tile)
        {
            var point = (Vector2)tile + Vector2.one * .5f - Placement.Area.center;
            if (this is WallItem board)
                return NearestSlot(new Vector3(board.Face.Horizontal ? point.x : point.y, 0, 0));
            return NearestSlot(Quaternion.Euler(0, -Placement.Rotation, 0) * new Vector3(point.x, 0, point.y));
        }

        internal void UpdateMounts()
        {
            foreach (var child in Mounts)
            {
                if (child == null) continue;
                var anchor = Placement.SurfaceAnchor;
                if (this is WallItem && Offset(child.MountSlot).x > 0)
                    anchor = anchor.Shift(Placement.Area.size - Vector2Int.one);
                child.AnchorOn(child.Kind == FurnitureKind.Television ? Placement : anchor);
            }
        }

        internal virtual void AnchorOn(FloorPlacement anchor) => Placement = anchor;

        public PlacedItem ConnectedDesk => AttachedTo?.Kind == FurnitureKind.Desk ? AttachedTo : null;
        public PlacedItem ConnectedChair => Kind == FurnitureKind.Desk ? ChairAt(0) : null;
        public PlacedItem ConnectedComputer => PrimaryMount?.Kind == FurnitureKind.Computer ? PrimaryMount : null;

        // OccupiedArea identifies the tiles that pick up this piece. GroupArea is the
        // complete footprint that must stay on one side of a wall.
        public virtual RectInt OccupiedArea => !IsMounted && AllowedSurfaces == SurfaceType.None ? Placement.Area : default;
        public virtual RectInt GroupArea => AttachedTo?.Placement.Area ?? OccupiedArea;

        public PlacedItem(string assetId, decimal price, FloorPlacement placement)
            : this(assetId, price, placement, FurnitureKind.Other) { }

        internal PlacedItem(string assetId, decimal price, FloorPlacement placement, FurnitureKind kind)
        {
            Kind = kind;
            AssetId = assetId;
            PurchasePrice = price;
            Placement = placement;
        }
    }

    public sealed class DeskItem : PlacedItem
    {
        public override FurnitureKind Kind => FurnitureKind.Desk;
        public override RectInt GroupArea =>
            ConnectedChair == null ? OccupiedArea : new DeskLayout(Placement).Footprint;

        public DeskItem(string assetId, decimal price, FloorPlacement placement)
            : base(assetId, price, placement) { }
    }

    // The catalogue supplies the compatible surfaces. Subclass only for special behavior.
    public class SurfaceItem : PlacedItem
    {
        public override SurfaceType AllowedSurfaces { get; }
        public int RotationOffset { get; internal set; }

        public SurfaceItem(string id, decimal price, FloorPlacement pose, SurfaceType allowed)
            : base(id, price, pose, FurnitureKind.SurfaceItem)
        {
            if (allowed == SurfaceType.None) throw new ArgumentException("A surface item needs a host.", nameof(allowed));
            AllowedSurfaces = allowed;
            RotationOffset = pose.Rotation;
        }

        internal override void AnchorOn(FloorPlacement anchor) =>
            Placement = new FloorPlacement(anchor.Area.min, Vector2Int.one, (anchor.Rotation + RotationOffset) % 360);
    }

    public sealed class ComputerItem : PlacedItem
    {
        public override FurnitureKind Kind => FurnitureKind.Computer;

        public ComputerItem(string assetId, decimal price, FloorPlacement placement)
            : base(assetId, price, placement) { }
    }

    public sealed class ChairItem : PlacedItem
    {
        public int SeatIndex => AttachmentSlot;
        public override RectInt OccupiedArea => AttachedTo == null
            ? Placement.Area : new SeatLayout(AttachedTo.Placement, SeatIndex).ChairRow;
        public override RectInt GroupArea => AttachedTo == null
            ? Placement.Area : new SeatLayout(AttachedTo.Placement, SeatIndex).Footprint;

        public ChairItem(string assetId, decimal price, FloorPlacement placement)
            : this(assetId, price, placement, FurnitureKind.Chair) { }

        internal ChairItem(string assetId, decimal price, FloorPlacement placement, FurnitureKind kind)
            : base(assetId, price, placement, kind) { }
    }
}
