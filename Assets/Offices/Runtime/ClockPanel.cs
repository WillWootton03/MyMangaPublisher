using MyMangaPublisher.Simulation;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        static readonly string[] MonthNames = { "January", "February", "March", "April",
            "May", "June", "July", "August", "September", "October", "November", "December" };
        static readonly string[] SpeedLabels = { "1×", "2×", "3×" };
        int displayedWeek;
        string weekLabel, monthLabel;

        public void NumberShortcut(int number, bool control)
        {
            if (!control) SelectSpeed((GameSpeed)number);
            else if (office.BuildMenuOpen)
                Shortcut(number switch { 1 => BuildTool.Desk, 2 => BuildTool.Chair, _ => BuildTool.Room });
        }

        public void ToggleClock()
        {
            if (office.BuildMenuOpen || office.Clock.Finished) return;
            if (office.Clock.Paused) office.Clock.Resume();
            else office.Clock.Pause();
            office.Sound?.PlayEffect("ui_key");
        }

        void SelectSpeed(GameSpeed speed)
        {
            if (office.BuildMenuOpen || office.Clock.Finished) return;
            office.Clock.SetSpeed(speed);
            office.Clock.Resume();
            office.Sound?.PlayEffect("ui_key");
        }

        float tickUntil, reportUntil;
        string tickLabel, tickTime, reportWeek, reportMonth, averageTime, weekTime, totalTime, monthTime, yearTime;

        static string Duration(double ms) => ms < .0001 ? "<0.0001 ms" : $"{ms:0.0000} ms";

        public void ClearTimings() => tickUntil = reportUntil = 0;

        public void RecordTiming(StepTiming sample)
        {
            if (!office.ShowTimingPopups) return;
            tickLabel = $"Tick {sample.Step}";
            tickTime = Duration(sample.StepMs);
            tickUntil = Time.unscaledTime + .85f;
        }

        public void RecordWeekTiming(StepTiming sample)
        {
            if (!office.ShowTimingPopups) return;

            int week = sample.AbsoluteWeek;
            reportWeek = $"Week {CalendarDate.WeekOfMonth(week)}";
            reportMonth = $"{MonthNames[CalendarDate.MonthOfYear(week)-1]} {CalendarDate.Year(week)}";
            averageTime = Duration(sample.AverageStepMs);
            weekTime = Duration(sample.WeekCloseMs.Value);
            totalTime = Duration(sample.WeekTotalMs);
            monthTime = sample.MonthCloseMs.HasValue ? Duration(sample.MonthCloseMs.Value) : null;
            yearTime = sample.YearCloseMs.HasValue ? Duration(sample.YearCloseMs.Value) : null;
            reportUntil = Time.unscaledTime + 4f;
        }

        void DrawTimings()
        {
            if (Event.current.type != EventType.Repaint || !office.ShowTimingPopups) return;
            float now = Time.unscaledTime;
            if (now < tickUntil)
            {
                float bottom = office.BuildMenuOpen ? layout.Walls.y-8*S : layout.Height-15*S;
                if (office.BuildMenuOpen && office.Picker?.Open != false && layout.Left < 212*S)
                    bottom = layout.Top - (preview == null ? 10 : 55)*S;
                var r = new Rect(layout.Width-(office.BuildMenuOpen ? 200 : 448)*S, bottom-36*S, 188*S, 36*S);
                Box(r, skin.Trim, skin.Radius*S);
                Box(Inset(r,S), skin.Tab, skin.Radius*S);
                skin.Text(new Rect(r.x,r.y,80*S,r.height),tickLabel,16*S,skin.Trim,true);
                skin.Text(new Rect(r.x+80*S,r.y,100*S,r.height),tickTime,15*S,skin.Head,true);
            }

            if (now >= reportUntil) return;
            int columns = yearTime != null ? 6 : monthTime != null ? 5 : 4;
            float width = 120*S;
            var panel = new Rect((layout.Width-columns*width)/2,layout.Clock.yMax+(office.BuildMenuOpen ? 10 : 41)*S,
                columns*width,54*S);
            Box(panel,skin.Trim,skin.Radius*S);
            Box(Inset(panel,S),skin.Tab,skin.Radius*S);

            void Column(int index, string title, string value)
            {
                float x = panel.x + index*width;
                if (index > 0) Box(new Rect(x,panel.y+8*S,S,38*S),skin.Edge);
                skin.Text(new Rect(x+4*S,panel.y+4*S,width-8*S,22*S),title,14*S,skin.Trim);
                skin.Text(new Rect(x+4*S,panel.y+25*S,width-8*S,24*S),value,15*S,skin.Head,true);
            }

            Column(0,reportWeek,reportMonth);
            Column(1,"Avg tick",averageTime);
            Column(2,"Week close",weekTime);
            Column(3,"Week total",totalTime);
            if (monthTime != null) Column(4,"Month close",monthTime);
            if (yearTime != null) Column(5,"Year close",yearTime);
        }

        void DrawClock(Rect panel)
        {
            var clock = office.Clock;
            if (clock.AbsoluteWeek != displayedWeek)
            {
                displayedWeek = clock.AbsoluteWeek;
                weekLabel = $"Week {clock.Week}";
                monthLabel = $"{MonthNames[clock.Month - 1]} {clock.Year}";
            }

            Box(panel,skin.Tab,skin.Radius*S);
            Rect Part(float x, float y, float w, float h) =>
                new Rect(panel.x + x*S, panel.center.y + y*S, w*S, h*S);
            float radius = skin.Radius*S;
            skin.Text(Part(15,-24,60,26), weekLabel, 17*S, skin.Trim, true, TextAnchor.MiddleLeft);
            skin.Text(Part(76,-24,132,26), monthLabel, 17*S, skin.Head, false, TextAnchor.MiddleRight);

            var bar = Part(15,9,193,9);
            Box(bar, Color.Lerp(skin.Tab,skin.Head,.23f), 2*S);
            if (clock.WeekProgress > 0)
                Box(Part(15,9,193*(float)clock.WeekProgress,9), skin.Trim, 2*S);
            DrawTimings();

            if (office.BuildMenuOpen)
            {
                var status = Part(222,-18,159,36);
                Box(status, Color.Lerp(skin.Tab, skin.Trim, .10f), radius);
                skin.Symbol(Part(246,-10,20,20), Icon.Lock, BuildYellow);
                skin.Text(Part(272,-16,88,32), "Paused", 17*S, BuildYellow, false, TextAnchor.MiddleLeft);
            }
            else
            {
                var play = Part(222,-21,42,42);
                if (clock.Finished) Box(play, skin.Tab, radius);
                else skin.Primary(play, Hot(play));
                if (clock.Finished) skin.Symbol(Inset(play,10*S),Icon.Check,skin.Trim);
                else if (clock.Paused) skin.PlaySymbol(Part(237,-9,15,18),false,skin.AccentText);
                else
                {
                    Box(Part(236,-9,5,18),skin.AccentText);
                    Box(Part(245,-9,5,18),skin.AccentText);
                }
                if (!clock.Finished && Click(play)) ToggleClock();

                for (int i = 0; i < SpeedLabels.Length; i++)
                {
                    var speed = (GameSpeed)(i+1);
                    var r = Part(270+i*39,-18,36,36);
                    bool active = clock.Speed == speed;
                    Box(r, active ? skin.Trim : Color.Lerp(skin.Tab,skin.Trim,Hot(r) ? .28f : .09f),radius);
                    skin.Text(r,SpeedLabels[i],18*S,active ? skin.Tab : skin.Head,true);
                    if (!clock.Finished && Click(r)) SelectSpeed(speed);
                }
            }

            var menuButton = Part(392,-21,42,42);
            Box(menuButton,skin.Trim,radius);
            Box(Inset(menuButton,S),Hot(menuButton) ? Color.Lerp(skin.Tab,skin.Trim,.22f) : skin.Tab,radius);
            for (int i = -1; i <= 1; i++) Box(Part(403,i*6-1,20,2),skin.Head);
            if (Click(menuButton)) ShowPage(MenuPage.Game);

            if (!office.DebugMode || office.BuildMenuOpen) return;
            var next = layout.NextBackground;
            FramedBox(next, skin.Trim, Hot(next) ? Color.Lerp(skin.Tab,skin.Trim,.22f) : skin.Tab, S, radius);
            skin.Text(new Rect(next.x, next.y, 36*S, next.height), "T" + office.ActiveTier, 15*S, skin.Trim, true);
            skin.Text(next, "Next background", 15*S, skin.Head, true);
            skin.Text(new Rect(next.xMax-36*S, next.y, 36*S, next.height), "F6", 14*S, skin.Trim, true);
            if (Click(next)) office.NextBackground();
        }
    }
}
