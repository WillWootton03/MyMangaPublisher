using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Wall meshes stay batched. The door tool reuses one preview and only creates
    // or destroys committed models when the set of openings changes.
    internal sealed class DoorView
    {
        readonly TileGrid grid;
        readonly GameObject prefab;
        readonly Transform root;
        readonly Material finish, wall;
        readonly Mesh lowered;
        readonly MaterialPropertyBlock props = new MaterialPropertyBlock();
        readonly Dictionary<WallFace, Instance> placed = new Dictionary<WallFace, Instance>();
        readonly List<WallFace> removed = new List<WallFace>();
        readonly Instance ghost;
        WallFace? preview;
        bool removing, previewEnd;
        Instance held;
        static readonly int Wall = Shader.PropertyToID("_Wall");
        static readonly int Cursor = Shader.PropertyToID("_Cursor");
        static readonly int Ghost = Shader.PropertyToID("_DoorPreview");

        sealed class Instance
        {
            public Transform Pivot;
            public GameObject Model, Base;
            public MeshRenderer Marker;
        }

        public DoorView(TileGrid grid, Vector3 origin, GameObject prefab, Material furniture, Material wall)
        {
            this.grid = grid;
            this.prefab = prefab;
            this.wall = wall;
            root = new GameObject("Doors").transform;
            root.position = origin;
            var texture = prefab.GetComponentInChildren<MeshRenderer>().sharedMaterial.mainTexture;
            finish = new Material(furniture) { name = "Fanlight finish" };
            finish.SetTexture("_DisplayTex", texture);
            finish.SetFloat("_UseDisplay", 2);
            lowered = BuildDoorBase(prefab);
            ghost = Create(true);
            Hide();
        }

        // Both parts of the Fanlight use straight extrusions with flat palette UVs
        // at the cut. Trim the vertical sides and reuse the bottom faces as a lid.
        // All installed doors share this mesh when their walls are lowered.
        static Mesh BuildDoorBase(GameObject source)
        {
            var points = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();
            const float height = WallVisibility.Lowered;
            foreach (var part in source.GetComponentsInChildren<MeshFilter>())
            {
                var mesh = part.sharedMesh;
                var local = source.transform.worldToLocalMatrix * part.transform.localToWorldMatrix;
                var vertices = mesh.vertices;
                var coords = mesh.uv;
                var indices = mesh.triangles;
                for (int j = 0; j < vertices.Length; j++) vertices[j] = local.MultiplyPoint3x4(vertices[j]);

                void Add(int index, bool cap = false)
                {
                    var v = vertices[index];
                    if (cap || v.y > height) v.y = height;
                    triangles.Add(points.Count);
                    points.Add(v);
                    uv.Add(coords[index]);
                }

                for (int i = 0; i < indices.Length; i += 3)
                {
                    int a = indices[i], b = indices[i + 1], c = indices[i + 2];
                    var first = vertices[a];
                    if (first.y >= height && vertices[b].y >= height && vertices[c].y >= height) continue;
                    Add(a); Add(b); Add(c);
                    if (Vector3.Cross(vertices[b] - first, vertices[c] - first).y < 0)
                    {
                        Add(a, true); Add(c, true); Add(b, true);
                    }
                }
            }
            var result = new Mesh { name = "Fanlight base" };
            result.SetVertices(points);
            result.SetUVs(0, uv);
            result.SetTriangles(triangles, 0);
            result.RecalculateNormals();
            return result;
        }

        Instance Create(bool isPreview)
        {
            var pivot = new GameObject(isPreview ? "Door preview" : "Door").transform;
            pivot.SetParent(root, false);
            var model = Object.Instantiate(prefab, pivot, false);
            // Center the existing 1.06-wide fanlight frame on a single edge.
            // Leave the handle and trim proud of both wall faces.
            model.transform.localScale = new Vector3(.92f, 1, 1.25f);
            model.transform.localPosition = new Vector3(0, 0, -.1f);
            props.Clear();
            props.SetFloat(Ghost, isPreview ? 1 : 0);
            foreach (var part in model.GetComponentsInChildren<MeshRenderer>())
            {
                part.sharedMaterial = finish;
                part.SetPropertyBlock(props);
            }

            var door = new Instance { Pivot = pivot, Model = model };
            if (!isPreview)
            {
                var section = new GameObject("Door base");
                section.transform.SetParent(pivot, false);
                section.transform.localPosition = model.transform.localPosition;
                section.transform.localScale = model.transform.localScale;
                section.AddComponent<MeshFilter>().sharedMesh = lowered;
                var bottom = section.AddComponent<MeshRenderer>();
                bottom.sharedMaterial = finish;
                bottom.SetPropertyBlock(props);
                door.Base = section;
                return door;
            }

            // A temporary hint shows which end receives the handle from overhead.
            var cap = new GameObject("Handle preview");
            cap.transform.SetParent(pivot, false);
            cap.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            var marker = cap.AddComponent<MeshRenderer>();
            marker.sharedMaterial = wall;
            door.Marker = marker;
            return door;
        }

        void Show(Instance door, DoorPlacement placement, WallVisibility visibility)
        {
            var face = placement.Face;
            float height = visibility.HeightAt(face.Horizontal, face.Horizontal ? face.Origin.y : face.Origin.x,
                grid.Width, grid.Depth);
            door.Pivot.gameObject.SetActive(height > 0);
            if (height <= 0) return;
            int yaw = (face.Horizontal ? 0 : 90) + (face.Positive ? 0 : 180);
            door.Pivot.localRotation = Quaternion.Euler(0, yaw, 0);
            door.Pivot.localPosition = new Vector3(face.Origin.x + (face.Horizontal ? .5f : 0), 0,
                face.Origin.y + (face.Horizontal ? 0 : .5f));

            // The imported handle is on local -X. Mirror the whole assembly so
            // the leaf pivot (the hinge) moves to the opposite jamb too.
            bool nativeEnd = face.Horizontal != face.Positive;
            door.Pivot.localScale = new Vector3(placement.HandleAtEnd == nativeEnd ? 1 : -1, 1, 1);
            if (door != ghost)
            {
                bool raised = height == WallView.Height;
                door.Model.SetActive(raised);
                door.Base.SetActive(!raised);
                return;
            }

            // Always preview the whole frame, including while dragging a door.
            // With no raised wall behind it, keep the handle hint on the frame.
            door.Model.SetActive(!removing);
            if (!removing && height < WallView.Height) height = WallView.DoorTop * WallView.Height;
            var cap = door.Marker.transform;
            cap.localPosition = new Vector3(removing ? 0 : -.27f, height + .018f, 0);
            cap.localScale = new Vector3(removing ? .84f : .25f, .025f, .22f);
            props.Clear();
            props.SetFloat(Wall, 2);
            props.SetColor(Cursor, removing ? new Color(.98f, .25f, .18f) : wall.GetColor(Cursor));
            door.Marker.SetPropertyBlock(props);
        }

        public void Sync(WallVisibility visibility)
        {
            Hide();
            removed.Clear();
            foreach (var pair in placed)
                if (!grid.HasDoor(pair.Key.Origin, pair.Key.Horizontal))
                    removed.Add(pair.Key);
            foreach (var face in removed)
            {
                var go = placed[face].Pivot.gameObject;
                go.SetActive(false);
                Object.Destroy(go);
                placed.Remove(face);
            }
            foreach (var placement in grid.Doors)
            {
                var face = placement.Face;
                if (!placed.TryGetValue(face, out var door))
                {
                    door = Create(false);
                    placed.Add(face, door);
                }
                Show(door, placement, visibility);
            }
        }

        public void SetVisibility(WallVisibility visibility)
        {
            Hide();
            foreach (var placement in grid.Doors) Show(placed[placement.Face], placement, visibility);
        }

        public void Preview(WallFace? face, bool handleAtEnd, bool erase, WallVisibility visibility,
            WallFace? moving = null)
        {
            if (!face.HasValue) { Hide(); return; }
            if (System.Nullable.Equals(face, preview) && removing == erase && previewEnd == handleAtEnd) return;
            if (moving.HasValue && held == null)
            {
                held = placed[moving.Value];
                held.Pivot.gameObject.SetActive(false);
            }
            preview = face;
            previewEnd = handleAtEnd;
            removing = erase;
            Show(ghost, new DoorPlacement(face.Value, handleAtEnd), visibility);
        }

        public void Hide()
        {
            if (held != null)
            {
                held.Pivot.gameObject.SetActive(true);
                held = null;
            }
            preview = null;
            if (ghost.Pivot != null) ghost.Pivot.gameObject.SetActive(false);
        }

        public void Dispose()
        {
            if (root != null) Object.Destroy(root.gameObject);
            Object.Destroy(lowered);
            Object.Destroy(finish);
        }
    }
}
