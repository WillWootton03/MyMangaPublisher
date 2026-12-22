using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class BuildHistoryTests
    {
        TileGrid grid;
        BuildHistory history;
        static readonly FloorFinish Wood = new FloorFinish(1, 3);
        static readonly FloorFinish Tile = new FloorFinish(2, 5);

        [SetUp]
        public void Start()
        {
            grid = new TileGrid(20, 20);
            history = grid.StartBuildHistory();
        }

        PlacedItem Desk(int x, int y)
        {
            var pose = new FloorPlacement(new Vector2Int(x, y), new Vector2Int(2, 1));
            Assert.IsTrue(grid.TryPlace("Desk", 300m, pose, out var desk, FurnitureKind.Desk));
            return desk;
        }

        PlacedItem Seat(PlacedItem desk)
        {
            var pose = new FloorPlacement(desk.Placement.Area.min, Vector2Int.one);
            Assert.IsTrue(grid.TryPlace("Chair", 80m, pose, out var chair, FurnitureKind.Chair));
            return chair;
        }

        void Paint(WallFace face, FloorFinish finish)
        {
            var across = face.Horizontal ? Vector2.up : Vector2.right;
            var along = face.Horizontal ? Vector2.right : Vector2.up;
            var point = (Vector2)face.Origin + along * .5f + across * (face.Positive ? .04f : -.04f);
            var paint = grid.WallFinishes;
            paint.PointAt(point, point, finish, true, false);
            Assert.IsTrue(paint.Release());
            Assert.AreEqual(finish, paint.At(face));
        }

        [Test]
        public void SaleAndReplacementAreSeparateTransactionsAndReplayAtTheirOriginalAmounts()
        {
            var building = new OfficeBuilding(12, 12, count: 1);
            var floor = building[0];
            var place = new FloorPlacement(new Vector2Int(3, 3), new Vector2Int(2, 1));
            decimal spent = 0;
            building.BuildCharge += amount => spent += amount;
            var edits = floor.StartBuildHistory();
            Assert.True(floor.TryPlace("Desk", 1000, place, out var desk, FurnitureKind.Desk));
            Assert.AreEqual(1000, spent);
            Assert.True(edits.Undo());
            Assert.AreEqual(0, spent);
            Assert.True(edits.Redo());
            building.EndBuildHistory();
            edits = floor.StartBuildHistory();
            Assert.False(edits.Undo());
            Assert.True(floor.TryRemove(desk));
            Assert.AreEqual(400, spent);
            Assert.True(floor.TryPlace("Desk", 1000, place, out _, FurnitureKind.Desk));
            Assert.AreEqual(1400, spent);
            Assert.AreEqual(1000, floor.AssetCost);
            Assert.True(edits.Undo());
            Assert.True(edits.Undo());
            Assert.AreEqual(1000, spent);
            Assert.True(edits.Redo());
            Assert.AreEqual(400, spent);
        }

        [Test]
        public void ClosingBuildForgetsUndoAndRedoOnEveryFloor()
        {
            var building = new OfficeBuilding(12, 12);
            building.StartBuildHistory();
            var first = building[0].StartBuildHistory();
            var second = building[1].StartBuildHistory();
            var room = new RectInt(1, 1, 4, 4);
            Assert.True(building[0].TryEditRoom(room, type: BuildRoom.Research));
            Assert.True(building[1].TryEditRoom(room));
            Assert.True(second.Undo());
            Assert.True(first.CanUndo);
            Assert.True(second.CanRedo);
            building.EndBuildHistory();
            Assert.False(first.Undo());
            Assert.False(second.Redo());
            building.StartBuildHistory();
            Assert.False(building[0].StartBuildHistory().CanUndo);
            Assert.False(building[1].StartBuildHistory().CanRedo);
            Assert.AreEqual(BuildRoom.Research, building[0].RoomTypeAt(room.min));
            Assert.AreEqual(BuildRoom.All, building[1].RoomTypeAt(room.min));
        }

        [Test]
        public void TypedInnerRoomKeepsItsUseWhenAnOuterRoomIsRemovedAndRestored()
        {
            var outer = new RectInt(1, 1, 9, 9);
            var inner = new RectInt(2, 2, 4, 4);
            Assert.True(grid.TryEditRoom(outer, type: BuildRoom.Office));
            Assert.True(grid.TryEditRoom(inner, type: BuildRoom.Kitchen));
            Assert.True(grid.TryEditRoom(outer, true));
            Assert.AreEqual(BuildRoom.All, grid.RoomTypeAt(outer.min));
            Assert.AreEqual(BuildRoom.Kitchen, grid.RoomTypeAt(inner.min));
            Assert.True(history.Undo());
            Assert.AreEqual(BuildRoom.Office, grid.RoomTypeAt(outer.min));
            Assert.AreEqual(BuildRoom.Kitchen, grid.RoomTypeAt(inner.min));
            Assert.True(history.Undo());
            Assert.AreEqual(BuildRoom.Office, grid.RoomTypeAt(inner.min));
            Assert.True(history.Redo());
            Assert.AreEqual(BuildRoom.Kitchen, grid.RoomTypeAt(inner.min));
        }

        [Test]
        public void HistoryStartsAfterSetupAndRetainsEditsWithinOneBuildSession()
        {
            var floor = new TileGrid(20, 20);
            Assert.IsTrue(floor.TryEditRoom(new RectInt(2, 2, 4, 4)));
            var edits = floor.StartBuildHistory();
            Assert.IsFalse(edits.Undo());
            Assert.IsFalse(edits.Redo());
            Assert.IsTrue(floor.TryEditRoom(new RectInt(9, 9, 3, 3)));
            Assert.AreSame(edits, floor.StartBuildHistory());
            Assert.IsTrue(edits.Undo());
            Assert.AreEqual(96, floor.WallCount);
            Assert.AreEqual(0, history.UndoCount);
        }

        [Test]
        public void InvalidAndUnchangedActionsPreserveRedoUntilANewCommit()
        {
            var desk = Desk(2, 2);
            Seat(desk);
            Assert.IsTrue(history.Undo());
            Assert.IsFalse(grid.TryEditRoom(new RectInt(3, 1, 3, 3)));
            Assert.IsFalse(grid.TryMove(desk, desk.Placement.Shift(Vector2Int.left * 5)));
            Assert.IsTrue(grid.TryMove(desk, desk.Placement));
            grid.Flooring.PointAt(Vector2Int.zero, default, true);
            grid.Flooring.Release();
            grid.Flooring.PointAt(Vector2Int.zero, Wood, true);
            grid.Flooring.Cancel();
            Assert.AreEqual(1, history.UndoCount);
            Assert.AreEqual(1, history.RedoCount);
            Assert.IsTrue(grid.TryMove(desk, desk.Placement.Shift(Vector2Int.one)));
            Assert.IsFalse(history.Redo());
            Assert.AreEqual(2, history.UndoCount);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ConnectedPairSurvivesMoveRotationDeletionAndRepeatedReplay(bool removeDesk)
        {
            var desk = Desk(5, 5);
            var chair = Seat(desk);
            var start = desk.Placement;
            var end = start.RotateClockwise(start.Area.min).Shift(new Vector2Int(5, 5));
            Assert.IsTrue(grid.TryMove(desk, end));
            Assert.IsTrue(grid.TryRemove(removeDesk ? desk : chair));
            Assert.AreEqual(4, history.UndoCount);
            for (int i = 0; i < 3; i++)
            {
                Assert.IsTrue(history.Undo());
                Assert.AreSame(desk, chair.ConnectedDesk);
                Assert.AreSame(chair, desk.ConnectedChair);
                Assert.AreEqual(end.Rotation, desk.Placement.Rotation);
                foreach (var tile in new DeskLayout(end).ChairRow.allPositionsWithin)
                    Assert.AreSame(chair, grid.ItemAt(tile));
                Assert.IsTrue(history.Undo());
                Assert.AreSame(desk, grid.ItemAt(start.Area.min));
                Assert.AreEqual(0, desk.Placement.Rotation);
                Assert.AreSame(chair, grid.ItemAt(new Vector2Int(6, 6)));
                Assert.IsTrue(history.Undo());
                Assert.IsNull(desk.ConnectedChair);
                Assert.IsTrue(history.Undo());
                Assert.AreEqual(0m, grid.AssetCost);
                Assert.IsTrue(grid.IsFree(new RectInt(0, 0, 20, 20)));
                for (int j = 0; j < 4; j++) Assert.IsTrue(history.Redo());
                Assert.AreEqual(removeDesk ? 0m : 300m, grid.AssetCost);
                Assert.IsNull(chair.ConnectedDesk);
                Assert.IsNull(desk.ConnectedChair);
            }
        }

        [Test]
        public void SwitchingDesksAndDetachingRestoresBothLinks()
        {
            var first = Desk(2, 2);
            var second = Desk(8, 8);
            var chair = Seat(first);
            var target = new FloorPlacement(second.Placement.Area.min, Vector2Int.one);
            Assert.IsTrue(grid.TryMove(chair, target));
            Assert.IsTrue(grid.TryMove(chair, new FloorPlacement(Vector2Int.one, Vector2Int.one)));
            history.Undo();
            Assert.AreSame(second, chair.ConnectedDesk);
            history.Undo();
            Assert.IsNull(second.ConnectedChair);
            Assert.AreSame(first, chair.ConnectedDesk);
            history.Redo();
            history.Redo();
            Assert.IsNull(first.ConnectedChair);
            Assert.IsNull(second.ConnectedChair);
            Assert.AreSame(chair, grid.ItemAt(Vector2Int.one));
        }

        [Test]
        public void RoomFillIsOneStepAndRestoresMixedTilesAroundAHole()
        {
            Assert.IsTrue(grid.TryEditRoom(new RectInt(4, 4, 5, 5)));
            var paint = grid.Flooring;
            paint.PointAt(Vector2Int.one, Wood, true);
            paint.PointAt(new Vector2Int(5, 5), Wood, false);
            paint.Release();
            paint.PointAt(Vector2Int.zero, Tile, true, true);
            paint.Release();
            Assert.AreEqual(3, history.UndoCount);
            Assert.AreEqual(Tile, paint.At(1, 1));
            Assert.AreEqual(Wood, paint.At(4, 4));
            history.Undo();
            Assert.AreEqual(Wood, paint.At(1, 1));
            Assert.AreEqual(default(FloorFinish), paint.At(0, 0));
            history.Redo();
            Assert.AreEqual(Tile, paint.At(0, 0));
            Assert.AreEqual(Wood, paint.At(4, 4));
            Assert.AreEqual(default(FloorFinish), paint.At(7, 7));
        }

        [Test]
        public void RestoringOuterRoomPreservesBothFaceFinishesAndSelectionOrder()
        {
            var outer = new RectInt(2, 2, 12, 12);
            var inner = new RectInt(5, 5, 3, 3);
            Assert.IsTrue(grid.TryEditRoom(outer));
            Assert.IsTrue(grid.TryEditRoom(inner));
            var a = new WallFace(outer.min, true, true);
            var b = new WallFace(outer.min, true, false);
            Paint(a, Wood);
            Paint(b, Tile);
            decimal total = grid.AssetCost;
            Assert.IsTrue(grid.TryEditRoom(outer, true));
            Assert.AreEqual(0, grid.WallFinishes.At(a).Pattern);
            Assert.IsTrue(history.Undo());
            Assert.AreEqual(total, grid.AssetCost);
            Assert.AreEqual(inner, grid.BuiltRoomAt(inner.min));
            Assert.AreEqual(135, grid.RoomAt(outer.min).Tiles.Count);
            Assert.AreEqual(Wood, grid.WallFinishes.At(a));
            Assert.AreEqual(Tile, grid.WallFinishes.At(b));
            history.Redo();
            Assert.AreEqual(92, grid.WallCount);
            Assert.AreEqual(0, grid.WallFinishes.At(b).Pattern);
        }

        [Test]
        public void WallFillAndRestoreAreIndependentSteps()
        {
            var room = new RectInt(2, 2, 5, 4);
            grid.TryEditRoom(room);
            var face = new WallFace(room.min, true, true);
            Paint(face, Wood);
            var point = new Vector2(3.5f, 3.5f);
            var paint = grid.WallFinishes;
            paint.PointAt(point, point, Tile, true, true);
            paint.Release();
            Paint(face, default);
            Assert.AreEqual(4, history.UndoCount);
            history.Undo();
            foreach (var wall in grid.RoomAt(room.min).WallFaces) Assert.AreEqual(Tile, paint.At(wall));
            history.Undo();
            Assert.AreEqual(Wood, paint.At(face));
            Assert.AreEqual(0, paint.At(new WallFace(room.min, false, true)).Pattern);
            history.Redo();
            history.Redo();
            Assert.AreEqual(0, paint.At(face).Pattern);
        }

        [Test]
        public void UndoOfIndividualWallErasureKeepsGapsAndPaint()
        {
            var start = new Vector2Int(2, 3);
            var step = Vector2Int.right;
            grid.TryEditWalls(new WallRun(start, start + step));
            grid.TryEditWalls(new WallRun(start + 3 * step, start + 4 * step));
            var face = new WallFace(start, true, true);
            Paint(face, Wood);
            grid.TryEditWalls(new WallRun(start, start + 4 * step), true);
            Assert.AreEqual(80, grid.WallCount);
            history.Undo();
            Assert.AreEqual(82, grid.WallCount);
            Assert.AreEqual(Wood, grid.WallFinishes.At(face));
            Assert.IsFalse(grid.HasWall(start + step, true));
            history.Redo();
            Assert.AreEqual(0m, grid.AssetCost);
        }

        [Test]
        public void RemovingOneRoomAndUndoingPreservesSharedEdges()
        {
            var left = new RectInt(1, 1, 4, 3);
            var right = new RectInt(5, 1, 5, 3);
            grid.TryEditRoom(left);
            grid.TryEditRoom(right);
            var face = new WallFace(right.min, false, true);
            Paint(face, Wood);
            grid.TryEditRoom(left, true);
            history.Undo();
            Assert.AreEqual(107, grid.WallCount);
            history.Redo();
            Assert.AreEqual(96, grid.WallCount);
            Assert.AreEqual(Wood, grid.WallFinishes.At(face));
            Assert.AreEqual(750m, grid.AssetCost);
        }
    }
}
