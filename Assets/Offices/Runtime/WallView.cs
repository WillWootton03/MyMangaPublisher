using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Five independent batches let the camera hide one or two exterior sides
    // without rebuilding any geometry. Painted faces inherit their side's pose.
    internal sealed class WallView
    {
        public const float Height = 2.4f;
        public const float Thickness = .16f;
        static readonly int Wall = Shader.PropertyToID("_Wall");

        readonly Mesh cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        readonly Mesh[] meshes = new Mesh[WallVisibility.SectionCount];
        readonly MeshRenderer[] groups = new MeshRenderer[WallVisibility.SectionCount];
        readonly List<CombineInstance>[] strips = new List<CombineInstance>[WallVisibility.SectionCount];
        readonly Mesh previewMesh = new Mesh { name = "Room outline" };
        readonly List<CombineInstance> outline = new List<CombineInstance>(4);
        readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
        readonly MeshRenderer preview;
        readonly TileGrid grid;

        public WallFinishView Finishes { get; private set; }
        public WallVisibility Visibility { get; private set; }

        public void EnableFinishes(FloorPalette palette) =>
            Finishes ??= new WallFinishView(groups, palette, grid);

        public WallView(MeshRenderer floor, TileGrid grid)
        {
            this.grid = grid;
            var bounds = floor.bounds;
            var origin = new Vector3(bounds.min.x, bounds.max.y, bounds.min.z);
            properties.SetFloat(Wall, 1);
            for (int i = 0; i < groups.Length; i++)
            {
                var section = (WallVisibility.Section)i;
                string name = i == 0 ? "Walls" : $"Walls {section}";
                meshes[i] = new Mesh { name = name };
                groups[i] = Create(name, meshes[i], floor.sharedMaterial, origin);
                groups[i].SetPropertyBlock(properties);
                groups[i].transform.localScale = new Vector3(1, Height, 1);
                strips[i] = new List<CombineInstance>();
            }
            previewMesh.MarkDynamic();
            preview = Create("Room preview", previewMesh, floor.sharedMaterial, origin);
            Hide();
            Rebuild();
        }

        static MeshRenderer Create(string name, Mesh mesh, Material material, Vector3 origin)
        {
            var go = new GameObject(name);
            go.transform.position = origin;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var surface = go.AddComponent<MeshRenderer>();
            surface.sharedMaterial = material;
            return surface;
        }

        public void SetVisibility(WallVisibility next)
        {
            if (Visibility.Matches(next)) return;
            Visibility = next;
            if (preview.enabled && properties.GetFloat(Wall) == 4)
                SetPreviewHeight(true);
            for (int i = 0; i < groups.Length; i++)
            {
                float height = next.Height((WallVisibility.Section)i);
                var group = groups[i];
                group.gameObject.SetActive(height > 0);
                if (height > 0) group.transform.localScale = new Vector3(1, height, 1);
            }
        }

        // Extend the ends by half a wall to close corners and T junctions.
        CombineInstance Strip(WallRun run, float thickness)
        {
            var center = new Vector3((run.Start.x + run.End.x) * .5f, .5f, (run.Start.y + run.End.y) * .5f);
            var size = new Vector3(run.End.x - run.Start.x + thickness, 1, run.End.y - run.Start.y + thickness);
            return new CombineInstance { mesh = cube, transform = Matrix4x4.TRS(center, Quaternion.identity, size) };
        }

        public void Rebuild()
        {
            foreach (var list in strips) list.Clear();
            foreach (var (origin, horizontal) in grid.Walls)
            {
                var step = horizontal ? Vector2Int.right : Vector2Int.up;
                if (grid.HasWall(origin - step, horizontal)) continue;
                var end = origin + step;
                while (grid.HasWall(end, horizontal)) end += step;
                var section = WallVisibility.Group(horizontal, horizontal ? origin.y : origin.x, grid.Width, grid.Depth);
                strips[(int)section].Add(Strip(new WallRun(origin, end), Thickness));
            }
            for (int i = 0; i < groups.Length; i++)
            {
                var mesh = meshes[i];
                mesh.Clear();
                groups[i].enabled = strips[i].Count > 0;
                if (groups[i].enabled) mesh.CombineMeshes(strips[i].ToArray());
            }
            Finishes?.Rebuild(grid.WallFinishes);
        }

        public void Show(List<WallRun> runs, bool valid, bool erase)
        {
            outline.Clear();
            foreach (var run in runs) outline.Add(Strip(run, Thickness + .025f));
            previewMesh.Clear();
            if (outline.Count == 0) { Hide(); return; }
            previewMesh.CombineMeshes(outline.ToArray());
            SetPreviewHeight(erase);
            properties.SetFloat(Wall, !valid ? 3 : erase ? 4 : 2);
            preview.SetPropertyBlock(properties);
            preview.enabled = true;
        }

        // Keep the floor visible while drawing, even in the full-height view.
        void SetPreviewHeight(bool erase)
        {
            float height = erase ? Visibility.Height(WallVisibility.Section.Interior) : WallVisibility.Lowered;
            preview.transform.localScale = new Vector3(1, height + .03f, 1);
        }

        public void Hide()
        {
            if (preview != null) preview.enabled = false;
        }

        public void Dispose()
        {
            Finishes?.Dispose();
            foreach (var mesh in meshes) Object.Destroy(mesh);
            foreach (var group in groups)
                if (group != null) Object.Destroy(group.gameObject);
            if (preview != null) Object.Destroy(preview.gameObject);
            Object.Destroy(previewMesh);
        }
    }
}
