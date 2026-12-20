using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Gameplay.Tests
{
    public class ProductionTickTests
    {
        GameState game;
        PublishingDesk desk;
        Employee editor;
        Mangaka artist;
        MangaTitle title;

        [SetUp]
        public void Setup()
        {
            game=WorldGenerator.Generate(new GameSettings { sampleHistory=false });
            desk=game.Publishing;
            desk.EventPercent=desk.SwingPercent=0;
            desk.StaffEvents=false;
            editor=game.Employees.Values.First();
            editor.level=12;
            editor.skills[(int)Skill.Scheduling]=50;
            editor.skills[(int)Skill.Ideation]=60;
            editor.skills[(int)Skill.Encouragement]=80;
            artist=game.Mangaka.Values.First();
            artist.traits=Array.Empty<string>();
            artist.expertise[1]=0;
            artist.stress=10;
            title=Start(artist);
        }

        MangaTitle Start(Mangaka a) => desk.Start("Test",editor,a,Genre.Shonen,3,-1,ReleaseCycle.Weekly,5,1);

        [Test]
        public void EveryBudgetConservesEveryPreset()
        {
            for (int level=1;level<=30;level++)
            {
                editor.level=level;
                int budget=level<6 ? 8 : level<12 ? 9 : level<18 ? 10 : level<24 ? 11 : 12;
                Assert.AreEqual(budget,editor.WeeklyTicks);
                foreach (WorkPace pace in Enum.GetValues(typeof(WorkPace)))
                {
                    var p=ProductionPlan.For(pace,budget);
                    var counts=new int[5];
                    for (int k=1;k<=ProductionPlan.ClockTicks;k++)
                    {
                        TickAction action=p.At(k);
                        Assert.AreEqual(k>budget,action==TickAction.Idle,$"{pace} level {level} tick {k}");
                        counts[(int)action]++;
                    }
                    CollectionAssert.AreEqual(new[]{12-budget,p.Work,p.Motivation,p.Inspiration,p.Stress},counts);
                }
            }
            var split=ProductionPlan.For(WorkPace.Balanced,8);
            Assert.AreEqual((5,1,1,1),(split.Work,split.Motivation,split.Inspiration,split.Stress));
        }

        [Test]
        public void WorkThenIndividualRecoveryAndOnlyThenRelease()
        {
            title.pace=WorkPace.Balanced;
            desk.AdvanceTick(1,1);
            Assert.AreEqual((49f,49f,11f),(artist.motivation,artist.inspiration,artist.stress));
            desk.AdvanceTick(1,7);
            Assert.AreEqual((43f,43f,17f),(artist.motivation,artist.inspiration,artist.stress));
            double points=title.progress;
            desk.AdvanceTick(1,8);
            Assert.AreEqual((49f,43f,17f),(artist.motivation,artist.inspiration,artist.stress));
            desk.AdvanceTick(1,9);
            Assert.AreEqual((49f,48f,17f),(artist.motivation,artist.inspiration,artist.stress));
            desk.AdvanceTick(1,10);
            Assert.AreEqual(15,artist.stress);
            desk.AdvanceTick(1,12);
            Assert.AreEqual((49f,48f,15f),(artist.motivation,artist.inspiration,artist.stress));
            Assert.AreEqual(points,title.progress);
            Assert.Zero(editor.overallXp);
            Assert.Zero(title.scores.Count);
            desk.CloseWeek(1);
            Assert.AreEqual(points,title.lastCalculation.Value.Raw);
            Assert.Greater(editor.overallXp,0);
            Assert.AreEqual(1,title.scores.Count);
        }

        [Test]
        public void TitlesFinishIndependentlyAndStopRollingEventsUntilNextWeek()
        {
            var other=game.Employees.Values.Skip(1).First();
            other.level=1;
            var second=game.Mangaka.Values.Skip(1).First();
            var shortTitle=Start(second);
            desk.Assign(shortTitle,other);
            title.pace=shortTitle.pace=WorkPace.FullProduction;
            desk.AdvanceTick(1,8);
            Assert.AreEqual((8,10),(shortTitle.budget,title.budget));
            Assert.AreEqual((42f,42f),(second.motivation,artist.motivation));
            var finished=(shortTitle.progress,second.motivation,second.inspiration,second.stress);
            desk.SetTestLevel(other,24);
            desk.AdvanceTick(1,9);
            Assert.AreEqual(41f,artist.motivation);
            desk.AdvanceTick(1,10);
            Assert.AreEqual(40f,artist.motivation);
            Assert.AreEqual(finished,(shortTitle.progress,second.motivation,second.inspiration,second.stress));
            int random=game.Random.State;
            desk.EventPercent=100;
            desk.AdvanceTick(1,12);
            Assert.Zero(desk.EventsThisWeek);
            Assert.AreEqual(random,game.Random.State);
            Assert.Zero(desk.Releases);
            desk.CloseWeek(1);
            Assert.AreEqual(2,desk.Releases);
            desk.EventPercent=0;
            desk.AdvanceTick(2,1);
            Assert.AreEqual(12,shortTitle.budget);
            Assert.AreEqual((41f,39f),(second.motivation,artist.motivation));
        }

        [Test]
        public void RestoredWeekMatchesSkipWithQueuedPlanAndEditor()
        {
            desk.SwingPercent=10;
            desk.AdvanceTick(1,4);
            title.pace=WorkPace.Break;
            var other=game.Employees.Values.Skip(1).First();
            desk.Assign(title,other);
            Assert.AreSame(editor,desk.Editor(title));
            var copy=GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(game.Capture())));
            for (int i=4;i<=12;i++) copy.Publishing.AdvanceTick(1,i);
            desk.CloseWeek(1);
            copy.Publishing.CloseWeek(1);
            Assert.AreSame(other,desk.Editor(title));
            Assert.AreEqual(1,desk.Releases);
            Assert.AreEqual(JsonUtility.ToJson(game.Capture()),JsonUtility.ToJson(copy.Capture()));
            desk.CloseWeek(2);
            Assert.AreEqual(Math.Max(0,20-2*other.WeeklyTicks),artist.stress);
            Assert.AreEqual(1,desk.Releases);
        }

        [Test]
        public void EventsCapAtThreeAndSurviveMidweekSave()
        {
            foreach(var a in game.Mangaka.Values.Skip(1).Take(5)) Start(a);
            desk.EventPercent=100;
            desk.AdvanceTick(1,1);
            Assert.AreEqual(3,desk.EventsThisWeek);
            Assert.AreEqual(3,desk.Active.Count(t=>t.lastEventTick==1));
            var copy=GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(game.Capture())));
            desk.CloseWeek(1);
            copy.Publishing.CloseWeek(1);
            Assert.AreEqual(3,copy.Publishing.EventsThisWeek);
            Assert.AreEqual(JsonUtility.ToJson(game.Capture()),JsonUtility.ToJson(copy.Capture()));
        }

        [TestCase(0,0)] [TestCase(30,60)] [TestCase(60,80)] [TestCase(90,90)]
        [TestCase(112.5,95)] [TestCase(147,99)] [TestCase(150,100)] [TestCase(200,100)]
        public void Curve(double points,int expected) =>
            Assert.AreEqual(expected,ChapterProduction.Score(points,ReleaseCycle.Weekly).Quality);

        [Test]
        public void ThresholdsExpertiseAndScheduling()
        {
            CollectionAssert.AreEqual(new[]{-1,10,15,20,25},Enumerable.Range(1,5).Select(MangaTitle.DeclineThreshold));
            editor.expertise[1]=60;
            artist.expertise[1]=90;
            Assert.AreEqual(75,desk.JointExpertise(title));
            artist.expertise[1]=0;
            foreach(var (skill,stress,production) in new[]{(0,1.1,-.2),(50,1.0,0.0),(100,.8,.2)})
            {
                editor.skills[(int)Skill.Scheduling]=skill;
                Assert.AreEqual(stress,ChapterProduction.StressGain(artist,editor,title.genre),1e-6);
                Assert.AreEqual(production,ChapterProduction.EditorModifier(skill),1e-6);
            }
        }
    }
}
