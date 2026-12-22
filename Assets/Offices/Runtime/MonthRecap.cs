using MyMangaPublisher.Simulation;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        int recapWeek;
        bool resumeAfterRecap;
        public bool MonthRecapOpen => recapWeek != 0;

        // MonthEnded passes the closing week, before the calendar changes to the next month.
        internal void OpenMonthRecap(int week)
        {
            if (MonthRecapOpen || StartMenuOpen || office.World == null || office.World.AwaitingEditor) return;
            resumeAfterRecap = !office.Clock.Paused;
            office.Clock.Pause();
            office.Sound?.PlayMonthRecap(opening: true);
            recapWeek = week;
        }

        internal void CloseMonthRecap()
        {
            if (!MonthRecapOpen) return;
            recapWeek = 0;
            office.Sound?.PlayMonthRecap(opening: false);
            if (resumeAfterRecap) office.Clock.Resume();
            resumeAfterRecap = false;
        }

        void DrawMonthRecap()
        {
            float s = Mathf.Min(Mathf.Max(.84f, S), Mathf.Min(layout.Width/700f, layout.Height/460f));
            const float width = 640, height = 400;
            float left = (layout.Width-width*s)/2, top = (layout.Height-height*s)/2;
            Rect Part(float x, float y, float w, float h) => new(left+x*s, top+y*s, w*s, h*s);

            float radius = skin.Radius*s;
            Box(new Rect(0,0,layout.Width,layout.Height), new Color(.025f,.04f,.06f,.53f));
            Box(Part(0,6,width,height), Shade, radius);
            Box(Part(0,0,width,height), skin.PaperStyle ? skin.Trim : skin.Edge, radius);
            Box(Part(2,2,width-4,height-4), skin.Paper, radius);
            skin.Banner(Part(2,2,width-4,52));
            string month = MonthNames[CalendarDate.MonthOfYear(recapWeek)-1];
            skin.Text(Part(52,2,width-104,50), $"Month recap    {month} {CalendarDate.Year(recapWeek)}", 23*s, skin.Head);

            if (office.AutosaveStatus != null)
                skin.Text(Part(20,344,600,34), office.AutosaveStatus, 16*s, skin.Ink);
            var close = Part(width-47,8,38,38);
            if (Hot(close)) Box(close, Color.Lerp(skin.Tab,skin.Trim,.2f), radius);
            skin.Symbol(Inset(close,9*s), Icon.Close, skin.Head);
            if (GUI.Button(close, GUIContent.none, GUIStyle.none)) CloseMonthRecap();
        }
    }
}
