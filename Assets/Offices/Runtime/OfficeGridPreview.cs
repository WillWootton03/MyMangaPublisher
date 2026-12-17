using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Interactive test scene only. Selection never reserves a tile.
    [RequireComponent(typeof(Camera))]
    public sealed class OfficeGridPreview : MonoBehaviour
    {
        [SerializeField] MeshRenderer floor;
        static readonly int Hover = Shader.PropertyToID("_Hover");
        static readonly int Selection = Shader.PropertyToID("_Selection");
        static readonly Vector2Int None = new Vector2Int(-1, -1);

        Camera view;
        MaterialPropertyBlock colors;
        Vector2Int hovered = None, selected = None;
        Vector2Int screenSize;
        bool angled;
        GUIStyle label;
        string readout;

        public TileGrid Grid { get; private set; }
        public Vector2Int Selected => selected;

        void Awake()
        {
            view = GetComponent<Camera>();
            colors = new MaterialPropertyBlock();
            Vector3 size = floor.bounds.size;
            Grid = new TileGrid(Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.z));
            FrameFloor();
            Refresh();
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

        public bool TryPick(Ray ray, out Vector2Int tile)
        {
            Bounds bounds = floor.bounds;
            Plane surface = new Plane(Vector3.up, bounds.max);
            if (surface.Raycast(ray, out float distance))
            {
                Vector3 local = ray.GetPoint(distance) - bounds.min;
                return Grid.TryGetTile(new Vector2(local.x, local.z), out tile);
            }
            tile = default;
            return false;
        }

        void Update()
        {
            bool toggle = Input.GetKeyDown(KeyCode.V);
            if (toggle) angled = !angled;
            if (toggle || screenSize.x != view.pixelWidth || screenSize.y != view.pixelHeight)
                FrameFloor();

            Vector3 mouse = Input.mousePosition;
            Vector2Int next = view.pixelRect.Contains(mouse) && TryPick(view.ScreenPointToRay(mouse), out var tile)
                ? tile : None;
            Vector2Int pin = selected;
            if (Input.GetMouseButtonDown(0)) pin = next;
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)) pin = None;
            if (next == hovered && pin == selected && !toggle) return;
            hovered = next;
            selected = pin;
            Refresh();
        }

        void Refresh()
        {
            colors.SetVector(Hover, new Vector4(hovered.x, hovered.y, 0, 0));
            colors.SetVector(Selection, new Vector4(selected.x, selected.y, 0, 0));
            floor.SetPropertyBlock(colors);
            string Position(Vector2Int t) => t == None ? "—" : $"({t.x}, {t.y})";
            readout = $"{Grid.Width} × {Grid.Depth}     /     X, Z   {Position(hovered)}     /     Selected   {Position(selected)}";
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
                label.normal.textColor = new Color32(225, 239, 229, 255);
            }
            int w = Screen.width, h = Screen.height;
            label.fontSize = Mathf.Clamp(Mathf.Min(w / 30, h / 40), 10, 19);
            GUI.Label(new Rect(0, 0, w, h * .087f), readout, label);
            label.fontSize = Mathf.Clamp(Mathf.Min(w / 39, h / 48), 10, 16);
            GUI.Label(new Rect(0, h * .912f, w, h * .088f), "Click   Select       /       Right-click   Clear       /       V   Change view", label);
        }
    }
}
