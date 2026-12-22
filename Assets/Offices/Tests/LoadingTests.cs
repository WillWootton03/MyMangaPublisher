using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class LoadingTests
    {
        [Test]
        public void StartupCanLoadBothScenes()
        {
            var scenes = System.Array.FindAll(EditorBuildSettings.scenes, scene => scene.enabled);
            Assert.AreEqual("Assets/Offices/Scenes/Loading.unity", scenes[0].path);
            Assert.IsTrue(System.Array.Exists(scenes, scene => scene.path == "Assets/Offices/Scenes/OfficeGrid.unity"));
        }

        [TestCase("LoadingDesk")]
        [TestCase("LoadingDeskNight")]
        [TestCase("LoadingDeskEdition")]
        public void LoadingBackgroundFitsWidescreen(string path)
        {
            var desk = Resources.Load<Texture2D>(path);
            Assert.IsNotNull(desk, path);
            Assert.That((float)desk.width / desk.height, Is.EqualTo(16f / 9f).Within(.005f));
        }

        [Test]
        public void CameraAndInterfaceMustFinishInTwoDifferentFrames()
        {
            var gate = new LoadingFrames();
            gate.CameraRendered(1);
            gate.Presented(1, true);
            gate.Presented(1, true);
            Assert.IsFalse(gate.Ready);
            gate.CameraRendered(2);
            gate.Presented(2, true);
            Assert.IsTrue(gate.Ready);
            Assert.IsTrue(gate.CanReveal(3, 2));
            Assert.IsFalse(gate.CanReveal(4, 2));
            gate.Reset();
            Assert.IsFalse(gate.Ready);
            gate.Presented(2, true);
            Assert.IsFalse(gate.Ready);
        }

        [Test]
        public void FastLoadStaysCoveredForTwoSeconds()
        {
            var gate = new LoadingFrames();
            gate.CameraRendered(1);
            gate.Presented(1, true);
            gate.CameraRendered(2);
            gate.Presented(2, true);
            Assert.IsFalse(gate.CanReveal(3, 1.999));
            Assert.IsTrue(gate.CanReveal(3, 2));
        }

        [Test]
        public void SlowLoadCanRevealAsSoonAsBothFramesAreReady()
        {
            var gate = new LoadingFrames();
            Assert.IsFalse(gate.CanReveal(1, 61));
            gate.CameraRendered(1);
            gate.Presented(1, true);
            Assert.IsFalse(gate.CanReveal(2, 61.01));
            gate.CameraRendered(2);
            gate.Presented(2, true);
            Assert.IsTrue(gate.CanReveal(3, 61.02));
        }

        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(false, false)]
        public void MissingCameraOrIncompleteDestinationRestartsTheWait(bool camera, bool ready)
        {
            var gate = new LoadingFrames();
            gate.CameraRendered(9);
            gate.Presented(9, true);
            if (camera) gate.CameraRendered(10);
            gate.Presented(10, ready);
            Assert.IsFalse(gate.Ready);
            gate.CameraRendered(11);
            gate.Presented(11, true);
            Assert.IsFalse(gate.Ready);
            gate.CameraRendered(13);
            gate.Presented(13, true);
            Assert.IsFalse(gate.Ready);
            gate.CameraRendered(14);
            gate.Presented(14, true);
            Assert.IsTrue(gate.Ready);
        }
    }
}
