using MyMangaPublisher.Gameplay;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        enum StartPage { Title, Mode, Tutorial, Sound, Difficulty, Load, Closed }
        StartPage startPage = StartPage.Title;
        public bool StartMenuOpen => startPage != StartPage.Closed;
        internal bool TitleReady => GameMenuOpen || studio?.Image != null || studio?.Unavailable == true;
        GameSettings tutorial;
        string setupError;
        MangaCover titleCover;
        StudioBackdrop studio;
        Texture2D folio;

        public void TickTitle()
        {
            if (GameMenuOpen) return;
            studio ??= new StudioBackdrop(office.gameObject);
            studio.Tick();
        }

        public void ReleaseTitle()
        {
            studio?.Dispose();
            studio = null;
            if (folio != null) Resources.UnloadAsset(folio);
            folio = null;
            titleCover = null;
        }

        void SetupTutorial(GameSettings source, int seed)
        {
            tutorial = source.Tutorial(Mathf.Clamp(source.rivals,10,200));
            tutorial.seed = seed;
            startPage = StartPage.Difficulty;
            setupError = null;
            sliding = null;
        }

        public void BackFromStart()
        {
            if (startPage == StartPage.Title) return;
            sliding = null;
            GUIUtility.keyboardControl = 0;
            if (startPage==StartPage.Tutorial) { startPage=StartPage.Difficulty; return; }
            if (startPage==StartPage.Sound) { startPage=StartPage.Title; return; }
            if (GameMenuOpen)
            {
                // A debug replay may be cancelled without replacing the world.
                startPage = StartPage.Closed;
                coverRenderer.Clear();
            }
            else startPage = startPage == StartPage.Difficulty ? StartPage.Mode : StartPage.Title;
        }

        void BeginTutorial()
        {
            tutorial.company = tutorial.company.Trim();
            try
            {
                office.GenerateRoster(tutorial);
            }
            catch (System.ArgumentException error)
            {
                setupError = error.Message;
                return;
            }
            if (!GameMenuOpen) office.StarterOffice(catalogue);
            startPage = StartPage.Closed;
            ReleaseTitle();
            ClearTimings();
            EnterRoster();
        }

        Rect StartRect(float x, float y, float w, float h)
        {
            // The studio activity is framed on the left. Anchor the controls at the right
            // while retaining the centered two-column layout for the illustrated fallback.
            float left = GameMenuOpen || studio?.Unavailable == true
                ? layout.Width/2f + (x-540)*S
                : layout.Width*.95f + (x-1056)*S;
            return new Rect(left, layout.Height/2f+(y-330)*S, w*S, h*S);
        }

        void DrawStartMenu()
        {
            // Keep the studio and paper colors independent of the Editor play-mode tint.
            Color previous = GUI.color;
            GUI.color = Color.white;
            try { DrawLaunchPage(); }
            finally { GUI.color = previous; }
        }

        void DrawLaunchPage()
        {
            var screen = new Rect(0,0,layout.Width,layout.Height);
            if (studio?.Image != null)
            {
                if (Event.current.type == EventType.Repaint)
                    GUI.DrawTexture(screen, studio.Image, ScaleMode.ScaleAndCrop, false);
            }
            else
            {
                // Keep the original illustrated cover for debug restarts and unsupported video.
                bool fallback = GameMenuOpen || studio?.Unavailable == true;
                var cover = fallback ? TitleArtwork() : null;
                Box(screen,skin.Tab);
                Box(new Rect(0,0,layout.Width,8*S),skin.Trim);
                Box(new Rect(0,layout.Height-8*S,layout.Width,8*S),skin.Trim);
                if (fallback) DrawTitleCover(cover);
            }

            if (startPage == StartPage.Title) { DrawTitleFolio(screen); return; }
            if (startPage == StartPage.Load) { DrawSaves(); return; }
            if (startPage==StartPage.Sound) { DrawGameMenu(true); return; }
            bool setup = startPage is StartPage.Tutorial or StartPage.Difficulty;
            float y = setup ? 20 : 128;
            float h = setup ? 620 : 404;
            // Only an in-game debug restart is a dismissible overlay.
            if (GameMenuOpen && ClickedOutside(StartRect(504,y,552,h)))
            {
                BackFromStart();
                return;
            }
            Box(StartRect(510,y+8,552,h),Shade,6*S);
            Box(StartRect(504,y,552,h),skin.Trim,6*S);
            Box(StartRect(507,y+3,546,h-6),skin.Paper,4*S);
            skin.Symbol(StartRect(540,y+27,30,30),Icon.Nib,skin.Accent);
            skin.Text(StartRect(585,y+16,430,50),startPage==StartPage.Difficulty ? "Difficulty Settings" : setup ? "Tutorial Setup" : "Choose a game mode",
                30*S,skin.Ink,false,TextAnchor.MiddleLeft);
            Box(StartRect(540,y+76,480,2),skin.Edge);
            if (setup)
            {
                bool difficulty=startPage==StartPage.Difficulty;
                skin.Text(StartRect(946,43,72,33),difficulty ? "1 of 2" : "2 of 2",15*S,skin.Ink,true);
                if (difficulty) DrawDifficulty(); else DrawTutorialSetup();
                return;
            }

            if (MenuRow(0,"Tutorial",true))
            {
                var defaults = office.RosterDefaults;
                SetupTutorial(defaults,defaults.seed);
            }
            MenuRow(1,"Campaign",false,false);
            MenuRow(2,"Sandbox",false,false);
            if (MenuRow(3,"Back")) startPage = StartPage.Title;
        }

        // TitleFolio contains the original launch screen artwork at twice its design size.
        // Button text and hit areas stay live. The lower strip holds the vignette and hover faces.
        void DrawTitleFolio(Rect screen)
        {
            folio ??= Resources.Load<Texture2D>("TitleFolio");
            float s = Mathf.Min(screen.height/810f, Mathf.Max(screen.width/1440f,
                Mathf.Min(screen.width/600f,screen.height/910f)));
            float left = screen.width*.9435f - 532*s;
            float top = screen.center.y - 339*s;
            Rect Part(float x,float y,float w,float h) => new(left+x*s,top+y*s,w*s,h*s);
            void Art(Rect dest, float x, float y, float w, float h)
            {
                if (Event.current.type == EventType.Repaint)
                    GUI.DrawTextureWithTexCoords(dest,folio,new Rect(x/608,1-(y+h)/960,w/608,h/960));
            }

            Art(screen,7,749,86,47);
            Art(Part(0,0,608,728),0,0,608,728);
            bool Row(int index, string label, int hover = -1)
            {
                var hit = Part(109,257.75f+index*67.95f,386.3f,55.2f);
                if (hover>=0 && Hot(hit)) Art(hit,109,736+70*hover,386.3f,55.2f);
                var ink = index==0 ? skin.AccentText : hover<0 ? new Color32(128,125,115,255) : skin.Ink;
                var rect = hit;
                rect.xMin += 64*s;
                rect.xMax -= 46*s;
                skin.Text(rect,label,22*s,ink,false,TextAnchor.MiddleLeft);
                return hover>=0 && RosterClick(hit);
            }
            if (Row(0,"New Game",0)) startPage = StartPage.Mode;
            if (saveSlots == null) RefreshSlots();
            if (Row(1,"Continue",saveSlots.Count > 0 ? 1 : -1)) RequestLoad(null);
            if (Row(2,"Load Game",1)) OpenSaves(false);
            if (Row(3,"Settings",1)) startPage = StartPage.Sound;
            if (Row(4,"Quit",2)) ExitGame();
            DebugToggle(Part(111,601,148,34),s);
        }

        bool MenuRow(int index, string label, bool primary = false, bool enabled = true)
        {
            var r = StartRect(540,232+index*68,480,56);
            if (primary) skin.Primary(r,Hot(r));
            else if (enabled) skin.CardFace(r,Hot(r),false,true);
            else Box(r,Color.Lerp(skin.Paper,skin.Edge,.14f),skin.Radius*S);
            var ink = primary ? skin.AccentText : enabled ? skin.Ink : Color.Lerp(skin.Ink,skin.Paper,.45f);
            skin.Text(new Rect(r.x+22*S,r.y,r.width-80*S,r.height),label,21*S,ink,false,TextAnchor.MiddleLeft);
            if (primary || !enabled)
                skin.Symbol(new Rect(r.xMax-42*S,r.center.y-9*S,18*S,18*S),enabled ? Icon.Right : Icon.Lock,ink);
            return enabled && RosterClick(r);
        }

        Texture TitleArtwork()
        {
            if (Event.current.type != EventType.Repaint) return null;
            // Reuse the cover studio's High Ground artwork without consuming the simulation RNG.
            covers ??= Resources.Load<CoverLibrary>("CoverLibrary");
            if (covers == null || covers.layouts.Length == 0) return null;
            titleCover ??= covers.Arrange(0,Genre.Shonen);
            // Switching render targets can reset Unity's GUI projection on the first frame.
            var matrix = GUI.matrix;
            try { return coverRenderer.Render(covers,titleCover,true,-1); }
            finally { GUI.matrix = matrix; }
        }

        void DrawTitleCover(Texture cover)
        {
            if (Event.current.type != EventType.Repaint) return;
            var saved = GUI.matrix;
            var book = StartRect(46,42,384,576);
            GUIUtility.RotateAroundPivot(-5,book.center);
            try
            {
                Box(StartRect(58,58,384,576),Shade);
                Box(StartRect(52,50,384,576),skin.Edge);
                Box(StartRect(50,47,384,576),skin.Paper);
                Box(book,skin.Trim);
                Texture(Inset(book,4*S),cover,Color.white);
                Box(StartRect(50,46,376,32),skin.Accent);
                skin.Text(StartRect(62,46,352,32),"VOL. 01                       JAN 1980",15*S,skin.AccentText,true);
                Box(StartRect(50,488,376,126),skin.Paper);
                skin.Text(StartRect(58,487,360,64),"My Manga",55*S,skin.Ink);
                skin.Text(StartRect(58,542,360,66),"Publisher",58*S,skin.Accent);
                Box(StartRect(55,46,3,568),new Color(0,0,0,.15f));
            }
            finally { GUI.matrix = saved; }
        }

        void SetupCard(int y,int height)
        {
            FramedBox(StartRect(532,y,496,height),skin.Edge,skin.Card,S,skin.Radius*S);
        }

        void SetupLabel(int y,string text,int size=16) =>
            skin.Text(StartRect(549,y,465,31),text,size*S,skin.Ink,false,TextAnchor.MiddleLeft);

        void DebugToggle(Rect row, float scale)
        {
            var box = new Rect(row.x,row.y+6*scale,22*scale,22*scale);
            FramedBox(box,Hot(row) ? skin.Accent : skin.Edge,office.DebugMode ? skin.Accent : skin.Card,scale,3*scale);
            if (office.DebugMode) skin.Symbol(Inset(box,4*scale),Icon.Check,skin.AccentText);
            var label=row;
            label.xMin+=31*scale;
            skin.Text(label,"Debug mode",16*scale,skin.Ink,false,TextAnchor.MiddleLeft);
            if (Click(row)) office.ToggleDebugMode();
        }

        void DrawDifficulty()
        {
            SetupCard(118,93);
            SetupLabel(123,"Publisher world",18);
            int count=tutorial.rivals;
            int? changed=DrawSlider(StartRect(550,157,459,46),S,3,"Rival publishers",count.ToString(),count,10,200);
            if (changed.HasValue) tutorial.SetWorldSize(changed.Value);
            SetupCard(226,254);
            SetupLabel(234,"Rival AI",18);
            skin.Text(StartRect(837,234,171,31),RivalDifficulty,16*S,skin.Ink,false,TextAnchor.MiddleRight);
            DrawRivalProduction();
            SetupLabel(505,"Rival settings lock at game start.",15);
            if (!GameMenuOpen) DebugToggle(StartRect(861,503,159,34),S);
            if (DirButton(StartRect(540,566,155,48),"Back")) { BackFromStart(); return; }
            if (DirButton(StartRect(710,566,310,48),"Create Studio",true))
            {
                sliding=null;
                startPage=StartPage.Tutorial;
            }
        }

        void DrawTutorialSetup()
        {
            SetupCard(119,108);
            Box(StartRect(549,135,76,76),skin.Tab,skin.Radius*S);
            DrawBadge(StartRect(565,151,44,44),DashboardAction.Books,skin.Trim);
            skin.Text(StartRect(643,132,360,27),"Company name",17*S,skin.Ink,false,TextAnchor.MiddleLeft);
            tutorial.company = DirInput(StartRect(643,166,366,43),tutorial.company ?? "",32,"Company name");
            SetupLabel(251,"Tutorial rules",18);
            void Preset(int x,int y,int width,string label,string value)
            {
                var r=StartRect(x,y,width,62);
                FramedBox(r,skin.Edge,Color.Lerp(skin.Edge,skin.Paper,.88f),S,3*S);
                skin.Text(StartRect(x+7,y+4,width-27,22),label,14*S,skin.Ink,false,TextAnchor.MiddleLeft,false);
                skin.Symbol(StartRect(x+width-19,y+8,12,12),Icon.Lock,skin.Ink);
                skin.Text(StartRect(x+7,y+25,width-14,30),value,16*S,skin.Ink,false,TextAnchor.MiddleLeft);
            }
            Preset(540,298,100,"Location","Japan");
            Preset(646,298,140,"Start date","January 1980");
            Preset(792,298,112,"Difficulty",RivalDifficulty);
            Preset(910,298,110,"Roster","Dynamic");
            Preset(540,372,236,"Main genre     Shonen","+10% sales, +10% XP, +15% fans");
            Preset(784,372,236,"Secondary     Kodomo","+5% sales, +5% fans");
            Box(StartRect(540,457,480,1),skin.Edge);
            SetupLabel(466,"Starting funds   $50,000       Loan   $50,000       0 fans");
            bool ready = !string.IsNullOrWhiteSpace(tutorial.company);
            SetupLabel(514,!ready ? "Enter your company name." : setupError ?? (GameMenuOpen ?
                "Restarts the year and keeps your office layout." : "Choose one of three editors. The tutorial starts paused."));
            if (DirButton(StartRect(540,566,135,48),"Back")) { BackFromStart(); return; }
            if (DirButton(StartRect(690,566,330,48),"Choose First Editor",ready,ready)) office.WithLoadingScreen(BeginTutorial);
        }
    }
}
