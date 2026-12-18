using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Ordinary furniture needs only a size and a pose. The grid uses these same areas
    // for every item, including subclasses defined outside the office assembly.
    public class PlacedItem
    {
        public Guid Id { get; } = Guid.NewGuid();
        public virtual FurnitureKind Kind { get; }
        public virtual SurfaceType Surface => Kind.Provides();
        public virtual SurfaceType AllowedSurfaces => Kind.AllowedSurfaces();
        public string AssetId { get; internal set; }
        public decimal PurchasePrice { get; }
        public FloorPlacement Placement { get; internal set; }
        internal TileGrid Owner { get; set; }

        public PlacedItem AttachedTo { get; internal set; }
        // Ordinary surfaces have one slot. Desks add an accessory beside the
        // computer. Wall shelves have one independent slot per wall tile.
        public PlacedItem PrimaryMount { get; internal set; }
        public PlacedItem SecondaryMount { get; internal set; }
        public PlacedItem MountedItem => PrimaryMount ?? SecondaryMount;
        public bool IsMounted => AttachedTo != null && AllowedSurfaces != SurfaceType.None;

        internal bool UsesSecondSlot(FurnitureKind kind, Vector2Int tile) =>
            Surface == SurfaceType.WallShelf ? tile != Placement.Area.min :
            Surface == SurfaceType.Desk && kind != FurnitureKind.Computer;

        internal void UpdateMounts()
        {
            if (PrimaryMount != null) PrimaryMount.AnchorOn(Placement.SurfaceAnchor);
            if (SecondaryMount != null)
                SecondaryMount.AnchorOn(Surface == SurfaceType.WallShelf
                    ? Placement.SurfaceAnchor.Shift(Placement.Area.size - Vector2Int.one)
                    : Placement.SurfaceAnchor);
        }

        internal virtual void AnchorOn(FloorPlacement anchor) => Placement = anchor;

        public PlacedItem ConnectedDesk => AttachedTo?.Kind == FurnitureKind.Desk ? AttachedTo : null;
        public PlacedItem ConnectedChair { get; internal set; }
        public PlacedItem ConnectedComputer => PrimaryMount?.Kind == FurnitureKind.Computer ? PrimaryMount : null;

        // OccupiedArea identifies the tiles that pick up this piece. GroupArea is the
        // complete footprint that must stay on one side of a wall.
        public virtual RectInt OccupiedArea => AllowedSurfaces == SurfaceType.None ? Placement.Area : default;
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
        public override FurnitureKind Kind => FurnitureKind.Chair;
        public override RectInt OccupiedArea => ConnectedDesk == null
            ? Placement.Area : new DeskLayout(ConnectedDesk.Placement).ChairRow;
        public override RectInt GroupArea => ConnectedDesk?.GroupArea ?? OccupiedArea;

        public ChairItem(string assetId, decimal price, FloorPlacement placement)
            : base(assetId, price, placement) { }
    }
}
