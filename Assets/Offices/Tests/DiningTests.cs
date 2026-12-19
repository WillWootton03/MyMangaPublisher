using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class DiningTests
    {
        static readonly FloorPlacement TablePose = new(new Vector2Int(4, 4), new Vector2Int(2, 2));
        static FloorPlacement Cell(int x, int z) => new(new Vector2Int(x, z), Vector2Int.one);
        TileGrid grid;
        BuildHistory history;
        PlacedItem table;

        [SetUp]
        public void SetUp()
        {
            grid = new TileGrid(12, 12);
            history = grid.StartBuildHistory();
            Assert.True(grid.TryPlace("table", 200, TablePose, out table, FurnitureKind.DiningTable));
        }

        PlacedItem Attach(int side)
        {
            Assert.True(grid.TryPlace("seat", 60, TablePose.SurfaceAnchor, out var chair,
                FurnitureKind.DiningChair, slot: side));
            return chair;
        }

        [TestCase(0)]
        [TestCase(90)]
        [TestCase(180)]
        [TestCase(270)]
        public void TwoPointsWithinOneCellChooseDifferentSidesEvenAfterRotation(int rotation)
        {
            var pose = new FloorPlacement(TablePose.Area.min, TablePose.Size, rotation);
            Assert.True(grid.TryMove(table, pose));
            var towardTop = SeatLayout.NearestSide(pose, new Vector2(5.1f, 5.4f));
            var towardRight = SeatLayout.NearestSide(pose, new Vector2(5.4f, 5.1f));
            Assert.AreNotEqual(towardTop, towardRight);
            var north = Attach(towardTop);
            var east = Attach(towardRight);
            Assert.AreEqual(new RectInt(4, 6, 2, 1), north.OccupiedArea);
            Assert.AreEqual(new RectInt(6, 4, 1, 2), east.OccupiedArea);
            Assert.AreEqual(Vector2Int.down, north.Placement.Forward);
            Assert.AreEqual(Vector2Int.left, east.Placement.Forward);
        }

        [Test]
        public void WideAndNarrowTableEdgesFollowTheActualModel()
        {
            var pointer = new Vector2(5.48f, 5.38f);
            Assert.AreEqual(0, SeatLayout.NearestSide(TablePose, pointer, new Vector2(1.39f, .806f)));
            Assert.AreEqual(1, SeatLayout.NearestSide(TablePose, pointer, new Vector2(1.18f, 1.18f)));
        }

        [Test]
        public void FourSeatsLeaveAllCornersFreeAndOccupiedSidesRejectPurchases()
        {
            var corners = new[] { Cell(3, 3), Cell(3, 6), Cell(6, 3), Cell(6, 6) };
            foreach (var corner in corners)
                Assert.True(grid.TryPlace("box", 1, corner, out _));
            for (int side = 0; side < 4; side++)
            {
                var chair = Attach(side);
                Assert.AreSame(chair, table.ChairAt(side));
                Assert.AreSame(table, chair.AttachedTo);
                foreach (var tile in chair.OccupiedArea.allPositionsWithin)
                {
                    Assert.AreSame(chair, grid.ItemAt(tile));
                    Assert.False(grid.TryPlace("box", 1, Cell(tile.x, tile.y), out _));
                }
                Assert.False(grid.TryPlace("fifth", 60, Cell(4, 4), out _, FurnitureKind.DiningChair, slot: side));
            }
            Assert.False(grid.TryPlace("extra", 60, Cell(5, 4), out _, FurnitureKind.DiningChair, slot: 4));
            Assert.AreEqual(444m, grid.AssetCost);
            Assert.True(grid.TryMove(table, new FloorPlacement(TablePose.Area.min, TablePose.Size, 90)));
            for (int side = 0; side < 4; side++)
                Assert.AreEqual((side * 90 + 270) % 360, table.ChairAt(side).Placement.Rotation);
        }

        [TestCase(4, 6)]
        [TestCase(5, 6)]
        public void BothCellsMustBeFreeAndFailedMovesDoNotChangeHistory(int x, int z)
        {
            var chair = Attach(3);
            Assert.True(grid.TryPlace("box", 1, Cell(x, z), out _));
            int before = history.UndoCount;
            Assert.False(grid.TryMove(chair, Cell(4, 4), slot: 0));
            Assert.False(grid.TryMove(table, new FloorPlacement(TablePose.Area.min, TablePose.Size, 90)));
            Assert.False(grid.TryMove(table, TablePose.Shift(Vector2Int.left * 4)));
            Assert.AreEqual(before, history.UndoCount);
            Assert.AreSame(chair, table.ChairAt(3));
            Assert.AreEqual(TablePose, table.Placement);
            Assert.AreSame(chair, grid.ItemAt(new Vector2Int(3, 5)));
        }

        [Test]
        public void WallsAndDoorApproachesBlockChairRowsInEitherOrder()
        {
            var edge = new WallRun(new Vector2Int(4, 6), new Vector2Int(6, 6));
            Assert.True(grid.TryEditWalls(edge));
            Assert.False(grid.Plan(FurnitureKind.DiningChair, Cell(5, 5), slot: 0).Valid);
            Assert.True(history.Undo());
            var chair = Attach(0);
            Assert.False(grid.TryEditWalls(edge));
            var doorEdge = new WallRun(new Vector2Int(4, 7), new Vector2Int(6, 7));
            Assert.True(grid.TryEditWalls(doorEdge));
            var face = new WallFace(new Vector2Int(5, 7), true, false);
            Assert.False(grid.CanPlaceDoor(face));
            Assert.True(grid.TryRemove(chair));
            Assert.True(grid.TryEditDoor(face));
            Assert.False(grid.Plan(FurnitureKind.DiningChair, Cell(5, 5), slot: 0).Valid);
            Assert.True(grid.Plan(FurnitureKind.DiningChair, Cell(5, 5), slot: 1).Valid);
        }

        [Test]
        public void MoveOneSeatBetweenSidesTablesAndFloor()
        {
            var chair = Attach(0);
            Assert.True(grid.TryMove(chair, Cell(5, 5), slot: 2));
            Assert.IsNull(table.ChairAt(0));
            Assert.AreSame(chair, table.ChairAt(2));
            Assert.True(grid.TryPlace("other", 200, TablePose.Shift(Vector2Int.right * 4), out var other,
                FurnitureKind.DiningTable));
            Assert.True(grid.TryMove(chair, Cell(8, 4), slot: 3));
            Assert.True(grid.TryMove(chair, Cell(1, 1)));
            Assert.IsNull(chair.AttachedTo);
            Assert.AreEqual(Vector2Int.one, chair.OccupiedArea.size);
            Assert.True(history.Undo());
            Assert.AreSame(chair, other.ChairAt(3));
            Assert.True(history.Undo());
            Assert.AreSame(chair, table.ChairAt(2));
            Assert.IsNull(other.ChairAt(3));
            Assert.True(grid.TryRemove(chair));
            Assert.False(table.HasChairs);
            Assert.True(history.Undo());
            Assert.AreSame(chair, table.ChairAt(2));
        }

        [Test]
        public void TableMovesAndRestoresAllFourSeatsAndOneCenteredAccessory()
        {
            var seats = new[] { Attach(0), Attach(1), Attach(2), Attach(3) };
            Assert.True(grid.TryPlace("mug", 40, Cell(4, 4), out var mug, FurnitureKind.SurfaceItem));
            Assert.True(grid.TryMove(table, TablePose.Shift(Vector2Int.right)));
            Assert.IsNull(grid.ItemAt(new Vector2Int(3, 5)));
            Assert.AreSame(seats[3], grid.ItemAt(new Vector2Int(4, 5)));
            Assert.True(grid.TryRemove(table));
            Assert.Zero(grid.AssetCost);
            Assert.True(history.Undo());
            Assert.AreEqual(480m, grid.AssetCost);
            Assert.AreSame(table, mug.AttachedTo);
            for (int i = 0; i < seats.Length; i++)
            {
                Assert.AreSame(seats[i], table.ChairAt(i));
                foreach (var tile in seats[i].OccupiedArea.allPositionsWithin)
                    Assert.AreSame(seats[i], grid.ItemAt(tile));
            }
            Assert.True(history.Redo());
            Assert.Zero(grid.AssetCost);
        }

        [Test]
        public void DiningTableHasItsOwnCenteredSlotAndRejectsASecondItemOnAnyTile()
        {
            var catalogue = Resources.Load<BuildCatalogue>("BuildCatalogue");
            var layout = catalogue.surfaceSlots;
            CollectionAssert.AreEqual(new[] { Vector3.zero }, layout.For(SurfaceType.DiningTable));
            Assert.AreEqual(2, layout.For(SurfaceType.Table).Length);
            Assert.AreEqual(2, layout.For(SurfaceType.CoffeeTable).Length);
            var mug = System.Array.Find(catalogue.items, e => e.label == "Coffee mug");
            for (int i = 0; i < 4; i++) Attach(i);
            Assert.AreEqual(SurfaceType.DiningTable, table.Surface);
            Assert.False(grid.TryPlace("other", 40, Cell(4, 4), out _, FurnitureKind.SurfaceItem,
                surfaces: SurfaceType.Table));
            Assert.True(grid.TryPlace("mug", 40, Cell(4, 4), out var item, mug.propKind, surfaces: mug.allowedSurfaces));
            foreach (var cell in table.OccupiedArea.allPositionsWithin)
                Assert.False(grid.TryPlace("second", 40, Cell(cell.x, cell.y), out _, mug.propKind, surfaces: mug.allowedSurfaces));
            Assert.AreSame(item, table.PrimaryMount);
            Assert.True(grid.TryRemove(item));
            Assert.True(grid.TryPlace("new", 40, Cell(5, 5), out _, FurnitureKind.SurfaceItem));
        }

        [Test]
        public void DiningCardsAreSeparateFromDesksAndMeetingSets()
        {
            var book = Resources.Load<BuildCatalogue>("BuildCatalogue");
            var tables = System.Array.Find(book.items, e => e.propKind == FurnitureKind.DiningTable);
            var chairs = System.Array.Find(book.items, e => e.propKind == FurnitureKind.DiningChair);
            Assert.True(tables.Matches(BuildRoom.Dining, BuildCategory.Tables));
            Assert.True(chairs.Matches(BuildRoom.Dining, BuildCategory.Seating));
            Assert.AreEqual(11, tables.ChoiceCount);
            Assert.AreEqual(11, chairs.ChoiceCount);
            Assert.False(grid.TryPlace("office", 80, Cell(4, 4), out _, FurnitureKind.Chair));
            Assert.True(grid.TryPlace("desk", 300, new FloorPlacement(new Vector2Int(7, 7), new Vector2Int(2, 1)),
                out _, FurnitureKind.Desk));
            Assert.False(grid.TryPlace("dining", 60, Cell(7, 7), out _, FurnitureKind.DiningChair));
        }
    }
}
