using System;
using System.Diagnostics;

namespace MyMangaPublisher.Simulation
{
    public enum GameSpeed { Normal = 1, Double = 2, Triple = 3 }

    // A visual office day represents one calendar week.
    public enum OfficePhase { Arrival, Work, Departure }

    // Weeks are numbered from one, including across year boundaries.
    public static class CalendarDate
    {
        public const int FirstYear = 1980;
        public const int DemoEnd = 1989;
        public const int CampaignEnd = 2029;
        public const int WeeksPerMonth = 4;
        public const int WeeksPerYear = 12 * WeeksPerMonth;

        public static int Year(int week) => FirstYear + (week - 1) / WeeksPerYear;
        public static int MonthOfYear(int week) => (week - 1) % WeeksPerYear / WeeksPerMonth + 1;
        public static int WeekOfMonth(int week) => (week - 1) % WeeksPerMonth + 1;
        public static bool IsMonthEnd(int week) => week % WeeksPerMonth == 0;
        public static bool IsYearEnd(int week) => week % WeeksPerYear == 0;
    }

    // Each processor receives the closing week, before the calendar rolls over.
    public sealed class WeeklyProcessor
    {
        public event Action<int, int> StepCompleted;
        public event Action<int> WeekEnded;
        internal void AdvanceStep(int week, int step) => StepCompleted?.Invoke(week, step);
        internal void AdvanceWeek(int week) => WeekEnded?.Invoke(week);
    }

    public sealed class MonthlyProcessor
    {
        public event Action<int> MonthEnded;
        internal void CloseMonth(int week) => MonthEnded?.Invoke(week);
    }

    public sealed class YearEndProcessor
    {
        public event Action<int> YearEnded;
        internal void CloseYear(int week) => YearEnded?.Invoke(week);
    }

    // A sample refers to the week being processed, even on its final tick.
    // Nullable durations distinguish a skipped close from a very quick one.
    public struct StepTiming
    {
        public int AbsoluteWeek { get; internal set; }
        public int Step { get; internal set; }
        public double StepMs { get; internal set; }
        public double StepsTotalMs { get; internal set; }
        public double? WeekCloseMs { get; internal set; }
        public double? MonthCloseMs { get; internal set; }
        public double? YearCloseMs { get; internal set; }
        public double AverageStepMs => StepsTotalMs / Step;
        public double WeekTotalMs => StepsTotalMs + WeekCloseMs.GetValueOrDefault();
    }

    public sealed class SimulationManager
    {
        public const int StepsPerWeek = 12;
        public const int DefaultSecondsPerWeek = 30;
        public const int DefaultCommuteSeconds = 8;
        public event Action<StepTiming> StepMeasured;
        public event Action<StepTiming> WeekMeasured;
        // Unlike Monthly.MonthEnded, this fires after year close and calendar rollover.
        public event Action MonthSettled;
        double commuteSeconds = DefaultCommuteSeconds;
        double commuteFraction;
        double stepsTotalMs;
        readonly int finalWeek;
        double secondsPerWeek = DefaultSecondsPerWeek;

        public WeeklyProcessor Weekly { get; } = new();
        public MonthlyProcessor Monthly { get; } = new();
        public YearEndProcessor YearEnd { get; } = new();

        public int AbsoluteWeek { get; private set; } = 1;
        public int Year => CalendarDate.Year(AbsoluteWeek);
        public int Month => CalendarDate.MonthOfYear(AbsoluteWeek);
        public int Week => CalendarDate.WeekOfMonth(AbsoluteWeek);
        public int WorkStep { get; private set; }
        public double ElapsedStepFraction { get; private set; }
        public OfficePhase Phase { get; private set; } = OfficePhase.Arrival;
        public double PhaseProgress => Phase == OfficePhase.Work
            ? (WorkStep + ElapsedStepFraction) / StepsPerWeek : commuteFraction;
        public double DaySeconds => SecondsPerWeek + 2 * CommuteSeconds;
        // The sun and HUD cover the full day. Only the middle interval earns ticks.
        public double WeekProgress => (Phase switch
        {
            OfficePhase.Arrival => commuteFraction * CommuteSeconds,
            OfficePhase.Work => CommuteSeconds + PhaseProgress * SecondsPerWeek,
            _ => CommuteSeconds + SecondsPerWeek + commuteFraction * CommuteSeconds
        }) / DaySeconds;
        public GameSpeed Speed { get; private set; } = GameSpeed.Normal;
        // A modal lock suspends time without changing the player's pause setting.
        bool paused;
        public bool TimeLocked { get; set; }
        public bool Paused => paused || TimeLocked;
        public bool Finished { get; private set; }

        // Changing pacing preserves the fraction already earned in the current step.
        public double SecondsPerWeek
        {
            get => secondsPerWeek;
            set => secondsPerWeek = value >= 1 && !double.IsInfinity(value)
                ? value : throw new ArgumentOutOfRangeException(nameof(value));
        }

        public double CommuteSeconds
        {
            get => commuteSeconds;
            set => commuteSeconds = value > 0 && !double.IsInfinity(value)
                ? value : throw new ArgumentOutOfRangeException(nameof(value));
        }

        public SimulationManager(int endYear = CalendarDate.CampaignEnd)
        {
            if (endYear < CalendarDate.FirstYear || endYear > CalendarDate.CampaignEnd)
                throw new ArgumentOutOfRangeException(nameof(endYear));
            finalWeek = (endYear - CalendarDate.FirstYear + 1) * CalendarDate.WeeksPerYear;
        }

        // Fraction is within the current work step, or within a tick-free commute.
        public double PositionFraction => Phase == OfficePhase.Work ? ElapsedStepFraction : commuteFraction;

