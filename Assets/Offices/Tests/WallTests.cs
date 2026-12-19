using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class WallTests
    {
        static WallRun Line(int x, int z, int endX, int endZ) =>
            new WallRun(new Vector2Int(x, z), new Vector2Int(endX, endZ));

        // This test assembly can introduce an item without changing the production grid.
        sealed class Bookshelf : PlacedItem
        {
            public Bookshelf(int x, int z) : base("Shelf", 120m,
                new FloorPlacement(new Vector2Int(x, z), new Vector2Int(3, 1))) { }
        }

        [TestCase(20, 20)]
        [TestCase(5, 3)]
        [TestCase(1, 1)]
        public void ExteriorIsIncludedAndLeavesFloorFree(int width, int depth)
        {
            var grid = new TileGrid(width, depth);
            Assert.AreEqual(2 * (width + depth), grid.WallCount);
            for (int x = 0; x < width; x++)
            {
                Assert.IsTrue(grid.HasWall(new Vector2Int(x, 0), true));
                Assert.IsTrue(grid.HasWall(new Vector2Int(x, depth), true));
            }
            for (int z = 0; z < depth; z++)
            {
                Assert.IsTrue(grid.HasWall(new Vector2Int(0, z), false));
                Assert.IsTrue(grid.HasWall(new Vector2Int(width, z), false));
            }
            Assert.IsTrue(grid.IsFree(new RectInt(0, 0, width, depth)));
            Assert.IsFalse(grid.TryEditWalls(Line(0, depth, width, depth), true));
            Assert.IsFalse(grid.TryEditWalls(Line(width, 0, width, depth), true));
            Assert.AreEqual(0m, grid.AssetCost);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void EveryParallelGridLineCanBeBuiltInEitherDirection(bool horizontal)
        {
            var grid = new TileGrid(20, 20);
            for (int i = 1; i < 20; i++)
                Assert.IsTrue(grid.TryEditWalls(horizontal ? Line(0, i, 20, i) : Line(i, 20, i, 0)));
            Assert.AreEqual(460, grid.WallCount);
            Assert.AreEqual(380 * 20m, grid.AssetCost);
            for (int x = 0; x < 20; x++)
            for (int z = 0; z < 20; z++)
                Assert.IsTrue(grid.IsFree(new RectInt(x, z, 1, 1)));
        }

        static void AssertRejected(TileGrid grid, WallRun run)
        {
            int before = grid.WallCount;
            decimal cost = grid.AssetCost;
            Assert.AreEqual(0, grid.WallChanges(run));
            Assert.IsFalse(grid.TryEditWalls(run));
            Assert.AreEqual(before, grid.WallCount);
            Assert.AreEqual(cost, grid.AssetCost);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AnyOverlapRejectsTheWholeLineButEndToEndExtensionsWork(bool horizontal)
        {
            var grid = new TileGrid(8, 8);
            WallRun Run(int a, int b) => horizontal ? Line(a, 4, b, 4) : Line(4, a, 4, b);
            Assert.IsTrue(grid.TryEditWalls(Run(2, 5)));
            AssertRejected(grid, Run(5, 2));
            AssertRejected(grid, Run(3, 4));
            AssertRejected(grid, Run(0, 3));
            AssertRejected(grid, Run(8, 4));
            AssertRejected(grid, Run(0, 8));
            Assert.IsTrue(grid.TryEditWalls(Run(2, 0)));
            Assert.IsTrue(grid.TryEditWalls(Run(5, 8)));
            Assert.AreEqual(160m, grid.AssetCost);
            Assert.IsTrue(grid.TryEditWalls(Run(1, 3), true));
            Assert.IsTrue(grid.TryEditWalls(Run(0, 8), true));
            Assert.AreEqual(0m, grid.AssetCost);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void CanMeetButNeverCrossEvenWithTwoSeparateStrokes(bool horizontal)
        {
            var grid = new TileGrid(8, 8);
            WallRun Run(int a, int b) => horizontal ? Line(a, 4, b, 4) : Line(4, a, 4, b);
            Assert.IsTrue(grid.TryEditWalls(horizontal ? Line(4, 0, 4, 8) : Line(0, 4, 8, 4)));
            AssertRejected(grid, Run(8, 0));
            AssertRejected(grid, Run(3, 5));
            Assert.IsTrue(grid.TryEditWalls(Run(0, 4)));
            AssertRejected(grid, Run(4, 8));
            Assert.IsTrue(grid.TryEditWalls(Run(0, 4), true));
            Assert.IsTrue(grid.TryEditWalls(Run(8, 4)));
            AssertRejected(grid, Run(0, 4));
            Assert.AreEqual(240m, grid.AssetCost);
        }

        [Test]
        public void CornerAndTJointCanBeBuiltInEitherOrder()
        {
            var grid = new TileGrid(8, 8);
            Assert.IsTrue(grid.TryEditWalls(Line(2, 2, 2, 4)));
            Assert.IsTrue(grid.TryEditWalls(Line(2, 2, 5, 2)));
            Assert.IsTrue(grid.TryEditWalls(Line(0, 4, 8, 4)));
            AssertRejected(grid, Line(2, 0, 2, 5));
            Assert.AreEqual(260m, grid.AssetCost);
        }

        [TestCase(0)]
        [TestCase(90)]
        [TestCase(180)]
        [TestCase(270)]
        public void AllFourInternalEdgesStayBlockedAfterMovingAndRotatingAConnectedPair(int rotation)
        {
            var grid = new TileGrid(12, 12);
            var start = new Vector2Int(1, 1);
            var desk = new DeskItem("Desk", 300m, new FloorPlacement(start, new Vector2Int(2, 1)));
            var chair = new ChairItem("Chair", 80m, new FloorPlacement(start, Vector2Int.one));
            Assert.IsTrue(grid.TryPlace(desk));
            Assert.IsTrue(grid.TryPlace(chair));
            Assert.IsTrue(grid.TryMove(desk, new FloorPlacement(new Vector2Int(5, 5), desk.Placement.Size, rotation)));
            var area = desk.GroupArea;
            Assert.AreEqual(Vector2Int.one * 2, area.size);
            int x = area.x + 1, z = area.y + 1;
            AssertRejected(grid, Line(x, z - 1, x, z));
            AssertRejected(grid, Line(x, z + 1, x, z));
            AssertRejected(grid, Line(x - 1, z, x, z));
            AssertRejected(grid, Line(x + 1, z, x, z));
            AssertRejected(grid, Line(x, 0, x, 12));
            AssertRejected(grid, Line(12, z, 0, z));
            Assert.IsTrue(grid.TryEditWalls(Line(0, area.y, 12, area.y)));
            AssertRejected(grid, Line(x, 0, x, 12));
            Assert.AreSame(chair, desk.ConnectedChair);
            Assert.AreEqual(620m, grid.AssetCost);
        }

        [Test]
        public void NoPartialStrokeForInvalidEndpoints()
        {
            var grid = new TileGrid(4, 5);
            Assert.IsFalse(grid.TryEditWalls(Line(-1, 3, 3, 3)));
            Assert.IsFalse(grid.TryEditWalls(Line(2, 1, 2, 6)));
            Assert.IsFalse(grid.TryEditWalls(Line(2, 2, 2, 2)));
            Assert.IsFalse(grid.TryEditWalls(Line(1, 1, 2, 2)));
            Assert.AreEqual(18, grid.WallCount);
        }

        [Test]
        public void NewItemTypesAutomaticallyBlockWallsAndRespectThemWhenMoving()
        {
            var grid = new TileGrid(8, 6);
            var shelf = new Bookshelf(1, 2);
            Assert.IsTrue(grid.TryPlace(shelf));
            Assert.IsFalse(new TileGrid(8, 6).TryPlace(shelf));
            Assert.IsFalse(grid.TryEditWalls(Line(3, 0, 3, 6)));
            Assert.IsFalse(grid.HasWall(new Vector2Int(3, 1), false));
            Assert.IsTrue(grid.TryEditWalls(Line(4, 0, 4, 6)));
            Assert.IsFalse(grid.TryPlace(new Bookshelf(3, 4)));
            Assert.IsFalse(grid.TryMove(shelf, shelf.Placement.Shift(Vector2Int.right)));
            Assert.IsTrue(grid.TryEditWalls(Line(0, 3, 4, 3)));
            Assert.IsFalse(grid.TryMove(shelf, shelf.Placement.RotateClockwise(shelf.Placement.Area.position + Vector2Int.right)));
            Assert.AreSame(shelf, grid.ItemAt(new Vector2Int(1, 2)));
            Assert.IsTrue(grid.TryPlace(new Bookshelf(4, 2)));
            Assert.IsTrue(grid.TryRemove(shelf));
            Assert.IsTrue(grid.TryEditWalls(Line(3, 0, 3, 3)));
            Assert.IsFalse(grid.TryPlace(shelf));
        }

        [Test]
        public void WallCannotSplitOrSnapThroughAConnectedGroup()
        {
            var grid = new TileGrid(8, 6);
            var tile = new Vector2Int(1, 1);
            var pose = new FloorPlacement(tile, new Vector2Int(2, 1));
            var seat = new FloorPlacement(tile, Vector2Int.one);
            Assert.IsTrue(grid.TryPlace("Desk", 300m, pose, out var desk, FurnitureKind.Desk));
            Assert.IsInstanceOf<DeskItem>(desk);
            Assert.IsFalse(grid.TryEditWalls(Line(2, 0, 2, 6)));
            var split = Line(0, 2, 5, 2);
            Assert.IsTrue(grid.TryEditWalls(split));
            Assert.IsFalse(grid.Plan(FurnitureKind.Chair, seat).Valid);
            Assert.IsFalse(grid.TryPlace("Seat", 80m, seat, out _, FurnitureKind.Chair));
            Assert.IsTrue(grid.TryEditWalls(split, true));
            Assert.IsTrue(grid.TryPlace("Seat", 80m, seat, out var chair, FurnitureKind.Chair));
            Assert.IsInstanceOf<ChairItem>(chair);
            Assert.IsFalse(grid.TryEditWalls(split));
            Assert.IsFalse(grid.TryEditWalls(Line(2, 2, 2, 3)));
            Assert.IsTrue(grid.TryEditWalls(Line(4, 0, 4, 6)));
            Assert.IsFalse(grid.TryMove(desk, pose.Shift(Vector2Int.right * 2)));
            Assert.AreSame(desk, chair.ConnectedDesk);
            Assert.AreEqual(500m, grid.AssetCost);
        }

        [TestCase(2.5f, 3.02f, 2.5f, 3.02f, 2, 3, 3, 3)]
        [TestCase(4.05f, 3.5f, 4.05f, 3.5f, 4, 3, 4, 4)]
        [TestCase(0f, 4f, 20f, 4.1f, 0, 4, 20, 4)]
        [TestCase(3f, 20f, 3.1f, 0f, 3, 0, 3, 20)]
        [TestCase(9.5f, 2f, 5.5f, 2.4f, 5, 2, 10, 2)]
        public void SnapsToOneEdgeOrStraightRun(float x, float z, float endX, float endZ,
            int left, int bottom, int right, int top)
        {
            var run = WallRun.Snap(new Vector2(x, z), new Vector2(endX, endZ));
            Assert.AreEqual(new Vector2Int(left, bottom), run.Start);
            Assert.AreEqual(new Vector2Int(right, top), run.End);
        }
    }
}
