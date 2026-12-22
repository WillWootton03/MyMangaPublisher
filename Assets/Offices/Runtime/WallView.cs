using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MyMangaPublisher.Offices
{
    // Five independent batches let the camera hide one or two exterior sides
    // without rebuilding any geometry. Painted faces inherit their side's pose.
    internal sealed class WallView
    {
        public const float Height = 2.4f;
        public const float Thickness = .16f;
        // The 1980s fanlight frame is 2.18 units tall. Overlap the lintel slightly.
        public const float DoorTop = 2.16f / Height;
        // Normalized heights cut both the structural wall and its painted faces.
        public const float WindowBottom = .935f / Height;
        public const float WindowTop = 2.018f / Height;
        static readonly int Wall = Shader.PropertyToID("_Wall");

        readonly Mesh cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        readonly Mesh[] meshes = new Mesh[WallVisibility.SectionCount];
        readonly Mesh[] lowered = new Mesh[WallVisibility.SectionCount];
        readonly MeshFilter[] filters = new MeshFilter[WallVisibility.SectionCount];
        readonly bool[] hasOpenings = new bool[WallVisibility.SectionCount];
        readonly MeshRenderer[] groups = new MeshRenderer[WallVisibility.SectionCount];
        readonly List<CombineInstance>[] strips = new List<CombineInstance>[WallVisibility.SectionCount];
        readonly Mesh previewMesh = new Mesh { name = "Room outline" };
        readonly List<CombineInstance> outline = new List<CombineInstance>(4);
        readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
        readonly MeshRenderer preview;
        readonly TileGrid grid;
        DoorPlacement? archPreview;

        public DoorView Doors { get; private set; }
        public WindowView Windows { get; private set; }
        public WallFinishView Finishes { get; }
        public WallVisibility Visibility { get; private set; }

        public WallView(MeshRenderer floor, TileGrid grid, FloorPalette palette, GameObject door = null, Material furniture = null,
            GameObject window = null, System.Func<string, GameObject> resolve = null)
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
                filters[i] = groups[i].GetComponent<MeshFilter>();
                groups[i].SetPropertyBlock(properties);
                groups[i].transform.localScale = new Vector3(1, Height, 1);
                strips[i] = new List<CombineInstance>();
            }
            Finishes = new WallFinishView(groups, palette, this);
            if (door != null) Doors = new DoorView(grid, origin, door, furniture, floor.sharedMaterial);
            if (window != null) Windows = new WindowView(grid, origin, window, furniture, floor.sharedMaterial);
            if (Doors != null) Doors.ResolveModel = resolve;
            if (Windows != null) Windows.ResolveModel = resolve;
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

        internal void ParentTo(Transform parent)
        {
            foreach (var group in groups) group.transform.SetParent(parent, true);
            preview.transform.SetParent(parent, true);
            Doors?.ParentTo(parent);
            Windows?.ParentTo(parent);
        }

        public void SetVisibility(WallVisibility next)
        {
            if (Visibility.Matches(next)) return;
            bool changeOpenings = grid.DoorCount > 0 && Visibility.Mode != next.Mode ||
                grid.WindowCount > 0 && (Visibility.Mode == WallMode.Down) != (next.Mode == WallMode.Down);
            Visibility = next;
            Doors?.SetVisibility(next);
            Windows?.SetVisibility(next);
            if (preview.enabled && properties.GetFloat(Wall) == 4)
                SetPreviewHeight(true);
            for (int i = 0; i < groups.Length; i++)
            {
                float height = next.Height((WallVisibility.Section)i);
                var group = groups[i];
                group.gameObject.SetActive(height > 0);
                group.transform.localScale = new Vector3(1, height > 0 ? height : Height, 1);
                SelectMesh(i);
            }
            if (changeOpenings) Finishes.Rebuild(grid);
        }

        void SelectMesh(int i)
        {
            bool low = hasOpenings[i] && Visibility.Height((WallVisibility.Section)i) == WallVisibility.Lowered;
            var mesh = low ? lowered[i] : meshes[i];
            filters[i].sharedMesh = mesh;
            groups[i].enabled = mesh.vertexCount != 0;
        }

        // Complete only the missing sections in the sunlight camera. Use the
        // floor's transform even when the player has cut away the whole side.
        internal void DrawHiddenCasters(CommandBuffer buffer, Material depth)
        {
            for (int i = 0; i < meshes.Length; i++)
            {
                if (Visibility.Height((WallVisibility.Section)i) == Height || meshes[i].vertexCount == 0) continue;
                var group = groups[i].transform;
                var pose = group.localToWorldMatrix * Matrix4x4.Scale(new Vector3(1, Height / group.localScale.y, 1));
                buffer.DrawMesh(meshes[i], pose, depth, 0, 0);
            }
            Doors?.DrawHiddenCasters(buffer, depth);
            Windows?.DrawHiddenCasters(buffer, depth);
        }

        // A preview cuts the visual wall only. The grid still owns the original
        // opening until the drop. Rebuild only on a change of model or edge.
        public void PreviewDoor(WallFace? target, bool handleAtEnd, bool erase, bool blocked,
            string assetId, bool archway, bool pickedUp = false)
        {
            DoorPlacement? next = archway && !erase && !blocked && target.HasValue
                ? new DoorPlacement(target.Value, false, assetId, true) : null;
            if (pickedUp || !System.Nullable.Equals(next, archPreview))
            {
                archPreview = next;
                RebuildWalls();
            }
            Doors.Preview(target, handleAtEnd, erase, Visibility, blocked, assetId, archway);
        }

        public void PreviewDoorMove(WallFace source, WallFace? target, bool handleAtEnd, bool blocked)
        {
            bool pickedUp = !Doors.Moving.HasValue;
            Doors.Moving = source;
            var door = grid.DoorAt(source).Value;
            PreviewDoor(target, handleAtEnd, false, blocked, door.AssetId, door.IsArchway, pickedUp);
        }

        public void CancelDoorPreview()
        {
            if (Doors?.Moving != null || archPreview.HasValue) Rebuild();
            else Doors?.Hide();
        }

        // Extend the ends by half a wall to close corners and T junctions.
        CombineInstance Strip(WallRun run, float thickness, bool trimStart = false, bool trimEnd = false)
        {
            var center = new Vector3((run.Start.x + run.End.x) * .5f, .5f, (run.Start.y + run.End.y) * .5f);
            var size = new Vector3(run.End.x - run.Start.x + thickness, 1, run.End.y - run.Start.y + thickness);
            // An arch insert fills its whole edge. End the neighboring strip at the seam.
            var half = (run.Horizontal ? Vector3.right : Vector3.forward) * (thickness * .5f);
            if (trimStart) { size -= half; center += half * .5f; }
            if (trimEnd) { size -= half; center -= half * .5f; }
            return new CombineInstance { mesh = cube, transform = Matrix4x4.TRS(center, Quaternion.identity, size) };
        }

        DoorPlacement? VisibleDoor(Vector2Int origin, bool horizontal)
        {
            if (archPreview is DoorPlacement arch && arch.Face.Origin == origin && arch.Face.Horizontal == horizontal)
                return arch;
            if (Doors?.Moving is WallFace moving && moving.Origin == origin && moving.Horizontal == horizontal)
                return null;
            return grid.DoorAt(new WallFace(origin, horizontal, true));
        }

        internal bool HasDoorCutout(Vector2Int origin, bool horizontal) => VisibleDoor(origin, horizontal).HasValue;

        internal ArchProfile ArchAt(Vector2Int origin, bool horizontal) =>
            VisibleDoor(origin, horizontal) is { IsArchway: true } arch ? Doors?.Profile(arch.AssetId) : null;

        internal bool HasWindowCutout(Vector2Int origin, bool horizontal) =>
            Visibility.Mode != WallMode.Down && grid.HasWindow(origin, horizontal);

        internal WallVisibility.Section Group(Vector2Int origin, bool horizontal) =>
            WallVisibility.Group(horizontal, horizontal ? origin.y : origin.x, grid.Width, grid.Depth);

        bool HasOpening(Vector2Int origin, bool horizontal, bool raised) =>
            HasDoorCutout(origin, horizontal) || (raised && grid.HasWindow(origin, horizontal));

        void AddFrame(List<CombineInstance> batch, Vector2Int origin, bool horizontal, bool raised)
        {
            var start = new Vector3(origin.x, 0, origin.y);
            var along = horizontal ? Vector3.right : Vector3.forward;
            if (ArchAt(origin, horizontal) is ArchProfile arch)
            {
                if (raised)
                {
                    var rotation = horizontal ? Quaternion.identity : Quaternion.Euler(0, 90, 0);
                    batch.Add(new CombineInstance { mesh = arch.Wall,
                        transform = Matrix4x4.TRS(start + along * .5f, rotation, Vector3.one) });
                }
                else
                {
                    // When lowered, fill only as far as each jamb.
                    var across = horizontal ? Vector3.forward : Vector3.right;
                    var size = along * arch.PostWidth + across * Thickness + Vector3.up;
                    for (int end = 0; end < 2; end++)
                    {
                        float offset = end == 0 ? arch.PostWidth * .5f : 1 - arch.PostWidth * .5f;
                        var center = start + along * offset + Vector3.up * .5f;
                        batch.Add(new CombineInstance { mesh = cube,
                            transform = Matrix4x4.TRS(center, Quaternion.identity, size) });
                    }
                }
                return;
            }
            void Span(float bottom, float top)
            {
                var width = horizontal ? Vector3.forward : Vector3.right;
                var center = start + along * .5f + Vector3.up * ((top + bottom) * .5f);
                var size = along + width * Thickness + Vector3.up * (top - bottom);
                batch.Add(new CombineInstance { mesh = cube, transform = Matrix4x4.TRS(center, Quaternion.identity, size) });
            }
            if (grid.HasWindow(origin, horizontal))
            {
                Span(0, WindowBottom);
                Span(WindowTop, 1);
            }
            else if (raised) Span(DoorTop, 1);
            var step = horizontal ? Vector2Int.right : Vector2Int.up;
            void Post(Vector3 corner)
            {
                batch.Add(new CombineInstance { mesh = cube, transform = Matrix4x4.TRS(
                    corner + Vector3.up * .5f, Quaternion.identity, new Vector3(Thickness, 1, Thickness)) });
            }
            bool NeedsPost(Vector2Int neighbor) => !grid.HasWall(neighbor, horizontal) ||
                (HasOpening(neighbor, horizontal, raised) && ArchAt(neighbor, horizontal) == null);
            if (NeedsPost(origin - step)) Post(start);
            if (NeedsPost(origin + step)) Post(start + along);
        }

        public void Rebuild()
        {
            archPreview = null;
            if (Doors != null) Doors.Moving = null;
            RebuildWalls();
        }

        void RebuildWalls()
        {
            // Keep complete geometry for the sun. Only sections with openings
            // need different geometry for the player's low-wall display.
            System.Array.Clear(hasOpenings, 0, hasOpenings.Length);
            BuildMeshes(true);
            if (System.Array.IndexOf(hasOpenings, true) >= 0) BuildMeshes(false);
            for (int i = 0; i < groups.Length; i++) SelectMesh(i);
            Doors?.Sync(Visibility);
            Windows?.Sync(Visibility);
            Finishes.Rebuild(grid);
        }

        void BuildMeshes(bool raised)
        {
            foreach (var list in strips) list.Clear();
            foreach (var (origin, horizontal) in grid.Walls)
            {
                var step = horizontal ? Vector2Int.right : Vector2Int.up;
                var section = Group(origin, horizontal);
                if (!raised && !hasOpenings[(int)section]) continue;
                var batch = strips[(int)section];
                if (HasOpening(origin, horizontal, raised))
                {
                    hasOpenings[(int)section] = true;
                    AddFrame(batch, origin, horizontal, raised);
                    continue;
                }
                if (grid.HasWall(origin - step, horizontal) && !HasOpening(origin - step, horizontal, raised)) continue;
                var end = origin + step;
                while (grid.HasWall(end, horizontal) && !HasOpening(end, horizontal, raised)) end += step;
                batch.Add(Strip(new WallRun(origin, end), Thickness,
                    ArchAt(origin - step, horizontal) != null, ArchAt(end, horizontal) != null));
            }
            for (int i = 0; i < groups.Length; i++)
            {
                if (!raised && !hasOpenings[i]) continue;
                if (!raised && lowered[i] == null) lowered[i] = new Mesh { name = meshes[i].name + " lowered" };
                var mesh = raised ? meshes[i] : lowered[i];
                mesh.Clear();
                if (strips[i].Count == 0) continue;
                // Detailed arches can take a large floor past Unity's 16-bit index limit.
                if (mesh.indexFormat == UnityEngine.Rendering.IndexFormat.UInt16)
                {
                    int vertices = 0;
                    foreach (var part in strips[i]) vertices += part.mesh.vertexCount;
                    if (vertices >= ushort.MaxValue) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                }
                mesh.CombineMeshes(strips[i].ToArray());
            }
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
            Doors?.Dispose();
            Windows?.Dispose();
            Finishes.Dispose();
            foreach (var mesh in meshes) Object.Destroy(mesh);
            foreach (var mesh in lowered) if (mesh != null) Object.Destroy(mesh);
            foreach (var group in groups)
                if (group != null) Object.Destroy(group.gameObject);
            if (preview != null) Object.Destroy(preview.gameObject);
            Object.Destroy(previewMesh);
        }
    }
}
