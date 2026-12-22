using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class OfficeMaterialTests
    {
        [Test]
        public void FurnitureShaderKeepsPlacementAndHoverPasses()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Offices/Scenes/OfficeFurniture.mat");
            Assert.IsNotNull(material);
            Assert.IsFalse(ShaderUtil.ShaderHasError(material.shader));
            foreach (string pass in new[] { "CarryDepth", "CarryTint", "HoverMask", "HoverRim" })
                Assert.Greater(material.FindPass(pass), 0, pass);
        }

        [TestCase(45, false, true)]
        [TestCase(90, false, false)]
        [TestCase(45, true, false)]
        [TestCase(0, false, false)]
        public void OnlyMatchingBevelsAreSoftened(int degrees, bool colorBoundary, bool smooth)
        {
            // A split edge at the same positions on two adjacent panels.
            var rotation = Quaternion.AngleAxis(degrees, Vector3.right);
            var source = new Mesh
            {
                vertices = new[] { Vector3.zero, Vector3.right, Vector3.up,
                    Vector3.zero, Vector3.right, rotation * Vector3.down },
                triangles = new[] { 0,1,2, 3,5,4 },
                colors = new[] { Color.white, Color.white, Color.white,
                    colorBoundary ? Color.black : Color.white, colorBoundary ? Color.black : Color.white, Color.white }
            };
            source.RecalculateNormals();
            var original = source.normals;
            Mesh result;
            try
            {
                using (var meshes = new FurnitureMeshes())
                {
                    result = meshes.Smooth(source);
                    Assert.AreEqual(smooth, result != source);
                    Assert.AreSame(result, meshes.Smooth(source));
                    Assert.AreEqual(source.bounds, result.bounds);
                    Assert.AreEqual(source.vertexCount, result.vertexCount);
                    Assert.AreEqual(source.GetIndexCount(0), result.GetIndexCount(0));
                    CollectionAssert.AreEqual(original, source.normals);
                }
                Assert.AreEqual(smooth, result == null);
                Assert.IsTrue(source != null);
            }
            finally { Object.DestroyImmediate(source); }
        }
    }
}
