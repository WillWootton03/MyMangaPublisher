using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    // Share the current decade's palette, typefaces and controls with the office HUD.
    internal sealed partial class BuildMenu
    {
        enum MenuPage { Closed, Game, Settings }
        MenuPage menuPage;
        AudioChannel? sliding;

        public bool GameMenuOpen => menuPage != MenuPage.Closed;

        void ShowPage(MenuPage page)
        {
            sliding = null;
            menuPage = page;
            office.Sound?.PlayEffect("ui_key");
        }

        public void Escape() => ShowPage(menuPage switch
        {
            MenuPage.Closed => MenuPage.Game,
            MenuPage.Settings => MenuPage.Game,
            _ => MenuPage.Closed
        });

        void DrawMenuButton(Rect r)
        {
            Box(r, skin.Trim, skin.Radius*S);
            Box(Inset(r, S), Hot(r) ? Color.Lerp(skin.Tab, skin.Trim, .22f) : skin.Tab, skin.Radius*S);
            for (int line = -1; line <= 1; line++)
                Box(new Rect(r.x+12*S, r.center.y+(line*5-1)*S, 15*S, 2*S), skin.Head);
            skin.Text(new Rect(r.x+31*S, r.y, 51*S, r.height), "Menu", 17*S, skin.Head);
            skin.Text(new Rect(r.x+84*S, r.y, 32*S, r.height), "Esc", 14*S, skin.Trim, true);
            if (Click(r)) ShowPage(MenuPage.Game);
        }

        void DrawGameMenu()
        {
            bool settings = menuPage == MenuPage.Settings;
            float s = Mathf.Min(Mathf.Max(.84f, S), Mathf.Min(layout.Width/680f, layout.Height/440f));
            float w = settings ? 640 : 306;
            float h = settings ? 316 : 400;
            float left = (layout.Width - w*s)/2, top = (layout.Height - h*s)/2;
            Rect Part(float x, float y, float width, float height) =>
                new Rect(left + x*s, top + y*s, width*s, height*s);

            Box(new Rect(0, 0, layout.Width, layout.Height), new Color(.025f,.04f,.06f,.53f));
            float radius = skin.Radius*s;
            Box(Part(0, 6, w, h), Shade, radius);
            Box(Part(0, 0, w, h), skin.PaperStyle ? skin.Trim : skin.Edge, radius);
            Box(Part(2, 2, w-4, h-4), skin.Paper, radius);
            skin.Banner(Part(2, 2, w-4, 52));
            skin.Text(Part(52, 2, w-104, 50), settings ? "Settings" : "Game Menu", 24*s, skin.Head);
            var close = Part(settings ? 9 : w-47, 8, 38, 38);
            if (Hot(close)) Box(close, Color.Lerp(skin.Tab, skin.Trim, .2f), radius);
            skin.Symbol(Inset(close, 9*s), settings ? Icon.Left : Icon.Close, skin.Head);
            if (Click(close)) { Escape(); return; }

            if (settings)
            {
                DrawSound(Part(2, 54, w-4, h-56), s);
                return;
            }

            bool Row(int index, string label, bool enabled = false, bool primary = false)
            {
                var row = Part(20, 72 + index*52, w-40, 43);
                if (!enabled)
                {
                    Box(row, Color.Lerp(skin.Paper, skin.Edge, .15f), radius);
                    skin.Text(row, label, 18*s, Color.Lerp(skin.Ink, skin.Paper, .38f));
                    return false;
                }
                if (primary) skin.Primary(row, Hot(row));
                else skin.CardFace(row, Hot(row), false, true);
                skin.Text(row, label, 19*s, primary ? skin.AccentText : skin.Ink);
                return Click(row);
            }

            Row(0, "Resume");
            Row(1, "Save");
            Row(2, "Load");
            if (Row(3, "Settings", true, primary: true)) ShowPage(MenuPage.Settings);
            Row(4, "Quit to Main Menu");
            if (Row(5, "Exit Game", true))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }

        void DrawSound(Rect body, float s)
        {
            float sidebar = body.width/5;
            Box(new Rect(body.x, body.y, sidebar, body.height), Color.Lerp(skin.Paper, skin.Edge, .17f));
            Box(new Rect(body.x + sidebar, body.y, s, body.height), skin.Edge);
            var tab = new Rect(body.x, body.y+18*s, sidebar, 44*s);
            Box(tab, skin.Tab);
            Box(new Rect(tab.x, tab.y, 4*s, tab.height), skin.Trim);
            skin.Text(tab, "Sound", 18*s, skin.Head);

            var audio = office.Sound;
            if (audio == null) return;
            var row = new Rect(body.x + sidebar + 26*s, body.y + 18*s, body.width - sidebar - 52*s, 68*s);
            DrawLevel(row, s, audio, AudioChannel.Effects, "Effects");
            row.y += 78*s;
            DrawLevel(row, s, audio, AudioChannel.UI, "UI");
            row.y += 78*s;
            DrawLevel(row, s, audio, AudioChannel.Music, "Music");
        }

        void DrawLevel(Rect row, float s, OfficeAudio audio, AudioChannel channel, string label)
        {
            var hit = new Rect(row.x, row.y+28*s, row.width, 36*s);
            var track = new Rect(hit.x+9*s, hit.center.y-3*s, hit.width-18*s, 6*s);
            var e = Event.current;
            if (e.type == EventType.MouseDown && e.button == 0 && Hot(hit)) sliding = channel;
            if (sliding == channel && e.button == 0 &&
                (e.type == EventType.MouseDown || e.type == EventType.MouseDrag || e.type == EventType.MouseUp))
            {
                float t = Mathf.InverseLerp(track.x, track.xMax, e.mousePosition.x);
                audio.SetVolume(channel, Mathf.RoundToInt(t*100));
                if (e.type == EventType.MouseUp)
                {
                    sliding = null;
                    if (channel == AudioChannel.Effects) audio.PlayEffect("place_small_02");
                    if (channel == AudioChannel.UI) audio.PlayEffect("ui_key");
                }
                e.Use();
            }
            if (e.type != EventType.Repaint) return;
            int level = audio.GetVolume(channel);
            skin.Text(new Rect(row.x, row.y, row.width, 26*s), label, 18*s, skin.Ink, false, TextAnchor.MiddleLeft);
            skin.Text(new Rect(row.xMax-66*s, row.y, 66*s, 26*s), level+"%", 17*s, skin.Ink, true, TextAnchor.MiddleRight);
            Box(track, Color.Lerp(skin.Edge, skin.Paper, .42f), 3*s);
            float fill = track.width * level/100f;
            if (level > 0) Box(new Rect(track.x, track.y, fill, track.height), skin.Accent, 3*s);
            var knob = new Rect(track.x+fill-9*s, hit.center.y-10*s, 18*s, 20*s);
            Box(knob, skin.Ink, skin.Radius*s);
            Box(Inset(knob, 2*s), sliding == channel || Hot(hit) ? skin.Trim : skin.Card, skin.Radius*s);
        }
    }
}
