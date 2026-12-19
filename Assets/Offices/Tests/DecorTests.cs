using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class DecorTests
    {
        TileGrid grid;
        BuildHistory history;
        static readonly Vector2Int Tile = new Vector2Int(4, 4);
        static readonly RectInt Room = new RectInt(3, 3, 6, 5);
        static readonly FloorPlacement Rug = new FloorPlacement(Tile, new Vector2Int(3, 2));

        [SetUp]
        public void SetUp()
        {
            grid = new TileGrid(20, 20);
            history = grid.StartBuildHistory();
        }

        [Test]
        public void EveryDecorCardHasAUniqueModelAndPhysicalDimensions()
        {
            var ids = new HashSet<string>();
            var entries = Resources.Load<BuildCatalogue>("BuildCatalogue").items;
            int rugs = 0, narrow = 0, wide = 0;
            foreach (var entry in entries)
            {
                if (entry.tool != BuildTool.WallItem && entry.tool != BuildTool.Rug) continue;
                for (int i = 0; i < entry.ChoiceCount; i++)
                {
                    var model = entry.ModelAt(i);
                    var size = entry.SizeAt(i);
                    Assert.NotNull(model, entry.label);
                    Assert.True(ids.Add(model.name), model.name);
                    Assert.NotNull(model.GetComponentInChildren<MeshRenderer>(true), entry.label);
                    if (entry.tool == BuildTool.Rug)
                    {
                        Assert.Positive(size.x);
                        Assert.Positive(size.y);
                        rugs++;
                    }
                    else
                    {
                        Assert.That(size.x, Is.InRange(1, 2));
                        if (entry.category != BuildCategory.WallArt) continue;
                        if (size.x == 1) narrow++;
                        else wide++;
                    }
                }
            }
            Assert.Positive(rugs);
            Assert.Positive(narrow);
            Assert.Positive(wide);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void FurnitureAndRugsMoveAndUndoIndependently(bool rugFirst)
        {
            PlacedItem rug = null;
            void PlaceRug() => Assert.True(grid.TryPlace("rug", 80m, Rug, out rug, FurnitureKind.Rug));
            if (rugFirst) PlaceRug();
            Assert.True(grid.TryPlace("desk", 300m, new FloorPlacement(Tile, new Vector2Int(2,1)),
                out var desk, FurnitureKind.Desk));
            if (!rugFirst) PlaceRug();
            Assert.AreEqual(380m, grid.AssetCost);
            Assert.False(grid.TryPlace("second", 80m, Rug.Shift(Vector2Int.right), out _, FurnitureKind.Rug));
            Assert.True(grid.TryMove(rug, Rug.RotateClockwise(Tile)));
            Assert.AreSame(rug, grid.RugAt(Tile + Vector2Int.down));
            Assert.True(grid.TryRemove(rug));
            Assert.IsNull(grid.RugAt(Tile));
            Assert.AreEqual(300m, grid.AssetCost);
            Assert.True(history.Undo());
            Assert.True(history.Undo());
            Assert.AreSame(rug, grid.RugAt(Tile + Vector2Int.right * 2));
            Assert.AreSame(desk, grid.ItemAt(Tile));
            Assert.True(grid.TryRemove(desk));
            Assert.AreSame(rug, grid.RugAt(Tile));
            Assert.AreEqual(80m, grid.AssetCost);
        }

        [Test]
        public void RugsCannotStraddleWallsOrLeaveThePlot()
        {
            var crossing = new RectInt(5, 2, 5, 6);
            Assert.False(grid.TryPlace("rug", 80m, Rug.Shift(new Vector2Int(14, 0)), out _, FurnitureKind.Rug));
            Assert.True(grid.TryPlace("rug", 80m, Rug, out var rug, FurnitureKind.Rug));
            Assert.False(grid.TryEditRoom(crossing));
            Assert.True(grid.TryRemove(rug));
            Assert.True(grid.TryEditRoom(crossing));
            Assert.False(grid.TryPlace("rug", 80m, Rug, out _, FurnitureKind.Rug));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void WideFramesCheckBothEdgesAndRespectWindows(bool horizontal)
        {
            var pos = horizontal ? new Vector2Int(3, 0) : new Vector2Int(0, 3);
            var step = horizontal ? Vector2Int.right : Vector2Int.up;
            var first = new WallFace(pos, horizontal, true);
            var second = new WallFace(pos + step, horizontal, true);
            Assert.False(grid.CanMount(new WallFace(pos, horizontal, false), 1));
            Assert.False(grid.CanMount(new WallFace(Tile, horizontal, true), 1));
            Assert.False(grid.CanMount(first, 0));
            Assert.False(grid.CanMount(first, 3));
            Assert.False(grid.CanMount(new WallFace(step * 19, horizontal, true), 2));
            Assert.True(grid.TryMount("art", 60m, first, 2, out var item));
            Assert.AreSame(item, grid.MountAt(second));
            Assert.False(grid.CanMount(second, 1));
            Assert.False(grid.TryEditWindow(second));
            Assert.True(grid.TryMoveMount(item, second));
            Assert.IsNull(grid.MountAt(first));
            Assert.True(history.Undo());
            Assert.AreSame(item, grid.MountAt(first));
            Assert.True(grid.TryRemove(item));
            Assert.AreEqual(0m, grid.AssetCost);
            Assert.True(grid.TryEditWindow(second));
            Assert.False(grid.CanMount(first, 2));
            Assert.True(grid.CanMount(first, 1));
        }

        [Test]
        public void RemovingRoomRestoresFramesAndPriceTogetherOnUndo()
        {
            var front = new WallFace(new Vector2Int(4, 3), true, true);
            var back = new WallFace(front.Origin, true, false);
            Assert.True(grid.TryEditRoom(Room));
            Assert.True(grid.TryMount("frame", 60m, front, 2, out var frame));
            Assert.False(grid.TryEditDoor(back));
            Assert.True(grid.TryMount("board", 60m, back, 1, out var board));
            Assert.AreEqual(1620m, grid.AssetCost);
            Assert.True(grid.TryEditRoom(Room, true));
            Assert.AreEqual(0m, grid.AssetCost);
            Assert.IsNull(grid.MountAt(front));
            Assert.True(history.Undo());
            Assert.AreSame(frame, grid.MountAt(front));
            Assert.AreSame(board, grid.MountAt(back));
            Assert.AreEqual(1620m, grid.AssetCost);
            Assert.True(history.Redo());
            Assert.AreEqual(0m, grid.AssetCost);
        }

        [Test]
        public void SharedWallsKeepDecorWhenOnlyOneRoomIsRemoved()
        {
            Assert.True(grid.TryEditRoom(Room));
            Assert.True(grid.TryEditRoom(new RectInt(9, 3, 4, 5)));
            var shared = new WallFace(new Vector2Int(9, 4), false, true);
            Assert.True(grid.TryMount("art", 60m, shared, 2, out var frame));
            Assert.True(grid.TryEditRoom(Room, true));
            Assert.AreSame(frame, grid.MountAt(shared));
            Assert.AreEqual(1060m, grid.AssetCost);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void APerpendicularWallCannotSplitAPainting(bool horizontal)
        {
            var face = new WallFace(horizontal ? new Vector2Int(4, 0) : new Vector2Int(0, 4), horizontal, true);
            var area = horizontal ? new RectInt(5, 0, 3, 4) : new RectInt(0, 5, 4, 3);
            Assert.True(grid.TryMount("art", 60m, face, 2, out var frame));
            Assert.False(grid.TryEditRoom(area));
            Assert.True(grid.TryRemove(frame));
            Assert.True(grid.TryEditRoom(area));
            Assert.False(grid.CanMount(face, 2));
        }
    }
}
