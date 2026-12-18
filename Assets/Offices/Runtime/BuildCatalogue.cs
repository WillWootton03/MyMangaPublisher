using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public enum BuildDecade
    {
        [InspectorName("1980s")] Eighties = 1980,
        [InspectorName("1990s")] Nineties = 1990,
        [InspectorName("2000s")] TwoThousands = 2000,
        [InspectorName("2010s")] TwentyTens = 2010,
        [InspectorName("2020s")] TwentyTwenties = 2020
    }

    public enum BuildTool { Preview, Desk, Chair, Computer, Move, Room, Door, Window, Floor, WallPaint, Rug, WallItem, Prop }

    [Flags]
    public enum BuildRoom
    {
        All = 0, Office = 1, Research = 2, Meeting = 4, Staff = 8, Kitchen = 16,
        Dining = 32, Bathroom = 64, Library = 128, Reception = 256
    }

    public enum BuildCategory
    {
        All, Tables, Seating, Equipment, Storage, DeskItems, Plants, Rugs, WallArt, Appliances, Fixtures, Accessories, WallItems,
        Bookshelves, WaterCoolers, Bins, FloorProps
    }

    // Keep numeric IDs stable for serialized catalogue entries.
    public enum RugType { Auto = 0, Long = 1, Wide = 2, Small = 3, Medium = 4, Large = 5, ExtraLarge = 6 }

    // Catalogue filters describe where to look for a card. The grid still validates every placement.
    public sealed class BuildCatalogue : ScriptableObject
    {
        // Use the unrotated footprint. Exactly 2:1 (including 2×1) still follows the area rule.
        public static RugType ClassifyRug(Vector2Int size)
        {
            if (size.y > 2L * size.x) return RugType.Long;
            if (size.x > 2L * size.y) return RugType.Wide;
            long area = (long)size.x * size.y;
            if (area < 4) return RugType.Small;
            if (area < 6) return RugType.Medium;
            if (area < 8) return RugType.Large;
            return RugType.ExtraLarge;
        }

        [Serializable]
        public struct Variant
        {
            public string era, variant, style;
            [Tooltip("Leave at zero to use the item's usual footprint.")]
            public Vector2Int size;
            public int thumbnail;
            public GameObject model;
        }

        [Serializable]
        public sealed class Entry
        {
            public string label;
            public BuildTool tool;
            public BuildRoom rooms;
            public BuildCategory category;
            public int thumbnail;
            public string placement;
            public int price;
            public GameObject model;
            public FurnitureKind propKind;
            [Tooltip("Valid hosts for a SurfaceItem. Floor props ignore this setting.")]
            public SurfaceType allowedSurfaces;
            public bool IsAccessory => tool == BuildTool.Prop && propKind == FurnitureKind.SurfaceItem;
            // One row per available (era, variant, style). Never generate unavailable combinations.
            public Variant[] variants;
            public bool HasVariants => variants != null && variants.Length > 0;
            public int ChoiceCount => HasVariants ? variants.Length : 1;
            public Vector2Int SizeAt(int i) => HasVariants && variants[i].size.x > 0 ? variants[i].size : size;
            public int ThumbnailAt(int i) => HasVariants ? variants[i].thumbnail : thumbnail;
            public string PlacementAt(int i)
            {
                var footprint = SizeAt(i);
                if (footprint == size) return placement;
                if (tool == BuildTool.WallItem) return footprint.x == 1 ? "Wall · 1 tile" : "Wall · 2 tiles";
                return $"Floor · {footprint.x} × {footprint.y}";
            }

            // When changing era, prefer the same variant and color, then the same variant.
            public int Resolve(string era, string variant, string style)
            {
                int best = -1, score = -1;
                for (int i = 0; i < variants.Length; i++)
                {
                    var row = variants[i];
                    if (row.era != era) continue;
                    int match = (row.variant == variant ? 2 : 0) + (row.style == style ? 1 : 0);
                    if (match <= score) continue;
                    best = i;
                    score = match;
                    if (score == 3) break;
                }
                return best;
            }

            public GameObject ModelAt(int index) => HasVariants ? variants[index].model : model;
            public bool IsWallShelf => tool == BuildTool.WallItem && category == BuildCategory.Storage;
            public bool UsesModel => tool == BuildTool.Rug || tool == BuildTool.WallItem || tool == BuildTool.Prop;
            // Floor items use the full rectangle. Wall items use only its width.
            public Vector2Int size;
            [Tooltip("Rugs only. Auto uses the original footprint. Pick a type to override the name without changing the tiles.")]
            public RugType rugType;
            [Tooltip("Name this wall item by its width. Leave unchecked for posters, prints and framed pictures.")]
            public bool isPainting;

            public RugType ResolvedRugType => rugType == RugType.Auto ? ClassifyRug(size) : rugType;

            // Preserve the source label and model IDs for asset lookup. The menu uses these names.
            public string DisplayName
            {
                get
                {
                    if (tool == BuildTool.Rug)
                        return ResolvedRugType switch
                        {
                            RugType.Long => "Long rug",
                            RugType.Wide => "Wide rug",
                            RugType.Small => "Small rug",
                            RugType.Medium => "Medium rug",
                            RugType.Large => "Large rug",
                            RugType.ExtraLarge => "Extra large rug",
                            _ => label
                        };

                    if (tool == BuildTool.WallItem && isPainting)
                        return size.x switch
                        {
                            1 => "Small painting",
                            2 => "Large painting",
                            > 2 => "Extra large painting",
                            _ => label
                        };
                    return label;
                }
            }

            public bool Matches(BuildRoom room, BuildCategory type) =>
                (room == BuildRoom.All || rooms == BuildRoom.All || (rooms & room) != 0) &&
                (type == BuildCategory.All || category == type ||
                 (type == BuildCategory.WallItems && tool == BuildTool.WallItem) ||
                 (type == BuildCategory.DeskItems && IsAccessory && (allowedSurfaces & SurfaceType.Desk) != 0) ||
                 (type == BuildCategory.FloorProps && tool == BuildTool.Prop && !IsAccessory) ||
                 (type == BuildCategory.Bookshelves && (propKind == FurnitureKind.Bookshelf || propKind == FurnitureKind.MangaRack)) ||
                 (type == BuildCategory.WaterCoolers && propKind == FurnitureKind.WaterCooler) ||
                 (type == BuildCategory.Bins && propKind == FurnitureKind.Bin));
        }

        [Serializable]
        public struct Controls
        {
            public Texture2D tab, activeTab, primary, secondary, card;
        }

        public Texture2D thumbnails, decorThumbnails, propThumbnails, symbols;
        public Controls[] decades;
        public Entry[] items;
        public Entry[] structure;
    }

    public sealed class BuildFilter
    {
        public static readonly string[] Rooms = { "All rooms", "Office", "Research room", "Meeting room",
            "Staff room", "Kitchen", "Dining hall", "Bathroom", "Library", "Reception" };
        public static readonly string[] Categories = { "All items", "Desks & tables", "Seating", "Equipment",
            "Storage", "Desk items", "Plants", "Rugs", "Wall art", "Appliances", "Fixtures", "Accessories", "All wall items",
            "Bookshelves", "Water coolers", "Bins", "Floor props" };
        readonly BuildCatalogue.Entry[] items;
        readonly List<BuildCatalogue.Entry> results = new List<BuildCatalogue.Entry>();
        public IReadOnlyList<BuildCatalogue.Entry> Results => results;
        public int RoomIndex { get; private set; }
        public BuildCategory Type { get; private set; }
        public readonly int[] RoomCounts = new int[Rooms.Length];
        public readonly int[] TypeCounts = new int[Categories.Length];

        static BuildRoom Room(int i) => i == 0 ? BuildRoom.All : (BuildRoom)(1 << (i - 1));

        public BuildFilter(BuildCatalogue.Entry[] items)
        {
            this.items = items;
            for (int i = 0; i < Rooms.Length; i++)
                foreach (var item in items)
                    if (item.Matches(Room(i), BuildCategory.All)) RoomCounts[i]++;
            SetRoom(0);
        }

        public void SetRoom(int index)
        {
            RoomIndex = index;
            Array.Clear(TypeCounts, 0, TypeCounts.Length);
            // Count with the same rules as the results, including overlapping filters.
            var room = Room(index);
            foreach (var item in items)
                for (int i = 0; i < TypeCounts.Length; i++)
                    if (item.Matches(room, (BuildCategory)i)) TypeCounts[i]++;
            SetType(TypeCounts[(int)Type] > 0 ? Type : BuildCategory.All);
        }

        public void SetType(BuildCategory type)
        {
            Type = type;
            results.Clear();
            // Prioritize the room's own equipment, then append shared decorations in catalogue order.
            var room = Room(RoomIndex);
            foreach (var item in items)
                if (item.Matches(room, type) && (RoomIndex == 0 || item.rooms != BuildRoom.All))
                    results.Add(item);
            if (RoomIndex == 0) return;
            foreach (var item in items)
                if (item.rooms == BuildRoom.All && item.Matches(room, type)) results.Add(item);
        }
    }
}
