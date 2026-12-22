using System.Collections.Generic;
using NUnit.Framework;

namespace MyMangaPublisher.Simulation.Tests
{
    public class SimulationManagerTests
    {
        [Test]
        public void ManualWeekCompletesOnlyRemainingStepsAndObservesFinalCloseOrder()
        {
            var clock = new SimulationManager(1980);
            int steps = 0;
            var order = new List<string>();
            clock.Weekly.StepCompleted += (_,_) => steps++;
            clock.Weekly.WeekEnded += week => order.Add("W"+week);
            clock.Monthly.MonthEnded += week => order.Add("M"+week);
            clock.YearEnd.YearEnded += week => order.Add("Y"+week);
            clock.Tick(47*clock.DaySeconds+clock.CommuteSeconds+10);
            Assert.AreEqual(568,steps);
            clock.Pause();
            order.Clear();
            clock.FinishWeek();
            clock.FinishWeek();
            Assert.IsTrue(clock.Paused && clock.Finished);
            Assert.AreEqual(576,steps);
            Assert.AreEqual(0,clock.ElapsedStepFraction);
            CollectionAssert.AreEqual(new[]{"W48","M48","Y48"},order);
        }

        [Test]
        public void TimingsFollowClosingWeekAndResetAtRollover()
        {
            var clock = new SimulationManager();
            var samples = new List<StepTiming>();
            clock.StepMeasured += samples.Add;
            var closes = new List<StepTiming>();
            clock.WeekMeasured += closes.Add;
            clock.Tick(49*clock.DaySeconds);
            Assert.AreEqual(49, closes.Count);
            Assert.AreEqual(588, samples.Count);
            double sum = 0;
            for (int i = 0; i < samples.Count; i++)
            {
                var sample = samples[i];
                int step = i % 12 + 1;
                int week = i / 12 + 1;
                Assert.AreEqual((week,step), (sample.AbsoluteWeek,sample.Step));
                Assert.GreaterOrEqual(sample.StepMs, 0);
                sum += sample.StepMs;
                Assert.IsFalse(sample.WeekCloseMs.HasValue);
                if (step != 12) continue;
                var close = closes[week-1];
                Assert.AreEqual((week,12), (close.AbsoluteWeek,close.Step));
                Assert.True(close.WeekCloseMs.HasValue);
                Assert.AreEqual(week % 4 == 0, close.MonthCloseMs.HasValue);
                Assert.AreEqual(week == 48, close.YearCloseMs.HasValue);
                Assert.AreEqual(sum / 12, close.AverageStepMs);
                Assert.AreEqual(sum + close.WeekCloseMs.Value, close.WeekTotalMs);
                sum = 0;
            }
        }