        public void RestorePosition(int week, int step, double fraction, OfficePhase phase = OfficePhase.Work)
        {
            if (week < 1 || week > finalWeek) throw new ArgumentOutOfRangeException(nameof(week));
            bool ended = week == finalWeek && phase == OfficePhase.Departure && fraction == 1;
            if (!ended && !(fraction >= 0 && fraction < 1)) throw new ArgumentOutOfRangeException(nameof(fraction));
            bool valid = phase switch
            {
                OfficePhase.Arrival => step == 0,
                OfficePhase.Work => step >= 0 && step < StepsPerWeek,
                OfficePhase.Departure => step == StepsPerWeek,
                _ => false
            };
            if (!valid) throw new ArgumentOutOfRangeException(nameof(step));
            AbsoluteWeek = week;
            Phase = phase;
            WorkStep = step;
            ElapsedStepFraction = phase == OfficePhase.Work ? fraction : 0;
            commuteFraction = phase == OfficePhase.Work ? 0 : fraction;
            stepsTotalMs = 0;
            Finished = ended;
            Pause();
        }

        public void SetSpeed(GameSpeed speed)
        {
            if (speed < GameSpeed.Normal || speed > GameSpeed.Triple)
                throw new ArgumentOutOfRangeException(nameof(speed));
            if (!TimeLocked) Speed = speed;
        }

        public void Pause() => paused = true;
        public void Resume()
        {
            if (!TimeLocked) paused = Finished;
        }

        public void Tick(double deltaSeconds)
        {
            if (Paused || deltaSeconds <= 0 || double.IsNaN(deltaSeconds) || double.IsInfinity(deltaSeconds)) return;

            // Spend only the time up to the next phase or tick, carrying the remainder
            // through long frames unless a handler pauses the clock.
            while (deltaSeconds > 0 && !Paused)
            {
                bool working = Phase == OfficePhase.Work;
                double interval = (working ? SecondsPerWeek / StepsPerWeek : CommuteSeconds) / (int)Speed;
                double remaining = (1 - PositionFraction) * interval;
                if (deltaSeconds + 1e-10 < remaining)
                {
                    if (working) ElapsedStepFraction += deltaSeconds / interval;
                    else commuteFraction += deltaSeconds / interval;
                    return;
                }
                deltaSeconds -= remaining;
                if (working) AdvanceStep();
                else if (Phase == OfficePhase.Arrival) BeginWork();
                else EndDay();
            }
        }

        void BeginWork()
        {
            Phase = OfficePhase.Work;
            commuteFraction = 0;
        }

        // Manual stepping skips travel time but runs the same work and close handlers.
        public void FinishStep()
        {
            if (Finished || TimeLocked) return;
            if (Phase == OfficePhase.Arrival) BeginWork();
            if (Phase == OfficePhase.Work) AdvanceStep();
            if (Phase == OfficePhase.Departure && !TimeLocked) EndDay();
        }

        public void FinishWeek()
        {
            if (Finished || TimeLocked) return;
            int week = AbsoluteWeek;
            while (AbsoluteWeek == week && !Finished && !TimeLocked) FinishStep();
        }

        void AdvanceStep()
        {
            ElapsedStepFraction = 0;
            var observer = StepMeasured;
            bool measure = observer != null || WeekMeasured != null;
            var sample = new StepTiming { AbsoluteWeek = AbsoluteWeek, Step = ++WorkStep };
            long start = measure ? Stopwatch.GetTimestamp() : 0;
            Weekly.AdvanceStep(AbsoluteWeek, WorkStep);
            if (measure)
            {
                sample.StepMs = ElapsedMs(start);
                stepsTotalMs += sample.StepMs;
                sample.StepsTotalMs = stepsTotalMs;
            }
            if (WorkStep == StepsPerWeek) Phase = OfficePhase.Departure;
            observer?.Invoke(sample);
        }

        void EndDay()
        {
            commuteFraction = 1;
            var observer = WeekMeasured;
            var summary = new StepTiming { AbsoluteWeek = AbsoluteWeek, Step = WorkStep, StepsTotalMs = stepsTotalMs };
            CloseWeek(ref summary, observer != null);
            stepsTotalMs = 0;
            if (CalendarDate.IsMonthEnd(summary.AbsoluteWeek)) MonthSettled?.Invoke();
            observer?.Invoke(summary);
        }

        static double ElapsedMs(long start) =>
            (Stopwatch.GetTimestamp() - start) * 1000d / Stopwatch.Frequency;

        void CloseWeek(ref StepTiming sample, bool measure)
        {
            long start = measure ? Stopwatch.GetTimestamp() : 0;
            Weekly.AdvanceWeek(AbsoluteWeek);
            if (measure) sample.WeekCloseMs = ElapsedMs(start);
            if (CalendarDate.IsMonthEnd(AbsoluteWeek))
            {
                if (measure) start = Stopwatch.GetTimestamp();
                Monthly.CloseMonth(AbsoluteWeek);
                if (measure) sample.MonthCloseMs = ElapsedMs(start);
            }
            if (CalendarDate.IsYearEnd(AbsoluteWeek))
            {
                if (measure) start = Stopwatch.GetTimestamp();
                YearEnd.CloseYear(AbsoluteWeek);
                if (measure) sample.YearCloseMs = ElapsedMs(start);
            }
            if (AbsoluteWeek == finalWeek)
            {
                Finished = true;
                Pause();
                return;
            }
            AbsoluteWeek++;
            WorkStep = 0;
            commuteFraction = 0;
            Phase = OfficePhase.Arrival;
        }
    }
}
