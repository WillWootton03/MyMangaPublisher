using System.Collections.Generic;
using MyMangaPublisher.Gameplay;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // A separate canvas clips flipped and rotated layers before IMGUI draws the page.
    // Keep only the visible thumbnails and the current draft, never one texture per saved title.
    internal sealed class CoverRenderer
    {
        readonly Dictionary<MangaCover,RenderTexture> previews = new();

        bool dirty = true;
        public void Invalidate() => dirty = true;

        public void Clear()
        {
            foreach (var texture in previews.Values) RenderTexture.ReleaseTemporary(texture);
            previews.Clear();
        }

        public RenderTexture Render(CoverLibrary library, MangaCover cover, bool fullSize, int selected)
        {
            int width = fullSize ? 600 : 96;
            if (!previews.TryGetValue(cover,out var target) || !target.IsCreated() || target.width!=width)
            {
                if (previews.Count>=8 || target!=null) Clear();
                target = RenderTexture.GetTemporary(width,width*3/2,0,RenderTextureFormat.ARGB32);
                target.filterMode = FilterMode.Bilinear;
                previews.Add(cover,target);
            }
            else if (!fullSize || !dirty) return target;
            if (fullSize) dirty = false;

            var previous = RenderTexture.active;
            RenderTexture.active = target;
            GL.PushMatrix();
            try
            {
                GL.LoadPixelMatrix(0,600,900,0);
                Color[] colors = library.palettes[(int)cover.palette].colors;
                GL.Clear(false,true,colors[cover.background]);
                // Draw the selected frame above every layer, even when the artwork sits behind another.
                int count = cover.layers.Count;
                for (int i=0; i<count+(selected>=0 ? 1 : 0); i++)
                {
                    var item = cover.layers[i==count ? selected : i];
                    var art = library.Art(item.id);
                    var rect = new Rect(-item.w/2,-item.h/2,item.w,item.h);
                    var center = new Vector3(item.x+item.w/2,item.y+item.h/2,0);
                    GL.PushMatrix();
                    try
                    {
                        GL.MultMatrix(Matrix4x4.TRS(center,Quaternion.Euler(0,0,item.rot),new Vector3(item.flip ? -1 : 1,1,1)));
                        if (i<count)
                        {
                            for (int part=0;part<art.masks.Length;part++)
                                Paint(rect,art.masks[part].asset,colors[item.slots[part]]);
                        }
                        else
                        {
                            Paint(new Rect(rect.x,rect.y,item.w,2),Texture2D.whiteTexture,Color.white);
                            Paint(new Rect(rect.x,rect.yMax-2,item.w,2),Texture2D.whiteTexture,Color.white);
                            Paint(new Rect(rect.x,rect.y,2,item.h),Texture2D.whiteTexture,Color.white);
                            Paint(new Rect(rect.xMax-2,rect.y,2,item.h),Texture2D.whiteTexture,Color.white);
                        }
                    }
                    finally { GL.PopMatrix(); }
                }
            }
            finally
            {
                GL.PopMatrix();
                RenderTexture.active = previous;
            }
            return target;
        }

        // Unity's built-in DrawTexture material doubles the vertex color.
        static void Paint(Rect rect, Texture texture, Color tint) =>
            Graphics.DrawTexture(rect,texture,new Rect(0,0,1,1),0,0,0,0,tint*.5f);
    }
}
