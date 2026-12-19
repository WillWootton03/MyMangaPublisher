using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Each opening shows the stair mesh and a patch of the floor below.
    // The downstairs models can stay inactive.
    internal sealed class StairwellView
    {
        // About three pixels of edge at an angled, close-up view.
        const float LipThickness = .05f;

        sealed class Well
        {
            public GameObject Root;
            public MeshRenderer Below;
            public RectInt Area;
            public string Asset;
        }

        readonly Dictionary<PlacedItem, Well> wells = new();
        readonly MeshRenderer floor;
        readonly Transform parent;
        readonly Texture2D mask;
        readonly MaterialPropertyBlock backdrop = new();
        FloorView finishBelow;

        public StairwellView(TileGrid grid, MaterialPropertyBlock colors, Transform parent, MeshRenderer floor)
        {
            this.parent = parent;
            this.floor = floor;
            var origin = floor.bounds.min;
            backdrop.SetVector("_StairGrid", new Vector4(grid.Width, grid.Depth, origin.x, origin.z));
            backdrop.SetFloat("_StairDrop", WallView.Height);
            mask = new Texture2D(grid.Width, grid.Depth, TextureFormat.RGBA32, false, true)
            {
                name = "Stair openings", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            mask.SetPixels32(new Color32[grid.Width * grid.Depth]);
            mask.Apply(false);
            colors.SetTexture("_Openings", mask);
        }

        // Reuse the lower grid's live finish textures without activating its renderers.
        public void ShowFloorBelow(FloorView finish)
        {
            if (finish == finishBelow) return;
            finishBelow = finish;
            finish.BindFinishes(backdrop);
            foreach (var well in wells.Values) well.Below.SetPropertyBlock(backdrop);
        }

        public void Sync(PlacedItem stair, GameObject model)
        {
            if (wells.TryGetValue(stair, out var well))
            {
                Paint(well.Area, Color.black);
                if (model == null || well.Asset != stair.AssetId)
                {
                    well.Root.SetActive(false);
                    Object.Destroy(well.Root);
                    wells.Remove(stair);
                    well = null;
                }
            }
            if (model != null)
            {
                if (well == null)
                {
                    well = Create(model, stair);
                    wells.Add(stair, well);
                }
                well.Root.transform.SetPositionAndRotation(model.transform.position - Vector3.up * WallView.Height,
                    model.transform.rotation);
                well.Area = stair.Placement.Area;
                Paint(well.Area, Color.white);
            }
            mask.Apply(false);
        }

        void Paint(RectInt area, Color color)
        {
            foreach (var cell in area.allPositionsWithin) mask.SetPixel(cell.x, cell.y, color);
        }

        Well Create(GameObject model, PlacedItem stair)
        {
            var root = new GameObject("Stairwell");
            root.transform.SetParent(parent, false);
            var steps = Object.Instantiate(model, root.transform, false);
            steps.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            steps.SetActive(true);
            MeshRenderer Panel(string name, Vector3 position, Quaternion rotation, float width, float height)
            {
                var panel = new GameObject(name);
                panel.transform.SetParent(root.transform, false);
                panel.transform.SetLocalPositionAndRotation(position, rotation);
                panel.transform.localScale = new Vector3(width, height, 1);
                panel.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
                var renderer = panel.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = floor.sharedMaterial;
                return renderer;
            }

            // Project the patch along the view rays to keep it behind the steps.
            const float h = WallView.Height;
            var size = stair.Placement.Size;
            var below = Panel("Floor below", Vector3.up * h, Quaternion.Euler(90, 0, 0), size.x, size.y);
            below.SetPropertyBlock(backdrop);

            // Inward-facing strips leave the upper floor surface untouched.
            float y = h - LipThickness * .5f;
            for (int side = -1; side <= 1; side += 2)
            {
                Panel("Floor edge", new Vector3(side * size.x * .5f, y, 0),
                    Quaternion.Euler(0, side * 90, 0), size.y, LipThickness);
                Panel("Floor edge", new Vector3(0, y, side * size.y * .5f),
                    Quaternion.Euler(0, side > 0 ? 0 : 180, 0), size.x, LipThickness);
            }
            return new Well { Asset = stair.AssetId, Root = root, Below = below };
        }

        public void Dispose() => Object.Destroy(mask);
    }
}
