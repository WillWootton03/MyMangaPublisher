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
        public void EveryDecadeHasControlsAndTheCatalogueHasArtwork()
        {
            Assert.IsNotNull(catalogue.thumbnails);
            Assert.IsNotNull(catalogue.decorThumbnails);
            Assert.IsNotNull(catalogue.propThumbnails);
            Assert.IsNotNull(catalogue.symbols);
            Assert.AreEqual(System.Enum.GetValues(typeof(BuildDecade)).Length, catalogue.decades.Length);
            foreach (var skin in catalogue.decades)
            {
                Assert.IsTrue(skin.tab && skin.activeTab && skin.primary && skin.secondary && skin.card);
            }
            foreach (var entry in catalogue.items)
                Assert.That(entry.thumbnail, Is.InRange(0, 319), entry.label);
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
