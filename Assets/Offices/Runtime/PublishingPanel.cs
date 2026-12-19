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
        public bool CanPublish => office.DebugMode && office.World?.Settings.mode == RosterMode.PublishingTest;

        public void ForgetPublishingRoster()
        {
            desk = null;
            editors.Clear();
            artists.Clear();
            selectedTitle = null;
            draftCover = editingCover = null;
            coverRenderer.Clear();
            PublishingOpen = false;
        }

        public void TogglePublishing()
        {
            Typing = false;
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
                foreach (var e in office.World.Employees.Values)
                    if (e.role == Role.Editor && Guid.TryParse(e.employer,out var id) && office.World.Publishers[id].IsPlayer)
                        editors.Add(e);
                artists.AddRange(office.World.Mangaka.Values);
                editors.Sort((a,b)=>a.RosterOrder.CompareTo(b.RosterOrder));
                artists.Sort((a,b)=>a.RosterOrder.CompareTo(b.RosterOrder));
                seenReleases = 0;
                catalogPage = 0;
                NewTitle();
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
            draftGenre = Genre.Shonen;
            primary = fantasy;
            secondary = -1;
            customArtwork = false;
            RefreshArtwork();
            schedule = ReleaseCycle.Weekly;
            arcLength = StoryRules.Range(ArcKind.Beginning,schedule).min;
        }

        void SelectTitle(MangaTitle title)
        {
            selectedTitle = title;
            seenReleases = desk.Releases;
            scorePage = Math.Max(0,(title.scores.Count-1)/ScoresPerPage);
            releaseTab = 0;
            offerIndex = 0;
            if (title.NeedsArc) PickOffer(0);
            for (int i=0; i<desk.Catalog.Count; i++)
                if (desk.Catalog[i]==title) { catalogPage = i/TitlesPerPage; break; }
        }

        void DrawPublishing()
        {
            const int top = -102;
            Box(new Rect(0,0,layout.Width,layout.Height),new Color(0,0,0,.55f));
            Box(Dir(0,top+6,1040,716),Shade,skin.Radius*S);
            Box(Dir(0,top,1040,716),skin.Edge,skin.Radius*S);
            Box(Dir(2,top+2,1036,712),skin.Paper,skin.Radius*S);
            skin.Banner(Dir(1,top+1,1038,58));
            skin.Text(Dir(22,top,450,58),editingCover==null ? "Publishing desk" : "Backdrop Studio",26*S,skin.Head,false,TextAnchor.MiddleLeft);
            var clock = office.Clock;
            skin.Text(Dir(475,top,490,58),$"TEST   /   {clock.Year}   MONTH {clock.Month:00}   WEEK {clock.Week}",16*S,
                skin.Trim,true,TextAnchor.MiddleRight);
            if (Utility(Dir(981,top+11,41,36),Icon.Close,""))
            {
                GUI.FocusControl(null);
                if (!DismissPublishingLayer()) TogglePublishing();
                return;
            }
            if (editingCover!=null) { DrawStudio(); return; }
            if (picking!=PublishPick.Closed) { DrawChoices(); return; }

            Box(Dir(322,-24,1,542),skin.Edge);
            DrawCatalog();
            if (selectedTitle==null) DrawDraft();
            else DrawRelease();
            Box(Dir(20,533,1000,1),skin.Edge);
            DrawAdvance();
        }

        void DrawCatalog()
        {
            Line(20,-21,130,$"Titles   {desk.Catalog.Count}",19,true);
            if (DirButton(Dir(158,-25,144,38),"+  New title",selectedTitle==null)) NewTitle();
            if (desk.Catalog.Count==0)
            {
                Line(22,53,270,"No titles in production",17,true);
                Line(22,88,270,"Choose an editor and mangaka");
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
                DrawCover(Dir(28,y+6,35,53),title.cover,title.name,false);
                Line(72,y+4,217,title.name,17,true);
                string state = title.completed ? "Complete" : title.NeedsArc ? "Choose arc" :
                    title.burnout ? "Hiatus" : title.pace==WorkPace.Break ? "On break" : Cycles[(int)title.cycle];
                Line(72,y+31,217,$"{state}     /     {title.scores.Count} published",14);
                if (RosterClick(row)) SelectTitle(title);
            }
            Pager(20,476,282,ref catalogPage,desk.Catalog.Count,TitlesPerPage);
        }

        void Pager(int x, int y, int width, ref int pageIndex, int count, int size)
        {
            int pages = Math.Max(1,(count+size-1)/size);
            if (DirButton(Dir(x,y,44,36),"<",false,pageIndex>0)) pageIndex--;
            if (DirButton(Dir(x+width-44,y,44,36),">",false,pageIndex+1<pages)) pageIndex++;
            skin.Text(Dir(x+44,y,width-88,36),$"{pageIndex+1}  /  {pages}",15*S,skin.Ink);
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
            $"{e.name}     {desk.Assigned(e)}/{e.PenaltyFreeSlots} slots";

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
            PickField(299,PublishPick.Secondary,"Second topic",secondary<0 ? "None" : StoryRules.Topics[secondary]);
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
            double points = ChapterProduction.LockedBase(artist,draftGenre,schedule,fit/100d);
            int delay = office.Clock.WorkStep>0 ? 1 : 0;
            Line(348,468,402,$"Fit {fit}%     /     Base {points:0.00} points",16,true);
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
            Line(348,-23,511,t.name,22,true);
            if (DirButton(Dir(869,-27,143,36),"Edit cover")) OpenStudio();
            string topics = StoryRules.Topics[t.topic] + (t.secondTopic<0 ? "" : " + "+StoryRules.Topics[t.secondTopic]);
            Line(348,10,665,$"{t.genre}    /    {topics}    /    {Cycles[(int)t.cycle]}    /    {desk.Artist(t).name}",15);
            string latest = t.scores.Count==0 ? "—" : t.scores[^1].ToString();
            Stat(348,"LAST CHAPTER",latest);
            Stat(516,"ARC AVERAGE",t.ChaptersInArc>0 ? t.ArcQuality.ToString("0.0") : "—");
            Stat(684,"TITLE AVERAGE",t.scores.Count>0 ? t.Overall.ToString("0.0") : "—");
            Stat(852,"POPULARITY",t.popularity.ToString("0.00"));
            if (DirButton(Dir(348,139,216,38),t.NeedsArc ? "Choose arc" : "Production",releaseTab==0)) releaseTab = 0;
            if (DirButton(Dir(572,139,216,38),"Chapter history",releaseTab==1)) releaseTab = 1;
            if (DirButton(Dir(796,139,216,38),"Test values",releaseTab==2)) releaseTab = 2;
            if (releaseTab==1) DrawScores(t);
            else if (releaseTab==2) DrawTuning(t);
            else if (t.NeedsArc) DrawArcOffers(t);
            else DrawProduction(t);
        }

        void Stat(int x, string label, string value)
        {
            Box(Dir(x,54,160,70),skin.Card,skin.Radius*S);
            skin.Text(Dir(x+4,57,152,26),label,13*S,skin.Ink,true);
            skin.Text(Dir(x+4,80,152,40),value,24*S,skin.Ink);
        }

        void DrawProduction(MangaTitle t)
        {
            var e = desk.Editor(t);
            PickField(199,PublishPick.Editor,"Editor",EditorCaption(e),488,!t.completed);
            Line(348,256,165,"Pace",16,true);
            for (int i=0; i<3; i++)
                if (DirButton(Dir(524+164*i,252,160,36),i==0 ? "Normal" : i==1 ? "Take it easy" : "Break",
                    i==(int)t.pace,!t.completed && !t.burnout)) t.pace = (WorkPace)i;
            string state = t.completed ? "Completed" : t.burnout ? "Burnout hiatus" :
                t.startWeek>office.Clock.AbsoluteWeek ? "Starts next week" : t.pace==WorkPace.Break ? "On break" :
                $"Chapter {t.scores.Count+1}     /     Weeks {t.workWeeks} of {t.Weeks}";
            const int left = 348, width = 334;
            Line(left,303,width,state,17,true);
            Box(Dir(left,337,width,7),skin.Edge);
            Box(Dir(left,337,width*(t.completed ? 1 : (float)t.workWeeks/t.Weeks),7),skin.Accent);
            Line(left,350,width,$"{t.Arc.kind}   {t.ChaptersInArc} / {t.Arc.length}    •    Editor {e.EffectiveEditing(t.genre):0.0}    •    Extra titles {ChapterProduction.Overload(e,desk.Assigned(e))}",15);
            Line(left,376,width,$"Locked base {t.Arc.lockedBase:0.00}    /    Last week {t.lastContribution:0.00}",15);
            Line(left,400,width,$"Accumulated {t.progress:0.00}",15);
            if (t.lastCalculation is ChapterScore result)
            {
                Line(left,436,width,$"Chapter {t.scores.Count}    /    Release week {t.lastReleaseWeek}",16,true);
                Line(left,462,width,$"Raw {result.Raw:0.00}    /    Capped {result.Capped:0.00}",15);
                Line(left,486,width,$"Credited {result.Credited:0.00} of {ChapterProduction.Maximum(t.cycle)}",15);
            }
            else Line(left,455,width,"Scoring details appear after release.",15);

            var card = Dir(704,309,308,202);
            Box(card,skin.Edge,skin.Radius*S);
            Box(Inset(card,1),skin.Card,skin.Radius*S);
            ArtistCard(704,309,308,desk.Artist(t),t.genre,false);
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
                Line(811,y,184,$"{t.scores[chapter-1]} / 100",15,true,true);
            }
            Pager(348,480,664,ref scorePage,t.scores.Count,ScoresPerPage);
        }

        void DrawTuning(MangaTitle t)
        {
            var a = desk.Artist(t);
            int delta = Choice(194,"All titles • swing",$"±{desk.SwingPercent}% per week");
            desk.SwingPercent = Mathf.Clamp(desk.SwingPercent+delta,0,10);
            if (t.completed) { Line(348,263,665,"This title is complete. Only the global swing can change here."); return; }
            a.stress = Tweak(243,"Stress",a.stress,!t.burnout,99);
            a.motivation = Tweak(292,"Motivation",a.motivation);
            a.inspiration = Tweak(341,"Inspiration",a.inspiration);
            a.creativity = Tweak(390,"Creativity",a.creativity);
            Line(348,444,664,$"{t.genre} expertise {a.expertise[(int)t.genre]}     /     Base XP per release {ChapterProduction.SkillPool(t.cycle)}     /     Genre XP {ChapterProduction.GenreAward(t.cycle)}",15,true);
            Line(348,486,664,"Edits affect future work. The current arc keeps its original base.",15);
        }

        float Tweak(int y, string label, float value, bool enabled = true, float max = 100)
        {
            int change = Choice(y,label,value.ToString("0.0"),enabled);
            return change==0 ? value : Mathf.Clamp(value+change*5,0,max);
        }

        void PickOffer(int index)
        {
            offerIndex = index;
            arcLength = StoryRules.Range(selectedTitle.choices[index].kind,selectedTitle.cycle).min;
        }

        void DrawArcOffers(MangaTitle t)
        {
            Line(348,197,664,$"{t.Arc.kind} finished    /    Choose the next arc",18,true);
            for (int i=0; i<t.choices.Length; i++)
            {
                var choice = t.choices[i];
                if (DirButton(Dir(348+i*224,252,216,62),$"{choice.kind}    {choice.low}–{choice.high}%",i==offerIndex))
                    PickOffer(i);
            }
            var kind = t.choices[offerIndex].kind;
            DrawLength(362,kind,t.cycle);
            if (DirButton(Dir(758,455,254,48),"Begin arc",true))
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
                Line(20,557,736,"Next arc needed     /     "+pending.name,17,true);
                if (DirButton(Dir(768,549,244,48),"Choose arc",true)) SelectTitle(pending);
                return;
            }
            bool ready = !office.Clock.Finished && desk.Catalog.Count>0;
            bool running = false;
            foreach (var t in desk.Active) if (t.pace!=WorkPace.Break) { running=true; break; }
            string info = office.Clock.Finished ? "Calendar complete" :
                $"Active {desk.Active.Count}     /     Published {desk.Releases}     /     Seed {office.World.Settings.seed}";
            Line(20,559,548,info,16,true);
            if (DirButton(Dir(575,549,178,48),"+ 1 week",false,ready)) AdvancePublishing(false);
            if (DirButton(Dir(768,549,244,48),"Next release",ready && running,ready && running)) AdvancePublishing(true);
        }

        void AdvancePublishing(bool untilRelease)
        {
            int before = desk.Releases;
            do
            {
                office.FinishPublishingWeek();
            }
            while (untilRelease && before==desk.Releases && !office.Clock.Finished && desk.Pending==null);
            if (desk.Releases!=before)
            {
                var current = selectedTitle?.lastReleaseWeek==desk.LastPublished.lastReleaseWeek ? selectedTitle : desk.LastPublished;
                SelectTitle(desk.Pending ?? current);
            }
        }
    }
}
