using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class RoomPlacementTests
    {
        [TestCase(3, 4, 14)]
        [TestCase(0, 4, 10)]
        [TestCase(0, 0, 7)]
        [TestCase(17, 16, 7)]
        public void WholeSidesReuseTheBuilding(int x, int z, int added)
        {
            var grid = new TileGrid(20, 20);
            var area = new RectInt(x, z, 3, 4);
            var original = grid.RoomAt(area.min);
            Assert.IsTrue(grid.TryEditRoom(area));
            Assert.AreEqual(80 + added, grid.WallCount);
            Assert.AreEqual(added * TileGrid.WallPrice, grid.AssetCost);
            Assert.AreNotSame(original, grid.RoomAt(area.min));
            Assert.AreEqual(12, grid.RoomAt(area.min).Tiles.Count);
            Assert.AreEqual(area, grid.BuiltRoomAt(area.max - Vector2Int.one));
            Assert.IsTrue(grid.TryEditRoom(area, true));
            Assert.AreEqual(400, grid.RoomAt(area.min).Tiles.Count);
            Assert.AreEqual(80, grid.WallCount);
            Assert.AreEqual(0m, grid.AssetCost);
        }

        [Test]
        public void NestedRoomsSelectInnermostAndRestoreFloorOnRemoval()
        {
            var grid = new TileGrid(20, 20);
            var outer = new RectInt(1, 1, 15, 15);
            var middle = new RectInt(3, 3, 10, 10);
            var inner = new RectInt(5, 5, 3, 3);
            Assert.IsTrue(grid.TryEditRoom(outer));
            Assert.IsTrue(grid.TryEditRoom(middle));
            Assert.IsTrue(grid.TryEditRoom(inner));
            Assert.AreEqual(inner, grid.BuiltRoomAt(inner.min));
            Assert.AreEqual(middle, grid.BuiltRoomAt(middle.min));
            Assert.AreEqual(125, grid.RoomAt(outer.min).Tiles.Count);
            Assert.AreEqual(91, grid.RoomAt(middle.min).Tiles.Count);
            Assert.AreEqual(9, grid.RoomAt(inner.min).Tiles.Count);
            Assert.IsFalse(grid.TryEditRoom(new RectInt(4, 4, 2, 2)));
            Assert.IsFalse(grid.TryEditRoom(inner));
            Assert.IsTrue(grid.TryEditRoom(middle, true));
            Assert.AreEqual(outer, grid.BuiltRoomAt(middle.min));
            Assert.AreEqual(inner, grid.BuiltRoomAt(inner.min));
            Assert.AreEqual(216, grid.RoomAt(outer.min).Tiles.Count);
            Assert.AreEqual(72 * TileGrid.WallPrice, grid.AssetCost);
            Assert.IsTrue(grid.TryEditRoom(inner, true));
            Assert.AreEqual(225, grid.RoomAt(outer.min).Tiles.Count);
            Assert.AreEqual(60 * TileGrid.WallPrice, grid.AssetCost);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void NestedRoomCanShareTwoSidesAndEitherRoomCanBeRemoved(bool removeOuter)
        {
            var grid = new TileGrid(20, 20);
            var outer = new RectInt(3, 3, 10, 10);
            var inner = new RectInt(9, 9, 4, 4);
            Assert.IsTrue(grid.TryEditRoom(outer));
            Assert.IsTrue(grid.TryEditRoom(inner));
            Assert.AreEqual(48 * TileGrid.WallPrice, grid.AssetCost);
            Assert.IsTrue(grid.TryEditRoom(removeOuter ? outer : inner, true));
            var kept = removeOuter ? inner : outer;
            Assert.AreEqual(kept, grid.BuiltRoomAt(inner.min));
            Assert.AreEqual(kept, grid.RoomAt(inner.min).Bounds);
            Assert.AreEqual((removeOuter ? 16 : 40) * TileGrid.WallPrice, grid.AssetCost);
            Assert.IsTrue(grid.TryEditRoom(kept, true));
            Assert.AreEqual(80, grid.WallCount);
        }

        [TestCase(4, 4, 5, 5)] // same
        [TestCase(2, 2, 9, 9)] // surrounding
        [TestCase(2, 6, 3, 3)] // partial overlap
        [TestCase(7, 7, 4, 4)]
        [TestCase(19, 2, 2, 3)]
        [TestCase(-1, 0, 3, 3)]
        [TestCase(0, 0, 0, 4)]
        public void BlockedRoomLeavesGridUntouched(int x, int z, int w, int d)
        {
            var grid = new TileGrid(20, 20);
            Assert.IsTrue(grid.TryEditRoom(new RectInt(4, 4, 5, 5)));
            var inside = grid.RoomAt(new Vector2Int(5, 5));
            Assert.IsFalse(grid.TryEditRoom(new RectInt(x, z, w, d)));
            Assert.AreSame(inside, grid.RoomAt(new Vector2Int(5, 5)));
            Assert.AreEqual(100, grid.WallCount);
            Assert.AreEqual(400m, grid.AssetCost);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void PartialSharedWallIsChargedOnceAndRetainsPaint(bool removeFirst)
        {
            var grid = new TileGrid(20, 20);
            var first = new RectInt(2, 5, 4, 3);
            var second = new RectInt(6, 3, 5, 7);
            Assert.IsTrue(grid.TryEditRoom(first));
            var face = new WallFace(new Vector2Int(6, 6), false, true);
            var point = new Vector2(6.04f, 6.5f);
            var finish = new FloorFinish(1, 2);
            grid.WallFinishes.PointAt(point, point, finish, true, false);
            Assert.IsTrue(grid.WallFinishes.Release());
            Assert.IsTrue(grid.TryEditRoom(second));
            Assert.AreEqual(80 + 14 + 24 - 3, grid.WallCount);
            Assert.AreEqual(35 * TileGrid.WallPrice, grid.AssetCost);
            Assert.IsTrue(grid.TryEditRoom(removeFirst ? first : second, true));
            var remaining = removeFirst ? second : first;
            Assert.AreEqual(remaining, grid.RoomAt(remaining.min).Bounds);
            Assert.AreEqual(finish, grid.WallFinishes.At(face));
            Assert.IsTrue(grid.TryEditRoom(remaining, true));
            Assert.AreEqual(0, grid.WallFinishes.At(face).Pattern);
            Assert.AreEqual(80, grid.WallCount);
            Assert.AreEqual(0m, grid.AssetCost);
        }

        [Test]
        public void PreExistingPartitionSurvivesRemovalOfBothRooms()
        {
            var grid = new TileGrid(20, 20);
            var line = new WallRun(new Vector2Int(8, 5), new Vector2Int(8, 8));
            Assert.IsTrue(grid.TryEditWalls(line));
            var left = new RectInt(4, 4, 4, 5);
            var right = new RectInt(8, 4, 4, 5);
            Assert.IsTrue(grid.TryEditRoom(left));
            Assert.IsTrue(grid.TryEditRoom(right));
            Assert.IsFalse(grid.TryEditWalls(line, true));
            Assert.IsTrue(grid.TryEditRoom(left, true));
            Assert.IsTrue(grid.TryEditRoom(right, true));
            Assert.AreEqual(83, grid.WallCount);
            Assert.AreEqual(3 * TileGrid.WallPrice, grid.AssetCost);
            Assert.IsTrue(grid.TryEditWalls(line, true));
        }

        [Test]
        public void RectangleCannotSeparateAConnectedChair()
        {
            var grid = new TileGrid(20, 20);
            var at = new Vector2Int(5, 5);
            var pose = new FloorPlacement(at, new Vector2Int(2, 1));
            Assert.IsTrue(grid.TryPlace("Desk", 300m, pose, out var desk, FurnitureKind.Desk));
            Assert.IsTrue(grid.TryPlace("Chair", 80m, new FloorPlacement(at, Vector2Int.one), out _, FurnitureKind.Chair));
            var chair = desk.ConnectedChair.OccupiedArea;
            int line = Mathf.Max(at.y, chair.y);
            Assert.IsFalse(grid.TryEditRoom(new RectInt(4, line, 4, 4)));
            Assert.IsFalse(grid.TryEditRoom(new RectInt(6, 4, 4, 4)));
            Assert.AreEqual(80, grid.WallCount);
            Assert.AreEqual(380m, grid.AssetCost);
            Assert.IsTrue(grid.TryEditRoom(new RectInt(4, 3, 4, 6)));
        }

        [Test]
        public void AdjacentRoomsCanMeetAtOnePoint()
        {
            var grid = new TileGrid(20, 20);
            for (int i = 0; i < 4; i++)
                Assert.IsTrue(grid.TryEditRoom(new RectInt(3 + 3 * (i % 2), 3 + 3 * (i / 2), 3, 3)));
            Assert.AreEqual(80 + 36, grid.WallCount);
            for (int i = 0; i < 4; i++)
                Assert.AreEqual(9, grid.RoomAt(new Vector2Int(3 + 3 * (i % 2), 3 + 3 * (i / 2))).Tiles.Count);
        }

        [TestCase(0, -100, false, false, true, false)]
        [TestCase(9.9f, -100, false, false, true, false)]
        [TestCase(10, -100, false, true, true, false)]
        [TestCase(41.42f, -100, false, true, true, false)] // Halfway through a 45-degree turn
        [TestCase(-100, -10, true, false, true, false)]
        [TestCase(-10, 100, true, false, false, true)]
        [TestCase(60, -100, false, true, true, false)]
        [TestCase(-100, -100, true, false, true, false)]
        [TestCase(100, 60, false, true, false, true)]
        [TestCase(-100, 0, true, false, false, false)]
        [TestCase(0, 100, false, false, false, true)]
        [TestCase(0, 0, false, false, false, false)]
        public void OnlyNearSidesDisappearInRaisedModes(float x, float z, bool west, bool east, bool south, bool north)
        {
            foreach (var mode in new[] { WallMode.All, WallMode.Exterior, WallMode.Down })
            {
                var view = new WallVisibility(mode, new Vector2(x, z), 20, 20);
                float Outer(bool hidden) => mode == WallMode.Down ? WallVisibility.Lowered : hidden ? 0 : 2.4f;
                Assert.AreEqual(Outer(west), view.HeightAt(false, 0, 20, 20));
                Assert.AreEqual(Outer(east), view.HeightAt(false, 20, 20, 20));
                Assert.AreEqual(Outer(south), view.HeightAt(true, 0, 20, 20));
                Assert.AreEqual(Outer(north), view.HeightAt(true, 20, 20, 20));
                Assert.AreEqual(mode == WallMode.All ? 2.4f : WallVisibility.Lowered, view.HeightAt(true, 10, 20, 20));
            }
        }

        [Test]
        public void HiddenAndLoweredWallPickingMatchesTheVisibleMesh()
        {
            var grid = new TileGrid(20, 20);
            Assert.IsTrue(grid.TryEditRoom(new RectInt(5, 4, 5, 4)));
            var paint = grid.WallFinishes;
            var view = new WallVisibility(WallMode.Exterior, new Vector2(0, -40), 20, 20);
            var top = new Vector2(6.5f, -1f);
            var ground = new Vector2(6.5f, 4.2f);
            Assert.IsNull(paint.Pick(top, ground));
            Assert.AreEqual(new WallFace(new Vector2Int(6, 4), true, false), paint.Pick(top, ground, view));
            Assert.IsNull(paint.Pick(top, new Vector2(6.5f, 6f), view));
            Assert.IsNull(paint.Pick(top, new Vector2(6.5f, .1f), view));
            Assert.AreEqual(new WallFace(new Vector2Int(6, 20), true, false),
                paint.Pick(new Vector2(6.5f, 18f), new Vector2(6.5f, 22f), view));
        }
    }
}
