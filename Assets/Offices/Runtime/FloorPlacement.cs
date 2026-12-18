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

        public Vector2Int Forward => Rotation switch
        {
            0 => Vector2Int.up,
            90 => Vector2Int.right,
            180 => Vector2Int.down,
            _ => Vector2Int.left
        };

        // The taps face local -Z. The standing tile is shared walkable space.
        public Vector2Int TapAccess => Area.min - Forward;

        // Floor surfaces keep a stable grid anchor regardless of the visual offset.
        public FloorPlacement SurfaceAnchor => new FloorPlacement(Area.min, Vector2Int.one, Rotation);

        public FloorPlacement Shift(Vector2Int delta) => new FloorPlacement(Area.position + delta, Size, Rotation);

        public FloorPlacement RotateClockwise(Vector2Int pivot)
        {
            // Rotate the grabbed cell's offset too, so either end stays under the pointer.
            var offset = pivot - Area.position;
            var rotated = new Vector2Int(offset.y, Area.width - 1 - offset.x);
            return new FloorPlacement(pivot - rotated, Size, (Rotation + 90) % 360);
        }
    }

    public enum FurnitureKind { Other, Desk, Chair, Computer, Table, Bookshelf, SurfaceItem, Rug, WallItem,
        FloorPlant, WaterCooler, Bin, MangaRack, DeskPreset, ReceptionDesk,
        CoffeeTable, TVStand, Sofa, ReadingChair, Television }

    [Flags]
    public enum SurfaceType { None = 0, Desk = 1, Table = 2, Bookshelf = 4, WallShelf = 8, ReceptionDesk = 16,
        CoffeeTable = 32, TVStand = 64, Sofa = 128, ReadingChair = 256 }

    // One layout per surface type. Only the occupants belong to individual purchases.
    [Serializable]
    public sealed class SurfaceSlots
    {
        public Vector3[] desk = { DeskLayout.DefaultAccessoryOffset };
        public Vector3[] wallShelf = { new(-.4f, 0, .14f), new(.4f, 0, .14f) };
        public Vector3[] coffeeTable = { new(-.30f, 0, 0), new(.30f, 0, 0) };
        public Vector3[] tvStand = { new(-.54f, 0, 0), new(.54f, 0, 0) };
        public Vector3[] table = { new(-.43f, 0, -.12f), new(.43f, 0, -.12f) };
        public Vector3[] bookshelf = { Vector3.zero };
        public Vector3[] receptionDesk = { new(-.82f, 0, -.07f) };
        public Vector3[] sofa = { new(-.58f, 0, 0), new(.58f, 0, 0) };
        public Vector3[] readingChair = { Vector3.zero };

        public Vector3[] For(SurfaceType type) => type switch
        {
            SurfaceType.Desk => desk,
            SurfaceType.WallShelf => wallShelf,
            SurfaceType.CoffeeTable => coffeeTable,
            SurfaceType.TVStand => tvStand,
            SurfaceType.Table => table,
            SurfaceType.Bookshelf => bookshelf,
            SurfaceType.ReceptionDesk => receptionDesk,
            SurfaceType.Sofa => sofa,
            SurfaceType.ReadingChair => readingChair,
            _ => Array.Empty<Vector3>()
        };
    }

    public static class SurfaceRules
    {
        public static SurfaceType Provides(this FurnitureKind kind) => kind switch
        {
            FurnitureKind.Desk => SurfaceType.Desk,
            FurnitureKind.ReceptionDesk => SurfaceType.ReceptionDesk,
            FurnitureKind.Table => SurfaceType.Table,
            FurnitureKind.CoffeeTable => SurfaceType.CoffeeTable,
            FurnitureKind.TVStand => SurfaceType.TVStand,
            FurnitureKind.Sofa => SurfaceType.Sofa,
            FurnitureKind.ReadingChair => SurfaceType.ReadingChair,
            FurnitureKind.Bookshelf => SurfaceType.Bookshelf,
            _ => SurfaceType.None
        };

        // Any nonempty mask requires a matching host for both purchase and movement.
        public static SurfaceType AllowedSurfaces(this FurnitureKind kind) => kind switch
        {
            FurnitureKind.Computer or FurnitureKind.DeskPreset => SurfaceType.Desk,
            FurnitureKind.SurfaceItem => SurfaceType.Desk | SurfaceType.Table | SurfaceType.Bookshelf |
                SurfaceType.WallShelf | SurfaceType.CoffeeTable | SurfaceType.TVStand,
            _ => SurfaceType.None
        };
    }

    // Attached chairs keep a single-tile anchor for detaching. Reserve the full
    // row in front, and draw the chair halfway between the two rows.
    public readonly struct DeskLayout
    {
        // All workstation models share the same writing height, including those with a hutch.
        public const float DesktopHeight = .76f;
        public RectInt ChairRow { get; }
        public RectInt Footprint { get; }
        public FloorPlacement ChairPose { get; }
        public Vector2 ChairCenter => Footprint.center;

        // From the seated person's perspective, right is local -X and back is -Z.
        internal static readonly Vector3 DefaultAccessoryOffset = new(-.62f, 0, -.20f);
        public static Vector2 AccessoryCenter(FloorPlacement desk)
        {
            var offset = Quaternion.Euler(0, desk.Rotation, 0) * DefaultAccessoryOffset;
            return desk.Area.center + new Vector2(offset.x, offset.z);
        }

        public DeskLayout(FloorPlacement desk)
        {
            var front = desk.Forward;
            ChairRow = new RectInt(desk.Area.position + front, desk.Area.size);
            Footprint = new RectInt(Vector2Int.Min(desk.Area.position, ChairRow.position), Vector2Int.one * 2);
            ChairPose = new FloorPlacement(ChairRow.position, Vector2Int.one, (desk.Rotation + 180) % 360);
        }
    }
}
