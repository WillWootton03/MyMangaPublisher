using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class VillageEffectTests
    {
        const string Folder = "Assets/GameAssets/Environments/Tier1/";

        [Test]
        public void CalendarHasFourEqualSeasons()
        {
            foreach (int year in new[] { 0, 1, 49 })
            for (int week = 1; week <= 48; week++)
            {
                int month = Simulation.CalendarDate.MonthOfYear(year * 48 + week);
                Assert.AreEqual((VillageSeason)((week - 1) / 12), VillageSeasons.ForMonth(month));
            }
        }

        [Test]
        public void PrecipitationFollowsMonthsIndependentlyOfTheFourMaps()
        {
            for (int week = 1; week <= 96; week++)
            {
                int inYear = (week - 1) % 48 + 1;
                var expected = inYear >= 41 ? WeatherMode.Snow :
                    inYear >= 5 && inYear <= 12 ? WeatherMode.Rain : WeatherMode.Clear;
                Assert.AreEqual(expected, VillageSeasons.WeatherForMonth(Simulation.CalendarDate.MonthOfYear(week)));
            }
        }

        [Test]
        public void OfficeUsesTheFourMatchingMapVariants()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Offices/Scenes/OfficeGrid.unity");
            try
            {
                var camera = System.Array.Find(scene.GetRootGameObjects(), go => go.GetComponent<OfficeGridPreview>());
                var config = new SerializedObject(camera.GetComponent<OfficeGridPreview>()).FindProperty("seasons");
                var village = (Transform)config.FindPropertyRelative("village").objectReferenceValue;
                Assert.NotNull(village);
                foreach (var season in new[] { "Spring", "Summer", "Fall", "Winter" })
                {
                    var variant = (GameObject)config.FindPropertyRelative(season.ToLowerInvariant()).objectReferenceValue;
                    Assert.NotNull(variant, season);
                    Assert.AreEqual("Tier1_" + season, variant.name);
                    var parts = variant.GetComponentsInChildren<MeshFilter>();
                    Assert.AreEqual(village.GetComponentsInChildren<MeshFilter>().Length, parts.Length);
                    foreach (var part in parts)
                    {
                        var live = village.Find(part.transform.parent.name + "/" + part.name);
                        Assert.NotNull(live, part.name);
                        Assert.NotNull(live.GetComponent<MeshFilter>());
                        Assert.NotNull(live.GetComponent<MeshRenderer>());
                        Assert.NotNull(part.sharedMesh);
                        var mat = part.GetComponent<MeshRenderer>().sharedMaterial;
                        Assert.AreEqual(season == "Winter" ? "Snow light" : "Village daylight", mat.name);
                        Assert.NotNull(mat.GetTexture("_ValleySun"));
                        Assert.IsFalse(ShaderUtil.ShaderHasError(mat.shader));
                    }
                }
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }

        [TestCase("Spring")]
        [TestCase("Summer")]
        [TestCase("Fall")]
        public void LeafSourcesMatchTheDeciduousTrees(string season)
        {
            var village = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Seasons/Tier1_" + season + ".prefab");
            var sources = village.GetComponentsInChildren<VillageLeaves>();
            Assert.AreEqual(1, sources.Length);
            var config = new SerializedObject(sources[0]);
            Assert.IsNotNull(config.FindProperty("leafShader").objectReferenceValue);
            var canopies = config.FindProperty("canopies");
            var maples = sources[0].GetComponent<MeshFilter>().sharedMesh;
            Assert.AreEqual(Folder + "Seasons/" + season + "/Maples.asset",AssetDatabase.GetAssetPath(maples));
            var points = maples.vertices;
            var colors = maples.colors32;
            int pinkCount = 0;
            for (int i = 0; i < canopies.arraySize; i++)
            {
                var tree = canopies.GetArrayElementAtIndex(i);
                var center = tree.FindPropertyRelative("center").vector3Value;
                float radius = tree.FindPropertyRelative("radius").floatValue;
                bool blossoms = tree.FindPropertyRelative("springBlossoms").boolValue;
                if (blossoms) pinkCount++;
                Assert.Greater(radius, 0f);
                int green = 0, red = 0, pink = 0;
                for (int j = 0; j < points.Length; j++)
                {
                    if ((points[j] - center).sqrMagnitude > radius * radius) continue;
                    if (colors[j].g > colors[j].r) green++;
                    else if (colors[j].r > 185 && colors[j].b > 120) pink++;
                    else if (colors[j].r > 140) red++;
                }
                Assert.Positive(red + green + pink);
                Assert.AreEqual(season == "Spring" && blossoms, pink > green + red, $"Pink canopy {i}");
                Assert.AreEqual(season == "Fall", red > green + pink, $"Fall canopy {i}");
            }
            Assert.AreEqual(4, pinkCount);
            Assert.AreEqual(16, canopies.arraySize);
        }

        [Test]
        public void CameraWeatherShaderIsIncludedInResources()
        {
            var weather = Resources.Load<Shader>("CameraWeather");
            Assert.NotNull(weather);
            Assert.IsFalse(ShaderUtil.ShaderHasError(weather));
        }
    }
}
