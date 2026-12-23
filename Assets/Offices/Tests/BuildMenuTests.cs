using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class BuildMenuTests
    {
        BuildCatalogue catalogue;
        BuildFilter filter;

        [SetUp]
        public void Setup()
        {
            catalogue = Resources.Load<BuildCatalogue>("BuildCatalogue");
            Assert.IsNotNull(catalogue);
            filter = new BuildFilter(catalogue.items);
        }

        [Test]
        public void ResearchWheelFitsNewBranchesAndTiersWithoutMovingProjectsByHand()
        {
            var branches=new List<BuildMenu.ResearchBranch>(BuildMenu.ResearchBranches);
            var original=new BuildMenu.ResearchLayout(branches);
            AssertResearchSpacing(original);

            branches.Add(new BuildMenu.ResearchBranch("Staff",BuildMenuSkin.Icon.Chair,2,"Training"));
            var expanded=new BuildMenu.ResearchLayout(branches);
            Assert.AreEqual(original.nodes.Length+1,expanded.nodes.Length);
            Assert.AreEqual(original.tiers,expanded.tiers);
            Assert.AreEqual(original.sectors.Length,expanded.sectors.Length);
            AssertResearchSpacing(expanded);

            int last=original.tiers+1;
            branches.Add(new BuildMenu.ResearchBranch("Production",BuildMenuSkin.Icon.Nib,1,last,"Proofreading"));
            var taller=new BuildMenu.ResearchLayout(branches);
            Assert.AreEqual(last,taller.tiers);
            Assert.AreEqual(expanded.nodes.Length+last,taller.nodes.Length);
            Assert.Greater(taller.Outer,original.Outer);
            AssertResearchSpacing(taller);
        }

        static void AssertResearchSpacing(BuildMenu.ResearchLayout layout)
        {
            for(int i=0;i<layout.nodes.Length;i++)
            {
                var node=layout.nodes[i];
                float radius=node.position.magnitude;
                Assert.AreEqual(layout.TierRadius(node.tier),radius,.001f);
                Assert.Greater(layout.RingRadius(node.tier)-radius,16);
                if(node.tier>1) Assert.Greater(radius-layout.RingRadius(node.tier-1),16);
                for(int j=0;j<i;j++)
                    Assert.Greater(Vector2.Distance(node.position,layout.nodes[j].position),32,
                        node.track+" overlaps "+layout.nodes[j].track);
            }
        }

        [Test]
        public void RoomAndStructureTabsHaveSeparateOrderedCards()
        {
            var rooms = BuildMenu.RoomCards(catalogue);
            CollectionAssert.AreEqual(new[] { BuildRoom.Office, BuildRoom.Research, BuildRoom.Kitchen, BuildRoom.Bathroom },
                rooms.ConvertAll(row => row.rooms));
            Assert.True(rooms.TrueForAll(row => row.tool == BuildTool.Room && row.thumbnail >= 0));
            var structure = BuildMenu.StructureCards(catalogue);
            CollectionAssert.AreEqual(new[] { BuildTool.Door, BuildTool.Window, BuildTool.Archway },
                structure.ConvertAll(row => row.tool));
            var tools = BuildMenu.ToolCards(catalogue);
            CollectionAssert.AreEqual(new[] { BuildTool.Move, BuildTool.Wall, BuildTool.RemoveRoom },
                tools.ConvertAll(row => row.tool));
        }

        [Test]
        public void EveryDecadeHasControlsAndTheCatalogueHasArtwork()
        {
            Assert.IsNotNull(catalogue.thumbnails);
            Assert.IsNotNull(catalogue.decorThumbnails);
            Assert.IsNotNull(catalogue.propThumbnails);
            Assert.IsNotNull(catalogue.stationThumbnails);
            Assert.IsNotNull(catalogue.loungeThumbnails);
            Assert.IsNotNull(catalogue.diningThumbnails);
            Assert.IsNotNull(catalogue.kitchenThumbnails);
            Assert.IsNotNull(catalogue.bathroomThumbnails);
            Assert.IsNotNull(catalogue.architectureThumbnails);
            Assert.IsNotNull(catalogue.symbols);
            Assert.AreEqual(System.Enum.GetValues(typeof(BuildDecade)).Length, catalogue.decades.Length);
            foreach (var skin in catalogue.decades)
            {
                Assert.IsTrue(skin.tab && skin.activeTab && skin.primary && skin.secondary && skin.card);
            }
            foreach (var entry in catalogue.items)
                Assert.That(entry.thumbnail, Is.InRange(0, 2002), entry.label);
        }

        [TestCase(0)]
        [TestCase(90)]
        [TestCase(180)]
        [TestCase(270)]
        public void ReceptionDeskStartsEmptyAndAcceptsAnOptionalPhone(int rotation)
        {
            var counter = System.Array.Find(catalogue.items, e => e.tool == BuildTool.ReceptionDesk);
            var phones = System.Array.Find(catalogue.items, e => e.label == "Phone");
            Assert.True(phones.Matches(BuildRoom.Reception, BuildCategory.DeskItems));
            var grid = new TileGrid(12, 12);
            var history = grid.StartBuildHistory();
            var at = new Vector2Int(4, 4);
            var pose = new FloorPlacement(at, counter.size, rotation);
            Assert.True(grid.TryPlace(counter.ModelAt(0).name, counter.price, pose, out var desk, counter.propKind));
            Assert.IsNull(desk.MountedItem);
            Assert.IsNull(desk.ConnectedChair);
            foreach (var cell in pose.Area.allPositionsWithin)
            {
                var spot = new FloorPlacement(cell, Vector2Int.one);
                Assert.False(grid.TryPlace("pc", 500, spot, out _, FurnitureKind.Computer));
                Assert.False(grid.TryPlace("chair", 80, spot, out _, FurnitureKind.Chair));
                Assert.AreSame(desk, grid.ItemAt(cell));
            }
            var anchor = new FloorPlacement(at, Vector2Int.one);
            Assert.True(grid.TryPlace("phone", phones.price, anchor, out var phone, phones.propKind,
                surfaces: phones.allowedSurfaces));
            Assert.True(grid.TryChangeAppearance(desk, counter, counter.ChoiceCount - 1));
            Assert.AreSame(phone, desk.MountedItem);
            Assert.True(grid.TryRemove(phone));
            Assert.IsNull(desk.MountedItem);
            Assert.AreEqual(800m, grid.AssetCost);
            Assert.True(history.Undo());
            Assert.AreSame(desk, phone.AttachedTo);
        }

        [Test]
        public void MeetingTableIncludesTwoRowsOfThreeSeatsInOnePurchase()
        {
            var card = System.Array.Find(catalogue.items, e => e.tool == BuildTool.MeetingTable);
            Assert.IsTrue(card.Matches(BuildRoom.Meeting, BuildCategory.Tables));
            Assert.False(System.Array.Exists(catalogue.items, e => e.label == "Meeting chair"));
            foreach (var row in card.variants)
            {
                Assert.AreEqual(7, row.model.transform.childCount);
                Assert.NotNull(row.model.transform.Find("Table"));
            }
            var grid = new TileGrid(8, 8);
            var history = grid.StartBuildHistory();
            var pose = new FloorPlacement(new Vector2Int(1, 1), card.size);
            Assert.True(grid.TryPlace(card.ModelAt(0).name, card.price, pose, out var set, card.propKind));
            foreach (var tile in pose.Area.allPositionsWithin)
            {
                Assert.AreSame(set, grid.ItemAt(tile));
                Assert.False(grid.TryPlace("extra", 80, new FloorPlacement(tile, Vector2Int.one), out _, FurnitureKind.Chair));
            }
            Assert.AreEqual(600m, grid.AssetCost);
            var turn = new FloorPlacement(new Vector2Int(4, 5), card.size, 90);
            Assert.True(grid.TryMove(set, turn));
            Assert.AreEqual(new Vector2Int(4, 3), set.GroupArea.size);
            Assert.True(grid.IsFree(pose.Area));
            Assert.True(grid.TryRemove(set));
            Assert.True(grid.IsFree(turn.Area));
            Assert.True(history.Undo());
            foreach (var tile in turn.Area.allPositionsWithin) Assert.AreSame(set, grid.ItemAt(tile));
        }

        [TestCase(BuildTool.ReceptionDesk, 20, 3, 2)]
        [TestCase(BuildTool.MeetingTable, 20, 3, 4)]
        [TestCase(BuildTool.Desk, 100, 2, 1)]
        [TestCase(BuildTool.Chair, 50, 1, 1)]
        [TestCase(BuildTool.Computer, 22, 1, 1)]
        public void WorkstationCardsHaveDistinctSelectableModels(BuildTool tool, int count, int width, int depth)
        {
            var cards = System.Array.FindAll(catalogue.items, c => c.tool == tool);
            Assert.AreEqual(1, cards.Length);
            var entry = cards[0];
            Assert.AreEqual(count, entry.ChoiceCount);
            Assert.AreEqual(new Vector2Int(width, depth), entry.size);
            var thumbs = new HashSet<int>();
            foreach (var row in entry.variants)
            {
                Assert.IsNotNull(row.model);
                Assert.That(row.thumbnail, Is.InRange(320, 575));
                Assert.True(thumbs.Add(row.thumbnail));
                StringAssert.DoesNotContain("_Animated", row.model.name);
            }
        }

        [Test]
        public void BuildChoicesExcludeRetiredErasAndDeskLayouts()
        {
            foreach (var card in catalogue.items)
            {
                Assert.AreNotEqual("Desk preset", card.label);
                if (!card.HasVariants) continue;
                foreach (var variant in card.variants) Assert.AreNotEqual("Classic", variant.era, card.label);
            }
        }

        [Test]
        public void ComputerAndIndependentAccessoryFollowDeskOnUndo()
        {
            var grid = new TileGrid(10, 10);
            var history = grid.StartBuildHistory();
            var pos = new Vector2Int(2, 2);
            var spot = new FloorPlacement(pos, Vector2Int.one);
            var pose = new FloorPlacement(pos, new Vector2Int(2, 1));
            Assert.True(grid.TryPlace("desk", 300, pose, out var desk, FurnitureKind.Desk));
            Assert.True(grid.TryPlace("computer", 500, spot, out var pc, FurnitureKind.Computer));
            Assert.True(grid.TryPlace("plant", 30, spot, out var plant, FurnitureKind.SurfaceItem));
            Assert.False(grid.TryPlace("computer", 500, spot, out _, FurnitureKind.Computer));
            Assert.False(grid.TryPlace("plant", 30, spot, out _, FurnitureKind.SurfaceItem));
            Assert.True(grid.TryPlace("chair", 80, spot, out _, FurnitureKind.Chair));
            Assert.True(grid.TryMove(desk, pose.RotateClockwise(pos)));
            Assert.AreEqual(90, pc.Placement.Rotation);
            Assert.True(grid.TryRemove(desk));
            Assert.Zero(grid.AssetCost);
            Assert.True(history.Undo());
            Assert.AreSame(desk, pc.AttachedTo);
            Assert.AreSame(desk, plant.AttachedTo);
            Assert.AreEqual(910m, grid.AssetCost);
        }

        [Test]
        public void RoomAndTypeFiltersAgreeWithTheCountsAndKeepSharedDecor()
        {
            for (int r = 0; r < BuildFilter.Rooms.Length; r++)
            {
                filter.SetType(BuildCategory.All);
                filter.SetRoom(r);
                Assert.AreEqual(filter.RoomCounts[r], filter.Results.Count);
                Assert.Greater(filter.TypeCounts[(int)BuildCategory.Rugs], 0);
                for (int t = 0; t < BuildFilter.Categories.Length; t++)
                {
                    filter.SetType((BuildCategory)t);
                    Assert.AreEqual(filter.TypeCounts[t], filter.Results.Count);
                    Assert.AreEqual(filter.Results.Count, new HashSet<BuildCatalogue.Entry>(filter.Results).Count);
                    foreach (var item in filter.Results)
                        Assert.IsTrue(item.Matches(r == 0 ? BuildRoom.All : (BuildRoom)(1 << (r-1)), (BuildCategory)t));
                }
            }
        }

        [TestCase("toilet paper", "Toilet roll")]
        [TestCase("washbasin", "Bathroom sink")]
        [TestCase("fridge", "Fridge")]
        [TestCase("refrigerator", "Fridge")]
        [TestCase("mini fridge", "Mini fridge")]
        [TestCase("coffee machine", "Coffee maker")]
        [TestCase("slab", "Counter")]
        [TestCase("plant", "Floor plant")]
        [TestCase("PLANT", "Desk plant")]
        [TestCase("plnat", "Desk plant")]
        [TestCase("offce", "Filing cabinet")]
        [TestCase("office", "Computer")]
        [TestCase("meting", "Meeting table")]
        [TestCase("book", "Bookshelf")]
        [TestCase("boook", "Bookshelf")]
        [TestCase("meeting tabl", "Meeting table")]
        [TestCase("reception", "Phone")]
        public void SearchFindsNamesTypesAndRoomTags(string text, string label)
        {
            filter.SetSearch(text);
            Assert.IsTrue(System.Linq.Enumerable.Any(filter.Results, e => e.label == label));
            Assert.AreEqual(filter.Results.Count, filter.RoomCounts[0]);
        }

        [Test]
        public void SearchCombinesWithDropdownsAndClearingPreservesThem()
        {
            filter.SetSearch("meeting");
            foreach (var item in filter.Results) Assert.AreNotEqual(BuildRoom.All, item.rooms);
            filter.SetRoom(3);
            filter.SetType(BuildCategory.Tables);
            Assert.AreEqual(1, filter.Results.Count);
            filter.SetSearch("nonsense");
            Assert.IsEmpty(filter.Results);
            filter.SetSearch("");
            Assert.AreEqual(3, filter.RoomIndex);
            Assert.AreEqual(BuildCategory.Tables, filter.Type);
            Assert.AreEqual("Meeting table", filter.Results[0].label);
        }

        [Test]
        public void ChangingRoomsClearsOnlyIncompatibleCategories()
        {
            filter.SetRoom(1);
            filter.SetType(BuildCategory.Plants);
            filter.SetRoom(5);
            Assert.AreEqual(BuildCategory.Plants, filter.Type);
            filter.SetType(BuildCategory.Appliances);
            Assert.IsNotEmpty(filter.Results);
            filter.SetRoom(2);
            Assert.AreEqual(BuildCategory.All, filter.Type);
            Assert.AreEqual(BuildTool.Desk, filter.Results[0].tool);
        }

        [Test]
        public void ResearchWorkstationsAndOfficeWorkstationsShareTheSameTools()
        {
            foreach (var tool in new[] { BuildTool.Desk, BuildTool.Chair, BuildTool.Computer })
            {
                var entries = System.Array.FindAll(catalogue.items, item => item.tool == tool);
                Assert.AreEqual(1, entries.Length);
                Assert.IsTrue(entries[0].Matches(BuildRoom.Research, BuildCategory.All));
                Assert.IsTrue(entries[0].Matches(BuildRoom.Office, BuildCategory.All));
                Assert.IsFalse(entries[0].Matches(BuildRoom.Bathroom, BuildCategory.All));
            }
        }

        // Bottom clearance includes the 212-unit dock and its 20-unit margin, scaled
        // to the target resolution and rounded up to the next pixel.
        [TestCase(1920,1080,310)]
        [TestCase(1440,810,232)]
        [TestCase(960,540,169)]
        [TestCase(640,480,131)]
        public void MenuLeavesAllTilesAccessibleInOverview(int width, int height, int bottomPixels)
        {
            var cameraObject = new GameObject("Menu test");
            var target = new RenderTexture(width,height,24);
            try
            {
                var camera = cameraObject.AddComponent<Camera>();
                camera.enabled = false;
                camera.targetTexture = target;
                camera.aspect = (float)width/height;
                var controls = new OfficeCamera(camera, new Bounds(new Vector3(10,-.19f,10), new Vector3(20,.38f,20)));
                float initial = camera.orthographicSize;
                controls.SetBuildMenu(true);
                // The front edge should use the reclaimed space in top-down view.
                float frontEdge = camera.WorldToViewportPoint(Vector3.zero).y;
                Assert.Less(frontEdge - (float)bottomPixels / height, .025f);
                for (int i=0; i<2; i++)
                {
                    foreach (float x in new[] {0f,20f})
                    foreach (float z in new[] {0f,20f})
                    {
                        var p = camera.WorldToViewportPoint(new Vector3(x,0,z));
                        Assert.That(p.y, Is.InRange((float)bottomPixels / height, .912f));
                    }
                    controls.ToggleAngle();
                }
                controls.SetBuildMenu(false);
                Assert.AreEqual(initial,camera.orthographicSize,.001f);
            }
            finally
            {
                Object.DestroyImmediate(cameraObject);
                Object.DestroyImmediate(target);
            }
        }
    }
}
