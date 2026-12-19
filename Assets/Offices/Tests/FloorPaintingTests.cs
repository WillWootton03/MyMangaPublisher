using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class FloorPaintingTests
    {
        static readonly FloorFinish Wood = new FloorFinish(6, 2);

        [TestCase(1, 2, 4, 7)]
        [TestCase(4, 7, 1, 2)]
        [TestCase(1, 7, 4, 2)]
        [TestCase(4, 2, 1, 7)]
        public void PaintingPreviewsThenAppliesTheInclusiveRectangle(int x, int z, int endX, int endZ)
        {
            var floor = new TileGrid(6, 9).Flooring;
            floor.PointAt(new Vector2Int(x, z), Wood, true);
            floor.PointAt(new Vector2Int(endX, endZ), Wood, false);
            var expected = new RectInt(1, 2, 4, 6);
            Assert.AreEqual(expected, floor.Preview);
            Assert.AreEqual(0, floor.At(1, 2).Pattern);
            Assert.IsTrue(floor.Release());
            for (int row = 0; row < 9; row++)
            for (int column = 0; column < 6; column++)
                Assert.AreEqual(expected.Contains(new Vector2Int(column, row)) ? Wood : default,
                    floor.At(column, row));
        }

        [Test]
        public void SingleTileRepaintAndRestoreLeaveNeighborsIntact()
        {
            var floor = new TileGrid(20, 20).Flooring;
            var last = new Vector2Int(19, 19);
            floor.PointAt(Vector2Int.zero, Wood, true);
            floor.PointAt(last, default, false);
            Assert.IsTrue(floor.Release());
            var tile = new FloorFinish(15, 6);
            floor.PointAt(last, tile, true);
            Assert.IsTrue(floor.Release());
            Assert.AreEqual(tile, floor.At(19, 19));
            floor.PointAt(last, default, true);
            Assert.IsTrue(floor.Release());
            Assert.AreEqual(default(FloorFinish), floor.At(19, 19));
            Assert.AreEqual(Wood, floor.At(19, 18));
            Assert.AreEqual(Wood, floor.At(0, 0));
        }

        [Test]
        public void HoverCancelAndReleaseOffBoardDoNotPaint()
        {
            var floor = new TileGrid(20, 20).Flooring;
            floor.PointAt(Vector2Int.one, Wood, false);
            Assert.IsFalse(floor.Release());
            floor.PointAt(Vector2Int.one, Wood, true);
            floor.Cancel();
            Assert.IsFalse(floor.Release());
            foreach (var outside in new Vector2Int?[] { null, new Vector2Int(20, 0), new Vector2Int(1, -1) })
            {
                floor.PointAt(Vector2Int.one, Wood, true);
                floor.PointAt(outside, Wood, false);
                Assert.IsFalse(floor.Release());
                Assert.IsFalse(floor.Drawing);
            }
            Assert.AreEqual(0, floor.At(1, 1).Pattern);
        }

        [Test]
        public void FlooringDoesNotChangeWallsFurnitureOrAssetCost()
        {
            var grid = new TileGrid(5, 4);
            Assert.IsTrue(grid.TryEditWalls(new WallRun(new Vector2Int(3, 0), new Vector2Int(3, 4))));
            var desk = new DeskItem("Desk", 300m, new FloorPlacement(Vector2Int.zero, new Vector2Int(2, 1)));
            var chair = new ChairItem("Chair", 80m, new FloorPlacement(Vector2Int.zero, Vector2Int.one));
            Assert.IsTrue(grid.TryPlace(desk));
            Assert.IsTrue(grid.TryPlace(chair));
            grid.Flooring.PointAt(Vector2Int.zero, Wood, true);
            grid.Flooring.PointAt(new Vector2Int(4, 3), Wood, false);
            Assert.IsTrue(grid.Flooring.Release());
            Assert.AreEqual(Wood, grid.Flooring.At(1, 1));
            Assert.AreSame(chair, grid.ItemAt(Vector2Int.one));
            Assert.AreSame(chair, desk.ConnectedChair);
            Assert.IsTrue(grid.HasWall(new Vector2Int(3, 2), false));
            Assert.AreEqual(460m, grid.AssetCost);
        }

        static TileGrid WithInnerRoom()
        {
            var grid = new TileGrid(8, 7);
            var a = new Vector2Int(2, 2);
            var b = new Vector2Int(5, 2);
            var c = new Vector2Int(5, 5);
            var d = new Vector2Int(2, 5);
            foreach (var wall in new[] { new WallRun(a, b), new WallRun(b, c), new WallRun(c, d), new WallRun(d, a) })
                Assert.IsTrue(grid.TryEditWalls(wall));
            return grid;
        }

        [Test]
        public void OuterWallsAloneFormOneRoomAndHoverNeverCommits()
        {
            var grid = new TileGrid(20, 20);
            var floor = grid.Flooring;
            var corner = new Vector2Int(19, 19);
            floor.PointAt(corner, Wood, false, true);
            var room = floor.PreviewRoom;
            Assert.AreEqual(400, room.Tiles.Count);
            floor.PointAt(Vector2Int.zero, Wood, false, true);
            Assert.AreSame(room, floor.PreviewRoom);
            Assert.IsFalse(floor.Release());
            Assert.AreEqual(0, floor.At(0, 0).Pattern);
            floor.PointAt(corner, Wood, true, true);
            Assert.IsTrue(floor.Release());
            for (int x = 0; x < 20; x++)
            for (int z = 0; z < 20; z++)
                Assert.AreEqual(Wood, floor.At(x, z));
        }

        [Test]
        public void PaintingTheMainRoomSkipsAnEnclosedRoomAndViceVersa()
        {
            var grid = WithInnerRoom();
            var floor = grid.Flooring;
            var inner = new Vector2Int(3, 3);
            var outer = new Vector2Int(6, 4);
            var tile = new FloorFinish(11, 4);
            floor.PointAt(inner, tile, false, true);
            Assert.AreEqual(9, floor.PreviewRoom.Tiles.Count);
            floor.PointAt(inner, tile, true, true);
            Assert.IsTrue(floor.Release());
            floor.PointAt(outer, Wood, false, true);
            Assert.AreEqual(47, floor.PreviewRoom.Tiles.Count);
            Assert.AreEqual(new RectInt(0, 0, 8, 7), floor.Preview);
            Assert.AreEqual(tile, floor.At(3, 3));
            floor.PointAt(outer, Wood, true, true);
            // Crossing a wall or releasing Shift mid-click cannot expand the stroke.
            floor.PointAt(inner, tile, false);
            Assert.IsTrue(floor.Release());
            for (int x = 0; x < 8; x++)
            for (int z = 0; z < 7; z++)
                Assert.AreEqual(x >= 2 && x < 5 && z >= 2 && z < 5 ? tile : Wood, floor.At(x, z));
            floor.PointAt(inner, default, true, true);
            Assert.IsTrue(floor.Release());
            Assert.AreEqual(default(FloorFinish), floor.At(2, 4));
            Assert.AreEqual(Wood, floor.At(5, 4));
        }

        [Test]
        public void AGapJoinsTheRoomsAndClosingItSplitsThemAgain()
        {
            var grid = WithInnerRoom();
            var inner = new Vector2Int(3, 3);
            var opening = new WallRun(new Vector2Int(2, 3), new Vector2Int(2, 4));
            var floor = grid.Flooring;
            floor.PointAt(inner, Wood, true, true);
            Assert.IsTrue(grid.TryEditWalls(opening, true));
            Assert.IsFalse(floor.Release());
            Assert.AreSame(grid.RoomAt(inner), grid.RoomAt(Vector2Int.zero));
            Assert.AreEqual(56, grid.RoomAt(inner).Tiles.Count);
            Assert.IsTrue(grid.TryEditWalls(opening));
            Assert.AreNotSame(grid.RoomAt(inner), grid.RoomAt(Vector2Int.zero));
            Assert.AreEqual(9, grid.RoomAt(inner).Tiles.Count);
        }

        [Test]
        public void ACornerRoomSharesTwoExteriorWallsWithoutLeakingIntoTheLShapedRoom()
        {
            var grid = new TileGrid(5, 4);
            var corner = new Vector2Int(2, 2);
            Assert.IsTrue(grid.TryEditWalls(new WallRun(new Vector2Int(2, 0), corner)));
            Assert.IsTrue(grid.TryEditWalls(new WallRun(new Vector2Int(0, 2), corner)));
            var desk = new DeskItem("Desk", 300m, new FloorPlacement(Vector2Int.zero, new Vector2Int(2, 1)));
            var chair = new ChairItem("Chair", 80m, new FloorPlacement(Vector2Int.zero, Vector2Int.one));
            Assert.IsTrue(grid.TryPlace(desk));
            Assert.IsTrue(grid.TryPlace(chair));
            var floor = grid.Flooring;
            floor.PointAt(Vector2Int.one, Wood, false, true);
            Assert.AreEqual(4, floor.PreviewRoom.Tiles.Count);
            floor.PointAt(corner, Wood, false, true);
            Assert.AreEqual(16, floor.PreviewRoom.Tiles.Count);
            floor.PointAt(corner, Wood, false);
            Assert.IsNull(floor.PreviewRoom);
            Assert.AreEqual(Vector2Int.one, floor.Preview.size);
            floor.PointAt(Vector2Int.one, Wood, true, true);
            Assert.IsTrue(floor.Release());
            Assert.AreEqual(Wood, floor.At(0, 0));
            Assert.AreEqual(default(FloorFinish), floor.At(2, 2));
            Assert.AreSame(chair, desk.ConnectedChair);
            Assert.AreEqual(460m, grid.AssetCost);
        }

        [Test]
        public void LeavingTheBoardOrCancellingDoesNotFillARoom()
        {
            var floor = WithInnerRoom().Flooring;
            floor.PointAt(Vector2Int.zero, Wood, true, true);
            floor.PointAt(null, Wood, false, true);
            Assert.IsNull(floor.PreviewRoom);
            Assert.IsFalse(floor.Release());
            floor.PointAt(Vector2Int.one, Wood, true, true);
            floor.Cancel();
            Assert.IsFalse(floor.Release());
            Assert.AreEqual(default(FloorFinish), floor.At(1, 1));
        }

        [Test]
        public void AllPickerPatternsHaveMatchingTexturesAndGridSettings()
        {
            var palette = Resources.Load<FloorPalette>("OfficeFloors");
            Assert.NotNull(palette);
            Assert.AreEqual(3, palette.categories.Length);
            Assert.AreEqual(15, palette.patterns.Length);
            Assert.AreEqual(7, palette.colors.Length);
            var sample = palette.TextureAt(0);
            for (int i = 0; i < palette.patterns.Length; i++)
            {
                var tex = palette.TextureAt(i);
                Assert.NotNull(tex);
                Assert.AreEqual(sample.format, tex.format);
                Assert.AreEqual(sample.width, tex.width);
                Assert.AreEqual(sample.height, tex.height);
                Assert.AreEqual(sample.mipmapCount, tex.mipmapCount);
                foreach (string field in new[] { "_RepeatMetres", "_GuideOpacity" })
                    Assert.AreEqual(palette.patterns[0].material.GetFloat(field),
                        palette.patterns[i].material.GetFloat(field));
            }
        }
    }
}
