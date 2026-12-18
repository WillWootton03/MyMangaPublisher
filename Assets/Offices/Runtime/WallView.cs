using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // The logical walls are individual edges. Draw adjacent edges as continuous strips
    // in one mesh. Only the separate preview moves while dragging.
    internal sealed class WallView
    {
        public const float Height = 2.4f;
        public const float Thickness = .16f;
        static readonly int Wall = Shader.PropertyToID("_Wall");

        readonly Mesh cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        readonly Mesh built = new Mesh { name = "Office wall runs" };
        readonly List<CombineInstance> strips = new List<CombineInstance>();
        readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
        readonly MeshRenderer walls, preview;

        public WallFinishView Finishes { get; private set; }
        public float CurrentHeight => walls.transform.localScale.y;

        public void EnableFinishes(FloorPalette palette) =>
            Finishes ??= new WallFinishView(walls, palette);

        public WallView(MeshRenderer floor, TileGrid grid)
        {
            walls = Create("Walls", built, floor.sharedMaterial);
            var bounds = floor.bounds;
            walls.transform.position = new Vector3(bounds.min.x, bounds.max.y, bounds.min.z);
            preview = Create("Wall preview", cube, floor.sharedMaterial);
            preview.transform.SetParent(walls.transform, false);
            properties.SetFloat(Wall, 1);
            walls.SetPropertyBlock(properties);
            Hide();
            Rebuild(grid);
        }

        static MeshRenderer Create(string name, Mesh mesh, Material material)
        {
            var go = new GameObject(name);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var surface = go.AddComponent<MeshRenderer>();
            surface.sharedMaterial = material;
            return surface;
        }

        public void SetCutaway(bool low) =>
            walls.transform.localScale = new Vector3(1, low ? .23f : Height, 1);

        static Vector3 Center(WallRun run) =>
            new Vector3((run.Start.x + run.End.x) * .5f, .5f, (run.Start.y + run.End.y) * .5f);

        // Extend the ends by half a wall to close the corners and T junctions.
        static Vector3 Size(WallRun run) =>
            new Vector3(run.End.x - run.Start.x + Thickness, 1, run.End.y - run.Start.y + Thickness);

        public void Rebuild(TileGrid grid)
        {
            strips.Clear();
            foreach (var (origin, horizontal) in grid.Walls)
            {
                var step = horizontal ? Vector2Int.right : Vector2Int.up;
                if (grid.HasWall(origin - step, horizontal)) continue;
                var end = origin + step;
                while (grid.HasWall(end, horizontal)) end += step;
                var run = new WallRun(origin, end);
                strips.Add(new CombineInstance
                {
                    mesh = cube,
                    transform = Matrix4x4.TRS(Center(run), Quaternion.identity, Size(run))
                });
            }
            built.Clear();
            built.CombineMeshes(strips.ToArray());
            Finishes?.Rebuild(grid.WallFinishes);
        }

        public void Show(WallRun run, bool valid, bool erase)
        {
            // A small offset keeps the preview legible over an existing edge.
            preview.transform.localPosition = Center(run) + Vector3.up * .01f;
            preview.transform.localScale = Size(run) + new Vector3(.025f, 0, .025f);
            properties.SetFloat(Wall, !valid ? 3 : erase ? 4 : 2);
            preview.SetPropertyBlock(properties);
            preview.enabled = true;
        }

        public void Hide()
        {
            // During scene unload the wall object can be destroyed before the camera.
            if (preview != null) preview.enabled = false;
        }

        public void Dispose()
        {
            Finishes?.Dispose();
            if (walls != null) Object.Destroy(walls.gameObject);
            Object.Destroy(built);
        }
    }
}
