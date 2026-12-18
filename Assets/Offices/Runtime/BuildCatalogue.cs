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

    public enum BuildTool { Preview, Desk, Chair, Computer, Move, Room, Door, Window, Floor, WallPaint, Rug, WallItem }

    [Flags]
    public enum BuildRoom
    {
        All = 0, Office = 1, Research = 2, Meeting = 4, Staff = 8, Kitchen = 16,
        Dining = 32, Bathroom = 64, Library = 128, Reception = 256
    }

    public enum BuildCategory
    {
        All, Tables, Seating, Equipment, Storage, DeskItems, Plants, Rugs, WallArt, Appliances, Fixtures, Accessories, WallItems
    }

    // Catalogue filters describe where to look for a card. The grid still validates every placement.
    public sealed class BuildCatalogue : ScriptableObject
    {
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
            // Rugs use the full rectangle. Wall items use only its width.
            public Vector2Int size;

            public bool Matches(BuildRoom room, BuildCategory type) =>
                (room == BuildRoom.All || rooms == BuildRoom.All || (rooms & room) != 0) &&
                (type == BuildCategory.All || category == type ||
                 (type == BuildCategory.WallItems && tool == BuildTool.WallItem));
        }

        [Serializable]
        public struct Controls
        {
            public Texture2D tab, activeTab, primary, secondary, card;
        }

        public Texture2D thumbnails, decorThumbnails, symbols;
        public Controls[] decades;
        public Entry[] items;
        public Entry[] structure;
    }

    public sealed class BuildFilter
    {
        public static readonly string[] Rooms = { "All rooms", "Office", "Research room", "Meeting room",
            "Staff room", "Kitchen", "Dining hall", "Bathroom", "Library", "Reception" };
        public static readonly string[] Categories = { "All items", "Desks & tables", "Seating", "Equipment",
            "Storage", "Desk items", "Plants", "Rugs", "Wall art", "Appliances", "Fixtures", "Accessories", "All wall items" };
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
            foreach (var item in items)
            {
                if (!item.Matches(Room(index), BuildCategory.All)) continue;
                TypeCounts[0]++;
                TypeCounts[(int)item.category]++;
                if (item.tool == BuildTool.WallItem) TypeCounts[(int)BuildCategory.WallItems]++;
            }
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
