using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class VillageWaterTests
    {
        [TestCase("Millstream", true)]
        [TestCase("Rice paddies", false)]
        [TestCase("Seasons/Fall/Millstream", true)]
        [TestCase("Seasons/Winter/Millstream", true)]
        [TestCase("Seasons/Summer/Rice paddies", false)]
        [TestCase("Seasons/Fall/Rice paddies", false)]
        public void WaterPhasesStayOnHighlightsAndMoveWholeTriangles(string name, bool stream)
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/GameAssets/Environments/Tier1/" + name + ".asset");
            var positions = mesh.vertices;
            var colors = mesh.colors32;
            var triangles = mesh.triangles;
            int moving = 0;
            for (int i = 0; i < triangles.Length; i += 3)
            {
                byte phase = colors[triangles[i]].a;
                if (phase != colors[triangles[i+1]].a || phase != colors[triangles[i+2]].a)
                    Assert.Fail($"Mixed water phases on {name} triangle {i/3}");
                if (phase == 255) continue;
                moving++;
                Assert.AreEqual(stream, phase < 128);
                if (stream)
                {
                    var bounds = new Bounds(positions[triangles[i]], Vector3.zero);
                    bounds.Encapsulate(positions[triangles[i+1]]);
                    bounds.Encapsulate(positions[triangles[i+2]]);
                    Assert.Greater(bounds.size.z, bounds.size.x, "River highlights should run north to south.");
                }
                for (int j = 0; j < 3; j++)
                {
                    var p = positions[triangles[i+j]];
                    if (stream)
                        Assert.IsTrue(Mathf.Approximately(p.y, -.036f) || Mathf.Approximately(p.y, -.030f));
                    else
                    {
                        Assert.AreEqual(-.056f, p.y, .00001f);
                        Assert.LessOrEqual(p.x*p.x + p.z*p.z, 24*24);
                    }
                }
            }
            Assert.Positive(moving);
            Assert.Less(moving, triangles.Length/3);
        }
    }
}
