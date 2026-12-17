using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class DeskConnectionTests
    {
        TileGrid grid;
        static FloorPlacement Desk(int x, int z, int degrees = 0) =>
            new FloorPlacement(new Vector2Int(x, z), new Vector2Int(2, 1), degrees);
        static FloorPlacement Chair(int x, int z) =>
            new FloorPlacement(new Vector2Int(x, z), Vector2Int.one);

        [SetUp]
        public void SetUp() => grid = new TileGrid(8, 8);

        PlacedItem AddDesk(int x, int z, int degrees = 0)
        {
            Assert.IsTrue(grid.TryPlace("Walnut", 300m, Desk(x, z, degrees), out var item, FurnitureKind.Desk));
            return item;
        }

        PlacedItem AddChair(int x, int z)
        {
            Assert.IsTrue(grid.TryPlace("Clerk", 80m, Chair(x, z), out var item, FurnitureKind.Chair));
            return item;
        }

        void AssertPair(PlacedItem desk, PlacedItem chair)
        {
            Assert.AreSame(desk, chair.ConnectedDesk);
            Assert.AreSame(chair, desk.ConnectedChair);
            Assert.AreEqual(new Vector2Int(2, 2), desk.GroupArea.size);
            Assert.AreEqual(desk.GroupArea, chair.GroupArea);
            Assert.AreEqual(Vector2Int.one, chair.Placement.Size);
            Assert.AreEqual((desk.Placement.Rotation + 180) % 360, chair.Placement.Rotation);
            foreach (var cell in desk.GroupArea.allPositionsWithin)
                Assert.AreSame(desk.Placement.Area.Contains(cell) ? desk : chair, grid.ItemAt(cell));
        }

        [TestCase(0, 3, 4, 2, 1)]
        [TestCase(90, 4, 3, 1, 2)]
        [TestCase(180, 3, 2, 2, 1)]
        [TestCase(270, 2, 3, 1, 2)]
        public void EitherDeskTileConnectsOnTheCorrectSide(int angle, int x, int z, int width, int height)
        {
            var desk = AddDesk(3, 3, angle);
            var row = new RectInt(x, z, width, height);
            foreach (var tile in desk.Placement.Area.allPositionsWithin)
            {
                var plan = grid.Plan(FurnitureKind.Chair, Chair(tile.x, tile.y));
                Assert.IsTrue(plan.Valid);
                Assert.AreSame(desk, plan.TargetDesk);
                Assert.IsNull(desk.ConnectedChair);
                Assert.IsTrue(grid.IsFree(row));

                var chair = AddChair(tile.x, tile.y);
                AssertPair(desk, chair);
                Assert.AreEqual(row, chair.OccupiedArea);
                Assert.AreEqual(desk.GroupArea.center, new DeskLayout(desk.Placement).ChairCenter);
                Assert.AreEqual(380m, grid.AssetCost);
                Assert.IsFalse(grid.TryPlace("Second", 80m, Chair(tile.x, tile.y), out _, FurnitureKind.Chair));
                Assert.IsFalse(grid.TryPlace("Box", 5m, Chair(x, z), out _));
                Assert.IsTrue(grid.TryRemove(chair));
                Assert.IsNull(desk.ConnectedChair);
                Assert.IsTrue(grid.IsFree(row));
                Assert.AreEqual(300m, grid.AssetCost);
            }
        }

        [Test]
        public void AdjacencyDoesNotConnectButDraggingOntoTheDeskCanReuseAFrontTile()
        {
            var desk = AddDesk(2, 2);
            var chair = AddChair(2, 3);
            Assert.IsNull(chair.ConnectedDesk);
            Assert.IsNull(grid.ItemAt(new Vector2Int(3, 3)));
            var blocker = AddChair(3, 3);
            Assert.IsFalse(grid.TryMove(chair, Chair(2, 2)));
            Assert.IsNull(chair.ConnectedDesk);
            Assert.IsTrue(grid.TryRemove(blocker));
            Assert.IsTrue(grid.TryMove(chair, Chair(3, 2)));
            AssertPair(desk, chair);
            Assert.IsTrue(grid.TryMove(chair, Chair(3, 3)));
            Assert.IsNull(desk.ConnectedChair);
            Assert.IsNull(chair.ConnectedDesk);
            Assert.IsNull(grid.ItemAt(new Vector2Int(2, 3)));
            Assert.AreSame(chair, grid.ItemAt(new Vector2Int(3, 3)));
            Assert.AreEqual(380m, grid.AssetCost);
        }

        [TestCase(0, 1, 7)]
        [TestCase(90, 7, 1)]
        [TestCase(180, 1, 0)]
        [TestCase(270, 0, 1)]
        public void EdgeCannotPartiallyReserveOrDetach(int angle, int x, int z)
        {
            var edge = AddDesk(x, z, angle);
            Assert.IsFalse(grid.TryPlace("Clerk", 80m, Chair(x, z), out _, FurnitureKind.Chair));
            var desk = AddDesk(3, 3);
            var chair = AddChair(3, 3);
            Assert.IsFalse(grid.TryMove(chair, Chair(x, z)));
            Assert.IsFalse(grid.TryMove(chair, Chair(-1, 2)));
            AssertPair(desk, chair);
            Assert.IsNull(edge.ConnectedChair);
            Assert.AreEqual(680m, grid.AssetCost);
        }

        [Test]
        public void MovingAndRotatingReserveBothRowsOrChangeNothing()
        {
            var desk = AddDesk(3, 3);
            var chair = AddChair(4, 3);
            var original = desk.GroupArea;
            var pivot = new Vector2Int(4, 3);
            for (int i = 1; i <= 4; i++)
            {
                Assert.IsTrue(grid.TryMove(desk, desk.Placement.RotateClockwise(pivot)));
                AssertPair(desk, chair);
                Assert.AreEqual(i * 90 % 360, desk.Placement.Rotation);
            }
            Assert.AreEqual(original, desk.GroupArea);
            var blocker = AddChair(5, 4);
            Assert.IsFalse(grid.TryMove(desk, desk.Placement.RotateClockwise(pivot)));
            Assert.IsFalse(grid.TryMove(desk, Desk(4, 3)));
            Assert.IsFalse(grid.TryMove(desk, Desk(0, 7)));
            Assert.AreEqual(original, desk.GroupArea);
            AssertPair(desk, chair);
            Assert.IsTrue(grid.TryRemove(blocker));
            Assert.IsTrue(grid.TryMove(desk, Desk(4, 3)));
            AssertPair(desk, chair);
            Assert.IsTrue(grid.IsFree(new RectInt(3, 3, 1, 2)));
            Assert.AreEqual(380m, grid.AssetCost);
        }

        [Test]
        public void TransferAndDeskRemovalPreserveTheChair()
        {
            var first = AddDesk(1, 1);
            var second = AddDesk(5, 5);
            var chair = AddChair(1, 1);
            var other = AddChair(5, 5);
            Assert.IsFalse(grid.TryMove(chair, Chair(6, 5)));
            AssertPair(first, chair);
            AssertPair(second, other);
            Assert.IsTrue(grid.TryRemove(other));
            Assert.IsTrue(grid.TryMove(chair, Chair(6, 5)));
            AssertPair(second, chair);
            Assert.IsNull(first.ConnectedChair);
            Assert.IsTrue(grid.IsFree(new RectInt(1, 2, 2, 1)));
            Assert.IsTrue(grid.TryRemove(second));
            Assert.IsNull(chair.ConnectedDesk);
            Assert.AreSame(chair, grid.ItemAt(new Vector2Int(5, 6)));
            Assert.IsNull(grid.ItemAt(new Vector2Int(6, 6)));
            Assert.AreEqual(380m, grid.AssetCost);
        }
    }
}
