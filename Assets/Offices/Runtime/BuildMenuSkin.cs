using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Keep typography, chrome and icon drawing independent of placement and filtering.
    internal sealed class BuildMenuSkin
    {
        internal enum Icon { Nib, Chair, Room, Roller, Box, Up, Left, Right, Close, Move, Check, Lock, Rotate, Undo, Redo, Hammer, View, Walls }
        public readonly Color Paper, Ink, Head, Accent, Edge, Tab, Hover, AccentText, Card, Trim;
        readonly BuildCatalogue art;
        readonly BuildCatalogue.Controls controls;
        readonly int index;
        readonly Font face, mono;
        readonly GUIContent content = new GUIContent();
        GUIStyle label;
        Texture2D playSymbol;
        public bool PaperStyle => index == 0;
        public float Radius => index == 1 ? 0 : index == 4 ? 9 : 4;

        public BuildMenuSkin(BuildCatalogue art, BuildDecade decade)
        {
            this.art = art;
            index = Mathf.Clamp(((int)decade - 1980) / 10, 0, 4);
            controls = art.decades[index];
            Color C(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }
            // Match the launch screens from the manila folder through the dark 2020s desktop.
            var palette = index switch
            {
                1 => new[] { "cacdd2","151b36","ffffff","242687","555a72","222872","dadff9","ffffff","f4f4fa","87f3e4" },
                2 => new[] { "dbeafe","123164","ffffff","39790e","719ccd","2561c7","e2f3ff","ffffff","ffffff","c7e8ff" },
                3 => new[] { "eef4f6","173247","ffffff","bd3339","91a9b5","24404f","d6eff1","ffffff","ffffff","8ad8d3" },
                4 => new[] { "1b1c30","f7f5ff","fcfaff","c6acfe","565476","30314b","403b5d","202039","25263e","8be2cc" },
                _ => new[] { "fff8e7","233337","fff1c9","b33524","ae8d5e","284849","ffe5b3","fff8e7","fffaf0","e9bc73" }
            };
            Paper = C(palette[0]); Ink = C(palette[1]); Head = C(palette[2]); Accent = C(palette[3]);
            Edge = C(palette[4]); Tab = C(palette[5]); Hover = C(palette[6]); AccentText = C(palette[7]);
            Card = C(palette[8]); Trim = C(palette[9]);
            face = Font.CreateDynamicFontFromOSFont(PaperStyle
                ? new[] { "Georgia", "Times New Roman", "Liberation Serif" }
                : new[] { "Segoe UI", "Verdana", "Arial" }, 16);
            mono = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Courier New", "Liberation Mono" }, 14);
        }

        public void Dispose()
        {
            if (playSymbol != null) Object.Destroy(playSymbol);
            if (face != null) Object.Destroy(face);
            if (mono != null) Object.Destroy(mono);
        }

        public static void Box(Rect r, Color color, float radius = 0)
        {
            if (Event.current.type == EventType.Repaint)
                GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, radius);
        }

        // Round the outside once. At fractional scales separately rounded fills can erase one edge.
        public static void FramedBox(Rect rect, Color edge, Color fill, float thickness, float radius)
        {
            if (Event.current.type != EventType.Repaint) return;
            var outer = Rect.MinMaxRect(Mathf.Round(rect.xMin), Mathf.Round(rect.yMin),
                Mathf.Round(rect.xMax), Mathf.Round(rect.yMax));
            float inset = Mathf.Max(1,Mathf.Round(thickness));
            Box(outer,edge,radius);
            Box(Inset(outer,inset),fill,Mathf.Max(0,radius-inset));
        }

        public void Monogram(Rect area, string first, string second)
        {
            if (second == null) { Text(area,first,area.height*.5f,Trim); return; }
            // Measure both glyphs in the current decade's typeface and align their baselines.
            label ??= new GUIStyle(GUIStyle.none) { clipping = TextClipping.Clip };
            label.font = face;
            label.fontStyle = FontStyle.Bold;
            int size = Mathf.Max(8,Mathf.RoundToInt(area.height*.5f));
            int small = Mathf.RoundToInt(size*.75f);
            label.fontSize = size;
            content.text = first;
            float left = label.CalcSize(content).x;
            label.fontSize = small;
            content.text = second;
            float right = label.CalcSize(content).x;
            float split = Mathf.Round(area.center.x+(left-right)*.5f);
            var a = area;
            a.xMax = split;
            var b = area;
            b.xMin = split;
            b.y += Mathf.Round((size-small)*.4f);
            Text(a,first,size,Trim,false,TextAnchor.MiddleRight);
            Text(b,second,small,Trim,false,TextAnchor.MiddleLeft);
        }

        public static Rect Inset(Rect r, float n) => new Rect(r.x+n, r.y+n, r.width-2*n, r.height-2*n);

        public static void Texture(Rect r, Texture texture, Color color)
        {
            if (Event.current.type == EventType.Repaint && texture != null)
                GUI.DrawTexture(r, texture, ScaleMode.StretchToFill, true, 0, color, 0, 0);
        }

        static void Slice(Rect r, Texture sheet, Rect uv, Color tint)
        {
            if (Event.current.type != EventType.Repaint) return;
            var previous = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(r, sheet, uv);
            GUI.color = previous;
        }

        // A single mirrored triangle avoids depending on media glyphs in system fonts.
        public void PlaySymbol(Rect r, bool reverse, Color color)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (playSymbol == null)
            {
                const int size = 32;
                playSymbol = new Texture2D(size, size, TextureFormat.RGBA32, true)
                    { name = "Playback triangle", wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    int width = size - Mathf.Abs(2*y + 1 - size);
                    playSymbol.SetPixel(x, y, new Color(1, 1, 1, x < width ? 1 : 0));
                }
                playSymbol.Apply(true, true);
            }
            Slice(r, playSymbol, reverse ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1), color);
        }

        public void Symbol(Rect r, Icon id, Color color) =>
            Slice(r, art.symbols, new Rect((int)id / 32f, .875f, 1f/32, .125f), color);

        public void Thumbnail(Rect r, int slot)
        {
            if (slot >= 1881)
            {
                int index = slot - 1881;
                const int columns = 14, rows = 10;
                Slice(r, art.architectureThumbnails, new Rect(index % columns / (float)columns,
                    1 - (index / columns + 1f) / rows, 1f / columns, 1f / rows), Color.white);
                return;
            }
            if (slot >= 1321)
            {
                int index = slot - 1321;
                const int columns = 20, rows = 28;
                Slice(r, art.bathroomThumbnails, new Rect(index % columns / (float)columns,
                    1 - (index / columns + 1f) / rows, 1f / columns, 1f / rows), Color.white);
                return;
            }
            if (slot >= 960)
            {
                int index = slot - 960;
                const int columns = 16, rows = 23;
                Slice(r, art.kitchenThumbnails, new Rect(index % columns / (float)columns,
                    1 - (index / columns + 1f) / rows, 1f / columns, 1f / rows), Color.white);
                return;
            }
            if (slot >= 936)
            {
                int index = slot - 936;
                Slice(r, art.diningThumbnails, new Rect(index % 8 / 8f, 1 - (index / 8 + 1) / 3f,
                    1f / 8, 1f / 3), Color.white);
                return;
            }
            if (slot >= 576)
            {
                int index = slot - 576;
                Slice(r, art.loungeThumbnails, new Rect(index % 20 / 20f, 1 - (index / 20 + 1) / 18f,
                    1f / 20, 1f / 18), Color.white);
                return;
            }
            if (slot >= 320)
            {
                int index = slot - 320;
                Slice(r, art.stationThumbnails, new Rect(index % 16 / 16f, 1 - (index / 16 + 1) / 16f,
                    1f / 16, 1f / 16), Color.white);
                return;
            }
            var sheet = slot >= 192 ? art.propThumbnails : slot >= 64 ? art.decorThumbnails : art.thumbnails;
            float height = slot < 64 ? 1f / 8 : 1f / 16;
            if (slot >= 64) slot = (slot - 64) % 128;
            Slice(r, sheet,
                new Rect(slot % 8 * .125f, 1 - (slot / 8 + 1) * height, .125f, height), Color.white);
        }

        public void Banner(Rect r) =>
            Slice(r, art.symbols, new Rect(0, 1 - (80 * (index + 2) - 1) / 512f, 1, 78f / 512), Color.white);

        public Color TabFace(Rect r, bool active, bool hot)
        {
            if (PaperStyle)
            {
                Slice(r, art.symbols, new Rect(1200f/2048, .875f, .125f, .125f),
                    active ? Trim : hot ? new Color32(64,99,98,255) : Tab);
                if (active) Box(new Rect(r.x + 12, r.yMax - 4, r.width - 34, 2), Accent);
                return active ? new Color32(85,53,28,255) : Head;
            }
            Texture(r, active ? controls.activeTab : controls.tab, hot ? new Color(.85f,1,1) : Color.white);
            return active || index >= 3 ? Head : Ink;
        }

        public void CardFace(Rect r, bool hot, bool selected, bool button = false)
        {
            float radius = Radius;
            if (!PaperStyle && !hot && !selected)
            {
                Texture(r, button ? controls.secondary : controls.card, Color.white);
                return;
            }
            var border = selected ? Accent : Edge;
            Box(new Rect(r.x, r.y+2, r.width, r.height), Color.Lerp(border, Color.black, .24f), radius);
            Box(r, border, radius);
            Box(Inset(r, selected ? 2.5f : 1), hot || selected ? Hover : Card, radius * .8f);
        }

        public void Primary(Rect r, bool hot)
        {
            if (!PaperStyle && !hot) Texture(r, controls.primary, Color.white);
            else Box(r, hot ? Color.Lerp(Accent, Color.white, .14f) : Accent, Radius);
        }

        public void Text(Rect r, string value, float size, Color color, bool code = false,
            TextAnchor anchor = TextAnchor.MiddleCenter, bool bold = true)
        {
            if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(value)) return;
            if (label == null) label = new GUIStyle(GUIStyle.none) { clipping = TextClipping.Clip };
            label.font = code ? mono : face;
            label.alignment = anchor;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.normal.textColor = color;
            label.fontSize = Mathf.Max(8, Mathf.RoundToInt(size));
            content.text = value;
            float width = label.CalcSize(content).x;
            if (width > r.width) label.fontSize = Mathf.Max(7, Mathf.FloorToInt(label.fontSize * r.width / width));
            var old = GUI.contentColor;
            GUI.contentColor = Color.white;
            GUI.Label(r, content, label);
            GUI.contentColor = old;
        }
    }
}
