using System.Collections.Generic;
using UnityEngine;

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
            public readonly GameObject Model;
            public readonly Vector2Int Size;
            public readonly decimal Price;
            public readonly GameObject Preview;

            public Furniture(GameObject model, Vector2Int size, decimal price, GameObject preview)
            {
                Model = model;
                Size = size;
                Price = price;
                Preview = preview;
                Preview.name = model.name + " (preview)";
                Preview.SetActive(false);
            }
        }

        static readonly Vector2Int None = new Vector2Int(-1, -1);
        static readonly int ChairFacing = Shader.PropertyToID("_ChairFacing");
        static readonly int Desktop = Shader.PropertyToID("_Desktop");
        static readonly int Hover = Shader.PropertyToID("_Hover");
        static readonly int Selection = Shader.PropertyToID("_Selection");
        static readonly int Blocked = Shader.PropertyToID("_Blocked");

        readonly Dictionary<PlacedItem, GameObject> models = new Dictionary<PlacedItem, GameObject>();
        MaterialPropertyBlock colors, modelColors;
        Camera view;
        Furniture desk, chair, pending;
        bool IsPlacing => pending != null;
        float maxHeight, grabHeight;
        Vector2Int hovered = None, selected = None, pivot, screenSize;
        FloorPlacement candidate;
        PlacedItem active;
        bool angled, dragging;
        bool hasPointer;
        float blockedUntil;
        GUIStyle label;
        string readout, hint;

        public TileGrid Grid { get; private set; }
        public Vector2Int Selected => selected;

        void Awake()
        {
            view = GetComponent<Camera>();
            colors = new MaterialPropertyBlock();
            modelColors = new MaterialPropertyBlock();
            Vector3 size = floor.bounds.size;
            Grid = new TileGrid(Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.z));
            desk = new Furniture(deskModel, new Vector2Int(2, 1), 300m, CreateModel(deskModel));
            if (chairModel != null)
                chair = new Furniture(chairModel, Vector2Int.one, 80m, CreateModel(chairModel));
            else
                Debug.LogWarning("Missing chair model. Reopen OfficeGrid to reload its scene references.", this);
            FrameFloor();
            Refresh();
        }

        GameObject CreateModel(GameObject source)
        {
            var model = Instantiate(source);
            var surface = model.GetComponentInChildren<MeshRenderer>();
            surface.sharedMaterial = furnitureMaterial;
            maxHeight = Mathf.Max(maxHeight, surface.bounds.max.y);
            if (source == deskModel)
            {
                var b = surface.GetComponent<MeshFilter>().sharedMesh.bounds;
                modelColors.Clear();
                modelColors.SetVector(Desktop, new Vector4(b.extents.x, b.extents.z, b.max.y, 0));
                surface.SetPropertyBlock(modelColors);
            }
            return model;
        }

        void FrameFloor()
        {
            screenSize = new Vector2Int(view.pixelWidth, view.pixelHeight);
            Quaternion rotation = angled ? Quaternion.Euler(50, 35, 0) : Quaternion.Euler(90, 0, 0);
            Bounds bounds = floor.bounds;
            transform.SetPositionAndRotation(bounds.center - rotation * Vector3.forward * 42, rotation);
            // Project the box onto the camera axes. Fit the complete board on wide or tall screens.
            Vector3 e = bounds.extents;
            float Radius(Vector3 axis) => Mathf.Abs(axis.x) * e.x + Mathf.Abs(axis.y) * e.y + Mathf.Abs(axis.z) * e.z;
            view.orthographicSize = Mathf.Max(Radius(transform.up), Radius(transform.right) / view.aspect) / 0.82f;
        }

        // Keep the raw cell even beyond the floor so an invalid preview follows the cursor.
        Vector2Int? ProjectCell(Ray ray, float height = 0)
        {
            Bounds bounds = floor.bounds;
            Plane surface = new Plane(Vector3.up, bounds.max + Vector3.up * height);
            if (!surface.Raycast(ray, out float distance)) return null;
            Vector3 local = ray.GetPoint(distance) - bounds.min;
            return Vector2Int.FloorToInt(new Vector2(local.x, local.z));
        }

        bool OnFloor(Vector2Int tile) =>
            tile.x >= 0 && tile.y >= 0 && tile.x < Grid.Width && tile.y < Grid.Depth;

        public bool TryPick(Ray ray, out Vector2Int tile)
        {
            var projected = ProjectCell(ray);
            tile = projected ?? None;
            return OnFloor(tile);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.V)) ChangeView();
            if (screenSize.x != view.pixelWidth || screenSize.y != view.pixelHeight) FrameFloor();

            Vector3 mouse = Input.mousePosition;
            bool overView = mouse.y >= Screen.height * .09f && view.pixelRect.Contains(mouse);
            var ray = view.ScreenPointToRay(mouse);
            var tile = overView || dragging ? ProjectCell(ray) : null;
            if (tile.HasValue && OnFloor(tile.Value) && angled && !IsPlacing)
                tile = dragging ? ProjectCell(ray, grabHeight) : PickFurniture(ray, tile.Value);
            PointAt(tile);

            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) { Cancel(); return; }
            if (Input.GetKeyDown(KeyCode.Alpha1)) BeginPlacement(desk);
            if (Input.GetKeyDown(KeyCode.Alpha2)) BeginPlacement(chair);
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
                if (!hit.HasValue || !item.Placement.Area.Contains(hit.Value)) continue;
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
            angled = !angled;
            FrameFloor();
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
                candidate = active.Placement;
            }
            dragging = true;
            Refresh();
        }

        void Rotate()
        {
            if (IsPlacing || dragging)
                candidate = candidate.RotateClockwise(pivot);
            else if (active != null)
            {
                var rotated = active.Placement.RotateClockwise(selected);
                if (Grid.TryMove(active, rotated))
                {
                    ShowAt(models[active], rotated);
                    blockedUntil = 0;
                }
                else blockedUntil = Time.unscaledTime + 1.2f;
            }
            Refresh();
        }

        void Release()
        {
            dragging = false;
            if (IsPlacing)
            {
                if (hovered != None && Grid.TryPlace(pending.Model.name, pending.Price, candidate, out active))
                {
                    selected = pivot;
                    models.Add(active, CreateModel(pending.Model));
                    ClearPreview();
                    ShowAt(models[active], active.Placement);
                }
            }
            else
            {
                if (hovered != None && Grid.TryMove(active, candidate)) selected = pivot;
                else blockedUntil = Time.unscaledTime + 1.2f;
                ShowAt(models[active], active.Placement);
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
            if (dragging && active != null) ShowAt(models[active], active.Placement);
            ClearPreview();
            dragging = false;
            active = null;
            selected = None;
            blockedUntil = 0;
            Refresh();
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && dragging) Cancel();
        }

        void DeleteInProgress()
        {
            // A new preview owns no tiles. Never delete an item underneath it.
            if (IsPlacing) { Cancel(); return; }
            if (!dragging || active == null || !Grid.TryRemove(active)) return;
            Destroy(models[active]);
            models.Remove(active);
            active = null;
            Cancel();
        }

        void ShowAt(GameObject model, FloorPlacement pose, bool invalid = false)
        {
            Vector2 center = pose.Area.center;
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
            bool editing = IsPlacing || dragging;
            bool valid = editing && hovered != None && Grid.IsFree(candidate.Area, active);
            if (IsPlacing)
            {
                pending.Preview.SetActive(hasPointer);
                if (hasPointer) ShowAt(pending.Preview, candidate, !valid);
            }
            if (dragging && active != null) ShowAt(models[active], candidate, !valid);

            var hoverArea = editing && hasPointer ? candidate.Area : hovered == None ? default :
                Grid.ItemAt(hovered)?.Placement.Area ?? new RectInt(hovered, Vector2Int.one);
            var selection = editing || selected == None ? default :
                active?.Placement.Area ?? new RectInt(selected, Vector2Int.one);
            colors.SetVector(Hover, BoundsOf(hoverArea));
            colors.SetVector(Selection, BoundsOf(selection));
            colors.SetFloat(Blocked, editing && !valid ? 1 : 0);
            var pose = editing ? candidate : active?.Placement ?? default;
            bool showFacing = chair != null && (IsPlacing ? pending == chair : active?.AssetId == chair.Model.name);
            var facing = Vector4.zero;
            if (showFacing && (!editing || hasPointer))
            {
                Vector3 forward = Quaternion.Euler(0, pose.Rotation, 0) * Vector3.forward;
                facing = new Vector4(pose.Area.center.x, pose.Area.center.y, forward.x, forward.z);
            }
            colors.SetVector(ChairFacing, facing);
            floor.SetPropertyBlock(colors);

            string position = hovered == None ? "—" : $"{hovered.x}, {hovered.y}";
            string angle = editing ? $"   {candidate.Rotation}°" : active != null ? $"   {active.Placement.Rotation}°" : "";
            readout = $"{Grid.Width} × {Grid.Depth}    /    X, Z   {position}    /    Items   {models.Count}    /    ${Grid.AssetCost:0}{angle}";
            hint = blockedUntil > 0 ? "Blocked   ·   Item unchanged" :
                editing && hasPointer && !valid ? "Blocked   ·   Keep the whole item on free tiles" :
                IsPlacing ? "Click to place   ·   R to rotate   ·   Esc or Delete to cancel" :
                dragging ? "Release to drop   ·   R to rotate   ·   Delete to remove" :
                active != null ? "Drag to move   ·   R to rotate   ·   Hold and Delete to remove" :
                "Choose a desk or chair   ·   Drag to move";
        }

        void OnGUI()
        {
            if (label == null)
                label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset() };

            int w = Screen.width, h = Screen.height;
            float line = h * .044f;
            label.fontSize = Mathf.Clamp(Mathf.Min(w / 32, h / 38), 9, 19);
            label.normal.textColor = new Color32(243, 242, 223, 255);
            GUI.Label(new Rect(0, 0, w, line), readout, label);
            label.fontSize = Mathf.Clamp(Mathf.Min(w / 30, h / 44), 9, 16);
            label.normal.textColor = new Color32(160, 224, 207, 255);
            GUI.Label(new Rect(0, line, w, line), hint, label);

            float width = Mathf.Min(w * .19f, 146);
            float height = Mathf.Min(h * .065f, 40);
            float y = h * .955f - height / 2;
            label.fontSize = Mathf.Clamp(Mathf.Min(w / 34, h / 41), 9, 16);
            bool Button(int index, string text, bool chosen = false, bool enabled = true)
            {
                var rect = new Rect(w / 2f + (index - 2.5f) * width + 2, y, width - 4, height);
                var color = chosen ? new Color32(133, 224, 195, 255) :
                    enabled && rect.Contains(Event.current.mousePosition) ? new Color32(65, 111, 116, 255) :
                    new Color32(44, 78, 86, 255);
                GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, 5);
                label.normal.textColor = chosen ? new Color32(19, 57, 54, 255) :
                    enabled ? Color.white : new Color32(139, 164, 165, 255);
                GUI.Label(rect, text, label);
                return enabled && GUI.Button(rect, GUIContent.none, GUIStyle.none);
            }
            if (Button(0, "Move", !IsPlacing)) Cancel();
            if (Button(1, "1  Desk  2×1", pending == desk)) BeginPlacement(desk);
            if (Button(2, "2  Chair  1×1", chair != null && pending == chair, chair != null)) BeginPlacement(chair);
            if (Button(3, "R  Rotate", false, active != null || IsPlacing)) Rotate();
            if (Button(4, angled ? "V  Top" : "V  Angle")) ChangeView();
        }
    }
}
