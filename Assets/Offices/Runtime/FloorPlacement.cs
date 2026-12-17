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

    public sealed class PlacedItem
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string AssetId { get; }
        public decimal PurchasePrice { get; }
        public FloorPlacement Placement { get; internal set; }

        internal PlacedItem(string assetId, decimal purchasePrice, FloorPlacement placement)
        {
            AssetId = assetId;
            PurchasePrice = purchasePrice;
            Placement = placement;
        }
    }
}
