using System;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Size is the unrotated footprint. Rotation is clockwise in 90-degree steps viewed from above.
    public readonly struct FloorPlacement
    {
        public Vector2Int Size { get; }
        public RectInt Area { get; }
        public int Rotation { get; }

        public FloorPlacement(Vector2Int origin, Vector2Int size, int rotation = 0)
        {
            if (rotation < 0 || rotation >= 360 || rotation % 90 != 0)
                throw new ArgumentOutOfRangeException(nameof(rotation));

            Size = size;
            Rotation = rotation;
            Area = new RectInt(origin, rotation % 180 == 0 ? size : new Vector2Int(size.y, size.x));
        }

        public FloorPlacement Shift(Vector2Int delta) => new FloorPlacement(Area.position + delta, Size, Rotation);

        public FloorPlacement RotateClockwise(Vector2Int pivot)
        {
            // Rotate the grabbed cell's offset too, so either end stays under the pointer.
            var offset = pivot - Area.position;
            var rotated = new Vector2Int(offset.y, Area.width - 1 - offset.x);
            return new FloorPlacement(pivot - rotated, Size, (Rotation + 90) % 360);
        }
    }

    public enum FurnitureKind { Other, Desk, Chair }

    // Attached chairs keep a single-tile anchor for detaching. Reserve the full
    // row in front, and draw the chair halfway between the two rows.
    public readonly struct DeskLayout
    {
        public RectInt ChairRow { get; }
        public RectInt Footprint { get; }
        public FloorPlacement ChairPose { get; }
        public Vector2 ChairCenter => Footprint.center;

        public DeskLayout(FloorPlacement desk)
        {
            Vector2Int front = desk.Rotation switch
            {
                0 => Vector2Int.up,
                90 => Vector2Int.right,
                180 => Vector2Int.down,
                _ => Vector2Int.left
            };
            ChairRow = new RectInt(desk.Area.position + front, desk.Area.size);
            Footprint = new RectInt(Vector2Int.Min(desk.Area.position, ChairRow.position), Vector2Int.one * 2);
            ChairPose = new FloorPlacement(ChairRow.position, Vector2Int.one, (desk.Rotation + 180) % 360);
        }
    }

    public sealed class PlacedItem
    {
        public Guid Id { get; } = Guid.NewGuid();
        public FurnitureKind Kind { get; }
        public string AssetId { get; }
        public decimal PurchasePrice { get; }
        public FloorPlacement Placement { get; internal set; }

        public PlacedItem ConnectedDesk { get; internal set; }
        public PlacedItem ConnectedChair { get; internal set; }
        public RectInt OccupiedArea => ConnectedDesk == null ? Placement.Area : new DeskLayout(ConnectedDesk.Placement).ChairRow;
        public RectInt GroupArea => ConnectedDesk != null ? new DeskLayout(ConnectedDesk.Placement).Footprint :
            ConnectedChair != null ? new DeskLayout(Placement).Footprint : Placement.Area;

        internal PlacedItem(FurnitureKind kind, string assetId, decimal purchasePrice, FloorPlacement placement)
        {
            Kind = kind;
            AssetId = assetId;
            PurchasePrice = purchasePrice;
            Placement = placement;
        }
    }
}
