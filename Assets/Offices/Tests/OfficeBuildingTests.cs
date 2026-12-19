using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class OfficeBuildingTests
    {
        OfficeBuilding building;
        TileGrid lower, upper;
        static FloorPlacement At(int x, int y) => new(new Vector2Int(x, y), Vector2Int.one);
        static FloorPlacement Stair(int x = 3, int y = 3, int angle = 0) =>
            new(new Vector2Int(x, y), new Vector2Int(2, 4), angle);

        [SetUp]
        public void Setup()
        {
            building = new OfficeBuilding(20, 20);
            lower = building[0];
            upper = building[1];
            building.StartBuildHistory();
        }

        [Test]
        public void MoveWorkstationAndUndoFromEitherFloor()
        {
            Assert.AreEqual(2, building.Count);
            var here = new FloorPlacement(new Vector2Int(4, 4), new Vector2Int(2, 1));
            Assert.True(lower.TryPlace("desk", 100, here, out var desk, FurnitureKind.Desk));
            Assert.True(lower.TryPlace("chair", 60, At(4, 4), out var chair, FurnitureKind.Chair));
            Assert.True(lower.TryPlace("pc", 300, At(4, 4), out var computer, FurnitureKind.Computer));
            Assert.True(upper.TryPlace("box", 5, At(4, 4), out var box));
            Assert.False(upper.TryMove(desk, here));
            Assert.AreSame(desk, lower.ItemAt(here.Area.min));
            Assert.True(upper.TryMove(desk, here.Shift(Vector2Int.up*6)));
            Assert.AreEqual(0, lower.AssetCost);
            Assert.AreEqual(465, building.AssetCost);
            Assert.AreSame(chair, upper.ItemAt(chair.OccupiedArea.min));
            Assert.AreSame(computer, desk.ConnectedComputer);
            Assert.True(lower.StartBuildHistory().Undo());
            Assert.AreSame(desk, lower.ItemAt(here.Area.min));
            Assert.AreSame(box, upper.ItemAt(here.Area.min));
            Assert.True(upper.StartBuildHistory().Redo());
            Assert.True(upper.TryRemove(desk));
            Assert.AreEqual(5, building.AssetCost);
            Assert.False(lower.StartBuildHistory().Undo());
            Assert.True(upper.StartBuildHistory().Undo());
            Assert.True(upper.StartBuildHistory().Undo());
            Assert.AreSame(chair, desk.ConnectedChair);
            Assert.AreSame(computer, desk.ConnectedComputer);
            Assert.AreEqual(460, lower.AssetCost);
        }

        [Test]
        public void MountedItemTransfersOnlyOntoACompatibleSurface()
        {
            var pose = new FloorPlacement(new Vector2Int(2, 2), new Vector2Int(2, 1));
            Assert.True(lower.TryPlace("desk", 100, pose, out var a, FurnitureKind.Desk));
            Assert.True(upper.TryPlace("desk", 100, pose, out var b, FurnitureKind.Desk));
            Assert.True(lower.TryPlace("pc", 300, At(2, 2), out var pc, FurnitureKind.Computer));
            Assert.False(upper.TryMove(pc, At(7, 7)));
            Assert.True(upper.TryMove(pc, At(2, 2)));
            Assert.IsNull(a.ConnectedComputer);
            Assert.AreSame(pc, b.ConnectedComputer);
            Assert.True(upper.StartBuildHistory().Undo());
            Assert.AreSame(pc, a.ConnectedComputer);
            Assert.True(lower.TryRemove(pc));
            Assert.False(upper.StartBuildHistory().Redo());
        }

        [TestCase("Stairs_A_Model", 3, 7)]
        [TestCase("Stairs_B_Model", 4, 2)]
        [TestCase("Stairs_C_Model", 5, 6)]
        public void UpperLandingFollowsStairShape(string asset, int x, int y)
        {
            var exit = At(x,y);
            Assert.True(upper.TryPlace("box", 1, exit, out var box));
            Assert.False(lower.TryPlace(asset, 2000, Stair(), out _, FurnitureKind.Stairs));
            Assert.True(upper.TryRemove(box));
            Assert.True(lower.TryPlace(asset, 2000, Stair(), out var stair, FurnitureKind.Stairs));
            Assert.False(upper.IsFree(exit.Area));
            Assert.True(lower.TryRemove(stair));
            Assert.True(upper.IsFree(exit.Area));
        }

        [Test]
        public void AnOpeningPreservesTheOriginalFinishThroughRoomPainting()
        {
            var cell = Stair().Area.min;
            upper.Flooring.PointAt(cell, new FloorFinish(1,2), true);
            upper.Flooring.Release();
            Assert.True(lower.TryPlace("stairs", 2000, Stair(), out var stair, FurnitureKind.Stairs));
            upper.Flooring.PointAt(Vector2Int.zero, new FloorFinish(2,3), true, true);
            upper.Flooring.Release();
            Assert.True(lower.TryRemove(stair));
            Assert.AreEqual(1, upper.Flooring.At(cell.x,cell.y).Pattern);
            Assert.AreEqual(2, upper.Flooring.At(cell.x,cell.y).Color);
            Assert.AreEqual(2, upper.Flooring.At(0,0).Pattern);
        }

        [Test]
        public void ShelfContentsTravelTogetherAndCannotOverhangAnOpening()
        {
            var first = new WallFace(new Vector2Int(0,3), false, true);
            var second = new WallFace(new Vector2Int(0,9), false, true);
            Assert.True(upper.TryMount("shelf", 50, first, 2, out var shelf, MountLevel.Lower));
            Assert.True(upper.TryPlace("pot", 5, At(0,3), out var pot, FurnitureKind.SurfaceItem,
                shelf, SurfaceType.WallShelf, 0));
            Assert.False(lower.Plan(FurnitureKind.Stairs, Stair(0,3)).Valid);
            Assert.True(lower.TryMoveMount(shelf, second));
            Assert.AreEqual(55, lower.AssetCost);
            Assert.AreSame(shelf, lower.MountAt(second));
            Assert.True(lower.TryPlace("stairs", 2000, Stair(0,3), out _, FurnitureKind.Stairs));
            Assert.False(upper.TryMoveMount(shelf, first));
            Assert.True(upper.StartBuildHistory().Undo());
            Assert.True(upper.StartBuildHistory().Undo());
            Assert.AreSame(shelf, upper.MountAt(first));
            Assert.True(upper.TryRemove(pot));
            Assert.AreEqual(50, upper.AssetCost);
        }

        [TestCase(0)]
        [TestCase(90)]
        [TestCase(180)]
        [TestCase(270)]
        public void StairsExcludeAllLayersAndFollowHistory(int rotation)
        {
            var a = Stair(angle: rotation);
            Assert.False(upper.TryPlace("stairs", 2000, a, out _, FurnitureKind.Stairs));
            Assert.True(lower.TryPlace("stairs", 2000, a, out var stair, FurnitureKind.Stairs));
            foreach (var cell in a.Area.allPositionsWithin)
            {
                Assert.True(upper.IsStairOpening(cell));
                foreach (var kind in new[]{ FurnitureKind.Other, FurnitureKind.Rug, FurnitureKind.CeilingLight })
                    Assert.False(upper.TryPlace("object", 3, At(cell.x, cell.y), out _, kind));
            }
            var b = Stair(12,12);
            Assert.True(lower.TryMove(stair, b));
            Assert.False(upper.IsStairOpening(a.Area.min));
            Assert.True(upper.IsStairOpening(b.Area.min));
            Assert.True(upper.StartBuildHistory().Undo());
            Assert.True(upper.IsStairOpening(a.Area.min));
            Assert.False(upper.IsStairOpening(b.Area.min));
            Assert.True(lower.TryRemove(stair));
            Assert.False(upper.IsStairOpening(a.Area.min));
            Assert.AreEqual(0, building.AssetCost);
            Assert.True(lower.StartBuildHistory().Undo());
            Assert.True(upper.IsStairOpening(a.Area.min));
        }

        [Test]
        public void BothLandingsAndTheUpperFootprintMustBeFreeInEitherBuildOrder()
        {
            foreach (var grid in new[]{lower,upper})
            {
                var tile = grid == lower ? At(3,2) : At(3,7);
                Assert.True(grid.TryPlace("box", 1, tile, out var box));
                Assert.False(lower.Plan(FurnitureKind.Stairs, Stair()).Valid);
                Assert.True(grid.TryRemove(box));
            }
            Assert.True(upper.TryPlace("rug", 10, At(4,6), out var rug, FurnitureKind.Rug));
            Assert.False(lower.Plan(FurnitureKind.Stairs, Stair()).Valid);
            Assert.True(upper.TryRemove(rug));
            Assert.False(lower.Plan(FurnitureKind.Stairs, Stair(3,0)).Valid);
            Assert.False(lower.Plan(FurnitureKind.Stairs, Stair(3,16)).Valid);
            Assert.True(lower.TryPlace("stairs", 2000, Stair(), out var stair, FurnitureKind.Stairs));
            Assert.False(lower.IsFree(At(3,2).Area));
            Assert.False(upper.IsFree(At(3,7).Area));
            Assert.False(upper.TryEditRoom(new RectInt(4,4,6,6)));
            Assert.True(lower.TryMove(stair, Stair(3,4)));
            Assert.False(upper.IsFree(At(3,8).Area));
            Assert.True(lower.IsFree(At(3,2).Area));
            Assert.True(lower.TryRemove(stair));
            Assert.True(upper.IsFree(At(3,8).Area));
        }
    }
}
