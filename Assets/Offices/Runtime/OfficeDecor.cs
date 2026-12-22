using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class OfficeGridPreview
    {
        internal int DecorChoice { get; private set; }
        readonly Dictionary<(Material source, bool tinted), Material> decorMaterials = new();
        internal BuildCatalogue.Entry SelectedDecor { get; private set; }
        bool PlacingWallItem => SelectedDecor?.tool == BuildTool.WallItem;
        [Header("Prop scale")]
        [SerializeField, Min(.01f)] float floorPropScale = 1f;
        [SerializeField, Min(.01f)] float deskItemScale = 1.25f;
        [SerializeField, Min(.01f)] float shelfItemScale = 1.65f;
        readonly Dictionary<Mesh, Mesh> curtainPanels = new();
        readonly FurnitureMeshes furnitureMeshes = new();
        static readonly int OfficeFinish = Shader.PropertyToID("_OfficeFinish");
        readonly Dictionary<GameObject, Vector3> accessorySizes = new();
        readonly Dictionary<GameObject, float> surfaceHeights = new();
        readonly Dictionary<GameObject, float> keyboardOffsets = new();
        readonly HashSet<GameObject> raisedDesks = new();
        GameObject decorPreview;
        WallItem movingWallItem;
        bool draggingNewShelf;

        internal void BeginDecor(BuildCatalogue.Entry entry, int variant = 0, bool menuDrag = false)
        {
            if (!BuildMenuOpen) return;
            var source = entry.ModelAt(variant);
            if (source == null) return;
            if (entry.IsOpening)
            {
                if (!Available(entry.tool)) return;
                Cancel();
                PointAt(null);
                SelectedDecor = entry;
                DecorChoice = variant;
                windowMode = entry.tool == BuildTool.Window;
                doorMode = !windowMode;
                Sound?.PickUp(entry.tool);
                Refresh();
                return;
            }
            int rotation = entry == SelectedDecor ? candidate.Rotation : 0;
            Cancel();
            PointAt(null);
            DecorChoice = variant;
            var size = entry.SizeAt(variant);
            var model = CreateDecorModel(entry, variant);
            model.SetActive(false);
            if (entry.tool != BuildTool.WallItem)
            {
                var kind = entry.tool == BuildTool.Rug ? FurnitureKind.Rug : entry.propKind;
                pending = new Furniture(kind, source, size, entry.price, model, entry.allowedSurfaces);
                pivot = hovered;
                candidate = new FloorPlacement(pivot, size, rotation);
            }
            menuLift = Swinging;
            fromMenuDrag = menuDrag && menuLift;
            if (!menuLift) Sound?.PickUp(entry.propKind, size);
            decorPreview = model;
            SelectedDecor = entry;
            Refresh();
        }

        void ClearDecor()
        {
            if (movingWallItem?.Owner != null) RestoreCarried(movingWallItem);
            movingWallItem = null;
            draggingNewShelf = false;
            SelectedDecor = null;
            DiscardModel(decorPreview);
            decorPreview = null;
        }

        void DiscardModel(GameObject model)
        {
            if (model == null) return;
            raisedDesks.Remove(model);
            keyboardOffsets.Remove(model);
            accessorySizes.Remove(model);
            surfaceHeights.Remove(model);
            surfaces.Remove(model);
            model.SetActive(false);
            Destroy(model);
        }

        // Use the office shader for the original GLB textures, flat colors and vertex palettes.
        // Copies of the same print share their materials, including during a drag.
        Material DecorMaterial(Material source, bool tinted)
        {
            // Equipment prefabs already use this shader and carry their own display texture.
            if (source != null && source.shader == furnitureMaterial.shader) return source;
            if (source == null || (source.mainTexture == null && source.color == Color.white))
                return furnitureMaterial;
            if (decorMaterials.TryGetValue((source, tinted), out var cached)) return cached;
            var material = new Material(furnitureMaterial);
            if (source.mainTexture != null)
            {
                material.SetTexture("_DisplayTex", source.mainTexture);
                material.SetFloat("_UseDisplay", tinted ? -1 : 1);
            }
            else material.SetColor("_SurfaceTint", source.color);
            decorMaterials.Add((source, tinted), material);
            return material;
        }

        GameObject replacementModel;

        internal bool ChangeAppearance(BuildCatalogue.Entry entry, int choice)
        {
            if (selectedOpening.HasValue && entry?.IsOpening == true)
            {
                bool applied = Grid.TryRestyleOpening(selectedOpening.Value, entry, choice);
                if (applied) Refresh();
                return applied;
            }
            if (active == null || entry == null || choice < 0 || choice >= entry.ChoiceCount ||
                entry.ModelAt(choice) == null) return false;
            // Measure the new style before validation. SyncItem adopts the model on success.
            replacementModel = CreateDecorModel(entry, choice);
            bool changed = Grid.TryChangeAppearance(active, entry, choice);
            if (!changed) DiscardModel(replacementModel);
            replacementModel = null;
            blockedUntil = changed ? 0 : Time.unscaledTime + 1.2f;
            if (changed) selected = active.Placement.Area.min;
            Refresh();
            return changed;
        }

        GameObject CreateDecorModel(BuildCatalogue.Entry entry, int choice)
        {
            var source = entry.ModelAt(choice);
            var size = entry.SizeAt(choice);
            // Normalize around a common pivot. Imported origins vary between models.
            var root = new GameObject(source.name);
            var art = Instantiate(source, root.transform, false).transform;
            if (entry.HasVariants && entry.variants[choice].companion != null)
            {
                // Both pieces use one inventory ID, material pass and collision footprint.
                var pair = new GameObject("Accessory pair").transform;
                pair.SetParent(root.transform, false);
                art.SetParent(pair, false);
                var other = Instantiate(entry.variants[choice].companion, pair, false).transform;
                var first = art.GetComponentInChildren<MeshRenderer>().bounds;
                var next = other.GetComponentInChildren<MeshRenderer>().bounds;
                if (entry.propKind == FurnitureKind.Counter)
                {
                    // The finish is a thin slab. Fit its matching support beneath it as one purchase.
                    other.localPosition += Vector3.up * (first.min.y - next.max.y);
                }
                else other.localPosition += Vector3.right * (first.max.x - next.min.x + .035f);
                art = pair;
            }
            bool prop = entry.tool == BuildTool.Prop;
            // Like office chairs, cafe chairs are authored facing local +Z.
            if (prop && !entry.IsAccessory && entry.propKind != FurnitureKind.DiningChair)
                art.Rotate(0, 180, 0, Space.World);
            if (entry.tool == BuildTool.MeetingTable) FitMeetingSet(art);
            if (entry.tool == BuildTool.ReceptionDesk)
            {
                art.localRotation = Quaternion.Euler(0, 180, 0);
                art.localPosition = Vector3.back * .24f;
            }
            var parts = art.GetComponentsInChildren<MeshRenderer>(true);
            if (entry.tool == BuildTool.Computer && entry.variants[choice].era is "2010s" or "2020s")
            {
                // These kits also contain optional peripherals. Exclude them before fitting and picking.
                foreach (var part in parts)
                    if (part.name.EndsWith("_Portrait") || part.name.EndsWith("_Tower") ||
                        part.name.EndsWith("_PenTablet") || part.name.EndsWith("_MiniPC") ||
                        part.name.EndsWith("_NotebookBase") || part.name.EndsWith("_NotebookLid") ||
                        part.name.EndsWith("_Riser"))
                        part.gameObject.SetActive(false);
                parts = art.GetComponentsInChildren<MeshRenderer>();
            }
            surfaces.Add(root, parts);
            // The source GLBs use .72 for painted desks, .64 for computer housings
            // and .58 to .86 for upholstery. Keep labels and screens uncoated.
            float roughness = entry.tool switch
            {
                BuildTool.Computer => .64f,
                BuildTool.Chair => .58f,
                _ when entry.IsStation => .72f,
                _ when entry.category == BuildCategory.Seating => .82f,
                _ when entry.category == BuildCategory.Equipment => .64f,
                _ when entry.category is BuildCategory.Tables or BuildCategory.Storage => .72f,
                _ => 0
            };
            var bounds = parts[0].bounds;
            foreach (var part in parts)
            {
                bounds.Encapsulate(part.bounds);
                var slots = part.sharedMaterials;
                var filter = part.GetComponent<MeshFilter>();
                if (roughness > 0)
                {
                    filter.sharedMesh = furnitureMeshes.Smooth(filter.sharedMesh);
                    part.GetPropertyBlock(modelColors);
                    bool hardware = entry.tool is BuildTool.Desk or BuildTool.Chair;
                    modelColors.SetVector(OfficeFinish, new Vector4(roughness, hardware ? 1 : 0, 0, 0));
                    part.SetPropertyBlock(modelColors);
                }
                // Printed book spines combine a texture with the shelf’s vertex palette.
                bool tinted = (prop || entry.fixture != WallFixture.Decoration || entry.category == BuildCategory.Architecture) && filter.sharedMesh.HasVertexAttribute(
                    UnityEngine.Rendering.VertexAttribute.Color);
                for (int i = 0; i < slots.Length; i++) slots[i] = DecorMaterial(slots[i], tinted);
                part.sharedMaterials = slots;
            }

            if (entry.IsStation)
            {
                FitStation(root, art, entry, bounds, parts);
                return root;
            }

            Vector3 scale, anchor;
            if (entry.IsAccessory)
            {
                // Keep the imported dimensions. Every snap starts from the same size.
                anchor = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                scale = Vector3.one;
                accessorySizes.Add(root, bounds.size);
                RegisterAccessoryHeights(SurfaceType.Desk);
                if ((entry.allowedSurfaces & SurfaceType.ReceptionDesk) != 0)
                    RegisterAccessoryHeights(SurfaceType.ReceptionDesk);
                RegisterAccessoryHeights(SurfaceType.Bookshelf);
                RegisterAccessoryHeights(SurfaceType.CoffeeTable);
                RegisterAccessoryHeights(SurfaceType.TVStand);
                RegisterAccessoryHeights(SurfaceType.Table);
                RegisterAccessoryHeights(SurfaceType.DiningTable);
                if ((entry.allowedSurfaces & SurfaceType.Counter) != 0)
                    RegisterAccessoryHeights(SurfaceType.Counter);
                if ((entry.allowedSurfaces & SurfaceType.Sofa) != 0)
                {
                    RegisterAccessoryHeights(SurfaceType.Sofa);
                    RegisterAccessoryHeights(SurfaceType.ReadingChair);
                }
                ScaleAccessory(root, entry.allowedSurfaces == SurfaceType.Counter ? SurfaceType.Counter : SurfaceType.Desk, 0);

                void RegisterAccessoryHeights(SurfaceType host)
                {
                    Grid.RegisterHeight(source.name, bounds.size.y * AccessoryScale(bounds.size, host, 0), host);
                    Grid.RegisterHeight(source.name, bounds.size.y * AccessoryScale(bounds.size, host, 90), host, 90);
                }
            }
            else if (prop)
            {
                // Preserve native proportions. Even the widest leaves must clear both walls.
                const float clearance = WallView.Thickness + .02f;
                float fit = Mathf.Min(floorPropScale, Mathf.Min((size.x - clearance) / bounds.size.x,
                    (size.y - clearance) / bounds.size.z));
                scale = Vector3.one * fit;
                if (entry.propKind == FurnitureKind.Stairs)
                {
                    // These models reach the top tread at 2.4 m. Railings extend above the landing.
                    scale.y = WallView.Height / 2.4f;
                }
                else if (entry.propKind == FurnitureKind.Fridge)
                {
                    // Keep the freestanding fridge's side clearance beside counters.
                    scale.y = 2f / bounds.size.y;
                }
                else if (entry.propKind == FurnitureKind.Shower)
                {
                    // Fit the tray within one tile without lowering the shower head.
                    scale.y = 1f;
                }
                else if (entry.propKind.FitsKitchenRun())
                {
                    // Span the tile to the side seams. The sink's faucet rises above the 0.9-unit rim.
                    float height = entry.propKind == FurnitureKind.KitchenSink ? bounds.size.y : .9f;
                    scale = new Vector3(size.x / bounds.size.x, height / bounds.size.y, (1 - clearance) / bounds.size.z);
                }
                // Some basin models have a raised underside. Keep the authored rim height.
                anchor = new Vector3(bounds.center.x, entry.propKind == FurnitureKind.BathroomSink ? 0 : bounds.min.y, bounds.center.z);
                if (entry.propKind == FurnitureKind.CeilingLight)
                {
                    anchor.y = bounds.max.y;
                    maxHeight = Mathf.Max(maxHeight, WallView.Height);
                }
                if (entry.propKind == FurnitureKind.BathroomSink)
                    art.localPosition += Vector3.forward * ((size.y - clearance - bounds.size.z * fit) * .5f);
                // Measure the usable plane below the built-in lamps and seat backs.
                if (entry.propKind == FurnitureKind.Table) surfaceHeights[root] = .764f * fit;
                if (entry.propKind is FurnitureKind.Sofa or FurnitureKind.ReadingChair)
                    surfaceHeights[root] = .45f * fit;
                if (entry.propKind == FurnitureKind.Television)
                    accessorySizes[root] = bounds.size * fit;
                // The shelf front faces local -Z. Leave one centimetre between
                // the back and a wall, even when the shelf rotates away from it.
                if (entry.propKind == FurnitureKind.Bookshelf || entry.propKind == FurnitureKind.MangaRack)
                    art.localPosition += Vector3.forward * ((size.y - clearance - bounds.size.z * fit) * .5f);
                // Angled picking must reach the top of shelves and their attachments.
                maxHeight = Mathf.Max(maxHeight, (bounds.max.y - anchor.y) * scale.y * (entry.propKind.Provides() == SurfaceType.None ? 1 : 2));
            }
            else if (entry.tool == BuildTool.Rug)
            {
                scale = new Vector3((size.x - .12f) / bounds.size.x, 1,
                    (size.y - .12f) / bounds.size.z);
                anchor = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                art.localPosition += Vector3.up * .006f;
            }
            else
            {
                if (entry.IsWallShelf || entry.fixture != WallFixture.Decoration) maxHeight = Mathf.Max(maxHeight, WallView.Height);
                // Preserve aspect ratio and native size for small fixtures such as clocks.
                float fit = Mathf.Min((size.x - .14f) / bounds.size.x, 1.32f / bounds.size.y);
                if (entry.category != BuildCategory.WallArt) fit = Mathf.Min(1, fit);
                scale = new Vector3(fit, fit, Mathf.Min(fit, 1));
                // Center open panels on the window. Keep the rod and trim within one edge.
                if (entry.fixture is WallFixture.Curtains or WallFixture.DoorSurround)
                {
                    bool curtain = entry.fixture == WallFixture.Curtains;
                    float height = curtain ? 1.58f : 2.38f;
                    // The straight curtain models share a 0.162-unit bracket-to-fabric offset.
                    // Seat the bracket on the wall and leave the folds just clear of the sill.
                    const float fabricOffset = .162f;
                    const float sillClearance = .005f;
                    const float reach = (WindowView.Depth - WallView.Thickness) * .5f + sillClearance;
                    float depthScale = curtain ? reach / fabricOffset : .5f;
                    scale = new Vector3(.995f / bounds.size.x, height / bounds.size.y, depthScale);
                    if (curtain) FitCurtainPanels(parts[0].GetComponent<MeshFilter>(), scale.x);
                }
                if (entry.fixture == WallFixture.Cupboard) scale.x = size.x / bounds.size.x;
                if (entry.fixture == WallFixture.RangeHood) scale.x = .90f / bounds.size.x;
                anchor = new Vector3(bounds.center.x, bounds.center.y, bounds.min.z);
            }
            art.localScale = Vector3.Scale(art.localScale, scale);
            art.localPosition = Vector3.Scale(art.localPosition - anchor, scale);
            if ((prop && !entry.IsAccessory) || entry.IsWallShelf)
                Grid.RegisterHeight(source.name, entry.propKind == FurnitureKind.BathroomSink ? bounds.max.y * scale.y : bounds.size.y * scale.y);
            return root;
        }

        // Rod ends already fill the tile. Widen the two panels independently,
        // keeping the original hardware, wall clearance and one-tile footprint.
        void FitCurtainPanels(MeshFilter filter, float widthScale)
        {
            var source = filter.sharedMesh;
            if (!curtainPanels.TryGetValue(source, out var fitted))
            {
                // On the straight curtain exports, the fabric ends at the header
                // seam. The rings extend a little below that seam.
                const float ringBottom = 1.441f, header = 1.464f;
                static bool Fabric(Vector3 p) => p.y < ringBottom || Mathf.Approximately(p.y, header);

                var points = source.vertices;
                float inner = float.MaxValue, outer = 0;
                foreach (var p in points)
                {
                    if (!Fabric(p)) continue;
                    inner = Mathf.Min(inner, Mathf.Abs(p.x));
                    outer = Mathf.Max(outer, Mathf.Abs(p.x));
                }
                if (inner >= outer) return;

                // Leave 42% of the tile open and reach just past the 98% window frame.
                const float innerEdge = .21f, outerEdge = .4925f;
                for (int i = 0; i < points.Length; i++)
                {
                    if (!Fabric(points[i])) continue;
                    float x = points[i].x;
                    float t = Mathf.InverseLerp(inner, outer, Mathf.Abs(x));
                    points[i].x = Mathf.Sign(x) * Mathf.Lerp(innerEdge, outerEdge, t) / widthScale;
                }
                fitted = Instantiate(source);
                fitted.vertices = points;
                curtainPanels.Add(source, fitted);
            }
            filter.sharedMesh = fitted;
        }

        static void FitMeetingSet(Transform art)
        {
            // Preserve the three-tile length. Each unscaled chair sits in one outer row.
            foreach (Transform part in art)
            {
                if (part.name == "Table")
                    part.localScale = Vector3.Scale(part.localScale, new Vector3(1, 1, 1.94f));
                else
                {
                    var seat = part.localPosition;
                    seat.z = Mathf.Sign(seat.z) * 1.46f;
                    part.localPosition = seat;
                }
            }
        }

        void FitStation(GameObject root, Transform art, BuildCatalogue.Entry entry,
            Bounds bounds, MeshRenderer[] parts)
        {
            // Desks and chairs are authored at game scale, facing local +Z.
            float top = bounds.max.y;
            if (entry.tool == BuildTool.Desk)
            {
                // Only apply the desktop finish to flat tops, never to a cabinet above one.
                if (top > DeskLayout.DesktopHeight + .01f) raisedDesks.Add(root);
                else foreach (var surface in parts)
                {
                    var mesh = surface.GetComponent<MeshFilter>().sharedMesh.bounds;
                    surface.GetPropertyBlock(modelColors);
                    modelColors.SetVector(Desktop, new Vector4(mesh.extents.x, mesh.extents.z, mesh.max.y, 0));
                    surface.SetPropertyBlock(modelColors);
                }
            }
            else if (entry.tool == BuildTool.Computer)
            {
                // Reserve the seated worker's right corner for a separate accessory.
                float fit = Mathf.Min(1f, 1.10f / bounds.size.x, .65f / bounds.size.z, .51f / bounds.size.y);
                var pivot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                art.localScale *= fit;
                art.localPosition = (art.localPosition - pivot) * fit + new Vector3(.145f, 0, .045f);
                top = bounds.size.y * fit;
                foreach (var part in parts)
                    if (part.name.EndsWith("_Keyboard") || part.name.EndsWith("_NotebookBase"))
                    {
                        keyboardOffsets[root] = root.transform.InverseTransformPoint(part.bounds.center).x;
                        break;
                    }
            }

            maxHeight = Mathf.Max(maxHeight, entry.tool == BuildTool.Computer
                ? DeskLayout.DesktopHeight + top : top);
            Grid.RegisterHeight(root.name, top);
        }

        void ScaleAccessory(GameObject model, SurfaceType host, int rotation)
        {
            if (!accessorySizes.TryGetValue(model, out var size)) return; // Computers use their own slot.
            model.transform.localScale = Vector3.one * AccessoryScale(size, host, rotation);
        }

        float AccessoryScale(Vector3 size, SurfaceType host, int rotation)
        {
            if (rotation % 180 != 0) (size.x, size.z) = (size.z, size.x);
            bool shelf = host == SurfaceType.WallShelf || host == SurfaceType.Bookshelf;
            // The usable desktop corner clears the monitor, papers and outer edge.
            // A shelf allows more width but must clear the wall and the board above.
            float scale = shelf ? shelfItemScale : deskItemScale;
            var limit = host switch
            {
                SurfaceType.WallShelf => new Vector3(.72f, .50f, .278f),
                SurfaceType.Bookshelf => new Vector3(.72f, .50f, .34f),
                SurfaceType.CoffeeTable or SurfaceType.Table or SurfaceType.DiningTable => new Vector3(.48f, .6f, .42f),
                SurfaceType.Counter => new Vector3(.66f, .6f, .56f),
                SurfaceType.TVStand => new Vector3(.28f, .45f, .32f),
                SurfaceType.Sofa or SurfaceType.ReadingChair => new Vector3(.40f, .38f, .32f),
                _ => new Vector3(.34f, .56f, .36f)
            };
            float fit = Mathf.Min(limit.x / size.x, Mathf.Min(limit.y / size.y, limit.z / size.z));
            return Mathf.Min(scale, fit);
        }

        const float LowerShelf = WallItem.LowerShelfCenter, UpperShelf = 1.76f;

        MountLevel ShelfLevel(Ray ray, WallFace face)
        {
            var normal = face.Horizontal ? Vector3.forward : Vector3.right;
            if (!face.Positive) normal = -normal;
            var corner = floor.bounds.min + new Vector3(face.Origin.x, 0, face.Origin.y);
            var plane = new Plane(normal, corner + normal * (WallView.Thickness * .5f));
            if (plane.Raycast(ray, out float distance))
            {
                float height = ray.GetPoint(distance).y - floor.bounds.max.y;
                if (height >= 0 && height <= WallView.Height)
                    return height > (LowerShelf + UpperShelf) * .5f ? MountLevel.Upper : MountLevel.Lower;
            }

            // The two heights overlap when viewed from directly above.
            if (movingWallItem != null) return movingWallItem.Level;
            return Grid.MountAt(face, MountLevel.Upper) == null ? MountLevel.Upper : MountLevel.Lower;
        }

        void SetShelfContentsVisible(WallItem item, bool visible)
        {
            void Toggle(PlacedItem child)
            {
                if (child != null && !(dragging && active == child && !HoldingAttachment))
                    models[child].SetActive(visible);
            }
            foreach (var child in item.Mounts) Toggle(child);
        }

        // Search only wall faces alongside the pointer ray. The shelf and its
        // contents can project in front of the wall, especially from above.
        bool PickWallProjection(Ray ray, Vector2Int floorTile, bool placing, out WallItem shelf,
            out PlacedItem picked, out Vector2Int slot)
        {
            WallItem nearest = null;
            PlacedItem piece = null;
            Vector2Int tile = default;
            float best = float.PositiveInfinity;

            void Check(WallItem board)
            {
                if (board == null || !models[board].activeSelf) return;
                var face = board.Face;
                void Hit(PlacedItem item)
                {
                    if (item == null || item == active && dragging) return;
                    var parts = surfaces[models[item]];
                    for (int i = 0; i < parts.Length;)
                    {
                        var box = NextPickBounds(item, parts, ref i);
                        if (placing && item == board)
                        {
                            // Give the thin board a target just above its top face.
                            box.max += Vector3.up * .44f;
                        }
                        if (!box.IntersectRay(ray, out float d) || d >= best) continue;
                        var local = ray.GetPoint(d) - floor.bounds.min;
                        bool right = face.Horizontal ? local.x >= board.Face.End.x : local.z >= board.Face.End.y;
                        tile = right ? TileGrid.NextFace(board.Face).AdjacentTile : board.Face.AdjacentTile;
                        best = d;
                        nearest = board;
                        piece = item;
                    }
                }
                Hit(board);
                if (!placing)
                {
                    foreach (var child in board.Mounts) Hit(child);
                }
            }

            void Scan(WallFace face)
            {
                if (Grid.MountAt(face, MountLevel.Lower) is { IsShelf: true } lower) Check(lower);
                if (Grid.MountAt(face, MountLevel.Upper) is { IsShelf: true } upper) Check(upper);
            }

            bool fixtures = !placing && Grid.HasOverhead;
            if (Grid.HasShelves || fixtures)
            {
                foreach (var cell in RayCells(ray, floorTile).allPositionsWithin)
                {
                    if (fixtures) Check(Grid.OverheadAt(cell));
                    if (!Grid.HasShelves) continue;
                    Scan(new WallFace(cell, true, true));
                    Scan(new WallFace(cell, false, true));
                    Scan(new WallFace(cell + Vector2Int.up, true, false));
                    Scan(new WallFace(cell + Vector2Int.right, false, false));
                }
            }
            shelf = nearest;
            picked = piece;
            slot = tile;
            return nearest != null;
        }

        bool FaceVisible(WallFace face) => wallView.Visibility.HeightAt(face.Horizontal,
            face.Horizontal ? face.Origin.y : face.Origin.x, Grid.Width, Grid.Depth) == WallView.Height;

        void PreviewTrim(WallFace from, WallFace? to)
        {
            if (!Grid.HasWallItems) return;
            ShowSide(from);
            ShowSide(new WallFace(from.Origin, from.Horizontal, !from.Positive));

            void ShowSide(WallFace side)
            {
                var item = Grid.MountAt(side);
                if (item == null) return;
                if (!to.HasValue) { ShowCommitted(item); return; }
                var target = to.Value;
                var face = new WallFace(target.Origin, target.Horizontal,
                    side.Positive == from.Positive ? target.Positive : !target.Positive);
                ShowWallItem(models[item], face, 1, true, false, item: item);
            }
        }

        void ShowWallItem(GameObject model, WallFace face, int width, bool preview, bool invalid,
            MountLevel level = MountLevel.Full, WallItem item = null)
        {
            var b = floor.bounds;
            var fixture = item?.Fixture ?? SelectedDecor?.fixture ?? WallFixture.Decoration;
            float center = level switch
            {
                MountLevel.Lower => LowerShelf,
                MountLevel.Upper => UpperShelf,
                _ when fixture == WallFixture.Curtains => 1.44f,
                _ when fixture == WallFixture.DoorSurround => 1.19f,
                _ when fixture == WallFixture.ToiletRoll => .83f,
                _ when fixture == WallFixture.Urinal => .72f,
                _ when fixture == WallFixture.Divider => 1f,
                _ when fixture != WallFixture.Decoration => 1.85f,
                _ => (WallView.WindowBottom + WallView.WindowTop) * WallView.Height * .5f
            };
            var position = new Vector3(b.min.x + face.Origin.x, b.max.y + center, b.min.z + face.Origin.y);
            var normal = (face.Horizontal ? Vector3.forward : Vector3.right) * (face.Positive ? 1 : -1);
            position += (face.Horizontal ? Vector3.right : Vector3.forward) * (.5f * width);
            float gap = fixture == WallFixture.Curtains ? 0f : .012f;
            position += normal * (WallView.Thickness * .5f + gap);
            if (fixture == WallFixture.Cupboard)
                FitKitchenEnds(model, face.AdjacentTile, face.Horizontal, width, ref position);
            model.transform.SetPositionAndRotation(position, Quaternion.LookRotation(normal));
            SetBlocked(model, invalid);
            model.SetActive(preview || FaceVisible(face));
            if (item != null && item.IsShelf) ShowAttachments(item, item.Placement, invalid);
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
                var cell = overBoard ? ProjectCell(ray) : null;
                if (cell.HasValue && PickWallProjection(ray, cell.Value, false, out var shelf, out var piece, out _))
                {
                    if (piece != shelf)
                    {
                        PointAtTarget(piece.Placement.Area.min, piece, shelf: shelf);
                        if (down) Press();
                        return true;
                    }
                    item = shelf;
                }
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
                    Sound?.PickUp(item);
                    BeginWallGrab(mouse);
                    hint = "Drag to another wall   ·   Delete to remove   ·   Esc to cancel";
                }
                return true;
            }

            bool moving = movingWallItem != null;
            if (delete || (moving && !held && !up))
            {
                var removed = moving && delete ? movingWallItem : null;
                Cancel();
                if (removed != null) { removed.Owner.TryRemove(removed); Refresh(); }
                return true;
            }
            if (moving && movingWallItem.Owner == Grid && !WallGrabMoved(mouse))
            {
                ShowCommitted(movingWallItem);
                if (up)
                {
                    var picked = movingWallItem;
                    Cancel();
                    active = picked;
                    selected = picked.Face.AdjacentTile;
                    menu.Reveal(active);
                    Refresh();
                }
                return true;
            }

            // Commit a new shelf on release so the mouse can change height during the drag.
            bool shelfTool = moving ? movingWallItem.IsShelf : SelectedDecor.IsWallShelf;
            bool place = shelfTool ? draggingNewShelf && up : down;
            if (!moving && shelfTool)
            {
                if (down && overBoard) draggingNewShelf = true;
                if (up || !held) draggingNewShelf = false;
            }
            var model = moving ? models[movingWallItem] : decorPreview;
            var fixture = moving ? movingWallItem.Fixture : SelectedDecor.fixture;
            var target = OpeningHit(ray, overBoard, out bool atEnd,
                wallView.Visibility.ForOpeningPlacement(perimeterOnly: fixture == WallFixture.Curtains));
            if (!target.HasValue)
            {
                model.SetActive(false);
                if (moving) SetShelfContentsVisible(movingWallItem, false);
                if (moving && up) Cancel();
                return true;
            }
            var face = target.Value;
            int width = moving ? movingWallItem.Width : SelectedDecor.SizeAt(DecorChoice).x;
            var level = shelfTool ? ShelfLevel(ray, face) : MountLevel.Full;
            var opposite = level == MountLevel.Upper ? MountLevel.Lower : MountLevel.Upper;
            var partner = shelfTool ? Grid.MountAt(face, opposite) : null;
            if (partner != null && partner.IsShelf && partner != movingWallItem)
                face = partner.Face;
            else if (width == 2)
            {
                var previous = face.Origin - (face.Horizontal ? Vector2Int.right : Vector2Int.up);
                var first = new WallFace(previous, face.Horizontal, face.Positive);
                if ((!atEnd && Grid.HasWall(previous, face.Horizontal)) || !Grid.HasWall(face.End, face.Horizontal))
                    face = first;
            }
            bool valid = Grid.CanMount(face, width, movingWallItem, level, model.name, fixture);
            ShowWallItem(model, face, width, true, !valid, level, movingWallItem);
            if (fixture == WallFixture.Curtains)
                hint = valid ? "Hang curtains on this window" : "Choose a window without curtains";
            else if (fixture == WallFixture.DoorSurround)
                hint = valid ? "Attach this surround" : "Choose an untrimmed side of an interior door";
            else if (fixture == WallFixture.ToiletRoll)
                hint = valid ? "Place toilet roll" : "Blocked   ·   Choose a free wall or the side of a toilet";
            else if (fixture == WallFixture.RangeHood)
                hint = valid ? "Place above the oven" : "Blocked   ·   Choose a free wall directly above an oven";
            else if (fixture == WallFixture.Cupboard)
                hint = valid ? "Cupboard   ·   Blocks the counter below" : "Blocked   ·   Clear the wall and any items on the counter";
            else if (shelfTool)
                hint = level == MountLevel.Lower
                    ? valid ? "Middle shelf   ·   Leave over 0.1 units above items below" : "Blocked   ·   Check the wall and clearance below"
                    : valid ? "Upper shelf   ·   Floor space remains free" : "Blocked   ·   Choose two free wall tiles";
            if (moving && up)
            {
                if (valid) Grid.TryMoveMount(movingWallItem, face, level);
                Cancel();
            }
            else if (!moving && place && valid &&
                Grid.TryMount(SelectedDecor.ModelAt(DecorChoice).name, SelectedDecor.price, face, width, out _, level, fixture))
                Cancel();
            return true;
        }
    }
}
