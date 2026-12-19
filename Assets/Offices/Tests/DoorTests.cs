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
        public void RugsRemainWalkableOnBothSidesOfADoor()
        {
            Assert.True(grid.TryEditRoom(room));
            var edge = room.min + Vector2Int.right;
            foreach (var cell in new[] { edge, edge + Vector2Int.down })
                Assert.True(grid.TryPlace("mat", 10, new FloorPlacement(cell, Vector2Int.one), out _, FurnitureKind.Rug));
            Assert.True(grid.TryEditDoor(new WallFace(edge, true, true)));
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void EitherBlockedApproachRejectsNewAndMovedDoors(bool horizontal, bool inside)
        {
            Assert.True(grid.TryEditRoom(room));
            var step = horizontal ? Vector2Int.right : Vector2Int.up;
            var origin = room.min + step * 2;
            var face = new WallFace(origin, horizontal, inside);
            var back = new WallFace(origin, horizontal, !inside);
            var source = new WallFace(room.min, horizontal, true);
            Assert.True(grid.TryEditDoor(source, handleAtEnd: true));
            var pose = new FloorPlacement(face.AdjacentTile, Vector2Int.one);
            Assert.True(grid.TryPlace("bin", 25, pose, out var bin, FurnitureKind.Bin));
            var price = grid.AssetCost;
            int edits = history.UndoCount;
            Assert.False(grid.CanPlaceDoor(face));
            Assert.False(grid.CanPlaceDoor(back));
            Assert.False(grid.TryEditDoor(back));
            Assert.False(grid.TryMoveDoor(source, face, false));
            Assert.True(grid.DoorAt(source).Value.HandleAtEnd);
            Assert.IsNull(grid.DoorAt(face));
            Assert.AreEqual(edits, history.UndoCount);
            Assert.AreEqual(price, grid.AssetCost);

            // Alongside the opening is fine. Only the two tiles across the wall matter.
            Assert.True(grid.TryMove(bin, pose.Shift(step)));
            Assert.True(grid.TryMoveDoor(source, back, false));
            Assert.True(history.Undo());
            Assert.True(grid.DoorAt(source).Value.HandleAtEnd);
            Assert.True(history.Redo());
            Assert.True(grid.HasDoor(origin, horizontal));
        }

        [Test]
        public void SharedApproachStaysReservedUntilTheLastDoorLeaves()
        {
            Assert.True(grid.TryEditRoom(room));
            var bottom = new WallFace(room.min, true, false);
            var left = new WallFace(room.min, false, true);
            var shared = new RectInt(room.min, Vector2Int.one);
            var outside = new RectInt(room.min + Vector2Int.down, Vector2Int.one);
            Assert.True(grid.TryEditDoor(bottom));
            Assert.True(grid.TryEditDoor(left));
            Assert.True(grid.TryMoveDoor(left, left, true)); // Hinge flip must leave the count unchanged.
            Assert.True(grid.TryEditDoor(bottom, true));
            Assert.True(grid.IsFree(outside));
            Assert.False(grid.IsFree(shared));
            Assert.True(grid.TryEditRoom(room, true));
            Assert.True(grid.IsFree(shared));
            Assert.True(history.Undo());
            Assert.False(grid.IsFree(shared));
            Assert.True(history.Undo());
            Assert.False(grid.IsFree(outside));
            Assert.True(history.Redo());
            Assert.False(grid.IsFree(shared));
            Assert.True(history.Redo());
            Assert.True(grid.IsFree(shared));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void DoorAndCoolerCanShareAccessWithoutReleasingEachOthersTile(bool doorFirst)
        {
            Assert.True(grid.TryEditRoom(room));
            var tile = room.min + Vector2Int.right * 2;
            var door = new WallFace(tile, true, true);
            var taps = new FloorPlacement(tile + Vector2Int.up, Vector2Int.one);
            var move = new FloorPlacement(tile, Vector2Int.one, 180);
            if (doorFirst) Assert.True(grid.TryEditDoor(door));
            Assert.True(grid.TryPlace("cooler", 100, taps, out var cooler, FurnitureKind.WaterCooler));
            if (!doorFirst) Assert.True(grid.TryEditDoor(door));
            Assert.False(grid.TryMove(cooler, move));
            Assert.True(grid.TryRemove(cooler));
            Assert.False(grid.IsFree(move.Area));
            Assert.True(history.Undo());
            Assert.True(grid.TryEditDoor(door, true));
            Assert.False(grid.IsFree(move.Area));
            Assert.True(grid.TryMove(cooler, move));
            Assert.False(grid.IsFree(taps.Area));
            Assert.True(grid.TryRemove(cooler));
            Assert.True(grid.IsFree(taps.Area));
            Assert.True(grid.IsFree(move.Area));
        }

        [Test]
        public void DoorClearanceFollowsMovesRemovalAndHistory()
        {
            Assert.True(grid.TryEditRoom(room));
            var first = new WallFace(room.min, true, true);
            var second = new WallFace(room.min + Vector2Int.up * 2, false, false);
            var original = new RectInt(first.AdjacentTile, Vector2Int.one);
            var next = new RectInt(second.AdjacentTile, Vector2Int.one);
            Assert.True(grid.TryEditDoor(first));
            Assert.True(grid.TryMoveDoor(first, second, false));
            Assert.True(grid.IsFree(original));
            Assert.False(grid.IsFree(next));
            Assert.True(history.Undo());
            Assert.False(grid.IsFree(original));
            Assert.True(grid.IsFree(next));
            Assert.True(history.Redo());
            Assert.False(grid.IsFree(next));
            Assert.True(grid.TryEditDoor(second, true));
            Assert.True(grid.IsFree(next));
            Assert.True(history.Undo());
            Assert.False(grid.IsFree(next));
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void DoorRejectsFurnitureOnEitherApproachButAllowsRugs(bool horizontal, bool inside)
        {
            Assert.True(grid.TryEditRoom(room));
            var along = horizontal ? Vector2Int.right : Vector2Int.up;
            var door = new WallFace(room.min + along * 2, horizontal, inside);
            Assert.True(grid.TryEditDoor(door));
            var tile = door.AdjacentTile;
            var pose = new FloorPlacement(tile, Vector2Int.one);
            Assert.True(grid.TryPlace("bin", 25, pose.Shift(along), out var bin, FurnitureKind.Bin));
            int edits = history.UndoCount;
            var price = grid.AssetCost;
            Assert.False(grid.Plan(FurnitureKind.Bin, pose).Valid);
            Assert.False(grid.TryPlace("bin", 25, pose, out _, FurnitureKind.Bin));
            Assert.False(grid.TryMove(bin, pose));
            // Only the second cell of the desk overlaps the door.
            var desk = new FloorPlacement(tile - along, new Vector2Int(2, 1), horizontal ? 0 : 90);
            Assert.False(grid.TryPlace("desk", 300, desk, out _, FurnitureKind.Desk));
            Assert.AreSame(bin, grid.ItemAt(tile + along));
            Assert.AreEqual(edits, history.UndoCount);
            Assert.AreEqual(price, grid.AssetCost);
            Assert.True(grid.TryPlace("mat", 10, pose, out _, FurnitureKind.Rug));
        }

        [Test]
        public void NoChairRowOrLowerShelfCanExtendIntoADoorway()
        {
            Assert.True(grid.TryEditRoom(room));
            Assert.True(grid.TryEditDoor(new WallFace(room.min, true, true)));
            var deskPose = new FloorPlacement(room.min + Vector2Int.down * 2, new Vector2Int(2, 1));
            Assert.True(grid.TryPlace("desk", 300, deskPose, out _, FurnitureKind.Desk));
            Assert.False(grid.TryPlace("seat", 100, deskPose.SurfaceAnchor, out _, FurnitureKind.Chair));
            var side = new WallFace(room.min, false, true);
            Assert.True(grid.TryMount("shelf", 60, side, 2, out _, MountLevel.Upper));
            Assert.False(grid.TryMount("shelf", 60, side, 2, out _, MountLevel.Lower));
        }

        [Test]
        public void ConnectedChairRowAndLowerShelfBlockAccess()
        {
            Assert.True(grid.TryEditRoom(room));
            var face = new WallFace(room.min, true, true);
            var deskPose = new FloorPlacement(room.min + Vector2Int.down * 2, new Vector2Int(2, 1));
            Assert.True(grid.TryPlace("desk", 300, deskPose, out _, FurnitureKind.Desk));
            Assert.True(grid.CanPlaceDoor(face));
            Assert.True(grid.TryPlace("seat", 100, deskPose.SurfaceAnchor, out var chair, FurnitureKind.Chair));
            Assert.False(grid.CanPlaceDoor(face));
            Assert.True(grid.TryRemove(chair));
            var side = new WallFace(room.min, false, true);
            Assert.True(grid.TryMount("shelf", 60, side, 2, out _, MountLevel.Upper));
            Assert.True(grid.CanPlaceDoor(face));
            Assert.True(grid.TryMount("shelf", 60, side, 2, out _, MountLevel.Lower));
            Assert.False(grid.CanPlaceDoor(face));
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
        public void SharedDoorsCountForBothRoomsAndReserveBothApproachesWithoutMergingFloors()
        {
            Assert.IsTrue(grid.TryEditRoom(room));
            var inside = grid.RoomAt(room.min);
            var outside = grid.RoomAt(Vector2Int.zero);
            var cost = grid.AssetCost;
            for (int i = 0; i < 4; i++)
            {
                var edge = room.min + Vector2Int.right * i;
                Assert.IsTrue(grid.TryEditDoor(new WallFace(edge, true, true)));
                Assert.IsFalse(grid.IsFree(new RectInt(edge, Vector2Int.one)));
                Assert.IsFalse(grid.IsFree(new RectInt(edge + Vector2Int.down, Vector2Int.one)));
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
            Assert.AreEqual(cost - 1250m - TileGrid.DoorPrice, grid.AssetCost);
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
