using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    // No clock-tick subscription. Only active titles enter the weekly pass.
    public sealed partial class RivalSeriesSimulator
    {
        readonly GameState game;
        readonly List<MangaTitle> catalog = new();
        readonly List<MangaTitle> active = new();
        readonly List<MangaTitle> finished = new();
        readonly Dictionary<Employee,int> loads = new();
        GameRandom random;
        public IReadOnlyList<MangaTitle> Catalog => catalog;
        public int LastWeek { get; private set; }
        internal int RandomState => random.State;
        internal bool HasAssignments(Employee editor) => loads.ContainsKey(editor);

        internal RivalSeriesSimulator(GameState world, int seed)
        {
            game=world;
            random=new GameRandom(seed ^ 0x468d31a7);
        }

        public MangaTitle Start(string name, Employee editor, Mangaka artist, Genre genre, int topic,
            int secondTopic, ReleaseCycle cycle, int week)
        {
            if (week<=LastWeek || string.IsNullOrWhiteSpace(name) || editor==null || editor.role!=Role.Editor ||
                !Guid.TryParse(editor.employer,out var id) || !game.Publishers.TryGetValue(id,out var company) ||
                company.IsPlayer || !game.Employees.TryGetValue(editor.Id,out var employee) || employee!=editor ||
                !Qualified(company,editor,genre) ||
                game.Settings.IsStart && (!InHiringRange(company,editor) || !HasSlot(editor)) ||
                artist==null || !game.Mangaka.TryGetValue(artist.Id,out var person) || person!=artist ||
                game.Publishing.AssignedOrResting(artist)) throw new ArgumentException("Invalid rival assignment.");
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
            var artist=game.Publishing.Artist(t);
            if (game.Market.AssignedOrResting(artist))
                throw new ArgumentException("Mangaka already assigned or on mandatory hiatus.");
            game.Publishing.StopResting(artist);
            game.Market.SetAvailable(artist,false);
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

        // The settings preview can quote the next week without spending it or drawing a random number.
        internal (RivalWeekPlan plan, double points) Forecast(MangaTitle t, Mangaka artist, Employee editor,
            RivalProductionRates rates)
        {
            var plan = new RivalWeekPlan(editor,artist,t.genre,t.hasIntervened);
            int overload = ChapterProduction.Overload(editor,loads[editor]);
            double perTick = ChapterProduction.ProductionPoints(t.Arc.lockedBase,artist,editor,
                t.genre,overload,0,0,rates.Influence);
            return (plan, editor.WeeklyTicks * plan.Production * perTick * rates.Output);
        }

        void ProduceWeek(MangaTitle t, Mangaka artist, Employee editor, RivalProductionRates rates)
        {
            var (plan, points) = Forecast(t,artist,editor,rates);
            t.hasIntervened |= plan.Mode == RivalWeekMode.Recovery;
            t.activePace = t.pace = WorkPace.Balanced;
            t.budget = editor.WeeklyTicks;
            t.lastContribution = points;
            t.progress += t.lastContribution;
            artist.motivation = plan.ClosingMotivation;
            artist.inspiration = plan.ClosingInspiration;
            artist.stress = plan.ClosingStress;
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
                // Recheck this assignment only. Never run a market search at weekly close.
                if (assigned.employer!=t.publisherId || assigned.role!=Role.Editor ||
                    assigned.mainGenre!=t.genre && !Qualified(game.Publishers[Guid.Parse(t.publisherId)],assigned,t.genre))
                {
                    t.lastContribution=0;
                    continue;
                }
                var artist=game.Publishing.Artist(t);
                if (t.interruptedWeeks>0)
                {
                    t.interruptedWeeks--;
                    t.dueWeek++;
                    t.lastContribution=0;
                    continue;
                }
                if (t.burnout)
                {
                    artist.stress=Math.Max(0,artist.stress-7);
                    t.burnout=artist.stress>30;
                    t.dueWeek++;
                    t.lastContribution=0;
                    continue;
                }
                ProduceWeek(t,artist,assigned,rates);
                t.workedWeek=week;
                if (t.workWeeks<t.Weeks) continue;
                double qualityFactor=random.Range(9500,10500)/10000d;
                double prior = t.ArcQuality;
                t.Record(week,ChapterProduction.Score(t.progress,t.cycle,qualityFactor),artist);
                game.Year?.Sell(t,prior);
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
                    game.Market.SetAvailable(game.Publishing.Artist(t),true);
                    var editor=game.Publishing.Editor(t);
                    if (--loads[editor]==0) loads.Remove(editor);
                }
                active.RemoveAll(t=>t.completed);
                finished.Clear();
            }
            return published;
        }

        internal void Stop(MangaTitle t)
        {
            if (!active.Remove(t)) return;
            t.completed=true;
            t.progress=0;
            t.workWeeks=0;
            game.Market.SetAvailable(game.Publishing.Artist(t),true);
            var editor=game.Publishing.Editor(t);
            if (--loads[editor]==0) loads.Remove(editor);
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
