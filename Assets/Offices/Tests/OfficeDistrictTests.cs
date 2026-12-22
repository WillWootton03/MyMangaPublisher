using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class OfficeDistrictTests
    {
        [TestCase("Spring")]
        [TestCase("Winter")]
        public void AobashiOutskirtsStayLowAndClearOfCentralBlocks(string season)
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(
                $"Assets/GameAssets/Environments/Tier4/{season} - Hills.asset");
            Assert.NotNull(mesh);
            Assert.Less(mesh.bounds.max.y, 17f);
            Assert.LessOrEqual(mesh.triangles.Length / 3, 1656 + 12000);
            var positions = mesh.vertices;
            var normals = mesh.normals;
            var colors = mesh.colors32;
            bool hasOuterBlocks = false;
            for (int i = 0; i < positions.Length; i++)
            {
                var p = positions[i];
                float radius = new Vector2(p.x, p.z).magnitude;
                if (radius < 95f || colors[i].a != 255 || Mathf.Abs(normals[i].sqrMagnitude - 1) > .001f)
                    Assert.Fail($"Invalid outskirts vertex {i} in {season} at {p}");
                if (radius < 160f && p.y > -10f) hasOuterBlocks = true;
            }
            Assert.IsTrue(hasOuterBlocks);
        }

        [TestCase("Tier3/Shared/Embankments", 840, false)]
        [TestCase("Tier3/Fall/Embankments", 840, false)]
        [TestCase("Tier3/Winter/Embankments", 840, false)]
        [TestCase("Tier4/Spring - Streets", 520, false)]
        [TestCase("Tier4/Summer - Streets", 520, false)]
        [TestCase("Tier4/Autumn - Streets", 520, false)]
        [TestCase("Tier4/Winter - Streets", 520, false)]
        [TestCase("Tier3/Shared/Railway", 704, true)]
        [TestCase("Tier3/Winter/Railway", 704, true)]
        [TestCase("Tier5/08 Yamanote viaduct", 800, true)]
        public void OnlyWholeGlintsOrCarriagesMove(string path, int expected, bool train)
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/GameAssets/Environments/" + path + ".asset");
            var triangles = mesh.triangles;
            var colors = mesh.colors32;
            int moving = 0;
            for (int i = 0; i < triangles.Length; i += 3)
            {
                byte tag = colors[triangles[i]].a;
                if (tag != colors[triangles[i+1]].a || tag != colors[triangles[i+2]].a)
                    Assert.Fail($"Mixed motion tags on {path} triangle {i / 3}");
                if (tag == 255) continue;
                Assert.AreEqual(train, tag == 0);
                moving++;
            }
            Assert.AreEqual(expected, moving);
            Assert.Less(moving, triangles.Length / 3);
        }

        [Test]
        public void TokyoThroughTrafficFollowsPaintedArrows()
        {
            var north = new VillageRoute(VillageExit.South, VillageExit.North, 5);
            var south = new VillageRoute(VillageExit.North, VillageExit.South, 5);
            var east = new VillageRoute(VillageExit.West, VillageExit.East, 5);
            var west = new VillageRoute(VillageExit.East, VillageExit.West, 5);
            Assert.AreEqual(46.87f, north.PoseAt(100, 3).position.x, .01f);
            Assert.AreEqual(43.13f, south.PoseAt(100, 3).position.x, .01f);
            Assert.AreEqual(-46.87f, east.PoseAt(100, 3).position.z, .01f);
            Assert.AreEqual(-43.13f, west.PoseAt(100, 3).position.z, .01f);
        }

        [Test]
        public void ReservationsCatchCrossingsAndFasterFollowingCarsButAllowSeparateLanes()
        {
            var north = new VillageRoute(VillageExit.South, VillageExit.North, 5);
            var south = new VillageRoute(VillageExit.North, VillageExit.South, 5);
            var east = new VillageRoute(VillageExit.West, VillageExit.East, 5);
            Assert.IsTrue(north.Conflicts(0, 15, east, 93.74f, 15, 7));
            Assert.IsFalse(north.Conflicts(0, 15, east, 0, 15, 7));
            Assert.IsFalse(north.Conflicts(0, 15, south, 0, 11, 12));
            Assert.IsTrue(north.Conflicts(0, 15, north, 20, 11, 7));
            Assert.IsTrue(north.Conflicts(0, 15, north, 5, 15, 7));
            Assert.IsFalse(north.Conflicts(0, 15, north, 20, 15, 7));
        }

        [TestCase(2, 16, 18, 50, 6)]
        [TestCase(3, 20, 24, 27, 20)]
        [TestCase(4, 24, 28, 91, 22)]
        [TestCase(5, 28, 32, 57, 2)]
        public void DistrictFitsOneUnitTilesAndHasSeasonalEffects(int tier, int side, int model, int trees, int pink)
        {
            var root = Resources.Load<GameObject>("OfficeDistricts/Tier" + tier);
            var district = root.GetComponent<OfficeDistrict>();
            Assert.AreEqual(side, district.Size);
            var t = root.transform;
            Assert.Less(Vector3.Distance(Vector3.one * side, model * t.localScale), .0001f);
            Assert.AreEqual(side / 2f, t.position.x);
            Assert.AreEqual(side / 2f, t.position.z);

            var config = new SerializedObject(district);
            foreach (string season in new[] { "spring", "summer", "fall", "winter" })
                Assert.IsNotNull(config.FindProperty(season).objectReferenceValue, season);
            var leaves = new SerializedObject(root.GetComponent<VillageLeaves>());
            Assert.IsNotNull(leaves.FindProperty("leafShader").objectReferenceValue);
            var crowns = leaves.FindProperty("canopies");
            Assert.AreEqual(trees, crowns.arraySize);
            int blossoms = 0;
            for (int i = 0; i < crowns.arraySize; i++)
            {
                var tree = crowns.GetArrayElementAtIndex(i);
                if (tree.FindPropertyRelative("springBlossoms").boolValue) blossoms++;
                Assert.Greater(tree.FindPropertyRelative("center").vector3Value.y,
                    tree.FindPropertyRelative("ground").floatValue);
            }
            Assert.AreEqual(pink, blossoms);

            var traffic = new SerializedObject(root.GetComponent<VillageTraffic>());
            Assert.AreEqual(tier, traffic.FindProperty("tier").intValue);
            var fleet = traffic.FindProperty("vehicles");
            var names = new string[fleet.arraySize];
            for (int i = 0; i < names.Length; i++)
                names[i] = fleet.GetArrayElementAtIndex(i).FindPropertyRelative("prefab").objectReferenceValue.name;
            if (tier >= 4)
            {
                CollectionAssert.AreEquivalent(new[] { "AobaTaxi", "AobashiBus", "NagiSedan", "SoraHatch" }, names);
                Assert.IsNotNull(traffic.FindProperty("mistShader").objectReferenceValue);
            }
            else CollectionAssert.AreEquivalent(new[] { "AmberVan", "AquaVan", "BluePickup", "CoralCompact", "CreamPickup" }, names);
        }

        [TestCase(4)]
        [TestCase(5)]
        public void CityRigsMatchTheirWheelsAndKeepTheSamePaintAcrossDetailLevels(int tier)
        {
            var root = Resources.Load<GameObject>("OfficeDistricts/Tier" + tier);
            var fleet = new SerializedObject(root.GetComponent<VillageTraffic>()).FindProperty("vehicles");
            for (int i = 0; i < fleet.arraySize; i++)
            {
                var entry = fleet.GetArrayElementAtIndex(i);
                var car = (GameObject)entry.FindPropertyRelative("prefab").objectReferenceValue;
                var front = car.transform.Find("FrontRight").localPosition;
                var rear = car.transform.Find("RearRight").localPosition;
                Assert.AreEqual(front.z - rear.z, entry.FindPropertyRelative("wheelbase").floatValue, .001f);
                Assert.AreEqual(rear.x, entry.FindPropertyRelative("halfTrack").floatValue, .001f);
                Assert.IsNotNull(car.GetComponent("VehicleDriveMotion"));
                var levels = car.GetComponent<LODGroup>().GetLODs();
                Assert.AreEqual(2, levels.Length);
                var paint = car.GetComponent("CityCarPaint");
                if (car.name == "NagiSedan" || car.name == "SoraHatch")
                {
                    var options = new SerializedObject(paint);
                    Assert.IsTrue(options.FindProperty("RandomizeOnEnable").boolValue);
                    var palette = options.FindProperty("paints");
                    Assert.AreEqual(5, palette.arraySize);
                    for (int p = 0; p < palette.arraySize; p++)
                        Assert.IsNotNull(palette.GetArrayElementAtIndex(p).objectReferenceValue);
                    var bodies = options.FindProperty("bodies");
                    Assert.AreEqual(levels.Length, bodies.arraySize);
                    for (int j = 0; j < levels.Length; j++)
                        CollectionAssert.Contains(levels[j].renderers, bodies.GetArrayElementAtIndex(j).objectReferenceValue);
                }
                else Assert.IsNull(paint);
            }
        }

        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        public void AllTurnsAreContinuousAndReserveTheJunction(int tier)
        {
            for (int from = 0; from < 4; from++)
            for (int to = 0; to < 4; to++)
            {
                if (from == to) continue;
                var road = new VillageRoute((VillageExit)from, (VillageExit)to, tier);
                var opposite = new VillageRoute(road.To, road.From, tier);
                Assert.IsTrue(road.Blocks(0, opposite));
                Assert.IsTrue(road.Blocks(road.Length - 1, opposite));
                var previous = road.PoseAt(0, 2.7f);
                for (float d = .25f; d < road.Length; d += .25f)
                {
                    var next = road.PoseAt(d, 2.7f);
                    Assert.That(Vector3.Distance(next.position, previous.position), Is.InRange(.24f, .26f));
                    Assert.Less(Quaternion.Angle(next.rotation, previous.rotation), 6);
                    previous = next;
                }
            }
        }
    }
}
