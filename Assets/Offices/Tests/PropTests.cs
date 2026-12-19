using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class PropTests
    {
        BuildCatalogue catalogue;

        [SetUp]
        public void LoadCatalogue()
        {
            catalogue = Resources.Load<BuildCatalogue>("BuildCatalogue");
        }

        static FloorPlacement Cell(Vector2Int at, int rotation = 0) =>
            new FloorPlacement(at, Vector2Int.one, rotation);

        [TestCase(true)]
        [TestCase(false)]
        public void DeskHasOneComputerAndOneAccessoryInEitherOrder(bool computerFirst)
        {
            var grid = new TileGrid(10, 10);
            var history = grid.StartBuildHistory();
            var tile = new Vector2Int(4, 4);
            var pose = new FloorPlacement(tile, new Vector2Int(2, 1));
            Assert.True(grid.TryPlace("desk", 300, pose, out var desk, FurnitureKind.Desk));
            Assert.True(grid.TryPlace("chair", 80, Cell(tile), out var chair, FurnitureKind.Chair));
            var first = computerFirst ? FurnitureKind.Computer : FurnitureKind.SurfaceItem;
            var next = computerFirst ? FurnitureKind.SurfaceItem : FurnitureKind.Computer;
            Assert.True(grid.TryPlace("first", 40, Cell(tile), out _, first));
            Assert.True(grid.TryPlace("next", 40, Cell(tile + Vector2Int.right), out _, next));
            var books = desk.SecondaryMount;
            var pc = desk.ConnectedComputer;
            Assert.NotNull(pc);
            Assert.AreEqual(FurnitureKind.SurfaceItem, books.Kind);
            Assert.False(grid.TryPlace("plant", 40, Cell(tile), out _, FurnitureKind.SurfaceItem));
            Assert.False(grid.TryPlace("another", 500, Cell(tile), out _, FurnitureKind.Computer));
            Assert.True(grid.TryRemove(books));
            Assert.AreSame(pc, desk.ConnectedComputer);
            Assert.True(history.Undo());
            Assert.True(grid.TryRemove(pc));
            Assert.AreSame(books, desk.SecondaryMount);
            Assert.True(history.Undo());
            for (int turn = 0; turn < 4; turn++)
            {
                pose = pose.RotateClockwise(tile);
                Assert.True(grid.TryMove(desk, pose));
                Assert.AreEqual(pose.Rotation, books.Placement.Rotation);
                Assert.AreEqual(pc.Placement, books.Placement);
                Vector2 offset = DeskLayout.AccessoryCenter(pose) - pose.Area.center;
                Assert.Less(Vector2.Dot(offset, pose.Forward), 0);
                Assert.Greater(Vector2.Dot(offset, new Vector2(-pose.Forward.y, pose.Forward.x)), 0);
            }
            Assert.True(grid.TryRemove(desk));
            Assert.Zero(grid.AssetCost);
            Assert.True(history.Undo());
            Assert.AreSame(pc, desk.ConnectedComputer);
            Assert.AreSame(books, desk.SecondaryMount);
            Assert.AreSame(chair, desk.ConnectedChair);
            Assert.AreEqual(460m, grid.AssetCost);
        }

        [Test]
        public void RotatingCoolerReleasesOnlyItsShareOfAStandingTile()
        {
            var grid = new TileGrid(12, 8);
            var history = grid.StartBuildHistory();
            var tile = new Vector2Int(10, 5);
            var top = tile + Vector2Int.up;
            var shared = new RectInt(tile, Vector2Int.one);
            var rotated = Cell(top, 90);
            var next = new RectInt(rotated.InteractionTile, Vector2Int.one);
            Assert.True(grid.TryPlace("cooler", 100, Cell(top, 0), out var a, FurnitureKind.WaterCooler));
            Assert.True(grid.TryPlace("cooler", 100, Cell(tile + Vector2Int.down, 180), out var b, FurnitureKind.WaterCooler));
            Assert.True(grid.TryMove(a, rotated));
            Assert.False(grid.IsFree(shared));
            Assert.False(grid.IsFree(next));
            Assert.True(history.Undo());
            Assert.True(grid.IsFree(next));
            Assert.False(grid.IsFree(shared));
            Assert.True(history.Redo());
            Assert.True(grid.TryRemove(b));
            Assert.True(grid.IsFree(shared));
            Assert.False(grid.IsFree(next));
            Assert.True(grid.TryRemove(a));
            Assert.True(grid.IsFree(next));
        }

        [TestCase(FurnitureKind.WaterCooler, 0)]
        [TestCase(FurnitureKind.WaterCooler, 90)]
        [TestCase(FurnitureKind.WaterCooler, 180)]
        [TestCase(FurnitureKind.WaterCooler, 270)]
        [TestCase(FurnitureKind.Toilet, 0)]
        [TestCase(FurnitureKind.Toilet, 90)]
        [TestCase(FurnitureKind.Toilet, 180)]
        [TestCase(FurnitureKind.Toilet, 270)]
        public void FrontTileMustRemainReachable(FurnitureKind kind, int rotation)
        {
            var grid = new TileGrid(9, 9);
            var center = new Vector2Int(4, 4);
            var pose = Cell(center, rotation);
            var standing = pose.InteractionTile;
            var edge = center - pose.Forward * 4;
            Assert.False(grid.Plan(kind, Cell(edge, rotation)).Valid);
            Assert.True(grid.Plan(kind, Cell(edge, (rotation + 180) % 360)).Valid);
            Assert.True(grid.TryPlace("bin", 25, Cell(standing), out var bin, FurnitureKind.Bin));
            Assert.False(grid.TryPlace("fixture", 100, pose, out _, kind));
            Assert.True(grid.TryMove(bin, Cell(center + pose.Forward)));
            Assert.True(grid.TryPlace("fixture", 100, pose, out var fixture, kind));
            Assert.False(grid.TryMove(fixture, Cell(center, (rotation + 180) % 360)));
            Assert.False(grid.TryMove(bin, Cell(standing)));
            Assert.True(grid.TryPlace("rug", 50, Cell(standing), out _, FurnitureKind.Rug));
            Assert.False(grid.TryEditRoom(new RectInt(standing, Vector2Int.one)));
            var origin = Vector2Int.Max(center, standing);
            var run = new WallRun(origin, origin + (pose.Forward.y == 0 ? Vector2Int.up : Vector2Int.right));
            Assert.False(grid.TryEditWalls(run));
            Assert.True(grid.TryMove(fixture, Cell(standing, rotation)));
            Assert.True(grid.TryEditWalls(run));
            Assert.True(grid.TryRemove(fixture));
            Assert.False(grid.Plan(kind, pose).Valid);
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void MiddleShelfChecksBothCellsWhenUpperIsMovedOrDeleted(bool horizontal, bool positive)
        {
            var grid = new TileGrid(10, 10);
            var history = grid.StartBuildHistory();
            int edge = positive ? 0 : 10;
            var face = new WallFace(horizontal ? new Vector2Int(4, edge) : new Vector2Int(edge, 4), horizontal, positive);
            grid.RegisterHeight("second", .2225f);
            grid.RegisterHeight("floor", .863f);
            grid.RegisterHeight("desk", .76f);
            var a = Cell(face.AdjacentTile);
            var b = Cell(face.AdjacentTile + (horizontal ? Vector2Int.right : Vector2Int.up));
            Assert.True(grid.CanMount(face, 2, level: MountLevel.Lower));
            Assert.True(grid.TryMount("first", 60, face, 2, out var upper, MountLevel.Upper));
            Assert.True(grid.TryPlace("floor", 40, b, out var floorProp, FurnitureKind.FloorPlant));
            Assert.False(grid.TryMount("second", 60, face, 2, out _, MountLevel.Lower));
            Assert.True(grid.TryMove(floorProp, Cell(new Vector2Int(5, 5))));
            Assert.True(grid.TryMount("second", 60, face, 2, out var lower, MountLevel.Lower));
            Assert.True(grid.TryPlace("pen cup", 40, b, out var pen, FurnitureKind.SurfaceItem, lower));
            Assert.False(grid.TryMove(floorProp, a));
            Assert.False(grid.TryMove(floorProp, b));
            Assert.True(grid.TryPlace("rug", 80, b, out _, FurnitureKind.Rug));
            Assert.True(grid.TryPlace("desk", 300, new FloorPlacement(a.Area.min, new Vector2Int(2,1), horizontal ? 0 : 90), out var desk, FurnitureKind.Desk));
            Assert.True(grid.TryRemove(desk));
            Assert.True(grid.TryRemove(upper));
            Assert.IsNull(grid.MountAt(face, MountLevel.Upper));
            Assert.AreSame(lower, grid.MountAt(face, MountLevel.Lower));
            Assert.AreSame(pen, lower.SecondaryMount);
            Assert.False(grid.IsFree(a.Area) || grid.IsFree(b.Area));
            Assert.False(grid.TryMove(floorProp, b));
            Assert.True(history.Undo());
            Assert.AreSame(lower, grid.MountAt(face, MountLevel.Lower));
            Assert.False(grid.IsFree(a.Area) || grid.IsFree(b.Area));
            var other = new WallFace(Vector2Int.zero, horizontal, true);
            Assert.True(grid.TryMoveMount(upper, other));
            Assert.AreEqual(MountLevel.Lower, lower.Level);
            Assert.False(grid.IsFree(a.Area) || grid.IsFree(b.Area));
            Assert.True(history.Undo());
            Assert.AreEqual(MountLevel.Lower, lower.Level);
            Assert.False(grid.IsFree(b.Area));
            Assert.True(grid.TryRemove(lower));
            Assert.True(grid.TryMove(floorProp, b));
        }

        [Test]
        public void MiddleShelfCanGoFirstAndOnlyItsOwnHeightChangesFloorAccess()
        {
            var grid = new TileGrid(10, 10);
            var history = grid.StartBuildHistory();
            var face = new WallFace(new Vector2Int(3, 0), true, true);
            var cells = new RectInt(face.AdjacentTile, new Vector2Int(2, 1));
            Assert.True(grid.TryMount("middle", 60, face, 2, out var middle, MountLevel.Lower));
            Assert.False(grid.IsFree(cells));
            Assert.True(grid.TryMount("upper", 60, face, 2, out var upper, MountLevel.Upper));
            Assert.False(grid.TryMoveMount(middle, face, MountLevel.Upper));
            Assert.True(grid.TryRemove(upper));
            Assert.AreEqual(MountLevel.Lower, middle.Level);
            Assert.False(grid.IsFree(cells));
            Assert.True(history.Undo());
            Assert.True(history.Redo());
            Assert.False(grid.IsFree(cells));
            Assert.True(grid.TryMoveMount(middle, face, MountLevel.Upper));
            Assert.True(grid.IsFree(cells));
            Assert.True(history.Undo());
            Assert.False(grid.IsFree(cells));
            Assert.True(history.Redo());
            Assert.True(grid.IsFree(cells));
            grid.RegisterHeight("bin", .642f);
            grid.RegisterHeight("middle", .2225f);
            Assert.True(grid.TryPlace("bin", 25, Cell(face.AdjacentTile), out _, FurnitureKind.Bin));
            Assert.True(grid.TryMoveMount(middle, face, MountLevel.Lower));
            Assert.AreEqual(MountLevel.Lower, middle.Level);
        }

        [TestCase(.099f, false)]
        [TestCase(.1f, false)]
        [TestCase(.101f, true)]
        public void MiddleShelfRequiresMoreThanOneTenthClearanceInEitherOrder(float gap, bool fits)
        {
            var grid = new TileGrid(8, 8);
            var face = new WallFace(new Vector2Int(3, 0), true, true);
            var pose = Cell(face.AdjacentTile);
            grid.RegisterHeight("board", .2225f);
            grid.RegisterHeight("prop", .88875f - gap);
            Assert.True(grid.TryPlace("rug", 20, pose, out _, FurnitureKind.Rug));
            Assert.True(grid.TryPlace("prop", 20, pose, out var prop));
            Assert.AreEqual(fits, grid.CanMount(face, 2, level: MountLevel.Lower, assetId: "board"));
            Assert.AreEqual(fits, grid.TryMount("board", 60, face, 2, out var board, MountLevel.Lower));
            Assert.True(grid.TryMove(prop, Cell(new Vector2Int(5, 5))));
            if (board == null) Assert.True(grid.TryMount("board", 60, face, 2, out board, MountLevel.Lower));
            Assert.AreEqual(fits, grid.Plan(prop.Kind, pose, prop).Valid);
            Assert.AreEqual(fits, grid.TryMove(prop, pose));
            Assert.True(grid.TryRemove(prop));
            Assert.AreEqual(fits, grid.TryPlace("prop", 20, pose, out _));
            Assert.NotNull(grid.RugAt(face.AdjacentTile));
        }

        [Test]
        public void DeskAndContentsMustClearTheMiddleShelfTogether()
        {
            var grid = new TileGrid(8, 8);
            var face = new WallFace(new Vector2Int(3, 0), true, true);
            var pose = new FloorPlacement(face.AdjacentTile, new Vector2Int(2, 1));
            grid.RegisterHeight("board", .2225f);
            grid.RegisterHeight("desk", .76f);
            grid.RegisterHeight("monitor", .4415f);
            grid.RegisterHeight("pen", .09f, SurfaceType.Desk);
            Assert.True(grid.TryMount("board", 60, face, 2, out var board, MountLevel.Lower));
            Assert.True(grid.TryPlace("desk", 300, pose, out var desk, FurnitureKind.Desk));
            Assert.False(grid.TryPlace("monitor", 500, Cell(face.AdjacentTile), out _, FurnitureKind.Computer));
            Assert.False(grid.TryPlace("pen", 30, Cell(face.AdjacentTile), out _, FurnitureKind.SurfaceItem));
            Assert.True(grid.TryMoveMount(board, face, MountLevel.Upper));
            Assert.True(grid.TryPlace("monitor", 500, Cell(face.AdjacentTile), out _, FurnitureKind.Computer));
            Assert.False(grid.TryMoveMount(board, face, MountLevel.Lower));
            Assert.True(grid.TryMove(desk, new FloorPlacement(new Vector2Int(1, 4), pose.Size)));
            Assert.True(grid.TryMoveMount(board, face, MountLevel.Lower));
            Assert.False(grid.TryMove(desk, pose));
        }

        [Test]
        public void StyleChangesCannotExceedTheRemainingHeight()
        {
            var grid = new TileGrid(8, 8);
            var face = new WallFace(new Vector2Int(3, 0), true, true);
            var entry = System.Array.Find(catalogue.items, e => e.propKind == FurnitureKind.Bin && e.ChoiceCount > 1);
            string first = entry.ModelAt(0).name, next = entry.ModelAt(1).name;
            grid.RegisterHeight("board", .2225f);
            grid.RegisterHeight(first, .55f);
            grid.RegisterHeight(next, .8f);
            Assert.True(grid.TryMount("board", 60, face, 2, out _, MountLevel.Lower));
            Assert.True(grid.TryPlace(first, 20, Cell(face.AdjacentTile), out var bin, FurnitureKind.Bin));
            Assert.False(grid.TryChangeAppearance(bin, entry, 1));
            Assert.AreEqual(first, bin.AssetId);
        }

        [Test]
        public void BothShelfLevelsAndFourAccessoriesSurviveRoomRemoval()
        {
            var grid = new TileGrid(10, 10);
            var history = grid.StartBuildHistory();
            var room = new RectInt(2, 2, 6, 6);
            Assert.True(grid.TryEditRoom(room));
            var face = new WallFace(new Vector2Int(3, 2), true, true);
            Assert.True(grid.TryMount("high", 60, face, 2, out var high, MountLevel.Upper));
            Assert.True(grid.TryMount("low", 60, face, 2, out var low, MountLevel.Lower));
            Assert.False(grid.TryMount("third", 60, face, 2, out _, MountLevel.Upper));
            Assert.False(grid.TryMount("print", 60, face, 1, out _));
            Assert.False(grid.TryEditDoor(face));
            var left = Cell(face.AdjacentTile);
            var right = Cell(face.AdjacentTile + Vector2Int.right);
            foreach (var shelf in new[] { low, high })
            {
                Assert.False(grid.TryPlace("pc", 500, left, out _, FurnitureKind.Computer, shelf));
                Assert.True(grid.TryPlace("books", 40, left, out _, FurnitureKind.SurfaceItem, shelf));
                Assert.True(grid.TryPlace("plant", 40, right, out _, FurnitureKind.SurfaceItem, shelf));
                Assert.False(grid.TryPlace("extra", 40, right, out _, FurnitureKind.SurfaceItem, shelf));
                Assert.False(grid.TryMove(shelf.PrimaryMount, right, shelf));
            }
            var plant = low.SecondaryMount;
            Assert.True(grid.TryRemove(high.PrimaryMount));
            Assert.True(grid.TryMove(plant, left, high));
            Assert.IsNull(low.SecondaryMount);
            Assert.AreSame(plant, high.PrimaryMount);
            Assert.True(grid.TryRemove(high.SecondaryMount));
            Assert.True(grid.TryMove(plant, right, high));
            Assert.AreSame(plant, high.SecondaryMount);
            for (int i = 0; i < 4; i++) Assert.True(history.Undo());
            Assert.AreSame(plant, low.SecondaryMount);
            var side = new WallFace(new Vector2Int(2, 3), false, true);
            Assert.True(grid.TryMoveMount(low, side, MountLevel.Upper));
            Assert.AreEqual(side.AdjacentTile + Vector2Int.up, plant.Placement.Area.min);
            Assert.True(history.Undo());
            Assert.True(grid.TryRemove(low));
            Assert.IsNull(plant.AttachedTo);
            Assert.IsFalse(grid.CanMount(face, 1));
            Assert.AreSame(high, grid.MountAt(face));
            Assert.True(history.Undo());
            Assert.True(grid.TryEditRoom(room, true));
            Assert.Zero(grid.AssetCost);
            Assert.IsNull(grid.MountAt(face));
            Assert.True(history.Undo());
            Assert.AreEqual(TileGrid.RoomCost(room) + 280m, grid.AssetCost);
            Assert.AreSame(plant, low.SecondaryMount);
            Assert.AreSame(low, grid.MountAt(face, MountLevel.Lower));
            Assert.AreSame(high, grid.MountAt(face, MountLevel.Upper));
            Assert.True(history.Redo());
            Assert.Zero(grid.AssetCost);
        }

        [Test]
        public void SurfaceCompatibilityAndRotationFollowTheItem()
        {
            var grid = new TileGrid(10, 10);
            var history = grid.StartBuildHistory();
            var cell = new Vector2Int(4, 4);
            var deskPose = new FloorPlacement(cell, new Vector2Int(2, 1), 90);
            Assert.True(grid.TryPlace("desk", 300, deskPose, out var desk, FurnitureKind.Desk));
            var phone = new SurfaceItem("phone", 100, Cell(cell, 90), SurfaceType.Desk);
            Assert.True(grid.TryPlace(phone));
            Assert.AreEqual(180, phone.Placement.Rotation);
            var face = new WallFace(new Vector2Int(2, 0), true, true);
            Assert.True(grid.TryMount("board", 60, face, 2, out var shelf, MountLevel.Upper));
            Assert.False(grid.TryMove(phone, Cell(face.AdjacentTile), shelf));
            Assert.True(grid.TryMove(phone, Cell(cell, 180)));
            Assert.AreEqual(270, phone.Placement.Rotation);
            Assert.True(grid.TryMove(desk, deskPose.RotateClockwise(cell)));
            Assert.AreEqual(0, phone.Placement.Rotation);
            Assert.True(history.Undo());
            Assert.True(history.Undo());
            Assert.AreEqual(180, phone.Placement.Rotation);
            Assert.AreSame(desk, phone.AttachedTo);
        }

        [Test]
        public void DeskAndFloorPropFiltersAreDisjoint()
        {
            foreach (var entry in catalogue.items)
            {
                if (entry.tool != BuildTool.Prop) continue;
                Assert.AreEqual(entry.IsAccessory && entry.allowedSurfaces.HasFlag(SurfaceType.Desk),
                    entry.Matches(BuildRoom.All, BuildCategory.DeskItems), entry.label);
                Assert.AreNotEqual(entry.IsAccessory, entry.Matches(BuildRoom.All, BuildCategory.FloorProps), entry.label);
            }
        }

        [Test]
        public void EveryPropHasAUniqueAssetAndFitsItsCatalogueFootprint()
        {
            var ids = new HashSet<string>();
            foreach (var entry in catalogue.items)
            {
                if (entry.tool != BuildTool.Prop) continue;
                var size = entry.label switch
                {
                    "Sofa" => new Vector2Int(3, 1),
                    "Stairs" => new Vector2Int(2, 4),
                    "Dining table" or "Toilet stall" or "Elevator" => new Vector2Int(2, 2),
                    "Credenza" or "Office lockers" or "Copier / printer" or "Standing whiteboard" or
                    "Standing presentation board" or "Waiting bench" or "Coffee table" or "TV stand" or
                    "Television" or "Reading table" or "Kitchen island" or "Coffee bar" or "Bathroom bench" => new Vector2Int(2, 1),
                    _ => entry.propKind == FurnitureKind.Bookshelf ? new Vector2Int(2, 1) : Vector2Int.one
                };
                Assert.AreEqual(size, entry.size, entry.label);
                Assert.Positive(entry.price, entry.label);
                int count = entry.HasVariants ? entry.variants.Length : 1;
                for (int i = 0; i < count; i++)
                {
                    var source = entry.ModelAt(i);
                    Assert.NotNull(source, entry.label);
                    Assert.True(ids.Add(source.name), source.name);
                    Assert.NotNull(source.GetComponentInChildren<MeshRenderer>(true), source.name);
                    if (entry.HasVariants) Assert.That(entry.variants[i].thumbnail, Is.InRange(0, 2002));

                    var grid = entry.propKind == FurnitureKind.Stairs
                        ? new OfficeBuilding(9, 10)[0] : new TileGrid(8, 8);
                    var origin = new Vector2Int(4, 4);
                    var pose = new FloorPlacement(origin, size);
                    bool onSurface = entry.IsAccessory;
                    if (onSurface) Assert.AreNotEqual(SurfaceType.None, entry.allowedSurfaces);
                    if (onSurface)
                    {
                        Assert.False(grid.TryPlace(source.name, entry.price, pose, out _, entry.propKind));
                        var desk = new FloorPlacement(origin, new Vector2Int(2, 1));
                        if (entry.label == "Cushion")
                            Assert.True(grid.TryPlace("seat", 80m, pose, out _, FurnitureKind.ReadingChair));
                        else if (entry.allowedSurfaces == SurfaceType.Counter)
                            Assert.True(grid.TryPlace("counter", 100m, pose, out _, FurnitureKind.Counter));
                        else Assert.True(grid.TryPlace("desk", 300m, desk, out _, FurnitureKind.Desk));
                    }
                    Assert.True(grid.TryPlace(source.name, entry.price, pose, out var item, entry.propKind, surfaces: entry.allowedSurfaces), source.name);
                    Assert.False(grid.TryPlace(source.name, entry.price, pose, out _, entry.propKind));
                    Assert.AreEqual(onSurface, item.AttachedTo != null);
                    Assert.False(grid.TryMove(item, pose.Shift(new Vector2Int(4, 0))));
                    if (onSurface) continue;

                    Assert.True(grid.TryMove(item, pose.RotateClockwise(origin)));
                    Assert.AreEqual(new Vector2Int(size.y, size.x), item.OccupiedArea.size);
                    foreach (var cell in item.OccupiedArea.allPositionsWithin)
                        Assert.AreSame(item, entry.propKind == FurnitureKind.CeilingLight ? grid.LightAt(cell) : grid.ItemAt(cell));
                    Assert.AreEqual((decimal)entry.price, grid.AssetCost);
                }
            }
            Assert.IsNotEmpty(ids);
        }

        [Test]
        public void CardsOfferOnlyExistingEraVariantAndStyleCombinations()
        {
            var filter = new BuildFilter(catalogue.items);
            filter.SetType(BuildCategory.Bins);
            Assert.AreEqual(3, filter.Results.Count);
            var bin = Card("Trash can");
            var recycling = Card("Recycling bin");
            var basket = Card("Wastebasket");
            Assert.AreEqual(40, bin.ChoiceCount);
            Assert.AreEqual(11, recycling.ChoiceCount);
            Assert.AreEqual(2, basket.ChoiceCount);
            foreach (var row in bin.variants) StringAssert.Contains("_Bin_", row.model.name);
            foreach (var row in recycling.variants) StringAssert.Contains("_RecyclingBin_", row.model.name);
            foreach (var row in basket.variants) StringAssert.Contains("_Wastebasket_", row.model.name);
            int style = bin.Resolve("2000s", "Box", "Honey");
            Assert.AreEqual("2000s_Bin_Line_Honey", bin.ModelAt(style).name);
            Assert.AreEqual(-1, bin.Resolve("Classic", "Box", "Honey"));
            Assert.AreEqual(-1, bin.Resolve("1970s", "Round", "Cherry"));
            Assert.AreEqual("Shared_RecyclingBin_Classic", recycling.ModelAt(recycling.Resolve("Classic", "Recycling", "Teal")).name);

            var ids = new HashSet<string>();
            foreach (var entry in catalogue.items)
            {
                if (!entry.UsesModel) continue;
                for (int i = 0; i < entry.ChoiceCount; i++)
                {
                    Assert.True(ids.Add(entry.ModelAt(i).name));
                    if (!entry.HasVariants) continue;
                    var row = entry.variants[i];
                    Assert.AreEqual(i, entry.Resolve(row.era, row.variant, row.style), entry.label);
                }
            }
            Assert.AreEqual(1865, ids.Count);
        }

        BuildCatalogue.Entry Card(string label) =>
            System.Array.Find(catalogue.items, e => e.DisplayName == label);

        [Test]
        public void WallArtKeepsSeparateFormatsAndSharedPrintColorways()
        {
            var filter = new BuildFilter(catalogue.items);
            filter.SetType(BuildCategory.WallArt);
            Assert.AreEqual(5, filter.Results.Count);
            foreach (var row in Card("Large painting").variants) StringAssert.EndsWith("_Painting", row.model.name);
            foreach (var row in Card("Poster").variants) StringAssert.EndsWith("_Poster", row.model.name);
            foreach (var row in Card("Framed picture").variants) StringAssert.EndsWith("_FramedPicture", row.model.name);
            Assert.AreEqual("1980s_FujiPrint_Standard", Card("Small painting").ModelAt(0).name);
            var prints = Card("Wall print");
            int morning = prints.Resolve("1980s", "Print", "Morning print");
            int panel = prints.Resolve("1980s", "Print", "Panel print");
            Assert.AreEqual("1980s_WallPrint_A", prints.ModelAt(morning).name);
            Assert.AreEqual("1980s_WallPrint_B", prints.ModelAt(panel).name);
            var grid = new TileGrid(8, 8);
            var face = new WallFace(new Vector2Int(2, 8), true, false);
            Assert.True(grid.TryMount(prints.ModelAt(morning).name, 60, face, 1, out var item));
            Assert.True(grid.TryChangeAppearance(item, prints, panel));
            Assert.AreSame(item, grid.MountAt(face));
            Assert.False(grid.TryChangeAppearance(item, Card("Poster"), 0));
            Assert.AreEqual(prints.ModelAt(panel).name, item.AssetId);
        }

        [Test]
        public void WiderMirrorMustFitAndUndoRestoresTheOriginalReservation()
        {
            var mirrors = System.Array.FindAll(catalogue.items, e => e.label == "Mirror");
            Assert.AreEqual(1, mirrors.Length);
            var mirror = mirrors[0];
            Assert.AreEqual(40, mirror.ChoiceCount);
            int wide = mirror.Resolve("2020s", "Arc", "Honey");
            var grid = new TileGrid(8,8);
            var history = grid.StartBuildHistory();
            var first = new WallFace(new Vector2Int(2,8),true,false);
            var second = new WallFace(new Vector2Int(3,8),true,false);
            Assert.True(grid.TryMount(mirror.ModelAt(0).name,60,first,1,out var item));
            Assert.True(grid.TryMount("print",60,second,1,out var other));
            Assert.False(grid.TryChangeAppearance(item, mirror, wide));
            Assert.AreEqual(1,item.Width);
            Assert.True(grid.TryRemove(other));
            Assert.True(grid.TryChangeAppearance(item, mirror, wide));
            Assert.AreSame(item,grid.MountAt(second));
            Assert.AreEqual(60m,grid.AssetCost);
            history.Undo();
            Assert.AreEqual(mirror.ModelAt(0).name,item.AssetId);
            Assert.IsNull(grid.MountAt(second));
            history.Redo();
            Assert.AreSame(item,grid.MountAt(second));
            Assert.AreEqual(mirror.ModelAt(wide).name,item.AssetId);
        }

        [TestCase(1, 1, RugType.Small)]
        [TestCase(2, 1, RugType.Small)]
        [TestCase(1, 2, RugType.Small)]
        [TestCase(2, 2, RugType.Medium)]
        [TestCase(3, 2, RugType.Large)]
        [TestCase(2, 3, RugType.Large)]
        [TestCase(4, 2, RugType.ExtraLarge)]
        [TestCase(2, 4, RugType.ExtraLarge)]
        [TestCase(3, 3, RugType.ExtraLarge)]
        [TestCase(2, 5, RugType.Long)]
        [TestCase(5, 2, RugType.Wide)]
        public void RugProportionsTakePriorityOnlyBeyondTwoToOne(int width, int depth, RugType expected)
        {
            Assert.AreEqual(expected, BuildCatalogue.ClassifyRug(new Vector2Int(width, depth)));
        }

        [Test]
        public void RugOverrideOnlyChangesTheName()
        {
            var entry = new BuildCatalogue.Entry { tool = BuildTool.Rug, size = new Vector2Int(2, 1) };
            Assert.AreEqual("Small rug", entry.DisplayName);
            entry.rugType = RugType.Wide;
            Assert.AreEqual("Wide rug", entry.DisplayName);
            Assert.AreEqual(new Vector2Int(2, 1), entry.SizeAt(0));
            entry.rugType = RugType.Auto;
            Assert.AreEqual("Small rug", entry.DisplayName);
        }

        [TestCase(1, "Small painting")]
        [TestCase(2, "Large painting")]
        [TestCase(3, "Extra large painting")]
        [TestCase(8, "Extra large painting")]
        public void OnlyPaintingsUseTheWallWidthForTheirName(int width, string expected)
        {
            var entry = new BuildCatalogue.Entry
            {
                tool = BuildTool.WallItem, category = BuildCategory.WallArt,
                size = new Vector2Int(width, 0), label = "Framed picture"
            };
            Assert.AreEqual("Framed picture", entry.DisplayName);
            entry.isPainting = true;
            Assert.AreEqual(expected, entry.DisplayName);
        }

        [TestCase(1, 9, 2, "Long rug")]
        [TestCase(2, 1, 7, "Small rug")]
        [TestCase(2, 2, 3, "Medium rug")]
        [TestCase(3, 2, 22, "Large rug")]
        [TestCase(3, 3, 4, "Extra large rug")]
        public void RugCardContainsOneSizeAndSwapsStylesInPlace(int width, int depth, int count, string name)
        {
            var rug = Card(name);
            Assert.NotNull(rug, name);
            var size = new Vector2Int(width, depth);
            Assert.AreEqual(BuildTool.Rug, rug.tool);
            Assert.AreEqual(count, rug.ChoiceCount);
            for (int i = 0; i < count; i++) Assert.AreEqual(size, rug.SizeAt(i));

            var grid = new TileGrid(12, 12);
            var history = grid.StartBuildHistory();
            var start = new FloorPlacement(Vector2Int.one, size, 90);
            Assert.True(grid.TryPlace(rug.ModelAt(0).name, rug.price, start, out var item, FurnitureKind.Rug));
            var other = Card(width == 1 ? "Large rug" : "Long rug");
            Assert.False(grid.TryChangeAppearance(item, other, 0));
            Assert.True(grid.TryChangeAppearance(item, rug, count - 1));
            Assert.AreEqual(start.Area, item.Placement.Area);
            Assert.AreEqual(90, item.Placement.Rotation);
            Assert.AreEqual(name, rug.DisplayName);
            foreach (var cell in start.Area.allPositionsWithin) Assert.AreSame(item, grid.RugAt(cell));
            history.Undo();
            Assert.AreEqual(rug.ModelAt(0).name, item.AssetId);
            history.Redo();
            Assert.AreEqual(rug.ModelAt(count - 1).name, item.AssetId);
            Assert.AreEqual((decimal)rug.price, grid.AssetCost);
        }

        [Test]
        public void ShelfReservesTwoTilesAndCarriesItsPlantAcrossMovesAndUndo()
        {
            var grid = new TileGrid(8, 8);
            var history = grid.StartBuildHistory();
            var entry = System.Array.Find(catalogue.items, e => e.propKind == FurnitureKind.Bookshelf);
            var plant = System.Array.Find(catalogue.items, e => e.IsAccessory && (e.allowedSurfaces & SurfaceType.Bookshelf) != 0);
            var origin = new Vector2Int(3, 3);
            var shelfPose = new FloorPlacement(origin, entry.size);
            Assert.True(grid.TryPlace(entry.ModelAt(0).name, entry.price, shelfPose, out var shelf, entry.propKind));
            Assert.False(grid.TryEditRoom(new RectInt(4, 2, 3, 4)));
            var onTop = new FloorPlacement(origin + Vector2Int.right, plant.size);
            Assert.True(grid.TryPlace(plant.ModelAt(0).name, plant.price, onTop, out var pot, plant.propKind));
            Assert.AreSame(shelf, pot.AttachedTo);
            Assert.True(grid.TryMove(shelf, shelfPose.RotateClockwise(origin)));
            Assert.AreEqual(shelf.OccupiedArea.min, pot.Placement.Area.min);
            Assert.True(grid.TryRemove(shelf));
            Assert.AreEqual(0m, grid.AssetCost);
            Assert.True(history.Undo());
            Assert.AreSame(pot, shelf.MountedItem);
            Assert.AreEqual((decimal)(entry.price + plant.price), grid.AssetCost);
            Assert.True(history.Undo());
            Assert.AreSame(shelf, grid.ItemAt(origin + Vector2Int.right));
        }
    }
}
