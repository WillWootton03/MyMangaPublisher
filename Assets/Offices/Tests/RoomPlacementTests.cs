using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class RoomPlacementTests
    {
        static bool Stroke(WallTool tool, Vector2 from, Vector2 to, bool shift = false, bool ctrl = false)
        {
            tool.PointAt(from, true, false, shift, ctrl);
            tool.PointAt(to, false, false, shift, ctrl);
            // Release modifiers first to exercise mouse-down latching.
            return tool.PointAt(to, false, true, false);
        }

        [Test]
        public void PartialResearchFillsToWallsAsOneFreeReversibleEdit()
        {
            var grid = new TileGrid(12, 12);
            var zone = new WallTool(grid, null) { Type = BuildRoom.Research };
            var before = new RectInt(1, 6, 4, 5);
            var full = new RectInt(1, 6, 5, 5);
            Assert.True(grid.TryBuildRectangle(full));
            Assert.True(grid.TryDesignateRoom(before, BuildRoom.Research));
            var price = grid.AssetCost;
            var history = grid.StartBuildHistory();
            Assert.True(Stroke(zone, before.min, before.min, shift:true));
            Assert.AreEqual(1,history.UndoCount);
            var rooms = grid.InspectRooms(System.Array.Empty<PlacedItem>());
            Assert.AreEqual(1,rooms.Count);
            Assert.AreEqual(25,rooms[full].Tiles);
            Assert.AreEqual(price,grid.AssetCost);
            Assert.False(Stroke(zone, before.min, before.min, shift:true));
            Assert.AreEqual(1,history.UndoCount);
            Assert.True(history.Undo());
            Assert.AreEqual(before,grid.BuiltRoomAt(before.min));
            Assert.True(history.Redo());
            Assert.AreEqual(full,grid.BuiltRoomAt(before.min));
            zone.RemoveMode = true;
            Assert.True(Stroke(zone, before.min, before.min));
            Assert.AreEqual(BuildRoom.All,grid.RoomTypeAt(before.min));
            Assert.AreEqual(25,grid.RoomAt(before.min).Tiles.Count);
            Assert.True(history.Undo());
            Assert.AreEqual(full,grid.BuiltRoomAt(before.min));
        }

        [Test]
        public void OneTileExtensionsKeepCutoutsThroughSaveAndCtrlRemoval()
        {
            var grid = new TileGrid(12,12);
            Assert.True(grid.InstallStarterOffice(new RectInt(6,6,6,6)));
            var initial = new RectInt(0,0,3,3);
            Assert.True(grid.TryDesignateRoom(initial,BuildRoom.Office));
            var tool = new WallTool(grid,null);
            var extension = new Vector2Int(3,1);
            var inside = new Vector2Int(2,1);
            Assert.True(Stroke(tool,inside,extension));
            Assert.True(Stroke(tool,new Vector2(4,1),new Vector2(4,1)));
            Assert.AreEqual(BuildRoom.All,grid.RoomTypeAt(new Vector2Int(3,2)));
            var area = grid.BuiltRoomAt(extension);
            Assert.AreEqual(area,grid.BuiltRoomAt(Vector2Int.zero));
            Assert.AreEqual(11,grid.InspectRooms(System.Array.Empty<PlacedItem>())[area].Tiles);
            var copy = new TileGrid(12,12);
            copy.RestoreLayout(grid.CaptureLayout(1));
            Assert.AreEqual(11,copy.InspectRooms(System.Array.Empty<PlacedItem>())[area].Tiles);
            var h = copy.StartBuildHistory();
            Assert.True(Stroke(new WallTool(copy,null),extension,extension,ctrl:true));
            Assert.AreEqual(BuildRoom.All,copy.RoomTypeAt(Vector2Int.zero));
            Assert.AreEqual(BuildRoom.Office,copy.RoomTypeAt(new Vector2Int(6,6)));
            Assert.True(h.Undo());
            Assert.AreEqual(BuildRoom.Office,copy.RoomTypeAt(extension));
            Assert.AreEqual(BuildRoom.All,copy.RoomTypeAt(new Vector2Int(3,2)));
        }

        [Test]
        public void BrushJoinsMatchingNeighboursButNotCornersOtherTypesOrAdjacentWalls()
        {
            var grid = new TileGrid(12,12);
            var a = new RectInt(0,0,3,3);
            var b = new RectInt(4,0,3,3);
            Assert.True(grid.TryDesignateRoom(a,BuildRoom.Office));
            Assert.True(grid.TryDesignateRoom(b,BuildRoom.Office));
            Assert.True(grid.TryDesignateRoom(new RectInt(7,3,3,3),BuildRoom.Office));
            Assert.True(grid.TryDesignateRoom(new RectInt(7,0,3,3),BuildRoom.Kitchen));
            var h = grid.StartBuildHistory();
            Assert.False(grid.TryDesignateRoom(new RectInt(6,1,2,1),BuildRoom.Office));
            Assert.False(grid.TryFillRoom(Vector2Int.zero,BuildRoom.Office));
            Assert.AreEqual(0,h.UndoCount);
            Assert.True(grid.TryDesignateRoom(new RectInt(3,1,1,1),BuildRoom.Office));
            Assert.AreEqual(grid.BuiltRoomAt(a.min),grid.BuiltRoomAt(b.min));
            Assert.AreNotEqual(grid.BuiltRoomAt(a.min),grid.BuiltRoomAt(new Vector2Int(7,3)));
            Assert.True(h.Undo());
            Assert.AreEqual(a,grid.BuiltRoomAt(a.min));
            Assert.AreEqual(b,grid.BuiltRoomAt(b.min));
            Assert.True(h.Redo());
            Assert.AreEqual(19,grid.InspectRooms(System.Array.Empty<PlacedItem>())[grid.BuiltRoomAt(a.min)].Tiles);
            Assert.True(grid.TryEditWalls(WallRun.Side(a,1)));
            Assert.False(grid.TryDesignateRoom(new RectInt(1,3,1,1),BuildRoom.Office));
            Assert.True(grid.TryDesignateRoom(new RectInt(0,3,3,3),BuildRoom.Office));
            Assert.AreNotEqual(grid.BuiltRoomAt(a.min),grid.BuiltRoomAt(new Vector2Int(0,3)));
        }

        [Test]
        public void RectangleEraseAndUndoRestoreOnlyRealWallsAndOpenings()
        {
            var grid = new TileGrid(12,12);
            var tool = new WallTool(grid,null) { Manual = true };
            Assert.True(Stroke(tool,Vector2.one,new Vector2(6,6)));
            Assert.True(grid.TryEditWalls(new WallRun(new Vector2Int(1,1),new Vector2Int(2,1)),true));
            Assert.True(grid.TryEditDoor(new WallFace(new Vector2Int(3,1),true,true)));
            decimal original = grid.AssetCost;
            var h = grid.StartBuildHistory();
            Assert.True(Stroke(tool,Vector2.one,new Vector2(6,6),shift:true));
            Assert.AreEqual(48,grid.WallCount);
            Assert.Zero(grid.DoorCount);
            Assert.True(h.Undo());
            Assert.AreEqual(1,grid.DoorCount);
            Assert.False(grid.HasWall(Vector2Int.one,true));
            Assert.AreEqual(original,grid.AssetCost);
        }

        [TestCase(2, 3, 6, 7)]
        [TestCase(6, 7, 2, 3)]
        [TestCase(2, 7, 6, 3)]
        [TestCase(6, 3, 2, 7)]
        [TestCase(2.5f, 3.5f, 5.5f, 6.5f)]
        public void DiagonalBuildsOnlyWallsAndShiftFillsThroughOneUndoStep(float x, float y, float u, float v)
        {
            var grid = new TileGrid(12, 12);
            var history = grid.StartBuildHistory();
            var wall = new WallTool(grid, null) { Manual = true };
            var kitchen = new WallTool(grid, null) { Type = BuildRoom.Kitchen };
            var inside = new Vector2Int(3, 4);
            Assert.True(Stroke(wall, new Vector2(x, y), new Vector2(u, v)));
            Assert.AreEqual(16, grid.RoomAt(inside).Tiles.Count);
            Assert.AreEqual(320m, grid.AssetCost);
            Assert.AreEqual(1, history.UndoCount);
            Assert.AreEqual(BuildRoom.All, grid.RoomTypeAt(inside));
            kitchen.PointAt(inside, false, false, true);
            Assert.AreEqual(grid.RoomAt(inside), kitchen.FillPreview);
            Assert.True(Stroke(kitchen, inside, inside, true));
            Assert.AreEqual(2, history.UndoCount);
            Assert.AreEqual(BuildRoom.Kitchen, grid.RoomTypeAt(new Vector2Int(5, 6)));
            Assert.AreEqual(BuildRoom.All, grid.RoomTypeAt(new Vector2Int(6, 6)));
            Assert.AreEqual(320m, grid.AssetCost);
            Assert.True(history.Undo());
            Assert.AreEqual(BuildRoom.All, grid.RoomTypeAt(inside));
            Assert.AreEqual(16, grid.RoomAt(inside).Tiles.Count);
            Assert.True(history.Undo());
            Assert.Zero(grid.AssetCost);
            Assert.AreEqual(144, grid.RoomAt(inside).Tiles.Count);
            Assert.True(history.Redo());
            Assert.True(history.Redo());
            Assert.AreEqual(BuildRoom.Kitchen, grid.RoomTypeAt(inside));
        }

        [Test]
        public void KitchenBeforeWallsAndIndependentRemoval()
        {
            var grid = new TileGrid(12, 12);
            var history = grid.StartBuildHistory();
            var wall = new WallTool(grid, null) { Manual = true };
            var room = new WallTool(grid, null) { Type = BuildRoom.Kitchen };
            var a = new Vector2(2.9f, 3.8f);
            var b = new Vector2(5.1f, 6.1f);
            var inside = new Vector2Int(3, 4);
            Assert.True(Stroke(room, a, b));
            Assert.AreEqual(BuildRoom.Kitchen, grid.RoomTypeAt(inside));
            Assert.AreEqual(48, grid.WallCount);
            Assert.Zero(grid.AssetCost);
            Assert.True(Stroke(wall, b, a));
            Assert.AreEqual(new RectInt(2, 3, 4, 4), grid.RoomAt(inside).Bounds);
            Assert.True(Stroke(wall, new Vector2(2, 3), new Vector2(6, 3), true));
            Assert.AreEqual(BuildRoom.Kitchen, grid.RoomTypeAt(inside));
            Assert.AreEqual(144, grid.RoomAt(inside).Tiles.Count);
            Assert.True(history.Undo());
            room.Type = BuildRoom.Research;
            // Shift fills the existing room. It never replaces an already full room.
            int edits = history.UndoCount;
            Assert.False(Stroke(room, inside, inside, true));
            Assert.AreEqual(edits, history.UndoCount);
            Assert.AreEqual(BuildRoom.Kitchen, grid.RoomTypeAt(inside));
            Assert.True(Stroke(room, inside, inside, ctrl: true));
            Assert.AreEqual(BuildRoom.All, grid.RoomTypeAt(inside));
            Assert.AreEqual(16, grid.RoomAt(inside).Tiles.Count);
            Assert.AreEqual(320m, grid.AssetCost);
        }

        [Test]
        public void StraightAndRectangleStrokesReuseADoorAndSharedEdges()
        {
            var grid = new TileGrid(12, 12);
            var history = grid.StartBuildHistory();
            var wall = new WallTool(grid, null) { Manual = true };
            Assert.True(Stroke(wall, new Vector2(4, 0), new Vector2(4.15f, 4)));
            Assert.AreEqual(52, grid.WallCount);
            Assert.True(grid.TryEditDoor(new WallFace(new Vector2Int(4, 2), false, true)));
            Assert.True(Stroke(wall, Vector2.zero, new Vector2(4, 4)));
            Assert.AreEqual(260m, grid.AssetCost);
            Assert.True(Stroke(wall, new Vector2(4, 0), new Vector2(8, 4)));
            Assert.AreEqual(420m, grid.AssetCost);
            Assert.False(Stroke(wall, new Vector2(4, 0), new Vector2(8, 4)));
            var room = new WallTool(grid, null) { Type = BuildRoom.Bathroom };
            Assert.True(Stroke(room, Vector2.one, Vector2.one, true));
            Assert.AreEqual(BuildRoom.All, grid.RoomTypeAt(new Vector2Int(5, 1)));
            Assert.True(history.Undo());
            Assert.True(history.Undo());
            Assert.AreEqual(1, grid.DoorCount);
            Assert.AreEqual(260m, grid.AssetCost);
            Assert.AreEqual(16, grid.RoomAt(Vector2Int.one).Tiles.Count);
            Assert.True(Stroke(wall, new Vector2(5.5f, 7.5f), new Vector2(9.5f, 7.5f)));
            Assert.AreEqual(360m, grid.AssetCost);
        }

        [Test]
        public void FillFollowsAnIrregularEnclosureAndSurvivesWallEditsAndReload()
        {
            var grid = new TileGrid(12, 12);
            Assert.True(grid.InstallStarterOffice(new RectInt(6, 6, 6, 6)));
            Assert.True(grid.TryBuildRectangle(new RectInt(0, 0, 5, 5)));
            Assert.True(grid.TryBuildRectangle(new RectInt(0, 0, 2, 2)));
            var room = new WallTool(grid, null) { Type = BuildRoom.Kitchen };
            var point = new Vector2Int(3, 3);
            var history = grid.StartBuildHistory();
            Assert.True(Stroke(room, point, point, true));
            var area = grid.BuiltRoomAt(point);
            Assert.AreEqual(21, grid.InspectRooms(System.Array.Empty<PlacedItem>())[area].Tiles);
            Assert.True(Stroke(room, point, point, ctrl: true));
            Assert.True(history.Undo());
            Assert.True(grid.TryEditWalls(new WallRun(new Vector2Int(2, 0), new Vector2Int(2, 2)), true));
            var copy = new TileGrid(12, 12);
            copy.RestoreLayout(grid.CaptureLayout(1));
            Assert.AreEqual(BuildRoom.All, copy.RoomTypeAt(Vector2Int.one));
            Assert.AreEqual(BuildRoom.Kitchen, copy.RoomTypeAt(point));
            Assert.AreEqual(grid.AssetCost, copy.AssetCost);
        }

        [Test]
        public void BlockedRectangleIsAtomicAndCancelledGesturesDoNothing()
        {
            var grid = new TileGrid(12, 12);
            var wall = new WallTool(grid, null) { Manual = true };
            Assert.True(grid.TryPlace("Desk", 300, new FloorPlacement(new Vector2Int(5, 5),
                new Vector2Int(2, 1)), out _, FurnitureKind.Desk));
            var history = grid.StartBuildHistory();
            Assert.False(Stroke(wall, new Vector2(2, 3), new Vector2(6, 7)));
            wall.PointAt(Vector2.one, true, false, false);
            wall.PointAt(new Vector2(5, 4), false, false, false);
            Assert.False(wall.PointAt(null, false, true, false));
            Assert.AreEqual(48, grid.WallCount);
            Assert.AreEqual(300m, grid.AssetCost);
            Assert.Zero(history.UndoCount);
        }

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
            Assert.Zero(grid.AssetCost);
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
            Assert.Zero(grid.AssetCost);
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
            Assert.Zero(grid.AssetCost);
            Assert.IsTrue(grid.TryEditRoom(inner, true));
            Assert.AreEqual(225, grid.RoomAt(outer.min).Tiles.Count);
            Assert.Zero(grid.AssetCost);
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
            Assert.Zero(grid.AssetCost);
            Assert.IsTrue(grid.TryEditRoom(removeOuter ? outer : inner, true));
            var kept = removeOuter ? inner : outer;
            Assert.AreEqual(kept, grid.BuiltRoomAt(inner.min));
            Assert.AreEqual(kept, grid.RoomAt(inner.min).Bounds);
            Assert.Zero(grid.AssetCost);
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
            Assert.Zero(grid.AssetCost);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AdjacentRoomsAreFreeAndRetainSharedPaint(bool removeFirst)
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
            Assert.Zero(grid.AssetCost);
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
            // Players may open the shared boundary without removing either designation.
            Assert.IsTrue(grid.TryEditWalls(line, true));
            Assert.AreEqual(left,grid.BuiltRoomAt(left.min));
            Assert.AreEqual(right,grid.BuiltRoomAt(right.min));
            Assert.IsTrue(grid.TryEditWalls(line));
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
