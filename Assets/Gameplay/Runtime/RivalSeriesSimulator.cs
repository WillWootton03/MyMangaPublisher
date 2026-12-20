using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    // No clock-tick subscription. Only active titles enter the weekly pass.
    public sealed class RivalSeriesSimulator
    {
        readonly GameState game;
        readonly List<MangaTitle> catalog = new();
        readonly List<MangaTitle> active = new();
        readonly List<MangaTitle> finished = new();
        readonly Dictionary<Employee,int> loads = new();
        readonly HashSet<Mangaka> busy = new();
        GameRandom random;
        public IReadOnlyList<MangaTitle> Catalog => catalog;
        public int LastWeek { get; private set; }
        internal int RandomState => random.State;
        internal bool Busy(Mangaka artist) => busy.Contains(artist);

        internal RivalSeriesSimulator(GameState world, int seed)
        {
            game=world;
            random=new GameRandom(seed ^ 0x468d31a7);
        }

        public MangaTitle Start(string name, Employee editor, Mangaka artist, Genre genre, int topic,
            int secondTopic, ReleaseCycle cycle, int week)
        {
            if (week<=LastWeek || string.IsNullOrWhiteSpace(name) || editor==null || editor.role!=Role.Editor ||
                editor.mainGenre!=genre ||
                !Guid.TryParse(editor.employer,out var id) || !game.Publishers.TryGetValue(id,out var company) ||
                company.IsPlayer || !game.Employees.TryGetValue(editor.Id,out var employee) || employee!=editor ||
                artist==null || !game.Mangaka.TryGetValue(artist.Id,out var person) || person!=artist ||
                game.Publishing.Busy(artist)) throw new ArgumentException("Invalid rival assignment.");
            StoryRules.Fit(genre,topic,secondTopic,ArcKind.Beginning);
            var t=new MangaTitle { name=name, editorId=editor.id, artistId=artist.id, publisherId=company.id,
                genre=genre, topic=topic, secondTopic=secondTopic, cycle=cycle, startWeek=week,
                dueWeek=week+ChapterProduction.Weeks(cycle)-1, id=random.NextId().ToString("N"),
                target=StoryRules.StoryTarget(random) };
            Begin(t,ArcKind.Beginning);
            Register(t);
            return t;
        }

        void Register(MangaTitle t)
        {
            catalog.Add(t);
            if (t.completed) return;
            var e=game.Publishing.Editor(t);
            busy.Add(game.Publishing.Artist(t));
            loads.TryGetValue(e,out int count);
            loads[e]=count+1;
            active.Add(t);
        }

        void Begin(MangaTitle t, ArcKind kind)
        {
            int length=kind==ArcKind.Conclusion ? Math.Max(1,t.target/10) : Length(t,kind);
            t.StartArc(game.Publishing.Artist(t),kind,length);
            t.Arc.lockedBase*=random.Range(9000,11000)/10000d;
        }

        int Length(MangaTitle t, ArcKind kind)
        {
            var (low,high)=StoryRules.Range(kind,t.cycle);
            if (low==high || kind==ArcKind.Beginning) return random.Range(low,high);
            var (min,max)=StoryRules.SafeBand(low,high);
            int outside=min-low+high-max;
            int skill=game.Publishing.Editor(t).expertise[(int)t.genre];
            if (outside==0 || random.Next(1000)<200+7*skill) return random.Range(min,max);
            int index=random.Next(outside);
            return index<min-low ? low+index : max+1+index-(min-low);
        }

        // One calculation for the entire week. These conditions do not drain or need recovery ticks.
        void ProduceWeek(MangaTitle t, Mangaka artist, Employee editor, RivalProductionRates rates)
        {
            artist.motivation = Math.Max(20,editor.Rating(Skill.Encouragement));
            artist.inspiration = Math.Max(20,editor.Rating(Skill.Ideation));
            artist.stress = Math.Min(80,100-editor.Rating(Skill.Scheduling));
            t.activePace = t.pace = WorkPace.FullProduction;
            t.budget = editor.WeeklyTicks;
            int overload = ChapterProduction.Overload(editor,loads[editor]);
            double perTick = ChapterProduction.ProductionPoints(t.Arc.lockedBase,artist,editor,
                t.genre,overload,0,0,rates.Influence);
            t.lastContribution = t.budget * perTick * rates.Output;
            t.progress += t.lastContribution;
            t.workWeeks++;
        }

        public int CloseWeek(int week)
        {
            if (week<=LastWeek) return 0;
            LastWeek=week;
            if (active.Count==0) return 0;
            var rates=game.Settings.RivalProduction;
            int published=0;
            foreach (var t in active)
            {
                if (week<t.startWeek) continue;
                var assigned=game.Publishing.Editor(t);
                // Legacy saves may contain an off-genre pairing. Preserve its history without generating new work.
                if (assigned.mainGenre!=t.genre)
                {
                    t.lastContribution=0;
                    continue;
                }
                var artist=game.Publishing.Artist(t);
                if (t.burnout)
                {
                    artist.stress=Math.Max(0,artist.stress-7);
                    t.burnout=artist.stress>30;
                    t.dueWeek++;
                    t.lastContribution=0;
                    continue;
                }
                ProduceWeek(t,artist,assigned,rates);
                if (t.workWeeks<t.Weeks) continue;
                double points=t.progress*(random.Range(9000,11000)/10000d);
                t.Record(week,ChapterProduction.Score(points,t.cycle),artist);
                ChapterProduction.AwardGenre(artist,t.genre,t.cycle,game.RivalRules.SkillXp);
                published++;
                if (t.ChaptersInArc<t.Arc.length) continue;
                if (t.cycle==ReleaseCycle.OneShot || t.Arc.kind==ArcKind.Conclusion)
                {
                    t.completed=true;
                    finished.Add(t);
                    continue;
                }
                var kind=t.scores.Count*10>=t.target*9 ? ArcKind.Conclusion :
                    StoryRules.PickRivalArc(random,t,game.Publishing.JointExpertise(t));
                Begin(t,kind);
            }
            // Delay removals so all titles see the same opening workload.
            if (finished.Count>0)
            {
                foreach (var t in finished)
                {
                    busy.Remove(game.Publishing.Artist(t));
                    var editor=game.Publishing.Editor(t);
                    if (--loads[editor]==0) loads.Remove(editor);
                }
                active.RemoveAll(t=>t.completed);
                finished.Clear();
            }
            return published;
        }

        internal MangaTitle[] Export() => catalog.ToArray();
        internal void Restore(RosterSnapshot data)
        {
            LastWeek=data.rivalWeek;
            random=new GameRandom(data.rivalState);
            foreach (var t in data.rivalTitles) Register(t);
        }
    }
}
