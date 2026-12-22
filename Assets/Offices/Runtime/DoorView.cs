using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    internal sealed class DoorView : OpeningView<DoorPlacement>
    {
        readonly Dictionary<GameObject, Mesh> bases = new();
        readonly Dictionary<GameObject, ArchProfile> profiles = new();

        public ArchProfile Profile(string assetId)
        {
            var source = SourceFor(assetId);
            if (!profiles.TryGetValue(source, out var profile))
            {
                profile = new ArchProfile(source.GetComponentInChildren<MeshFilter>().sharedMesh);
                profiles.Add(source, profile);
            }
            return profile;
        }

        bool blocked;
        static readonly int Blocked = Shader.PropertyToID("_Blocked");
        public MeshRenderer[] PreviewParts { get; private set; }
        public WallFace? Moving { get; set; }
        protected override IEnumerable<DoorPlacement> Placements => grid.Doors;
        protected override string AssetOf(DoorPlacement placement) => placement.AssetId;
        protected override WallFace FaceOf(DoorPlacement placement) => placement.Face;
        protected override bool IsPlaced(WallFace face) => grid.HasDoor(face.Origin, face.Horizontal);

        public DoorView(TileGrid grid, Vector3 origin, GameObject prefab, Material furniture, Material wall)
            : base("Door", grid, origin, prefab, furniture, wall)
        { }

        // Each profile shares its cut mesh. Preserve palette UVs or vertex colors.
        static Mesh BuildDoorBase(GameObject source, float height)
        {
            var points = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();
            var colors = new List<Color32>();
            foreach (var part in source.GetComponentsInChildren<MeshFilter>())
            {
                var mesh = part.sharedMesh;
                var local = source.transform.worldToLocalMatrix * part.transform.localToWorldMatrix;
                var vertices = mesh.vertices;
                var coords = mesh.uv;
                var palette = mesh.colors32;
                var indices = mesh.triangles;
                for (int j = 0; j < vertices.Length; j++) vertices[j] = local.MultiplyPoint3x4(vertices[j]);

                void Add(int index, bool cap = false)
                {
                    var v = vertices[index];
                    if (cap || v.y > height) v.y = height;
                    triangles.Add(points.Count);
                    points.Add(v);
                    uv.Add(coords.Length == 0 ? Vector2.zero : coords[index]);
                    colors.Add(palette.Length == 0 ? new Color32(255, 255, 255, 255) : palette[index]);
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
            var result = new Mesh { name = source.name + " base" };
            result.SetVertices(points);
            result.SetColors(colors);
            result.SetUVs(0, uv);
            result.SetTriangles(triangles, 0);
            result.RecalculateNormals();
            return result;
        }

        protected override void Configure(Instance door, DoorPlacement placement, bool isPreview)
        {
            var model = door.Model;
            if (placement.IsArchway)
            {
                var profile = Profile(placement.AssetId);
                model.GetComponentInChildren<MeshFilter>().sharedMesh = profile.Frame;
                model.transform.localScale = profile.Scale;
                model.transform.localPosition = profile.Offset;
                // A valid arch preview has a real cutout. It needs no depth bias.
                if (isPreview) props.SetVector(PreviewTint, Vector4.zero);
            }
            else
            {
                // All door styles use the same leaf and frame dimensions.
                model.transform.localScale = new Vector3(.92f, 1, 1.25f);
                model.transform.localPosition = new Vector3(0, 0, -.1f);
            }
            var parts = model.GetComponentsInChildren<MeshRenderer>();
            if (isPreview) PreviewParts = parts;
            foreach (var part in parts)
            {
                part.sharedMaterial = door.Finish;
                part.SetPropertyBlock(props);
            }

            if (isPreview) return;
            if (!placement.IsArchway)
                foreach (var part in parts)
                    if (part.name.EndsWith("_Leaf"))
                    {
                        door.Leaf = part.transform;
                        door.Closed = door.Leaf.localRotation;
                        break;
                    }
            if (!bases.TryGetValue(door.Source, out var lowered))
            {
                lowered = BuildDoorBase(model, WallVisibility.Lowered / model.transform.localScale.y);
                bases.Add(door.Source, lowered);
            }
            var section = new GameObject("Door base");
            section.transform.SetParent(door.Pivot, false);
            section.transform.localPosition = model.transform.localPosition;
            section.transform.localScale = model.transform.localScale;
            section.AddComponent<MeshFilter>().sharedMesh = lowered;
            var renderer = section.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = door.Finish;
            // The low door marker stays closed even when the real leaf swings open.
            props.SetFloat(WeeklySun.SkipSunDepth, 1);
            renderer.SetPropertyBlock(props);
            door.Base = section;
        }

        internal void OpenFor(List<Vector3> walkers)
        {
            foreach (var door in Installed)
            {
                if (door.Leaf == null) continue;
                float open = 0;
                foreach (var position in walkers)
                {
                    Vector3 local = door.Pivot.InverseTransformPoint(position);
                    if (Mathf.Abs(local.x) > .52f) continue;
                    open = Mathf.Max(open, Mathf.Clamp01((1.3f - Mathf.Abs(local.z)) / .74f));
                }
                door.Leaf.localRotation = Quaternion.Euler(0, 90 * open, 0) * door.Closed;
            }
        }

        protected override void Display(Instance door, DoorPlacement placement, float height, bool isPreview, bool erase)
        {
            var face = placement.Face;
            // The imported handle is on local -X. Mirror the whole assembly so
            // the leaf pivot (the hinge) moves to the opposite jamb too.
            bool nativeEnd = face.Horizontal != face.Positive;
            door.Pivot.localScale = new Vector3(placement.IsArchway || placement.HandleAtEnd == nativeEnd ? 1 : -1, 1, 1);
            if (!isPreview)
            {
                if (Moving.HasValue && Moving.Value.Equals(face))
                {
                    door.HiddenByView = false;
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
            if (door.Marker != null) door.Marker.enabled = false;
            if (placement.IsArchway && !erase) return;
            ShowMarker(door, "Handle preview", new Vector3(erase ? 0 : -.27f, height + .018f, 0),
                new Vector3(erase ? .84f : .25f, .025f, .22f), erase || blocked);
        }

        public void Preview(WallFace? face, bool handleAtEnd, bool erase, WallVisibility visibility, bool invalid,
            string assetId = null, bool isArchway = false)
        {
            bool changed = blocked != invalid;
            if (changed) Hide();
            blocked = invalid;
            var previous = PreviewParts;
            ShowPreview(face.HasValue ? new DoorPlacement(face.Value, handleAtEnd, assetId, isArchway) : null,
                erase, visibility, null, assetId);
            if ((!changed && previous == PreviewParts) || PreviewParts == null) return;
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
            foreach (var profile in profiles.Values)
            {
                Object.Destroy(profile.Wall);
                Object.Destroy(profile.Frame);
            }
            foreach (var mesh in bases.Values) Object.Destroy(mesh);
        }
    }
}
