using System.Collections.Generic;
using static MyMangaPublisher.Offices.BuildMenuSkin;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class OfficeGridPreview
    {
        // One controller and HUD. A second view runs only during floor changes.
        // Each floor keeps its own objects at the same world origin.
        sealed class Level
        {
            public TileGrid Grid;
            public string Label;
            public GameObject Root;
            public WallView Walls;
            public WallTool Tool;
            public FloorView Finish;
            public StairwellView Wells;
            public readonly MaterialPropertyBlock Colors = new();
            public readonly Dictionary<PlacedItem, GameObject> Models = new();
        }

        Level[] levels;
        Level current;
        FloorView sharedPatterns;
        public OfficeBuilding Building { get; private set; }
        internal string FloorLabel => current.Label;
        public int FloorNumber => Grid.FloorIndex + 1;
        public void FloorUp() => ChangeFloor(1);
        public void FloorDown() => ChangeFloor(-1);

        void CreateLevels()
        {
            transitionLayer = LayerMask.NameToLayer("OfficeTransition");
            levels = new Level[Building.Count];
            for (int i = 0; i < levels.Length; i++)
            {
                var grid = Building[i];
                var walls = new WallView(floor, grid, doorModel, furnitureMaterial, windowModel);
                var level = levels[i] = new Level
                {
                    Grid = grid,
                    Label = $"{i+1}/{Building.Count}",
                    Root = new GameObject($"Office floor {i+1}"),
                    Walls = walls,
                    Tool = new WallTool(grid, walls)
                };
                walls.ParentTo(level.Root.transform);
                if (walls.Doors != null) walls.Doors.ResolveModel = menu.ResolveModel;
                if (walls.Windows != null) walls.Windows.ResolveModel = menu.ResolveModel;
                if (i > 0) level.Wells = new StairwellView(grid, level.Colors, level.Root.transform, floor);
                level.Root.SetActive(i == 0);
                grid.ItemChanged += item => SyncLevelItem(level, item);
                grid.WallsChanged += walls.Rebuild;
                grid.WallsChanged += () => SyncKitchen(level);
                grid.WallFinishes.Changed += () => walls.Finishes?.Rebuild(grid.WallFinishes);
            }
            Building.Transferred += SyncTransfer;
            Bind(levels[0]);
        }

        void Bind(Level level)
        {
            current = level;
            Grid = level.Grid;
            colors = level.Colors;
            models = level.Models;
            wallView = level.Walls;
            wallTool = level.Tool;
            floorView = level.Finish;
            history = Grid.History;
        }

        void DisposeLevels()
        {
            if (levels == null) return;
            EndFloorSlide();
            if (floorReveal != null) Destroy(floorReveal);
            if (transitionCamera != null) Destroy(transitionCamera.gameObject);
            if (transitionFloor != null) Destroy(transitionFloor.gameObject);
            Building.Transferred -= SyncTransfer;
            foreach (var level in levels)
            {
                level.Walls.Dispose();
                level.Finish?.Dispose();
                level.Wells?.Dispose();
                if (level.Root != null) Destroy(level.Root);
            }
        }

        void SyncKitchen(Level level)
        {
            var visible = current;
            Bind(level);
            try { RefreshKitchenEnds(); }
            finally { Bind(visible); }
        }

        // A linked undo may have been requested on the other floor.
        void SyncLevelItem(Level level, PlacedItem item)
        {
            var visible = current;
            Bind(level);
            try
            {
                SyncItem(item);
                if (item.Kind == FurnitureKind.Stairs)
                {
                    models.TryGetValue(item, out var model);
                    levels[Grid.FloorIndex + 1].Wells.Sync(item, model);
                }
            }
            finally { Bind(visible); }
        }

        static void Carry(Level from, Level to, PlacedItem item)
        {
            if (from == to || !from.Models.Remove(item, out var model)) return;
            to.Models.Add(item, model);
            model.transform.SetParent(to.Root.transform, true);
            foreach (var child in item.Mounts) if (child != null) Carry(from, to, child);
            foreach (var chair in item.Seats) if (chair != null) Carry(from, to, chair);
        }

        void SyncTransfer(TileGrid source, PlacedItem item)
        {
            var dest = levels[item.Owner.FloorIndex];
            Carry(levels[source.FloorIndex], dest, item);
            SyncLevelItem(dest, item);
        }

        // Transient drags move only visuals. The purchase and its cells remain
        // on the source grid until the destination accepts the entire group.
        void RestoreCarried(PlacedItem item)
        {
            if (item.Owner != Grid) EndFloorSlide();
            var home = levels[item.Owner.FloorIndex];
            Carry(current, home, item);
            var visible = current;
            Bind(home);
            try { ShowCommitted(item); }
            finally { Bind(visible); }
        }

        // Both grids keep their editing coordinates. Render their origins one
        // stair rise apart in the same moving view, with a short overlap so the
        // opaque upper slab cannot instantly hide the lower room.
        const float SlideSeconds = .34f;
        int transitionLayer;
        readonly List<Renderer> transitionRenderers = new();
        readonly List<int> originalLayers = new();
        Camera transitionCamera;
        MeshRenderer transitionFloor;
        Material floorReveal;
        RenderTexture departingFloor;
        Level departing;
        float slideStarted;
        int slideDirection;
        int normalMask;
        bool raisedView, hasTransitionFrame;

        float SlideTime => Mathf.Clamp01((Time.unscaledTime - slideStarted) / SlideSeconds);
        float Travel => Mathf.SmoothStep(0, 1, SlideTime);
        float DestinationHeight => departing == null ? 0 : slideDirection * WallView.Height * (1 - Travel);

        void PrepareTransitionView()
        {
            if (transitionCamera != null) return;
            floorReveal = new Material(Resources.Load<Shader>("OfficeFloorReveal"));
            transitionCamera = new GameObject("Floor transition camera").AddComponent<Camera>();
            transitionCamera.enabled = false;
            // Only one extra slab is needed, even with many floors in the building.
            var slab = new GameObject("Connecting floor");
            slab.layer = transitionLayer;
            slab.AddComponent<MeshFilter>().sharedMesh = floor.GetComponent<MeshFilter>().sharedMesh;
            transitionFloor = slab.AddComponent<MeshRenderer>();
            transitionFloor.sharedMaterial = floor.sharedMaterial;
            slab.transform.SetPositionAndRotation(floor.transform.position, floor.transform.rotation);
            slab.transform.localScale = floor.transform.lossyScale;
        }

        void StartFloorSlide(Level previous, int step, float progress)
        {
            if (!isActiveAndEnabled || progress >= 1 || view.pixelWidth == 0 || view.pixelHeight == 0 ||
                transitionLayer < 0)
            {
                previous.Root.SetActive(false);
                return;
            }

            PrepareTransitionView();
            // Isolate just the previous floor for the second pass. Preserve each
            // renderer's original layer, including invisible walls and doors.
            hasTransitionFrame = false;
            departing = previous;
            departing.Root.GetComponentsInChildren(true, transitionRenderers);
            foreach (var part in transitionRenderers)
            {
                originalLayers.Add(part.gameObject.layer);
                part.gameObject.layer = transitionLayer;
            }
            transitionFloor.SetPropertyBlock(previous.Colors);
            transitionFloor.enabled = true;
            normalMask = view.cullingMask;
            view.cullingMask &= ~(1 << transitionLayer);
            float scale = Mathf.Min(1, 1920f / Mathf.Max(view.pixelWidth, view.pixelHeight));
            departingFloor = RenderTexture.GetTemporary(Mathf.Max(1, Mathf.RoundToInt(view.pixelWidth * scale)),
                Mathf.Max(1, Mathf.RoundToInt(view.pixelHeight * scale)), 24);
            slideStarted = Time.unscaledTime - progress * SlideSeconds;
            slideDirection = step > 0 ? 1 : -1;
        }

        void EndFloorSlide()
        {
            if (departing == null) return;
            RestoreCamera();
            view.cullingMask = normalMask;
            departing.Root.SetActive(false);
            for (int i = transitionRenderers.Count - 1; i >= 0; i--)
                if (transitionRenderers[i] != null)
                    transitionRenderers[i].gameObject.layer = originalLayers[i];
            originalLayers.Clear();
            transitionRenderers.Clear();
            transitionFloor.enabled = false;
            transitionCamera.targetTexture = null;
            RenderTexture.ReleaseTemporary(departingFloor);
            departingFloor = null;
            departing = null;
        }

        void OnPreCull()
        {
            if (departing == null) return;

            // One camera path in world units. View-space translations keep the
            // wall textures and grid data local to each floor throughout the move.
            float incoming = DestinationHeight;
            float outgoing = incoming - slideDirection * WallView.Height;
            transitionCamera.CopyFrom(view);
            transitionCamera.enabled = false;
            transitionCamera.cullingMask = 1 << transitionLayer;
            transitionCamera.targetTexture = departingFloor;
            transitionCamera.transform.SetPositionAndRotation(
                view.transform.position - Vector3.up * outgoing, view.transform.rotation);
            transitionCamera.Render();
            hasTransitionFrame = true;

            view.worldToCameraMatrix *= Matrix4x4.Translate(Vector3.up * incoming);
            raisedView = true;
        }

        void RestoreCamera()
        {
            if (!raisedView) return;
            view.ResetWorldToCameraMatrix();
            raisedView = false;
        }

        void OnPostRender() => RestoreCamera();

        void DrawDepartingFloor()
        {
            if (departing == null || !hasTransitionFrame || Event.current.type != EventType.Repaint) return;
            floorReveal.SetFloat("_Travel", Travel);
            floorReveal.SetFloat("_Direction", slideDirection);
            Graphics.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), departingFloor, floorReveal);
        }

        public bool ChangeFloor(int step)
        {
            int index = Grid.FloorIndex + step;
            if (step == 0 || index < 0 || index >= levels.Length || menu.GameMenuOpen) return false;
            // A quick reversal retraces the exact same world height.
            float progress = departing == levels[index] ? 1 - SlideTime : 0;
            EndFloorSlide();
            var next = levels[index];
            var carried = dragging ? active : movingWallItem;
            bool brush = floorMode, paint = wallPaintMode, rooms = wallMode;
            if (carried == null && !IsPlacing && !PlacingWallItem && !doorMode && !windowMode)
                Cancel();
            else
            {
                wallView.CancelDoorPreview();
                wallView.Windows?.Hide();
                menu.ClearSelection();
            }
            menu.Dismiss();
            Outline(null);
            orbitPointer = null;
            selected = hovered = None;
            targetShelf = null;
            targetSlot = -1;
            hoveredMount = null;
            blockedPreviewCell = null;
            hasPointer = false;
            if (carried != null)
            {
                attachmentLifted = true;
                Carry(current, next, carried);
            }
            StartFloorSlide(current, step, progress);
            Bind(next);
            next.Wells?.ShowFloorBelow(levels[index - 1].Finish);
            next.Root.SetActive(true);
            Sound?.BindGrid(Grid);
            UpdateWallVisibility();
            if (brush) BeginFloors();
            else if (paint) BeginWallPaint();
            else if (rooms) wallMode = true;
            Refresh();
            Sound?.PlayFloorSlide(step);
            return true;
        }
    }

    internal sealed partial class BuildMenu
    {
        static Rect FloorPanel(BuildMenuLayout bounds)
        {
            float s = bounds.Scale;
            return new Rect(bounds.Width - 100*s, bounds.Height*.43f - 60*s, 88*s, 120*s);
        }

        void DrawFloorPanel()
        {
            var r = FloorPanel(layout);
            Rect Part(float x, float y, float width, float height) =>
                new Rect(r.x+x*S, r.y+y*S, width*S, height*S);
            float radius = skin.Radius*S;
            Box(Part(0,4,88,120), Shade, radius);
            Box(r, skin.Trim, radius);
            Box(Inset(r, 2*S), skin.Tab, radius);

            bool Arrow(bool up, bool enabled)
            {
                var button = Part(4, up ? 4 : 82, 80, 34);
                if (enabled && Hot(button)) Box(button, Color.Lerp(skin.Tab,skin.Trim,.24f), radius);
                var icon = Inset(button, 7*S);
                icon.x = button.center.x - 10*S;
                icon.width = 20*S;
                var matrix = GUI.matrix;
                if (!up) GUIUtility.RotateAroundPivot(180, icon.center);
                skin.Symbol(icon, Icon.Up, enabled ? skin.Head : Color.Lerp(skin.Head,skin.Tab,.68f));
                GUI.matrix = matrix;
                return enabled && Click(button);
            }

            Box(Part(2,39,84,42), skin.Paper);
            for (int i = 0; i < 3; i++)
                Box(Part(10+i*5,64-i*5,5,5+i*5), skin.Ink);
            skin.Text(Part(28,39,54,42), office.FloorLabel, 20*S, skin.Ink, true);
            if (Arrow(true, office.FloorNumber < office.Building.Count)) office.FloorUp();
            if (Arrow(false, office.FloorNumber > 1)) office.FloorDown();
        }
    }
}
