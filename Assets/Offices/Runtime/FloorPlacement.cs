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

        // The bowl and cooler taps both face local -Z.
        public Vector2Int InteractionTile => Area.min - Forward;

        // A side wall runs parallel to the direction the user faces.
        internal bool IsSideWall(WallFace face) =>
            face.AdjacentTile == Area.min && face.Horizontal == (Forward.x != 0);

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

    // ID 13 was the retired desk preset. Preserve the serialized values after it.
    public enum FurnitureKind { Other, Desk, Chair, Computer, Table, Bookshelf, SurfaceItem, Rug, WallItem,
        FloorPlant, WaterCooler, Bin, MangaRack, ReceptionDesk = 14,
        CoffeeTable, TVStand, Sofa, ReadingChair, Television, DiningTable, DiningChair, Counter, Oven,
        Fridge, MiniFridge, KitchenSink, Dishwasher, VendingMachine,
        Toilet, ToiletStall, BathroomSink, Shower, BathroomLocker, CeilingLight, Stairs, Elevator }

    [Flags]
    public enum SurfaceType { None = 0, Desk = 1, Table = 2, Bookshelf = 4, WallShelf = 8, ReceptionDesk = 16,
        CoffeeTable = 32, TVStand = 64, Sofa = 128, ReadingChair = 256, DiningTable = 512, Counter = 1024 }

    // One layout per surface type. Only the occupants belong to individual purchases.
    [Serializable]
    public sealed class SurfaceSlots
    {
        public Vector3[] desk = { DeskLayout.DefaultAccessoryOffset };
        public Vector3[] wallShelf = { new(-.4f, 0, .14f), new(.4f, 0, .14f) };
        public Vector3[] coffeeTable = { new(-.30f, 0, 0), new(.30f, 0, 0) };
        public Vector3[] tvStand = { new(-.54f, 0, 0), new(.54f, 0, 0) };
        public Vector3[] table = { new(-.43f, 0, -.12f), new(.43f, 0, -.12f) };
        public Vector3[] counter = { Vector3.zero };
        public Vector3[] kitchenIsland = { new(-.4f, 0, 0), new(.4f, 0, 0) };
        public Vector3[] diningTable = { Vector3.zero };
        public Vector3[] bookshelf = { Vector3.zero };
        public Vector3[] receptionDesk = { new(-.82f, 0, -.07f) };
        public Vector3[] sofa = { new(-.58f, 0, 0), new(.58f, 0, 0) };
        public Vector3[] readingChair = { Vector3.zero };

        public Vector3[] For(SurfaceType type, int width = 1) => type switch
        {
            SurfaceType.Desk => desk,
            SurfaceType.WallShelf => wallShelf,
            SurfaceType.CoffeeTable => coffeeTable,
            SurfaceType.TVStand => tvStand,
            SurfaceType.Table => table,
            SurfaceType.DiningTable => diningTable,
            SurfaceType.Counter => width == 2 ? kitchenIsland : counter,
            SurfaceType.Bookshelf => bookshelf,
            SurfaceType.ReceptionDesk => receptionDesk,
            SurfaceType.Sofa => sofa,
            SurfaceType.ReadingChair => readingChair,
            _ => Array.Empty<Vector3>()
        };
    }

    public static class SurfaceRules
    {
        public static bool FitsKitchenRun(this FurnitureKind kind) => kind is
            FurnitureKind.Counter or FurnitureKind.Oven or
            FurnitureKind.KitchenSink or FurnitureKind.Dishwasher;

        public static bool NeedsFrontAccess(this FurnitureKind kind) =>
            kind is FurnitureKind.WaterCooler or FurnitureKind.Toilet;

        public static bool NeedsUpperClearance(this FurnitureKind kind) =>
            kind is FurnitureKind.Fridge or FurnitureKind.VendingMachine or FurnitureKind.ToiletStall or
                FurnitureKind.Shower or FurnitureKind.BathroomLocker or FurnitureKind.Stairs or FurnitureKind.Elevator;

        public static SurfaceType Provides(this FurnitureKind kind) => kind switch
        {
            FurnitureKind.Desk => SurfaceType.Desk,
            FurnitureKind.ReceptionDesk => SurfaceType.ReceptionDesk,
            FurnitureKind.Table => SurfaceType.Table,
            FurnitureKind.Counter => SurfaceType.Counter,
            FurnitureKind.DiningTable => SurfaceType.DiningTable,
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
            FurnitureKind.Computer => SurfaceType.Desk,
            FurnitureKind.SurfaceItem => SurfaceType.Desk | SurfaceType.Table | SurfaceType.Bookshelf |
                SurfaceType.WallShelf | SurfaceType.CoffeeTable | SurfaceType.TVStand | SurfaceType.DiningTable | SurfaceType.Counter,
            _ => SurfaceType.None
        };
    }

    // Sides are clockwise from local +Z. The chair keeps its side when the table turns.
    public readonly struct SeatLayout
    {
        public const int DiningSides = 4;
        public RectInt ChairRow { get; }
        public RectInt Footprint { get; }
        public FloorPlacement ChairPose { get; }

        public static int NearestSide(FloorPlacement table, Vector2 point, Vector2? topSize = null)
        {
            Vector2 delta = point - table.Area.center;
            // Compare progress toward each edge. A wide table's long edge should
            // remain selectable all the way out toward its corners.
            if (topSize.HasValue)
                delta = Vector2.Scale(delta, new Vector2(topSize.Value.y, topSize.Value.x));
            int worldSide = Mathf.Abs(delta.x) > Mathf.Abs(delta.y)
                ? (delta.x > 0 ? 1 : 3) : (delta.y >= 0 ? 0 : 2);
            return (worldSide - table.Rotation / 90 + DiningSides) % DiningSides;
        }

        public SeatLayout(FloorPlacement host, int side)
        {
            int angle = (host.Rotation + side * 90) % 360;
            var area = host.Area;
            var start = area.min;
            var size = area.size;
            switch (angle)
            {
                case 0: start.y = area.yMax; size.y = 1; break;
                case 90: start.x = area.xMax; size.x = 1; break;
                case 180: start.y--; size.y = 1; break;
                case 270: start.x--; size.x = 1; break;
            }
            ChairRow = new RectInt(start, size);
            var min = Vector2Int.Min(area.min, start);
            Footprint = new RectInt(min, Vector2Int.Max(area.max, ChairRow.max) - min);
            ChairPose = new FloorPlacement(start, Vector2Int.one, (angle + 180) % 360);
        }
    }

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
            var seat = new SeatLayout(desk, 0);
            ChairRow = seat.ChairRow;
            Footprint = seat.Footprint;
            ChairPose = seat.ChairPose;
        }
    }
}
