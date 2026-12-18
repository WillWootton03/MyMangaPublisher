using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class DoorTests
    {
        TileGrid grid;
        BuildHistory history;
        readonly RectInt room = new RectInt(3, 4, 5, 5);

        [SetUp]
        public void SetUp()
        {
            grid = new TileGrid(20, 20);
            history = grid.StartBuildHistory();
        }

        [TestCase(2, 0, true)]
        [TestCase(0, 5, false)]
        [TestCase(19, 20, true)]
        [TestCase(20, 19, false)]
        public void PerimeterRejectsDoorPlacementAndMovementFromEitherSide(int x, int y, bool horizontal)
        {
            var edge = new Vector2Int(x, y);
            var face = new WallFace(edge, horizontal, true);
            var opposite = new WallFace(edge, horizontal, false);
            Assert.IsFalse(grid.CanPlaceDoor(face));
            Assert.IsFalse(grid.TryEditDoor(face));
            Assert.IsFalse(grid.TryEditDoor(opposite));
            Assert.Zero(grid.AssetCost);
            Assert.Zero(history.UndoCount);
            Assert.IsTrue(grid.TryEditRoom(room));
            var inside = new WallFace(room.min, true, true);
            Assert.IsTrue(grid.TryEditDoor(inside));
            var cost = grid.AssetCost;
            Assert.IsFalse(grid.TryMoveDoor(inside, face, true));
            Assert.IsFalse(grid.TryMoveDoor(inside, opposite, false));
            Assert.AreEqual(1, grid.DoorCount);
            Assert.AreEqual(inside, grid.DoorAt(inside).Value.Face);
            Assert.AreEqual(cost, grid.AssetCost);
            Assert.AreEqual(2, history.UndoCount);
        }

        [Test]
        public void InteriorDoorUsesOneEdgeAndOnePurchase()
        {
            Assert.IsTrue(grid.TryEditRoom(room));
            var face = new WallFace(room.min, true, true);
            var opposite = new WallFace(room.min, true, false);
            var main = grid.RoomAt(Vector2Int.zero);
            var cost = grid.AssetCost;
            var walls = grid.WallCount;
            Assert.IsTrue(grid.TryEditDoor(face));
            Assert.IsFalse(grid.TryEditDoor(opposite));
            Assert.AreEqual(1, grid.DoorCount);
            Assert.AreEqual(1, main.DoorCount);
            Assert.AreEqual(cost + 100m, grid.AssetCost);
            Assert.AreEqual(walls, grid.WallCount);
            Assert.AreEqual(2, history.UndoCount);
            Assert.IsTrue(grid.TryEditDoor(opposite, true));
            Assert.IsTrue(grid.HasWall(room.min, true));
            Assert.AreEqual(0, main.DoorCount);
            Assert.AreEqual(cost, grid.AssetCost);
            Assert.IsTrue(history.Undo());
            Assert.IsTrue(grid.HasDoor(room.min, true));
            Assert.IsTrue(history.Redo());
            Assert.IsFalse(grid.HasDoor(room.min, true));
        }

        [TestCase(WallMode.Down, true)]
        [TestCase(WallMode.Down, false)]
        [TestCase(WallMode.Exterior, true)]
        [TestCase(WallMode.Exterior, false)]
        public void DoorPlacementUsesTheWholeLoweredWallWithoutRaisingPaintTargets(WallMode mode, bool horizontal)
        {
            Assert.IsTrue(grid.TryEditRoom(room));
            var view = new WallVisibility(mode, new Vector2(0, -40), 20, 20);
            var top = horizontal ? new Vector2(5.5f, 3) : new Vector2(2, 6.5f);
            var ground = top + (horizontal ? Vector2.up : Vector2.right) * 3;
            var edge = horizontal ? new Vector2Int(5, 4) : new Vector2Int(3, 6);
            Assert.AreEqual(new WallFace(edge, horizontal, false),
                grid.WallFinishes.Pick(top, ground, view.ForOpeningPlacement()));
            Assert.IsNull(grid.WallFinishes.Pick(top, ground, view));
        }

        [Test]
        public void PickingRespectsCutawaysAndOnlyWindowsCanUsePerimeterHits()
        {
            var top = new Vector2(5.5f, 1);
            var ground = new Vector2(5.5f, -2);
            var camera = new Vector2(0, -40);
            var half = new WallVisibility(WallMode.Exterior, camera, 20, 20);
            var down = new WallVisibility(WallMode.Down, camera, 20, 20);
            Assert.IsNull(grid.WallFinishes.Pick(top, ground, half.ForOpeningPlacement()));
            var hit = grid.WallFinishes.Pick(top, ground, down.ForOpeningPlacement());
            Assert.AreEqual(new WallFace(new Vector2Int(5, 0), true, true), hit);
            Assert.IsFalse(grid.CanPlaceDoor(hit.Value));
            Assert.IsTrue(grid.CanPlaceWindow(hit.Value));
        }

        [Test]
        public void MissingWallsAndEmptyRemovalDoNothing()
        {
            Assert.IsFalse(grid.TryEditDoor(new WallFace(new Vector2Int(5, 5), true, true)));
            Assert.IsFalse(grid.TryEditDoor(new WallFace(new Vector2Int(-1, 0), true, false)));
            Assert.IsFalse(grid.TryEditDoor(new WallFace(Vector2Int.zero, true, true), true));
            Assert.Zero(history.UndoCount);
            Assert.Zero(grid.DoorCount);
            Assert.AreEqual(0m, grid.AssetCost);
        }

        [Test]
        public void SharedDoorsCountForBothRoomsWithoutMergingFloorsOrBlockingTiles()
        {
            Assert.IsTrue(grid.TryEditRoom(room));
            var inside = grid.RoomAt(room.min);
            var outside = grid.RoomAt(Vector2Int.zero);
            var cost = grid.AssetCost;
            for (int i = 0; i < 4; i++)
            {
                var edge = room.min + Vector2Int.right * i;
                Assert.IsTrue(grid.TryEditDoor(new WallFace(edge, true, true)));
                Assert.IsTrue(grid.IsFree(new RectInt(edge, Vector2Int.one)));
                Assert.IsTrue(grid.IsFree(new RectInt(edge + Vector2Int.down, Vector2Int.one)));
            }
            Assert.AreEqual(4, inside.DoorCount);
            Assert.AreEqual(4, outside.DoorCount);
            Assert.AreSame(inside, grid.RoomAt(room.min));
            Assert.AreNotSame(inside, outside);
            Assert.AreEqual(25, inside.Tiles.Count);
            Assert.AreEqual(cost + 400m, grid.AssetCost);
            Assert.IsTrue(history.Undo());
            Assert.AreEqual(3, inside.DoorCount);
            Assert.AreEqual(3, outside.DoorCount);
        }

        [Test]
        public void RemovingRoomPreservesSharedDoorAndRestoresOtherDoorAndFinishOnUndo()
        {
            var neighbor = new RectInt(8, 4, 3, 5);
            Assert.IsTrue(grid.TryEditRoom(room));
            Assert.IsTrue(grid.TryEditRoom(neighbor));
            var shared = new WallFace(new Vector2Int(8, 6), false, true);
            var single = new WallFace(new Vector2Int(3, 5), false, true);
            var point = new Vector2(3.05f, 5.5f);
            var paint = grid.WallFinishes;
            paint.PointAt(point, point, new FloorFinish(2, 4), true, false);
            Assert.IsTrue(paint.Release());
            Assert.IsTrue(grid.TryEditDoor(single));
            Assert.IsTrue(grid.TryEditDoor(shared));
            var cost = grid.AssetCost;
            int before = history.UndoCount;
            Assert.IsTrue(grid.TryEditRoom(room, true));
            Assert.AreEqual(1, grid.DoorCount);
            Assert.IsTrue(grid.HasDoor(shared.Origin, false));
            Assert.IsFalse(grid.HasDoor(single.Origin, false));
            Assert.AreEqual(before + 1, history.UndoCount);
            Assert.AreEqual(cost - 15 * TileGrid.WallPrice - TileGrid.DoorPrice, grid.AssetCost);
            Assert.IsTrue(history.Undo());
            Assert.AreEqual(2, grid.RoomAt(room.min).DoorCount);
            Assert.AreEqual(1, grid.RoomAt(neighbor.min).DoorCount);
            Assert.AreEqual(2, paint.At(single).Pattern);
            Assert.AreEqual(cost, grid.AssetCost);
            Assert.IsTrue(history.Redo());
            Assert.AreEqual(1, grid.DoorCount);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void DraggingAcrossTheSameEdgeFlipsOnlyTheHandleAndSupportsUndo(bool horizontal)
        {
            Assert.IsTrue(grid.TryEditRoom(room));
            var cost = grid.AssetCost;
            int edits = history.UndoCount;
            var origin = room.min;
            var face = new WallFace(origin, horizontal, true);
            var reverse = new WallFace(origin, horizontal, false);
            Assert.IsTrue(grid.TryEditDoor(face, handleAtEnd: false));
            Assert.IsFalse(grid.TryEditDoor(reverse, handleAtEnd: true));
            Assert.IsFalse(grid.DoorAt(face).Value.HandleAtEnd);
            Assert.IsTrue(grid.TryMoveDoor(reverse, reverse, true));
            var flipped = grid.DoorAt(face).Value;
            Assert.AreEqual(face, flipped.Face);
            Assert.IsTrue(flipped.HandleAtEnd);
            Assert.AreEqual(1, grid.DoorCount);
            Assert.AreEqual(cost + 100m, grid.AssetCost);
            Assert.AreEqual(edits + 2, history.UndoCount);
            Assert.IsTrue(grid.TryMoveDoor(face, reverse, true));
            Assert.AreEqual(edits + 2, history.UndoCount);
            history.Undo();
            Assert.IsFalse(grid.DoorAt(face).Value.HandleAtEnd);
            history.Redo();
            Assert.IsTrue(grid.DoorAt(face).Value.HandleAtEnd);
            Assert.IsTrue(grid.TryEditDoor(reverse, true));
            history.Undo();
            Assert.IsTrue(grid.DoorAt(face).Value.HandleAtEnd);
        }

        [Test]
        public void MovingToAnotherWallChangesRoomCountsAndRejectsOccupiedOrMissingEdges()
        {
            grid.TryEditRoom(room);
            var first = new WallFace(room.min, true, false);
            var next = new WallFace(new Vector2Int(12, 3), false, true);
            var occupied = new WallFace(new Vector2Int(12, 4), false, true);
            Assert.IsTrue(grid.TryEditWalls(new WallRun(next.Origin, next.Origin + Vector2Int.up * 2)));
            var inside = grid.RoomAt(room.min);
            var outside = grid.RoomAt(Vector2Int.zero);
            Assert.IsTrue(grid.TryEditDoor(first, handleAtEnd: true));
            Assert.IsTrue(grid.TryEditDoor(occupied));
            var cost = grid.AssetCost;
            int edits = history.UndoCount;
            Assert.IsFalse(grid.TryMoveDoor(first, occupied, false));
            Assert.IsFalse(grid.TryMoveDoor(first, new WallFace(Vector2Int.one, true, false), false));
            Assert.IsTrue(grid.TryMoveDoor(first, next, false));
            Assert.AreEqual(edits + 1, history.UndoCount);
            Assert.AreEqual(cost, grid.AssetCost);
            Assert.IsFalse(grid.DoorAt(first).HasValue);
            Assert.IsFalse(grid.DoorAt(next).Value.HandleAtEnd);
            Assert.AreEqual(0, inside.DoorCount);
            Assert.AreEqual(2, outside.DoorCount);
            history.Undo();
            Assert.IsTrue(grid.DoorAt(first).Value.HandleAtEnd);
            Assert.AreEqual(1, inside.DoorCount);
            Assert.IsFalse(grid.DoorAt(next).HasValue);
            history.Redo();
            Assert.AreEqual(0, inside.DoorCount);
            Assert.AreEqual(cost, grid.AssetCost);
        }

        [Test]
        public void BothSidesOfAFreestandingPartitionCountOnceInTheSameRoom()
        {
            var start = new Vector2Int(4, 8);
            var wall = new WallRun(start, start + Vector2Int.right);
            Assert.IsTrue(grid.TryEditWalls(wall));
            Assert.IsTrue(grid.TryEditDoor(new WallFace(start, true, false)));
            Assert.AreEqual(1, grid.RoomAt(start).DoorCount);
            Assert.IsTrue(grid.TryEditWalls(wall, true));
            Assert.AreEqual(0m, grid.AssetCost);
            Assert.IsTrue(history.Undo());
            Assert.IsTrue(grid.HasDoor(start, true));
            Assert.AreEqual(120m, grid.AssetCost);
        }
    }
}
