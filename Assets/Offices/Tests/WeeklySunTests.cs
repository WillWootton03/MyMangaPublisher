using MyMangaPublisher.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class WeeklySunTests
    {
        [Test]
        public void RiseNoonAndSetCoverOneWeek()
        {
            var sunrise = new SunPose(0);
            var noon = new SunPose(.5f);
            var sunset = new SunPose(1);
            Assert.Less(sunrise.Direction.x, -.95f);
            Assert.Greater(noon.Direction.y, .88f);
            Assert.Greater(sunset.Direction.x, .95f);
            Assert.AreEqual(0, sunrise.Strength);
            Assert.AreEqual(1, noon.Strength);
            Assert.AreEqual(0, sunset.Strength);
            Assert.AreEqual(sunrise.Ambient, sunset.Ambient);
            Assert.AreEqual(sunrise.Sky, sunset.Sky);
            var last = sunrise;
            for (int i=1; i<=240; i++)
            {
                var next = new SunPose(i/240f);
                // Below the horizon the horizontal component grows until the disc rises.
                // Check the azimuth across that interval as well as the visible arc.
                Assert.GreaterOrEqual(Mathf.Atan2(next.Direction.x,next.Direction.z),
                    Mathf.Atan2(last.Direction.x,last.Direction.z));
                Assert.Less(Vector3.Angle(last.Direction,next.Direction), 1.25f);
                Assert.Less(Mathf.Abs(next.Strength-last.Strength), .09f);
                last = next;
            }
        }

        [Test]
        public void WeekClockSupportsPauseSpeedRestoreAndRollover()
        {
            var clock = new SimulationManager();
            var seconds = clock.SecondsPerWeek;
            clock.RestorePosition(1,2,.75);
            clock.Pause();
            SunPose Read() => new((float)clock.WeekProgress);
            var start = Read();
            clock.Tick(seconds);
            Assert.AreEqual(start.Direction, Read().Direction);
            clock.SetSpeed(GameSpeed.Triple);
            clock.Resume();
            clock.Tick(seconds/12);
            Assert.That(clock.WeekProgress, Is.EqualTo((clock.CommuteSeconds + 5.75*2.5)/clock.DaySeconds).Within(.00001));
            Assert.Greater(Read().Direction.y,start.Direction.y);
            clock.Tick(seconds*.18 + clock.CommuteSeconds/3);
            Assert.AreEqual(2,clock.AbsoluteWeek);
            Assert.Less(Read().Direction.x,-.97f);
            clock.RestorePosition(1,2,.75);
            Assert.AreEqual(start.Direction,Read().Direction);
        }
    }
}
