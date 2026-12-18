using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class WindowTests
    {
        TileGrid grid;
        BuildHistory history;

        [SetUp]
        public void SetUp()
        {
            grid = new TileGrid(12, 8);
            history = grid.StartBuildHistory();
        }

        [TestCase(0, 0, true)]
        [TestCase(0, 0, false)]
        [TestCase(11, 8, true)]
        [TestCase(12, 7, false)]
        public void EitherFaceUsesTheSameOuterEdge(int x, int y, bool horizontal)
        {
            var edge = new Vector2Int(x, y);
            var face = new WallFace(edge, horizontal, true);
            var reverse = new WallFace(edge, horizontal, false);
            Assert.IsTrue(grid.TryEditWindow(face));
            Assert.IsFalse(grid.TryEditWindow(reverse));
            Assert.AreEqual(150m, grid.AssetCost);
            Assert.AreEqual(1, grid.WindowCount);
            Assert.IsTrue(grid.HasWall(edge, horizontal));
            Assert.IsTrue(grid.IsFree(new RectInt(0, 0, 12, 8)));
            Assert.AreEqual(1, grid.RoomAt(Vector2Int.zero).WindowCount);
            Assert.IsTrue(grid.TryEditWindow(reverse, true));
            Assert.AreEqual(0m, grid.AssetCost);
            Assert.AreEqual(0, grid.WindowCount);
            Assert.IsTrue(history.Undo());
            Assert.AreEqual(150m, grid.AssetCost);
            Assert.IsTrue(grid.HasWindow(edge, horizontal));
            Assert.IsTrue(history.Redo());
            Assert.IsFalse(grid.HasWindow(edge, horizontal));
        }

        [Test]
        public void RejectsInteriorWallsAndOutOfRangePerimeterCoordinates()
        {
            var room = new RectInt(4, 3, 4, 4);
            Assert.IsTrue(grid.TryEditRoom(room));
            var cost = grid.AssetCost;
            Assert.IsFalse(grid.TryEditWindow(new WallFace(room.min, true, false)));
            Assert.IsFalse(grid.TryEditWindow(new WallFace(room.min, false, true)));
            Assert.IsFalse(grid.TryEditWindow(new WallFace(new Vector2Int(12, 8), true, true)));
            Assert.IsFalse(grid.TryEditWindow(new WallFace(new Vector2Int(0, -1), false, false)));
            Assert.AreEqual(cost, grid.AssetCost);
            Assert.AreEqual(1, history.UndoCount);
        }

        [Test]
        public void DoorAndWindowCannotShareAnEdgeOrMoveThroughEachOther()
        {
            var window = new WallFace(Vector2Int.zero, true, true);
            var door = new WallFace(new Vector2Int(2, 3), false, true);
            Assert.IsTrue(grid.TryEditWalls(new WallRun(door.Origin, door.Origin + Vector2Int.up)));
            var cost = grid.AssetCost;
            int edits = history.UndoCount;
            Assert.IsTrue(grid.TryEditWindow(window));
            Assert.IsFalse(grid.TryEditDoor(window));
            Assert.IsTrue(grid.TryEditDoor(door));
            Assert.IsFalse(grid.TryEditWindow(door));
            Assert.IsFalse(grid.TryMoveDoor(door, window, false));
            Assert.IsFalse(grid.TryMoveWindow(window, door));
            Assert.IsFalse(grid.TryMoveWindow(window, new WallFace(Vector2Int.one, true, true)));
            Assert.AreEqual(cost + 250m, grid.AssetCost);
            Assert.AreEqual(edits + 2, history.UndoCount);
        }

        [TestCase(WallMode.Exterior)]
        [TestCase(WallMode.Down)]
        public void AimingAboveLoweredPartitionCanReachPerimeter(WallMode mode)
        {
            Assert.IsTrue(grid.TryEditRoom(new RectInt(4, 4, 4, 4)));
            var view = new WallVisibility(mode, new Vector2(0, -40), 12, 8);
            var top = new Vector2(5.5f, 3);
            var ground = new Vector2(5.5f, 10);
            var window = grid.WallFinishes.Pick(top, ground, view.ForOpeningPlacement(perimeterOnly: true));
            var door = grid.WallFinishes.Pick(top, ground, view.ForOpeningPlacement());
            Assert.AreEqual(new WallFace(new Vector2Int(5, 8), true, false), window);
            Assert.AreEqual(new WallFace(new Vector2Int(5, 4), true, false), door);
        }

        [Test]
        public void RoomCountIsCappedButAllPhysicalWindowsSurviveRoomEdits()
        {
            var first = new WallFace(Vector2Int.zero, true, true);
            for (int x = 0; x < 4; x++)
                Assert.IsTrue(grid.TryEditWindow(new WallFace(new Vector2Int(x, 0), true, true)));
            Assert.AreEqual(4, grid.WindowCount);
            Assert.AreEqual(3, grid.RoomAt(Vector2Int.zero).WindowCount);
            Assert.AreEqual(600m, grid.AssetCost);
            var room = new RectInt(0, 0, 4, 4);
            Assert.IsTrue(grid.TryEditRoom(room));
            var inside = grid.RoomAt(room.min);
            var outside = grid.RoomAt(room.max);
            Assert.AreEqual(3, inside.WindowCount);
            Assert.AreEqual(0, outside.WindowCount);
            var cost = grid.AssetCost;
            var other = new WallFace(new Vector2Int(12, 6), false, false);
            Assert.IsTrue(grid.TryMoveWindow(first, other));
            Assert.AreEqual(3, inside.WindowCount);
            Assert.AreEqual(1, outside.WindowCount);
            Assert.AreEqual(cost, grid.AssetCost);
            Assert.IsTrue(history.Undo());
            Assert.AreEqual(0, outside.WindowCount);
            Assert.IsTrue(grid.TryEditWindow(first, true));
            Assert.AreEqual(3, inside.WindowCount);
            Assert.IsTrue(grid.TryEditWindow(new WallFace(Vector2Int.right, true, true), true));
            Assert.AreEqual(2, inside.WindowCount);
            Assert.IsTrue(grid.TryEditRoom(room, true));
            Assert.AreEqual(2, grid.RoomAt(room.max).WindowCount);
            Assert.AreEqual(300m, grid.AssetCost);
        }
    }
}
