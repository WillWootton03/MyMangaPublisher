using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    internal sealed class DoorView : OpeningView<DoorPlacement>
    {
        readonly Mesh lowered;
        bool blocked;
        static readonly int Blocked = Shader.PropertyToID("_Blocked");
        public MeshRenderer[] PreviewParts { get; private set; }
        public WallFace? Moving { get; set; }
        protected override IEnumerable<DoorPlacement> Placements => grid.Doors;
        protected override WallFace FaceOf(DoorPlacement placement) => placement.Face;
        protected override bool IsPlaced(WallFace face) => grid.HasDoor(face.Origin, face.Horizontal);

        public DoorView(TileGrid grid, Vector3 origin, GameObject prefab, Material furniture, Material wall)
            : base("Door", grid, origin, prefab, furniture, wall)
        {
            lowered = BuildDoorBase(prefab);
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

        protected override void Configure(Instance door, bool isPreview)
        {
            var model = door.Model;
            // Center the existing 1.06-wide fanlight frame on a single edge.
            // Leave the handle and trim proud of both wall faces.
            model.transform.localScale = new Vector3(.92f, 1, 1.25f);
            model.transform.localPosition = new Vector3(0, 0, -.1f);
            var parts = model.GetComponentsInChildren<MeshRenderer>();
            if (isPreview) PreviewParts = parts;
            foreach (var part in parts)
            {
                part.sharedMaterial = finish;
                part.SetPropertyBlock(props);
            }

            if (isPreview) return;
            var section = new GameObject("Door base");
            section.transform.SetParent(door.Pivot, false);
            section.transform.localPosition = model.transform.localPosition;
            section.transform.localScale = model.transform.localScale;
            section.AddComponent<MeshFilter>().sharedMesh = lowered;
            section.AddComponent<MeshRenderer>().sharedMaterial = finish;
            door.Base = section;
        }

        protected override void Display(Instance door, DoorPlacement placement, float height, bool isPreview, bool erase)
        {
            var face = placement.Face;
            // The imported handle is on local -X. Mirror the whole assembly so
            // the leaf pivot (the hinge) moves to the opposite jamb too.
            bool nativeEnd = face.Horizontal != face.Positive;
            door.Pivot.localScale = new Vector3(placement.HandleAtEnd == nativeEnd ? 1 : -1, 1, 1);
            if (!isPreview)
            {
                if (Moving.HasValue && Moving.Value.Equals(face))
                {
                    door.Pivot.gameObject.SetActive(false);
                    return;
                }
                bool raised = height == WallView.Height;
                door.Model.SetActive(raised);
                door.Base.SetActive(!raised);
                return;
            }

            // Always preview the whole frame, including while dragging a door.
            // With no raised wall behind it, keep the handle hint on the frame.
            door.Model.SetActive(!erase);
            if (!erase && height < WallView.Height) height = WallView.DoorTop * WallView.Height;
            ShowMarker(door, "Handle preview", new Vector3(erase ? 0 : -.27f, height + .018f, 0),
                new Vector3(erase ? .84f : .25f, .025f, .22f), erase || blocked);
        }

        public void Preview(WallFace? face, bool handleAtEnd, bool erase, WallVisibility visibility, bool invalid)
        {
            bool changed = blocked != invalid;
            if (changed) Hide();
            blocked = invalid;
            ShowPreview(face.HasValue ? new DoorPlacement(face.Value, handleAtEnd) : null, erase, visibility, null);
            if (!changed || PreviewParts == null) return;
            foreach (var part in PreviewParts)
            {
                part.GetPropertyBlock(props);
                props.SetFloat(Blocked, blocked ? 1 : 0);
                part.SetPropertyBlock(props);
            }
        }

        public override void Dispose()
        {
            base.Dispose();
            Object.Destroy(lowered);
        }
    }
}
