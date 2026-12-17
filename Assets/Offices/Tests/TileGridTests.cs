using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class TileGridTests
    {
        [Test]
        public void All400CentersResolveToDifferentFreeTiles()
        {
            var grid = new TileGrid(20, 20);
            for (int z = 0; z < 20; z++)
            for (int x = 0; x < 20; x++)
            {
                Assert.IsTrue(grid.TryGetTile(new Vector2(x + .5f, z + .5f), out var tile));
                Assert.AreEqual(new Vector2Int(x, z), tile);
                Assert.IsTrue(grid.IsFree(new RectInt(x, z, 1, 1)));
            }
        }

        [TestCase(-.001f, 5)]
        [TestCase(5, -.001f)]
        [TestCase(20, 5)]
        [TestCase(5, 20)]
        public void NeverClampOutsidePointsToEdgeCells(float x, float z)
        {
            var grid = new TileGrid(20, 20);
            Assert.IsFalse(grid.TryGetTile(new Vector2(x, z), out _));
        }

        [Test]
        public void GridLinesBelongToTheTileThatStartsThere()
        {
            var grid = new TileGrid(20, 20);
            Assert.IsTrue(grid.TryGetTile(Vector2.zero, out var tile));
            Assert.AreEqual(Vector2Int.zero, tile);
            Assert.IsTrue(grid.TryGetTile(new Vector2(19, 19.999f), out tile));
            Assert.AreEqual(new Vector2Int(19, 19), tile);
        }

        [Test]
        public void InvalidOrOverlappingAreasCannotPartlyChangeTheGrid()
        {
            var grid = new TileGrid(3, 5);
            var edge = new RectInt(2, 3, 1, 2);
            Assert.IsFalse(grid.IsFree(new RectInt(0, 0, 0, 1)));
            Assert.IsFalse(grid.IsFree(new RectInt(0, 0, 1, -1)));
            Assert.IsFalse(grid.IsFree(new RectInt(2, 3, 2, 1)));
            Assert.IsFalse(grid.IsFree(new RectInt(2, 4, 1, 2)));
            Assert.IsTrue(grid.TryPlace("Desk", 300m, new FloorPlacement(edge.position, edge.size), out var desk));
            Assert.IsFalse(grid.TryPlace("Desk", 300m, Desk(1, 4), out _));
            Assert.IsTrue(grid.IsFree(new RectInt(1, 4, 1, 1)));
            Assert.IsFalse(grid.TryMove(desk, new FloorPlacement(new Vector2Int(2, 3), new Vector2Int(1, 3))));
            Assert.IsFalse(grid.IsFree(edge));
            Assert.IsTrue(grid.TryRemove(desk));
            Assert.IsTrue(grid.IsFree(new RectInt(0, 0, 3, 5)));
        }

        static FloorPlacement Desk(int x, int z, int rotation = 0) =>
            new FloorPlacement(new Vector2Int(x, z), new Vector2Int(2, 1), rotation);

        [TestCase(0)]
        [TestCase(90)]
        [TestCase(180)]
        [TestCase(270)]
        public void OnlyAcceptBothTilesInsideTheFloor(int rotation)
        {
            var grid = new TileGrid(20, 20);
            for (int x = -1; x <= 20; x++)
            for (int z = -1; z <= 20; z++)
            {
                var pose = Desk(x, z, rotation);
                var first = new Vector2Int(x, z);
                var second = first + (rotation % 180 == 0 ? Vector2Int.right : Vector2Int.up);
                bool fits = x >= 0 && z >= 0 && second.x < 20 && second.y < 20;
                Assert.AreEqual(fits, grid.TryPlace("Desk", 300m, pose, out var desk));
                if (!fits) continue;
                Assert.AreSame(desk, grid.ItemAt(first));
                Assert.AreSame(desk, grid.ItemAt(second));
                Assert.IsTrue(grid.TryRemove(desk));
            }
            Assert.AreEqual(0m, grid.AssetCost);
            Assert.IsTrue(grid.IsFree(new RectInt(0, 0, 20, 20)));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void RotateClockwiseAroundEitherTile(int end)
        {
            var pose = Desk(8, 8);
            var pivot = new Vector2Int(8 + end, 8);
            var offset = end == 0 ? Vector2Int.right : Vector2Int.left;
            for (int i = 1; i <= 4; i++)
            {
                pose = pose.RotateClockwise(pivot);
                offset = new Vector2Int(offset.y, -offset.x);
                Assert.AreEqual(i * 90 % 360, pose.Rotation);
                Assert.IsTrue(pose.Area.Contains(pivot));
                Assert.IsTrue(pose.Area.Contains(pivot + offset));
            }
            Assert.AreEqual(Desk(8, 8).Area, pose.Area);
        }

        [Test]
        public void MovingReusesOwnCellsButNeverAnotherDesk()
        {
            var grid = new TileGrid(20, 20);
            Assert.IsTrue(grid.TryPlace("Desk", 300m, Desk(1, 1), out var a));
            Assert.IsTrue(grid.TryPlace("Desk", 300m, Desk(4, 1), out var b));
            Assert.IsTrue(grid.TryMove(a, Desk(2, 1)));
            Assert.IsNull(grid.ItemAt(new Vector2Int(1, 1)));
            Assert.IsFalse(grid.TryMove(a, Desk(3, 1)));
            Assert.IsFalse(grid.TryMove(a, Desk(2, 19, 90)));
            Assert.IsFalse(grid.TryMove(b, Desk(2, 1, 90)));
            Assert.AreSame(a, grid.ItemAt(new Vector2Int(2, 1)));
            Assert.AreSame(a, grid.ItemAt(new Vector2Int(3, 1)));
            Assert.AreSame(b, grid.ItemAt(new Vector2Int(4, 1)));
            Assert.AreEqual(600m, grid.AssetCost);
            Assert.IsTrue(grid.TryRemove(a));
            Assert.IsFalse(grid.TryRemove(a));
            Assert.IsFalse(grid.TryMove(a, Desk(9, 9)));
            Assert.AreEqual(300m, grid.AssetCost);
        }

        [TestCase(0, 0)]
        [TestCase(0, 19)]
        [TestCase(19, 0)]
        [TestCase(19, 19)]
        public void ChairRotatesInItsSingleCellEvenAtCorners(int x, int z)
        {
            var grid = new TileGrid(20, 20);
            var tile = new Vector2Int(x, z);
            var pose = new FloorPlacement(tile, Vector2Int.one);
            Assert.IsTrue(grid.TryPlace("Chair", 80m, pose, out var chair));
            for (int i = 1; i <= 4; i++)
            {
                Assert.IsTrue(grid.TryMove(chair, chair.Placement.RotateClockwise(tile)));
                Assert.AreEqual(i * 90 % 360, chair.Placement.Rotation);
                Assert.AreEqual(pose.Area, chair.Placement.Area);
                Assert.AreSame(chair, grid.ItemAt(tile));
            }
            Assert.AreEqual(80m, grid.AssetCost);
        }

        [Test]
        public void BlockedChairRowPreventsConnectionAndKeepsOriginalCosts()
        {
            var grid = new TileGrid(4, 4);
            var seat = new FloorPlacement(new Vector2Int(1, 0), Vector2Int.one);
            Assert.IsTrue(grid.TryPlace("Desk", 300m, Desk(1, 1), out var desk, FurnitureKind.Desk));
            Assert.IsTrue(grid.TryPlace("Chair", 80m, seat, out var chair, FurnitureKind.Chair));
            Assert.IsFalse(grid.TryPlace("Chair", 80m, seat, out _, FurnitureKind.Chair));
            Assert.IsFalse(grid.TryMove(chair, seat.Shift(Vector2Int.down)));
            Assert.IsTrue(grid.TryPlace("Blocker", 0m, seat.Shift(Vector2Int.up * 2), out var blocker));
            Assert.IsFalse(grid.TryMove(chair, seat.Shift(Vector2Int.up)));
            Assert.IsFalse(grid.TryMove(chair, seat.Shift(Vector2Int.one)));
            Assert.IsTrue(grid.TryRemove(blocker));
            Assert.IsFalse(grid.TryMove(desk, desk.Placement.RotateClockwise(new Vector2Int(1, 1))));
            Assert.IsFalse(grid.TryPlace("Desk", 300m, Desk(0, 0), out _));
            Assert.AreSame(chair, grid.ItemAt(seat.Area.position));
            Assert.AreEqual(380m, grid.AssetCost);

            Assert.IsTrue(grid.TryMove(chair, seat.Shift(Vector2Int.left)));
            Assert.IsTrue(grid.TryMove(desk, Desk(1, 0, 90)));
            Assert.AreEqual(380m, grid.AssetCost);
            Assert.IsTrue(grid.TryRemove(chair));
            Assert.AreEqual(300m, grid.AssetCost);
            Assert.AreSame(desk, grid.ItemAt(seat.Area.position));
        }
    }
}
