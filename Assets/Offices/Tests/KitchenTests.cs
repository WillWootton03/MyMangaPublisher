using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class KitchenTests
    {
        TileGrid grid;
        BuildHistory history;
        static FloorPlacement Floor(int x, int z = 7, int width = 1, int rotation = 0) =>
            new(new Vector2Int(x, z), new Vector2Int(width, 1), rotation);
        static WallFace North(int x) => new(new Vector2Int(x, 8), true, false);

        [SetUp]
        public void SetUp()
        {
            grid = new TileGrid(8, 8);
            history = grid.StartBuildHistory();
        }

        bool Accessory(int x, out PlacedItem item) =>
            grid.TryPlace("mug", 40, Floor(x), out item, FurnitureKind.SurfaceItem);

        [Test]
        public void CounterAndIslandSlotsFollowTheUnrotatedWidth()
        {
            Assert.True(grid.TryPlace("cabinet", 100, Floor(1), out var cabinet, FurnitureKind.Counter));
            Assert.AreEqual(SurfaceType.Counter, cabinet.Surface);
            Assert.True(Accessory(1, out var cup));
            Assert.False(Accessory(1, out _));
            Assert.False(grid.TryPlace("island", 200, Floor(2, 7, 3), out _, FurnitureKind.Counter));
            Assert.True(grid.TryPlace("island", 200, Floor(2, 7, 2), out var island, FurnitureKind.Counter));
            Assert.True(Accessory(2, out var left));
            Assert.False(Accessory(2, out _));
            Assert.True(Accessory(3, out var right));
            Assert.False(grid.TryMove(cup, Floor(3)));
            Assert.AreSame(cup, cabinet.PrimaryMount);
            Assert.True(grid.TryMove(island, Floor(4, 4, 2, 90)));
            Assert.AreSame(left, island.PrimaryMount);
            Assert.True(grid.Plan(FurnitureKind.SurfaceItem, Floor(4, 5), left).Valid);
            Assert.False(grid.Plan(FurnitureKind.SurfaceItem, Floor(4, 4), left).Valid);
            Assert.True(grid.TryRemove(island));
            history.Undo();
            Assert.AreSame(left, island.PrimaryMount);
            Assert.AreSame(right, island.SecondaryMount);
        }

        [TestCase(2)]
        [TestCase(3)]
        public void EitherCoveredTileBlocksBothIslandSlotsInBothPlacementOrders(int x)
        {
            Assert.True(grid.TryMount("cupboard", 100, North(x), 1, out var cupboard, fixture: WallFixture.Cupboard));
            Assert.AreEqual(SurfaceType.None, cupboard.Surface);
            Assert.True(grid.TryPlace("island", 200, Floor(2, 7, 2), out var island, FurnitureKind.Counter));
            Assert.False(Accessory(2, out _));
            Assert.False(Accessory(3, out _));
            Assert.True(grid.TryMoveMount(cupboard, North(6)));
            Assert.True(Accessory(5 - x, out var cup));
            Assert.False(grid.TryMoveMount(cupboard, North(x)));
            Assert.False(grid.TryMount("second", 100, North(x), 1, out _, fixture: WallFixture.Cupboard));
            Assert.False(grid.TryMove(island, Floor(5, 7, 2)));
            Assert.False(grid.TryMove(island, Floor(6, 6, 2, 90)));
            Assert.True(grid.TryPlace("counter", 100, Floor(6), out _, FurnitureKind.Counter));
            Assert.False(grid.TryMove(cup, Floor(6)));
            Assert.True(grid.TryRemove(cupboard));
            Assert.True(grid.Plan(FurnitureKind.SurfaceItem, Floor(6), cup).Valid);
            history.Undo();
            Assert.False(grid.TryMove(cup, Floor(6)));
            history.Redo();
            Assert.True(grid.TryMove(cup, Floor(6)));
        }

        [Test]
        public void HoodNeedsAnOvenOnItsOwnSideAndCannotBeLeftBehind()
        {
            var face = North(1);
            Assert.False(grid.TryMount("hood", 100, face, 1, out _, fixture: WallFixture.RangeHood));
            Assert.True(grid.TryPlace("counter", 100, Floor(2), out _, FurnitureKind.Counter));
            Assert.False(grid.TryMount("hood", 100, North(2), 1, out _, fixture: WallFixture.RangeHood));
            Assert.True(grid.TryPlace("oven", 800, Floor(1), out var oven, FurnitureKind.Oven));
            Assert.True(grid.TryMount("hood", 100, face, 1, out var hood, fixture: WallFixture.RangeHood));
            Assert.False(grid.TryMoveMount(hood, North(2)));
            Assert.False(grid.TryMoveMount(hood, North(3)));
            Assert.False(grid.TryMove(oven, Floor(3)));
            Assert.False(grid.TryRemove(oven));
            Assert.True(grid.TryMove(oven, Floor(1, 7, 1, 90)));
            Assert.True(grid.TryPlace("oven", 800, Floor(4), out var other, FurnitureKind.Oven));
            Assert.True(grid.TryMoveMount(hood, North(4)));
            Assert.False(grid.TryRemove(other));
            Assert.True(grid.TryRemove(oven));
            history.Undo();
            history.Undo();
            Assert.False(grid.TryRemove(oven));
            Assert.True(grid.TryRemove(hood));
            Assert.True(grid.TryRemove(oven));
        }

        [Test]
        public void OppositeWallFaceDoesNotBlockTheKitchen()
        {
            Assert.True(grid.TryEditRoom(new RectInt(2, 2, 4, 4)));
            var face = new WallFace(new Vector2Int(3, 6), true, true);
            Assert.True(grid.TryPlace("oven", 800, Floor(3, 5), out _, FurnitureKind.Oven));
            Assert.False(grid.TryMount("hood", 100, face, 1, out _, fixture: WallFixture.RangeHood));
            Assert.True(grid.TryMount("cupboard", 100, face, 1, out _, fixture: WallFixture.Cupboard));
            Assert.True(grid.TryMount("hood", 100, new WallFace(face.Origin, true, false), 1, out _, fixture: WallFixture.RangeHood));
            Assert.True(grid.TryPlace("counter", 100, Floor(3, 6), out _, FurnitureKind.Counter));
            Assert.False(grid.TryPlace("item", 40, Floor(3, 6), out _, FurnitureKind.SurfaceItem));
        }

        [TestCase("Fridge", 20, 1)]
        [TestCase("Mini fridge", 11, 1)]
        [TestCase("Dishwasher", 16, 1)]
        [TestCase("Kitchen sink", 16, 1)]
        [TestCase("Coffee bar", 11, 2)]
        [TestCase("Coffee maker", 32, 1)]
        [TestCase("Coffee supplies", 11, 1)]
        [TestCase("Vending machine", 16, 1)]
        [TestCase("Counter", 32, 1)]
        public void KitchenChoicesArePlayable(string name, int count, int width)
        {
            var book = Resources.Load<BuildCatalogue>("BuildCatalogue");
            var entry = System.Array.Find(book.items, e => e.label == name);
            Assert.NotNull(entry);
            Assert.True(entry.Matches(BuildRoom.Kitchen, BuildCategory.All));
            Assert.AreEqual(BuildTool.Prop, entry.tool);
            Assert.AreEqual(count, entry.ChoiceCount);
            for (int i = 0; i < count; i++)
            {
                Assert.NotNull(entry.ModelAt(i));
                Assert.AreEqual(new Vector2Int(width, 1), entry.SizeAt(i));
                if (name == "Counter" && entry.variants[i].variant == "Slab")
                    Assert.NotNull(entry.variants[i].companion);
            }
        }

        [Test]
        public void KitchenHasNoPreviewOnlyCards()
        {
            var book = Resources.Load<BuildCatalogue>("BuildCatalogue");
            foreach (var entry in book.items)
                if ((entry.rooms & BuildRoom.Kitchen) != 0)
                    Assert.AreNotEqual(BuildTool.Preview, entry.tool, entry.label);
        }

        [Test]
        public void FridgeUsesOneTileAndChecksOverheadObstructionsInEitherOrder()
        {
            Assert.True(grid.TryMount("cupboard", 100, North(3), 1, out var cupboard, fixture: WallFixture.Cupboard));
            Assert.False(grid.TryPlace("fridge", 400, Floor(3), out _, FurnitureKind.Fridge));
            Assert.True(grid.TryPlace("fridge", 400, Floor(2), out var fridge, FurnitureKind.Fridge));
            Assert.False(grid.TryPlace("wide", 400, Floor(4, 7, 2), out _, FurnitureKind.Fridge));
            Assert.True(grid.TryPlace("cabinet", 100, Floor(1), out _, FurnitureKind.Counter));
            Assert.True(grid.TryMove(fridge, Floor(2, rotation: 90)));
            Assert.AreEqual(Vector2Int.one, fridge.OccupiedArea.size);
            Assert.IsNull(grid.ItemAt(new Vector2Int(2, 6)));
            Assert.False(grid.TryMoveMount(cupboard, North(2)));
            Assert.False(grid.TryMove(fridge, Floor(3, rotation: 90)));
            Assert.True(grid.TryRemove(cupboard));
            Assert.True(grid.TryMove(fridge, Floor(3, rotation: 90)));
            Assert.False(grid.TryMount("shelf", 60, North(2), 2, out _, MountLevel.Upper));
            Assert.AreSame(fridge, grid.ItemAt(new Vector2Int(3, 7)));
            history.Undo();
            Assert.True(grid.TryMount("shelf", 60, North(3), 2, out _, MountLevel.Upper));
            Assert.False(grid.TryMove(fridge, Floor(3, rotation: 90)));
            Assert.False(grid.TryPlace("vending", 500, Floor(4), out _, FurnitureKind.VendingMachine));
            Assert.True(grid.TryPlace("mini", 200, Floor(4), out _, FurnitureKind.MiniFridge));
        }

        [Test]
        public void KitchenCardsDefineTheirOwnPlacementRules()
        {
            var book = Resources.Load<BuildCatalogue>("BuildCatalogue");
            BuildCatalogue.Entry Card(string label) => System.Array.Find(book.items, e => e.label == label);
            CollectionAssert.AreEqual(new[] { Vector3.zero }, book.surfaceSlots.For(SurfaceType.Counter));
            Assert.AreEqual(2, book.surfaceSlots.For(SurfaceType.Counter, 2).Length);
            Assert.AreEqual(WallFixture.RangeHood, Card("Range hood").fixture);
            Assert.AreEqual(WallFixture.Cupboard, Card("Wall cupboard").fixture);
            Assert.False(Card("Wall cupboard").IsWallShelf);
            Assert.AreEqual(FurnitureKind.Oven, Card("Oven").propKind);
            foreach (string label in new[] { "Counter", "Base cabinet", "Kitchen island" })
                Assert.AreEqual(FurnitureKind.Counter, Card(label).propKind);
            foreach (string label in new[] { "Microwave", "Toaster" })
                Assert.AreEqual(SurfaceType.Counter, Card(label).allowedSurfaces);
            foreach (string label in new[] { "Coffee mug", "Tea flask", "Tea tins", "Lunch box", "Cup noodles", "Snack bowl" })
                Assert.True(Card(label).allowedSurfaces.HasFlag(SurfaceType.Counter | SurfaceType.DiningTable));
        }
    }
}
