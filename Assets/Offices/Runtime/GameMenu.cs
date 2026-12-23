using UnityEngine;
using MyMangaPublisher.Gameplay;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    // Share the current decade's palette, typefaces and controls with the office HUD.
    internal sealed partial class BuildMenu
    {
        enum MenuPage { Closed, Game, Settings, Save, Load }
        MenuPage menuPage;
        enum SettingsTab { Sound, Weather, Debug }
        SettingsTab settingsTab;
        string seedText;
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
                settingsTab=SettingsTab.Sound;
                seedText=office.World.Settings.seed.ToString();
            }
            menuPage = page;
            office.Sound?.PlayEffect("ui_key");
        }

        public void Escape() => ShowPage(menuPage switch
        {
            MenuPage.Closed => MenuPage.Game,
            MenuPage.Settings or MenuPage.Save or MenuPage.Load => MenuPage.Game,
            _ => MenuPage.Closed
        });

        void DrawGameMenu(bool fromTitle=false)
        {
            if (!fromTitle && menuPage is MenuPage.Save or MenuPage.Load) { DrawSaves(); return; }
            bool settings = fromTitle || menuPage == MenuPage.Settings;
            float s = Mathf.Min(Mathf.Max(.84f, S), Mathf.Min(layout.Width/680f, layout.Height/440f));
            float w = settings ? 640 : 306;
            float h = settings ? 394 : 400;
            float left = (layout.Width - w*s)/2, top = (layout.Height - h*s)/2;
            Rect Part(float x, float y, float width, float height) =>
                new Rect(left + x*s, top + y*s, width*s, height*s);

            if (!fromTitle && ClickedOutside(Part(0,0,w,h)))
            {
                ShowPage(MenuPage.Closed);
                return;
            }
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
            if (Click(close)) { if(fromTitle) BackFromStart(); else Escape(); return; }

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
            if (Row(1, "Save", office.World?.Year != null)) OpenSaves(true);
            if (Row(2, "Load", true)) OpenSaves(false);
            if (Row(3, "Settings", true, primary: true)) ShowPage(MenuPage.Settings);
            if (Row(4, "Quit to Main Menu", true))
            {
                GUI.FocusControl(null);
                office.ReturnToTitle();
                return;
            }
            if (Row(5, "Exit Game", true)) ExitGame();
        }

        static void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void DrawSettings(Rect body, float s)
        {
            float sidebar = body.width/5;
            Box(new Rect(body.x, body.y, sidebar, body.height), Color.Lerp(skin.Paper, skin.Edge, .17f));
            Box(new Rect(body.x + sidebar, body.y, s, body.height), skin.Edge);
            var tab = new Rect(body.x, body.y+18*s, sidebar, 44*s);
            void Tab(string label, SettingsTab page)
            {
                bool current = settingsTab==page;
                if (current)
                {
                    Box(tab, skin.Tab);
                    Box(new Rect(tab.x, tab.y, 4*s, tab.height), skin.Trim);
                }
                else if (Hot(tab)) Box(tab, skin.Hover);
                skin.Text(tab, label, 17*s, current ? skin.Head : skin.Ink);
                if (Click(tab) && !current)
                {
                    settingsTab=page;
                    GUI.FocusControl(null);
                    sliding=null;
                    office.Sound?.PlayEffect("ui_key");
                }
            }
            if (StartMenuOpen || (!office.DebugMode && settingsTab == SettingsTab.Debug))
                settingsTab=SettingsTab.Sound;
            Tab("Sound",SettingsTab.Sound);
            if (!StartMenuOpen)
            {
                tab.y+=48*s;
                Tab("Weather",SettingsTab.Weather);
            }
            if (office.DebugMode && !StartMenuOpen)
            {
                tab.y+=48*s;
                Tab("Debug",SettingsTab.Debug);
                if (settingsTab==SettingsTab.Debug)
                {
                    DrawDebugSettings(new Rect(body.x+sidebar,body.y,body.width-sidebar,body.height),s);
                    return;
                }
            }

            if (settingsTab == SettingsTab.Weather)
            {
                float x = body.x + sidebar + 26*s;
                var weather = office.Weather;
                skin.Text(new Rect(x,body.y+25*s,440*s,34*s),$"{weather.Season}   {weather.Mode}",20*s,skin.Ink,true,TextAnchor.MiddleLeft);
                void Option(int index, WeatherMode? mode, string label)
                {
                    var button = new Rect(x+index*117*s,body.y+82*s,107*s,46*s);
                    bool active = mode.HasValue ? !weather.Automatic && weather.Mode == mode : weather.Automatic;
                    if (active) skin.Primary(button, Hot(button));
                    else skin.CardFace(button, Hot(button), false, true);
                    skin.Text(button,label,18*s,active ? skin.AccentText : skin.Ink,true);
                    if (!Click(button) || active) return;
                    weather.Select(mode);
                    office.Sound?.PlayEffect("ui_key");
                }
                Option(0, null, "Seasonal");
                Option(1, WeatherMode.Clear, "Clear");
                Option(2, WeatherMode.Rain, "Rain");
                Option(3, WeatherMode.Snow, "Snow");
                skin.Text(new Rect(x,body.y+142*s,460*s,30*s),"Rain in February and March. Snow in November and December.",15*s,
                    skin.Ink,false,TextAnchor.MiddleLeft);
                skin.Text(new Rect(x,body.y+174*s,460*s,30*s),"Manual weather resets at the next season.",16*s,
                    skin.Ink,false,TextAnchor.MiddleLeft);
                return;
            }

            var audio = office.Sound;
            if (audio == null) return;
            var row = new Rect(body.x + sidebar + 26*s, body.y + 10*s, body.width - sidebar - 52*s, 62*s);
            DrawLevel(row, s, audio, AudioChannel.Total, "Total Volume");
            Box(new Rect(row.x,body.y+78*s,row.width,s),Color.Lerp(skin.Edge,skin.Paper,.4f));
            row.y = body.y+86*s;
            row.height = 58*s;
            DrawLevel(row, s, audio, AudioChannel.Effects, "Effects");
            row.y += 61*s;
            DrawLevel(row, s, audio, AudioChannel.UI, "UI");
            row.y += 61*s;
            DrawLevel(row, s, audio, AudioChannel.Music, "Music");
            row.y += 61*s;
            DrawLevel(row, s, audio, AudioChannel.Ambiance, "Ambiance");
        }

        void DrawDebugSettings(Rect body, float s)
        {
            Rect At(float x, float y, float w, float h=34) => new(body.x+x*s,body.y+y*s,w*s,h*s);
            var check = At(25,20,26,26);
            Box(check,skin.Edge,3*s);
            Box(Inset(check,2*s),office.DebugMode ? skin.Accent : skin.Card,2*s);
            if (office.DebugMode) skin.Symbol(Inset(check,5*s),Icon.Check,skin.AccentText);
            skin.Text(At(63,16,392),"Enable debug tools",19*s,skin.Ink,false,TextAnchor.MiddleLeft);
            if (Click(At(20,13,458,40)))
            {
                GUI.FocusControl(null);
                office.ToggleDebugMode();
                seedText=office.World.Settings.seed.ToString();
                return;
            }
            if (!office.DebugMode)
            {
                skin.Text(At(25,68,456),"Shows seed controls, tick timings and publishing tests.",16*s,
                    skin.Ink,false,TextAnchor.MiddleLeft,false);
                return;
            }

            var settings=office.World.Settings;
            skin.Text(At(25,55,456),$"Current seed   {settings.seed}",16*s,skin.Ink,true,TextAnchor.MiddleLeft);
            seedText=DirInput(At(25,95,192),seedText,11,"World seed");
            if (DirButton(At(227,95,115),"Randomize"))
                seedText=System.Guid.NewGuid().GetHashCode().ToString();
            bool valid=int.TryParse(seedText,out int seed);
            if (DirButton(At(352,95,130),"Replay",valid,valid)) { LoadRoster(seed,settings.mode); return; }
            if (DirButton(At(25,141,138),"Tutorial",false,valid)) SetupTutorial(settings,seed);
            else if (DirButton(At(173,141,150),"Publishing test",false,valid)) LoadRoster(seed,RosterMode.PublishingTest);
            else if (DirButton(At(333,141,149),"World preview",false,valid)) LoadRoster(seed,RosterMode.WorldPreview);
            else if (DirButton(At(25,187,138),"Test seed")) LoadRoster(GameSettings.TestSeed,RosterMode.PublishingTest,true);
            for (int tier = 0; tier <= 5; tier++)
            {
                string label = tier == 0 ? "Auto" : "T" + tier;
                if (DirButton(At(173 + 52*tier,187,47),label,office.PreviewTier == tier))
                {
                    office.PreviewOffice(tier);
                    menuPage = MenuPage.Closed;
                    return;
                }
            }
            skin.Text(At(25,221,456),valid ? "F6 cycles offices. Replay and mode changes reset the roster." :
                "Enter a signed 32-bit integer.",14*s,skin.Ink,false,TextAnchor.MiddleLeft,false);
        }

        void LoadRoster(int seed, RosterMode mode, bool defaults = false)
        {
            if (!office.DebugMode) return;
            var settings = defaults ? new GameSettings() :
                mode == office.World.Settings.mode ? office.World.Settings.Copy() : office.RosterDefaults;
            settings.seed = seed;
            settings.mode = mode;
            if (settings.IsStart) settings.SetWorldSize(Mathf.Clamp(settings.rivals,10,200));
            else settings.playableYear=false;
            office.WithLoadingScreen(() =>
            {
                office.GenerateRoster(settings);
                ClearTimings();
                EnterRoster();
            });
        }

        static int RivalPreset(RivalProductionRates rates)
        {
            for (int i=0;i<3;i++)
            {
                var candidate=RivalProductionRates.For((Difficulty)i);
                if (rates.points==candidate.points && rates.outputPercent==candidate.outputPercent &&
                    rates.influencePercent==candidate.influencePercent) return i;
            }
            return -1;
        }

        string RivalDifficulty => RivalPreset(tutorial.RivalProduction) switch
        {
            -1 => "Custom", int i => ((Difficulty)i).ToString()
        };

        void DrawRivalProduction()
        {
            var rates=tutorial.RivalProduction;
            int selected=RivalPreset(rates);
            for (int i=0;i<3;i++)
            {
                if (!DirButton(StartRect(550+i*155,273,149,34),((Difficulty)i).ToString(),selected==i)) continue;
                tutorial.SetRivalProduction(RivalProductionRates.For((Difficulty)i));
                return;
            }
            int Percent(int i,string label,int current,int min,int max) =>
                DrawSlider(StartRect(550,317+i*52,459,46),S,i,label,current+"%",current,min,max) ?? current;
            int difficulty=Percent(0,"Difficulty multiplier",Mathf.RoundToInt(rates.points*100),
                Mathf.RoundToInt(100*RivalProductionRates.Minimum),Mathf.RoundToInt(100*RivalProductionRates.Maximum));
            int output=Percent(1,"Points per tick",rates.outputPercent,50,200);
            int influence=Percent(2,"Skill influence",rates.influencePercent,0,100);
            if (difficulty==Mathf.RoundToInt(rates.points*100) && output==rates.outputPercent && influence==rates.influencePercent) return;
            rates.points=difficulty/100f;
            rates.outputPercent=output;
            rates.influencePercent=influence;
            tutorial.SetRivalProduction(rates);
            if (sliding==null) office.Sound?.PlayEffect("ui_key");
        }

        void DrawLevel(Rect row, float s, OfficeAudio audio, AudioChannel channel, string label)
        {
            int level=audio.GetVolume(channel);
            int? changed=DrawSlider(row,s,(int)channel,label,level+"%",level,0,100);
            if (!changed.HasValue) return;
            audio.SetVolume(channel,changed.Value);
            if (sliding!=null) return;
            if (channel==AudioChannel.Effects) audio.PlayLanding();
            if (channel==AudioChannel.UI) audio.PlayEffect("ui_key");
        }

        // Tabs share a single drag owner. Return a value only for an actual pointer edit.
        int? DrawSlider(Rect row, float s, int id, string label, string text, int value, int min, int max)
        {
            bool compact = startPage==StartPage.Difficulty;
            float labelHeight=compact ? 21*s : 26*s;
            var hit=new Rect(row.x,row.y+labelHeight,row.width,compact ? 24*s : row.height-labelHeight);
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
            float size=(compact ? 15 : 18)*s;
            var labelRect=new Rect(row.x,row.y,row.width-64*s,compact ? 22*s : 26*s);
            skin.Text(labelRect,label,size,skin.Ink,false,TextAnchor.MiddleLeft);
            skin.Text(new Rect(row.xMax-64*s,row.y,64*s,labelRect.height),text,16*s,skin.Ink,true,TextAnchor.MiddleRight);
            Box(track,Color.Lerp(skin.Edge,skin.Paper,.42f),3*s);
            float fill=track.width*Mathf.InverseLerp(min,max,value);
            if (fill>0) Box(new Rect(track.x,track.y,fill,track.height),skin.Accent,3*s);
            var knob=new Rect(track.x+fill-9*s,hit.center.y-10*s,18*s,20*s);
            FramedBox(knob,skin.Ink,sliding==id || Hot(hit) ? skin.Trim : skin.Card,2*s,skin.Radius*s);
            return null;
        }
    }
}
