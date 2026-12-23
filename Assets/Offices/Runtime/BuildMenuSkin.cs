using MyMangaPublisher.Gameplay;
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
        internal readonly Font BuildFont;
        readonly GUIContent content = new GUIContent();
        GUIStyle label;
        Texture2D playSymbol, passionIcon, burningPassionIcon, buildSide, buildEdge;
        public static readonly Color BuildYellow = new Color(1f, .89f, .44f);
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
            BuildFont = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Verdana", "Arial", "Liberation Sans" }, 17);
            mono = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Courier New", "Liberation Mono" }, 14);
        }

        public void Dispose()
        {
            if (buildSide != null) Object.Destroy(buildSide);
            if (buildEdge != null) Object.Destroy(buildEdge);
            if (playSymbol != null) Object.Destroy(playSymbol);
            foreach (var ring in qualityRings.Values) Object.Destroy(ring);
            if (passionIcon != null) Object.Destroy(passionIcon);
            if (burningPassionIcon != null) Object.Destroy(burningPassionIcon);
            if (face != null) Object.Destroy(face);
            if (BuildFont != null) Object.Destroy(BuildFont);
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

        GUIStyle scrollHandle;

        // Measure in rows so resizing keeps the same notices visible.
        public float ScrollRows(Rect view,float offset,int count,int visible,float scale)
        {
            if (count<=visible) return 0;
            float limit=count-visible;
            var ev=Event.current;
            if (GUI.enabled && view.Contains(ev.mousePosition) && ev.type==EventType.ScrollWheel && ev.delta.y!=0)
            {
                offset+=Mathf.Sign(ev.delta.y);
                ev.Use();
            }

            // Keep the full grab area even though only a narrow track is painted.
            var hit=new Rect(view.xMax-18*scale,view.y,18*scale,view.height);
            float height=Mathf.Max(15*scale,hit.height*visible/count);
            scrollHandle ??= new GUIStyle(GUIStyle.none);
            scrollHandle.fixedHeight=height;
            scrollHandle.fixedWidth=hit.width;
            // Keep the thumb visible behind a dialog without claiming a control ID.
            offset=Mathf.Clamp(offset,0,limit);
            if (GUI.enabled) offset=GUI.VerticalSlider(hit,offset,0,limit,GUIStyle.none,scrollHandle);
            float center=hit.center.x;
            var track=new Rect(center-2*scale,hit.y,4*scale,hit.height);
            var thumb=new Rect(center-5*scale,hit.y+(hit.height-height)*offset/limit,10*scale,height);
            Color color=PaperStyle ? Tab : (Card.grayscale<.45f ? Trim : Tab);
            Box(track,Color.Lerp(Card,PaperStyle ? Trim : Edge,.75f),2*scale);
            Box(thumb,hit.Contains(ev.mousePosition) ? Color.Lerp(color,Ink,.3f) : color,5*scale);
            for (int i=-1;i<=1;i+=2)
                Box(new Rect(center-2.5f*scale,thumb.center.y+(i*1.5f-.5f)*scale,5*scale,scale),
                    PaperStyle ? Trim : Card);
            return offset;
        }

        // Repeat a single column of the menu's dot pattern along each edge.
        // Transpose the same samples for the sides. The long axis fades inward.
        const int DotPitch = 12, DotRows = 6;
        void MakeBuildEdges()
        {
            const int depth = DotPitch * DotRows;
            buildEdge = new Texture2D(DotPitch, depth, TextureFormat.RGBA32, false)
            {
                wrapModeU = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            buildSide = new Texture2D(depth, DotPitch, TextureFormat.RGBA32, false)
            {
                wrapModeU = TextureWrapMode.Clamp, wrapModeV = TextureWrapMode.Repeat,
                hideFlags = HideFlags.HideAndDontSave
            };
            for (int y = 0; y < depth; y++)
            for (int x = 0; x < DotPitch; x++)
            {
                float fade = 1 - (y + .5f) / depth;
                float dx = x + .5f - DotPitch / 2;
                float dy = y % DotPitch + .5f - DotPitch / 2;
                float dot = Mathf.Clamp01(2.8f - Mathf.Sqrt(dx*dx + dy*dy));
                var color = new Color(1, 1, 1, .20f*fade*fade + .76f*fade*dot);
                buildEdge.SetPixel(x, y, color);
                buildSide.SetPixel(y, x, color);
            }
            buildEdge.Apply(false, true);
            buildSide.Apply(false, true);
        }

        public void DrawBuildFrame(BuildMenuLayout layout)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (buildEdge == null) MakeBuildEdges();
            float w = layout.Width, h = layout.Height, s = layout.Scale;
            float stroke = Mathf.Max(2, Mathf.Round(3*s));
            float pitch = Mathf.Max(4, Mathf.Round(6*s));
            float depth = pitch * DotRows;
            float across = w - 2*stroke, down = h - 2*stroke;
            float columns = Mathf.Round(across / pitch), rows = Mathf.Round(down / pitch);
            Slice(new Rect(stroke,stroke,across,depth), buildEdge, new Rect(0,1,columns,-1), BuildYellow);
            Slice(new Rect(stroke,h-stroke-depth,across,depth), buildEdge, new Rect(0,0,columns,1), BuildYellow);
            Slice(new Rect(stroke,stroke,depth,down), buildSide, new Rect(0,0,1,rows), BuildYellow);
            Slice(new Rect(w-stroke-depth,stroke,depth,down), buildSide, new Rect(1,0,-1,rows), BuildYellow);
            Box(new Rect(0,0,w,stroke), BuildYellow);
            Box(new Rect(0,h-stroke,w,stroke), BuildYellow);
            Box(new Rect(0,stroke,stroke,down), BuildYellow);
            Box(new Rect(w-stroke,stroke,stroke,down), BuildYellow);

            // A close outline keeps the gold letters readable over both snow and grass.
            float weight = Mathf.Max(1, Mathf.Round(s));
            var ink = new Color(.12f, .10f, .05f, .90f);
            void Caption(float x, float y, Color color)
            {
                var rect = new Rect(w-114*s+x*weight, h-49*s+y*weight, 96*s, 37*s);
                Text(rect, "Build", 28*s, color, false, TextAnchor.MiddleRight, true);
            }
            Caption(-1, 0, ink);
            Caption(0, -1, ink);
            Caption(2, 0, ink);
            Caption(1, 2, ink);
            Caption(0, 0, BuildYellow);
            Caption(1, 0, BuildYellow);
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

        // Rasterize each percentage once to avoid drawing many tiny aliased line segments per pitch.
        readonly System.Collections.Generic.Dictionary<int,Texture2D> qualityRings=new();
        public void QualityRing(Rect area,int score,Color tone)
        {
            if (score<=0 || Event.current.type!=EventType.Repaint) return;
            if (!qualityRings.TryGetValue(score,out var ring))
            {
                const int size=32;
                ring=new Texture2D(size,size,TextureFormat.RGBA32,true) { wrapMode=TextureWrapMode.Clamp };
                for (int y=0;y<size;y++)
                for (int x=0;x<size;x++)
                {
                    float dx=x+.5f-size/2,dy=y+.5f-size/2;
                    float progress=Mathf.Repeat(Mathf.Atan2(dx,dy)/(2*Mathf.PI),1);
                    float alpha=Mathf.Clamp01(3-Mathf.Abs(Mathf.Sqrt(dx*dx+dy*dy)-13.5f));
                    ring.SetPixel(x,y,new Color(1,1,1,progress<score*.01f ? alpha : 0));
                }
                ring.Apply(true,true);
                qualityRings.Add(score,ring);
            }
            Texture(area,ring,tone);
        }

        public void SkillLabel(Rect area, string name, float size, Color ink, Passion passion, bool leading=false)
        {
            if (Event.current.type != EventType.Repaint) return;
            bool burning = passion == Passion.BurningPassion;
            bool show = burning || passion == Passion.Passion;
            float side = burning ? size : size * .86f;
            float gap = size * .24f;
            float left=area.x;
            if (show && leading) area.xMin+=side+gap;
            else if (show) area.width-=side+gap;
            Text(area, name, size, ink, false, TextAnchor.MiddleLeft, leading);
            if (!show) return;
            ref var icon = ref (burning ? ref burningPassionIcon : ref passionIcon);
            if (icon == null) icon = FlameOutline(burning);
            if (!leading) left = area.x + Mathf.Min(area.width, label.CalcSize(content).x) + gap;
            Texture(new Rect(left,area.center.y-side/2,side,side), icon,
                leading ? ink : burning ? new Color32(207,65,31,255) : new Color32(239,145,25,255));
        }

        // Cache both outlines across the roster and publishing cards.
        static Texture2D FlameOutline(bool burning)
        {
            Vector2[] path = burning ? new Vector2[] {
                new(12,22), new(8,21.4f), new(5,19), new(3.5f,15), new(4,8), new(8,12),
                new(10,8), new(10.5f,2), new(14,5.5f), new(16,11), new(20,7),
                new(20.5f,14), new(19,18.5f), new(16,21), new(12,22)
            } : new Vector2[] {
                new(12,22), new(8,21), new(5.5f,18), new(5,14), new(6,11), new(9.5f,6),
                new(10,2), new(15,6), new(18,11), new(19,15), new(18,18.5f), new(15,21), new(12,22)
            };
            const int size = 48;
            var icon = new Texture2D(size, size, TextureFormat.RGBA32, true)
                { name = burning ? "Burning passion" : "Passion", wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var point = new Vector2((x + .5f)/2, (size - y - .5f)/2);
                float distance = 24;
                for (int i = 1; i < path.Length; i++)
                {
                    var start = path[i-1];
                    var step = path[i] - start;
                    float t = Mathf.Clamp01(Vector2.Dot(point - start, step) / step.sqrMagnitude);
                    distance = Mathf.Min(distance, Vector2.Distance(point, start + step*t));
                }
                icon.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(2.6f - 2*distance)));
            }
            icon.Apply(true, true);
            return icon;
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

        // Fit dashboard titles in the current decade's font, including single long words.
        readonly System.Collections.Generic.Dictionary<(string,int,int,bool),string> fittedTitles = new();
        public string FitTitle(string value, float width, float size, bool wrap)
        {
            int pixels=Mathf.FloorToInt(width);
            int fontSize=Mathf.Max(8,Mathf.RoundToInt(size));
            var key=(value,pixels,fontSize,wrap);
            if (fittedTitles.TryGetValue(key,out string fitted)) return fitted;
            if (fittedTitles.Count>=64) fittedTitles.Clear();
            return fittedTitles[key]=MeasureTitle(value,pixels,fontSize,wrap);
        }

        string MeasureTitle(string value, float width, int fontSize, bool wrap)
        {
            int Fit(string text, float available)
            {
                int lo=0, hi=text.Length;
                while (lo<hi)
                {
                    int mid=(lo+hi+1)/2;
                    content.text=text.Substring(0,mid);
                    if (label.CalcSize(content).x<=available) lo=mid;
                    else hi=mid-1;
                }
                return lo;
            }
            label ??= new GUIStyle(GUIStyle.none) { clipping = TextClipping.Clip };
            label.font = face;
            label.fontStyle = FontStyle.Bold;
            label.fontSize = fontSize;
            content.text = value;
            if (label.CalcSize(content).x <= width) return value;
            if (!wrap)
            {
                content.text = "â€¦";
                int end = Fit(value, width - label.CalcSize(content).x);
                if (end > 0 && char.IsHighSurrogate(value[end-1])) end--;
                return value.Substring(0, end).TrimEnd() + "â€¦";
            }
            var lines = new System.Text.StringBuilder();
            while (value.Length > 0)
            {
                int count = Mathf.Max(1, Fit(value, width));
                if (count >= value.Length) break;
                int space = value.LastIndexOf(' ', count);
                if (space > 0) count = space;
                if (count > 1 && char.IsHighSurrogate(value[count-1])) count--;
                lines.Append(value, 0, count).Append('\n');
                value = value.Substring(count).TrimStart();
            }
            return lines.Append(value).ToString();
        }

        internal void BuildText(Rect r, string value, float size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter, bool bold = true) =>
            Text(r, value, size, color, false, anchor, bold, font: BuildFont);

        public void Text(Rect r, string value, float size, Color color, bool code = false,
            TextAnchor anchor = TextAnchor.MiddleCenter, bool bold = true, bool wrap = false, Font font = null)
        {
            if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(value)) return;
            if (label == null) label = new GUIStyle(GUIStyle.none) { clipping = TextClipping.Clip };
            label.font = font != null ? font : code ? mono : face;
            label.alignment = anchor;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.normal.textColor = color;
            label.fontSize = Mathf.Max(8, Mathf.RoundToInt(size));
            content.text = value;
            label.wordWrap = wrap;
            float width = wrap ? r.width : label.CalcSize(content).x;
            if (width > r.width) label.fontSize = Mathf.Max(7, Mathf.FloorToInt(label.fontSize * r.width / width));
            var old = GUI.contentColor;
            GUI.contentColor = Color.white;
            GUI.Label(r, content, label);
            GUI.contentColor = old;
        }
    }
}
