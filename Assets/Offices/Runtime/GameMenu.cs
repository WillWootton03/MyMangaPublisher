using UnityEngine;
using MyMangaPublisher.Gameplay;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    // Share the current decade's palette, typefaces and controls with the office HUD.
    internal sealed partial class BuildMenu
    {
        enum MenuPage { Closed, Game, Settings }
        MenuPage menuPage;
        bool rivalTab;
        RivalProductionPreview rivalPreview;
        int? sliding;

        public bool GameMenuOpen => menuPage != MenuPage.Closed;

        void ShowPage(MenuPage page)
        {
            if (page == MenuPage.Game)
            {
                Dismiss();
                Typing = false;
            }
            sliding = null;
            if (page==MenuPage.Settings)
            {
                rivalTab=false;
                rivalPreview=null;
            }
            menuPage = page;
            office.Sound?.PlayEffect("ui_key");
        }

        public void Escape() => ShowPage(menuPage switch
        {
            MenuPage.Closed => MenuPage.Game,
            MenuPage.Settings => MenuPage.Game,
            _ => MenuPage.Closed
        });

        void DrawGameMenu()
        {
            bool settings = menuPage == MenuPage.Settings;
            float s = Mathf.Min(Mathf.Max(.84f, S), Mathf.Min(layout.Width/680f, layout.Height/440f));
            float w = settings ? 640 : 306;
            float h = settings ? (rivalTab && office.DebugMode ? 412 : 316) : 400;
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
                DrawSettings(Part(2, 54, w-4, h-56), s);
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

        void DrawSettings(Rect body, float s)
        {
            float sidebar = body.width/5;
            Box(new Rect(body.x, body.y, sidebar, body.height), Color.Lerp(skin.Paper, skin.Edge, .17f));
            Box(new Rect(body.x + sidebar, body.y, s, body.height), skin.Edge);
            var tab = new Rect(body.x, body.y+18*s, sidebar, 44*s);
            void Tab(string label, bool rivals)
            {
                bool current = rivalTab==rivals;
                if (current)
                {
                    Box(tab, skin.Tab);
                    Box(new Rect(tab.x, tab.y, 4*s, tab.height), skin.Trim);
                }
                else if (Hot(tab)) Box(tab, skin.Hover);
                skin.Text(tab, label, 17*s, current ? skin.Head : skin.Ink);
                if (Click(tab) && !current)
                {
                    rivalTab=rivals;
                    sliding=null;
                    office.Sound?.PlayEffect("ui_key");
                }
            }
            Tab("Sound",false);
            tab.y+=48*s;
            Tab("Rival AI",true);
            if (rivalTab)
            {
                DrawRivalProduction(new Rect(body.x+sidebar,body.y,body.width-sidebar,body.height),s);
                return;
            }

            var audio = office.Sound;
            if (audio == null) return;
            var row = new Rect(body.x + sidebar + 26*s, body.y + 18*s, body.width - sidebar - 52*s, 68*s);
            DrawLevel(row, s, audio, AudioChannel.Effects, "Effects");
            row.y += 78*s;
            DrawLevel(row, s, audio, AudioChannel.UI, "UI");
            row.y += 78*s;
            DrawLevel(row, s, audio, AudioChannel.Music, "Music");
        }

        void DrawRivalProduction(Rect body, float s)
        {
            var settings=office.World.Settings;
            var rates=settings.RivalProduction;
            Rect Part(float x, float y, float w, float h) => new(body.x+x*s,body.y+y*s,w*s,h*s);
            bool Button(float x, float width, string label, bool selected, float y=36)
            {
                var r=Part(x,y,width,31);
                if (selected) skin.Primary(r,Hot(r));
                else skin.CardFace(r,Hot(r),false,true);
                skin.Text(r,label,15*s,selected ? skin.AccentText : skin.Ink);
                if (!Click(r)) return false;
                office.Sound?.PlayEffect("ui_key");
                return true;
            }

            string mode=settings.overrideRivalProduction ? "Custom" : settings.difficulty.ToString();
            skin.Text(Part(24,5,460,28),"Rival production    /    "+mode,17*s,skin.Ink,false,TextAnchor.MiddleLeft);
            if (Button(24,155,"Game · "+settings.difficulty,!settings.overrideRivalProduction))
                settings.SetRivalProduction(null);
            for (int i=0;i<3;i++)
            {
                var preset=(Difficulty)i;
                var candidate=RivalProductionRates.For(preset);
                bool selected=settings.overrideRivalProduction && rates.points==candidate.points &&
                    rates.outputPercent==candidate.outputPercent && rates.influencePercent==candidate.influencePercent;
                if (Button(185+i*102,96,preset.ToString(),selected)) settings.SetRivalProduction(candidate);
            }

            int Percent(int i, string label, int value, int min, int max)
            {
                var row=Part(24,72+i*48,460,45);
                int? changed=DrawSlider(row,s,i,label,value+"%",value,min,max);
                if (changed.HasValue && sliding==null) office.Sound?.PlayEffect("ui_key");
                return changed ?? value;
            }
            int difficulty=Percent(0,"Difficulty multiplier",Mathf.RoundToInt(rates.points*100),
                Mathf.RoundToInt(100*RivalProductionRates.Minimum),Mathf.RoundToInt(100*RivalProductionRates.Maximum));
            int output=Percent(1,"Points per tick",rates.outputPercent,50,200);
            int influence=Percent(2,"Skill influence",rates.influencePercent,0,100);
            if (difficulty!=Mathf.RoundToInt(rates.points*100) || output!=rates.outputPercent || influence!=rates.influencePercent)
            {
                rates.points=difficulty/100f;
                rates.outputPercent=output;
                rates.influencePercent=influence;
                settings.SetRivalProduction(rates);
            }
            rivalPreview ??= new RivalProductionPreview();
            if (office.DebugMode)
            {
                if (Button(24,61,"Lv 1",rivalPreview.Level==1,309)) rivalPreview=new RivalProductionPreview();
                if (Button(91,65,"Lv 12",rivalPreview.Level==12,309)) rivalPreview=new RivalProductionPreview(12);
                if (Button(162,65,"Lv 30",rivalPreview.Level==30,309)) rivalPreview=new RivalProductionPreview(30);
                if (Button(233,114,"Depleted",false,309)) rivalPreview=new RivalProductionPreview(rivalPreview.Level,true);
                if (Button(353,131,rivalPreview.Complete ? "Restart" : "+ 1 week",true,309))
                {
                    if (rivalPreview.Complete) rivalPreview=new RivalProductionPreview(rivalPreview.Level);
                    else rivalPreview.Advance(rates);
                }
                var artist=rivalPreview.Artist;
                skin.Text(Part(24,247,460,25),
                    $"Motivation {artist.motivation:0.##}    ·    Inspiration {artist.inspiration:0.##}    ·    Stress {artist.stress:0.##}",
                    14*s,skin.Ink,false,TextAnchor.MiddleLeft);
                string result="Test series    ·    Advance one week to roll chapter quality";
                if (rivalPreview.LastChapter is ChapterScore last)
                {
                    int before=ChapterProduction.Score(last.Raw,ReleaseCycle.Weekly).Quality;
                    double swing=(last.QualityFactor-1)*100;
                    result=$"Test week {rivalPreview.Week}    ·    Base {before}%    ·    Roll {swing:+0.00;-0.00;0.00}%    ·    Published {last.Quality}%";
                }
                skin.Text(Part(24,273,460,25),result,14*s,skin.Ink,false,TextAnchor.MiddleLeft);
            }
            string forecast="Test series complete";
            if (!rivalPreview.Complete)
            {
                var (plan,score)=rivalPreview.Forecast(rates);
                forecast=$"Preview · {plan.Mode} · {plan.Production*100:0.00}% work · {score.Raw:0.00} pts · {score.Quality}% base";
            }
            skin.Text(Part(24,221,460,25),forecast,14*s,skin.Ink,false,TextAnchor.MiddleLeft);
        }

        void DrawLevel(Rect row, float s, OfficeAudio audio, AudioChannel channel, string label)
        {
            int level=audio.GetVolume(channel);
            int? changed=DrawSlider(row,s,(int)channel,label,level+"%",level,0,100);
            if (!changed.HasValue) return;
            audio.SetVolume(channel,changed.Value);
            if (sliding!=null) return;
            if (channel==AudioChannel.Effects) audio.PlayEffect("place_small_02");
            if (channel==AudioChannel.UI) audio.PlayEffect("ui_key");
        }

        // Tabs share a single drag owner. Return a value only for an actual pointer edit.
        int? DrawSlider(Rect row, float s, int id, string label, string text, int value, int min, int max)
        {
            float labelHeight=rivalTab ? 21*s : 28*s;
            var hit=new Rect(row.x,row.y+labelHeight,row.width,(rivalTab ? 24 : 36)*s);
            var track=new Rect(hit.x+9*s,hit.center.y-3*s,hit.width-18*s,6*s);
            var e=Event.current;
            if (e.type==EventType.MouseDown && e.button==0 && Hot(hit)) sliding=id;
            if (sliding==id && e.button==0 &&
                (e.type==EventType.MouseDown || e.type==EventType.MouseDrag || e.type==EventType.MouseUp))
            {
                float t=Mathf.InverseLerp(track.x,track.xMax,e.mousePosition.x);
                if (e.type==EventType.MouseUp) sliding=null;
                e.Use();
                return Mathf.RoundToInt(Mathf.Lerp(min,max,t));
            }
            if (e.type!=EventType.Repaint) return null;
            float size=(rivalTab ? 15 : 18)*s;
            var labelRect=new Rect(row.x,row.y,row.width-64*s,rivalTab ? 22*s : 26*s);
            skin.Text(labelRect,label,size,skin.Ink,false,TextAnchor.MiddleLeft);
            skin.Text(new Rect(row.xMax-64*s,row.y,64*s,labelRect.height),text,16*s,skin.Ink,true,TextAnchor.MiddleRight);
            Box(track,Color.Lerp(skin.Edge,skin.Paper,.42f),3*s);
            float fill=track.width*Mathf.InverseLerp(min,max,value);
            if (fill>0) Box(new Rect(track.x,track.y,fill,track.height),skin.Accent,3*s);
            var knob=new Rect(track.x+fill-9*s,hit.center.y-10*s,18*s,20*s);
            Box(knob,skin.Ink,skin.Radius*s);
            Box(Inset(knob,2*s),sliding==id || Hot(hit) ? skin.Trim : skin.Card,skin.Radius*s);
            return null;
        }
    }
}
