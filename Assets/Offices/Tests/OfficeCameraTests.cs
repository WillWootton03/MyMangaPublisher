using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class OfficeCameraTests
    {
        Camera view;
        OfficeCamera controls;
        RenderTexture target;

        [SetUp]
        public void SetUp()
        {
            view = new GameObject("Test camera").AddComponent<Camera>();
            view.enabled = false;
            view.orthographic = true;
            target = new RenderTexture(1200, 800, 24);
            view.targetTexture = target;
            view.aspect = 1.5f;
            controls = new OfficeCamera(view, new Bounds(new Vector3(10, -.19f, 10), new Vector3(20, .38f, 20)));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(view.gameObject);
            Object.DestroyImmediate(target);
        }

        Vector3 Ground(Vector2 pixel)
        {
            var ray = view.ScreenPointToRay(pixel);
            Assert.IsTrue(new Plane(Vector3.up, 0).Raycast(ray, out float distance));
            return ray.GetPoint(distance);
        }

        [Test]
        public void VillageCanFrameTheHorizonWithoutChangingItsOpeningView()
        {
            controls = new OfficeCamera(view, new Bounds(new Vector3(6, -.19f, 6), new Vector3(12, .38f, 12)));
            float opening = view.orthographicSize;
            Aim(10);
            controls.Zoom(-100, view.pixelRect.center);
            Settle();
            var top = view.ViewportPointToRay(new Vector3(.5f, 1, 0));
            Assert.Greater(top.direction.y, 0, "The top of the frame must reach above the horizon.");
            Assert.Less(view.ViewportPointToRay(new Vector3(.5f, .5f, 0)).direction.y, 0);
            controls.FrameFloor();
            Assert.AreEqual(opening, view.orthographicSize, .001f);
        }

        [Test]
        public void AobashiCanSeePastTheRidgeAndLeaveItsWideZoomBehind()
        {
            controls.ChangeOffice(new Bounds(new Vector3(12, -.19f, 12), new Vector3(24, .38f, 24)), 4);
            controls.FrameFloor();
            float opening = view.orthographicSize;
            Aim(10);
            controls.Zoom(-100, view.pixelRect.center);
            Settle();
            Assert.Greater(view.orthographicSize, opening);
            var sky = view.ViewportPointToRay(new Vector3(.5f, 1, 0));
            Assert.Greater(sky.direction.y, .05f);
            var bottom = view.ViewportPointToRay(new Vector3(.5f, 0, 0));
            Assert.Greater(bottom.origin.y, -15.2f * 24 / 28);

            float NearPlanePosition() => Vector3.Dot(view.transform.position, view.transform.forward) + view.nearClipPlane;
            float plane = NearPlanePosition();
            controls.Move(Vector2.down, 0, 1);
            Assert.AreEqual(plane, NearPlanePosition(), .001f);
            controls.Move(Vector2.up, 0, 1);
            Assert.AreEqual(plane, NearPlanePosition(), .001f);
            controls.FrameFloor();
            Assert.AreEqual(opening, view.orthographicSize, .001f);
            controls.Zoom(-100, view.pixelRect.center);
            Settle();
            controls.ChangeOffice(new Bounds(new Vector3(6, -.19f, 6), new Vector3(12, .38f, 12)), 1);
            Assert.LessOrEqual(view.orthographicSize, 22f);
        }

        [TestCase(12, 0f)]
        [TestCase(16, -3.2f)]
        [TestCase(20, -6f)]
        public void LowOrbitKeepsForegroundStreetInFrontOfNearPlane(int side, float streetY)
        {
            var bounds = new Bounds(new Vector3(side / 2f, -.19f, side / 2f), new Vector3(side, .38f, side));
            controls = new OfficeCamera(view, bounds);
            Aim(10);
            controls.Zoom(-100, view.pixelRect.center);
            Settle();
            var street = new Plane(Vector3.up, new Vector3(0, streetY, 0));
            for (int i = 0; i < 8; i++)
            {
                foreach (float x in new[] { 0f, .5f, 1f })
                {
                    var bottom = view.ViewportPointToRay(new Vector3(x, 0, 0));
                    Assert.IsTrue(street.Raycast(bottom, out var distance) && distance > 0,
                        $"Near plane cuts off the street at heading {45 * i}, viewport x {x}");
                }
                controls.Orbit(Vector2.right * (45 * view.pixelHeight / 160f));
            }
        }

        [Test]
        public void FloorTransitionHasDedicatedLayerAndRevealShader()
        {
            Assert.That(LayerMask.NameToLayer("OfficeTransition"), Is.GreaterThan(0));
            Assert.NotNull(Resources.Load<Shader>("OfficeFloorReveal"));
        }

        void CheckSteepLimit()
        {
            Assert.False(view.orthographic);
            Assert.That(Vector3.Angle(Vector3.down, view.transform.forward), Is.EqualTo(3f).Within(.001f));
        }

        [Test]
        public void BothPresetsKeepPerspectiveWhenFramingTheFloor()
        {
            Assert.IsFalse(view.orthographic);
            Assert.That(Vector3.Angle(Vector3.down, view.transform.forward), Is.EqualTo(40f).Within(.001f));
            controls.ToggleAngle();
            CheckSteepLimit();
            controls.SetBuildMenu(true);
            CheckSteepLimit();
            controls.FrameFloor();
            CheckSteepLimit();
            controls.ToggleAngle();
            Assert.That(Vector3.Angle(Vector3.down, view.transform.forward), Is.EqualTo(40f).Within(.001f));
        }

        void Aim(float pitch)
        {
            controls.ToggleAngle();
            controls.Orbit(Vector2.up * ((OfficeCamera.MaximumTilt - pitch) * view.pixelHeight / 160f));
        }

        void Settle() => controls.Move(Vector2.zero, 0, 1f);

        [TestCase(false)]
        [TestCase(true)]
        public void ZoomOutFromBuildOverviewWidensTheView(bool steep)
        {
            controls.SetBuildMenu(true);
            if (steep) controls.ToggleAngle();
            float overview = view.orthographicSize;
            controls.Zoom(-1, view.pixelRect.center);
            Settle();
            Assert.Greater(view.orthographicSize, overview);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ZoomKeepsThePointedAtTileUnderTheMouse(bool steep)
        {
            if (steep) controls.ToggleAngle();
            controls.Move(Vector2.zero, 1, .27f);
            var pointer = new Vector2(690, 465);
            var point = Ground(pointer);
            float original = view.orthographicSize;
            controls.Zoom(6, pointer);
            for (int i = 0; i < 40; i++)
            {
                controls.Move(Vector2.zero, 0, 1f / 60);
                Assert.That(Vector3.Distance(point, Ground(pointer)), Is.LessThan(.001f));
            }
            Assert.Less(view.orthographicSize, original * .5f);
            controls.Zoom(-6, pointer);
            Settle();
            Assert.AreEqual(original, view.orthographicSize, .001f);
            Assert.That(Vector3.Distance(point, Ground(pointer)), Is.LessThan(.001f));
        }

        [Test]
        public void OrbitChangesTiltAndHeadingWithoutMovingTheFocusOrZoom()
        {
            var center = view.pixelRect.center;
            controls.Zoom(8, center);
            Settle();
            controls.Move(Vector2.right, 0, .4f);
            var before = Ground(center);
            var size = view.orthographicSize;
            var right = view.transform.right;
            controls.Orbit(new Vector2(0, 160));
            Assert.IsTrue(controls.Angled);
            Assert.Greater(view.transform.forward.y, -.99f);
            Assert.That(Vector3.Distance(view.transform.right, right), Is.LessThan(.001f));
            var tilt = view.transform.forward.y;
            controls.Orbit(new Vector2(180, 0));
            Assert.Greater(Vector3.Angle(view.transform.right, right), 10);
            Assert.AreEqual(tilt, view.transform.forward.y, .001f);
            Assert.That(Vector3.Distance(before, Ground(center)), Is.LessThan(.001f));
            Assert.AreEqual(size, view.orthographicSize);
        }

        [Test]
        public void ExtremeOrbitStaysAboveTheFloorAndStopsShortOfVertical()
        {
            controls.Move(Vector2.one, 0, 5);
            var center = view.pixelRect.center;
            var edge = Ground(center);
            controls.Orbit(new Vector2(15000, 5000));
            Assert.Greater(view.transform.position.y, 0);
            Assert.Less(view.transform.forward.y, -.1f);
            Assert.That(Vector3.Distance(edge, Ground(center)), Is.LessThan(.001f));
            controls.Move(-Vector2.one, -1, 10);
            var point = Ground(center);
            Assert.That(point.x, Is.InRange(-.001f, 20.001f));
            Assert.That(point.z, Is.InRange(-.001f, 20.001f));
            controls.Orbit(new Vector2(0, -5000));
            Assert.IsFalse(controls.Angled);
            CheckSteepLimit();
            Assert.That(Vector3.Distance(point, Ground(center)), Is.LessThan(.001f));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RotationHoldsFocusAndKeyboardPanFollowsScreenAxes(bool steep)
        {
            if (steep) controls.ToggleAngle();
            var center = view.pixelRect.center;
            controls.Zoom(10, center);
            Settle();
            controls.Move(Vector2.right, 0, .25f);
            var start = Ground(center);
            var size = view.orthographicSize;
            var initial = view.transform.rotation;
            controls.Move(Vector2.zero, 1, .9f);
            Assert.AreEqual(90f, Quaternion.Angle(initial, view.transform.rotation), .001f);
            Assert.AreEqual(size, view.orthographicSize);
            Assert.That(Vector3.Distance(start, Ground(center)), Is.LessThan(.001f));
            controls.Move(Vector2.up, 0, .1f);
            var pixel = view.WorldToScreenPoint(start);
            Assert.AreEqual(center.x, pixel.x, .01f);
            Assert.Less(pixel.y, center.y);
            controls.Move(Vector2.right, 0, .1f);
            Assert.Less(view.WorldToScreenPoint(start).x, center.x);
            controls.Move(Vector2.zero, -1, .9f);
            Assert.That(Quaternion.Angle(initial, view.transform.rotation), Is.LessThan(.05f));
        }

        [Test]
        public void ChangingAnglePreservesTheInspectionPointAndZoom()
        {
            controls.Zoom(9, new Vector2(675, 310));
            Settle();
            var center = view.pixelRect.center;
            var before = Ground(center);
            float size = view.orthographicSize;
            controls.ToggleAngle();
            CheckSteepLimit();
            Assert.AreEqual(size, view.orthographicSize);
            Assert.That(Vector3.Distance(before, Ground(center)), Is.LessThan(.001f));
            controls.ToggleAngle();
            Assert.That(Vector3.Distance(before, Ground(center)), Is.LessThan(.001f));
        }

        [Test]
        public void NavigationStaysBoundedAndResetRestoresOverview()
        {
            var center = view.pixelRect.center;
            var original = view.transform.position;
            var size = view.orthographicSize;
            controls.Zoom(200, center);
            Settle();
            Assert.That(view.orthographicSize, Is.InRange(.5f, 2f));
            controls.Move(Vector2.one, 1, 20);
            var ground = Ground(center);
            Assert.That(ground.x, Is.InRange(-.001f, 20.001f));
            Assert.That(ground.z, Is.InRange(-.001f, 20.001f));
            controls.Zoom(-200, center);
            Settle();
            Assert.That(view.orthographicSize, Is.InRange(size, size * 2));
            controls.FrameFloor();
            Assert.IsTrue(controls.InOverview);
            Assert.AreEqual(size, view.orthographicSize);
            Assert.AreEqual(original, view.transform.position);
        }

        [TestCase(10f)]
        [TestCase(30f)]
        [TestCase(50f)]
        [TestCase(80f)]
        public void TiltedViewKeepsStraightWallsAndACloserFrontEdge(float pitch)
        {
            Aim(pitch);
            Assert.IsFalse(view.orthographic);
            Vector2 Project(float x, float z) => view.WorldToScreenPoint(new Vector3(x, 2.4f, z));
            var front = Vector2.Distance(Project(0, 0), Project(20, 0));
            var back = Vector2.Distance(Project(0, 20), Project(20, 20));
            Assert.Less(back, front);
            Assert.Greater(back, .8f * front);
            var a = Project(0, 0);
            var b = Project(0, 20);
            var mid = Project(0, 10);
            var direction = (b - a).normalized;
            Assert.That(Mathf.Abs(Vector2.Dot(Vector2.Perpendicular(direction), mid - a)), Is.LessThan(.01f));

            controls.Orbit(Vector2.down * 2000);
            CheckSteepLimit();
            Vector2 bottom = view.WorldToScreenPoint(Vector3.zero);
            Assert.That(Vector2.Distance(bottom, Project(0, 0)), Is.GreaterThan(.1f));
        }

        [TestCase(10f)]
        [TestCase(50f)]
        [TestCase(87f)]
        public void ZoomAtAnAngleKeepsFloorPickingAccurate(float pitch)
        {
            Aim(pitch);
            var tile = new Vector3(8.5f, 0, 15.5f);
            Vector2 pixel = view.WorldToScreenPoint(tile);
            controls.Zoom(20, pixel);
            for (int i = 0; i < 40; i++) controls.Move(Vector2.zero, 0, 1f / 60);
            Assert.That(Vector3.Distance(tile, Ground(pixel)), Is.LessThan(.002f));
            Assert.That(Vector2.Distance(pixel, view.WorldToScreenPoint(tile)), Is.LessThan(.5f));
        }

        [TestCase(1.78f)]
        [TestCase(.67f)]
        public void OverviewFitsAllCornersInBothViews(float aspect)
        {
            view.aspect = aspect;
            controls.FrameFloor();
            for (int i = 0; i < 2; i++)
            {
                foreach (float x in new[] { -.08f, 20.08f })
                foreach (float z in new[] { -.08f, 20.08f })
                foreach (float y in new[] { -.38f, 2.4f })
                {
                    var point = view.WorldToViewportPoint(new Vector3(x, y, z));
                    Assert.That(point.x, Is.InRange(.089f, .911f));
                    Assert.That(point.y, Is.InRange(.089f, .911f));
                }
                controls.ToggleAngle();
            }
        }
    }
}
