using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class SurfaceSlotTests
    {
        static readonly Vector2Int Tile = new(3, 3);
        static readonly FloorPlacement Cell = new(Tile, Vector2Int.one);
        static readonly FloorPlacement Wide = new(Tile, new Vector2Int(2, 1));

        [Test]
        public void CatalogueIncludesAllEditorialEquipmentAndLoungeModels()
        {
            var book = Resources.Load<BuildCatalogue>("BuildCatalogue");
            var models = new HashSet<GameObject>();
            int choices = 0;
            foreach (var entry in book.items)
            {
                if (!entry.UsesModel) continue;
                for (int i = 0; i < entry.ChoiceCount; i++)
                {
                    if (entry.ThumbnailAt(i) is < 576 or > 921) continue;
                    var model = entry.ModelAt(i);
                    Assert.NotNull(model, entry.label);
                    Assert.True(models.Add(model), model.name);
                    choices++;
                    if (entry.label is "Speakers" or "Writing kit")
                    {
                        var companion = entry.variants[i].companion;
                        Assert.NotNull(companion, model.name);
                        models.Add(companion);
                    }
                }
            }
            Assert.AreEqual(343, choices);
            Assert.AreEqual(346, models.Count);
        }

        [Test]
        public void DeskAccessoriesRequireASurfaceAndFitEveryRequestedHost()
        {
            var book = Resources.Load<BuildCatalogue>("BuildCatalogue");
            var grid = new TileGrid(8, 8, book.surfaceSlots);
            Assert.True(grid.TryPlace("desk", 300, Wide, out var desk, FurnitureKind.Desk));
            Assert.True(grid.TryPlace("PC", 500, Cell, out var pc, FurnitureKind.Computer));
            var face = new WallFace(new Vector2Int(2, 8), true, false);
            Assert.True(grid.TryMount("shelf", 60, face, 2, out var shelf, MountLevel.Upper));
            foreach (var entry in book.items)
            {
                if (!entry.IsAccessory || (entry.allowedSurfaces & SurfaceType.Desk) == 0) continue;
                var allowed = entry.allowedSurfaces;
                Assert.True(allowed.HasFlag(SurfaceType.CoffeeTable | SurfaceType.TVStand | SurfaceType.Table), entry.label);
                Assert.False(grid.TryPlace(entry.label, 1, Cell.Shift(Vector2Int.down), out _, entry.propKind, surfaces: allowed));
                Assert.True(grid.TryPlace(entry.label, 1, Cell, out var prop, entry.propKind, surfaces: allowed), entry.label);
                Assert.False(grid.TryPlace(entry.label, 1, Cell, out _, entry.propKind, surfaces: allowed));
                Assert.AreSame(pc, desk.ConnectedComputer);
                Assert.True(grid.TryMove(prop, shelf.Placement.SurfaceAnchor, shelf, 0), entry.label);
                Assert.True(grid.TryPlace(entry.label, 1, shelf.Placement.SurfaceAnchor, out var second, entry.propKind, shelf, allowed, 1));
                Assert.False(grid.TryMove(second, shelf.Placement.SurfaceAnchor, shelf, 2));
                Assert.True(grid.TryRemove(prop));
                Assert.True(grid.TryRemove(second));
            }
        }

        [Test]
        public void ThreePositionsInOneTileSurviveMovementRotationAndHistory()
        {
            var layout = new SurfaceSlots
            {
                coffeeTable = new[] { new Vector3(-.4f, 0, 0), new Vector3(-.25f, .1f, .2f), new Vector3(-.1f, 0, 0) }
            };
            var grid = new TileGrid(8, 8, layout);
            var history = grid.StartBuildHistory();
            Assert.True(grid.TryPlace("table", 100, Wide, out var table, FurnitureKind.CoffeeTable));
            var props = new PlacedItem[3];
            for (int i = 0; i < props.Length; i++)
                Assert.True(grid.TryPlace("book", 40, Cell, out props[i], FurnitureKind.SurfaceItem, slot: i));
            Assert.False(grid.TryMove(props[0], Cell, slot: 2));
            Assert.False(grid.TryPlace("extra", 40, Cell, out _, FurnitureKind.SurfaceItem, slot: 3));
            Assert.True(grid.TryRemove(props[1]));
            Assert.True(grid.TryMove(props[2], Cell, slot: 1));
            Assert.AreEqual(1, props[2].MountSlot);
            Assert.True(history.Undo());
            Assert.AreEqual(2, props[2].MountSlot);
            Assert.True(history.Undo());
            Assert.True(grid.TryMove(table, Wide.RotateClockwise(Tile).Shift(Vector2Int.right)));
            Assert.True(grid.TryRemove(table));
            Assert.Zero(grid.AssetCost);
            Assert.True(history.Undo());
            for (int i = 0; i < props.Length; i++)
            {
                Assert.AreSame(table, props[i].AttachedTo);
                Assert.AreEqual(i, props[i].MountSlot);
                Assert.AreEqual(table.Placement.SurfaceAnchor, props[i].Placement);
            }
            Assert.True(history.Redo());
            Assert.Zero(grid.AssetCost);
        }

        [TestCase(FurnitureKind.TVStand)]
        [TestCase(FurnitureKind.CoffeeTable)]
        public void TwoAccessoriesCanShareASurfaceWithoutTakingTheScreenSlot(FurnitureKind kind)
        {
            var book = Resources.Load<BuildCatalogue>("BuildCatalogue");
            var grid = new TileGrid(8, 8, book.surfaceSlots);
            var history = grid.StartBuildHistory();
            Assert.True(grid.TryPlace("host", 100, Wide, out var host, kind));
            Assert.True(grid.TryPlace("left", 40, Cell, out var left, FurnitureKind.SurfaceItem));
            Assert.True(grid.TryPlace("right", 40, Cell.Shift(Vector2Int.right), out var right, FurnitureKind.SurfaceItem));
            Assert.AreNotEqual(left.MountSlot, right.MountSlot);
            Assert.False(grid.TryPlace("extra", 40, Cell, out _, FurnitureKind.SurfaceItem));
            if (kind != FurnitureKind.TVStand) return;
            Assert.True(grid.TryPlace("TV", 300, Wide, out var tv, FurnitureKind.Television));
            Assert.AreSame(tv, host.PrimaryMount);
            Assert.False(grid.TryPlace("TV", 300, Wide, out _, FurnitureKind.Television));
            Assert.True(grid.TryMove(tv, Wide.Shift(Vector2Int.down)));
            Assert.IsFalse(tv.IsMounted);
            Assert.AreSame(host, grid.ItemAt(Tile));
            Assert.True(history.Undo());
            Assert.AreSame(tv, host.PrimaryMount);
            Assert.True(grid.TryRemove(host));
            Assert.Zero(grid.AssetCost);
            Assert.True(history.Undo());
            Assert.AreEqual(480, grid.AssetCost);
            foreach (var child in new[] { tv, left, right }) Assert.AreSame(host, child.AttachedTo);
        }
    }
}
