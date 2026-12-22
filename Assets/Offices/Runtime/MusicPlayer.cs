using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        bool playerCollapsed;

        // The same bounds block world input and position the visible controls.
        Rect PlayerBounds(BuildMenuLayout bounds)
        {
            float s = bounds.Scale;
            float bottom = bounds.Height - 20 * s;
            float width = (playerCollapsed ? 62 : 152) * s;
            float height = (playerCollapsed ? 42 : 106) * s;
            if (office.BuildMenuOpen && office.Picker?.Open != false && bounds.Left < width + 20 * s)
                // Clear the two-line placement hint above the compact dock.
                bottom = bounds.Top - 66 * s;
            return new Rect(12 * s, bottom - height, width, height);
        }

        void DrawPlayer()
        {
            var audio = office.Sound;
            if (audio == null || !audio.HasMusic) return;
            var panel = PlayerBounds(layout);
            Rect Part(float x, float y, float w, float h) =>
                new Rect(panel.x + x*S, panel.y + y*S, w*S, h*S);

            if (Hot(panel) && Event.current.type == EventType.MouseDown)
            {
                Dismiss();
                Typing = false;
                GUI.FocusControl(null);
            }
            float radius = skin.Radius * S;
            if (playerCollapsed)
            {
                Box(Part(0,3,62,42),Shade,radius);
                Box(panel,skin.Trim,radius);
                Box(Inset(panel,1.5f*S),Hot(panel) ? Color.Lerp(skin.Tab,skin.Trim,.2f) : skin.Tab,radius);
                // Beamed notes drawn with the menu palette on every platform.
                Box(Part(16,11,15,4),skin.Head,S);
                Box(Part(16,14,3,15),skin.Head);
                Box(Part(28,14,3,13),skin.Head);
                Box(Part(9,24,10,8),skin.Head,4*S);
                Box(Part(21,22,10,8),skin.Head,4*S);
                skin.Symbol(Part(38,12,18,18),Icon.Up,skin.Trim);
                if (Click(panel)) playerCollapsed = false;
                return;
            }

            Box(Part(0,4,152,106),Shade,radius);
            Box(panel,skin.PaperStyle ? skin.Trim : skin.Edge,radius);
            Box(Inset(panel,2*S),skin.Paper,radius);
            Box(Part(3,3,146,22),skin.Tab,radius*.6f);
            var collapse = Part(3,2,34,26);
            if (Hot(collapse)) Box(Part(3,3,34,22),Color.Lerp(skin.Tab,skin.Trim,.25f),radius*.6f);
            var arrow = Part(11,5,18,18);
            var matrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(180,arrow.center);
            skin.Symbol(arrow,Icon.Up,skin.Head);
            GUI.matrix = matrix;
            if (Click(collapse)) playerCollapsed = true;
            // A small level indicator follows playback, with quiet bars while paused.
            for (int i = 0; i < 4; i++)
            {
                float h = audio.Paused ? 2 : 8 + 5 * Mathf.Sin(Time.unscaledTime * 7 + i * 2);
                Box(Part(126 + i*4,20-h,2,h),skin.Trim);
            }
            skin.Text(Part(8,26,136,28),audio.Current.title,16*S,skin.Ink);
            Box(Part(10,55,132,3),Color.Lerp(skin.Paper,skin.Edge,.45f));
            Box(Part(10,55,132 * audio.Progress,3),skin.Accent);

            bool Button(int direction)
            {
                bool middle = direction == 0;
                var r = Part(55 + direction*46,65,42,33);
                var ink = middle ? skin.AccentText : skin.Ink;
                if (middle) skin.Primary(r,Hot(r));
                else skin.CardFace(r,Hot(r),false,true);
                if (middle && !audio.Paused)
                {
                    Box(Part(70,75,4,13),ink);
                    Box(Part(78,75,4,13),ink);
                }
                else
                {
                    skin.PlaySymbol(Part(71 + direction*44,75,12,13),direction < 0,ink);
                    if (!middle) Box(Part(74.5f + direction*53,75,3,13),ink);
                }
                return Click(r);
            }

            if (Button(-1)) audio.Previous();
            if (Button(0)) audio.TogglePlayback();
            if (Button(1)) audio.Next();
        }
    }
}
