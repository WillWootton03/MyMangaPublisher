using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class BathroomTests
    {
        TileGrid grid;
        BuildHistory history;
        static FloorPlacement Tile(int x, int y, int turn = 0) => new(new Vector2Int(x, y), Vector2Int.one, turn);
        static FloorPlacement Stall(int x, int y, int turn = 0) => new(new Vector2Int(x, y), new Vector2Int(2, 2), turn);
        static WallFace North(int x) => new(new Vector2Int(x, 8), true, false);

        [SetUp]
        public void Setup()
        {
            grid = new TileGrid(8, 8);
            history = grid.StartBuildHistory();
        }

        [TestCase(0)]
        [TestCase(90)]
        [TestCase(180)]
        [TestCase(270)]
        public void OnlyOneToiletFitsAndFollowsItsStall(int rotation)
        {
            var pose = Stall(2, 3, rotation);
            Assert.True(grid.TryPlace("stall", 200, pose, out var stall, FurnitureKind.ToiletStall));
            foreach (var cell in pose.Area.allPositionsWithin)
            {
                var slot = grid.Plan(FurnitureKind.Toilet, Tile(cell.x, cell.y));
                Assert.True(slot.Valid);
                Assert.AreSame(stall, slot.TargetSurface);
                Assert.AreEqual(pose.Area, slot.Area);
            }
            Assert.False(grid.TryPlace("chair", 100, Tile(3, 4), out _, FurnitureKind.Chair));
            Assert.False(grid.TryPlace("plant", 20, Tile(3, 4), out _, FurnitureKind.SurfaceItem));
            Assert.True(grid.TryPlace("wc", 400, Tile(3, 4), out var toilet, FurnitureKind.Toilet));
            Assert.False(grid.TryPlace("second", 400, Tile(2, 3), out _, FurnitureKind.Toilet));
            Assert.AreSame(toilet, stall.PrimaryMount);
            Assert.AreSame(stall, toilet.AttachedTo);
            Assert.AreEqual(rotation, toilet.Placement.Rotation);
            Assert.AreEqual(0, toilet.OccupiedArea.size.sqrMagnitude);
            Assert.True(grid.TryMove(stall, Stall(4, 6, (rotation + 90) % 360)));
            Assert.AreEqual(stall.Placement.Rotation, toilet.Placement.Rotation);
            Assert.AreEqual(stall.Placement.Area.min, toilet.Placement.Area.min);
            Assert.IsNull(grid.ItemAt(pose.Area.min));
            Assert.False(grid.TryMove(toilet, Tile(0, 0)));
            Assert.AreSame(stall, toilet.AttachedTo);
            Assert.True(grid.TryMove(toilet, Tile(0, 0, 180)));
            Assert.IsNull(stall.PrimaryMount);
            Assert.AreSame(toilet, grid.ItemAt(Vector2Int.zero));
            Assert.True(history.Undo());
            Assert.AreSame(toilet, stall.PrimaryMount);
            Assert.True(grid.TryRemove(stall));
            Assert.AreEqual(0m, grid.AssetCost);
            Assert.True(history.Undo());
            Assert.AreEqual(600m, grid.AssetCost);
            Assert.AreSame(toilet, stall.PrimaryMount);
            Assert.True(history.Redo());
            Assert.IsNull(grid.ItemAt(new Vector2Int(4, 6)));
        }

        [Test]
        public void ToiletMovesAwayAndIntoAStallWithoutTakingTheRoll()
        {
            Assert.True(grid.TryPlace("stall", 200, Stall(3, 6), out var stall, FurnitureKind.ToiletStall));
            Assert.True(grid.TryPlace("wc", 400, Tile(1, 7, 90), out var toilet, FurnitureKind.Toilet));
            Assert.True(grid.TryMount("roll", 60, North(1), 1, out var roll, fixture: WallFixture.ToiletRoll));
            Assert.False(grid.TryMove(toilet, Tile(1, 7))); // roll behind tank
            Assert.True(grid.TryMove(toilet, Tile(1, 7, 270)));
            Assert.True(grid.TryMove(toilet, Tile(1, 5)));
            Assert.AreSame(roll, grid.MountAt(North(1)));
            Assert.True(grid.IsFree(Tile(2, 7).Area));
            Assert.False(grid.TryMove(toilet, Tile(1, 7)));
            Assert.True(grid.TryMove(toilet, Tile(1, 7, 90)));
            Assert.True(grid.TryMove(toilet, Tile(3, 7)));
            Assert.AreSame(toilet, stall.PrimaryMount);
            Assert.AreSame(roll, grid.MountAt(North(1)));
            Assert.False(grid.TryMoveMount(roll, North(3)));
            Assert.True(history.Undo());
            Assert.AreSame(toilet, grid.ItemAt(new Vector2Int(1, 7)));
            Assert.True(grid.TryRemove(toilet));
            Assert.AreSame(roll, grid.MountAt(North(1)));
            Assert.True(history.Undo());
            Assert.True(grid.TryRemove(roll));
            Assert.AreSame(toilet, grid.ItemAt(new Vector2Int(1, 7)));
        }

        [Test]
        public void RollMovesIndependentlyAndChecksOnlyTheDestination()
        {
            Assert.True(grid.TryMount("roll", 60, North(1), 1, out var roll, fixture: WallFixture.ToiletRoll));
            Assert.False(grid.TryPlace("wc", 400, Tile(1, 7), out _, FurnitureKind.Toilet));
            Assert.False(grid.TryPlace("stall", 200, Stall(1, 6), out _, FurnitureKind.ToiletStall));
            Assert.True(grid.TryPlace("wc", 400, Tile(1, 7, 90), out var toilet, FurnitureKind.Toilet));
            Assert.True(grid.TryPlace("other", 400, Tile(5, 7), out var other, FurnitureKind.Toilet));
            Assert.True(grid.TryMoveMount(roll, North(3)));
            Assert.AreSame(toilet, grid.ItemAt(new Vector2Int(1, 7)));
            Assert.IsNull(grid.MountAt(North(1)));
            Assert.False(grid.TryMoveMount(roll, North(5)));
            Assert.AreSame(roll, grid.MountAt(North(3)));
            Assert.True(grid.TryMove(other, Tile(5, 7, 270)));
            Assert.True(grid.TryMoveMount(roll, North(5)));
            Assert.True(history.Undo());
            Assert.AreSame(roll, grid.MountAt(North(3)));
            Assert.True(history.Redo());
            Assert.AreSame(roll, grid.MountAt(North(5)));
        }

        [Test]
        public void RollChecksTheRoomFacingTileOnly()
        {
            Assert.True(grid.TryEditRoom(new RectInt(2, 2, 4, 4)));
            Assert.True(grid.TryPlace("wc", 400, Tile(3, 5, 90), out _, FurnitureKind.Toilet));
            Assert.True(grid.TryPlace("stall", 200, Stall(3, 6), out _, FurnitureKind.ToiletStall));
            var edge = new Vector2Int(3, 6);
            Assert.False(grid.CanMount(new WallFace(edge, true, true), 1, fixture: WallFixture.ToiletRoll));
            Assert.True(grid.CanMount(new WallFace(edge, true, false), 1, fixture: WallFixture.ToiletRoll));
        }

        [TestCase(0)]
        [TestCase(90)]
        [TestCase(180)]
        [TestCase(270)]
        public void RollFitsEitherSideButNotBehindTheToilet(int rotation)
        {
            var pose = Tile(3, 3, rotation);
            var cell = pose.Area.min;
            var side = new Vector2Int(pose.Forward.y, -pose.Forward.x);
            WallFace Face(Vector2Int direction) =>
                new(Vector2Int.Max(cell, cell + direction), direction.y != 0, direction.x + direction.y < 0);
            foreach (var direction in new[] { side, -side, pose.Forward })
            {
                var face = Face(direction);
                var end = face.Origin + (face.Horizontal ? Vector2Int.right : Vector2Int.up);
                Assert.True(grid.TryEditWalls(new WallRun(face.Origin, end)));
            }
            Assert.True(grid.TryPlace("wc", 400, pose, out _, FurnitureKind.Toilet));
            Assert.False(grid.CanMount(Face(pose.Forward), 1, fixture: WallFixture.ToiletRoll));
            Assert.True(grid.TryMount("roll", 60, Face(side), 1, out var roll, fixture: WallFixture.ToiletRoll));
            Assert.True(grid.TryMoveMount(roll, Face(-side)));
            Assert.False(grid.TryMoveMount(roll, Face(pose.Forward)));
        }

        [Test]
        public void StandingTileFollowsLooseToiletAndIsReleasedInsideStall()
        {
            var front = Tile(3, 2).Area;
            Assert.True(grid.TryPlace("stall", 200, Stall(0, 0), out var stall, FurnitureKind.ToiletStall));
            Assert.True(grid.TryPlace("wc", 400, Tile(3, 3), out var toilet, FurnitureKind.Toilet));
            Assert.False(grid.IsFree(front));
            Assert.True(grid.TryMove(toilet, Tile(0, 0)));
            Assert.True(grid.IsFree(front));
            Assert.True(history.Undo());
            Assert.False(grid.IsFree(front));
            Assert.True(history.Redo());
            Assert.True(grid.IsFree(front));
            Assert.True(grid.TryRemove(stall));
            Assert.True(history.Undo());
            Assert.AreSame(toilet, stall.PrimaryMount);
            Assert.True(grid.TryPlace("sink", 200, Tile(3, 2), out _, FurnitureKind.BathroomSink));
            Assert.False(grid.TryMove(toilet, Tile(3, 3)));
            Assert.True(grid.TryMove(toilet, Tile(3, 3, 90)));
            Assert.False(grid.TryMove(toilet, Tile(3, 3, 0)));
            Assert.False(grid.IsFree(Tile(2, 3).Area));
        }

        [Test]
        public void ShowersFitOneTileWithoutReservingAnApproach()
        {
            var card = Resources.Load<BuildCatalogue>("BuildCatalogue").items.Single(e => e.label == "Shower stall");
            Assert.AreEqual(FurnitureKind.Shower, card.propKind);
            for (int i = 0; i < card.ChoiceCount; i++)
                Assert.AreEqual(Vector2Int.one, card.SizeAt(i));
            Assert.False(grid.TryPlace("wide", 800, Stall(2, 2), out _, FurnitureKind.Shower));
            Assert.True(grid.TryPlace("shower", 800, Tile(0, 0), out _, FurnitureKind.Shower));
            Assert.True(grid.TryPlace("shower", 800, Tile(0, 1), out _, FurnitureKind.Shower));
            Assert.True(grid.TryPlace("sink", 200, Tile(1, 0), out _, FurnitureKind.BathroomSink));
        }

        [Test]
        public void BathroomAssetsAreSelectableInOneCardPerFamily()
        {
            var book = Resources.Load<BuildCatalogue>("BuildCatalogue");
            var menu = new BuildFilter(book.items);
            menu.SetRoom(System.Array.IndexOf(BuildFilter.Rooms, "Bathroom"));
            var cards = menu.Results.Where(e => e.rooms == BuildRoom.Bathroom).ToArray();
            Assert.AreEqual(15, cards.Length);
            Assert.True(menu.Results.Any(e => e.label == "Trash can"));
            foreach (var card in cards)
            {
                Assert.True(card.UsesModel, card.label);
                Assert.AreEqual(40, card.ChoiceCount, card.label);
                Assert.AreEqual(5, card.variants.Select(v => v.era).Distinct().Count(), card.label);
            }
            Assert.AreEqual(FurnitureKind.Toilet, cards.Single(e => e.label == "Toilet").propKind);
            Assert.AreEqual(FurnitureKind.ToiletStall, cards.Single(e => e.label == "Toilet stall").propKind);
            Assert.AreEqual(WallFixture.ToiletRoll, cards.Single(e => e.label == "Toilet roll").fixture);
        }
    }
}
