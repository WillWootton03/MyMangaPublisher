using System;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class VillageTrafficTests
    {
        const string Folder = "Assets/GameAssets/Environments/Tier1/";
        const float Axles = 2.066f;
        static readonly VillageExit[] Exits = (VillageExit[])Enum.GetValues(typeof(VillageExit));

        [TestCase("Spring")]
        [TestCase("Summer")]
        [TestCase("Fall")]
        [TestCase("Winter")]
        public void HouseWallsClearVillageRoads(string season)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Seasons/Tier1_"+season+".prefab");
            var parts=prefab.GetComponentsInChildren<MeshFilter>(true);
            var lanes=Array.Find(parts,p=>p.name=="Farm lanes");
            var road=lanes.sharedMesh;
            var points=road.vertices;
            var faces=road.triangles;
            int walls=0;
            // Distant houses are batched with the cedars. Check the actual season's meshes.
            foreach (var part in parts)
            {
                if (part.name is not ("Village roofs" or "Farmsteads" or "Cedar forest")) continue;
                var local=lanes.transform.worldToLocalMatrix*part.transform.localToWorldMatrix;
                var mesh=part.sharedMesh;
                var v=mesh.vertices;
                var t=mesh.triangles;
                for (int i=0;i<t.Length;i+=3)
                {
                    var a=local.MultiplyPoint3x4(v[t[i]]);
                    var top=local.MultiplyPoint3x4(v[t[i+1]]);
                    var b=local.MultiplyPoint3x4(v[t[i+2]]);
                    // Ground-level long wall edges, excluding trim, windows and tree trunks.
                    if (Mathf.Abs(a.y+.109f)>.003f || Mathf.Abs(b.y-a.y)>.001f ||
                        top.y-a.y<.4f || (b-a).sqrMagnitude<9) continue;
                    walls++;
                    for (int j=0;j<faces.Length;j+=3)
                        if (CrossesRoad(a,b,points[faces[j]],points[faces[j+1]],points[faces[j+2]]))
                            Assert.Fail($"{part.name} has a wall over the road from {a} to {b}.");
                }
            }
            Assert.Greater(walls,0);
        }

        // Intersect the wall segment with the road triangle in plan view.
        static bool CrossesRoad(Vector3 a,Vector3 b,Vector3 p,Vector3 q,Vector3 r)
        {
            static float Side(Vector3 u,Vector3 v,Vector3 x) =>
                (v.x-u.x)*(x.z-u.z)-(v.z-u.z)*(x.x-u.x);
            static bool Outside(Vector3 u,Vector3 v,Vector3 x,Vector3 y) =>
                Side(u,v,x)<0 && Side(u,v,y)<0;
            float area=Side(p,q,r);
            if (Mathf.Abs(area)<.00001f) return false;
            if (area<0) (q,r)=(r,q);
            if (Outside(p,q,a,b) || Outside(q,r,a,b) || Outside(r,p,a,b)) return false;
            float d=Side(a,b,p), e=Side(a,b,q), f=Side(a,b,r);
            return !(d>0 && e>0 && f>0 || d<0 && e<0 && f<0);
        }

        [Test]
        public void AllTwelveTripsStayOnTheAsphaltWithContinuousHeading()
        {
            int count = 0;
            foreach (var from in Exits)
            foreach (var to in Exits)
            {
                if (from == to)
                {
                    Assert.Throws<ArgumentException>(() => new VillageRoute(from, to));
                    continue;
                }
                count++;
                var route = new VillageRoute(from, to);
                Pose previous = route.PoseAt(0, Axles);
                for (float d = .1f; d <= route.Length; d += .1f)
                {
                    Pose pose = route.PoseAt(d, Axles);
                    var delta = pose.position - previous.position;
                    Assert.That(delta.magnitude, Is.InRange(.098f, .114f));
                    Assert.Greater(Vector3.Dot(delta.normalized, pose.forward), .98f);
                    Assert.Less(Quaternion.Angle(previous.rotation, pose.rotation), 3);
                    foreach (float side in new[] { -.92f, .92f })
                    foreach (float axle in new[] { -1.03f, 0, 1.03f })
                    {
                        var p = pose.position + pose.rotation * new Vector3(side, 0, axle);
                        float eastWest = -12.6f - Mathf.Max(0, p.x - 35) * 3.4f / 12 - Mathf.Max(0, -38 - p.x) * .4f / 17;
                        float northSouth = 13.39f + Mathf.Clamp(p.z - 25, 0, 9) * .29f
                            + Mathf.Max(0, p.z - 34) * 7 / 15 + Mathf.Max(0, -39 - p.z) * 4.61f / 39;
                        if (Mathf.Abs(p.z - eastWest) > 2.13f && Mathf.Abs(p.x - northSouth) > 1.935f)
                            Assert.Fail($"{from} to {to} leaves the road at {p}.");
                    }
                    previous = pose;
                }
            }
            Assert.AreEqual(12, count);
        }

        [Test]
        public void BridgeTrafficClimbsTheRampsBothWays()
        {
            foreach (bool eastbound in new[] { true, false })
            {
                var route = eastbound ? new VillageRoute(VillageExit.West, VillageExit.East)
                    : new VillageRoute(VillageExit.East, VillageExit.West);
                float crest = eastbound ? 44 - 13.38083f : 38 + 13.38083f;
                Assert.That(route.PoseAt(crest, Axles).position.y, Is.EqualTo(.165f).Within(.001f));
                Assert.That(route.PoseAt(crest - 6, Axles).position.y, Is.EqualTo(-.079f).Within(.001f));
                Assert.Greater(route.PoseAt(crest - 4, Axles).forward.y, .1f);
                Assert.Less(route.PoseAt(crest + 4, Axles).forward.y, -.1f);
            }
        }

        [Test]
        public void EveryRoutePairReservesJunctionAndProtectsExitUntilDespawn()
        {
            foreach (var from in Exits)
            foreach (var to in Exits)
            foreach (var nextFrom in Exits)
            foreach (var nextTo in Exits)
            {
                if (from == to || nextFrom == nextTo) continue;
                var route = new VillageRoute(from, to);
                var next = new VillageRoute(nextFrom, nextTo);
                Assert.True(route.Blocks(0, next));
                bool sharesExit = to == nextFrom || to == nextTo;
                Assert.AreEqual(sharesExit, route.Blocks(route.Length - .01f, next));
                // Even a stopped vehicle must be clear of the entire incoming trip.
                float d = 0;
                while (d < route.Length && route.Blocks(d, next)) d += .1f;
                if (sharesExit) continue;
                var stopped = route.PoseAt(d, Axles).position;
                for (float s = 0; s <= next.Length; s += .2f)
                    Assert.Greater((stopped - next.PoseAt(s, Axles).position).sqrMagnitude, 4 * 4);
            }
        }

        [Test]
        public void VillageHasFiveAnimatedModelsWithMatchingAxlesAndBothDetailLevels()
        {
            var village = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Tier1_GroundFloor.prefab");
            var traffic = village.GetComponentInChildren<VillageTraffic>();
            Assert.NotNull(traffic);
            var vehicles = new SerializedObject(traffic).FindProperty("vehicles");
            Assert.GreaterOrEqual(vehicles.arraySize, 5);
            var unique = new System.Collections.Generic.HashSet<GameObject>();
            for (int i = 0; i < vehicles.arraySize; i++)
            {
                var vehicle = vehicles.GetArrayElementAtIndex(i);
                var prefab = (GameObject)vehicle.FindPropertyRelative("prefab").objectReferenceValue;
                Assert.NotNull(prefab);
                Assert.Greater(vehicle.FindPropertyRelative("speed").floatValue, 0);
                Assert.True(unique.Add(prefab));
                var front = prefab.transform.Find("FrontRight");
                var rear = prefab.transform.Find("RearRight");
                Assert.That(vehicle.FindPropertyRelative("wheelbase").floatValue,
                    Is.EqualTo(front.localPosition.z - rear.localPosition.z).Within(.001f));
                Assert.AreEqual(2, prefab.GetComponent<LODGroup>().lodCount);
                var motion = prefab.GetComponent("VehicleDriveMotion");
                Assert.NotNull(motion);
                var rig = new SerializedObject(motion);
                Assert.NotNull(rig.FindProperty("drive").objectReferenceValue);
                Assert.AreEqual(0, rig.FindProperty("CruiseSpeed").floatValue,
                    "Only the route controller should advance the root.");
            }
        }
    }
}
