using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    public sealed partial class PublishingDesk
    {
        public int TickWeek { get; private set; }
        public int CurrentTick { get; private set; }
        public int EventsThisWeek { get; private set; }
        int eventPercent = 2;
        public int EventPercent
        {
            get => eventPercent;
            set => eventPercent = Math.Clamp(value,0,100);
        }
        public bool StaffEvents { get; set; } = true;
        public event Action<MangaTitle> EventApplied;
        const int EventLimit = 3;
        readonly HashSet<Employee> checkedEditors = new();

        public void SetTestLevel(Employee editor, int level)
        {
            int n=Assigned(editor);
            bool overloaded=n>editor.PenaltyFreeSlots;
            editor.level=Math.Clamp(level,1,30);
            UpdateLoadMood(editor,overloaded,n);
        }

        public double JointExpertise(MangaTitle t) =>
            (Editor(t).expertise[(int)t.genre]+Artist(t).expertise[(int)t.genre])*.5;

        public void AdvanceTick(int week, int tick)
        {
            if (tick<1 || tick>ProductionPlan.ClockTicks) throw new ArgumentOutOfRangeException(nameof(tick));
            if (week<=lastWeek) return;
            if (Pending!=null) throw new InvalidOperationException("Choose the next arc before advancing.");
            if (CurrentTick==0)
            {
                TickWeek=week;
                EventsThisWeek=0;
                foreach (var t in active)
                {
                    if (week<t.startWeek) continue;
                    t.activePace=t.pace;
                    t.budget=t.vacant || t.approvedBreak || game.Year!=null && !game.Year.CanWork(Editor(t)) ? 0 : Editor(t).WeeklyTicks;
                    t.ticksUsed=0;
                    t.lastContribution=0;
                    t.hitBurnout=false;
                    t.lastAction=TickAction.Idle;
                }
            }
            if (week!=TickWeek) throw new InvalidOperationException("Close the open production week first.");
            game.Year?.ResearchSteps(tick-CurrentTick);
            while (CurrentTick<tick)
            {
                CurrentTick++;
                foreach (var t in active)
                {
                    // Finished titles no longer roll events or consume random numbers this week.
                    if (week<t.startWeek || CurrentTick>t.budget || t.PausedForRecovery) continue;
                    var editor=Editor(t);
                    if (t.activePace!=WorkPace.Break && EventsThisWeek<EventLimit &&
                        EventPercent>0 && game.Random.Next(100)<EventPercent)
                    {
                        RollSeriesEvent(t,editor,week);
                        if (t.interruptedWeeks>0) continue;
                    }
                    t.lastAction = ProductionPlan.For(t.activePace,t.budget).At(CurrentTick);
                    if (t.lastAction!=TickAction.Idle)
                    {
                        SpendTick(t,Artist(t),editor);
                        t.ticksUsed++;
                    }
                }
            }
        }

        void SpendTick(MangaTitle t, Mangaka artist, Employee editor)
        {
            switch (t.lastAction)
            {
                case TickAction.Production:
                    int limit=SwingPercent*100;
                    double swing=game.Random.Range(-limit,limit)/10000d;
                    double effect=editor.effectEndWeek>=TickWeek && editor.effectTitle==t.id ?
                        editor.productionBonus/100d : 0;
                    double earned=ChapterProduction.TickPoints(t.Arc.lockedBase,artist,editor,t.genre,
                        ChapterProduction.Overload(editor,Assigned(editor)),swing,effect);
                    if (game.Year!=null) earned*=1+.03*game.Year.Data.assistants;
                    t.progress+=earned;
                    t.lastContribution+=earned;
                    artist.inspiration=Math.Max(0,artist.inspiration-1);
                    artist.motivation=Math.Max(0,artist.motivation-1);
                    float gain=ChapterProduction.StressGain(artist,editor,t.genre)*game.PlayerRules.WorkStress;
                    artist.stress=Math.Min(100,artist.stress+gain);
                    t.hitBurnout |= artist.stress>=100;
                    break;
                case TickAction.Motivation:
                    artist.motivation=Math.Min(100,artist.motivation+ChapterProduction.MoodRecovery(editor.Effective(Skill.Encouragement)));
                    break;
                case TickAction.Inspiration:
                    artist.inspiration=Math.Min(100,artist.inspiration+ChapterProduction.MoodRecovery(editor.Effective(Skill.Ideation)));
                    break;
                case TickAction.Stress:
                    artist.stress=Math.Max(0,artist.stress-ChapterProduction.StressRecovery);
                    break;
            }
        }

        public static int IncreasedRiskBucket(int roll) =>
            roll<100 ? 20+roll/4 : roll<120 ? 0 : roll<135 ? 45 : 60;

        void RollSeriesEvent(MangaTitle t, Employee editor, int week)
        {
            // Map 150 buckets to a 2/3 illness share during the four refusal weeks.
            // Keep the usual 15:7:3 durations and 20:15:15 non-illness proportions.
            int roll=week<=t.illnessRiskThrough ? IncreasedRiskBucket(game.Random.Next(150)) : game.Random.Next(75);
            if (roll>=45)
            {
                EditorEvent(t,editor,week,roll<60);
                return;
            }
            t.interruptedWeeks=roll<20 ? 2 : roll<35 ? 1 : roll<42 ? 2 : 4;
            t.lastAction=TickAction.Idle;
            Notify(t,week,roll<20 ? ProductionEvent.WritersBlock : ProductionEvent.Illness);
        }

        void Notify(MangaTitle title, int week, ProductionEvent outcome)
        {
            EventsThisWeek++;
            title.lastEvent=outcome;
            title.lastEventWeek=week;
            title.lastEventTick=CurrentTick;
            EventApplied?.Invoke(title);
        }

        void EditorEvent(MangaTitle t, Employee editor, int starts, bool positive)
        {
            editor.effectTitle=t.id;
            editor.productionBonus=positive ? 10 : -10;
            editor.effectEndWeek=starts+3;
            Notify(t,TickWeek,positive ? ProductionEvent.Eureka : ProductionEvent.Slump);
        }

        void RollStaffEvents(int week)
        {
            if (!StaffEvents || EventsThisWeek>=EventLimit) return;
            checkedEditors.Clear();
            // Use stable title order. An assigned editor gets only one independent roll.
            foreach (var t in active)
            {
                if (t.vacant || t.budget==0 || week<t.startWeek || t.activePace==WorkPace.Break || t.PausedForRecovery) continue;
                var editor=Editor(t);
                if (!checkedEditors.Add(editor) || game.Random.Next(200)!=0) continue;
                EditorEvent(t,editor,week+1,game.Random.Next(2)==0);
                if (EventsThisWeek>=EventLimit) break;
            }
        }

        internal void RestoreTicks(RosterSnapshot data)
        {
            if (data.currentTick<0 || data.currentTick>ProductionPlan.ClockTicks ||
                data.currentTick>0 && data.tickWeek<=data.closedWeek)
                throw new ArgumentException("Invalid production cursor.");
            TickWeek=data.tickWeek;
            CurrentTick=data.currentTick;
            EventsThisWeek=data.eventsThisWeek;
            EventPercent=data.eventPercent;
            StaffEvents=data.staffEvents;
        }
    }
}
