using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    [Serializable]
    public sealed class StoryArc
    {
        public ArcKind kind;
        public int length, firstChapter, qualitySum;
        public double fit, lockedBase;
    }

    [Serializable]
    public sealed class MangaTitle
    {
        public string id, name, artistId, editorId, publisherId;
        public TitleLedger ledger;
        public bool vacant;
        public string formerEditor;
        public int workedWeek;
        public MangaCover cover = new();
        public Genre genre;
        public int topic, secondTopic = -1;
        public ReleaseCycle cycle;
        public WorkPace pace, activePace;
        public int ticksUsed, budget, interruptedWeeks, lastEventWeek, lastEventTick;
        public bool hitBurnout;
        public ProductionEvent lastEvent;
        public TickAction lastAction;
        public string nextEditorId;
        public double lastContribution;
        [NonSerialized] internal Employee editorCache;
        [NonSerialized] internal Mangaka artistCache;
        public int startWeek, dueWeek, lastReleaseWeek, workWeeks, pausedWeeks;
        public bool completed, burnout, approvedBreak;
        public int illnessRiskThrough;
        public bool PausedForRecovery => burnout || approvedBreak || interruptedWeeks>0;
        public bool hasIntervened;
        public int target, totalQuality;
        public double progress, popularity;
        public List<byte> scores = new();
        public List<StoryArc> arcs = new();
        public ArcOffer[] choices = Array.Empty<ArcOffer>();

        public StoryArc Arc => arcs[arcs.Count-1];
        public int ChaptersInArc => scores.Count+1-Arc.firstChapter;
        public double ArcQuality => ChaptersInArc==0 ? 0 : (double)Arc.qualitySum/ChaptersInArc;
        public double Overall => scores.Count==0 ? 0 : (double)totalQuality/scores.Count;
        public bool NeedsArc => choices.Length>0;
        public int Weeks => ChapterProduction.Weeks(cycle);
        // Only the most recent calculation is needed for the live debug view.
        [NonSerialized] public ChapterScore? lastCalculation;
        [NonSerialized] public (long sales,long fans) launchPreview;

        internal void StartArc(Mangaka artist, ArcKind kind, int length)
        {
            double baseFit = StoryRules.Fit(genre,topic,secondTopic,kind)/100d;
            double fit = StoryRules.AdjustFit(baseFit,kind,cycle,length,arcs);
            arcs.Add(new StoryArc { kind=kind, firstChapter=scores.Count+1, length=length,
                fit=fit, lockedBase=ChapterProduction.LockedBase(artist,genre,fit) });
            choices = Array.Empty<ArcOffer>();
        }

        internal void Record(int week, ChapterScore result, Mangaka artist)
        {
            if (scores.Count==0)
            {
                popularity = artist.fans switch { <1000=>0, <10000=>5, <50000=>10, <200000=>15, _=>20 };
                if (artist.Has("Crowd Pleaser")) popularity += 10;
            }
            scores.Add((byte)result.Quality);
            totalQuality += result.Quality;
            Arc.qualitySum += result.Quality;
            UpdatePopularity(artist.tier);
            lastCalculation = result;
            lastReleaseWeek = week;
            progress = workWeeks = 0;
            dueWeek = week+Weeks;
        }

        public static int DeclineThreshold(int tier) => tier<=1 ? -1 : 5*Math.Min(5,tier);

        void UpdatePopularity(int tier)
        {
            double q = ArcQuality;
            int cutoff = DeclineThreshold(tier);
            double change = q>=60 ? .12+2.88*Math.Pow((q-60)/40,2) :
                q<=cutoff ? -(.12+2.88*Math.Pow((cutoff-q)/cutoff,2)) : 0;
            double sum = 0;
            int weight = 0;
            for (int i=1; i<=3 && i<arcs.Count; i++)
            {
                int w = i==1 ? 5 : i==2 ? 3 : 2;
                StoryArc previous = arcs[arcs.Count-1-i];
                sum += w*(double)previous.qualitySum/previous.length;
                weight += w;
            }
            if (weight>0)
            {
                double difference = q-sum/weight;
                double adjustment = Math.Sign(difference)*Math.Clamp((Math.Abs(difference)-5)*.05,0,1.5);
                change += adjustment*(change==0 ? .5 : Math.Abs(change));
            }
            if (q>cutoff && change<0) change = 0;
            change = Math.Clamp(change*(Weeks==1 ? 1 : Weeks==2 ? 1.5 : 3),-5,5);
            if (change>0 && popularity>90) change *= (100-popularity)/10;
            popularity = Math.Clamp(popularity+change,0,100);
            if (change>0 && popularity>=99.95) popularity = 100;
        }
    }

    // One desk per world. Catalog order is permanent. Only active titles enter the weekly loop.
    public sealed partial class PublishingDesk
    {
        readonly GameState game;
        readonly List<MangaTitle> catalog = new();
        readonly List<MangaTitle> active = new();
        readonly Dictionary<Employee,int> assignments = new();
        // Keep the final title while its mangaka recovers, including a hiatus triggered on release.
        readonly List<MangaTitle> resting = new();
        readonly List<Contribution> work = new();
        int lastWeek;

        public IReadOnlyList<MangaTitle> Catalog => catalog;
        public IReadOnlyList<MangaTitle> Active => active;
        int swingPercent = 10;
        public int SwingPercent
        {
            get => swingPercent;
            set => swingPercent = Math.Clamp(value,0,10);
        }
        public int Releases { get; private set; }
        public MangaTitle LastPublished { get; private set; }
        public MangaTitle Pending { get; private set; }

        internal PublishingDesk(GameState world) => game=world;
        public Mangaka Artist(MangaTitle t) => t.artistCache ??= game.Mangaka[Guid.Parse(t.artistId)];
        public Employee Editor(MangaTitle t) => t.editorCache ??= game.Employees[Guid.Parse(t.editorId)];
        public int Assigned(Employee e) => assignments.TryGetValue(e,out int count) ? count : 0;
        public bool Busy(Mangaka artist) => artist==null || artist.stress >= 100 || AssignedOrResting(artist);

        // Rivals can recover from 100 stress while working. A real assignment or hiatus still blocks them.
        internal bool AssignedOrResting(Mangaka artist) => game.Market.AssignedOrResting(artist);

        internal void StopResting(Mangaka artist) => resting.RemoveAll(old=>old.artistId==artist.id);

        void CheckEditor(Employee editor, string publisher)
        {
            if (editor==null || editor.role!=Role.Editor || editor.employer!=publisher ||
                !game.Employees.TryGetValue(editor.Id,out var record) || record!=editor)
                throw new ArgumentException("Select an editor employed by this publisher.");
        }

        // The developer fixture supplies coverage until the normal end of the story.
        public MangaTitle Start(string name, Employee editor, Mangaka artist, Genre genre, int topic, int second,
            ReleaseCycle cycle, int length, int firstWeek)
        {
            if (string.IsNullOrWhiteSpace(name) || firstWeek<=lastWeek || (CurrentTick>0 && firstWeek<=TickWeek)) throw new ArgumentException("Check the title and start week.");
            if (editor==null || editor.paidLeave || !Guid.TryParse(editor.employer,out var employer) ||
                !game.Publishers.TryGetValue(employer,out var publisher) || !publisher.IsPlayer)
                throw new ArgumentException("Select a player editor.");
            CheckEditor(editor,publisher.id);
            if (artist==null || !game.Mangaka.TryGetValue(artist.Id,out var person) || person!=artist ||
                Busy(artist))
                throw new ArgumentException("Select an available mangaka.");
            var (min,max) = StoryRules.Range(ArcKind.Beginning,cycle);
            if (length<min || length>max) throw new ArgumentOutOfRangeException(nameof(length));
            var title = new MangaTitle { name=name.Trim(), artistId=artist.id, editorId=editor.id, publisherId=publisher.id,
                genre=genre, topic=topic, secondTopic=second, cycle=cycle, startWeek=firstWeek,
                dueWeek=firstWeek+ChapterProduction.Weeks(cycle)-1 };
            title.StartArc(artist,ArcKind.Beginning,length);
            title.id = game.Random.NextId().ToString("N");
            title.target = StoryRules.StoryTarget(game.Random);
            game.Relations.SignedTitle(artist,publisher);
            StopResting(artist);
            game.Market.SetAvailable(artist,false);
            catalog.Add(title);
            active.Add(title);
            ChangeLoad(editor,1);
            return title;
        }

        public void Assign(MangaTitle title, Employee editor)
        {
            if (!active.Contains(title)) throw new InvalidOperationException("Title is not active.");
            if (editor?.paidLeave==true || !title.vacant && Editor(title).paidLeave) return;
            CheckEditor(editor,title.publisherId);
            if (game.Year!=null && title.editorId!=editor.id && game.Year.Reserved(editor)>0 &&
                game.Year.Free(editor)==0) return;
            if (title.vacant)
            {
                title.vacant=false;
                title.editorId=editor.id;
                title.editorCache=editor;
                title.nextEditorId=null;
                ChangeLoad(editor,1);
                return;
            }
            if (CurrentTick>0 && title.startWeek<=TickWeek)
            {
                title.nextEditorId = editor==Editor(title) ? null : editor.id;
                return;
            }
            var old = Editor(title);
            if (editor==old) return;
            ChangeLoad(old,-1);
            title.editorId = editor.id;
            title.editorCache = editor;
            ChangeLoad(editor,1);
        }

        internal void Vacate(Employee e)
        {
            foreach (var t in active)
            {
                if (t.nextEditorId==e.id) t.nextEditorId=null;
                if (t.vacant || t.editorId!=e.id) continue;
                t.vacant=true;
                t.budget=0;
                t.formerEditor=e.name;
                ChangeLoad(e,-1);
            }
        }

        void ChangeLoad(Employee editor, int delta)
        {
            int count = Assigned(editor);
            bool overloaded = count>editor.PenaltyFreeSlots;
            int next = count+delta;
            if (next==0) assignments.Remove(editor);
            else assignments[editor] = next;
            UpdateLoadMood(editor,overloaded,next);
        }

        // The penalty is flat. A level-up can clear it even without a reassignment.
        void UpdateLoadMood(Employee editor, bool wasOverloaded, int count)
        {
            // The playable office rebuilds the complete target once at weekly close.
            if (game.Year!=null) return;
            bool overloaded = count>editor.PenaltyFreeSlots;
            if (overloaded!=wasOverloaded) editor.targetMood += overloaded ? -10 : 10;
        }

        public void Choose(MangaTitle title, ArcKind kind, int length)
        {
            if (!active.Contains(title) || !Array.Exists(title.choices,c=>c.kind==kind))
                throw new InvalidOperationException("Choose a proposed arc.");
            var (min,max) = StoryRules.SuggestedLength(kind,title.cycle,0);
            if (length<min || length>max) throw new ArgumentOutOfRangeException(nameof(length));
            title.StartArc(Artist(title),kind,length);
            Pending = active.Find(t=>t.NeedsArc);
        }

        struct Contribution
        {
            public MangaTitle title;
            public Employee editor;
            public Mangaka artist;
            public float xpRate;
            public bool release;
        }

        // Manual skip and the ordinary calendar settle through the same tick cursor.
        public void CloseWeek(int week)
        {
            if (week<=lastWeek) return;
            if (Pending!=null) throw new InvalidOperationException("Choose the next arc before advancing.");
            AdvanceTick(week,ProductionPlan.ClockTicks);
            lastWeek = week;
            CurrentTick = 0;
            for (int i=resting.Count-1; i>=0; i--)
            {
                var previous = resting[i];
                var artist = Artist(previous);
                bool onHiatus = previous.burnout;
                Recover(previous,artist,5);
                if (onHiatus && !previous.burnout) game.Market.SetAvailable(artist,true);
                if (artist.stress==0) resting.RemoveAt(i);
            }
            if (active.Count==0) return;
            work.Clear();
            foreach (var title in active)
            {
                if (week<title.startWeek) continue;
                if (title.vacant) { title.pausedWeeks++; continue; }
                var artist = Artist(title);
                var editor = Editor(title);
                if (title.hitBurnout && !title.burnout) game.Relations.Change(editor,artist,-5);
                bool interrupted = title.interruptedWeeks>0;
                if (interrupted) title.interruptedWeeks--;
                bool approved=title.approvedBreak;
                title.approvedBreak=false;
                if (title.burnout || interrupted || approved || title.activePace==WorkPace.Break || title.budget==0)
                {
                    title.pausedWeeks++;
                    if (title.burnout || interrupted || approved) Recover(title,artist,10);
                    if (title.hitBurnout) title.burnout=true;
                    continue;
                }
                title.pausedWeeks = 0;
                title.workWeeks++;
                title.workedWeek=week;
                title.burnout = title.hitBurnout;
                work.Add(new Contribution { title=title, editor=editor, artist=artist,
                    xpRate=(1+.002f*game.Relations.Score(editor,artist))*game.PlayerRules.SkillXp,
                    release=title.workWeeks==title.Weeks });
            }

            foreach (var pair in assignments)
            {
                int n = ChapterProduction.Overload(pair.Key,pair.Value);
                if (n==0 || pair.Key.paidLeave) continue;
                pair.Key.stress = Math.Min(100,pair.Key.stress+n*(n+3)*.5f);
                game.Relations.Change(pair.Key,game.Publishers[Guid.Parse(pair.Key.employer)],-1);
            }
            foreach (var row in work)
                if (row.release) Release(row,week);
            // Successful releases already advanced their slot, even if they were delayed.
            foreach (var t in active)
            {
                if (t.dueWeek!=week) continue;
                if (!t.vacant) game.Relations.Change(Editor(t),Artist(t),-2);
                t.dueWeek = t.cycle==ReleaseCycle.OneShot ? 0 : week+t.Weeks;
            }
            foreach (var row in work)
            {
                var editor = row.editor;
                int count = Assigned(editor);
                bool overloaded = count>editor.PenaltyFreeSlots;
                float reward = 5*row.xpRate;
                editor.CreditSkill(Skill.Mentoring,reward);
                editor.CreditSkill(Skill.Morale,reward);
                if (row.release)
                {
                    editor.CreditSkill(Skill.Ideation,reward);
                    editor.CreditSkill(Skill.Encouragement,reward);
                    editor.CreditSkill(Skill.Scheduling,reward);
                    var specialty = new PublisherSpecialty(game.Settings,game.Player,row.title.genre);
                    editor.CreditGenre(row.title.genre,reward*specialty.ExpertiseRate,game.Settings);
                }
                UpdateLoadMood(editor,overloaded,count);
            }
            work.Clear();
            RollStaffEvents(week);
            foreach (var title in active)
            {
                if (string.IsNullOrEmpty(title.nextEditorId)) continue;
                Assign(title,game.Employees[Guid.Parse(title.nextEditorId)]);
                title.nextEditorId=null;
            }
        }

        static void Recover(MangaTitle title, Mangaka artist, int normalRecovery)
        {
            artist.stress = Math.Max(0,artist.stress-(title.burnout ? 7 : normalRecovery));
            if (artist.stress<=30) title.burnout = false;
        }

        void Release(Contribution row, int week)
        {
            var t = row.title;
            var artist = row.artist;
            var editor = row.editor;
            var score = ChapterProduction.Score(t.progress,t.cycle);
            double prior = t.ArcQuality;
            t.Record(week,score,artist);
            game.Year?.Sell(t,prior);
            Releases++;
            LastPublished = t;
            var specialty = new PublisherSpecialty(game.Settings,game.Player,t.genre);
            ChapterProduction.AwardArtist(artist,editor,t.genre,t.cycle,row.xpRate,specialty.ExpertiseRate);
            if (game.Settings.IsStart && game.Year==null)
                t.launchPreview = LaunchMarket.Quote(t,specialty,game.PlayerRules.Audience);
            game.Relations.Change(editor,artist,score.Quality>=80 ? .5f : .25f);
            if (t.ChaptersInArc<t.Arc.length) return;

            if (t.cycle!=ReleaseCycle.OneShot) game.Relations.Change(editor,artist,3);
            if (t.cycle==ReleaseCycle.OneShot || t.Arc.kind==ArcKind.Conclusion)
            {
                t.completed = true;
                active.Remove(t);
                ChangeLoad(editor,-1);
                game.Market.SetAvailable(artist,!t.burnout);
                if (artist.stress>0) resting.Add(t);
                game.Relations.Change(editor,artist,10);
                if (game.Year==null) game.Relations.Change(artist,game.Publishers[Guid.Parse(t.publisherId)],5);
            }
            else if (t.scores.Count*10>=t.target*9)
                t.StartArc(artist,ArcKind.Conclusion,Math.Max(1,t.target/10));
            else
            {
                Pending ??= t;
                t.choices = StoryRules.Propose(game.Random,t,JointExpertise(t),editor.EffectiveScouting(t.genre));
            }
        }

        internal void Stop(MangaTitle t)
        {
            if (!active.Remove(t)) return;
            t.completed=true;
            t.progress=0;
            t.workWeeks=0;
            t.choices=Array.Empty<ArcOffer>();
            if (Pending==t) Pending=active.Find(other=>other.NeedsArc);
            if (!t.vacant) ChangeLoad(Editor(t),-1);
            game.Market.SetAvailable(Artist(t),!t.burnout);
            if (Artist(t).stress>0) resting.Add(t);
        }

        internal MangaTitle[] Export() => catalog.ToArray();
        internal void Restore(MangaTitle[] titles, int week)
        {
            lastWeek = week;
            if (titles==null) return;
            var ids = new HashSet<Guid>();
            foreach (var t in titles)
            {
                if (!ids.Add(Guid.Parse(t.id)) || t.arcs.Count==0 || t.workWeeks<0 || t.workWeeks>=t.Weeks)
                    throw new ArgumentException("Invalid title in roster snapshot.");
                var artist = Artist(t);
                catalog.Add(t);
                Releases += t.scores.Count;
                if (t.lastReleaseWeek>0 && (LastPublished==null || LastPublished.lastReleaseWeek<=t.lastReleaseWeek))
                    LastPublished = t;
                if (t.completed)
                {
                    resting.RemoveAll(old=>old.artistId==artist.id);
                    if (artist.stress>0) resting.Add(t);
                    continue;
                }
                if (t.NeedsArc) Pending ??= t;
                if (AssignedOrResting(artist)) throw new ArgumentException("Multiple active titles for the same mangaka.");
                StopResting(artist);
                game.Market.SetAvailable(artist,false);
                active.Add(t);
                if (t.vacant) continue;
                var editor=Editor(t);
                CheckEditor(editor,t.publisherId);
                // The saved mood already includes any overload penalty.
                assignments[editor] = Assigned(editor)+1;
            }
            foreach (var t in resting)
                if (t.burnout) game.Market.SetAvailable(Artist(t),false);
        }

        internal int LastWeek => lastWeek;
    }
}
