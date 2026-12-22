using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class EmployeeAnimationTests
    {
        const string Folder = "Assets/GameAssets/Characters/Shared";
        const string Master = Folder + "/Shared_Character_Citizen.glb";

        [Test]
        public void OutfitsUseTheCitizenRigWithoutImportingCopiesOfItsClips()
        {
            var master = AssetDatabase.LoadAssetAtPath<GameObject>(Master);
            Assert.IsNotNull(master);
            var clips = AssetDatabase.LoadAllAssetsAtPath(Master).OfType<AnimationClip>().ToArray();
            CollectionAssert.IsSubsetOf(new[] {
                "Idle", "IdleScratch", "IdleHands", "IdleDoze", "IdleLookAround", "IdleShrug",
                "Walk", "WalkBrisk", "WalkStroll", "WalkSwagger", "SitDown", "StandUp",
                "SitIdle", "SitType", "SitMouse", "SitThink", "SitRecline", "SitDoze"
            }, clips.Select(c => c.name).ToArray());
            var paths = clips.SelectMany(AnimationUtility.GetCurveBindings)
                .Where(binding => binding.type == typeof(Transform))
                .Select(binding => binding.path).Distinct().ToArray();
            Assert.IsNotEmpty(paths);

            var outfits = Directory.GetFiles(Folder, "Shared_Character_*.glb")
                .Select(path => path.Replace('\\', '/')).Where(path => path != Master).ToArray();
            Assert.IsNotEmpty(outfits);
            foreach (var path in outfits)
            {
                Assert.IsFalse(AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Any(),
                    $"{path} has its own animation copies. Set Animation to None on the outfit.");
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(model, path);
                var skin = model.GetComponentInChildren<SkinnedMeshRenderer>(true);
                Assert.IsNotNull(skin, path);
                var bones = skin.bones;
                foreach (var bonePath in paths)
                {
                    var source = master.transform.Find(bonePath);
                    var target = model.transform.Find(bonePath);
                    Assert.IsNotNull(source, bonePath);
                    Assert.IsNotNull(target, $"{path} is missing {bonePath}");
                    CollectionAssert.Contains(bones, target, path);
                    Assert.AreEqual(source.localPosition, target.localPosition, path);
                    Assert.AreEqual(source.localRotation, target.localRotation, path);
                    Assert.AreEqual(source.localScale, target.localScale, path);
                }
            }
        }
    }
}
