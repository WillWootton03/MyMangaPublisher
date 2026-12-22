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
        public const float MaximumTilt = 87f;
        const float OrbitDegreesPerScreen = 160f;
        const float AngleOffset = 35f;
        const float ClosestSize = 1.25f;
        const float PanSpeed = 1.4f; // orthographic half-heights per second
        const float TurnSpeed = 100f; // degrees per second
        const float ZoomStep = 1.2f;

        readonly Camera view;
        Bounds floor;
        Vector3 extent;
        Vector3 focus;
        float yaw, targetSize;
        float pitch = DefaultTilt;
        float distance;
        int districtTier = 1;
        bool Riverside => districtTier == 3;
        // A little over ten degrees above the centre ray reveals the sky at low orbit.
        const float TownHalfHeight = 22f;
        const float RiversideHalfHeight = 67f;
        const float AobashiHalfHeight = 29f;
        const float RiversideOverview = 1.55f;
        bool buildMenu;
        float overviewOffset;
        Vector2 zoomAnchor;

        // The V preset switches between the normal orbit and the steepest allowed tilt.
        public bool Angled => pitch < MaximumTilt;
        public bool InOverview { get; private set; }
        internal Vector3 Focus => focus;

        public OfficeCamera(Camera view, Bounds floor)
        {
            this.view = view;
            view.orthographic = false;
            MeasureFloor(floor);
            FrameFloor();
        }

        // Keep a desk at the same apparent size and offset from the starter corner.
        // Home remains the explicit full-floor overview.
        public void ChangeOffice(Bounds next, int tier)
        {
            // Preserve a close inspection. A wide meadow shot would exceed a smaller district.
            bool leavingAobashi = districtTier == 4 && tier != 4;
            bool reframe = (tier == 3 && InOverview) ||
                (Riverside && tier != 3 && view.orthographicSize > extent.magnitude / .82f);
            districtTier = tier;
            var shift = next.max - floor.max;
            MeasureFloor(next);
            if (reframe || (leavingAobashi && view.orthographicSize > ZoomLimit()))
            {
                FrameFloor();
                return;
            }
            ShiftFocus(shift);
            InOverview = false;
            StopZoom();
            SetProjection();
        }

        void MeasureFloor(Bounds floor)
        {
            this.floor = floor;
            extent = new Vector3(floor.extents.x + WallView.Thickness * .5f,
                Mathf.Max(floor.size.y, WallView.Height), floor.extents.z + WallView.Thickness * .5f);
            view.farClipPlane = Mathf.Max(view.farClipPlane, 4 * PerspectiveDistance + 2 * extent.magnitude + 5);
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
            pitch = Angled ? DefaultTilt : MaximumTilt;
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
                float scale = distance / (distance + local.z);
                size = Mathf.Max(size, scale * Mathf.Max(Mathf.Abs(local.x) / Aspect, Mathf.Abs(local.y)));
            }
            // Reserve the drawer only in overview. A custom camera stays where the player left it.
            float bottom = buildMenu ? 1 - new BuildMenuLayout(view.pixelWidth, view.pixelHeight).Top / Mathf.Max(1, view.pixelHeight) + .005f : .09f;
            overviewOffset = bottom - .09f;
            targetSize = size / (.91f - bottom);
            if (Riverside && !buildMenu && Angled) targetSize *= RiversideOverview;
            SetSize(targetSize);
            ApplyPose();
        }

        public void ToggleAngle()
        {
            pitch = Angled ? MaximumTilt : DefaultTilt;
            if (InOverview) FrameFloor();
            else
            {
                StopZoom();
                SetProjection();
            }
        }

        void SetProjection()
        {
            SetSize(view.orthographicSize);
            ApplyPose();
        }

        void SetSize(float halfHeight)
        {
            // Back away on wide river shots to avoid stretching the foreground.
            float strength = Mathf.Lerp(1f, .25f, Mathf.InverseLerp(60, 90, pitch));
            float arm = Riverside ? Mathf.Max(PerspectiveDistance, halfHeight * 3.5f) : PerspectiveDistance;
            distance = arm / strength;
            // Keep using the half-height at the focus point for zoom and pan speed.
            view.orthographicSize = halfHeight;
            view.fieldOfView = 2 * Mathf.Rad2Deg * Mathf.Atan(halfHeight / distance);
        }

        void ApplyPose()
        {
            var rotation = Quaternion.Euler(pitch, yaw, 0);
            var offset = new Vector3(0, overviewOffset * view.orthographicSize, distance);
            view.transform.SetPositionAndRotation(focus - rotation * offset, rotation);

            // Small floors still have foreground streets. Reserve enough depth for
            // the outer houses, including a diagonal view panned to the far corner.
            float foreground = 2 * extent.magnitude + 5;
            if (districtTier <= 2) foreground = Mathf.Max(foreground, 86);
            if (Riverside) foreground = Mathf.Max(64, 2.4f * view.orthographicSize + 10);
            if (districtTier == 4)
            {
                // Anchor the wide view to the block so panning cannot bring a tower in front of the office.
                float advance = Vector3.Dot(focus - floor.center, view.transform.forward);
                foreground = Mathf.Max(foreground, 2.1f * view.orthographicSize + advance);
            }
            view.nearClipPlane = Mathf.Max(.1f, distance - foreground);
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
            pitch = Mathf.Clamp(pitch - pixelDelta.y * scale, MinimumTilt, MaximumTilt);
            InOverview = false;
            SetProjection();
        }

        float ZoomLimit()
        {
            // Use the same vertical space as FrameFloor. With the build menu open,
            // the angled overview can already be wider than the old zoom-out limit.
            float limit = extent.magnitude / Mathf.Min(.82f - overviewOffset, .82f * Aspect);
            if (districtTier <= 2) limit = Mathf.Max(limit, TownHalfHeight);
            if (Riverside) limit = Mathf.Max(limit, RiversideHalfHeight * Mathf.Min(1f, 2.2f / Aspect));
            if (districtTier == 4) limit = Mathf.Max(limit, AobashiHalfHeight);
            return limit;
        }

        public void Zoom(float wheel, Vector2 pointer)
        {
            if (wheel == 0) return;
            zoomAnchor = pointer;
            targetSize = Mathf.Clamp(targetSize * Mathf.Pow(ZoomStep, -wheel), ClosestSize, ZoomLimit());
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
                if (Riverside || overviewOffset != 0) ApplyPose();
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
