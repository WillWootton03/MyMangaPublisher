using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // The palette references the imported grid materials so the picker and floor use
    // the same textures in the editor and in a build. Pattern IDs are one-based.
    public sealed class FloorPalette : ScriptableObject
    {
        [System.Serializable]
        public struct Pattern
        {
            public string label;
            public Material material;
        }

        [System.Serializable]
        public struct Swatch
        {
            public string label;
            public Color color;
        }

        // One-based pattern IDs, original tint. Defaults do not count as player paint.
        public static readonly FloorFinish BaseFloor = new(1, 0); // 1980s Plum Plaid
        public static readonly FloorFinish BaseWall = new(1, 0);  // Wallpaper

        public string[] categories;
        public Pattern[] patterns;
        public Pattern[] walls;
        public Swatch[] colors;

        public int PatternsPerCategory => patterns.Length / categories.Length;
        public Texture2D TextureAt(int index) => (Texture2D)patterns[index].material.mainTexture;
    }
}
