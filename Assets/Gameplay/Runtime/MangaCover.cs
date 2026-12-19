using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    // Backdrop Studio coordinates. Store the composition, never a bitmap or Unity object per title.
    [Serializable]
    public sealed class MangaCover
    {
        public Genre palette;
        public int background = 4, titleBand;
        public List<CoverLayer> layers = new();

        public MangaCover Copy()
        {
            var copy = new MangaCover { palette=palette, background=background, titleBand=titleBand };
            foreach (var layer in layers) copy.layers.Add(layer.Copy());
            return copy;
        }
    }

    [Serializable]
    public sealed class CoverLayer
    {
        public string id;
        public float x, y, w, h, rot;
        public bool flip;
        public int[] slots;

        public CoverLayer Copy()
        {
            var copy = (CoverLayer)MemberwiseClone();
            copy.slots = (int[])slots.Clone();
            return copy;
        }
    }
}
