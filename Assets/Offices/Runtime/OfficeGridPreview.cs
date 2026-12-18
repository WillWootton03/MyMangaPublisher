using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MyMangaPublisher.Offices
{
    // Test scene only. A preview never changes the committed grid until the mouse is released.
    [RequireComponent(typeof(Camera))]
    public sealed partial class OfficeGridPreview : MonoBehaviour
    {
        [SerializeField] MeshRenderer floor;
        [SerializeField] GameObject deskModel;
        [SerializeField] GameObject chairModel;
        [SerializeField] GameObject computerModel;
        [SerializeField] GameObject doorModel;
        [SerializeField] GameObject windowModel;
        [SerializeField] Material furnitureMaterial;
        [Tooltip("Hide the preview away from compatible surfaces instead of showing it in red.")]
        [SerializeField] bool hideUnsupportedSurfacePreview;

        // One reusable preview per menu item. Only confirmed placements enter the grid.
        sealed class Furniture
        {
            public readonly FurnitureKind Kind;
            public readonly string AssetId;
            public readonly Vector2Int Size;
            public readonly decimal Price;
            public readonly GameObject Preview;
            public readonly SurfaceType AllowedSurfaces;

            public Furniture(FurnitureKind kind, GameObject model, Vector2Int size, decimal price, GameObject preview, SurfaceType? allowed = null)
            {
                Kind = kind;
                AllowedSurfaces = kind == FurnitureKind.SurfaceItem ? allowed ?? kind.AllowedSurfaces() : kind.AllowedSurfaces();
                AssetId = model.name;
                Size = size;
                Price = price;
                Preview = preview;
                Preview.name = model.name + " (preview)";
                Preview.SetActive(false);
            }
        }

        internal const float ReadoutHeight = .088f;
        static readonly Vector2Int None = new Vector2Int(-1, -1);
        static readonly int ChairFacing = Shader.PropertyToID("_ChairFacing");
        static readonly int Desktop = Shader.PropertyToID("_Desktop");
        static readonly int Hover = Shader.PropertyToID("_Hover");
        static readonly int Selection = Shader.PropertyToID("_Selection");
        static readonly int Blocked = Shader.PropertyToID("_Blocked");
        static readonly int OutlineColor = Shader.PropertyToID("_OfficeOutlineColor");
        static readonly int OutlineOffset = Shader.PropertyToID("_OfficeOutlineOffset");
        static readonly Vector4[] OutlineDirections =
        {
            Vector3.left, Vector3.right, Vector3.up, Vector3.down
        };

        readonly Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
        readonly Dictionary<PlacedItem, GameObject> models = new Dictionary<PlacedItem, GameObject>();
        readonly Dictionary<GameObject, MeshRenderer[]> surfaces = new Dictionary<GameObject, MeshRenderer[]>();
        Material computerScreen;
        MaterialPropertyBlock colors, modelColors;
        Camera view;
        OfficeCamera navigation;
        Vector2? orbitPointer;
        WallView wallView;
        WallTool wallTool;
        bool wallMode, doorMode, windowMode;
        WallFace? movingOpening, selectedOpening;
        Vector2 openingPress;
        bool openingDragged;
        WallMode wallHeight;
        FloorView floorView;
        FloorPicker floorPicker, wallPicker;
        bool wallPaintMode;
        bool floorMode;
        CommandBuffer outline;
        PlacedItem outlined;
        Furniture desk, chair, computer, pending;
        bool IsPlacing => pending != null;
        float maxHeight, grabHeight;
        Vector2Int hovered = None, selected = None, pivot, screenSize;
        FloorPlacement candidate;
        PlacedItem active, hoveredMount;
        WallItem targetShelf;
        bool dragging;
        bool SurfaceToolActive => PlacingWallItem || wallMode || doorMode || windowMode || floorMode || wallPaintMode;
        bool hasPointer, attachmentLifted;
        Vector2Int? blockedPreviewCell;
        bool HoldingAttachment => dragging && active?.AttachedTo != null && !attachmentLifted;
        bool MovingChair => pending == chair && chair != null || dragging && active?.Kind == FurnitureKind.Chair;
        SurfaceType MovingSurfaces => pending?.AllowedSurfaces ?? (dragging ? active?.AllowedSurfaces : null) ?? SurfaceType.None;
        bool MovingAccessory => pending?.Kind == FurnitureKind.SurfaceItem || (dragging && active is SurfaceItem);
        bool MovingSurfaceItem => MovingSurfaces != SurfaceType.None;
        float blockedUntil;
        [Tooltip("Preview the build controls for a decade. This does not change placed models.")]
        [SerializeField] BuildDecade menuDecade = BuildDecade.Eighties;
        public BuildDecade MenuDecade { get => menuDecade; set => menuDecade = value; }
        BuildMenu menu;
        string readout, hint;

        public TileGrid Grid { get; private set; }
        public Vector2Int Selected => selected;
        public bool BuildMenuOpen { get; private set; }
        BuildHistory history;
        Vector3? pausedBrush;

        void Awake()
        {
            view = GetComponent<Camera>();
            outline = new CommandBuffer { name = "Office furniture hover" };
            view.AddCommandBuffer(CameraEvent.AfterForwardOpaque, outline);
            colors = new MaterialPropertyBlock();
            modelColors = new MaterialPropertyBlock();
            Vector3 size = floor.bounds.size;
            Grid = new TileGrid(Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.z));
#if UNITY_EDITOR
            // A scene already open when the window field was added can still have
            // an empty reference. Resolve the same slider once before creating the tools.
            if (windowModel == null)
                windowModel = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(
                    "Assets/GameAssets/Architecture/Windows/1980s/1980s_Window_Classic_Slider.glb");
#endif
            wallView = new WallView(floor, Grid, doorModel, furnitureMaterial, windowModel);
            wallTool = new WallTool(Grid, wallView);
            Grid.ItemChanged += SyncItem;
            Grid.WallsChanged += wallView.Rebuild;
            Grid.WallFinishes.Changed += SyncWallPaint;
            desk = new Furniture(FurnitureKind.Desk, deskModel, new Vector2Int(2, 1), 300m, CreateModel(deskModel));
            if (chairModel != null)
                chair = new Furniture(FurnitureKind.Chair, chairModel, Vector2Int.one, 80m, CreateModel(chairModel));
            else
                Debug.LogWarning("Missing chair model. Reopen OfficeGrid to reload its scene references.", this);
            if (computerModel != null)
                computer = new Furniture(FurnitureKind.Computer, computerModel, Vector2Int.one, 500m, CreateModel(computerModel));
            else
                Debug.LogWarning("Missing computer model. Reopen OfficeGrid to reload its scene references.", this);
            menu = new BuildMenu(this);
            navigation = new OfficeCamera(view, floor.bounds);
            screenSize = new Vector2Int(view.pixelWidth, view.pixelHeight);
        }

        void OnEnable() => Refresh();

        void OnDisable()
        {
            orbitPointer = null;
            wallTool?.Cancel();
            Grid?.Flooring.Cancel();
            Grid?.WallFinishes.Cancel();
            wallView?.Finishes?.Hide();
            movingOpening = null;
            wallView?.Doors?.Hide();
            wallView?.Windows?.Hide();
            Outline(null);
        }

        void OnDestroy()
        {
            if (Grid != null)
            {
                Grid.ItemChanged -= SyncItem;
                Grid.WallsChanged -= wallView.Rebuild;
                Grid.WallFinishes.Changed -= SyncWallPaint;
                if (floorView != null) Grid.Flooring.Changed -= floorView.Paint;
            }
            foreach (var material in decorMaterials.Values) Destroy(material);
            menu?.Dispose();
            wallView?.Dispose();
            floorView?.Dispose();
            if (computerScreen != null) Destroy(computerScreen);
            if (outline == null) return;
            if (view != null) view.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, outline);
            outline.Release();
        }

        // Only rebuild the draw commands when the item changes. The floor still highlights
        // the whole connected group, but only the piece that would be picked up gets a rim.
        void Outline(PlacedItem item)
        {
            if (outlined == item) return;
            outlined = item;
            outline.Clear();
            if (item == null) return;

            var parts = surfaces[models[item]];
            void DrawParts(int pass)
            {
                foreach (var part in parts)
                {
                    int count = part.GetComponent<MeshFilter>().sharedMesh.subMeshCount;
                    for (int i = 0; i < count; i++) outline.DrawRenderer(part, furnitureMaterial, i, pass);
                }
            }
            int maskPass = furnitureMaterial.FindPass("HoverMask");
            int rimPass = furnitureMaterial.FindPass("HoverRim");
            if (maskPass < 0 || rimPass < 0) return;
            DrawParts(maskPass);
            outline.SetGlobalColor(OutlineColor, floor.sharedMaterial.GetColor("_Cursor"));
            foreach (var direction in OutlineDirections)
            {
                outline.SetGlobalVector(OutlineOffset, direction);
                DrawParts(rimPass);
            }
        }

        // History keeps only grid data. Recreate a deleted model from its
        // registered asset and retain the original PlacedItem and ID.
        void SyncItem(PlacedItem item)
        {
            bool decorItem = menu.TryGetDecor(item.AssetId, out var decor);
            if (item.Owner != Grid || (decorItem && models.TryGetValue(item, out var old) && old.name != item.AssetId))
            {
                if (outlined == item) Outline(null);
                if (models.Remove(item, out var removed))
                    DiscardModel(removed);
                if (item.Owner != Grid) return;
            }
            if (!models.ContainsKey(item))
            {
                if (decorItem)
                    models.Add(item, item == active && replacementModel != null
                        ? replacementModel : CreateDecorModel(decor.entry, decor.choice));
                else if (prefabs.TryGetValue(item.AssetId, out var source))
                    models.Add(item, CreateModel(source));
                else return;
            }
            ShowCommitted(item);
        }

        void SyncWallPaint() => wallView.Finishes?.Rebuild(Grid.WallFinishes);

        GameObject CreateModel(GameObject source)
        {
            prefabs[source.name] = source;
            var model = Instantiate(source);
            var parts = model.GetComponentsInChildren<MeshRenderer>(true);
            surfaces.Add(model, parts);
            float height = 0;
            foreach (var surface in parts)
            {
                // The monitor has a separate textured display alongside the vertex-colored case.
                var slots = surface.sharedMaterials;
                for (int i = 0; i < slots.Length; i++)
                {
                    var screen = source == computerModel && slots[i] != null ? slots[i].mainTexture : null;
                    if (screen != null && computerScreen == null)
                    {
                        computerScreen = new Material(furnitureMaterial);
                        computerScreen.SetTexture("_DisplayTex", screen);
                        computerScreen.SetFloat("_UseDisplay", 1f);
                    }
                    slots[i] = screen != null ? computerScreen : furnitureMaterial;
                }
                surface.sharedMaterials = slots;
                float top = surface.bounds.max.y;
                height = Mathf.Max(height, top - model.transform.position.y);
                // A mounted item can sit up to one model height above the floor.
                maxHeight = Mathf.Max(maxHeight, 2 * top);
                if (source != deskModel) continue;
                var b = surface.GetComponent<MeshFilter>().sharedMesh.bounds;
                modelColors.Clear();
                modelColors.SetVector(Desktop, new Vector4(b.extents.x, b.extents.z, b.max.y, 0));
                surface.SetPropertyBlock(modelColors);
            }
            Grid.RegisterHeight(source.name, height);
            return model;
        }

        void FrameFloor()
        {
            orbitPointer = null;
            navigation.FrameFloor();
        }

        void Navigate(Vector2 mouse, bool overBoard)
        {
            if (screenSize.x != view.pixelWidth || screenSize.y != view.pixelHeight)
            {
                screenSize = new Vector2Int(view.pixelWidth, view.pixelHeight);
                orbitPointer = null;
                if (navigation.InOverview) FrameFloor();
                else navigation.StopZoom();
            }

            // Furniture uses a fixed grab height. Floor and wall strokes already
            // keep their start in grid coordinates, so only the endpoint moves.
            if (dragging || movingWallItem != null || movingOpening.HasValue || (BuildMenuOpen && !SurfaceToolActive && Input.GetMouseButtonDown(0)))
            {
                orbitPointer = null;
                navigation.StopZoom();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Home)) { FrameFloor(); return; }
            if (Input.GetMouseButtonDown(2) && overBoard) orbitPointer = mouse;
            if (!Input.GetMouseButton(2)) orbitPointer = null;
            if (orbitPointer.HasValue)
            {
                navigation.Orbit(mouse - orbitPointer.Value);
                orbitPointer = mouse;
            }

            if (overBoard) navigation.Zoom(Input.mouseScrollDelta.y, mouse);
            int Axis(KeyCode minus, KeyCode plus) =>
                (Input.GetKey(plus) ? 1 : 0) - (Input.GetKey(minus) ? 1 : 0);
            var pan = new Vector2(Axis(KeyCode.A, KeyCode.D), Axis(KeyCode.S, KeyCode.W));
            navigation.Move(pan, Axis(KeyCode.E, KeyCode.Q), Mathf.Min(Time.unscaledDeltaTime, .05f));
        }

        // Keep the raw cell even beyond the floor so an invalid preview follows the cursor.
        Vector2Int? ProjectCell(Ray ray, float height = 0)
        {
            var point = ProjectPoint(ray, height);
            return point.HasValue ? Vector2Int.FloorToInt(point.Value) : null;
        }

        Vector2? ProjectPoint(Ray ray, float height = 0)
        {
            Bounds bounds = floor.bounds;
            Plane surface = new Plane(Vector3.up, bounds.max + Vector3.up * height);
            if (!surface.Raycast(ray, out float distance)) return null;
            Vector3 local = ray.GetPoint(distance) - bounds.min;
            return new Vector2(local.x, local.z);
        }

        bool OnFloor(Vector2Int tile) =>
            tile.x >= 0 && tile.y >= 0 && tile.x < Grid.Width && tile.y < Grid.Depth;

        public bool TryPick(Ray ray, out Vector2Int tile)
        {
            var projected = ProjectCell(ray);
            tile = projected ?? None;
            return OnFloor(tile);
        }

        internal void ToggleWallHeight()
        {
            wallHeight = wallHeight switch
            {
                WallMode.All => WallMode.Exterior,
                WallMode.Exterior => WallMode.Down,
                _ => WallMode.All
            };
            UpdateWallVisibility();
        }

        void UpdateWallVisibility()
        {
            var delta = view.transform.position - floor.bounds.center;
            var offset = navigation.Angled ? new Vector2(delta.x, delta.z) : Vector2.zero;
            var visibility = new WallVisibility(wallHeight, offset, Grid.Width, Grid.Depth);
            if (visibility.Matches(wallView.Visibility)) return;
            wallView.SetVisibility(visibility);
            if (Grid.HasWallItems)
                foreach (var pair in models)
                    if (pair.Key is WallItem item && item != movingWallItem)
                    {
                        bool visible = FaceVisible(item.Face);
                        pair.Value.SetActive(visible);
                        SetShelfContentsVisible(item, visible);
                    }
        }

        // These public, parameterless entry points can also be bound to Unity buttons.
        public void ToggleBuildMenu()
        {
            BuildMenuOpen = !BuildMenuOpen;
            menu.Reset();
            navigation.SetBuildMenu(BuildMenuOpen);
            if (BuildMenuOpen) history = Grid.StartBuildHistory();
            Cancel();
            PointAt(null);
        }

        public void UndoBuild() => ReplayBuild(false);
        public void RedoBuild() => ReplayBuild(true);

        void ReplayBuild(bool redo)
        {
            if (!BuildMenuOpen || (redo ? history.RedoCount : history.UndoCount) == 0) return;

            // Stop any uncommitted gesture before changing the grid. Keep the
            // selected brush, but reveal the restored finish under the cursor.
            if (SurfaceToolActive && !PlacingWallItem)
            {
                wallTool.Cancel();
                Grid.Flooring.Cancel();
                Grid.WallFinishes.Cancel();
                wallView.Finishes?.Hide();
                wallView.Doors?.Hide();
                wallView.Windows?.Hide();
                pausedBrush = Input.mousePosition;
            }
            else
            {
                Cancel();
                PointAt(null);
            }
            if (redo) history.Redo();
            else history.Undo();
            Refresh();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.B)) { ToggleBuildMenu(); return; }
            if (Input.GetKeyDown(KeyCode.H)) ToggleWallHeight();
            if (Input.GetKeyDown(KeyCode.V)) ChangeView();
            bool control = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            if (BuildMenuOpen)
            {
                if (control && Input.GetKeyDown(KeyCode.Z)) { UndoBuild(); return; }
                if (control && Input.GetKeyDown(KeyCode.Y)) { RedoBuild(); return; }
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
                {
                    if (menu.Dismiss()) return;
                    if (Input.GetKeyDown(KeyCode.Escape) && !SurfaceToolActive && !IsPlacing && !dragging && movingWallItem == null && !movingOpening.HasValue && !selectedOpening.HasValue && active == null)
                        ToggleBuildMenu();
                    else Cancel();
                    return;
                }
                if (Input.GetKeyDown(KeyCode.LeftArrow)) menu.ChangePage(-1);
                if (Input.GetKeyDown(KeyCode.RightArrow)) menu.ChangePage(1);
                if (Input.GetKeyDown(KeyCode.Alpha1)) menu.Shortcut(BuildTool.Desk);
                if (Input.GetKeyDown(KeyCode.Alpha2)) menu.Shortcut(BuildTool.Chair);
                if (Input.GetKeyDown(KeyCode.Alpha3)) menu.Shortcut(BuildTool.Room);
                if (Input.GetKeyDown(KeyCode.Alpha4)) menu.Shortcut(BuildTool.Floor);
                if (Input.GetKeyDown(KeyCode.Alpha5)) menu.Shortcut(BuildTool.WallPaint);
                if (Input.GetKeyDown(KeyCode.Alpha6)) menu.Shortcut(BuildTool.Computer);
                if (Input.GetKeyDown(KeyCode.Alpha7)) menu.Shortcut(BuildTool.Door);
                if (Input.GetKeyDown(KeyCode.Alpha8)) menu.Shortcut(BuildTool.Window);
            }

            Vector3 mouse = Input.mousePosition;
            bool overMenu = menu.Covers(mouse);
            bool overBoard = !overMenu && view.pixelRect.Contains(mouse);
            // All tools must pick against the updated pose, including during wheel zoom.
            Navigate(mouse, overBoard);
            UpdateWallVisibility();
            if (!BuildMenuOpen) return;
            // A selected item owns Delete even over the menu or a different wall.
            if (Input.GetKeyDown(KeyCode.Delete) && (IsPlacing || dragging || menu.HasSelection))
            {
                DeleteInProgress();
                return;
            }
            if (pausedBrush.HasValue && pausedBrush.Value == mouse && !Input.GetMouseButtonDown(0)) return;
            pausedBrush = null;
            var ray = view.ScreenPointToRay(mouse);
            if (doorMode || windowMode)
            {
                bool erase = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                if (windowMode) PointWindow(ray, overBoard, Input.GetMouseButtonDown(0), erase);
                else PointDoor(ray, overBoard, Input.GetMouseButtonDown(0), erase);
                return;
            }
            if (wallPaintMode)
            {
                PaintWalls(overBoard ? ProjectPoint(ray) : null,
                    overBoard ? ProjectPoint(ray, WallView.Height) : null,
                    Input.GetMouseButtonDown(0), Input.GetMouseButtonUp(0), Input.GetMouseButton(0),
                    control,
                    Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
                return;
            }
            if (floorMode)
            {
                var tileUnderMouse = overBoard ? ProjectCell(ray) : null;
                PaintFloor(tileUnderMouse, Input.GetMouseButtonDown(0), Input.GetMouseButtonUp(0),
                    Input.GetMouseButton(0), Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl),
                    Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
                return;
            }
            if (wallMode)
            {
                var before = (wallTool.Preview, wallTool.Removing, wallTool.Blocked);
                if (wallTool.Drawing && !Input.GetMouseButton(0) && !Input.GetMouseButtonUp(0))
                    wallTool.Cancel();
                if (wallTool.PointAt(overBoard ? ProjectPoint(ray) : null,
                    Input.GetMouseButtonDown(0), Input.GetMouseButtonUp(0),
                    Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) ||
                    !before.Equals((wallTool.Preview, wallTool.Removing, wallTool.Blocked))) Refresh();
                return;
            }
            if (!IsPlacing && !dragging && !movingOpening.HasValue &&
                (PlacingWallItem || Grid.HasWallItems) &&
                PointWallItem(ray, overBoard, mouse, Input.GetMouseButtonDown(0), Input.GetMouseButton(0),
                    Input.GetMouseButtonUp(0), Input.GetKeyDown(KeyCode.Delete))) return;
            if (!IsPlacing && !dragging && (Grid.DoorCount > 0 || Grid.WindowCount > 0) &&
                MoveOpening(ray, overBoard, mouse, Input.GetMouseButtonDown(0), Input.GetMouseButton(0),
                    Input.GetMouseButtonUp(0), Input.GetKeyDown(KeyCode.Delete))) return;
            if (dragging && overMenu) PointAt(null);
            else PointFurniture(ray, overBoard);

            if (Input.GetMouseButtonDown(0))
            {
                if (hovered != None) Press();
                else if (!overMenu && menu.HasSelection) Cancel();
            }
            if (Input.GetKeyDown(KeyCode.R)) Rotate();
            if (dragging && Input.GetMouseButtonUp(0)) Release();
            else if (dragging && !Input.GetMouseButton(0)) Cancel();
            if (blockedUntil > 0 && Time.unscaledTime >= blockedUntil)
            {
                blockedUntil = 0;
                Refresh();
            }
        }

        void PointFurniture(Ray ray, bool overBoard)
        {
            var tile = overBoard || dragging ? ProjectCell(ray) : null;
            PlacedItem mounted = null;
            WallItem shelf = null;
            Vector2Int? previewOnly = null;
            if (tile.HasValue)
            {
                if (!IsPlacing && !dragging)
                {
                    if ((Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)) && Grid.RugAt(tile.Value) != null)
                    {
                        grabHeight = 0;
                        mounted = Grid.RugAt(tile.Value);
                    }
                    else tile = PickFurniture(ray, tile.Value, out mounted);
                }
                else if (MovingSurfaceItem)
                {
                    if (!overBoard) tile = null;
                    else if (HoldingAttachment && HitsModel(ray, active))
                    {
                        tile = pivot;
                        shelf = active.AttachedTo as WallItem;
                    }
                    else if ((MovingSurfaces & SurfaceType.WallShelf) != 0 &&
                        PickShelf(ray, tile.Value, true, out shelf, out _, out var slot))
                        tile = slot;
                    else
                    {
                        // A floor hit can share a tile with a desk. Keep its preview position
                        // separate from the actual drop target so it can never authorize a drop.
                        var floorCell = tile.Value;
                        tile = SurfaceUnderPointer(ray, floorCell, MovingSurfaces);
                        if (!tile.HasValue && !hideUnsupportedSurfacePreview) previewOnly = floorCell;
                    }
                }
                else if (navigation.Angled)
                {
                    if (!IsPlacing) tile = ProjectCell(ray, grabHeight);
                    if (MovingChair && !HoldingAttachment) tile = DeskUnderPointer(ray) ?? tile;
                }
            }
            PointAtTarget(tile, mounted, previewOnly, shelf);
        }

        bool HitsModel(Ray ray, PlacedItem item)
        {
            foreach (var part in surfaces[models[item]])
                if (part.bounds.IntersectRay(ray)) return true;
            return false;
        }

        RectInt RayCells(Ray ray, Vector2Int floorTile)
        {
            var upper = ProjectCell(ray, maxHeight) ?? floorTile;
            var min = Vector2Int.Max(Vector2Int.zero, Vector2Int.Min(floorTile, upper));
            var max = Vector2Int.Min(new Vector2Int(Grid.Width - 1, Grid.Depth - 1), Vector2Int.Max(floorTile, upper));
            return new RectInt(min, Vector2Int.Max(Vector2Int.zero, max - min + Vector2Int.one));
        }

        float SurfaceHeight(PlacedItem host)
        {
            float top = 0;
            var model = models[host];
            foreach (var part in surfaces[model]) top = Mathf.Max(top, part.bounds.max.y - model.transform.position.y);
            return top;
        }

        // A ground hit can be several tiles behind the visible tabletop in angled view.
        // Require the ray to cross the actual top face of a compatible surface.
        Vector2Int? SurfaceUnderPointer(Ray ray, Vector2Int floorTile, SurfaceType allowed)
        {
            Vector2Int? result = null;
            float highest = 0;
            foreach (var tile in RayCells(ray, floorTile).allPositionsWithin)
            {
                var host = Grid.ItemAt(tile);
                if (host == null || (host.Surface & allowed) == 0) continue;
                float height = SurfaceHeight(host);
                if (height <= highest) continue;
                var hit = ProjectPoint(ray, height);
                if (!hit.HasValue || Vector2Int.FloorToInt(hit.Value) != tile) continue;
                var origin = floor.bounds.min;
                float x = origin.x + hit.Value.x, z = origin.z + hit.Value.y;
                foreach (var part in surfaces[models[host]])
                {
                    var bounds = part.bounds;
                    if (bounds.max.y < floor.bounds.max.y + height - .001f ||
                        x < bounds.min.x || x > bounds.max.x || z < bounds.min.z || z > bounds.max.z) continue;
                    highest = height;
                    result = tile;
                    break;
                }
            }
            return result;
        }

        Vector2Int? DeskUnderPointer(Ray ray)
        {
            var tile = ProjectCell(ray);
            return tile.HasValue ? SurfaceUnderPointer(ray, tile.Value, SurfaceType.Desk) : null;
        }

        // A chair back or desktop can project over a neighboring cell. Only look at the
        // cells between the floor hit and the tallest furniture, then keep the grab height.
        Vector2Int PickFurniture(Ray ray, Vector2Int floorTile, out PlacedItem mounted)
        {
            grabHeight = 0;
            float nearest = float.PositiveInfinity;
            var result = floorTile;
            PlacedItem picked = null;

            // A computer and its desk share cells. Test each visible part separately so the
            // exposed desktop is still selectable between the keyboard and monitor.
            void Check(PlacedItem piece, RectInt footprint)
            {
                foreach (var surface in surfaces[models[piece]])
                {
                    if (!surface.bounds.IntersectRay(ray, out float distance) || distance >= nearest) continue;
                    float height = ray.GetPoint(distance).y - floor.bounds.max.y;
                    var hit = ProjectCell(ray, height);
                    if (!hit.HasValue || !footprint.Contains(hit.Value)) continue;
                    nearest = distance;
                    grabHeight = height;
                    result = hit.Value;
                    picked = piece;
                }
            }

            foreach (var cell in RayCells(ray, floorTile).allPositionsWithin)
            {
                var item = Grid.ItemAt(cell);
                if (item == null) continue;
                if (item.PrimaryMount != null) Check(item.PrimaryMount, item.OccupiedArea);
                if (item.SecondaryMount != null) Check(item.SecondaryMount, item.OccupiedArea);
                Check(item, item.OccupiedArea);
            }
            mounted = picked?.IsMounted == true ? picked : null;
            return result;
        }

        internal void ChangeView()
        {
            if (dragging || movingWallItem != null || movingOpening.HasValue) return;
            grabHeight = 0;
            orbitPointer = null;
            navigation.ToggleAngle();
            UpdateWallVisibility();
        }

        void BeginFloors()
        {
            if (floorMode)
            {
                floorPicker.Open = !floorPicker.Open;
                Grid.Flooring.Cancel();
                Refresh();
                return;
            }
            Cancel();
            PointAt(null);
            if (floorView == null)
            {
                var palette = Resources.Load<FloorPalette>("OfficeFloors");
                floorView = new FloorView(Grid, palette, colors);
                Grid.Flooring.Changed += floorView.Paint;
                floorPicker = new FloorPicker(palette);
            }
            floorPicker.Open = true;
            floorMode = true;
            Refresh();
        }

        void PaintFloor(Vector2Int? tile, bool down, bool up, bool held, bool erase, bool wholeRoom)
        {
            var paint = Grid.Flooring;
            var previous = paint.Preview;
            var previousRoom = paint.PreviewRoom;
            var brush = paint.Brush;
            if (paint.Drawing && !held && !up) paint.Cancel();
            var finish = erase ? default : floorPicker.Finish;
            paint.PointAt(tile, finish, down, wholeRoom);
            if (up && paint.Drawing)
            {
                paint.Release();
                if (wholeRoom) paint.PointAt(tile, finish, false, true);
            }
            if (previousRoom != paint.PreviewRoom || !previous.Equals(paint.Preview) || brush.Pattern != paint.Brush.Pattern ||
                brush.Color != paint.Brush.Color || down || up) Refresh();
        }

        void BeginWallPaint()
        {
            if (wallPaintMode)
            {
                wallPicker.Open = !wallPicker.Open;
                Grid.WallFinishes.Cancel();
                wallView.Finishes.Hide();
                Refresh();
                return;
            }
            Cancel();
            PointAt(null);
            if (wallPicker == null)
            {
                var palette = Resources.Load<FloorPalette>("OfficeFloors");
                wallView.EnableFinishes(palette);
                wallPicker = new FloorPicker(palette, true);
            }
            wallPicker.Open = true;
            wallPaintMode = true;
            Refresh();
        }

        void PaintWalls(Vector2? ground, Vector2? top, bool down, bool up, bool held, bool erase, bool wholeRoom)
        {
            var paint = Grid.WallFinishes;
            var finishes = wallView.Finishes;
            if (paint.Drawing && !held && !up)
            {
                paint.Cancel();
                finishes.Hide();
            }
            var brush = erase ? default : wallPicker.Finish;
            bool changed = paint.PointAt(ground, top, brush, down, wholeRoom, wallView.Visibility);
            if (up && paint.Drawing)
            {
                paint.Release();
                paint.PointAt(ground, top, brush, false, wholeRoom, wallView.Visibility);
                changed = true;
            }
            if (!changed) return;
            finishes.Preview(paint);
            Refresh();
        }

        void BeginDoors()
        {
            if (wallView.Doors == null) return;
            Cancel();
            PointAt(null);
            doorMode = true;
            Refresh();
        }

        void BeginWindows()
        {
            if (wallView.Windows == null)
            {
                hint = "Window unavailable   ·   The Classic Slider model could not be loaded";
                Debug.LogError("Window placement requires the 1980s Classic Slider model on OfficeGridPreview.", this);
                return;
            }
            Cancel();
            PointAt(null);
            windowMode = true;
            Refresh();
        }

        void PointWindow(Ray ray, bool overBoard, bool down, bool erase)
        {
            var visibility = wallView.Visibility;
            if (!erase) visibility = visibility.ForOpeningPlacement(perimeterOnly: true);
            var face = OpeningHit(ray, overBoard, out _, visibility);
            bool occupied = face.HasValue && Grid.HasWindow(face.Value.Origin, face.Value.Horizontal);
            bool allowed = erase ? occupied : face.HasValue && Grid.CanPlaceWindow(face.Value);
            if (allowed && down && Grid.TryEditWindow(face.Value, erase))
            {
                Refresh();
                return;
            }

            wallView.Windows.Preview(allowed ? face : null, erase, wallView.Visibility);
            hint = erase ? "Click a window to remove it   ·   Release Shift to place" :
                occupied ? "Use Move to drag this window   ·   Shift-click to remove" :
                allowed ? "Click to install on this perimeter wall   ·   Shift-click to remove" :
                "Choose a free perimeter wall   ·   Shift-click to remove a window   ·   Esc to exit";
        }

        WallFace? OpeningHit(Ray ray, bool overBoard, out bool atEnd, WallVisibility visibility, bool allowNear = true)
        {
            atEnd = false;
            var top = overBoard ? ProjectPoint(ray, WallView.Height) : null;
            var ground = overBoard ? ProjectPoint(ray) : null;
            return top.HasValue && ground.HasValue
                ? Grid.WallFinishes.PickEdge(top.Value, ground.Value, visibility, out atEnd, allowNear)
                : null;
        }

        void PointDoor(Ray ray, bool overBoard, bool down, bool erase)
        {
            var visibility = wallView.Visibility;
            if (!erase) visibility = visibility.ForOpeningPlacement();
            var face = OpeningHit(ray, overBoard, out bool atEnd, visibility);
            bool occupied = face.HasValue && Grid.HasDoor(face.Value.Origin, face.Value.Horizontal);
            bool allowed = erase ? occupied : face.HasValue && Grid.CanPlaceDoor(face.Value);
            if (allowed && down && Grid.TryEditDoor(face.Value, erase, atEnd))
            {
                Refresh();
                return;
            }

            wallView.Doors.Preview(allowed ? face : null, atEnd, erase, wallView.Visibility);
            hint = erase ? "Click a door to remove it   ·   Release Shift to place" :
                occupied ? "Use Move to drag the door or change its hinge   ·   Shift-click to remove" :
                allowed ? "Point at the handle side   ·   Click to install   ·   Shift-click to remove" :
                "Choose a free interior wall   ·   Shift-click to remove a door   ·   Esc to exit";
        }

        bool MoveOpening(Ray ray, bool overBoard, Vector2 mouse, bool down, bool held, bool up, bool delete)
        {
            if (!movingOpening.HasValue)
            {
                if (!down) return false;
                // Only the visible wall is selectable until pickup, so we don't grab
                // an invisible opening when the player clicks furniture behind it.
                var hit = OpeningHit(ray, overBoard, out _, wallView.Visibility, allowNear: false);
                if (!hit.HasValue) return false;
                var face = hit.Value;
                var door = Grid.DoorAt(face);
                if (!door.HasValue && !Grid.HasWindow(face.Origin, face.Horizontal)) return false;
                Cancel();
                PointAt(null);
                movingOpening = door?.Face ?? TileGrid.WindowFace(face.Origin, face.Horizontal);
                openingPress = mouse;
                openingDragged = false;
                hint = door.HasValue ? "Drag to an interior wall or the other half of this door   ·   Delete to remove" :
                    "Drag to another perimeter wall   ·   Delete to remove";
                return true;
            }

            var source = movingOpening.Value;
            bool window = Grid.HasWindow(source.Origin, source.Horizontal);
            if (delete || (!held && !up))
            {
                if (delete)
                {
                    if (window) Grid.TryEditWindow(source, true);
                    else Grid.TryEditDoor(source, true);
                }
                Cancel();
                return true;
            }

            // A click alone never moves an opening or changes a hinge.
            openingDragged |= (mouse - openingPress).sqrMagnitude >= 9;
            var target = OpeningHit(ray, overBoard, out bool atEnd,
                wallView.Visibility.ForOpeningPlacement(perimeterOnly: window));
            if (target.HasValue)
            {
                var face = target.Value;
                if (face.Origin == source.Origin && face.Horizontal == source.Horizontal) target = source;
                else if (window ? !Grid.CanPlaceWindow(face) : !Grid.CanPlaceDoor(face))
                    target = null;
            }

            if (up)
            {
                if (openingDragged && target.HasValue)
                {
                    if (window) Grid.TryMoveWindow(source, target.Value);
                    else Grid.TryMoveDoor(source, target.Value, atEnd);
                }
                Cancel();
                if (!openingDragged)
                {
                    selectedOpening = source;
                    menu.RevealTool(window ? BuildTool.Window : BuildTool.Door);
                    Refresh();
                }
            }
            else if (openingDragged)
            {
                if (window) wallView.Windows.Preview(target, false, wallView.Visibility, source);
                else wallView.Doors.Preview(target, atEnd, false, wallView.Visibility, source);
                hint = !target.HasValue ? "Invalid edge   ·   Release to return" :
                    window ? "Release to place window   ·   Esc to cancel" :
                    "Release to place the handle on this side   ·   Esc to cancel";
            }
            return true;
        }

        void BeginWalls()
        {
            Cancel();
            PointAt(null);
            wallMode = true;
        }

        void BeginPlacement(Furniture item)
        {
            if (item == null) return;
            Cancel();
            pending = item;
            pivot = hovered;
            candidate = new FloorPlacement(pivot, item.Size);
            Refresh();
        }

        void PointAt(Vector2Int? tile) => PointAtTarget(tile, null);

        void PointAtTarget(Vector2Int? tile, PlacedItem mounted, Vector2Int? previewOnly = null, WallItem shelf = null)
        {
            var cell = tile ?? None;
            var next = OnFloor(cell) ? cell : None;
            bool shift = (IsPlacing || dragging) && tile.HasValue && cell != pivot;
            bool surfaceChanged = targetShelf != shelf;
            if (!shift && !surfaceChanged && next == hovered && hasPointer == tile.HasValue &&
                hoveredMount == mounted && blockedPreviewCell == previewOnly) return;

            targetShelf = shelf;
            blockedPreviewCell = previewOnly;

            hoveredMount = mounted;

            hasPointer = tile.HasValue;
            hovered = next;
            if (dragging && active?.AttachedTo != null && (shift || (MovingSurfaceItem && (!hasPointer || surfaceChanged))))
                attachmentLifted = true;
            if (shift)
            {
                candidate = candidate.Shift(cell - pivot);
                pivot = cell;
            }
            Refresh();
        }

        void Press()
        {
            blockedUntil = 0;
            if (!IsPlacing)
            {
                menu.ClearSelection();
                selectedOpening = null;
                selected = hovered;
                active = hoveredMount ?? Grid.ItemAt(selected) ?? Grid.RugAt(selected);
                if (active == null) { Refresh(); return; }
                pivot = selected;
                attachmentLifted = false;
                targetShelf = active.AttachedTo as WallItem;
                // Use the grabbed tile as the pivot. A simple click keeps the attachment connected.
                candidate = active.AttachedTo == null ? active.Placement :
                    new FloorPlacement(selected, Vector2Int.one,
                        active is SurfaceItem accessory ? accessory.RotationOffset : active.Placement.Rotation);
            }
            dragging = true;
            Refresh();
        }

        internal void Rotate()
        {
            if (IsPlacing || dragging)
            {
                if (MovingAccessory) attachmentLifted = true;
                else if (HoldingAttachment || MovingSurfaceItem || MovingChair && Grid.ItemAt(pivot)?.Kind == FurnitureKind.Desk) return;
                candidate = candidate.RotateClockwise(pivot);
            }
            else if (active is SurfaceItem item)
            {
                var next = new FloorPlacement(item.Placement.Area.min, Vector2Int.one, (item.RotationOffset + 90) % 360);
                Grid.TryMove(item, next, item.AttachedTo as WallItem);
            }
            else if (active != null && active is not WallItem && active.AttachedTo == null)
            {
                var rotated = active.Placement.RotateClockwise(selected);
                if (Grid.TryMove(active, rotated)) blockedUntil = 0;
                else blockedUntil = Time.unscaledTime + 1.2f;
            }
            Refresh();
        }

        void Release()
        {
            bool existing = !IsPlacing;
            bool keepAttachment = HoldingAttachment;
            dragging = false;
            if (IsPlacing)
            {
                if (hovered != None && Grid.TryPlace(pending.AssetId, pending.Price, candidate, out active,
                    pending.Kind, targetShelf, pending.AllowedSurfaces))
                {
                    ClearPreview();
                    selected = active.AttachedTo == null ? pivot : active.Placement.Area.position;
                }
            }
            else if (keepAttachment) ShowCommitted(active);
            else if (hovered != None && Grid.TryMove(active, candidate, targetShelf))
                selected = active.AttachedTo == null ? pivot : active.Placement.Area.position;
            else
            {
                blockedUntil = Time.unscaledTime + 1.2f;
                ShowCommitted(active);
            }
            if (existing && active != null) menu.Reveal(active);
            Refresh();
        }

        void ClearPreview()
        {
            targetShelf = null;
            ClearDecor();
            if (pending == null) return;
            pending.Preview.SetActive(false);
            pending = null;
        }

        void Cancel()
        {
            menu?.ClearSelection();
            selectedOpening = null;
            pausedBrush = null;
            if (doorMode || windowMode || movingOpening.HasValue)
            {
                movingOpening = null;
                windowMode = doorMode = false;
                wallView.Doors?.Hide();
                wallView.Windows?.Hide();
            }
            if (wallPaintMode)
            {
                wallPaintMode = false;
                Grid.WallFinishes.Cancel();
                wallView.Finishes.Hide();
            }
            if (floorMode)
            {
                floorMode = false;
                Grid.Flooring.Cancel();
            }
            if (wallMode)
            {
                wallMode = false;
                wallTool.Cancel();
            }
            if (dragging && active != null) ShowCommitted(active);
            ClearPreview();
            dragging = false;
            active = null;
            hoveredMount = null;
            targetShelf = null;
            blockedPreviewCell = null;
            selected = None;
            blockedUntil = 0;
            Refresh();
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused) return;
            orbitPointer = null;
            navigation?.StopZoom();
            if (dragging || movingWallItem != null || movingOpening.HasValue || SurfaceToolActive) Cancel();
            PointAt(null);
        }

        void DeleteInProgress()
        {
            // A new preview owns no tiles. Never delete an item underneath it.
            if (IsPlacing) { Cancel(); return; }
            if (selectedOpening is WallFace face)
            {
                if (Grid.HasWindow(face.Origin, face.Horizontal)) Grid.TryEditWindow(face, true);
                else Grid.TryEditDoor(face, true);
                Cancel();
                return;
            }
            if (active == null || (!dragging && !menu.HasSelection)) return;
            if (!Grid.TryRemove(active)) return;
            active = null;
            Cancel();
        }

        void ShowCommitted(PlacedItem item)
        {
            if (item is WallItem wallItem)
                ShowWallItem(models[item], wallItem.Face, wallItem.Width, false, false, wallItem.Level, wallItem);
            else if (item.IsMounted)
                ShowAttachment(item, item.AttachedTo.Placement, false);
            else if (item.AttachedTo != null)
                ShowSeat(models[item], item.AttachedTo.Placement, false);
            else
            {
                ShowAt(models[item], item.Placement);
                ShowAttachments(item, item.Placement, false);
            }
        }

        void ShowAttachments(PlacedItem host, FloorPlacement pose, bool invalid)
        {
            if (host.ConnectedChair != null) ShowSeat(models[host.ConnectedChair], pose, invalid);
            if (host.PrimaryMount != null) ShowAttachment(host.PrimaryMount, pose, invalid);
            if (host.SecondaryMount != null) ShowAttachment(host.SecondaryMount, pose, invalid);
        }

        void ShowAttachment(PlacedItem item, FloorPlacement pose, bool invalid)
        {
            var host = item.AttachedTo;
            int rotation = item is SurfaceItem prop ? prop.RotationOffset : 0;
            ShowMounted(models[item], host, pose, host.SecondaryMount == item, invalid, rotation);
        }

        void ShowMounted(GameObject model, PlacedItem host, FloorPlacement pose, bool second, bool invalid, int rotation)
        {
            ScaleAccessory(model, host.Surface, rotation);
            var parent = models[host];
            model.SetActive(parent.activeSelf);
            if (host is WallItem)
            {
                // Use the preview transform too, so a loaded shelf moves as one unit.
                var t = parent.transform;
                var along = Mathf.Abs(t.forward.z) > .5f ? Vector3.right : Vector3.forward;
                var point = t.position + along * (second ? .4f : -.4f) + t.forward * .14f;
                point.y += SurfaceHeight(host);
                model.transform.SetPositionAndRotation(point, t.rotation * Quaternion.Euler(0, rotation, 0));
                SetBlocked(model, invalid);
                return;
            }

            var center = pose.Area.center;
            if (host.Kind == FurnitureKind.Desk && second)
                center = DeskLayout.AccessoryCenter(pose);
            if (host.Kind == FurnitureKind.Bookshelf)
            {
                // Follow the actual shelf, including the rear inset and the current rotation.
                var bounds = surfaces[parent][0].bounds;
                center = new Vector2(bounds.center.x - floor.bounds.min.x, bounds.center.z - floor.bounds.min.z);
            }
            var anchor = new FloorPlacement(pose.Area.min, Vector2Int.one, (pose.Rotation + rotation) % 360);
            ShowAt(model, anchor, invalid, center, SurfaceHeight(host));
        }

        void ShowSeat(GameObject model, FloorPlacement deskPose, bool invalid)
        {
            var layout = new DeskLayout(deskPose);
            ShowAt(model, layout.ChairPose, invalid, layout.ChairCenter);
        }

        void ShowAt(GameObject model, FloorPlacement pose, bool invalid = false, Vector2? snapCenter = null, float elevation = 0)
        {
            Vector2 center = snapCenter ?? pose.Area.center;
            Bounds b = floor.bounds;
            var position = new Vector3(b.min.x + center.x, b.max.y + elevation, b.min.z + center.y);
            model.transform.SetPositionAndRotation(position, Quaternion.Euler(0, pose.Rotation, 0));
            SetBlocked(model, invalid);
        }

        void SetBlocked(GameObject model, bool invalid)
        {
            foreach (var surface in surfaces[model])
            {
                surface.GetPropertyBlock(modelColors);
                modelColors.SetFloat(Blocked, invalid ? 1 : 0);
                surface.SetPropertyBlock(modelColors);
            }
        }

        static Vector4 BoundsOf(RectInt area) => new Vector4(area.x, area.y, area.width, area.height);

        void Refresh()
        {
            bool editing = (IsPlacing || dragging) && !HoldingAttachment;
            var plan = editing && hasPointer
                ? Grid.Plan(pending?.Kind ?? active.Kind, candidate, active, targetShelf, pending?.AllowedSurfaces, pending?.AssetId)
                : default;
            bool valid = editing && hovered != None && plan.Valid;
            bool snapping = valid && plan.TargetSurface != null;
            if (editing)
            {
                var model = IsPlacing ? pending.Preview : models[active];
                if (MovingSurfaceItem)
                {
                    if (plan.TargetSurface != null)
                        ShowMounted(model, plan.TargetSurface, plan.TargetSurface.Placement,
                            plan.TargetSurface.UsesSecondSlot(pending?.Kind ?? active.Kind, candidate.Area.min), !valid, MovingAccessory ? candidate.Rotation : 0);
                    else if (!hideUnsupportedSurfacePreview && (blockedPreviewCell.HasValue || hasPointer))
                    {
                        var cell = blockedPreviewCell ?? candidate.Area.position;
                        model.SetActive(true);
                        ScaleAccessory(model, SurfaceType.Desk, candidate.Rotation);
                        ShowAt(model, new FloorPlacement(cell, candidate.Size, candidate.Rotation), invalid: true);
                    }
                    else model.SetActive(false);
                }
                else
                {
                    if (IsPlacing) model.SetActive(hasPointer);
                    if (hasPointer)
                    {
                        if (snapping) ShowSeat(model, plan.TargetDesk.Placement, false);
                        else ShowAt(model, candidate, !valid);
                        if (active != null) ShowAttachments(active, candidate, !valid);
                    }
                }
            }

            var pointedItem = hoveredMount ?? Grid.ItemAt(hovered) ?? Grid.RugAt(hovered);
            Outline(IsPlacing || dragging ? null : pointedItem ?? (menu.HasSelection ? active : null));
            var hoverArea = editing && hasPointer ? plan.Area : hovered == None ? default :
                pointedItem?.GroupArea ?? new RectInt(hovered, Vector2Int.one);
            var selection = editing || selected == None ? default :
                active?.GroupArea ?? new RectInt(selected, Vector2Int.one);
            floorView?.SetBrush(colors, floorMode);
            if (wallMode)
            {
                hoverArea = wallTool.Removing ? default : wallTool.Preview;
                if (wallTool.Removing) selection = wallTool.Preview;
            }
            colors.SetVector(Hover, BoundsOf(floorMode ? Grid.Flooring.Preview : hoverArea));
            colors.SetVector(Selection, BoundsOf(selection));
            colors.SetFloat(Blocked, (editing && !valid) || (wallMode && wallTool.Blocked) ? 1 : 0);
            var pose = snapping ? (MovingSurfaceItem ? plan.TargetSurface.Placement : new DeskLayout(plan.TargetDesk.Placement).ChairPose) :
                editing ? candidate : active?.Placement ?? default;
            bool showFacing = editing ? MovingChair && !snapping :
                active?.Kind == FurnitureKind.Chair && active.AttachedTo == null;
            bool cooler = (pending?.Kind ?? active?.Kind) == FurnitureKind.WaterCooler;
            var facing = Vector4.zero;
            if ((showFacing || cooler) && (!editing || hasPointer))
            {
                // Reuse the chair arrow to mark the tap side during placement and rotation.
                var forward = cooler ? -pose.Forward : pose.Forward;
                facing = new Vector4(pose.Area.center.x, pose.Area.center.y, forward.x, forward.y);
            }
            colors.SetVector(ChairFacing, facing);
            floor.SetPropertyBlock(colors);

            if (SelectedDecor != null)
            {
                readout = $"{SelectedDecor.DisplayName}    /    {SelectedDecor.PlacementAt(DecorChoice)}    /    ${SelectedDecor.price}    /    Assets   ${Grid.AssetCost:0}";
                if (SelectedDecor.tool == BuildTool.Prop)
                {
                    hint = MovingSurfaceItem && plan.TargetSurface != null && !valid ? "Slot occupied   ·   Choose a free spot" :
                        targetShelf != null ? "Click to place on this half of the shelf   ·   R to rotate" :
                        cooler ? CoolerHint(hasPointer && !valid) :
                        MovingSurfaceItem ? "Place on a " + SelectedDecor.placement + "   ·   R to rotate" :
                        hasPointer && !valid ? "Blocked   ·   Keep the whole item on free tiles" :
                        "Click to place   ·   R to rotate   ·   Esc to cancel";
                    return;
                }
                hint = SelectedDecor.IsWallShelf ? "Aim high or midway up the wall   ·   Short items fit below a middle shelf" :
                    PlacingWallItem ? "Click a free wall face   ·   Esc to cancel" :
                    editing && hasPointer && !valid ? "Keep the rug inside one room, clear of other rugs" :
                    "Click to place   ·   R to rotate   ·   Alt-drag to grab a rug under furniture";
                return;
            }
            if (windowMode)
            {
                readout = $"Window    /    ${TileGrid.WindowPrice:0} each    /    Installed   {Grid.WindowCount}    /    Assets   ${Grid.AssetCost:0}";
                hint = "Choose a free perimeter wall   ·   Shift-click to remove a window   ·   Esc to exit";
                return;
            }
            if (doorMode)
            {
                readout = $"Door    /    ${TileGrid.DoorPrice:0} each    /    Installed   {Grid.DoorCount}    /    Assets   ${Grid.AssetCost:0}";
                hint = "Choose a free interior wall   ·   Shift-click to remove a door   ·   Esc to exit";
                return;
            }
            if (wallPaintMode)
            {
                var paint = Grid.WallFinishes;
                int count = paint.Preview.Count;
                string finish = paint.Brush.Pattern == 0 && count > 0 ? "Restore plain wall" :
                    $"{wallPicker.PatternName}    /    {wallPicker.ColorName}";
                string scope = paint.PreviewRoom == null ? "" : "Connected   ";
                readout = count == 0 ? finish : $"{finish}    /    {scope}{count} wall {(count == 1 ? "face" : "faces")}";
                hint = paint.PreviewRoom != null ? "Click to paint connected walls   ·   Ctrl to restore   ·   Esc to exit" :
                    "Drag along a wall   ·   Shift for connected walls   ·   Ctrl to restore   ·   5 toggles menu";
                return;
            }

            if (floorMode)
            {
                var area = Grid.Flooring.Preview;
                var room = Grid.Flooring.PreviewRoom;
                string size = room != null ? $"    /    Room   {room.Tiles.Count} tiles" :
                    area.width > 0 ? $"    /    {area.width} × {area.height}" : "";
                readout = Grid.Flooring.Brush.Pattern == 0 && area.width > 0 ? "Restore plain floor" + size :
                    $"{floorPicker.PatternName}    /    {floorPicker.ColorName}{size}";
                hint = room != null ? "Click to fill this room   ·   Ctrl to restore   ·   Esc to exit" :
                    "Drag to paint   ·   Shift for room   ·   Ctrl to restore   ·   4 toggles menu";
                return;
            }

            string position = hovered == None ? "—" : $"{hovered.x}, {hovered.y}";
            string angle = editing || active != null ? $"   {pose.Rotation}°" : "";
            readout = $"{Grid.Width} × {Grid.Depth}    /    X, Z   {position}    /    Items   {models.Count}    /    Walls   {Grid.WallCount}    /    Doors   {Grid.DoorCount}    /    Windows   {Grid.WindowCount}    /    ${Grid.AssetCost:0}{angle}";
            hint = !BuildMenuOpen ? "B to build   ·   Wheel zoom   ·   WASD pan   ·   Middle drag orbit   ·   Q/E turn   ·   Home reset" :
                blockedUntil > 0 ? "Blocked   ·   Item unchanged" :
                menu.HasSelection ? menu.SelectionHint :
                cooler && editing ? CoolerHint(hasPointer && !valid) :
                MovingSurfaceItem && !hasPointer && dragging ? "Release to return   ·   Delete to remove this item" :
                MovingAccessory && snapping ? "Release to place   ·   R to rotate" :
                MovingSurfaceItem && snapping ? "Release to place on this surface" :
                MovingSurfaceItem && hasPointer && plan.TargetSurface != null ? "Blocked   ·   This slot is already occupied" :
                MovingSurfaceItem && IsPlacing ? "Choose a compatible surface   ·   Esc or Delete to cancel" :
                MovingSurfaceItem ? "Drag to a free surface   ·   Release elsewhere to return   ·   Delete to remove" :
                snapping ? "Release on desk to connect   ·   Reserves 2×2 tiles" :
                plan.TargetDesk?.ConnectedChair != null ? "Blocked   ·   This desk already has a chair" :
                plan.TargetDesk != null ? "Blocked   ·   Clear both tiles in front of the desk" :
                editing && hasPointer && !valid ? "Blocked   ·   Keep the whole item on free tiles" :
                !editing && active?.Kind == FurnitureKind.Computer ? "Drag to another desk   ·   Click to select" :
                !editing && active?.IsMounted == true ? "Drag to another surface   ·   R to rotate   ·   Click to select" :
                !editing && active?.AttachedTo != null ? "Connected   ·   Drag chair to detach   ·   Click to select" :
                active?.ConnectedChair != null || active?.MountedItem != null ? "Move or rotate together   ·   Delete removes all attached items" :
                MovingChair ? "Drop on a desk to connect   ·   Drop on the floor for a single chair" :
                IsPlacing ? "Click to place   ·   R to rotate   ·   Esc or Delete to cancel" :
                dragging ? "Release to drop   ·   R to rotate   ·   Delete to remove" :
                active != null ? "Drag to move   ·   R to rotate   ·   Click to select" :
                "Wheel zoom   ·   WASD pan   ·   Middle drag orbit   ·   Q/E turn   ·   H walls   ·   Home reset";
        }

        static string CoolerHint(bool blocked) => blocked
            ? "Blocked   ·   Keep the tile in front of the taps clear   ·   R to rotate"
            : "Arrow marks tap access   ·   Keep one tile clear   ·   R to rotate";

        internal bool CanUndo => history != null && history.UndoCount > 0;
        internal bool CanRedo => history != null && history.RedoCount > 0;
        internal bool CanRotate => IsPlacing ? MovingAccessory || !MovingSurfaceItem :
            active is SurfaceItem || (active != null && active is not WallItem && active.AttachedTo == null);
        internal string ViewLabel => navigation.Angled ? "V  Top" : "V  Angle";
        internal string WallLabel => wallHeight switch
        {
            WallMode.All => "H  Walls up",
            WallMode.Exterior => "H  Outer",
            _ => "H  Down"
        };
        internal FloorPicker Picker => floorMode ? floorPicker : wallPaintMode ? wallPicker : null;
        internal void BrushChanged() => Refresh();

        internal BuildTool ActiveTool => SelectedDecor != null ? SelectedDecor.tool :
            wallMode ? BuildTool.Room : doorMode ? BuildTool.Door :
            windowMode ? BuildTool.Window : wallPaintMode ? BuildTool.WallPaint : floorMode ? BuildTool.Floor :
            !IsPlacing ? BuildTool.Move : pending == desk ? BuildTool.Desk :
            pending == chair ? BuildTool.Chair : BuildTool.Computer;

        internal decimal? Price(BuildTool tool) => tool switch
        {
            BuildTool.Desk => desk.Price,
            BuildTool.Chair => chair?.Price,
            BuildTool.Computer => computer?.Price,
            BuildTool.Door => TileGrid.DoorPrice,
            BuildTool.Window => TileGrid.WindowPrice,
            _ => null
        };

        internal bool Available(BuildTool tool) => tool switch
        {
            BuildTool.Chair => chair != null,
            BuildTool.Computer => computer != null,
            BuildTool.Door => wallView.Doors != null,
            BuildTool.Window => wallView.Windows != null,
            BuildTool.Preview => false,
            _ => true
        };

        internal void Activate(BuildTool tool)
        {
            if (!BuildMenuOpen || !Available(tool)) return;
            switch (tool)
            {
                case BuildTool.Move: Cancel(); PointAt(null); break;
                case BuildTool.Desk: BeginPlacement(desk); break;
                case BuildTool.Chair: BeginPlacement(chair); break;
                case BuildTool.Computer: BeginPlacement(computer); break;
                case BuildTool.Room: BeginWalls(); break;
                case BuildTool.Door: BeginDoors(); break;
                case BuildTool.Window: BeginWindows(); break;
                case BuildTool.Floor: BeginFloors(); break;
                case BuildTool.WallPaint: BeginWallPaint(); break;
            }
        }

        void OnGUI() => menu?.Draw(menuDecade, readout, wallMode ? wallTool.Hint : hint);
    }
}
