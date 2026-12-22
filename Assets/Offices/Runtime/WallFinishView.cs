using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Keep the structural wall mesh intact. Batch the finish quads by material
    // and tint, with a separate transient layer so hovering never rebuilds paint.
    internal sealed class WallFinishView
    {
        readonly FloorPalette palette;
        readonly Material plain;
        readonly WallView structure;
        readonly Layer[] committed = new Layer[WallVisibility.SectionCount];
        readonly Layer[] preview = new Layer[WallVisibility.SectionCount];

        public WallFinishView(MeshRenderer[] walls, FloorPalette palette, WallView structure)
        {
            this.structure = structure;
            this.palette = palette;
            plain = walls[0].sharedMaterial;
            for (int i = 0; i < walls.Length; i++)
            {
                var parent = walls[i].transform;
                committed[i] = new Layer(parent, "Wall finishes", false);
                preview[i] = new Layer(parent, "Wall finish preview", true);
            }
        }

        int Group(WallFace face) => (int)structure.Group(face.Origin, face.Horizontal);

        public void Rebuild(TileGrid grid)
        {
            foreach (var layer in committed) layer.Clear();
            var paint = grid.WallFinishes;
            void Add(WallFace face)
            {
                var finish = paint.VisibleFinish(face);
                if (finish.Pattern != 0) committed[Group(face)].Add(face, finish, structure);
            }
            foreach (var (origin, horizontal) in grid.Walls)
            {
                Add(new WallFace(origin, horizontal, true));
                Add(new WallFace(origin, horizontal, false));
            }
            foreach (var layer in committed) layer.Show(palette, plain);
            Hide();
        }

        public void Preview(WallPainting paint)
        {
            foreach (var layer in preview) layer.Clear();
            foreach (var face in paint.Preview) preview[Group(face)].Add(face, paint.VisibleFinish(face, paint.Brush), structure);
            foreach (var layer in preview) layer.Show(palette, plain);
        }

        public void Hide()
        {
            foreach (var layer in preview) layer.Hide();
        }

        public void Dispose()
        {
            foreach (var layer in committed) layer.Dispose();
            foreach (var layer in preview) layer.Dispose();
        }

        sealed class Layer
        {
            static readonly int Tint = Shader.PropertyToID("_Color");
            static readonly int Wall = Shader.PropertyToID("_Wall");
            readonly MeshRenderer renderer;
            readonly Mesh mesh;
            readonly bool preview;
            readonly List<Vector3> points = new List<Vector3>();
            readonly List<Vector3> normals = new List<Vector3>();
            readonly List<Material> materials = new List<Material>();
            readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
            readonly Dictionary<int, List<int>> groups = new Dictionary<int, List<int>>();
            const int Rim = -1;

            public Layer(Transform parent, string name, bool preview)
            {
                this.preview = preview;
                var go = new GameObject(name);
                go.transform.SetParent(parent, false);
                mesh = new Mesh { name = name };
                if (preview) mesh.MarkDynamic();
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                renderer = go.AddComponent<MeshRenderer>();
                renderer.enabled = false;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            public void Clear()
            {
                points.Clear();
                normals.Clear();
                foreach (var list in groups.Values) list.Clear();
            }

            void Quad(int key, Vector3 a, Vector3 along, Vector3 rise, Vector3 normal) =>
                Face(key, a, a + along, a + along + rise, a + rise, normal);

            void Face(int key, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
            {
                if (!groups.TryGetValue(key, out var indices)) groups[key] = indices = new List<int>();
                int i = points.Count;
                points.Add(a); points.Add(b);
                points.Add(c); points.Add(d);
                for (int j = 0; j < 4; j++) normals.Add(normal);
                indices.Add(i); indices.Add(i + 1); indices.Add(i + 2);
                indices.Add(i); indices.Add(i + 2); indices.Add(i + 3);
            }

            public void Add(WallFace face, FloorFinish finish, WallView structure)
            {
                bool door = structure.HasDoorCutout(face.Origin, face.Horizontal);
                bool lowered = renderer.transform.parent.localScale.y == WallVisibility.Lowered;
                if (door && lowered) return;
                int key = finish.Pattern << 8 | finish.Color;
                var n = face.Horizontal ? Vector3.forward : Vector3.right;
                if (!face.Positive) n = -n;
                var along = Vector3.Cross(Vector3.up, n);
                var start = new Vector3(face.Origin.x, 0, face.Origin.y);
                if (along.x + along.z < 0) start -= along;

                // Leave the existing skirting and cornice. The narrow half-cap
                // shows each side's finish separately even when viewed from above.
                float offset = preview ? .006f : .003f;
                float width = WallView.Thickness * .5f + offset;
                // Clip both paint layers to the same opening as the wall mesh.
                void Band(float bottom, float top) =>
                    Quad(key, start + n * width + Vector3.up * bottom, along, Vector3.up * (top - bottom), n);
                if (structure.ArchAt(face.Origin, face.Horizontal) is ArchProfile arch)
                {
                    var center = start + along * .5f + n * width;
                    Vector3 At(Vector2 p) => center + along * p.x + Vector3.up * Mathf.Clamp(p.y, .065f, .94f);
                    for (int i = 1; i < arch.Inner.Length; i++)
                        Face(key, At(arch.Outer[i-1]), At(arch.Inner[i-1]), At(arch.Inner[i]), At(arch.Outer[i]), n);
                }
                else if (!lowered && structure.HasWindowCutout(face.Origin, face.Horizontal))
                {
                    Band(.065f, WallView.WindowBottom);
                    Band(WallView.WindowTop, .94f);
                }
                else Band(door ? WallView.DoorTop : .065f, .94f);
                var cap = start + Vector3.up * (1 + offset) + n * width;
                Quad(key, cap, along, -n * (width - .01f), Vector3.up);
                if (preview) Quad(Rim, cap + n * .09f, along, -n * .09f, Vector3.up);
            }

            public void Show(FloorPalette palette, Material plain)
            {
                renderer.enabled = points.Count > 0;
                if (!renderer.enabled) return;
                mesh.Clear();
                if (points.Count >= ushort.MaxValue) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(points);
                mesh.SetNormals(normals);
                materials.Clear();
                foreach (var group in groups)
                {
                    if (group.Value.Count == 0) continue;
                    materials.Add(group.Key <= 0 ? plain : palette.walls[(group.Key >> 8) - 1].material);
                }
                mesh.subMeshCount = materials.Count;
                renderer.SetSharedMaterials(materials);
                int slot = 0;
                foreach (var group in groups)
                {
                    if (group.Value.Count == 0) continue;
                    mesh.SetTriangles(group.Value, slot, false);
                    properties.Clear();
                    // The structure casts the shadow, independent of paint offsets and caps.
                    properties.SetFloat(WeeklySun.SkipSunDepth, 1);
                    int color = group.Key & 255;
                    if (group.Key <= 0) properties.SetFloat(Wall, group.Key == Rim ? 2 : 1);
                    else if (color != 0) properties.SetColor(Tint, palette.colors[color].color);
                    renderer.SetPropertyBlock(properties, slot++);
                }
                mesh.RecalculateBounds();
            }

            public void Hide()
            {
                if (renderer != null) renderer.enabled = false;
            }

            public void Dispose() => Object.Destroy(mesh);
        }
    }
}
