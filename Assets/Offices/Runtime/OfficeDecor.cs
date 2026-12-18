using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class OfficeGridPreview
    {
        readonly Dictionary<string, BuildCatalogue.Entry> decorEntries = new Dictionary<string, BuildCatalogue.Entry>();
        readonly Dictionary<Material, Material> decorMaterials = new Dictionary<Material, Material>();
        internal BuildCatalogue.Entry SelectedDecor { get; private set; }
        bool PlacingWallItem => SelectedDecor?.tool == BuildTool.WallItem;
        GameObject decorPreview;
        WallItem movingWallItem;
        Vector2 mountPress;

        internal void BeginDecor(BuildCatalogue.Entry entry)
        {
            if (!BuildMenuOpen || entry.model == null) return;
            Cancel();
            PointAt(null);
            decorEntries[entry.model.name] = entry;
            var model = CreateDecorModel(entry);
            model.SetActive(false);
            if (entry.tool == BuildTool.Rug)
                BeginPlacement(new Furniture(FurnitureKind.Rug, entry.model, entry.size, entry.price, model));
            decorPreview = model;
            SelectedDecor = entry;
            Refresh();
        }

        void ClearDecor()
        {
            if (movingWallItem != null && movingWallItem.Owner == Grid) ShowCommitted(movingWallItem);
            movingWallItem = null;
            SelectedDecor = null;
            if (decorPreview == null) return;
            surfaces.Remove(decorPreview);
            decorPreview.SetActive(false);
            Destroy(decorPreview);
            decorPreview = null;
        }

        // Use the office shader for the original GLB textures, flat colors and vertex palettes.
        // Copies of the same print share their materials, including during a drag.
        Material DecorMaterial(Material source)
        {
            if (source == null || (source.mainTexture == null && source.color == Color.white))
                return furnitureMaterial;
            if (decorMaterials.TryGetValue(source, out var cached)) return cached;
            var material = new Material(furnitureMaterial);
            if (source.mainTexture != null)
            {
                material.SetTexture("_DisplayTex", source.mainTexture);
                material.SetFloat("_UseDisplay", 1);
            }
            else material.SetColor("_SurfaceTint", source.color);
            decorMaterials.Add(source, material);
            return material;
        }

        GameObject CreateDecorModel(BuildCatalogue.Entry entry)
        {
            // Normalize around a common pivot. Imported origins vary between models.
            var root = new GameObject(entry.model.name);
            var art = Instantiate(entry.model, root.transform, false).transform;
            var parts = art.GetComponentsInChildren<MeshRenderer>(true);
            surfaces.Add(root, parts);
            var bounds = parts[0].bounds;
            foreach (var part in parts)
            {
                bounds.Encapsulate(part.bounds);
                var slots = part.sharedMaterials;
                for (int i = 0; i < slots.Length; i++) slots[i] = DecorMaterial(slots[i]);
                part.sharedMaterials = slots;
            }

            Vector3 scale, anchor;
            if (entry.tool == BuildTool.Rug)
            {
                scale = new Vector3((entry.size.x - .12f) / bounds.size.x, 1,
                    (entry.size.y - .12f) / bounds.size.z);
                anchor = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                art.localPosition += Vector3.up * .006f;
            }
            else
            {
                // Preserve aspect ratio and native size for small fixtures such as clocks.
                float fit = Mathf.Min((entry.size.x - .14f) / bounds.size.x, 1.32f / bounds.size.y);
                if (entry.category != BuildCategory.WallArt) fit = Mathf.Min(1, fit);
                scale = new Vector3(fit, fit, Mathf.Min(fit, 1));
                anchor = new Vector3(bounds.center.x, bounds.center.y, bounds.min.z);
            }
            art.localScale = Vector3.Scale(art.localScale, scale);
            art.localPosition = Vector3.Scale(art.localPosition - anchor, scale);
            return root;
        }

        bool FaceVisible(WallFace face) => wallView.Visibility.HeightAt(face.Horizontal,
            face.Horizontal ? face.Origin.y : face.Origin.x, Grid.Width, Grid.Depth) == WallView.Height;

        void ShowWallItem(GameObject model, WallFace face, int width, bool preview, bool invalid)
        {
            var b = floor.bounds;
            const float center = (WallView.WindowBottom + WallView.WindowTop) * WallView.Height * .5f;
            var position = new Vector3(b.min.x + face.Origin.x, b.max.y + center, b.min.z + face.Origin.y);
            var normal = (face.Horizontal ? Vector3.forward : Vector3.right) * (face.Positive ? 1 : -1);
            position += (face.Horizontal ? Vector3.right : Vector3.forward) * (.5f * width);
            position += normal * (WallView.Thickness * .5f + .012f);
            model.transform.SetPositionAndRotation(position, Quaternion.LookRotation(normal));
            SetBlocked(model, invalid);
            model.SetActive(preview || FaceVisible(face));
        }

        // Choose the closest tile boundary to the pointer as the centre of a wide frame.
        // Both halves must lie on the chosen side of a continuous wall.
        bool PointWallItem(Ray ray, bool overBoard, Vector2 mouse, bool down, bool held, bool up, bool delete)
        {
            if (!PlacingWallItem && movingWallItem == null)
            {
                // A top-down ray through a frame can land just in front of its wall.
                var hit = OpeningHit(ray, overBoard, out _, wallView.Visibility);
                var item = hit.HasValue ? Grid.MountAt(hit.Value) : null;
                if (item == null || !FaceVisible(item.Face) || !models.ContainsKey(item) || !HitsModel(ray, item))
                {
                    if (outlined is WallItem) Outline(null);
                    return false;
                }
                PointAt(null);
                Outline(item);
                if (down)
                {
                    Cancel();
                    movingWallItem = item;
                    mountPress = mouse;
                    hint = "Drag to another wall   ·   Delete to remove   ·   Esc to cancel";
                }
                return true;
            }

            bool moving = movingWallItem != null;
            if (delete || (moving && !held && !up))
            {
                if (moving && delete) Grid.TryRemove(movingWallItem);
                Cancel();
                return true;
            }
            if (moving && (mouse - mountPress).sqrMagnitude < 9)
            {
                ShowCommitted(movingWallItem);
                if (up) Cancel();
                return true;
            }

            var model = moving ? models[movingWallItem] : decorPreview;
            var target = OpeningHit(ray, overBoard, out bool atEnd, wallView.Visibility.ForOpeningPlacement());
            if (!target.HasValue)
            {
                model.SetActive(false);
                if (moving && up) Cancel();
                return true;
            }
            var face = target.Value;
            int width = moving ? movingWallItem.Width : SelectedDecor.size.x;
            if (width == 2)
            {
                var previous = face.Origin - (face.Horizontal ? Vector2Int.right : Vector2Int.up);
                var first = new WallFace(previous, face.Horizontal, face.Positive);
                if ((!atEnd && Grid.HasWall(previous, face.Horizontal)) || !Grid.HasWall(face.End, face.Horizontal))
                    face = first;
            }
            bool valid = Grid.CanMount(face, width, movingWallItem);
            ShowWallItem(model, face, width, true, !valid);
            if (moving && up)
            {
                if (valid) Grid.TryMoveMount(movingWallItem, face);
                Cancel();
            }
            else if (!moving && down && valid &&
                Grid.TryMount(SelectedDecor.model.name, SelectedDecor.price, face, width, out _))
                Cancel();
            return true;
        }
    }
}
