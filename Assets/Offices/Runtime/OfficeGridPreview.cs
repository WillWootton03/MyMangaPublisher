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
        [SerializeField] Material furnitureMaterial;

        const decimal DeskPrice = 300m;
        static readonly Vector2Int DeskSize = new Vector2Int(2, 1);
        static readonly Vector2Int None = new Vector2Int(-1, -1);
        static readonly int Desktop = Shader.PropertyToID("_Desktop");
        static readonly int Hover = Shader.PropertyToID("_Hover");
        static readonly int Selection = Shader.PropertyToID("_Selection");
        static readonly int Blocked = Shader.PropertyToID("_Blocked");

        readonly Dictionary<PlacedItem, GameObject> models = new Dictionary<PlacedItem, GameObject>();
        MaterialPropertyBlock colors, deskColors;
        Camera view;
        GameObject preview;
        Bounds deskBounds;
        Vector2Int hovered = None, selected = None, pivot, screenSize;
        FloorPlacement candidate;
        PlacedItem active;
        bool angled, placing, dragging, grabTop;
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
            deskColors = new MaterialPropertyBlock();
            Vector3 size = floor.bounds.size;
            Grid = new TileGrid(Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.z));
            preview = CreateDesk();
            preview.name = "Placement preview";
            deskBounds = preview.GetComponentInChildren<MeshRenderer>().bounds;
            preview.SetActive(false);
            FrameFloor();
            Refresh();
        }

        GameObject CreateDesk()
        {
            var desk = Instantiate(deskModel);
            var surface = desk.GetComponentInChildren<MeshRenderer>();
            surface.sharedMaterial = furnitureMaterial;
            var bounds = surface.GetComponent<MeshFilter>().sharedMesh.bounds;
            var outline = new MaterialPropertyBlock();
            outline.SetVector(Desktop, new Vector4(bounds.extents.x, bounds.extents.z, bounds.max.y, 0));
            surface.SetPropertyBlock(outline);
            return desk;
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
        Vector2Int? ProjectCell(Ray ray)
        {
            Bounds bounds = floor.bounds;
            Plane surface = new Plane(Vector3.up, bounds.max);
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
            if (tile.HasValue && OnFloor(tile.Value) && angled && !placing && (!dragging || grabTop))
                tile = PickDeskTop(ray, tile.Value);
            PointAt(tile);

            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) { Cancel(); return; }
            if (Input.GetKeyDown(KeyCode.Alpha1)) BeginDesk();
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

        // In the angled view a visible desktop may project onto a different floor cell.
        Vector2Int PickDeskTop(Ray ray, Vector2Int fallback)
        {
            if (!dragging) grabTop = false;
            var plane = new Plane(Vector3.up, floor.bounds.max + Vector3.up * deskBounds.max.y);
            if (!plane.Raycast(ray, out float d)) return fallback;
            var p = ray.GetPoint(d) - floor.bounds.min;
            var tile = Vector2Int.FloorToInt(new Vector2(p.x, p.z));
            if (dragging) return tile;
            var item = Grid.ItemAt(tile);
            if (item == null) return fallback;
            var area = item.Placement.Area;
            var delta = new Vector2(p.x, p.z) - area.center;
            var e = deskBounds.extents;
            if (item.Placement.Rotation % 180 != 0) delta = new Vector2(delta.y, delta.x);
            grabTop = Mathf.Abs(delta.x) <= e.x && Mathf.Abs(delta.y) <= e.z;
            return grabTop ? tile : fallback;
        }

        void ChangeView()
        {
            if (dragging) return;
            angled = !angled;
            FrameFloor();
        }

        void BeginDesk()
        {
            Cancel();
            placing = true;
            pivot = hovered;
            candidate = new FloorPlacement(pivot, DeskSize);
            Refresh();
        }

        void PointAt(Vector2Int? tile)
        {
            var cell = tile ?? None;
            var next = OnFloor(cell) ? cell : None;
            bool shift = (placing || dragging) && tile.HasValue && cell != pivot;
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
            if (!placing)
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
            if (placing || dragging)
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
            if (placing)
            {
                if (hovered != None && Grid.TryPlace(deskModel.name, DeskPrice, candidate, out active))
                {
                    placing = false;
                    selected = pivot;
                    models.Add(active, CreateDesk());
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

        void Cancel()
        {
            if (dragging && active != null) ShowAt(models[active], active.Placement);
            placing = dragging = false;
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
            if (placing) { Cancel(); return; }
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
            surface.GetPropertyBlock(deskColors);
            deskColors.SetFloat(Blocked, invalid ? 1 : 0);
            surface.SetPropertyBlock(deskColors);
        }

        static Vector4 BoundsOf(RectInt area) => new Vector4(area.x, area.y, area.width, area.height);

        void Refresh()
        {
            bool editing = placing || dragging;
            bool valid = editing && hovered != None && Grid.IsFree(candidate.Area, active);
            preview.SetActive(placing && hasPointer);
            if (placing && hasPointer) ShowAt(preview, candidate, !valid);
            if (dragging && active != null) ShowAt(models[active], candidate, !valid);

            var hoverArea = editing && hasPointer ? candidate.Area : hovered == None ? default :
                Grid.ItemAt(hovered)?.Placement.Area ?? new RectInt(hovered, Vector2Int.one);
            var selection = editing || selected == None ? default :
                active?.Placement.Area ?? new RectInt(selected, Vector2Int.one);
            colors.SetVector(Hover, BoundsOf(hoverArea));
            colors.SetVector(Selection, BoundsOf(selection));
            colors.SetFloat(Blocked, editing && !valid ? 1 : 0);
            floor.SetPropertyBlock(colors);

            string position = hovered == None ? "—" : $"{hovered.x}, {hovered.y}";
            string angle = editing ? $"   {candidate.Rotation}°" : active != null ? $"   {active.Placement.Rotation}°" : "";
            readout = $"{Grid.Width} × {Grid.Depth}    /    X, Z   {position}    /    Desks   {models.Count}    /    ${Grid.AssetCost:0}{angle}";
            hint = blockedUntil > 0 ? "Blocked   ·   Desk unchanged" :
                editing && hasPointer && !valid ? "Blocked   ·   Both tiles must be free and inside the grid" :
                placing ? "Click to place   ·   R to rotate   ·   Esc or Delete to cancel" :
                dragging ? "Release to drop   ·   R to rotate   ·   Delete to remove" :
                active != null ? "Drag to move   ·   R to rotate   ·   Hold and Delete to remove" :
                "Select Desk to place   ·   Drag a desk to move";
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

            float width = Mathf.Min(w * .23f, 146);
            float height = Mathf.Min(h * .065f, 40);
            float y = h * .955f - height / 2;
            label.fontSize = Mathf.Clamp(Mathf.Min(w / 34, h / 41), 9, 16);
            bool Button(int index, string text, bool chosen = false, bool enabled = true)
            {
                var rect = new Rect(w / 2f + (index - 2) * width + 2, y, width - 4, height);
                var color = chosen ? new Color32(133, 224, 195, 255) :
                    enabled && rect.Contains(Event.current.mousePosition) ? new Color32(65, 111, 116, 255) :
                    new Color32(44, 78, 86, 255);
                GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, 5);
                label.normal.textColor = chosen ? new Color32(19, 57, 54, 255) :
                    enabled ? Color.white : new Color32(139, 164, 165, 255);
                GUI.Label(rect, text, label);
                return enabled && GUI.Button(rect, GUIContent.none, GUIStyle.none);
            }
            if (Button(0, "Move", !placing)) Cancel();
            if (Button(1, "1   Desk  2×1", placing)) BeginDesk();
            if (Button(2, "R   Rotate", false, active != null || placing)) Rotate();
            if (Button(3, angled ? "V   Top" : "V   Angle")) ChangeView();
        }
    }
}
