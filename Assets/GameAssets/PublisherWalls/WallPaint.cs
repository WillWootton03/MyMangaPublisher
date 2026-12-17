using UnityEngine;

namespace MyMangaPublisher.Walls
{
    /// <summary>Assign a finish and paint a single renderer slot without duplicating materials.</summary>
    public static class WallPaint
    {
        static readonly int Tint = Shader.PropertyToID("_Color");
        static readonly int Grout = Shader.PropertyToID("_GroutColor");

        public static void Apply(Renderer wall, Material finish, Color color, Color? grout = null, int slot = 0)
        {
            if (wall == null || finish == null) throw new System.ArgumentNullException(wall == null ? nameof(wall) : nameof(finish));
            var slots = wall.sharedMaterials;
            if (slot < 0 || slot >= slots.Length) throw new System.ArgumentOutOfRangeException(nameof(slot));
            if (!finish.HasProperty(Tint) || !finish.HasProperty(Grout))
                throw new System.ArgumentException("Choose a PublisherWalls material.", nameof(finish));
            if (slots[slot] != finish)
            {
                slots[slot] = finish;
                wall.sharedMaterials = slots;
            }
            var properties = new MaterialPropertyBlock();
            wall.GetPropertyBlock(properties, slot);
            properties.SetColor(Tint, color);
            properties.SetColor(Grout, grout ?? finish.GetColor(Grout));
            wall.SetPropertyBlock(properties, slot);
        }
    }
}
