using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class WallPaintingTests
    {
        static readonly FloorFinish Wood = new FloorFinish(2, 2);
        static readonly FloorFinish Tile = new FloorFinish(3, 4);
        static WallRun Run(int x, int y, int u, int v) =>
            new WallRun(new Vector2Int(x, y), new Vector2Int(u, v));

        static void Fill(TileGrid grid, Vector2 point, FloorFinish finish)
        {
            grid.WallFinishes.PointAt(point, point, finish, true, true);
            Assert.IsTrue(grid.WallFinishes.Release());
        }

        [Test]
        public void RoomFillOnlyCoatsInwardFacesIncludingAroundAnIsland()
        {
            var grid = new TileGrid(8, 6);
            foreach (var run in new[] { Run(2,2,4,2), Run(4,2,4,4), Run(2,4,4,4), Run(2,2,2,4) })
                Assert.IsTrue(grid.TryEditWalls(run));
            var paint = grid.WallFinishes;
            var point = new Vector2(1, 1);
            paint.PointAt(point, point, Wood, false, true);
            Assert.AreEqual(36, paint.Preview.Count);
            foreach (var face in paint.Preview) Assert.AreEqual(default(FloorFinish), paint.At(face));
            Fill(grid, point, Wood);
            Fill(grid, new Vector2(3, 3), Tile);
            var origin = new Vector2Int(2, 2);
            foreach (bool horizontal in new[] { true, false })
            {
                Assert.AreEqual(Tile, paint.At(new WallFace(origin, horizontal, true)));
                Assert.AreEqual(Wood, paint.At(new WallFace(origin, horizontal, false)));
                Assert.AreEqual(Wood, paint.At(new WallFace(Vector2Int.zero, horizontal, true)));
                Assert.AreEqual(default(FloorFinish), paint.At(new WallFace(Vector2Int.zero, horizontal, false)));
            }
            Fill(grid, point, default);
            foreach (var face in grid.RoomAt(origin).WallFaces) Assert.AreEqual(Tile, paint.At(face));
            Assert.AreEqual(8 * TileGrid.WallPrice, grid.AssetCost);
            Assert.AreEqual(default(FloorFinish), grid.Flooring.At(3, 3));
        }

        [Test]
        public void DragStopsAtAGapOrAJunctionOnThePaintedSide()
        {
            var grid = new TileGrid(8, 6);
            Assert.IsTrue(grid.TryEditWalls(Run(0, 3, 8, 3)));
            Assert.IsTrue(grid.TryEditWalls(Run(3, 3, 3, 6)));
            Assert.IsTrue(grid.TryEditWalls(Run(5, 3, 6, 3), true));
            var paint = grid.WallFinishes;
            var point = new Vector2(.5f, 3.1f);
            var end = new Vector2(7.5f, 3.1f);
            paint.PointAt(point, point, Wood, true, false);
            paint.PointAt(end, end, Wood, false, false);
            Assert.AreEqual(3, paint.Preview.Count);
            Assert.IsTrue(paint.Release());
            point.y = end.y = 2.9f;
            paint.PointAt(point, point, Tile, true, false);
            paint.PointAt(end, end, Tile, false, false);
            Assert.AreEqual(5, paint.Preview.Count);
            Assert.IsTrue(paint.Release());
            var edge = new Vector2Int(0, 3);
            Assert.AreEqual(Wood, paint.At(new WallFace(edge, true, true)));
            Assert.AreEqual(Tile, paint.At(new WallFace(edge, true, false)));
        }

        [Test]
        public void WallRemovalClearsBothSidesAndCancelsPendingPaint()
        {
            var grid = new TileGrid(5, 4);
            var run = Run(2, 0, 2, 2);
            Assert.IsTrue(grid.TryEditWalls(run));
            Fill(grid, Vector2.one, Wood);
            var paint = grid.WallFinishes;
            paint.PointAt(Vector2.one, Vector2.one, Tile, true, true);
            Assert.AreEqual(22, paint.Preview.Count);
            Assert.IsTrue(grid.TryEditWalls(run, true));
            Assert.IsFalse(paint.Release());
            Assert.IsTrue(grid.TryEditWalls(run));
            foreach (bool side in new[] { true, false })
                Assert.AreEqual(default(FloorFinish), paint.At(new WallFace(run.Start, false, side)));
            Assert.AreEqual(Wood, paint.At(new WallFace(Vector2Int.zero, true, true)));
        }

        [Test]
        public void CancelAndReleaseAwayFromWallsNeverApplyAStroke()
        {
            var paint = new TileGrid(5, 4).WallFinishes;
            var p = new Vector2(1.4f, .1f);
            paint.PointAt(p, p, Wood, true, false);
            paint.PointAt(null, null, Wood, false, false);
            Assert.IsFalse(paint.Release());
            paint.PointAt(p, p, Tile, true, true);
            paint.Cancel();
            Assert.IsFalse(paint.Release());
            Assert.AreEqual(default(FloorFinish), paint.At(new WallFace(Vector2Int.right, true, true)));
        }

        [Test]
        public void TopDownAndAngledPickingUseTheVisibleSide()
        {
            var grid = new TileGrid(6, 6);
            Assert.IsTrue(grid.TryEditWalls(Run(2, 0, 2, 6)));
            var paint = grid.WallFinishes;
            var edge = new Vector2Int(2, 2);
            var left = new Vector2(1.97f, 2.5f);
            var right = new Vector2(2.03f, 2.5f);
            Assert.AreEqual(new WallFace(edge, false, true), paint.Pick(right, right));
            Assert.AreEqual(new WallFace(edge, false, false), paint.Pick(left, left));
            Assert.AreEqual(new WallFace(edge, false, false),
                paint.Pick(new Vector2(1.4f, 1.8f), new Vector2(2.5f, 3.1f)));
            Assert.IsNull(paint.Pick(Vector2.one, Vector2.one));
            paint.PointAt(new Vector2(2.5f, 3.1f), new Vector2(1.4f, 1.8f), Wood, false, true);
            Assert.AreSame(grid.RoomAt(Vector2Int.one), paint.PreviewRoom);
        }

        [TestCase(0, 2, false, true)]
        [TestCase(6, 2, false, false)]
        [TestCase(2, 0, true, true)]
        [TestCase(2, 5, true, false)]
        public void OnlyInsideOfPerimeterCanBeTargeted(int x, int z, bool horizontal, bool inwardPositive)
        {
            var grid = new TileGrid(6, 5);
            var paint = grid.WallFinishes;
            var edge = new Vector2Int(x, z);
            var inside = new WallFace(edge, horizontal, inwardPositive);
            var outside = new WallFace(edge, horizontal, !inwardPositive);
            Vector2 along = horizontal ? Vector2.right : Vector2.up;
            Vector2 normal = (horizontal ? Vector2.up : Vector2.right) * (inwardPositive ? 1 : -1);
            Vector2 center = (Vector2)edge + along * .5f;
            var top = center - normal;
            var ground = center + normal;

            // The outside face hides the floor behind it even with Shift held.
            Assert.IsNull(paint.Pick(top, ground));
            var outerCap = center - normal * .04f;
            Assert.IsNull(paint.Pick(outerCap, outerCap));
            foreach (bool room in new[] { false, true })
            {
                paint.PointAt(ground, top, Wood, false, room);
                Assert.IsEmpty(paint.Preview);
                paint.PointAt(ground, top, Wood, true, room);
                Assert.IsFalse(paint.Drawing);
                paint.PointAt(ground + along, top + along, Wood, false, room);
                Assert.IsEmpty(paint.Preview);
                Assert.IsFalse(paint.Release());
            }
            Assert.AreEqual(default(FloorFinish), paint.At(outside));

            var innerCap = center + normal * .04f;
            paint.PointAt(innerCap, innerCap, Tile, true, false);
            Assert.IsTrue(paint.Release());
            Assert.AreEqual(Tile, paint.At(inside));
            paint.PointAt(innerCap, innerCap, Wood, true, false);
            paint.PointAt(ground, top, Wood, false, false);
            Assert.IsFalse(paint.Release());
            Assert.AreEqual(Tile, paint.At(inside));
        }

        [Test]
        public void AllWallFinishesHaveTextureAndDetailMaps()
        {
            var palette = Resources.Load<FloorPalette>("OfficeFloors");
            Assert.AreEqual(3, palette.walls.Length);
            foreach (var wall in palette.walls)
            {
                Assert.NotNull(wall.material.mainTexture);
                Assert.NotNull(wall.material.GetTexture("_DetailMap"));
                Assert.IsTrue(wall.material.HasProperty("_Color"));
            }
        }
    }
}
