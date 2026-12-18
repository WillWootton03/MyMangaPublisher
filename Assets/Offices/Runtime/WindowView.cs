using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    internal sealed class WindowView : OpeningView<WallFace>
    {
        protected override IEnumerable<WallFace> Placements => grid.Windows;
        protected override WallFace FaceOf(WallFace face) => face;
        protected override bool IsPlaced(WallFace face) => grid.HasWindow(face.Origin, face.Horizontal);

        public WindowView(TileGrid grid, Vector3 origin, GameObject prefab, Material furniture, Material wall)
            : base("Window", grid, origin, prefab, furniture, wall) { }

        protected override void Configure(Instance window, bool isPreview)
        {
            // The Classic Slider is 1.44 wide with its pivot at the back of the sill.
            var model = window.Model;
            model.transform.localScale = new Vector3(.68f, .88f, 1.4f);
            model.transform.localPosition = new Vector3(0, .84f, -.11f);
            var body = model.GetComponentInChildren<MeshRenderer>();
            var materials = body.sharedMaterials;
            materials[0] = finish;
            // Installed windows use the imported transparent glass. While hovering,
            // show blue panes over the still-solid wall without cutting a temporary hole.
            if (isPreview) materials[1] = finish;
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

        public void Preview(WallFace? hit, bool erase, WallVisibility visibility, WallFace? moving = null) =>
            ShowPreview(hit.HasValue ? TileGrid.WindowFace(hit.Value.Origin, hit.Value.Horizontal) : null,
                erase, visibility, moving);
    }
}
