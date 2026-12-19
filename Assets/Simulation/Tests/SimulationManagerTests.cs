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
            clock.Tick(47*30+10);
            Assert.AreEqual(473,steps);
            clock.Pause();
            order.Clear();
            clock.FinishWeek();
            clock.FinishWeek();
            Assert.IsTrue(clock.Paused && clock.Finished);
            Assert.AreEqual(480,steps);
            Assert.AreEqual(0,clock.ElapsedStepFraction);
            CollectionAssert.AreEqual(new[]{"W48","M48","Y48"},order);
        }

        [Test]
        public void TimingsFollowClosingWeekAndResetAtRollover()
        {
            var clock = new SimulationManager();
            var samples = new List<StepTiming>();
            clock.StepMeasured += samples.Add;
            clock.Tick(49*30);
            Assert.AreEqual(490, samples.Count);
            double sum = 0;
            for (int i = 0; i < samples.Count; i++)
            {
                var sample = samples[i];
                int step = i % 10 + 1;
                int week = i / 10 + 1;
                Assert.AreEqual((week,step), (sample.AbsoluteWeek,sample.Step));
                Assert.GreaterOrEqual(sample.StepMs, 0);
                sum += sample.StepMs;
                Assert.AreEqual(step == 10, sample.WeekCloseMs.HasValue);
                Assert.AreEqual(step == 10 && week % 4 == 0, sample.MonthCloseMs.HasValue);
                Assert.AreEqual(step == 10 && week == 48, sample.YearCloseMs.HasValue);
                if (step != 10) continue;
                Assert.AreEqual(sum / 10, sample.AverageStepMs);
                Assert.AreEqual(sum + sample.WeekCloseMs.Value, sample.WeekTotalMs);
                sum = 0;
            }
        }

        [TestCase(GameSpeed.Normal, 30)]
        [TestCase(GameSpeed.Double, 15)]
        [TestCase(GameSpeed.Triple, 10)]
        public void TenEqualStepsPerWeek(GameSpeed speed, int duration)
        {
            var clock = new SimulationManager();
            clock.SetSpeed(speed);
            int calls = 0;
            clock.Weekly.StepCompleted += (week, step) =>
            {
                Assert.AreEqual(1, week);
                Assert.AreEqual(++calls, step);
                Assert.AreEqual(step / 10d, clock.WeekProgress, 1e-9);
            };
            for (int i = 1; i <= 10; i++)
            {
                clock.Tick(duration / 10d - .01);
                Assert.AreEqual(i-1, calls);
                clock.Tick(.01);
                Assert.AreEqual(i, calls);
            }
            Assert.AreEqual(2, clock.Week);
            Assert.AreEqual(0, clock.WeekProgress, 1e-9);
        }

        [Test]
        public void PauseAndSpeedChangesKeepPartialSteps()
        {
            var clock = new SimulationManager();
            clock.Tick(7.5);
            clock.Pause();
            clock.SetSpeed(GameSpeed.Triple);
            clock.Tick(60);
            Assert.AreEqual(.25, clock.WeekProgress);
            clock.Resume();
            clock.Tick(.5);
            Assert.AreEqual(3, clock.WorkStep);
            clock.SecondsPerWeek = 60;
            clock.Tick(1);
            Assert.AreEqual(.35, clock.WeekProgress, 1e-9);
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
            clock.Tick(18.25);
            Assert.AreEqual(11, count);
            Assert.AreEqual(2, clock.Week);
            Assert.AreEqual(3.25 / 30, clock.WeekProgress, 1e-9);
        }

        [Test]
        public void CloseWeekThenMonthThenYearBeforeUpdatingDate()
        {
            var clock = new SimulationManager();
            clock.Tick(47*30);
            var calls = new List<string>();
            clock.Weekly.StepCompleted += (w, step) => { if (step == 10) calls.Add($"step {w}"); };
            clock.Weekly.WeekEnded += w => calls.Add($"week {w}");
            clock.Monthly.MonthEnded += w => calls.Add($"month {w}");
            clock.YearEnd.YearEnded += w =>
            {
                Assert.AreEqual((4,12,1980), (clock.Week, clock.Month, clock.Year));
                calls.Add($"year {w}");
            };
            clock.Tick(30);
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
            clock.Tick(100000);
            clock.Resume();
            clock.Tick(30);
            Assert.True(clock.Finished && clock.Paused);
            Assert.AreEqual(1, clock.WeekProgress);
            Assert.AreEqual((4,12,endYear), (clock.Week, clock.Month, clock.Year));
            Assert.AreEqual((expectedWeeks*10,expectedWeeks,expectedWeeks/4,expectedWeeks/48),
                (steps,weeks,months,years));
        }

        [Test]
        public void FrameFractionsDoNotDriftAcrossMonths()
        {
            var clock = new SimulationManager();
            for (int frame = 0; frame < 120*60; frame++) clock.Tick(1d/60);
            Assert.AreEqual((1,2,1980), (clock.Week, clock.Month, clock.Year));
            Assert.AreEqual(0, clock.WeekProgress, 1e-9);
        }
    }
}
