using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Gameplay.Tests
{
    public class RivalProductionTests
    {
        [TestCase(1,8)] [TestCase(6,9)] [TestCase(12,10)] [TestCase(18,11)] [TestCase(24,12)]
        public void RivalWorkRunsOnceAtClose(int level,int budget)
        {
            var (game,title,artist)=Fixture(Difficulty.Normal);
            var editor=game.Publishing.Editor(title);
            editor.level=level;
            int state=game.Random.State;
            double expected=(budget-3)*title.Arc.lockedBase*1.5*.97*.97*.992;
            game.Publishing.AdvanceTick(1,12);
            game.Publishing.CloseWeek(1);
            Assert.Zero(title.progress);
            Assert.AreEqual(90,artist.inspiration);
            Assert.AreEqual(0,game.Rivals.CloseWeek(1));
            Assert.AreEqual(0,game.Rivals.CloseWeek(1));
            Assert.AreEqual(expected,title.progress,1e-8);
            Assert.AreEqual(90,artist.inspiration);
            Assert.AreEqual(91,artist.motivation);
            Assert.AreEqual(10.5,artist.stress);
            Assert.IsFalse(title.hasIntervened);
            Assert.Zero(artist.genreXp[1]);
            Assert.AreEqual(state,game.Random.State);
            var copy=GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(game.Capture())));
            for (int week=2;week<=12;week++)
            {
                int count=game.Rivals.CloseWeek(week);
                Assert.AreEqual(week%4==0 ? 1 : 0,count);
                Assert.AreEqual(count,copy.Rivals.CloseWeek(week));
                if (week==4) Assert.Greater(artist.expertise[1],0);
            }
            Assert.AreEqual(JsonUtility.ToJson(game.Capture()),JsonUtility.ToJson(copy.Capture()));
        }

        static (GameState game,MangaTitle title,Mangaka artist) Fixture(Difficulty difficulty,
            ReleaseCycle cycle=ReleaseCycle.Monthly)
        {
            var game=WorldGenerator.Generate(new GameSettings { mode=RosterMode.WorldPreview, difficulty=difficulty,
                editors=3, mangaka=2, marketers=0, researchers=0 });
            var editor=game.Employees.Values.First();
            editor.employer=game.Publishers.Values.First(p=>!p.IsPlayer).id;
            editor.mainGenre=Genre.Shonen;
            game.Market.RefreshEditor(editor);
            editor.expertise[(int)Genre.Shonen]=50;
            editor.level=12;
            editor.skills[(int)Skill.Scheduling]=50;
            editor.skills[(int)Skill.Ideation]=60;
            editor.skills[(int)Skill.Encouragement]=80;
            var artist=game.Mangaka.Values.First();
            artist.traits=Array.Empty<string>();
            artist.expertise[1]=0;
            artist.stress=10;
            artist.motivation=artist.inspiration=90;
            var title=game.Rivals.Start("Fixture",editor,artist,Genre.Shonen,3,-1,cycle,1);
            return (game,title,artist);
        }

        [TestCase(Difficulty.Easy,.75f)]
        [TestCase(Difficulty.Normal,1f)]
        [TestCase(Difficulty.Hard,1.25f)]
        public void DifficultyScalesOnlyNewRivalWork(Difficulty difficulty,float gain)
        {
            var (game,title,artist)=Fixture(difficulty);
            var (baseline,reference,_)=Fixture(Difficulty.Normal);
            baseline.Rivals.CloseWeek(1);
            game.Rivals.CloseWeek(1);
            Assert.AreEqual(reference.progress*gain,title.progress,1e-8);
            Assert.AreEqual(90,artist.inspiration);
            Assert.AreEqual(91,artist.motivation);
            Assert.AreEqual(10.5,artist.stress);
            Assert.AreEqual(1,game.RivalRules.SkillXp);
            Assert.AreEqual(baseline.Random.State,game.Random.State);
            Assert.AreEqual(10,title.budget);
        }

        [Test]
        public void CustomSettingsSurviveReloadAndResetWithoutChangingPriorProduction()
        {
            var (game,title,artist)=Fixture(Difficulty.Hard);
            var before=game.PlayerRules;
            game.Rivals.CloseWeek(1);
            double previous=title.progress;
            game.Settings.SetRivalProduction(new RivalProductionRates {points=.5f, outputPercent=200, influencePercent=0});
            Assert.AreEqual(previous,title.progress);
            Assert.AreEqual(before,game.PlayerRules);
            var copy=GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(game.Capture())));
            Assert.True(copy.Settings.overrideRivalProduction);
            Assert.AreEqual(.5f,copy.Settings.RivalProduction.points);
            Assert.AreEqual(200,copy.Settings.RivalProduction.outputPercent);
            Assert.AreEqual(0,copy.Settings.RivalProduction.influencePercent);
            double expected=previous+7*title.Arc.lockedBase;
            game.Rivals.CloseWeek(2);
            copy.Rivals.CloseWeek(2);
            Assert.AreEqual(expected,title.progress,1e-8);
            Assert.AreEqual(title.progress,copy.Rivals.Catalog[0].progress,1e-8);
            game.Settings.SetRivalProduction(null);
            Assert.False(game.Settings.overrideRivalProduction);
            Assert.AreEqual(RivalProductionRates.For(Difficulty.Hard),game.Settings.RivalProduction);
        }

        [Test]
        public void InvalidCustomRatesCannotPartiallyChangeTheRun()
        {
            var settings=new GameSettings();
            foreach (var invalid in new[]{0f,.49f,1.26f,float.NaN,float.PositiveInfinity})
                Assert.Throws<ArgumentOutOfRangeException>(()=>settings.SetRivalProduction(
                    new RivalProductionRates { points=invalid, outputPercent=150, influencePercent=40 }));
            foreach (var output in new[]{49,201})
                Assert.Throws<ArgumentOutOfRangeException>(()=>settings.SetRivalProduction(
                    new RivalProductionRates { points=1, outputPercent=output, influencePercent=40 }));
            foreach (var influence in new[]{-1,101})
                Assert.Throws<ArgumentOutOfRangeException>(()=>settings.SetRivalProduction(
                    new RivalProductionRates { points=1, outputPercent=150, influencePercent=influence }));
            Assert.False(settings.overrideRivalProduction);
            settings.overrideRivalProduction=true;
            settings.customRivalProduction=default;
            Assert.Throws<ArgumentOutOfRangeException>(()=>settings.Validate());
        }

        [Test]
        public void PreviewUsesTheDocumentedOpeningConditionsAndRealReleasePath()
        {
            var preview=new RivalProductionPreview();
            var control=new RivalProductionPreview();
            var rates=RivalProductionRates.For(Difficulty.Normal);
            var (plan,score)=preview.Forecast(rates);
            Assert.AreEqual(RivalWeekMode.Recovery,plan.Mode);
            Assert.AreEqual(.49769,plan.Production,.00001);
            Assert.AreEqual(.16615,plan.Motivation,.00001);
            Assert.AreEqual(.08667,plan.Inspiration,.00001);
            Assert.AreEqual(.24949,plan.Stress,.00001);
            Assert.AreEqual(20.9415,score.Raw,.0001);
            Assert.AreEqual(42,score.Quality);
            Assert.Zero(preview.Week);
            Assert.AreEqual(28,preview.Artist.motivation);
            preview.Advance(rates);
            control.Advance(rates);
            Assert.AreEqual(score.Raw,preview.LastChapter.Value.Raw);
            Assert.AreEqual(control.LastChapter.Value,preview.LastChapter.Value);
            Assert.AreEqual(30,preview.Artist.motivation);
            Assert.AreEqual(30,preview.Artist.inspiration);
            Assert.AreEqual(70,preview.Artist.stress);
            Assert.AreEqual(RivalWeekMode.Maintain,preview.Forecast(rates).plan.Mode);
        }

        [Test]
        public void PreviewCanReproduceDepletionWithoutChangingLiveGenreProgression()
        {
            var rates=RivalProductionRates.For(Difficulty.Normal);
            var depleted=new RivalProductionPreview(1,true);
            for (int week=1;week<=6;week++)
            {
                var (plan,score)=depleted.Forecast(rates);
                Assert.AreEqual(week<=4 ? .25 : week==5 ? .5585 : .6083,plan.Production,.00005);
                depleted.Advance(rates);
                Assert.AreEqual(score.Raw,depleted.LastChapter.Value.Raw);
                Assert.That(depleted.LastChapter.Value.QualityFactor,Is.InRange(.95,1.05));
            }
            Assert.AreEqual(0,depleted.Artist.expertise[1]);
            Assert.AreEqual(30,depleted.Artist.motivation);
            Assert.AreEqual(30,depleted.Artist.inspiration);
            Assert.AreEqual(70,depleted.Artist.stress);
        }

        [Test]
        public void PausedWeeksAndLegacyHiatusPreserveProgressAndDoNotRoll()
        {
            var (game,title,artist)=Fixture(Difficulty.Normal);
            game.Rivals.CloseWeek(1);
            int state=game.Capture().rivalState;
            double bank=title.progress;
            title.interruptedWeeks=1;
            game.Rivals.CloseWeek(2);
            Assert.Zero(title.interruptedWeeks);
            Assert.AreEqual(10.5,artist.stress);
            title.burnout=true;
            artist.stress=37;
            game.Rivals.CloseWeek(3);
            Assert.False(title.burnout);
            Assert.AreEqual(30,artist.stress);
            Assert.AreEqual(6,title.dueWeek);
            Assert.AreEqual(1,title.workWeeks);
            Assert.AreEqual(bank,title.progress);
            Assert.AreEqual(state,game.Capture().rivalState);
        }

        [Test]
        public void StressAloneDoesNotBlockRivalRecoveryButAssignmentsStillDo()
        {
            var (game,title,_)=Fixture(Difficulty.Normal);
            var editor=game.Publishing.Editor(title);
            var other=game.Mangaka.Values.Skip(1).First();
            other.stress=100;
            Assert.IsTrue(game.Publishing.Busy(other));
            var recovering=game.Rivals.Start("Recovery",editor,other,Genre.Shonen,3,-1,ReleaseCycle.Weekly,1);
            game.Rivals.CloseWeek(1);
            Assert.Less(other.stress,100);
            Assert.IsTrue(recovering.hasIntervened);
            Assert.IsFalse(recovering.burnout);
            Assert.Throws<ArgumentException>(()=>game.Rivals.Start("Busy",editor,other,Genre.Shonen,3,-1,ReleaseCycle.Weekly,2));
        }

        [Test]
        public void BalancedWaitsForABreachAndResumesWhenSafe()
        {
            var (game,title,artist)=Fixture(Difficulty.Normal);
            var editor=game.Publishing.Editor(title);
            editor.level=1;
            artist.motivation=artist.inspiration=30;
            artist.stress=70;
            game.Rivals.CloseWeek(1);
            Assert.False(title.hasIntervened);
            Assert.AreEqual(70.5,artist.stress);
            game.Rivals.CloseWeek(2);
            Assert.True(title.hasIntervened);
            Assert.AreEqual(70,artist.stress);
            Assert.AreEqual(RivalWeekMode.Maintain,new RivalWeekPlan(editor,artist,title.genre,true).Mode);
            artist.stress=2;
            artist.inspiration=artist.motivation=95;
            Assert.AreEqual(RivalWeekMode.Balanced,new RivalWeekPlan(editor,artist,title.genre,true).Mode);
        }

        [Test]
        public void DepletedReferenceKeepsWorkFloorThenRecoversAndMaintainsThroughReload()
        {
            var (game,title,artist)=Fixture(Difficulty.Normal);
            var editor=game.Publishing.Editor(title);
            editor.level=1;
            editor.skills[(int)Skill.Encouragement]=52;
            editor.skills[(int)Skill.Ideation]=55;
            editor.skills[(int)Skill.Scheduling]=57;
            artist.motivation=artist.inspiration=0;
            artist.stress=100;
            for (int week=1;week<=6;week++)
            {
                artist.expertise[1]=0; // The calculator holds genre level constant across the monthly release.
                var plan=new RivalWeekPlan(editor,artist,title.genre,title.hasIntervened);
                Assert.AreEqual(week<=5 ? RivalWeekMode.Recovery : RivalWeekMode.Maintain,plan.Mode);
                Assert.AreEqual(week<=4 ? .25 : week==5 ? .5585 : .6083,plan.Production,.00005);
                Assert.AreEqual(1,plan.Production+plan.Motivation+plan.Inspiration+plan.Stress,1e-10);
                game.Rivals.CloseWeek(week);
                Assert.IsFalse(title.burnout);
                if (week>=5)
                {
                    Assert.AreEqual(30,artist.motivation);
                    Assert.AreEqual(30,artist.inspiration);
                    Assert.AreEqual(70,artist.stress);
                }
                game=GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(game.Capture())));
                title=game.Rivals.Catalog.Single();
                artist=game.Publishing.Artist(title);
                editor=game.Publishing.Editor(title);
                Assert.True(title.hasIntervened);
            }
        }

        [TestCase(1)] [TestCase(12)] [TestCase(30)]
        public void RecoverySurvivesAnArcChangeAndSustainsFractionalTargets(int level)
        {
            var (game,title,artist)=Fixture(Difficulty.Normal,ReleaseCycle.Weekly);
            var editor=game.Publishing.Editor(title);
            editor.level=level;
            artist.motivation=artist.inspiration=0;
            artist.stress=100;
            title.target=100;
            double target=30+70d*(level-1)/29;
            for (int week=1;week<=30;week++)
            {
                var plan=new RivalWeekPlan(editor,artist,title.genre,title.hasIntervened);
                Assert.That(plan.Production,Is.InRange(.25,1d));
                Assert.AreEqual(1,game.Rivals.CloseWeek(week));
                Assert.IsTrue(title.hasIntervened);
                if (week<20) continue;
                Assert.AreEqual(RivalWeekMode.Maintain,plan.Mode);
                Assert.AreEqual((float)target,artist.motivation);
                Assert.AreEqual((float)target,artist.inspiration);
                Assert.AreEqual((float)(100-target),artist.stress);
            }
            Assert.Greater(title.arcs.Count,1);
        }

        [TestCase(45,.95,66.5,67)] [TestCase(45,1,70,70)] [TestCase(45,1.05,73.5,74)]
        [TestCase(147,1.05,100,99)] [TestCase(150,.95,95,95)] [TestCase(150,1.05,100,100)]
        [TestCase(45.6,.95,66.88,67)]
        public void FinalRollUsesUnroundedCurveAndRequiresFullTargetFor100(
            double points,double factor,double exact,int expected)
        {
            var score=ChapterProduction.Score(points,ReleaseCycle.Weekly,factor);
            Assert.AreEqual(points,score.Raw);
            Assert.AreEqual(exact,score.ExactQuality,1e-10);
            Assert.AreEqual(expected,score.Quality);
        }

        [TestCase(ReleaseCycle.Weekly)] [TestCase(ReleaseCycle.Biweekly)]
        [TestCase(ReleaseCycle.Monthly)] [TestCase(ReleaseCycle.OneShot)]
        public void OnlyDueChaptersRollOnceAndRecordTheSameScoreEverywhere(ReleaseCycle cycle)
        {
            var (game,title,_)=Fixture(Difficulty.Normal,cycle);
            int state=game.Capture().rivalState;
            double bank=0;
            for (int week=1;week<title.Weeks;week++)
            {
                Assert.Zero(game.Rivals.CloseWeek(week));
                Assert.AreEqual(state,game.Capture().rivalState);
                bank+=title.lastContribution;
            }
            var random=new GameRandom(state);
            double factor=random.Range(9500,10500)/10000d;
            Assert.AreEqual(1,game.Rivals.CloseWeek(title.Weeks));
            Assert.Zero(game.Rivals.CloseWeek(title.Weeks));
            var expected=ChapterProduction.Score(bank+title.lastContribution,cycle,factor);
            Assert.AreEqual(expected,title.lastCalculation.Value);
            Assert.AreEqual(expected.Quality,title.scores.Single());
            Assert.AreEqual(expected.Quality,title.ArcQuality);
            Assert.AreEqual(expected.Quality,title.Overall);
            var copy=GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(game.Capture())));
            Assert.AreEqual(random.State,copy.Capture().rivalState);
            Assert.AreEqual(expected.Quality,copy.Rivals.Catalog.Single().scores.Single());
        }

        [Test]
        public void RivalCannotStartOffGenreEvenWithAFreeSlot()
        {
            var (game,title,_)=Fixture(Difficulty.Normal);
            var editor=game.Publishing.Editor(title);
            var other=game.Mangaka.Values.Skip(1).First();
            Assert.Throws<ArgumentException>(()=>game.Rivals.Start("Other",editor,other,Genre.Josei,1,-1,ReleaseCycle.Weekly,1));
            Assert.AreEqual(1,game.Rivals.Catalog.Count);
            Assert.DoesNotThrow(()=>game.Rivals.Start("Specialist",editor,other,Genre.Shonen,3,-1,ReleaseCycle.Weekly,1));
        }

        [Test]
        public void LegacyOverrideKeepsPointDifficultyAndAdoptsTrialDefaults()
        {
            var (game,title,artist)=Fixture(Difficulty.Normal);
            var data=game.Capture();
            data.version=2;
            data.settings.overrideRivalProduction=true;
            data.settings.customRivalProduction=new RivalProductionRates{points=.75f};
            var copy=GameState.Restore(data);
            Assert.AreEqual(.75f,copy.Settings.RivalProduction.points);
            Assert.AreEqual(150,copy.Settings.RivalProduction.outputPercent);
            Assert.AreEqual(40,copy.Settings.RivalProduction.influencePercent);
        }
    }
}
