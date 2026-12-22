using System.Linq;
using MyMangaPublisher.Gameplay;
using MyMangaPublisher.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Offices.Tests
{
    public class CoverLibraryTests
    {
        CoverLibrary library;

        [SetUp]
        public void LoadLibrary()
        {
            library = Resources.Load<CoverLibrary>("CoverLibrary");
            Assert.IsNotNull(library);
        }

        [TestCase(0,false)]
        [TestCase(33,true)]
        [TestCase(-115,false)]
        public void CoverFrameSeparatesMoveEdgeCornerAndOutsideRotation(float angle, bool flip)
        {
            var part = new CoverLayer { x=120, y=180, w=200, h=110, rot=angle, flip=flip };
            var center = CoverTransform.Center(part);
            var corner = CoverTransform.Handle(part,1,1);
            var outward = (corner-center).normalized;
            const float scale = .6f;
            CoverTransform.Tool Hit(Vector2 point) => CoverTransform.Hit(part,point,scale);
            Assert.AreEqual(CoverTransform.Tool.Move,Hit(center));
            Assert.AreEqual(CoverTransform.Tool.Width,Hit(CoverTransform.Handle(part,-1,0)));
            Assert.AreEqual(CoverTransform.Tool.Height,Hit(CoverTransform.Handle(part,0,-1)));
            Assert.AreEqual(CoverTransform.Tool.Scale,Hit(corner));
            Assert.AreEqual(CoverTransform.Tool.Scale,Hit(corner-outward*4));
            Assert.AreEqual(CoverTransform.Tool.Rotate,Hit(corner+outward*18));
            Assert.AreEqual(CoverTransform.Tool.None,Hit(corner+outward*60));
            var drag = new CoverTransform();
            drag.Begin(part,corner+outward*18,CoverTransform.Tool.Rotate);
            drag.Drag(center+(Vector2)(Quaternion.Euler(0,0,65)*(corner-center+outward*18)));
            Assert.AreEqual(angle+65,part.rot,.001);
            Assert.AreEqual(center,CoverTransform.Center(part));
            Assert.AreEqual(200,part.w);
            Assert.AreEqual(110,part.h);
        }

        [TestCase(-1,0,300,100)]
        [TestCase(0,1,200,150)]
        [TestCase(1,1,300,150)]
        [TestCase(-1,1,300,150)]
        public void RotatedResizingKeepsTheOppositeHandleInPlace(int x,int y,int w,int h)
        {
            var part = new CoverLayer { x=40,y=185,w=200,h=100,rot=38,flip=true };
            var start = CoverTransform.Handle(part,x,y);
            var anchor = CoverTransform.Handle(part,-x,-y);
            var drag = new CoverTransform();
            drag.Begin(part,start,CoverTransform.Hit(part,start,.55f));
            drag.Drag(start+(start-anchor)*.5f);
            drag.End();
            drag.Drag(Vector2.zero);
            Assert.AreEqual(w,part.w,.001);
            Assert.AreEqual(h,part.h,.001);
            Assert.Less(Vector2.Distance(anchor,CoverTransform.Handle(part,-x,-y)),.001f);
        }

        [Test]
        public void TopicIndexPalettesAndAllOriginalMasksResolve()
        {
            Assert.AreEqual(97,library.elements.Length);
            Assert.AreEqual(274,library.elements.Sum(e=>e.masks.Length));
            Assert.AreEqual(6,library.palettes.Length);
            Assert.AreEqual(4,library.layouts.Length);
            CollectionAssert.AreEqual(StoryRules.Topics,library.themes.Select(t=>t.topic).ToArray());
            foreach (var theme in library.themes)
            {
                Assert.AreEqual(6,theme.titles.Length);
                foreach (var id in theme.motifs) Assert.IsNotNull(library.Art(id));
            }
            foreach (var item in library.elements)
            {
                Assert.AreEqual(item.masks.Length,item.slots.Length);
                foreach (var mask in item.masks) Assert.IsTrue(mask.isSet && !mask.isBroken,item.id);
            }
            foreach (var layout in library.layouts)
                foreach (var part in layout.layers)
                    Assert.AreEqual(library.Art(part.id).masks.Length,part.slots.Length,part.id);
        }

        [Test]
        public void GeneratedCoversUseBothTopicsAndEditsAreIsolated()
        {
            var rng = new GameRandom(GameSettings.TestSeed);
            for (int topic=0;topic<library.themes.Length;topic++)
            {
                int second = (topic+1)%library.themes.Length;
                Genre genre = (Genre)(topic%6);
                var cover = library.Generate(rng,genre,topic,second);
                Assert.AreEqual(genre,cover.palette);
                CollectionAssert.Contains(library.themes[topic].motifs,cover.layers[^2].id);
                CollectionAssert.Contains(library.themes[second].motifs,cover.layers[^1].id);
                var original = JsonUtility.ToJson(cover);
                var copy = cover.Copy();
                copy.layers[0].slots[0] = -1;
                copy.layers.RemoveAt(1);
                Assert.AreEqual(original,JsonUtility.ToJson(cover));
                Assert.AreEqual(original,JsonUtility.ToJson(JsonUtility.FromJson<MangaCover>(original)));
            }
        }

        [Test]
        public void EveningCheckpointClosesOneReleaseWithoutRepeatingProduction()
        {
            var world = WorldGenerator.Generate(new GameSettings());
            world.Publishing.EventPercent = 0;
            var title = world.Publishing.Start("Sunset",world.Employees.Values.First(),world.Mangaka.Values.First(),
                Genre.Shonen,3,10,ReleaseCycle.Weekly,5,1);
            var clock = new SimulationManager();
            clock.Weekly.StepCompleted += world.Publishing.AdvanceTick;
            clock.Weekly.WeekEnded += world.Publishing.CloseWeek;
            clock.Tick(clock.CommuteSeconds);
            Assert.Zero(world.Publishing.CurrentTick);
            clock.Tick(clock.SecondsPerWeek + 2);
            Assert.AreEqual(12,world.Publishing.CurrentTick);
            Assert.AreEqual(OfficePhase.Departure,clock.Phase);
            Assert.Zero(title.scores.Count);
            var restored = GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(world.Capture())));
            var resume = new SimulationManager();
            resume.RestorePosition(clock.AbsoluteWeek,clock.WorkStep,clock.PositionFraction,clock.Phase);
            resume.Weekly.StepCompleted += restored.Publishing.AdvanceTick;
            resume.Weekly.WeekEnded += restored.Publishing.CloseWeek;
            resume.Resume();
            resume.Tick(resume.CommuteSeconds - 2);
            clock.Tick(clock.CommuteSeconds - 2);
            Assert.AreEqual(1,title.scores.Count);
            Assert.AreEqual(JsonUtility.ToJson(world.Capture()),JsonUtility.ToJson(restored.Capture()));
        }

        [Test]
        public void RealTimeAndManualStepsPublishIdenticalResultsBeforeMonthClose()
        {
            string Run(bool manual)
            {
                var world = WorldGenerator.Generate(new GameSettings());
                var desk = world.Publishing;
                // This comparison needs four uninterrupted work weeks before month close.
                desk.EventPercent = 0;
                var title = desk.Start("Run",world.Employees.Values.First(),world.Mangaka.Values.First(),
                    Genre.Shonen,3,10,ReleaseCycle.Monthly,3,1);
                title.cover = library.Generate(new GameRandom(42),title.genre,title.topic,title.secondTopic);
                var clock = new SimulationManager();
                clock.Weekly.WeekEnded += desk.CloseWeek;
                int duringClose = 0;
                clock.Monthly.MonthEnded += _ => duringClose = title.scores.Count;
                if (manual)
                {
                    clock.Pause();
                    for (int i=0;i<4;i++) clock.FinishWeek();
                }
                else clock.Tick(4*clock.DaySeconds);
                Assert.AreEqual(1,duringClose);
                var json = JsonUtility.ToJson(world.Capture());
                var restored = GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(json));
                Assert.AreEqual(json,JsonUtility.ToJson(restored.Capture()));
                return json;
            }
            Assert.AreEqual(Run(false),Run(true));
        }
    }
}
