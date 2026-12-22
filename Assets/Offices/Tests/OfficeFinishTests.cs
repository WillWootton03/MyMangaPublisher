using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class OfficeFinishTests
    {
        [Test]
        public void BaseFinishesUseOriginalPlumPlaidAndWallpaper()
        {
            var palette = Resources.Load<FloorPalette>("OfficeFloors");
            var carpet = palette.patterns[FloorPalette.BaseFloor.Pattern - 1];
            StringAssert.Contains("1980s", carpet.label);
            StringAssert.Contains("Plum Plaid", carpet.label);
            Assert.AreEqual("Wallpaper", palette.walls[FloorPalette.BaseWall.Pattern - 1].label);
            Assert.Zero(FloorPalette.BaseFloor.Color);
            Assert.Zero(FloorPalette.BaseWall.Color);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void WallpaperCoversOnlyRoomFacesAndSurvivesRepainting(bool horizontal)
        {
            var grid = new TileGrid(12, 12);
            var paint = grid.WallFinishes;
            foreach (bool near in new[] { true, false })
            {
                int line = near ? 0 : 12;
                var edge = horizontal ? new Vector2Int(4, line) : new Vector2Int(line, 4);
                Assert.AreEqual(FloorPalette.BaseWall, paint.VisibleFinish(new WallFace(edge, horizontal, near)));
                Assert.Zero(paint.VisibleFinish(new WallFace(edge, horizontal, !near)).Pattern);
            }

            var room = new RectInt(2, 2, 4, 3);
            Assert.True(grid.TryEditRoom(room));
            var inside = new WallFace(room.min, horizontal, true);
            var outside = new WallFace(room.min, horizontal, false);
            Assert.AreEqual(FloorPalette.BaseWall, paint.VisibleFinish(inside));
            Assert.AreEqual(FloorPalette.BaseWall, paint.VisibleFinish(outside));
            Assert.Zero(paint.At(inside).Pattern);

            var history = grid.StartBuildHistory();
            var tile = new FloorFinish(3, 2);
            paint.PointAt(room.center, room.center, tile, true, true);
            Assert.True(paint.Release());
            Assert.AreEqual(tile, paint.VisibleFinish(inside));
            Assert.AreEqual(FloorPalette.BaseWall, paint.VisibleFinish(outside));
            Assert.AreEqual(FloorPalette.BaseWall, paint.VisibleFinish(inside, default(FloorFinish)));
            Assert.True(history.Undo());
            Assert.AreEqual(FloorPalette.BaseWall, paint.VisibleFinish(inside));
        }
    }
}
