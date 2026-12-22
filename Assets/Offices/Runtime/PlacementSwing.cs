using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MyMangaPublisher.Offices
{
    // Physics uses 720p-equivalent screen units. Audio measures grid travel separately.
    internal struct PlacementSwing
    {
        Vector2 previous, velocity, bend, angularVelocity;
        bool started;
        internal Vector2 Angle => Vector2.ClampMagnitude(bend, .44f);

        internal void Step(Vector2 point, float dt)
        {
            if (!started || dt <= 0 || dt > .15f)
            {
                this = default;
                previous = point;
                started = true;
                return;
            }
            var raw = (point - previous) / dt;
            previous = point;
            var before = velocity;
            velocity = Vector2.Lerp(velocity, Vector2.ClampMagnitude(raw, 2300), 1 - Mathf.Exp(-dt / .024f));
            var acceleration = (velocity - before) / dt;
            int steps = Mathf.CeilToInt(dt * 120);
            float h = dt / steps;
            var drive = -.00365f * acceleration - .017f * velocity;
            for (int i = 0; i < steps; i++)
            {
                angularVelocity += h * (drive - 50 * bend - 3.95f * angularVelocity);
                bend += h * angularVelocity;
                bend = Vector2.ClampMagnitude(bend, .62f);
            }
        }
    }

    internal struct PlacementTravel
    {
        TileGrid grid;
        Vector2Int origin, previous;
        Vector2 lastPointer;
        float cooldown;

        internal bool Step(TileGrid floor, Vector2Int cell, Vector2 pointer, float dt)
        {
            cooldown -= dt;
            // A stationary pointer may change cells when the view pans or zooms.
            bool moved = pointer != lastPointer;
            bool changedCell = cell != previous;
            if (floor != grid || (!moved && changedCell)) origin = cell;
            grid = floor;
            lastPointer = pointer;
            previous = cell;
            // An adjacent cell, including a diagonal neighbor, stays quiet.
            if (!moved || !changedCell || (cell - origin).sqrMagnitude < 4) return false;
            origin = cell;
            // Consume rapid jumps so a later one-tile adjustment can't play a stale cue.
            if (cooldown > 0) return false;
            cooldown = .20f;
            return true;
        }
    }

    public sealed partial class OfficeGridPreview
    {
        // Keep the grid, picks, mount transforms and saved positions authoritative.
        // Only the draw matrices move. Cache the submeshes for the whole gesture.
        sealed class CarryVisual
        {
            sealed class Piece
            {
                internal MeshRenderer Renderer;
                internal Mesh Mesh;
                internal Material[] Materials;
                internal Matrix4x4 Pose;
                internal bool Visible;
                internal int Submeshes;
            }

            internal readonly GameObject Root;
            readonly List<Piece> pieces = new();
            internal Vector3 Offset;
            internal Quaternion Tilt = Quaternion.identity;
            internal float Elapsed;
            internal readonly PlacedItem Item;

            internal CarryVisual(OfficeGridPreview office, GameObject root, PlacedItem item)
            {
                Root = root;
                Item = item;
                Add(office.surfaces[root]);
                if (item == null) return; // New catalogue preview.
                // Follow links only from the grabbed host to its contents. Picking
                // up a keyboard or chair must never lift the desk underneath it.
                foreach (var child in item.Mounts)
                    if (child != null) Add(office.surfaces[office.models[child]]);
                foreach (var seat in item.Seats)
                    if (seat != null) Add(office.surfaces[office.models[seat]]);
            }

            void Add(MeshRenderer[] parts)
            {
                foreach (var part in parts)
                {
                    if (part == null || !part.enabled || part.forceRenderingOff) continue;
                    var mesh = part.GetComponent<MeshFilter>().sharedMesh;
                    if (mesh == null) continue;
                    var materials = part.sharedMaterials;
                    pieces.Add(new Piece { Renderer = part, Mesh = mesh, Materials = materials,
                        Submeshes = Mathf.Min(mesh.subMeshCount, materials.Length) });
                    part.forceRenderingOff = true;
                }
            }

            internal void Restore()
            {
                foreach (var p in pieces)
                    if (p.Renderer != null) p.Renderer.forceRenderingOff = false;
            }

            internal Bounds Bounds()
            {
                var bounds = new Bounds(Root.transform.position, Vector3.zero);
                bool first = true;
                foreach (var p in pieces)
                {
                    p.Visible = p.Renderer != null && p.Renderer.gameObject.activeInHierarchy;
                    if (!p.Visible) continue;
                    if (first) bounds = p.Renderer.bounds;
                    else bounds.Encapsulate(p.Renderer.bounds);
                    first = false;
                }
                return bounds;
            }

            internal void Submit(OfficeGridPreview office, Bounds bounds, float amount, bool solid, bool invalid)
            {
                if (pieces.Count == 0) return;
                var tilt = Quaternion.Slerp(Quaternion.identity, Tilt, amount);
                var center = KeepInside(office.floor.bounds, bounds, tilt, bounds.center + Offset * amount);
                var matrix = Matrix4x4.TRS(center, tilt, Vector3.one)
                    * Matrix4x4.Translate(-bounds.center);
                var buffer = office.carryBuffer;
                // Compute one pose and read each color block once for all six passes.
                // DrawMesh copies the block, so subsequent groups can reuse the scratch list.
                var blocks = office.carryColors;
                while (blocks.Count < pieces.Count) blocks.Add(new MaterialPropertyBlock());
                for (int i = 0; i < pieces.Count; i++)
                {
                    var p = pieces[i];
                    if (!p.Visible) continue;
                    p.Renderer.GetPropertyBlock(blocks[i]);
                    p.Pose = matrix * p.Renderer.localToWorldMatrix;
                }
                void Draw(int pass)
                {
                    for (int i = 0; i < pieces.Count; i++)
                    {
                        var p = pieces[i];
                        if (!p.Visible) continue;
                        for (int j = 0; j < p.Submeshes; j++)
                            buffer.DrawMesh(p.Mesh, p.Pose, p.Materials[j], j, pass, blocks[i]);
                    }
                }
                if (solid) { Draw(0); return; }
                Draw(office.depthPass);
                Draw(office.tintPass);
                buffer.SetGlobalColor(OutlineColor, invalid ? new Color(1,.32f,.25f) : new Color(.44f,.84f,1));
                foreach (var dir in OutlineDirections)
                {
                    buffer.SetGlobalVector(OutlineOffset, dir * 1.55f);
                    Draw(office.edgePass);
                }
            }
        }

        PlacementSwing swing;
        PlacementTravel travel;
        bool rotatingSelection;
        bool menuLift;
        CarryVisual carried;
        readonly List<CarryVisual> falling = new();
        readonly List<MaterialPropertyBlock> carryColors = new();
        CommandBuffer carryBuffer;
        int depthPass, tintPass, edgePass;
        bool invalidCarry;
        bool fromMenuDrag;
        bool FreeItem => IsPlacing || (dragging && active != null && !HoldingAttachment);
        bool Swinging => FreeItem && (pending?.Kind ?? active.Kind) is not (FurnitureKind.Rug or FurnitureKind.CeilingLight);

        // Clip only the visual pose. The original candidate must still fail validation
        // when the pointer is outside, even if the preview has bounced onto a free tile.
        Vector3 wallNormal;
        bool outsideWall => wallNormal != Vector3.zero;
        FloorPlacement PreviewPose(FloorPlacement requested)
        {
            var area = requested.Area;
            if (dragging && active != null && active.HasChairs)
            {
                for (int i = 0; i < active.Seats.Length; i++)
                {
                    if (active.Seats[i] == null) continue;
                    var row = new SeatLayout(requested, i).ChairRow;
                    area.SetMinMax(Vector2Int.Min(area.min, row.min), Vector2Int.Max(area.max, row.max));
                }
            }
            var inside = new Vector2Int(Mathf.Clamp(area.xMin, 0, Mathf.Max(0, Grid.Width - area.width)),
                Mathf.Clamp(area.yMin, 0, Mathf.Max(0, Grid.Depth - area.height)));
            var correction = inside - area.min;
            wallNormal = new Vector3(Mathf.Clamp(correction.x, -1, 1), 0, Mathf.Clamp(correction.y, -1, 1)).normalized;
            return requested.Shift(correction);
        }

        // The tilted model can extend beyond its footprint. Project the three
        // rotated half axes onto the two floor axes, also during a drop.
        internal static Vector3 KeepInside(Bounds floorBounds, Bounds body, Quaternion tilt, Vector3 center)
        {
            var x = tilt * Vector3.right * body.extents.x;
            var y = tilt * Vector3.up * body.extents.y;
            var z = tilt * Vector3.forward * body.extents.z;
            const float inset = WallView.Thickness * .5f;
            float dx = Mathf.Min(floorBounds.extents.x, Mathf.Abs(x.x) + Mathf.Abs(y.x) + Mathf.Abs(z.x) + inset);
            float dz = Mathf.Min(floorBounds.extents.z, Mathf.Abs(x.z) + Mathf.Abs(y.z) + Mathf.Abs(z.z) + inset);
            center.x = Mathf.Clamp(center.x, floorBounds.min.x + dx, floorBounds.max.x - dx);
            center.z = Mathf.Clamp(center.z, floorBounds.min.z + dz, floorBounds.max.z - dz);
            return center;
        }

        struct WallRebound
        {
            internal float Time, Return;
            internal Vector3 Normal, Last;
        }
        WallRebound rebound;

        void ApplyRebound(Bounds body, float dt)
        {
            if (outsideWall)
            {
                // PreviewPose already put the entire footprint on the edge tile.
                // Give it a short inward kick there, even if the mouse travels far
                // off the map. Sliding along this wall keeps the current tile live.
                if (rebound.Normal != wallNormal) rebound = new WallRebound { Normal = wallNormal };
                float t = Mathf.Clamp01(rebound.Time / .34f);
                float bump = 6.75f * t * (1 - t) * (1 - t);
                carried.Offset = wallNormal * (.22f * bump) +
                    Vector3.up * (view.orthographicSize * .16f + .09f * bump);
                carried.Tilt = Quaternion.Slerp(carried.Tilt, Quaternion.identity, Mathf.Clamp01(2 * t));
                rebound.Last = KeepInside(floor.bounds, body, carried.Tilt, body.center + carried.Offset);
                rebound.Time += dt;
            }
            else if (rebound.Normal != Vector3.zero || rebound.Return > 0)
            {
                const float duration = .12f;
                if (rebound.Normal != Vector3.zero) rebound.Return = duration;
                rebound.Normal = Vector3.zero;
                rebound.Return = Mathf.Max(0, rebound.Return - dt);
                carried.Offset = Vector3.Lerp(carried.Offset, rebound.Last - body.center, rebound.Return / duration);
            }
        }

        void InitCarry()
        {
            depthPass = furnitureMaterial.FindPass("CarryDepth");
            tintPass = furnitureMaterial.FindPass("CarryTint");
            edgePass = furnitureMaterial.FindPass("HoverRim");
            carryBuffer = new CommandBuffer { name = "Placement swing" };
            view.AddCommandBuffer(CameraEvent.AfterForwardOpaque, carryBuffer);
        }

        void ResetHold()
        {
            carried?.Restore();
            carried = null;
            swing = default;
            rebound = default;
        }

        void StopCarry()
        {
            travel = default;
            ResetHold();
            foreach (var drop in falling) drop.Restore();
            falling.Clear();
            carryBuffer?.Clear();
        }

        bool StartDrop(PlacedItem item)
        {
            // A selected item's rotation also raises ItemPlaced. It has its own cue.
            if (rotatingSelection) return true;
            if (carried == null || !models.TryGetValue(item, out var root) ||
                (carried.Root != pending?.Preview && carried.Root != root)) return false;
            // A move keeps the same renderers throughout pickup, rotation and landing.
            // A purchase replaces the menu preview with the newly committed model.
            if (carried.Root == root)
            {
                falling.Add(carried);
                carried = null;
            }
            else
            {
                falling.Add(new CarryVisual(this, root, item) { Offset = carried.Offset, Tilt = carried.Tilt });
            }
            ResetHold();
            return true;
        }

        // Grabbing a desk during the computer's landing (or vice versa) must
        // release the old renderer overrides before a new visual takes ownership.
        void FinishRelatedDrops(PlacedItem grabbed)
        {
            for (int i = falling.Count - 1; i >= 0; i--)
            {
                var drop = falling[i];
                if (drop.Item != grabbed && drop.Item.AttachedTo != grabbed && grabbed.AttachedTo != drop.Item) continue;
                drop.Restore();
                falling.RemoveAt(i);
            }
        }

        void AnimateCarry(Vector2 mouse, float dt)
        {
            carryBuffer.Clear();
            var held = Swinging ? pending?.Preview ?? models[active] : null;
            bool tracking = BuildMenuOpen && !orbitPointer.HasValue && view.pixelRect.Contains(mouse) &&
                !menu.GameMenuOpen && (IsPlacing || dragging) && !HoldingAttachment;
            if (tracking && (hasPointer || blockedPreviewCell.HasValue) && !outsideWall)
            {
                if (travel.Step(Grid, blockedPreviewCell ?? pivot, mouse, dt) && !menuLift)
                    Sound?.PlaySwing();
            }
            else travel = default;
            for (int i = falling.Count - 1; i >= 0; i--)
            {
                var drop = falling[i];
                float before = drop.Elapsed;
                drop.Elapsed += dt;
                bool valid = drop.Root != null && drop.Root.activeInHierarchy && drop.Item.Owner == Grid;
                if (valid && before < .30f && drop.Elapsed >= .30f) Sound?.PlayLanding();
                if (!valid || drop.Elapsed >= .48f || held == drop.Root)
                {
                    drop.Restore();
                    falling.RemoveAt(i);
                    continue;
                }
                float u = drop.Elapsed / .30f;
                bool landed = u >= 1;
                drop.Submit(this, drop.Bounds(), landed ? .055f * Mathf.Sin((drop.Elapsed - .30f) * Mathf.PI / .18f) : 1 - u*u,
                    landed, false);
            }
            if (held == null || !held.activeInHierarchy || !tracking ||
                depthPass < 0 || tintPass < 0 || edgePass < 0)
            {
                ResetHold();
                return;
            }
            if (carried?.Root != held)
            {
                ResetHold();
                carried = new CarryVisual(this, held, IsPlacing ? null : active);
            }
            if (menuLift && IsPlacing)
            {
                menuLift = false;
                Sound?.PlaySwing();
            }
            float unit = 720f / Mathf.Max(1, view.pixelHeight);
            swing.Step(mouse * unit, dt);
            var angle = swing.Angle;
            var cam = view.transform;
            carried.Offset = cam.up * (view.orthographicSize * .20f) +
                (cam.right * angle.x + cam.up * angle.y) * (view.orthographicSize * .28f);
            if (IsPlacing)
            {
                // Track sub-cell movement smoothly. The marked grid cell stays snapped.
                Vector3 screen = view.WorldToScreenPoint(held.transform.position);
                float pixels = Mathf.Min(view.pixelHeight * .20f, (view.pixelRect.yMax - mouse.y) * .65f);
                Vector3 follow = view.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y - pixels, screen.z));
                carried.Offset += follow - held.transform.position;
            }
            carried.Tilt = Quaternion.AngleAxis(-angle.x * Mathf.Rad2Deg, cam.forward)
                * Quaternion.AngleAxis(angle.y * Mathf.Rad2Deg, cam.right);
            var body = carried.Bounds();
            ApplyRebound(body, dt);
            carried.Submit(this, body, 1, false, invalidCarry);
        }
    }
}