        [TestCase(GameSpeed.Normal, 30)]
        [TestCase(GameSpeed.Double, 15)]
        [TestCase(GameSpeed.Triple, 10)]
        public void TwelveEqualStepsPerWeek(GameSpeed speed, int duration)
        {
            var clock = new SimulationManager();
            clock.SetSpeed(speed);
            int calls = 0;
            clock.Weekly.StepCompleted += (week, step) =>
            {
                Assert.AreEqual(1, week);
                Assert.AreEqual(++calls, step);
                Assert.AreEqual(OfficePhase.Work, clock.Phase);
                Assert.AreEqual(step / 12d, clock.PhaseProgress, 1e-9);
            };
            double commute = 8d / (int)speed;
            Assert.AreEqual(46,clock.DaySeconds);
            Assert.AreEqual(OfficePhase.Arrival, clock.Phase);
            clock.Tick(commute);
            Assert.AreEqual(OfficePhase.Work, clock.Phase);
            Assert.AreEqual(8d/46, clock.WeekProgress, 1e-9);
            Assert.AreEqual(0, calls);
            for (int i = 1; i <= 12; i++)
            {
                clock.Tick(duration / 12d - .01);
                Assert.AreEqual(i-1, calls);
                clock.Tick(.01);
                Assert.AreEqual(i, calls);
            }
            Assert.AreEqual(38d/46, clock.WeekProgress, 1e-9);
            Assert.AreEqual(OfficePhase.Departure, clock.Phase);
            clock.Tick(commute-.01);
            Assert.AreEqual(1, clock.Week);
            Assert.AreEqual(12, calls);
            clock.Tick(.01);
            Assert.AreEqual(2, clock.Week);
            Assert.AreEqual(OfficePhase.Arrival, clock.Phase);
            Assert.AreEqual(0, clock.WeekProgress, 1e-9);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void TimeLockBlocksPlaybackSpeedAndManualProgressWithoutLosingState(bool startPaused)
        {
            var clock = new SimulationManager();
            clock.SetSpeed(GameSpeed.Double);
            clock.Tick((4 * clock.DaySeconds - clock.CommuteSeconds) / 2 - .125); // Just before the final work tick of the month.
            if (startPaused) clock.Pause();
            var position = (clock.AbsoluteWeek, clock.WorkStep, clock.ElapsedStepFraction);
            int updates = 0;
            clock.Weekly.StepCompleted += (_, _) => updates++;
            clock.TimeLocked = true;
            foreach (var speed in new[] { GameSpeed.Normal, GameSpeed.Triple, GameSpeed.Double })
            {
                clock.SetSpeed(speed);
                clock.Resume();
                clock.Tick(600);
                clock.FinishStep();
                clock.FinishWeek();
                Assert.IsTrue(clock.Paused);
                Assert.AreEqual(GameSpeed.Double, clock.Speed);
                Assert.AreEqual(position, (clock.AbsoluteWeek, clock.WorkStep, clock.ElapsedStepFraction));
            }
            Assert.Zero(updates);
            clock.TimeLocked = false;
            Assert.AreEqual(startPaused, clock.Paused);
            clock.Tick(.125);
            Assert.AreEqual(startPaused ? 0 : 1, updates);
            clock.SetSpeed(GameSpeed.Triple);
            Assert.AreEqual(GameSpeed.Triple, clock.Speed);
        }

        [Test]
        public void TimeLockStopsManualFastForwardIfActivatedByAStep()
        {
            var clock = new SimulationManager();
            clock.Weekly.StepCompleted += (_, _) => clock.TimeLocked = true;
            clock.FinishWeek();
            Assert.IsTrue(clock.Paused);
            Assert.AreEqual(1, clock.WorkStep);
            Assert.AreEqual(1, clock.AbsoluteWeek);
        }

        [Test]
        public void PauseAndSpeedChangesKeepPartialSteps()
        {
            var clock = new SimulationManager();
            clock.Tick(clock.CommuteSeconds+7.5);
            clock.Pause();
            clock.SetSpeed(GameSpeed.Triple);
            clock.Tick(60);
            Assert.AreEqual(.25, clock.PhaseProgress);
            clock.Resume();
            clock.Tick(.5);
            Assert.AreEqual(3, clock.WorkStep);
            clock.SecondsPerWeek = 60;
            clock.Tick(1);
            Assert.AreEqual(.35, clock.PhaseProgress, 1e-9);
        }

        [Test]
        public void LongFrameStopsForPauseAndResumesWithoutRepeatingSteps()
        {
            var clock = new SimulationManager();
            int count = 0;
            clock.Weekly.StepCompleted += (_, step) =>
            {
                count++;
                if (step == 5) clock.Pause();
            };
            clock.Tick(50);
            Assert.AreEqual(5, count);
            clock.Resume();
            clock.Tick(18.25+clock.CommuteSeconds);
            Assert.AreEqual(12, count);
            Assert.AreEqual(2, clock.Week);
            Assert.AreEqual(.75 / clock.DaySeconds, clock.WeekProgress, 1e-9);
        }

        [Test]
        public void CloseWeekThenMonthThenYearBeforeUpdatingDate()
        {
            var clock = new SimulationManager();
            clock.Tick(47*clock.DaySeconds);
            var calls = new List<string>();
            clock.Weekly.StepCompleted += (w, step) => { if (step == 12) calls.Add($"step {w}"); };
            clock.Weekly.WeekEnded += w => calls.Add($"week {w}");
            clock.Monthly.MonthEnded += w => calls.Add($"month {w}");
            clock.YearEnd.YearEnded += w =>
            {
                Assert.AreEqual((4,12,1980), (clock.Week, clock.Month, clock.Year));
                calls.Add($"year {w}");
            };
            clock.Tick(clock.CommuteSeconds + clock.SecondsPerWeek);
            CollectionAssert.AreEqual(new[] { "step 48" }, calls);
            clock.Tick(clock.CommuteSeconds);
            CollectionAssert.AreEqual(new[] { "step 48", "week 48", "month 48", "year 48" }, calls);
            Assert.AreEqual((1,1,1981), (clock.Week, clock.Month, clock.Year));
        }

        [TestCase(1989, 480)]
        [TestCase(2029, 2400)]
        public void FinalDecemberClosesExactlyOnce(int endYear, int expectedWeeks)
        {
            var clock = new SimulationManager(endYear);
            int steps = 0, weeks = 0, months = 0, years = 0;
            clock.Weekly.StepCompleted += (_, _) => steps++;
            clock.Weekly.WeekEnded += _ => weeks++;
            clock.Monthly.MonthEnded += _ => months++;
            clock.YearEnd.YearEnded += _ => years++;
            clock.Tick(expectedWeeks * clock.DaySeconds + 1);
            clock.Resume();
            clock.Tick(30);
            Assert.True(clock.Finished && clock.Paused);
            Assert.AreEqual(1, clock.WeekProgress);
            Assert.AreEqual((4,12,endYear), (clock.Week, clock.Month, clock.Year));
            Assert.AreEqual((expectedWeeks*12,expectedWeeks,expectedWeeks/4,expectedWeeks/48),
                (steps,weeks,months,years));
        }

        [TestCase(4, OfficePhase.Arrival, 0)]
        [TestCase(42, OfficePhase.Departure, 12)]
        public void CommutesSurvivePauseTimeLockAndCheckpoint(double elapsed, OfficePhase phase, int completed)
        {
            var clock = new SimulationManager();
            clock.Tick(elapsed);
            Assert.AreEqual(phase,clock.Phase);
            Assert.AreEqual(completed,clock.WorkStep);
            clock.Pause();
            clock.Tick(20);
            clock.Resume();
            clock.TimeLocked = true;
            clock.Tick(20);
            clock.FinishWeek();
            Assert.AreEqual(.5,clock.PositionFraction,1e-9);
            var restored = new SimulationManager();
            restored.RestorePosition(clock.AbsoluteWeek,clock.WorkStep,clock.PositionFraction,clock.Phase);
            Assert.True(restored.Paused);
            Assert.AreEqual(clock.WeekProgress,restored.WeekProgress,1e-9);
            int ticks = 0, closes = 0;
            restored.Weekly.StepCompleted += (_,_) => ticks++;
            restored.Weekly.WeekEnded += _ => closes++;
            restored.SetSpeed(GameSpeed.Double);
            restored.Resume();
            restored.Tick(restored.CommuteSeconds / 4);
            Assert.AreEqual(0,ticks);
            Assert.AreEqual(phase == OfficePhase.Departure ? 1 : 0, closes);
            if (closes == 0) restored.FinishWeek();
            Assert.AreEqual(12-completed,ticks);
            Assert.AreEqual(1,closes);
            Assert.AreEqual(2,restored.AbsoluteWeek);
        }

        [Test]
        public void LongFramePausesAtRecapAfterDepartureAndDoesNotSpendNextMorning()
        {
            var clock = new SimulationManager { CommuteSeconds = 3, SecondsPerWeek = 12 };
            int ticks = 0, closes = 0;
            clock.Weekly.StepCompleted += (_,_) => ticks++;
            clock.Monthly.MonthEnded += _ => { closes++; clock.Pause(); };
            clock.Tick(3*18+16);
            Assert.AreEqual(48,ticks);
            Assert.AreEqual(0,closes);
            clock.Tick(100);
            Assert.AreEqual(1,closes);
            Assert.AreEqual(48,ticks);
            Assert.AreEqual(5,clock.AbsoluteWeek);
            Assert.AreEqual(OfficePhase.Arrival,clock.Phase);
            Assert.Zero(clock.WeekProgress);
        }

        [Test]
        public void FrameFractionsDoNotDriftAcrossMonths()
        {
            var clock = new SimulationManager();
            for (int frame = 0; frame < 4*clock.DaySeconds*60; frame++) clock.Tick(1d/60);
            Assert.AreEqual((1,2,1980), (clock.Week, clock.Month, clock.Year));
            Assert.AreEqual(0, clock.WeekProgress, 1e-9);
        }
    }
}
