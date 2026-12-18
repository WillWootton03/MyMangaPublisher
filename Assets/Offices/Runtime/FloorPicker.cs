using UnityEngine;

namespace MyMangaPublisher.Offices
{
    internal sealed class FloorPicker
    {
        static readonly Color Mint = new Color32(134, 226, 196, 255);
        static readonly Color Ink = new Color32(20, 46, 53, 255);
        static readonly Color Tab = new Color32(51, 85, 94, 255);
        static readonly Color Hot = new Color32(70, 117, 122, 255);

        readonly FloorPalette palette;
        GUIStyle text;
        int pattern, color;
        public bool Open { get; set; }
        public FloorFinish Finish => new FloorFinish((byte)(pattern + 1), (byte)color);
        public string PatternName => palette.patterns[pattern].label;
        public string ColorName => palette.colors[color].label;

        public FloorPicker(FloorPalette palette) => this.palette = palette;

        // Use the same pixel rectangle for IMGUI and for excluding pointer input from the floor.
        static Rect Panel
        {
            get
            {
                float width = Mathf.Min(380, Mathf.Min(Screen.width - 16, Screen.height * 1.52f));
                float center = Screen.width * .5f + OfficeGridPreview.ButtonWidth;
                float bottom = OfficeGridPreview.ButtonTop - 8;
                return new Rect(Mathf.Clamp(center - width * .5f, 8, Screen.width - width - 8),
                    bottom - width * .5f, width, width * .5f);
            }
        }

        public bool Covers(Vector3 mouse) =>
            Open && Panel.Contains(new Vector2(mouse.x, Screen.height - mouse.y));

        static void Box(Rect rect, Color fill, float radius) =>
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, fill, 0, radius);

        static bool Click(Rect rect) => GUI.Button(rect, GUIContent.none, GUIStyle.none);

        void Label(Rect rect, string value, Color ink, TextAnchor align = TextAnchor.MiddleCenter)
        {
            text.alignment = align;
            text.normal.textColor = ink;
            GUI.Label(rect, value, text);
        }

        public void Draw()
        {
            if (!Open) return;
            var panel = Panel;
            float s = panel.width / 380;
            Rect R(float x, float y, float width, float height) =>
                new Rect(x * s, y * s, width * s, height * s);
            if (text == null) text = new GUIStyle(GUI.skin.label) { padding = new RectOffset() };
            text.fontSize = Mathf.Max(10, Mathf.RoundToInt(14 * s));
            GUI.BeginGroup(panel);
            var pointer = Event.current.mousePosition;
            Box(R(0, 0, 380, 190), Hot, 10);
            Box(R(1, 1, 378, 188), Ink, 9);

            int count = palette.PatternsPerCategory;
            float tabWidth = 360f / palette.categories.Length;
            for (int i = 0; i < palette.categories.Length; i++)
            {
                var rect = R(12 + tabWidth * i, 12, tabWidth - 4, 30);
                bool chosen = pattern / count == i;
                Box(rect, chosen ? Mint : rect.Contains(pointer) ? Hot : Tab, 5);
                Label(rect, palette.categories[i], chosen ? Ink : Color.white);
                if (Click(rect) && !chosen) pattern = i * count;
            }

            int first = (pattern / count) * count;
            int sample = pattern;
            float step = 360f / count;
            for (int i = 0; i < count; i++)
            {
                int index = first + i;
                var rect = R(12 + step * i, 51, step - 4, 58);
                bool hover = rect.Contains(pointer);
                if (hover) sample = index;
                Box(rect, pattern == index ? Mint : hover ? Color.white : Tab, 4);
                GUI.DrawTexture(R(15 + step * i, 54, step - 10, 52), palette.TextureAt(index), ScaleMode.ScaleAndCrop);
                if (Click(rect)) pattern = index;
            }

            var original = R(12, 144, 90, 34);
            int shade = original.Contains(pointer) ? 0 : color;
            Box(original, color == 0 ? Mint : original.Contains(pointer) ? Hot : Tab, 5);
            Label(original, palette.colors[0].label, color == 0 ? Ink : Color.white);
            if (Click(original)) SelectColor(0);
            float pitch = 264f / (palette.colors.Length - 1);
            for (int i = 1; i < palette.colors.Length; i++)
            {
                float x = 106 + pitch * (i - 1);
                var rect = R(x, 144, pitch - 4, 34);
                bool hover = rect.Contains(pointer);
                if (hover) shade = i;
                Box(rect, i == color ? Mint : hover ? Color.white : Tab, 6);
                Box(R(x + 3, 147, pitch - 10, 28), palette.colors[i].color, 4);
                if (Click(rect)) SelectColor(i);
            }
            Label(R(13, 110, 260, 32), palette.patterns[sample].label, Color.white, TextAnchor.MiddleLeft);
            Label(R(277, 110, 90, 32), palette.colors[shade].label, Mint, TextAnchor.MiddleRight);
            GUI.EndGroup();
        }

        void SelectColor(int index)
        {
            color = index;
            Open = false;
        }
    }
}
