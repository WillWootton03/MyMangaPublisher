using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MyMangaPublisher.Offices
{
    // Door and window models follow the same wall edges, camera cutaways and
    // drag rules. Previews never change the committed openings in the grid.
    internal abstract class OpeningView<T> where T : struct
    {
        protected readonly TileGrid grid;
        readonly Material furniture;
        readonly Dictionary<GameObject, Material> finishes = new();
        public System.Func<string, GameObject> ResolveModel { private get; set; }
        protected readonly MaterialPropertyBlock props = new MaterialPropertyBlock();
        protected static readonly int PreviewTint = Shader.PropertyToID("_OpeningPreview");
        readonly GameObject prefab;
        readonly Transform root;
        internal void ParentTo(Transform parent) => root.SetParent(parent, true);
        readonly Material wall;
        readonly string label;
        readonly Dictionary<WallFace, Instance> placed = new Dictionary<WallFace, Instance>();
        protected Dictionary<WallFace, Instance>.ValueCollection Installed => placed.Values;
        readonly List<WallFace> removed = new List<WallFace>();
        Instance ghost, held;
        T? preview;
        bool removing;
        static readonly int Wall = Shader.PropertyToID("_Wall");
        static readonly int Cursor = Shader.PropertyToID("_Cursor");

        protected sealed class Instance
        {
            public Transform Pivot, Leaf;
            public Quaternion Closed;
            public GameObject Model, Base, Source;
            public bool HiddenByView;
            public readonly List<(Mesh mesh, Transform pose, int slot)> Casters = new();
            public Material Finish;
            public MeshRenderer Marker;
        }

        protected OpeningView(string label, TileGrid grid, Vector3 origin, GameObject prefab,
            Material furniture, Material wall)
        {
            this.label = label;
            this.grid = grid;
            this.prefab = prefab;
            this.wall = wall;
            root = new GameObject(label + "s").transform;
            root.position = origin;
            this.furniture = furniture;
        }

        // Older openings use a palette texture. The newer meshes carry vertex colors.
        Material FinishFor(GameObject source)
        {
            if (finishes.TryGetValue(source, out var material)) return material;
            var texture = source.GetComponentInChildren<MeshRenderer>().sharedMaterial.mainTexture;
            material = new Material(furniture) { name = source.name + " finish" };
            if (texture != null)
            {
                material.SetTexture("_DisplayTex", texture);
                material.SetFloat("_UseDisplay", 2);
            }
            finishes.Add(source, material);
            return material;
        }

        protected GameObject SourceFor(string id) => string.IsNullOrEmpty(id) ? prefab : ResolveModel?.Invoke(id) ?? prefab;

        static void Retire(Instance item)
        {
            if (item == null) return;
            item.Pivot.gameObject.SetActive(false);
            Object.Destroy(item.Pivot.gameObject);
        }

        protected abstract IEnumerable<T> Placements { get; }
        protected abstract WallFace FaceOf(T placement);
        protected abstract bool IsPlaced(WallFace face);
        protected abstract string AssetOf(T placement);
        protected abstract void Configure(Instance item, T placement, bool isPreview);
        protected abstract void Display(Instance item, T placement, float height, bool isPreview, bool erase);

        Instance Create(GameObject source, T placement, bool isPreview)
        {
            var pivot = new GameObject(isPreview ? label + " preview" : label).transform;
            pivot.SetParent(root, false);
            var item = new Instance { Pivot = pivot, Source = source, Finish = FinishFor(source),
                Model = Object.Instantiate(source, pivot, false) };
            props.Clear();
            if (isPreview) props.SetVector(PreviewTint, new Vector4(.11f, .81f, .74f, .32f));
            Configure(item, placement, isPreview);
            if (isPreview) return item;
            // Cache the opaque slots once. Window glass retains its own material.
            foreach (var part in item.Model.GetComponentsInChildren<MeshRenderer>())
            {
                var mesh = part.GetComponent<MeshFilter>().sharedMesh;
                var materials = part.sharedMaterials;
                for (int i = 0; i < mesh.subMeshCount && i < materials.Length; i++)
                    if (materials[i] == item.Finish) item.Casters.Add((mesh, part.transform, i));
            }
            return item;
        }

        // Use the current pose so a swinging leaf also moves its shadow.
        internal void DrawHiddenCasters(CommandBuffer buffer, Material depth)
        {
            foreach (var item in Installed)
            {
                if (item == held || !item.HiddenByView) continue;
                foreach (var part in item.Casters)
                    buffer.DrawMesh(part.mesh, part.pose.localToWorldMatrix, depth, part.slot, 0);
            }
        }

        protected void ShowMarker(Instance item, string name, Vector3 position, Vector3 size,
            bool erase, Color? color = null)
        {
            if (item.Marker == null)
            {
                var cap = new GameObject(name);
                cap.transform.SetParent(item.Pivot, false);
                cap.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
                item.Marker = cap.AddComponent<MeshRenderer>();
                item.Marker.sharedMaterial = wall;
            }
            item.Marker.enabled = true;
            item.Marker.transform.localPosition = position;
            item.Marker.transform.localScale = size;
            props.Clear();
            props.SetFloat(Wall, 2);
            props.SetColor(Cursor, erase ? new Color(.98f, .25f, .18f) : color ?? wall.GetColor(Cursor));
            item.Marker.SetPropertyBlock(props);
        }

        void Show(Instance item, T placement, WallVisibility visibility)
        {
            var face = FaceOf(placement);
            float height = visibility.HeightAt(face.Horizontal, face.Horizontal ? face.Origin.y : face.Origin.x,
                grid.Width, grid.Depth);
            item.Pivot.gameObject.SetActive(height > 0);
            item.HiddenByView = height != WallView.Height;
            // Installed models still need a world pose for sunlight on a hidden side.
            if (height <= 0 && item == ghost) return;
            int yaw = (face.Horizontal ? 0 : 90) + (face.Positive ? 0 : 180);
            item.Pivot.localRotation = Quaternion.Euler(0, yaw, 0);
            item.Pivot.localPosition = new Vector3(face.Origin.x + (face.Horizontal ? .5f : 0), 0,
                face.Origin.y + (face.Horizontal ? 0 : .5f));
            Display(item, placement, height, item == ghost, item == ghost && removing);
        }

        public void Sync(WallVisibility visibility)
        {
            Hide();
            removed.Clear();
            foreach (var pair in placed)
                if (!IsPlaced(pair.Key)) removed.Add(pair.Key);
            foreach (var face in removed)
            {
                Retire(placed[face]);
                placed.Remove(face);
            }
            foreach (var placement in Placements)
            {
                var face = FaceOf(placement);
                var source = SourceFor(AssetOf(placement));
                if (!placed.TryGetValue(face, out var item) || item.Source != source)
                {
                    Retire(item);
                    placed[face] = item = Create(source, placement, false);
                }
                Show(item, placement, visibility);
            }
        }

        public void SetVisibility(WallVisibility visibility)
        {
            Hide();
            foreach (var placement in Placements) Show(placed[FaceOf(placement)], placement, visibility);
        }

        protected void ShowPreview(T? target, bool erase, WallVisibility visibility, WallFace? moving, string assetId)
        {
            if (!target.HasValue) { Hide(); return; }
            var source = SourceFor(assetId);
            if (ghost?.Source == source && removing == erase && System.Nullable.Equals(preview, target)) return;
            if (moving.HasValue && held == null)
            {
                held = placed[moving.Value];
                held.Pivot.gameObject.SetActive(false);
            }
            preview = target;
            removing = erase;
            if (ghost?.Source != source)
            {
                Retire(ghost);
                ghost = Create(source, target.Value, true);
            }
            Show(ghost, target.Value, visibility);
        }

        public void Hide()
        {
            if (held != null)
            {
                held.Pivot.gameObject.SetActive(true);
                held = null;
            }
            preview = null;
            if (ghost?.Pivot != null) ghost.Pivot.gameObject.SetActive(false);
        }

        public virtual void Dispose()
        {
            if (root != null) Object.Destroy(root.gameObject);
            foreach (var material in finishes.Values) Object.Destroy(material);
        }
    }
}
