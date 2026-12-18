using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MyMangaPublisher.Offices
{
    // Test scene only. A preview never changes the committed grid until the mouse is released.
    [RequireComponent(typeof(Camera))]
    public sealed class OfficeGridPreview : MonoBehaviour
    {
        [SerializeField] MeshRenderer floor;
        [SerializeField] GameObject deskModel;
        [SerializeField] GameObject chairModel;
        [SerializeField] Material furnitureMaterial;

        // One reusable preview per menu item. Only confirmed placements enter the grid.
        sealed class Furniture
        {
            public readonly FurnitureKind Kind;
            public readonly GameObject Model;
            public readonly Vector2Int Size;
            public readonly decimal Price;
            public readonly GameObject Preview;

            public Furniture(FurnitureKind kind, GameObject model, Vector2Int size, decimal price, GameObject preview)
            {
                Kind = kind;
                Model = model;
                Size = size;
                Price = price;
                Preview = preview;
                Preview.name = model.name + " (preview)";
                Preview.SetActive(false);
            }
        }

        const float ReadoutHeight = .088f;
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
        MaterialPropertyBlock colors, modelColors;
        Camera view;
        OfficeCamera navigation;
        Vector2? orbitPointer;
        WallView wallView;
        WallTool wallTool;
        bool wallMode;
        WallMode wallHeight;
        FloorView floorView;
        FloorPicker floorPicker, wallPicker;
        bool wallPaintMode;
        bool floorMode;
        CommandBuffer outline;
        PlacedItem outlined;
        Furniture desk, chair, pending;
        bool IsPlacing => pending != null;
        float maxHeight, deskHeight, grabHeight;
        Vector2Int hovered = None, selected = None, pivot, screenSize;
        FloorPlacement candidate;
        PlacedItem active;
        bool dragging;
        bool SurfaceToolActive => wallMode || floorMode || wallPaintMode;
        bool hasPointer, chairLifted;
        bool HoldingSeat => dragging && active?.ConnectedDesk != null && !chairLifted;
        bool MovingChair => pending == chair && chair != null || dragging && active?.Kind == FurnitureKind.Chair;
        float blockedUntil;
        GUIStyle label;
        readonly GUIContent readoutContent = new GUIContent();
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
            wallView = new WallView(floor, Grid);
            wallTool = new WallTool(Grid, wallView);
            Grid.ItemChanged += SyncItem;
            Grid.WallsChanged += wallView.Rebuild;
            Grid.WallFinishes.Changed += SyncWallPaint;
            desk = new Furniture(FurnitureKind.Desk, deskModel, new Vector2Int(2, 1), 300m, CreateModel(deskModel));
            if (chairModel != null)
                chair = new Furniture(FurnitureKind.Chair, chairModel, Vector2Int.one, 80m, CreateModel(chairModel));
            else
                Debug.LogWarning("Missing chair model. Reopen OfficeGrid to reload its scene references.", this);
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
            wallView?.Dispose();
            floorView?.Dispose();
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

            var surface = models[item].GetComponentInChildren<MeshRenderer>();
            int maskPass = furnitureMaterial.FindPass("HoverMask");
            int rimPass = furnitureMaterial.FindPass("HoverRim");
            if (maskPass < 0 || rimPass < 0) return;
            outline.DrawRenderer(surface, furnitureMaterial, 0, maskPass);
            outline.SetGlobalColor(OutlineColor, floor.sharedMaterial.GetColor("_Cursor"));
            foreach (var direction in OutlineDirections)
            {
                outline.SetGlobalVector(OutlineOffset, direction);
                outline.DrawRenderer(surface, furnitureMaterial, 0, rimPass);
            }
        }

        // History keeps only grid data. Recreate a deleted model from its
        // registered asset and retain the original PlacedItem and ID.
        void SyncItem(PlacedItem item)
        {
            if (item.Owner != Grid)
            {
                if (models.Remove(item, out var removed))
                {
                    removed.SetActive(false);
                    Destroy(removed);
                }
                return;
            }
            if (!models.ContainsKey(item))
            {
                if (!prefabs.TryGetValue(item.AssetId, out var source)) return;
                models.Add(item, CreateModel(source));
            }
            ShowCommitted(item);
        }

        void SyncWallPaint() => wallView.Finishes?.Rebuild(Grid.WallFinishes);

        GameObject CreateModel(GameObject source)
        {
            prefabs[source.name] = source;
            var model = Instantiate(source);
            var surface = model.GetComponentInChildren<MeshRenderer>();
            surface.sharedMaterial = furnitureMaterial;
            maxHeight = Mathf.Max(maxHeight, surface.bounds.max.y);
            if (source == deskModel)
            {
                deskHeight = surface.bounds.max.y;
                var b = surface.GetComponent<MeshFilter>().sharedMesh.bounds;
                modelColors.Clear();
                modelColors.SetVector(Desktop, new Vector4(b.extents.x, b.extents.z, b.max.y, 0));
                surface.SetPropertyBlock(modelColors);
            }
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
            if (dragging || (BuildMenuOpen && !SurfaceToolActive && Input.GetMouseButtonDown(0)))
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

        void ToggleWallHeight()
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
            wallView.SetVisibility(new WallVisibility(wallHeight, offset, Grid.Width, Grid.Depth));
        }

        // These public, parameterless entry points can also be bound to Unity buttons.
        public void ToggleBuildMenu()
        {
            BuildMenuOpen = !BuildMenuOpen;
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
            if (SurfaceToolActive)
            {
                wallTool.Cancel();
                Grid.Flooring.Cancel();
                Grid.WallFinishes.Cancel();
                wallView.Finishes?.Hide();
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
                    if (Input.GetKeyDown(KeyCode.Escape) && !SurfaceToolActive && !IsPlacing && !dragging && active == null)
                        ToggleBuildMenu();
                    else Cancel();
                    return;
                }
                if (Input.GetKeyDown(KeyCode.Alpha1)) BeginPlacement(desk);
                if (Input.GetKeyDown(KeyCode.Alpha2)) BeginPlacement(chair);
                if (Input.GetKeyDown(KeyCode.Alpha3)) BeginWalls();
                if (Input.GetKeyDown(KeyCode.Alpha4)) BeginFloors();
                if (Input.GetKeyDown(KeyCode.Alpha5)) BeginWallPaint();
            }

            Vector3 mouse = Input.mousePosition;
            bool overBoard = mouse.y >= Screen.height * .09f && view.pixelRect.Contains(mouse) &&
                ((!BuildMenuOpen && navigation.InOverview) || mouse.y < Screen.height * (1 - ReadoutHeight)) &&
                !(floorMode && floorPicker.Covers(mouse)) && !(wallPaintMode && wallPicker.Covers(mouse));
            // All tools must pick against the updated pose, including during wheel zoom.
            Navigate(mouse, overBoard);
            UpdateWallVisibility();
            if (!BuildMenuOpen) return;
            if (pausedBrush.HasValue && pausedBrush.Value == mouse && !Input.GetMouseButtonDown(0)) return;
            pausedBrush = null;
            var ray = view.ScreenPointToRay(mouse);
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
            var tile = overBoard || dragging ? ProjectCell(ray) : null;
            if (tile.HasValue && OnFloor(tile.Value) && navigation.Angled)
            {
                if (!IsPlacing && !dragging) tile = PickFurniture(ray, tile.Value);
                else
                {
                    if (!IsPlacing) tile = ProjectCell(ray, grabHeight);
                    if (MovingChair && !HoldingSeat) tile = DeskUnderPointer(ray) ?? tile;
                }
            }
            PointAt(tile);

            if (Input.GetMouseButtonDown(0) && hovered != None) Press();
            if (Input.GetKeyDown(KeyCode.R)) Rotate();
            if (dragging && Input.GetMouseButtonUp(0)) Release();
            else if (dragging && !Input.GetMouseButton(0)) Cancel();
            if (Input.GetKeyDown(KeyCode.Delete)) DeleteInProgress();
            if (blockedUntil > 0 && Time.unscaledTime >= blockedUntil)
            {
                blockedUntil = 0;
                Refresh();
            }
        }

        // In angled view the visible desk surface can be above a different floor tile.
        Vector2Int? DeskUnderPointer(Ray ray)
        {
            var cell = ProjectCell(ray, deskHeight);
            var item = cell.HasValue ? Grid.ItemAt(cell.Value) : null;
            if (item?.Kind != FurnitureKind.Desk) return null;
            return models[item].GetComponentInChildren<MeshRenderer>().bounds.IntersectRay(ray) ? cell : null;
        }

        // A chair back or desktop can project over a neighboring cell. Only look at the
        // cells between the floor hit and the tallest furniture, then keep the grab height.
        Vector2Int PickFurniture(Ray ray, Vector2Int floorTile)
        {
            grabHeight = 0;
            var upper = ProjectCell(ray, maxHeight) ?? floorTile;
            var min = Vector2Int.Min(floorTile, upper);
            var max = Vector2Int.Max(floorTile, upper);
            float nearest = float.PositiveInfinity;
            var result = floorTile;
            for (int z = min.y; z <= max.y; z++)
            for (int x = min.x; x <= max.x; x++)
            {
                var item = Grid.ItemAt(new Vector2Int(x, z));
                if (item == null) continue;
                var bounds = models[item].GetComponentInChildren<MeshRenderer>().bounds;
                if (!bounds.IntersectRay(ray, out float distance) || distance >= nearest) continue;

                var point = ray.GetPoint(distance);
                var height = point.y - floor.bounds.max.y;
                var hit = ProjectCell(ray, height);
                if (!hit.HasValue || !item.OccupiedArea.Contains(hit.Value)) continue;
                nearest = distance;
                grabHeight = height;
                result = hit.Value;
            }
            return result;
        }

        void ChangeView()
        {
            if (dragging) return;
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
            floorMode = true;
            floorPicker.Open = true;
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
                Grid.WallFinishes.Cancel();
                wallView.Finishes.Hide();
                wallPicker.Open = !wallPicker.Open;
            }
            else
            {
                Cancel();
                PointAt(null);
                if (wallPicker == null)
                {
                    var palette = Resources.Load<FloorPalette>("OfficeFloors");
                    wallView.EnableFinishes(palette);
                    wallPicker = new FloorPicker(palette, true);
                }
                wallPaintMode = true;
                wallPicker.Open = true;
            }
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

        void PointAt(Vector2Int? tile)
        {
            var cell = tile ?? None;
            var next = OnFloor(cell) ? cell : None;
            bool shift = (IsPlacing || dragging) && tile.HasValue && cell != pivot;
            if (!shift && next == hovered && hasPointer == tile.HasValue) return;

            hasPointer = tile.HasValue;
            hovered = next;
            if (shift)
            {
                if (dragging && active?.ConnectedDesk != null) chairLifted = true;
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
                selected = hovered;
                active = Grid.ItemAt(selected);
                if (active == null) { Refresh(); return; }
                pivot = selected;
                chairLifted = false;
                // Either reserved tile can pick up the chair. A simple click keeps it connected.
                candidate = active.ConnectedDesk == null ? active.Placement :
                    new FloorPlacement(selected, Vector2Int.one, active.Placement.Rotation);
            }
            dragging = true;
            Refresh();
        }

        void Rotate()
        {
            if (IsPlacing || dragging)
            {
                if (HoldingSeat || MovingChair && Grid.ItemAt(pivot)?.Kind == FurnitureKind.Desk) return;
                candidate = candidate.RotateClockwise(pivot);
            }
            else if (active != null && active.ConnectedDesk == null)
            {
                var rotated = active.Placement.RotateClockwise(selected);
                if (Grid.TryMove(active, rotated)) blockedUntil = 0;
                else blockedUntil = Time.unscaledTime + 1.2f;
            }
            Refresh();
        }

        void Release()
        {
            bool keepSeat = HoldingSeat;
            dragging = false;
            if (IsPlacing)
            {
                if (hovered != None && Grid.TryPlace(pending.Model.name, pending.Price, candidate, out active, pending.Kind))
                {
                    ClearPreview();
                    selected = active.ConnectedDesk == null ? pivot : active.Placement.Area.position;
                }
            }
            else if (keepSeat) ShowCommitted(active);
            else if (hovered != None && Grid.TryMove(active, candidate))
                selected = active.ConnectedDesk == null ? pivot : active.Placement.Area.position;
            else
            {
                blockedUntil = Time.unscaledTime + 1.2f;
                ShowCommitted(active);
            }
            Refresh();
        }

        void ClearPreview()
        {
            if (pending == null) return;
            pending.Preview.SetActive(false);
            pending = null;
        }

        void Cancel()
        {
            pausedBrush = null;
            if (wallPaintMode)
            {
                wallPaintMode = false;
                Grid.WallFinishes.Cancel();
                wallView.Finishes.Hide();
                wallPicker.Open = false;
            }
            if (floorMode)
            {
                floorMode = false;
                Grid.Flooring.Cancel();
                floorPicker.Open = false;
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
            selected = None;
            blockedUntil = 0;
            Refresh();
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused) return;
            orbitPointer = null;
            navigation?.StopZoom();
            if (dragging || SurfaceToolActive) Cancel();
            PointAt(null);
        }

        void DeleteInProgress()
        {
            // A new preview owns no tiles. Never delete an item underneath it.
            if (IsPlacing) { Cancel(); return; }
            if (!dragging || active == null) return;
            if (!Grid.TryRemove(active)) return;
            active = null;
            Cancel();
        }

        void ShowCommitted(PlacedItem item)
        {
            if (item.ConnectedDesk != null)
                ShowSeat(models[item], item.ConnectedDesk.Placement, false);
            else
            {
                ShowAt(models[item], item.Placement);
                if (item.ConnectedChair != null) ShowSeat(models[item.ConnectedChair], item.Placement, false);
            }
        }

        void ShowSeat(GameObject model, FloorPlacement deskPose, bool invalid)
        {
            var layout = new DeskLayout(deskPose);
            ShowAt(model, layout.ChairPose, invalid, layout.ChairCenter);
        }

        void ShowAt(GameObject model, FloorPlacement pose, bool invalid = false, Vector2? snapCenter = null)
        {
            Vector2 center = snapCenter ?? pose.Area.center;
            Bounds b = floor.bounds;
            var position = new Vector3(b.min.x + center.x, b.max.y, b.min.z + center.y);
            model.transform.SetPositionAndRotation(position, Quaternion.Euler(0, pose.Rotation, 0));
            var surface = model.GetComponentInChildren<MeshRenderer>();
            surface.GetPropertyBlock(modelColors);
            modelColors.SetFloat(Blocked, invalid ? 1 : 0);
            surface.SetPropertyBlock(modelColors);
        }

        static Vector4 BoundsOf(RectInt area) => new Vector4(area.x, area.y, area.width, area.height);

        void Refresh()
        {
            bool editing = (IsPlacing || dragging) && !HoldingSeat;
            var plan = editing ? Grid.Plan(pending?.Kind ?? active.Kind, candidate, active) : default;
            bool valid = editing && hovered != None && plan.Valid;
            bool snapping = valid && plan.TargetDesk != null;
            if (IsPlacing) pending.Preview.SetActive(hasPointer);
            if (editing && hasPointer)
            {
                var model = IsPlacing ? pending.Preview : models[active];
                if (snapping) ShowSeat(model, plan.TargetDesk.Placement, false);
                else ShowAt(model, candidate, !valid);
                if (active?.ConnectedChair != null) ShowSeat(models[active.ConnectedChair], candidate, !valid);
            }

            var pointedItem = Grid.ItemAt(hovered);
            Outline(IsPlacing || dragging ? null : pointedItem);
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
            var pose = snapping ? new DeskLayout(plan.TargetDesk.Placement).ChairPose :
                editing ? candidate : active?.Placement ?? default;
            bool showFacing = editing ? MovingChair && !snapping :
                active?.Kind == FurnitureKind.Chair && active.ConnectedDesk == null;
            var facing = Vector4.zero;
            if (showFacing && (!editing || hasPointer))
            {
                Vector3 forward = Quaternion.Euler(0, pose.Rotation, 0) * Vector3.forward;
                facing = new Vector4(pose.Area.center.x, pose.Area.center.y, forward.x, forward.z);
            }
            colors.SetVector(ChairFacing, facing);
            floor.SetPropertyBlock(colors);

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
            readout = $"{Grid.Width} × {Grid.Depth}    /    X, Z   {position}    /    Items   {models.Count}    /    Walls   {Grid.WallCount}    /    ${Grid.AssetCost:0}{angle}";
            hint = !BuildMenuOpen ? "B to build   ·   Wheel zoom   ·   WASD pan   ·   Middle drag orbit   ·   Q/E turn   ·   Home reset" :
                blockedUntil > 0 ? "Blocked   ·   Item unchanged" :
                snapping ? "Release on desk to connect   ·   Reserves 2×2 tiles" :
                plan.TargetDesk?.ConnectedChair != null ? "Blocked   ·   This desk already has a chair" :
                plan.TargetDesk != null ? "Blocked   ·   Clear both tiles in front of the desk" :
                editing && hasPointer && !valid ? "Blocked   ·   Keep the whole item on free tiles" :
                !editing && active?.ConnectedDesk != null ? "Connected   ·   Drag chair to detach   ·   Hold and Delete to remove" :
                active?.ConnectedChair != null ? "Connected   ·   Move or rotate the desk and chair together" :
                MovingChair ? "Drop on a desk to connect   ·   Drop on the floor for a single chair" :
                IsPlacing ? "Click to place   ·   R to rotate   ·   Esc or Delete to cancel" :
                dragging ? "Release to drop   ·   R to rotate   ·   Delete to remove" :
                active != null ? "Drag to move   ·   R to rotate   ·   Hold and Delete to remove" :
                "Wheel zoom   ·   WASD pan   ·   Middle drag orbit   ·   Q/E turn   ·   H walls   ·   Home reset";
        }

        internal static float ButtonWidth => Mathf.Min(Screen.width * .11f, 140);
        internal static float ButtonTop => Screen.height * .955f - Mathf.Min(Screen.height * .065f, 40) / 2;

        void OnGUI()
        {
            if (label == null)
                label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset() };

            int w = Screen.width, h = Screen.height;
            float line = h * ReadoutHeight * .5f;
            if (BuildMenuOpen || !navigation.InOverview)
                GUI.DrawTexture(new Rect(0, 0, w, line * 2), Texture2D.whiteTexture,
                    ScaleMode.StretchToFill, true, 0, new Color32(20, 46, 53, 225), 0, 0);
            float width = ButtonWidth;
            float height = Mathf.Min(h * .065f, 40);
            float y = ButtonTop;
            int buttonFont = Mathf.Clamp(Mathf.Min(w / 39, h / 41), 9, 16);
            bool DrawButton(Rect rect, string text, bool chosen = false, bool enabled = true)
            {
                label.fontSize = buttonFont;
                var color = chosen ? new Color32(133, 224, 195, 255) :
                    enabled && rect.Contains(Event.current.mousePosition) ? new Color32(65, 111, 116, 255) :
                    new Color32(44, 78, 86, 255);
                GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, 5);
                label.normal.textColor = chosen ? new Color32(19, 57, 54, 255) :
                    enabled ? Color.white : new Color32(139, 164, 165, 255);
                GUI.Label(rect, text, label);
                return enabled && GUI.Button(rect, GUIContent.none, GUIStyle.none);
            }
            bool Button(int index, string text, bool chosen = false, bool enabled = true) =>
                DrawButton(new Rect(w / 2f + (index - 4.5f) * width + 2, y, width - 4, height), text, chosen, enabled);

            float margin = BuildMenuOpen ? width * 2 + 8 : 0;
            void Readout(float top, string text, int size, Color color)
            {
                float space = w - 2 * margin;
                label.normal.textColor = color;
                label.fontSize = size;
                readoutContent.text = text;
                float needed = label.CalcSize(readoutContent).x;
                if (needed > space) label.fontSize = Mathf.Max(8, Mathf.FloorToInt(size * space / needed));
                GUI.Label(new Rect(margin, top, space, line), readoutContent, label);
            }
            Readout(0, readout, Mathf.Clamp(Mathf.Min(w / 32, h / 38), 9, 19), new Color32(243, 242, 223, 255));
            Readout(line, wallMode ? wallTool.Hint : hint, Mathf.Clamp(Mathf.Min(w / 30, h / 44), 9, 16),
                new Color32(160, 224, 207, 255));

            string heightLabel = wallHeight switch
            {
                WallMode.All => "H  Walls up",
                WallMode.Exterior => "H  Outer",
                _ => "H  Down"
            };
            string angleLabel = navigation.Angled ? "V  Top" : "V  Angle";
            if (!BuildMenuOpen)
            {
                if (Button(3, angleLabel)) ChangeView();
                if (Button(4, "B  Build", true)) ToggleBuildMenu();
                if (Button(5, heightLabel)) ToggleWallHeight();
                return;
            }

            float topY = line - height * .5f;
            if (DrawButton(new Rect(6, topY, width - 4, height), "B  Close", true))
            {
                ToggleBuildMenu();
                return;
            }
            if (DrawButton(new Rect(w - 2 * width - 2, topY, width - 4, height), "Undo  Ctrl Z",
                enabled: history.UndoCount > 0)) UndoBuild();
            if (DrawButton(new Rect(w - width - 2, topY, width - 4, height), "Redo  Ctrl Y",
                enabled: history.RedoCount > 0)) RedoBuild();
            if (Button(0, "Move", !IsPlacing && !SurfaceToolActive)) Cancel();
            if (Button(1, "1  Desk  2×1", pending == desk)) BeginPlacement(desk);
            if (Button(2, "2  Chair  1×1", chair != null && pending == chair, chair != null)) BeginPlacement(chair);
            if (Button(3, "3  Rooms", wallMode)) BeginWalls();
            if (Button(4, "4  Floors", floorMode)) BeginFloors();
            if (Button(5, "5  Wall paint", wallPaintMode)) BeginWallPaint();
            if (Button(6, "R  Rotate", false, IsPlacing || active != null && active.ConnectedDesk == null)) Rotate();
            if (Button(7, angleLabel)) ChangeView();
            if (Button(8, heightLabel)) ToggleWallHeight();
            var picker = floorMode ? floorPicker : wallPaintMode ? wallPicker : null;
            if (picker != null && picker.Open)
            {
                var before = picker.Finish;
                picker.Draw();
                if (picker.Finish.Pattern != before.Pattern || picker.Finish.Color != before.Color) Refresh();
            }
        }
    }
}
