using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Gameplay.Tests
{
    public class PublishingTests
    {
        GameState game;
        PublishingDesk desk;
        Employee editor;
        Mangaka artist;

        [SetUp]
        public void SetUp()
        {
            game = WorldGenerator.Generate(new GameSettings { sampleHistory=false });
            desk = game.Publishing;
            editor = game.Employees.Values.First();
            artist = game.Mangaka.Values.First();
        }

        MangaTitle Start(ReleaseCycle cycle=ReleaseCycle.Weekly, Mangaka author=null, int week=1) =>
            desk.Start("First Issue",editor,author ?? artist,Genre.Shonen,3,-1,cycle,
                StoryRules.Range(ArcKind.Beginning,cycle).min,week);

        static GameState RoundTrip(GameState original) =>
            GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(original.Capture())));

        [TestCase(ReleaseCycle.Weekly,9.46)]
        [TestCase(ReleaseCycle.Monthly,37.84)]
        public void FractionalArcBaseSurvivesSnapshot(ReleaseCycle cycle, double expected)
        {
            artist.skills = new[] {10,15,20,0,10,5};
            var title = Start(cycle);
            Assert.AreEqual(expected,title.Arc.lockedBase);
            var restored = RoundTrip(game).Publishing.Active.Single();
            Assert.AreEqual(title.Arc.lockedBase,restored.Arc.lockedBase);
        }

        [Test]
        public void DefaultSwingAppliesToEachWeeklyShareAndKeepsSavedOverrides()
        {
            var title = Start(ReleaseCycle.Monthly);
            Assert.AreEqual(10,desk.SwingPercent);
            var rolls = new GameRandom(game.Random.State);
            double weeklyBase = title.Arc.lockedBase/title.Weeks;
            for (int week=1; week<=title.Weeks; week++)
            {
                double steady = ChapterProduction.WeeklyPoints(title.Arc.lockedBase,title.cycle,
                    title.pace,artist,editor,title.genre,0,0);
                double swing = rolls.Range(-1000,1000)/10000d;
                desk.CloseWeek(week);
                Assert.AreEqual(steady + weeklyBase*swing,title.lastContribution,1e-8);
            }
            Assert.AreEqual(1,title.scores.Count);
            desk.SwingPercent = 5;
            Assert.AreEqual(5,RoundTrip(game).Publishing.SwingPercent);
        }

        [Test]
        public void ChapterQualityDesignExampleAndZeroFloor()
        {
            artist.traits = Array.Empty<string>();
            Array.Fill(artist.skills,75);
            artist.creativity = artist.inspiration = artist.motivation = 75;
            artist.expertise[1] = 1;
            editor.skills[(int)Skill.ArtDirection] = 60;
            editor.skills[(int)Skill.Story] = 80;
            editor.expertise[1] = 70;
            const ReleaseCycle cycle = ReleaseCycle.Weekly;
            double locked = ChapterProduction.LockedBase(artist,Genre.Shonen,cycle,.8);
            Assert.AreEqual(60,locked,1e-6);
            double earned = ChapterProduction.WeeklyPoints(locked,cycle,WorkPace.Normal,artist,editor,Genre.Shonen,0,0);
            Assert.AreEqual(72.69,earned,1e-5);
            Assert.AreEqual(66,ChapterProduction.Score(earned,locked,cycle).Quality);
            Assert.Zero(ChapterProduction.WeeklyPoints(locked,cycle,WorkPace.Normal,artist,editor,Genre.Shonen,0,-2));
            artist.skills = new[]{80,40,50,70,30,20};
            Assert.AreEqual(68,ChapterProduction.LockedBase(artist,Genre.Seinen,cycle,1),1e-6);
        }

        [TestCase(ReleaseCycle.Weekly,1,96,100,5)]
        [TestCase(ReleaseCycle.Biweekly,2,98,200,10)]
        [TestCase(ReleaseCycle.Monthly,4,100,400,20)]
        [TestCase(ReleaseCycle.OneShot,4,100,600,30)]
        public void ScheduleCountsActiveWeeksAndCreditsOnlyOnce(ReleaseCycle cycle,int weeks,int ceiling,int pool,int genre)
        {
            var t = Start(cycle);
            Assert.AreEqual(ceiling,ChapterProduction.Score(1000,100*weeks,cycle).Quality);
            Assert.AreEqual(pool,ChapterProduction.SkillPool(cycle));
            Assert.AreEqual(genre,ChapterProduction.GenreAward(cycle));
            artist.traits = Array.Empty<string>();
            artist.expertise[1] = 60;
            for (int i=1; i<weeks; i++) desk.CloseWeek(i);
            Assert.Zero(t.scores.Count);
            Assert.Zero(artist.genreXp[1]);
            desk.CloseWeek(weeks);
            desk.CloseWeek(weeks);
            Assert.AreEqual(1,t.scores.Count);
            Assert.AreEqual(genre,artist.genreXp[1],.001);
            Assert.AreEqual(t.scores[0],t.lastCalculation.Value.Quality);
            Assert.AreEqual(t.scores[0],t.Overall);
            Assert.AreEqual(cycle==ReleaseCycle.OneShot,t.completed);
            Assert.AreEqual(t.completed ? 0 : 1,desk.Assigned(editor));
            Assert.Greater(game.Relations.Score(editor,artist),0);
            Assert.Greater(editor.xp[(int)Skill.Mentoring]+editor.overallXp,0);
        }

        [Test]
        public void AssigningAndTakingBreaksPreservePointsAndRespectDeadlines()
        {
            var t = Start(ReleaseCycle.Monthly);
            desk.CloseWeek(1);
            double original = t.progress;
            Assert.Greater(original,0);
            var other = game.Employees.Values.Skip(1).First();
            desk.Assign(t,other);
            game.Relations.Change(other,artist,25);
            float before = game.Relations.Score(other,artist);
            Assert.Zero(desk.Assigned(editor));
            Assert.AreEqual(1,desk.Assigned(other));
            t.pace = WorkPace.Break;
            for (int i=2; i<=5; i++) desk.CloseWeek(i);
            Assert.AreEqual(before-2,game.Relations.Score(other,artist));
            Assert.AreEqual(original,t.progress);
            Assert.AreEqual(1,t.workWeeks);
            t.pace = WorkPace.Easy;
            desk.CloseWeek(6);
            desk.CloseWeek(7);
            Assert.Zero(desk.Releases);
            desk.CloseWeek(8);
            Assert.AreEqual(1,desk.Releases);
            Assert.AreEqual(12,t.dueWeek);
            Assert.AreEqual(8,t.lastReleaseWeek);
        }

        [Test]
        public void OneShotHasOneMissedSlotEvenAfterSeveralMonths()
        {
            var t = Start(ReleaseCycle.OneShot);
            game.Relations.Change(editor,artist,10);
            float before = game.Relations.Score(editor,artist);
            t.pace = WorkPace.Break;
            for (int week=1;week<=12;week++) desk.CloseWeek(week);
            Assert.AreEqual(before-2,game.Relations.Score(editor,artist));
            t.pace = WorkPace.Normal;
            for (int week=13;week<=16;week++) desk.CloseWeek(week);
            Assert.True(t.completed);
            Assert.False(desk.Busy(artist));
            Assert.AreEqual(1,desk.Releases);
        }

        [Test]
        public void InvalidAssignmentsAndTopicsDoNotConsumeTheSeed()
        {
            var t = Start();
            int state = game.Random.State;
            Assert.Throws<ArgumentException>(()=>Start());
            Assert.Throws<ArgumentException>(()=>desk.Assign(t,new Employee()));
            var other = game.Mangaka.Values.Skip(1).First();
            Assert.Throws<ArgumentException>(()=>desk.Start("Two",editor,other,Genre.Shonen,1,1,ReleaseCycle.Weekly,5,1));
            Assert.AreEqual(state,game.Random.State);
            Assert.AreEqual(1,desk.Active.Count);
            Assert.AreSame(editor,desk.Editor(t));
            Assert.False(StoryRules.Allows(Genre.Kodomo,2));
            Assert.AreEqual(86,StoryRules.Fit(Genre.Shonen,3,-1,ArcKind.Beginning));
        }

        [Test]
        public void SameWeekReleasesUseTheSameWorkloadEvenWhenTheFirstTitleEnds()
        {
            editor.level = 1;
            editor.traits = Array.Empty<string>();
            var t = Start(ReleaseCycle.OneShot);
            var other = game.Mangaka.Values.Skip(1).First();
            var weekly = Start(ReleaseCycle.Weekly,other);
            Assert.AreEqual(40,editor.targetMood);
            Assert.AreEqual(40,RoundTrip(game).Employees[editor.Id].targetMood);
            desk.SwingPercent = 0;
            for (int week=1;week<=3;week++) desk.CloseWeek(week);
            Assert.AreEqual(1,ChapterProduction.Overload(editor,desk.Assigned(editor)));
            double expected = ChapterProduction.WeeklyPoints(weekly.Arc.lockedBase,weekly.cycle,
                weekly.pace,other,editor,weekly.genre,1,0);
            desk.CloseWeek(4);
            Assert.True(t.completed);
            Assert.AreEqual(expected,weekly.lastCalculation.Value.Raw,1e-5);
            Assert.AreEqual(1,desk.Assigned(editor));
            Assert.AreEqual(5,desk.Releases);
            Assert.AreEqual(50,editor.targetMood);
        }

        [Test]
        public void BurnoutOnLastReleaseSurvivesRestoreAndBlocksEarlyRehiring()
        {
            var t = Start(ReleaseCycle.OneShot);
            for (int week=1;week<=3;week++) desk.CloseWeek(week);
            artist.stress = 99.99f;
            desk.CloseWeek(4);
            Assert.True(t.completed && t.burnout);
            desk.CloseWeek(5);
            var restored = RoundTrip(game);
            var copy = restored.Publishing;
            var author = restored.Mangaka[artist.Id];
            Assert.AreEqual(93,author.stress);
            for (int week=6;week<=13;week++) copy.CloseWeek(week);
            Assert.True(copy.Busy(author));
            copy.CloseWeek(14);
            Assert.False(copy.Busy(author));
            Assert.AreEqual(30,author.stress);
            copy.Start("Again",restored.Employees[editor.Id],author,Genre.Shonen,3,-1,ReleaseCycle.Weekly,5,15);
            copy.CloseWeek(15);
            Assert.Greater(author.stress,30);
        }

        [Test]
        public void IncompleteChapterSurvivesHiatusAndSnapshot()
        {
            var t = Start(ReleaseCycle.Monthly);
            desk.SwingPercent = 3;
            desk.CloseWeek(1);
            artist.stress = 99.99f;
            desk.CloseWeek(2);
            Assert.True(t.burnout);
            var copy = RoundTrip(game);
            double before = t.progress;
            for (int week=3; week<=14; week++)
            {
                desk.CloseWeek(week);
                copy.Publishing.CloseWeek(week);
                if (week<=12) Assert.AreEqual(before,t.progress);
            }
            Assert.AreEqual(14,t.lastReleaseWeek);
            Assert.AreEqual(JsonUtility.ToJson(game.Capture()),JsonUtility.ToJson(copy.Capture()));
        }

        [Test]
        public void ArcChoiceIsStableAcrossRestoreAndLocksTheNextBase()
        {
            var t = Start();
            double initial = t.Arc.lockedBase;
            Array.Fill(artist.skills,95);
            for (int week=1;week<=5;week++) desk.CloseWeek(week);
            Assert.AreSame(t,desk.Pending);
            Assert.AreEqual(initial,t.Arc.lockedBase);
            Assert.AreEqual(3,t.choices.Select(c=>c.kind).Distinct().Count());
            Assert.Throws<InvalidOperationException>(()=>desk.CloseWeek(6));
            var copy = RoundTrip(game);
            var pending = copy.Publishing.Pending;
            Assert.AreEqual(5,pending.scores.Count);
            foreach (var offer in t.choices)
            {
                int fit = StoryRules.Fit(t.genre,t.topic,t.secondTopic,offer.kind);
                Assert.That(fit,Is.InRange(offer.low,offer.high));
            }
            var pick = t.choices[1].kind;
            int length = StoryRules.Range(pick,t.cycle).min;
            desk.Choose(t,pick,length);
            copy.Publishing.Choose(pending,pick,length);
            Assert.Greater(t.Arc.lockedBase,initial);
            desk.CloseWeek(6);
            copy.Publishing.CloseWeek(6);
            Assert.AreEqual(JsonUtility.ToJson(game.Capture()),JsonUtility.ToJson(copy.Capture()));
        }

        [Test]
        public void TwoPendingArcsMustBothBeChosenBeforeTheNextWeek()
        {
            var first = Start();
            var second = Start(ReleaseCycle.Weekly,game.Mangaka.Values.Skip(1).First());
            for (int week=1;week<=5;week++) desk.CloseWeek(week);
            Assert.AreSame(first,desk.Pending);
            void Pick(MangaTitle title)
            {
                var kind = title.choices[0].kind;
                desk.Choose(title,kind,StoryRules.Range(kind,title.cycle).min);
            }
            Pick(first);
            Assert.AreSame(second,desk.Pending);
            Assert.Throws<InvalidOperationException>(()=>desk.CloseWeek(6));
            Pick(second);
            Assert.IsNull(desk.Pending);
            desk.CloseWeek(6);
            Assert.AreEqual(12,desk.Releases);
        }

        [Test]
        public void ConclusionStartsOnlyAtABoundaryAndCompletedTitleRetainsHistory()
        {
            var t = Start();
            t.target = 10;
            for (int week=1;week<=5;week++) desk.CloseWeek(week);
            var kind = t.choices[0].kind;
            int length = StoryRules.Range(kind,t.cycle).min;
            desk.Choose(t,kind,length);
            int weekNumber = 5;
            while(t.Arc.kind!=ArcKind.Conclusion && weekNumber<150) desk.CloseWeek(++weekNumber);
            Assert.AreEqual(5+length,t.scores.Count);
            Assert.AreEqual(1,t.Arc.length);
            while(!t.completed && weekNumber<170) desk.CloseWeek(++weekNumber);
            Assert.True(t.completed);
            Assert.AreEqual(6+length,t.scores.Count);
            Assert.AreEqual(t.Overall,t.scores.Average(q=>(double)q),1e-6);
            Assert.Zero(desk.Active.Count);
            Assert.AreEqual(1,desk.Catalog.Count);
        }
    }
}
