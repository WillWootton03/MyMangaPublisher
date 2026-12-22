using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class ArchitectureTests
    {
        readonly WallFace window = new(new Vector2Int(4, 0), true, true);
        readonly WallFace door = new(new Vector2Int(4, 3), true, false);
        TileGrid grid;
        BuildHistory history;
        BuildCatalogue catalogue;

        [SetUp]
        public void Setup()
        {
            catalogue = Resources.Load<BuildCatalogue>("BuildCatalogue");
            grid = new TileGrid(12, 12);
            Assert.True(grid.TryEditRoom(new RectInt(3, 3, 5, 5)));
            history = grid.StartBuildHistory();
        }

        BuildCatalogue.Entry Card(string label) =>
            catalogue.structure.Concat(catalogue.items).Single(e => e.label == label);

        [TestCase("Door", 10)]
        [TestCase("Window", 20)]
        [TestCase("Archway", 20)]
        [TestCase("Curtains", 9)]
        [TestCase("Door surround", 10)]
        [TestCase("Ceiling light", 10)]
        [TestCase("Company logo sign", 15)]
        [TestCase("Stairs", 15)]
        [TestCase("Elevator", 9)]
        public void CatalogueHasUniqueSelectableModels(string label, int count)
        {
            var card = Card(label);
            Assert.AreEqual(count, card.ChoiceCount);
            Assert.AreEqual(count, card.variants.Select(r => r.model.name).Distinct().Count());
            foreach (var row in card.variants)
            {
                Assert.AreSame(row.model, card.ModelAt(card.Resolve(row.era, row.variant, row.style)));
                Assert.That(row.thumbnail, Is.InRange(1881, 2002));
                if (label != "Curtains") continue;
                StringAssert.EndsWith("_Open", row.model.name);
                StringAssert.DoesNotContain("Umevelvet", row.model.name);
            }
        }

        [Test]
        public void DatedWindowsKeepTheirClassicStyles()
        {
            var windows = Card("Window").variants;
            Assert.IsTrue(windows.Any(v => v.era == "1980s" && v.variant == "Slider Classic"));
            Assert.IsFalse(catalogue.items.Any(c => c.label == "Radiator" || c.label == "Space heater"));
        }

        [Test]
        public void CurtainsFollowWindowAndRestoreWithItsModelAndPrice()
        {
            var target = new WallFace(new Vector2Int(12, 5), false, false);
            Assert.False(grid.CanMount(window, 1, fixture: WallFixture.Curtains));
            Assert.True(grid.TryEditWindow(window, assetId: "original"));
            Assert.False(grid.CanMount(window, 1, fixture: WallFixture.DoorSurround));
            Assert.True(grid.TryMount("panels", 60, window, 1, out var curtains, fixture: WallFixture.Curtains));
            Assert.False(grid.CanMount(window, 1, fixture: WallFixture.Curtains));
            Assert.False(grid.CanMount(window, 1));
            Assert.False(grid.TryMoveMount(curtains, door));
            decimal cost = grid.AssetCost;
            Assert.True(grid.TryRestyleOpening(window, Card("Window"), 8));
            Assert.True(grid.TryMoveWindow(window, target));
            Assert.AreSame(curtains, grid.MountAt(target));
            Assert.IsNull(grid.MountAt(window));
            Assert.True(grid.TryEditWindow(target, true));
            Assert.IsNull(grid.MountAt(target));
            Assert.True(history.Undo());
            Assert.AreEqual(Card("Window").ModelAt(8).name, grid.WindowAssetAt(target));
            Assert.AreSame(curtains, grid.MountAt(target));
            Assert.True(history.Undo());
            Assert.True(history.Undo());
            Assert.AreEqual("original", grid.WindowAssetAt(window));
            Assert.AreSame(curtains, grid.MountAt(window));
            Assert.AreEqual(cost, grid.AssetCost);
            Assert.True(history.Redo());
            Assert.True(history.Redo());
            Assert.AreSame(curtains, grid.MountAt(target));
        }

        [Test]
        public void DoorSurroundsKeepTheirSideAndRespectRoomRemoval()
        {
            WallFace Back(WallFace f) => new(f.Origin, f.Horizontal, !f.Positive);
            var next = new WallFace(new Vector2Int(3, 5), false, true);
            Assert.False(grid.CanMount(door, 1, fixture: WallFixture.DoorSurround));
            Assert.True(grid.TryEditDoor(door, assetId: "original"));
            Assert.True(grid.TryMount("front", 60, door, 1, out var front, fixture: WallFixture.DoorSurround));
            Assert.True(grid.TryMount("back", 60, Back(door), 1, out var back, fixture: WallFixture.DoorSurround));
            decimal cost = grid.AssetCost;
            Assert.True(grid.TryMoveDoor(door, next, true));
            Assert.AreEqual("original", grid.DoorAt(next).Value.AssetId);
            Assert.True(grid.TryRestyleOpening(next, Card("Door"), 1));
            Assert.IsTrue(grid.DoorAt(next).Value.HandleAtEnd);
            Assert.False(grid.TryRestyleOpening(next, Card("Archway"), 1));
            Assert.AreSame(front, grid.MountAt(next));
            Assert.AreSame(back, grid.MountAt(Back(next)));
            Assert.AreEqual(cost, grid.AssetCost);
            Assert.True(grid.TryEditRoom(new RectInt(3, 3, 5, 5), true));
            Assert.IsNull(grid.MountAt(next));
            Assert.True(history.Undo());
            Assert.AreSame(front, grid.MountAt(next));
            Assert.AreSame(back, grid.MountAt(Back(next)));
            Assert.AreEqual(cost, grid.AssetCost);
        }

        [Test]
        public void OneRoomCanHaveSeveralDoorsAndAdjacentArchways()
        {
            for (int x = 3; x < 8; x++)
            {
                var face = new WallFace(new Vector2Int(x, 3), true, false);
                Assert.True(grid.TryEditDoor(face, isArchway: x >= 6));
            }
            Assert.AreEqual(5, grid.DoorCount);
            Assert.True(history.Undo());
            Assert.AreEqual(4, grid.DoorCount);
            Assert.True(history.Redo());
            Assert.AreEqual(5, grid.DoorCount);
        }

        [Test]
        public void ArchwaysUseInteriorClearanceWithoutHingesOrDoorTrim()
        {
            Assert.False(grid.TryEditDoor(window, isArchway: true));
            Assert.True(grid.TryEditDoor(door, handleAtEnd: true, assetId: "arch", isArchway: true));
            Assert.False(grid.CanMount(door, 1, fixture: WallFixture.DoorSurround));
            Assert.False(grid.TryPlace("seat", 50, new FloorPlacement(door.AdjacentTile, Vector2Int.one), out _));
            var next = new WallFace(door.Origin + Vector2Int.right, true, true);
            Assert.True(grid.TryMoveDoor(door, next, true));
            Assert.IsTrue(grid.DoorAt(next).Value.IsArchway);
            Assert.IsFalse(grid.DoorAt(next).Value.HandleAtEnd);
            Assert.True(grid.TryRestyleOpening(next, Card("Archway"), 3));
            Assert.AreEqual(Card("Archway").ModelAt(3).name, grid.DoorAt(next).Value.AssetId);
        }

        [Test]
        public void CeilingFixturesRespectHeightInEitherPlacementOrder()
        {
            var pose = new FloorPlacement(new Vector2Int(8, 8), Vector2Int.one);
            grid.RegisterHeight("light", .7f);
            grid.RegisterHeight("tall shelf", 1.8f);
            Assert.True(grid.TryPlace("light", 100, pose, out var lamp, FurnitureKind.CeilingLight));
            Assert.False(grid.TryPlace("tall shelf", 100, pose, out _));
            Assert.False(grid.TryPlace("lift", 10000, new FloorPlacement(pose.Area.min, new Vector2Int(2, 2)),
                out _, FurnitureKind.Elevator));
            Assert.True(grid.TryRemove(lamp));
            Assert.True(grid.TryPlace("tall shelf", 100, pose, out _));
            Assert.False(grid.TryPlace("light", 100, pose, out _, FurnitureKind.CeilingLight));
        }

        [Test]
        public void CeilingIsIndependentOfFurnitureAndRugs()
        {
            var pose = new FloorPlacement(door.AdjacentTile, Vector2Int.one);
            Assert.True(grid.TryPlace("lamp", 100, pose, out var lamp, FurnitureKind.CeilingLight));
            Assert.True(grid.TryPlace("mat", 10, pose, out var rug, FurnitureKind.Rug));
            Assert.True(grid.TryPlace("heater", 90, pose, out var heater));
            Assert.False(grid.TryPlace("lamp", 100, pose, out _, FurnitureKind.CeilingLight));
            Assert.True(grid.TryMove(lamp, pose.Shift(Vector2Int.right)));
            Assert.IsNull(grid.LightAt(door.AdjacentTile));
            Assert.True(history.Undo());
            Assert.AreSame(lamp, grid.LightAt(door.AdjacentTile));
            Assert.AreSame(rug, grid.RugAt(door.AdjacentTile));
            Assert.AreSame(heater, grid.ItemAt(door.AdjacentTile));
        }
    }
}
