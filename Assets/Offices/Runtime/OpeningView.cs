using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Door and window models follow the same wall edges, camera cutaways and
    // drag rules. Each tool reuses a single preview without changing the wall.
    internal abstract class OpeningView<T> where T : struct
    {
        protected readonly TileGrid grid;
        protected readonly Material finish;
        protected readonly MaterialPropertyBlock props = new MaterialPropertyBlock();
        protected static readonly int PreviewTint = Shader.PropertyToID("_OpeningPreview");
        readonly GameObject prefab;
        readonly Transform root;
        readonly Material wall;
        readonly string label;
        readonly Dictionary<WallFace, Instance> placed = new Dictionary<WallFace, Instance>();
        readonly List<WallFace> removed = new List<WallFace>();
        Instance ghost, held;
        T? preview;
        bool removing;
        static readonly int Wall = Shader.PropertyToID("_Wall");
        static readonly int Cursor = Shader.PropertyToID("_Cursor");

        protected sealed class Instance
        {
            public Transform Pivot;
            public GameObject Model, Base;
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
            finish = new Material(furniture) { name = label + " finish" };
            finish.SetTexture("_DisplayTex", prefab.GetComponentInChildren<MeshRenderer>().sharedMaterial.mainTexture);
            finish.SetFloat("_UseDisplay", 2);
        }

        protected abstract IEnumerable<T> Placements { get; }
        protected abstract WallFace FaceOf(T placement);
        protected abstract bool IsPlaced(WallFace face);
        protected abstract void Configure(Instance item, bool isPreview);
        protected abstract void Display(Instance item, T placement, float height, bool isPreview, bool erase);

        Instance Create(bool isPreview)
        {
            var pivot = new GameObject(isPreview ? label + " preview" : label).transform;
            pivot.SetParent(root, false);
            var item = new Instance { Pivot = pivot, Model = Object.Instantiate(prefab, pivot, false) };
            props.Clear();
            if (isPreview) props.SetVector(PreviewTint, new Vector4(.11f, .81f, .74f, .32f));
            Configure(item, isPreview);
            return item;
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
            if (height <= 0) return;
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
                var go = placed[face].Pivot.gameObject;
                go.SetActive(false);
                Object.Destroy(go);
                placed.Remove(face);
            }
            foreach (var placement in Placements)
            {
                var face = FaceOf(placement);
                if (!placed.TryGetValue(face, out var item))
                {
                    item = Create(false);
                    placed.Add(face, item);
                }
                Show(item, placement, visibility);
            }
        }

        public void SetVisibility(WallVisibility visibility)
        {
            Hide();
            foreach (var placement in Placements) Show(placed[FaceOf(placement)], placement, visibility);
        }

        protected void ShowPreview(T? target, bool erase, WallVisibility visibility, WallFace? moving)
        {
            if (!target.HasValue) { Hide(); return; }
            if (removing == erase && System.Nullable.Equals(preview, target)) return;
            if (moving.HasValue && held == null)
            {
                held = placed[moving.Value];
                held.Pivot.gameObject.SetActive(false);
            }
            preview = target;
            removing = erase;
            ghost ??= Create(true);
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
            Object.Destroy(finish);
        }
    }
}
