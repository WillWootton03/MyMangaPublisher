using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    internal sealed class WindowView : OpeningView<WallFace>
    {
        // Common sill depth for every window model. Curtain brackets start on the wall face.
        public const float Depth = .30f;
        protected override IEnumerable<WallFace> Placements => grid.Windows;
        protected override string AssetOf(WallFace placement) => grid.WindowAssetAt(placement);
        protected override WallFace FaceOf(WallFace face) => face;
        protected override bool IsPlaced(WallFace face) => grid.HasWindow(face.Origin, face.Horizontal);

        public WindowView(TileGrid grid, Vector3 origin, GameObject prefab, Material furniture, Material wall)
            : base("Window", grid, origin, prefab, furniture, wall) { }

        protected override void Configure(Instance window, WallFace placement, bool isPreview)
        {
            var model = window.Model;
            var body = model.GetComponentInChildren<MeshRenderer>();
            var bounds = body.GetComponent<MeshFilter>().sharedMesh.bounds;
            model.transform.localScale = new Vector3(.98f / bounds.size.x, 1.25f / bounds.size.y, Depth / bounds.size.z);
            model.transform.localPosition = new Vector3(0, .84f, -bounds.center.z * model.transform.localScale.z);
            var materials = body.sharedMaterials;
            materials[0] = window.Finish;
            // Installed windows use the imported transparent glass. While hovering,
            // show blue panes over the still-solid wall without cutting a temporary hole.
            if (isPreview) materials[1] = window.Finish;
            body.sharedMaterials = materials;
            if (!isPreview) return;
            body.SetPropertyBlock(props, 0);
            props.SetVector(PreviewTint, new Vector4(.15f, .44f, .56f, 1));
            body.SetPropertyBlock(props, 1);
        }

        protected override void Display(Instance window, WallFace face, float height, bool isPreview, bool erase)
        {
            bool lowered = height == WallVisibility.Lowered;
            window.Model.SetActive(isPreview ? !erase : !lowered);
            if (!isPreview) return;

            // Only an active placement or removal shows an edge highlight.
            ShowMarker(window, "Window sill", Vector3.up * (height + .012f),
                new Vector3(.84f, .025f, .205f), erase);
        }

        public void Preview(WallFace? hit, bool erase, WallVisibility visibility, WallFace? moving = null, string assetId = null) =>
            ShowPreview(hit.HasValue ? TileGrid.WindowFace(hit.Value.Origin, hit.Value.Horizontal) : null,
                erase, visibility, moving, moving.HasValue ? grid.WindowAssetAt(moving.Value) : assetId);
    }
}
