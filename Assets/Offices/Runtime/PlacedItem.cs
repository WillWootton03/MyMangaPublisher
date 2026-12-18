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
        public string AssetId { get; }
        public decimal PurchasePrice { get; }
        public FloorPlacement Placement { get; internal set; }
        internal TileGrid Owner { get; set; }

        public PlacedItem AttachedTo { get; internal set; }
        public PlacedItem MountedItem { get; internal set; }
        public PlacedItem ConnectedDesk => AttachedTo?.Kind == FurnitureKind.Desk ? AttachedTo : null;
        public PlacedItem ConnectedChair { get; internal set; }
        public PlacedItem ConnectedComputer => MountedItem?.Kind == FurnitureKind.Computer ? MountedItem : null;

        // OccupiedArea identifies the tiles that pick up this piece. GroupArea is the
        // complete footprint that must stay on one side of a wall.
        public virtual RectInt OccupiedArea => Kind.AllowedSurfaces() == SurfaceType.None ? Placement.Area : default;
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
