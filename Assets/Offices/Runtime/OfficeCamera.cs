using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Orbit and zoom around the floor point at the centre of the screen.
    // Input is supplied by the preview so placement and UI use the same camera.
    public sealed class OfficeCamera
    {
        // Long viewing distance gives tilted walls a modest depth cue on a 20 x 20 board.
        const float PerspectiveDistance = 110f;
        const float DefaultTilt = 50f;
        const float MinimumTilt = 10f;
        const float OrbitDegreesPerScreen = 160f;
        const float AngleOffset = 35f;
        const float ClosestSize = 1.25f;
        const float PanSpeed = 1.4f; // orthographic half-heights per second
        const float TurnSpeed = 100f; // degrees per second
        const float ZoomStep = 1.2f;

        readonly Camera view;
        readonly Bounds floor;
        readonly Vector3 extent;
        Vector3 focus;
        float yaw, targetSize;
        float pitch = 90f;
        float distance;
        bool buildMenu;
        float overviewOffset;
        Vector2 zoomAnchor;

        public bool Angled => pitch < 90f;
        public bool InOverview { get; private set; }

        public OfficeCamera(Camera view, Bounds floor)
        {
            this.view = view;
            this.floor = floor;
            extent = new Vector3(floor.extents.x + WallView.Thickness * .5f,
                Mathf.Max(floor.size.y, WallView.Height), floor.extents.z + WallView.Thickness * .5f);
            view.farClipPlane = Mathf.Max(view.farClipPlane, 4 * PerspectiveDistance + 2 * extent.magnitude + 5);
            FrameFloor();
        }

        float Aspect => Mathf.Max(.01f, view.aspect);

        public void SetBuildMenu(bool open)
        {
            buildMenu = open;
            if (InOverview) FrameFloor();
        }

        public void FrameFloor()
        {
            InOverview = true;
            yaw = Angled ? AngleOffset : 0;
            pitch = Angled ? DefaultTilt : 90f;
            focus = new Vector3(floor.center.x, floor.max.y, floor.center.z);
            SetProjection();

            // The nearest corner can now be wider. Fit the actual eight corners,
            // leaving room for the toolbar and readout in both aspect ratios.
            float size = 0;
            var inverse = Quaternion.Inverse(view.transform.rotation);
            for (int i = 0; i < 8; i++)
            {
                var offset = new Vector3((i & 1) == 0 ? -extent.x : extent.x,
                    (i & 2) == 0 ? -floor.size.y : extent.y, (i & 4) == 0 ? -extent.z : extent.z);
                var local = inverse * offset;
                float scale = Angled ? distance / (distance + local.z) : 1;
                size = Mathf.Max(size, scale * Mathf.Max(Mathf.Abs(local.x) / Aspect, Mathf.Abs(local.y)));
            }
            // Reserve the drawer only in overview. A custom camera stays where the player left it.
            float bottom = buildMenu ? 1 - new BuildMenuLayout(view.pixelWidth, view.pixelHeight).Top / Mathf.Max(1, view.pixelHeight) + .015f : .09f;
            overviewOffset = bottom - .09f;
            targetSize = size / (.91f - bottom);
            SetSize(targetSize);
            ApplyPose();
        }

        public void ToggleAngle()
        {
            yaw = Mathf.Repeat(yaw + (Angled ? -AngleOffset : AngleOffset), 360f);
            pitch = Angled ? 90f : DefaultTilt;
            if (InOverview) FrameFloor();
            else
            {
                StopZoom();
                SetProjection();
            }
        }

        void SetProjection()
        {
            // Ease the perspective toward a parallel view near vertical. The overhead
            // view keeps even the tops of tall walls aligned with their grid edges.
            view.orthographic = !Angled;
            float strength = Mathf.Lerp(1f, .25f, Mathf.InverseLerp(60, 90, pitch));
            distance = Angled ? PerspectiveDistance / strength : 42f;
            // Keep depth precision for the thin wall finishes as the camera backs away.
            view.nearClipPlane = Mathf.Max(.1f, distance - 2 * extent.magnitude - 5);
            ApplyPose();
            SetSize(view.orthographicSize);
        }

        void SetSize(float halfHeight)
        {
            // Use the same vertical span at the focus point in both projections.
            view.orthographicSize = halfHeight;
            if (Angled) view.fieldOfView = 2 * Mathf.Rad2Deg * Mathf.Atan(halfHeight / distance);
        }

        void ApplyPose()
        {
            var rotation = Quaternion.Euler(pitch, yaw, 0);
            var offset = new Vector3(0, overviewOffset * view.orthographicSize, distance);
            view.transform.SetPositionAndRotation(focus - rotation * offset, rotation);
        }

        // Project camera-plane motion onto the floor along the viewing direction.
        // Keyboard panning and wheel zoom stay aligned with the screen at any angle.
        void Pan(Vector2 offset)
        {
            var tr = view.transform;
            var delta = tr.right * offset.x + tr.up * offset.y;
            delta -= tr.forward * (delta.y / tr.forward.y);
            ShiftFocus(delta);
        }

        void ShiftFocus(Vector3 delta)
        {
            focus.x = Mathf.Clamp(focus.x + delta.x, floor.min.x, floor.max.x);
            focus.z = Mathf.Clamp(focus.z + delta.z, floor.min.z, floor.max.z);
        }

        public void StopZoom() => targetSize = view.orthographicSize;

        // Rotate around the fixed floor focus. Keep the camera above the floor
        // and the picking rays pointed down, even at the shallowest angle.
        public void Orbit(Vector2 pixelDelta)
        {
            if (pixelDelta == Vector2.zero) return;
            float scale = OrbitDegreesPerScreen / Mathf.Max(1, view.pixelHeight);
            yaw = Mathf.Repeat(yaw + pixelDelta.x * scale, 360f);
            pitch = Mathf.Clamp(pitch - pixelDelta.y * scale, MinimumTilt, 90f);
            InOverview = false;
            SetProjection();
        }

        public void Zoom(float wheel, Vector2 pointer)
        {
            if (wheel == 0) return;
            // Use the same vertical space as FrameFloor. With the build menu open,
            // the angled overview can already be wider than the old zoom-out limit.
            float limit = extent.magnitude / Mathf.Min(.82f - overviewOffset, .82f * Aspect);
            zoomAnchor = pointer;
            targetSize = Mathf.Clamp(targetSize * Mathf.Pow(ZoomStep, -wheel), ClosestSize, limit);
        }

        bool FloorPoint(out Vector3 point)
        {
            var ray = view.ScreenPointToRay(zoomAnchor);
            var plane = new Plane(Vector3.up, focus);
            if (plane.Raycast(ray, out float t))
            {
                point = ray.GetPoint(t);
                return true;
            }
            point = default;
            return false;
        }

        public void Move(Vector2 pan, float turn, float seconds)
        {
            float size = view.orthographicSize;
            if (pan == Vector2.zero && turn == 0 && size == targetSize) return;

            InOverview = false;
            if (turn != 0)
            {
                yaw = Mathf.Repeat(yaw + turn * TurnSpeed * seconds, 360f);
                ApplyPose();
                if (pan == Vector2.zero && size == targetSize) return;
            }
            if (size != targetSize)
            {
                float next = Mathf.Lerp(size, targetSize, 1 - Mathf.Exp(-24f * seconds));
                if (Mathf.Abs(next - targetSize) < .001f) next = targetSize;
                // Measure on the floor itself. In perspective the correction varies
                // with depth, particularly near the horizon at shallow tilt.
                bool hit = FloorPoint(out var before);
                SetSize(next);
                if (overviewOffset != 0) ApplyPose();
                if (hit && before.x >= floor.min.x && before.x <= floor.max.x &&
                    before.z >= floor.min.z && before.z <= floor.max.z && FloorPoint(out var after))
                    ShiftFocus(before - after);
            }
            if (pan != Vector2.zero)
                Pan(Vector2.ClampMagnitude(pan, 1f) * (PanSpeed * view.orthographicSize * seconds));
            ApplyPose();
        }
    }
}
