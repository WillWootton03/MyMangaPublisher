using System;
using System.Collections.Generic;
using MyMangaPublisher.Gameplay;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        const int TitlesPerPage = 6, ScoresPerPage = 10;
        static readonly string[] Cycles = { "Weekly", "Biweekly", "Monthly", "One-shot" };
        readonly List<Employee> editors = new();
        readonly List<Mangaka> artists = new();
        PublishingDesk desk;
        MangaTitle selectedTitle;
        string draftName;
        int editorIndex, artistIndex, primary, secondary, arcLength, offerIndex;
        int catalogPage, scorePage, releaseTab, seenReleases;
        ReleaseCycle schedule;
        Genre draftGenre;
        public bool PublishingOpen { get; private set; }
        public bool HiringOpen => PublishingOpen && yearTab == HiringTab;
        public bool CanPublish => office.World != null && (office.DebugMode || office.World.Year!=null) && !office.World.AwaitingEditor &&
            office.World.Settings.mode != RosterMode.WorldPreview;

        public void ForgetPublishingRoster()
        {
            desk = null;
            ResetYearPanel();
            editors.Clear();
            artists.Clear();
            selectedTitle = null;
            draftCover = editingCover = null;
            coverRenderer.Clear();
            PublishingOpen = false;
        }

        public void TogglePublishing(bool hiringPage = false)
        {
            ResetInbox();
            showingAcceptance=false;
            Typing = false;
            researchChoice=null;
            agreementMenu=scheduleMenu=false;
            picking = PublishPick.Closed;
            choosingOrder = false;
            filterDraft = null;
            editingCover = null;
            gesture.End();
            coverRenderer.Clear();
            office.Sound?.PlayEffect("ui_key");
            if (PublishingOpen) { PublishingOpen = false; return; }
            if (!CanPublish) return;
            PublishingOpen = true;
            Dismiss();
            if (desk != office.World.Publishing)
            {
                desk = office.World.Publishing;
                covers = Resources.Load<CoverLibrary>("CoverLibrary");
                fantasy = Array.FindIndex(covers.themes,t=>t.topic=="Fantasy");
                allChoices = false;
                coverRoll = new GameRandom(office.World.Settings.seed);
                editors.Clear();
                artists.Clear();
                editors.AddRange(office.World.Market.Staff(office.World.Player));
                artists.AddRange(office.World.Mangaka.Values);
                editors.Sort((a,b)=>a.RosterOrder.CompareTo(b.RosterOrder));
                artists.Sort((a,b)=>a.RosterOrder.CompareTo(b.RosterOrder));
                seenReleases = 0;
                catalogPage = 0;
                if (office.World.Year==null) NewTitle();
            }
            if (office.World.Year!=null)
            {
                office.SyncStations();
                RefreshStaff();
                companyPage=0;
                offerId=confirmation=companyFeedback=null;
                if (hiringPage) OpenHiring();
                else yearTab=desk.Pending!=null ? 0 : 1;
            }
            if (desk.Pending != null || seenReleases != desk.Releases)
                SelectTitle(desk.Pending ?? desk.LastPublished);
        }

        void NewTitle()
        {
            selectedTitle = null;
            coverRenderer.Clear();
            draftName = "";
            editorIndex = Math.Max(0,editors.FindIndex(e=>desk.Assigned(e)<e.PenaltyFreeSlots));
            artistIndex = Math.Max(0,artists.FindIndex(a=>!desk.Busy(a)));
            draftGenre = OpeningGenre;
            primary = fantasy;
            secondary = -1;
            customArtwork = false;
            RefreshArtwork();
            schedule = ReleaseCycle.Weekly;
            arcLength = StoryRules.Range(ArcKind.Beginning,schedule).min;
        }

        void PrepareCover(MangaTitle title)
        {
            if (title.ledger==null || title.ledger.artworkReady) return;
            var random=new GameRandom(CoverSeed(title.artistId,title.genre,title.topic,title.secondTopic));
            title.cover=covers.Generate(random,title.genre,title.topic,title.secondTopic);
            title.ledger.artworkReady=true;
        }

        void SelectTitle(MangaTitle title)
        {
            showingAcceptance=false;
            PrepareCover(title);
            selectedTitle = title;
            seenReleases = desk.Releases;
            scorePage = Math.Max(0,(title.scores.Count-1)/ScoresPerPage);
            releaseTab = 0;
            offerIndex = 0;
            if (!title.completed && title.NeedsArc) PickOffer(0);
            for (int i=0; i<desk.Catalog.Count; i++)
                if (desk.Catalog[i]==title) { catalogPage = i/TitlesPerPage; break; }
        }

        void DrawPublishing()
        {
            var year=office.World.Year;
            bool inbox=yearTab==1 && year!=null;
            if (inbox) GatherPitches(year.Data.inbox,pitchRows);
            if (openPitch!=null && (!inbox || !pitchRows.Contains(openPitch) || !string.IsNullOrEmpty(year.Data.notice)))
                ClosePitch();
            if (openPitch==null) { DrawPublishingPage(inbox); return; }

            // The parent remains visible, but only the top dialog handles input.
            if (Event.current.type==EventType.Repaint)
            {
                bool enabled=GUI.enabled;
                GUI.enabled=false;
                try { DrawPublishingPage(inbox); }
                finally { GUI.enabled=enabled; }
            }
            DrawPitchDialog(year);
        }

        void DrawPublishingPage(bool inbox)
        {
            if (selectedTitle?.completed==true)
            {
                if (editingCover!=null) CloseStudio(false);
                if (picking==PublishPick.Editor) picking=PublishPick.Closed;
            }
            const int top = -102;
            if (ClickedOutside(Dir(0,top,1040,716)))
            {
                if (!DismissPublishingLayer()) TogglePublishing();
                return;
            }
            Box(new Rect(0,0,layout.Width,layout.Height),new Color(0,0,0,.55f));
            Box(Dir(0,top+6,1040,716),Shade,skin.Radius*S);
            Box(Dir(0,top,1040,716),skin.Edge,skin.Radius*S);
            Box(Dir(2,top+2,1036,712),skin.Paper,skin.Radius*S);
            skin.Banner(Dir(1,top+1,1038,58));
            bool accepted=showingAcceptance && yearTab==0 && editingCover==null && picking==PublishPick.Closed;
            string heading=editingCover!=null ? "Backdrop Studio" : yearTab==HiringTab ? "Hiring" :
                inbox ? "Editorial Inbox" : accepted ? "Offer accepted" : "Publishing menu";
            if (inbox)
            {
                var mail=Dir(21,top+20,24,18);
                FramedBox(mail,skin.Trim,skin.Tab,2*S,2*S);
                var fold=new Vector2(mail.center.x,mail.center.y+2*S);
                Spoke(mail.min+Vector2.one*S,fold,skin.Trim,2*S);
                Spoke(fold,new Vector2(mail.xMax-S,mail.y+S),skin.Trim,2*S);
            }
            skin.Text(Dir(inbox ? 56 : 22,top,inbox ? 218 : 253,58),heading,26*S,skin.Head,false,TextAnchor.MiddleLeft);
            if (inbox)
            {
                var counter=Dir(280,top+13,110,32);
                FramedBox(counter,Color.Lerp(skin.Trim,skin.Tab,.5f),skin.Tab,S,4*S);
                skin.BuildText(counter,pitchRows.Count==1 ? "1 Pitch" : $"{pitchRows.Count} Pitches",15*S,skin.Trim);
            }
            var clock = office.Clock;
            skin.Text(Dir(475,top,490,58),$"{(office.World.Year==null ? "TEST" : Cash(office.World.Player.cashCents))}     {clock.Year}   MONTH {clock.Month:00}   WEEK {clock.Week}",16*S,
                skin.Trim,true,TextAnchor.MiddleRight);
            if (yearTab==0 && picking==PublishPick.Closed && editingCover==null && CanPublish &&
                DirButton(Dir(291,top+10,162,37),accepted && HasNewTitle ? "Next signing" : "My mangaka"))
            {
                if (accepted && HasNewTitle) OpenSignedTitle();
                else OpenDirectory(RosterPool.Mangaka);
                return;
            }
            if (Utility(Dir(981,top+11,41,36),Icon.Close,""))
            {
                GUI.FocusControl(null);
                if (!DismissPublishingLayer()) TogglePublishing();
                return;
            }
            bool overlay=editingCover!=null || picking!=PublishPick.Closed;
            if (!overlay) { DrawPublishingBody(); return; }
            // A read-only copy of the current page stays underneath the picker.
            if (Event.current.type==EventType.Repaint)
            {
                bool enabled=GUI.enabled;
                GUI.enabled=false;
                try { DrawPublishingBody(); }
                finally { GUI.enabled=enabled; }
                Box(Dir(1,-43,1038,656),new Color(.025f,.04f,.06f,.58f));
            }
            if (editingCover!=null)
            {
                menuScale=.92f;
                try
                {
                    if (ClickedOutside(Dir(6,-33,1028,642))) { DismissPublishingLayer(); return; }
                    PanelCard(6,-33,1028,642);
                    DrawStudio();
                }
                finally { menuScale=1; }
            }
            else DrawChoices();
        }

        void DrawPublishingBody()
        {
            if (office.World.Year!=null && DrawYearPanel()) return;
            Box(Dir(322,-24,1,542),skin.Edge);
            DrawCatalog();
            if (selectedTitle==null && office.World.Year!=null)
            {
                Line(348,78,660,office.World.Year.UnreadPitches>0 ? "New Editorial Mail" :
                    "Review pitches in the Editorial Inbox.",19,true);
                Line(348,120,660,"Assign an editor to a workstation with a computer and chair.");
                if (YearButton(348,182,246,"Open Inbox",true,true)) yearTab=1;
                InboxBadge(Dir(348,182,246,37),office.World.Year.UnreadPitches);
                if (YearButton(607,182,246,"Hire staff")) OpenHiring();
            }
            else if (selectedTitle==null) DrawDraft();
            else DrawRelease();
            if (!PublishingOpen) return;
            Box(Dir(20,533,1000,1),skin.Edge);
            DrawAdvance();
        }

        void DrawCatalog()
        {
            Line(20,-21,130,$"Titles   {desk.Catalog.Count}",19,true);
            if (office.World.Year!=null)
            {
                if (DirButton(Dir(158,-25,144,38),"Company")) { showingAcceptance=false; yearTab=1; }
                if (selectedTitle!=null) InboxBadge(Dir(158,-25,144,38),office.World.Year.UnreadPitches);
            }
            else if (DirButton(Dir(158,-25,144,38),"+  New title",selectedTitle==null)) NewTitle();
            if (desk.Catalog.Count==0)
            {
                Line(22,53,270,"No titles in production",17,true);
                Line(22,88,270,office.World.Year==null ? "Choose an editor and mangaka" : "Review your pitches");
                Line(22,114,270,"to start your first title.");
                return;
            }
            for (int i=0; i<TitlesPerPage; i++)
            {
                int index = catalogPage*TitlesPerPage+i;
                if (index>=desk.Catalog.Count) break;
                var title = desk.Catalog[index];
                int y = 30+i*72;
                var row = Dir(20,y,282,65);
                bool active = title==selectedTitle;
                Box(row,active ? skin.Accent : skin.Edge,skin.Radius*S);
                Box(Inset(row,(active ? 3 : 1)*S),Hot(row) ? skin.Hover : skin.Card,skin.Radius*S);
                PrepareCover(title);
                DrawCover(Dir(28,y+6,35,53),title.cover,title.name,false);
                Line(72,y+4,217,skin.FitTitle(title.name,217*S,16*S,false),16,true);
                string state = title.completed ? "Complete" : title.NeedsArc ? "Choose arc" :
                    !title.vacant && desk.Editor(title).paidLeave ? "Editor away" :
                    title.burnout ? "Hiatus" : title.approvedBreak || title.pace==WorkPace.Break ? "On break" : Cycles[(int)title.cycle];
                Chip(Dir(72,y+34,108,24),state);
                Chip(Dir(185,y+34,105,24),title.scores.Count+" published");
                if (RosterClick(row)) SelectTitle(title);
            }
            Pager(20,476,282,ref catalogPage,desk.Catalog.Count,TitlesPerPage);
        }

        void Pager(int x, int y, int width, ref int pageIndex, int count, int size)
        {
            int pages = Math.Max(1,(count+size-1)/size);
            if (DirButton(Dir(x,y,44,36),"<",false,pageIndex>0)) pageIndex--;
            if (DirButton(Dir(x+width-44,y,44,36),">",false,pageIndex+1<pages)) pageIndex++;
            skin.Text(Dir(x+44,y,width-88,36),$"{pageIndex+1}     {pages}",15*S,skin.Ink);
        }

        int Choice(int y, string label, string value, bool enabled = true)
        {
            Line(348,y+4,174,label,16,true);
            skin.Text(Dir(568,y,400,36),value,16*S,skin.Ink);
            if (DirButton(Dir(524,y,40,36),"<",false,enabled)) return -1;
            if (DirButton(Dir(972,y,40,36),">",false,enabled)) return 1;
            return 0;
        }

        string EditorCaption(Employee e) =>
            $"{e.name}    {e.WeeklyTicks} ticks    {desk.Assigned(e)} of {e.PenaltyFreeSlots} slots";

        void DrawDraft()
        {
            Line(348,-22,650,"New title",22,true);
            if (editors.Count==0 || artists.Count==0) { Line(348,32,655,"No staff available."); return; }
            Line(348,32,164,"Title",16,true);
            draftName = DirInput(Dir(524,25,358,40),draftName,48,suggestedName);
            if (DirButton(Dir(890,25,122,40),"Randomized"))
            {
                suggestedName = covers.Title(coverRoll,draftGenre,primary,secondary,false);
                draftName = "";
            }
            var artist = artists[artistIndex];
            PickField(83,PublishPick.Editor,"Editor",EditorCaption(editors[editorIndex]));
            PickField(137,PublishPick.Mangaka,"Mangaka",desk.Busy(artist) ? "No available mangaka" : $"{artist.name}    T{artist.tier}");
            PickField(191,PublishPick.Genre,"Genre",draftGenre.ToString());
            PickField(245,PublishPick.Topic,"Topic",StoryRules.Topics[primary]);
            if (!SecondaryAvailable) secondary=-1;
            PickField(299,PublishPick.Secondary,"Second topic",!SecondaryAvailable ? "Tier 2    Secondary topic research" :
                secondary<0 ? "None" : StoryRules.Topics[secondary],285,SecondaryAvailable);
            var thumb = Dir(849,83,136,204);
            DrawCover(thumb,draftCover,DraftTitle,true);
            if (RosterClick(thumb) || DirButton(Dir(824,299,188,38),"Edit cover")) OpenStudio();
            Line(348,357,164,"Schedule",16,true);
            for (int i=0; i<Cycles.Length; i++)
                if (DirButton(Dir(524+i*123,353,119,36),Cycles[i],(int)schedule==i))
                {
                    schedule = (ReleaseCycle)i;
                    arcLength = StoryRules.Range(ArcKind.Beginning,schedule).min;
                }
            DrawLength(407,ArcKind.Beginning,schedule);
            int fit = StoryRules.Fit(draftGenre,primary,secondary,ArcKind.Beginning);
            double points = ChapterProduction.LockedBase(artist,draftGenre,fit/100d);
            int delay = office.Clock.WorkStep>0 ? 1 : 0;
            Line(348,468,402,$"Fit {fit}%     Base {points:0.00} per tick",16,true);
            Line(348,493,404,delay==0 ? "Starts this week" : "Starts next week after the current ticks",14);
            bool start = !desk.Busy(artist) && !office.Clock.Finished;
            if (DirButton(Dir(767,465,245,48),"Start production",start,start))
            {
                var title = desk.Start(DraftTitle,editors[editorIndex],artist,draftGenre,primary,secondary,
                    schedule,arcLength,office.Clock.AbsoluteWeek+delay);
                title.cover = draftCover;
                SelectTitle(title);
            }
        }

        void DrawLength(int y, ArcKind kind, ReleaseCycle cycle)
        {
            var (low,high) = StoryRules.Range(kind,cycle);
            int direction = Choice(y,cycle==ReleaseCycle.OneShot ? "Length" : kind+" arc",
                low==high ? "1 chapter" : $"{arcLength} chapters     ({low} - {high})",low!=high);
            arcLength = Mathf.Clamp(arcLength+direction,low,high);
        }

        void DrawRelease()
        {
            var t = selectedTitle;
            Line(348,-23,t.completed ? 664 : 511,t.name,22,true);
            if (!t.completed && DirButton(Dir(869,-27,143,36),"Edit cover")) OpenStudio();
            string topics = StoryRules.Topics[t.topic] + (t.secondTopic<0 ? "" : " + "+StoryRules.Topics[t.secondTopic]);
            Chip(Dir(348,12,96,30),t.genre.ToString());
            Chip(Dir(451,12,228,30),topics);
            Chip(Dir(686,12,111,30),Cycles[(int)t.cycle]);
            var artist=desk.Artist(t);
            var name=Dir(804,12,208,30);
            if (Hot(name))
            {
                FramedBox(name,skin.Accent,skin.Hover,S,3*S);
                skin.Text(Inset(name,3*S),artist.name,14*S,skin.Ink);
            }
            else Chip(name,artist.name);
            if (Click(name)) { OpenDirectory(RosterPool.Mangaka,artist); return; }
            Stat(348,t.completed ? "FINAL ARC QUALITY" : "CURRENT ARC QUALITY",t.ChaptersInArc>0 ? t.ArcQuality.ToString("0.0")+"%" : "—");
            Stat(516,"LAST CHAPTER",t.scores.Count==0 ? "—" : t.scores[^1]+"%");
            Stat(684,"TITLE AVERAGE",t.scores.Count>0 ? t.Overall.ToString("0.0")+"%" : "—");
            Stat(852,"POPULARITY",t.popularity.ToString("0.00"));
            bool test=office.DebugMode && !t.completed;
            if (!test && releaseTab==2) releaseTab=0;
            int width=test ? 216 : 328;
            string tab=t.completed ? "Summary" : t.NeedsArc ? "Choose arc" : "Production";
            if (DirButton(Dir(348,139,width,38),tab,releaseTab==0)) releaseTab = 0;
            if (DirButton(Dir(356+width,139,width,38),"Chapter history",releaseTab==1)) releaseTab = 1;
            if (test && DirButton(Dir(796,139,216,38),"Test values",releaseTab==2)) releaseTab = 2;
            if (releaseTab==1) DrawScores(t);
            else if (t.completed) DrawCompleted(t);
            else if (releaseTab==2) DrawTuning(t);
            else if (t.NeedsArc) DrawArcOffers(t);
            else DrawProduction(t);
        }

        void TitleArtistCard(MangaTitle t, int y)
        {
            var artist=desk.Artist(t);
            var card=Dir(704,y,308,202);
            FramedBox(card,Hot(card) ? skin.Accent : skin.Edge,Hot(card) ? skin.Hover : skin.Card,S,skin.Radius*S);
            ArtistCard(704,y,308,artist,t.genre,false,profileLink:true);
            if (Click(card)) OpenDirectory(RosterPool.Mangaka,artist);
        }

        static string ChapterCash(TitleLedger l)
        {
            // Older saves lack the last receipt. Only infer it if the lifetime rate is unambiguous.
            if (l.lastRevenue!=0 || l.lastCopies==0) return Cash(l.lastRevenue);
            if (l.copies==l.lastCopies) return Cash(l.revenue);
            if (l.copies>0 && (l.revenue==l.copies*50 || l.revenue==l.copies*100))
                return Cash(l.lastCopies*(l.revenue/l.copies));
            return "—";
        }

        void ChapterSales(TitleLedger l, int y)
        {
            void Value(int x, int w, string label, string value)
            {
                skin.Text(Dir(x,y,w,22),label,13*S,skin.Ink,true);
                skin.Text(Dir(x,y+22,w,26),value,16*S,skin.Ink);
            }
            Value(348,96,"COPIES SOLD",l.lastCopies.ToString("N0"));
            Value(446,104,"SERIES FANS",l.seriesFans.ToString("N0"));
            Value(552,138,"REVENUE",ChapterCash(l));
            Line(348,y+47,342,$"Last chapter     +{l.lastGain:N0} fans     −{l.lastLoss:N0} fans",14);
        }

        void DrawCompleted(MangaTitle t)
        {
            DrawCover(Dir(348,207,130,195),t.cover,t.name,true);
            Line(492,209,200,t.ledger?.ending ?? "Completed",19,true);
            Line(492,245,200,t.scores.Count==1 ? "1 chapter" : $"{t.scores.Count} chapters");
            if (t.ledger!=null)
            {
                Line(492,288,200,"Lifetime sales",14,true);
                Line(492,318,200,$"{t.ledger.copies:N0} copies");
                Line(492,348,200,Cash(t.ledger.revenue),18,true);
                ChapterSales(t.ledger,431);
            }
            TitleArtistCard(t,207);
        }

        void Stat(int x, string label, string value)
        {
            Box(Dir(x,54,160,70),skin.Card,skin.Radius*S);
            skin.Text(Dir(x+4,57,152,26),label,13*S,skin.Ink,true);
            skin.Text(Dir(x+4,80,152,40),value,24*S,skin.Ink);
        }

        static readonly string[] Presets = { "Full Production", "Encouragement", "Ideation", "Balanced",
            "Take It Easy", "Creative Recovery", "Relaxed Production", "Break" };

        string TickStatus(MangaTitle t)
        {
            string pace = Presets[(int)t.activePace];
            if (t.burnout || t.interruptedWeeks>0) return $"{pace}   •   Paused";
            int tick = Math.Min(t.ticksUsed,t.budget);
            string status = tick==t.budget ? "   •   Done" :
                t.lastAction==TickAction.Production ? "" : $"   •   {t.lastAction}";
            return $"{pace}   •   Tick {tick} of {t.budget}{status}";
        }

        void DrawProduction(MangaTitle t)
        {
            if (t.vacant || !office.World.Employees.ContainsKey(Guid.Parse(t.editorId)))
            {
                PickField(199,PublishPick.Editor,"Vacancy","Assign an editor",488,editors.Count>0);
                Line(348,260,660,"Paused until an editor is assigned. Hire through Company.");
                ProductionDetails(t);
                return;
            }
            var e = desk.Editor(t);
            if (e.paidLeave)
            {
                Line(348,199,660,$"Editor    {e.name}    •    Paid leave    {LeaveDuration(e)}",17,true);
                Line(348,246,660,"Production paused. Your editor stays assigned and you keep your progress.");
                Line(348,284,660,"Work resumes automatically on return. Late sales penalties still apply.",15);
                ProductionDetails(t);
                return;
            }
            bool started = desk.CurrentTick>0 && t.startWeek<=desk.TickWeek;
            var next = string.IsNullOrEmpty(t.nextEditorId) ? e : office.World.Employees[Guid.Parse(t.nextEditorId)];
            PickField(199,PublishPick.Editor,started ? "Next editor" : "Editor",EditorCaption(next),488);
            Line(348,236,664,"Work                 Motivation                 Inspiration                 Stress relief",14,true);
            int delta = Choice(265,started ? "Next week" : "Weekly plan",
                Presets[(int)t.pace]+"   ("+ProductionPlan.Split(t.pace)+")");
            if (delta!=0) t.pace=(WorkPace)(((int)t.pace+delta+Presets.Length)%Presets.Length);
            string state = office.World.Year!=null && !office.World.Year.CanWork(e) ? "Needs a workstation" : t.burnout ? "Burnout hiatus" :
                t.approvedBreak ? "Approved break    1 week" :
                t.interruptedWeeks>0 ? $"{t.lastEvent}     {t.interruptedWeeks} weeks" :
                t.startWeek>office.Clock.AbsoluteWeek ? "Starts next week" :
                (started ? t.activePace : t.pace)==WorkPace.Break ? "On break" :
                $"Chapter {t.scores.Count+1}     Weeks {t.workWeeks} of {t.Weeks}";
            const int left=348, width=342;
            Line(left,310,width,state,16,true);
            Box(Dir(left,340,width,5),skin.Edge);
            if (started && t.budget>0 && t.ticksUsed>0)
                Box(Dir(left,340,width*(float)t.ticksUsed/t.budget,5),new Color32(43,152,78,255));
            string live = started ? TickStatus(t) :
                $"{t.Arc.kind}   {t.ChaptersInArc} of {t.Arc.length}   •   Extra titles {ChapterProduction.Overload(e,desk.Assigned(e))}";
            Line(left,349,width,live,14);
            ProductionDetails(t);
        }

        void ProductionDetails(MangaTitle t)
        {
            const int left=348, width=342;
            var artist=desk.Artist(t);
            Chip(Dir(left,378,96,28),$"Stress {artist.stress:0.#}");
            Chip(Dir(left+101,378,118,28),$"Motivation {artist.motivation:0.#}");
            Chip(Dir(left+224,378,118,28),$"Inspiration {artist.inspiration:0.#}");
            if (office.DebugMode)
                Line(left,406,width,$"Base {t.Arc.lockedBase:0.00} per tick",14);
            if (t.ledger!=null) ChapterSales(t.ledger,431);
            else if (office.World.Settings.IsStart && t.lastCalculation.HasValue)
                Line(left,467,width,$"Launch est.   {t.launchPreview.sales:N0} copies     {t.launchPreview.fans:N0} fans",14,true);
            if (t.lastEvent!=ProductionEvent.None)
                Line(left,503,width,$"Week {t.lastEventWeek}    •    {t.lastEvent}    {(t.lastEventTick==0 ? "at close" : "tick "+t.lastEventTick)}",14,true);
            TitleArtistCard(t,309);
        }

        void DrawScores(MangaTitle t)
        {
            if (t.scores.Count==0) { Line(348,210,664,"No chapters published yet."); return; }
            for (int i=0; i<ScoresPerPage; i++)
            {
                int chapter = scorePage*ScoresPerPage+i+1;
                if (chapter>t.scores.Count) break;
                int y = 188+28*i;
                if (i%2==0) Box(Dir(348,y,664,28),skin.Card);
                var arc = t.arcs.FindLast(a=>a.firstChapter<=chapter);
                Line(360,y,176,$"Chapter {chapter}",15);
                Line(551,y,252,t.cycle==ReleaseCycle.OneShot ? "One-shot" : arc.kind.ToString(),15);
                Line(811,y,184,$"{t.scores[chapter-1]}%",15,true,true);
            }
            Pager(348,480,664,ref scorePage,t.scores.Count,ScoresPerPage);
        }

        void DrawTuning(MangaTitle t)
        {
            var a = desk.Artist(t);
            desk.SwingPercent += Choice(190,"All titles • swing",$"±{desk.SwingPercent}% per work tick");
            desk.EventPercent += Choice(231,"Series events",$"{desk.EventPercent}% per usable tick");
            if (DirButton(Dir(348,273,664,32),desk.StaffEvents ? "Weekly editor events   •   On" : "Weekly editor events   •   Off",desk.StaffEvents))
                desk.StaffEvents=!desk.StaffEvents;
            if (t.completed || t.vacant) return;
            a.stress = Tweak(315,"Stress",a.stress,!t.burnout,99);
            a.motivation = Tweak(357,"Motivation",a.motivation);
            a.inspiration = Tweak(399,"Inspiration",a.inspiration);
            var e = desk.Editor(t);
            bool locked = desk.CurrentTick>0 && t.startWeek<=desk.TickWeek;
            string ticks = locked && t.budget!=e.WeeklyTicks ?
                $"{t.budget} this week   •   {e.WeeklyTicks} at new level" : $"{e.WeeklyTicks} usable ticks";
            int levelChange = Choice(441,"Editor level",$"{e.level}     {ticks}");
            if (levelChange!=0) desk.SetTestLevel(e,Mathf.Clamp(e.level+levelChange,1,30));
            Line(348,485,664,$"Ideation {e.Rating(Skill.Ideation)}     Encouragement {e.Rating(Skill.Encouragement)}     Scheduling {e.Rating(Skill.Scheduling)}     •     Events {desk.EventsThisWeek} of 3",14);
        }

        float Tweak(int y, string label, float value, bool enabled = true, float max = 100)
        {
            int change = Choice(y,label,value.ToString("0.0"),enabled);
            return change==0 ? value : Mathf.Clamp(value+change*5,0,max);
        }

        void PickOffer(int index)
        {
            offerIndex = index;
            var kind=selectedTitle.choices[index].kind;
            var range=StoryRules.SuggestedLength(kind,selectedTitle.cycle,office.World.Year?.Analysis(kind) ?? 0);
            // Reopening a proposal does not reroll its estimate or advance the simulation RNG.
            int seed=Guid.Parse(selectedTitle.id).GetHashCode() ^ selectedTitle.arcs.Count*397 ^ (int)kind;
            arcLength=new System.Random(seed).Next(range.min,range.max+1);
        }

        void DrawArcOffers(MangaTitle t)
        {
            Line(348,197,664,$"{t.Arc.kind} finished    Choose the next arc",18,true);
            for (int i=0; i<t.choices.Length; i++)
            {
                var choice = t.choices[i];
                if (DirButton(Dir(348+i*224,252,216,62),$"{choice.kind}    {choice.low}–{choice.high}%",i==offerIndex))
                    PickOffer(i);
            }
            var kind = t.choices[offerIndex].kind;
            int level=office.World.Year?.Analysis(kind) ?? 0;
            int max=StoryRules.SuggestedLength(kind,t.cycle,0).max;
            int delta=Choice(336,kind+" arc",arcLength+" chapters");
            arcLength=Mathf.Clamp(arcLength+delta,1,max);
            var bar=Dir(349,389,661,18);
            if (Event.current.type is EventType.MouseDown or EventType.MouseDrag && Event.current.button==0 && Hot(bar))
            {
                arcLength=Mathf.Clamp(1+(int)((Event.current.mousePosition.x-bar.x)*max/bar.width),1,max);
                Event.current.Use();
            }
            if(Event.current.type==EventType.Repaint)
            {
                for(int i=1;i<=max;i++)
                {
                    Color color=StoryRules.LengthHint(kind,t.cycle,level,i) switch
                    {
                        3=>new Color32(56,158,88,255),2=>new Color32(231,183,65,255),
                        1=>new Color32(208,95,70,255),_=>skin.Edge
                    };
                    Box(Dir(349+661f*(i-1)/max,389,661f/max+1,18),color);
                }
                Box(Dir(347+661f*(arcLength-.5f)/max,382,4,32),skin.Ink);
            }
            Line(348,426,656,level==0 ? "No analysis yet. Choose a chapter count." :
                level==3 ? "Analysis III    Green marks the exact range without a penalty." :
                level==2 ? "Analysis II    Green is the estimated best range." :
                "Analysis I    Yellow is the estimated range.",15,true);
            if (DirButton(Dir(758,464,254,48),"Begin arc",true))
            {
                desk.Choose(t,kind,arcLength);
                SelectTitle(desk.Pending ?? t);
            }
        }

        void DrawAdvance()
        {
            var pending = desk.Pending;
            if (pending!=null)
            {
                Line(20,557,736,"Next arc needed     "+pending.name,17,true);
                if (DirButton(Dir(768,549,244,48),"Choose arc",true)) SelectTitle(pending);
                return;
            }
            bool ready = !office.Clock.Finished && (desk.Catalog.Count>0 || office.World.Year!=null) &&
                office.World.Year?.DecisionRequired!=true;
            bool running = false;
            foreach (var t in desk.Active) if (t.pace!=WorkPace.Break && !t.vacant &&
                (office.World.Year==null || office.World.Year.CanWork(desk.Editor(t)))) { running=true; break; }
            string info = office.Clock.Finished ? "Calendar complete" :
                $"Active {desk.Active.Count}     Published {desk.Releases}";
            Line(20,559,396,info,14,true);
            if (office.DebugMode && DirButton(Dir(420,549,147,48),"+ 1 tick",false,ready))
            {
                int before=desk.Releases;
                office.FinishPublishingTick();
                if (office.World.Year!=null) RefreshStaff();
                if (desk.Pending!=null || desk.Releases!=before) SelectTitle(desk.Pending ?? selectedTitle ?? desk.LastPublished);
            }
            if (DirButton(Dir(575,549,178,48),"+ 1 week",false,ready)) AdvancePublishing(false);
            if (DirButton(Dir(768,549,244,48),"Next release",ready && running,ready && running)) AdvancePublishing(true);
        }

        void AdvancePublishing(bool untilRelease)
        {
            int before = desk.Releases;
            // Very high debug rates can interrupt every week.
            int remaining=52;
            do
            {
                office.FinishPublishingWeek();
            }
            while (untilRelease && !MonthRecapOpen && !HasNewTitle && --remaining>0 && before==desk.Releases && !office.Clock.Finished && desk.Pending==null && office.World.Year?.DecisionRequired!=true && office.World.Year?.Player.negative!=1);
            if (office.World.Year!=null) RefreshStaff();
            if (desk.Releases!=before)
            {
                var current = selectedTitle?.lastReleaseWeek==desk.LastPublished.lastReleaseWeek ? selectedTitle : desk.LastPublished;
                SelectTitle(desk.Pending ?? current);
            }
        }
    }
}
