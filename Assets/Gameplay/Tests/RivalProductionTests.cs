using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Gameplay.Tests
{
    public class RivalProductionTests
    {
        [TestCase(1,8)] [TestCase(6,9)] [TestCase(12,10)] [TestCase(18,11)] [TestCase(24,12)]
        public void RivalWorkRunsOnceAtClose(int level,int work)
        {
            var game=WorldGenerator.Generate(new GameSettings { mode=RosterMode.WorldPreview });
            var editor=game.Employees.Values.First();
            editor.employer=game.Publishers.Values.First(p=>!p.IsPlayer).id;
            editor.mainGenre=Genre.Shonen;
            editor.expertise[(int)Genre.Shonen]=50;
            editor.level=level;
            editor.skills[(int)Skill.Scheduling]=50;
            editor.skills[(int)Skill.Ideation]=60;
            editor.skills[(int)Skill.Encouragement]=80;
            var artist=game.Mangaka.Values.First();
            artist.traits=Array.Empty<string>();
            artist.expertise[1]=0;
            artist.stress=10;
            int state=game.Random.State;
            var title=game.Rivals.Start("Rival",editor,artist,Genre.Shonen,3,-1,ReleaseCycle.Monthly,1);
            // Ideation 60, Encouragement 80, Scheduling 50, both genre modifiers neutral.
            double expected=work*title.Arc.lockedBase*1.5*.88*.94*.96;
            game.Publishing.AdvanceTick(1,12);
            game.Publishing.CloseWeek(1);
            Assert.Zero(title.progress);
            Assert.AreEqual(50,artist.inspiration);
            Assert.AreEqual(0,game.Rivals.CloseWeek(1));
            Assert.AreEqual(0,game.Rivals.CloseWeek(1));
            Assert.AreEqual(expected,title.progress,1e-8);
            Assert.AreEqual(60,artist.inspiration);
            Assert.AreEqual(80,artist.motivation);
            Assert.AreEqual(50,artist.stress);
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

        static (GameState game,MangaTitle title,Mangaka artist) Fixture(Difficulty difficulty)
        {
            var game=WorldGenerator.Generate(new GameSettings { mode=RosterMode.WorldPreview, difficulty=difficulty });
            var editor=game.Employees.Values.First();
            editor.employer=game.Publishers.Values.First(p=>!p.IsPlayer).id;
            editor.mainGenre=Genre.Shonen;
            editor.expertise[(int)Genre.Shonen]=50;
            editor.level=12;
            editor.skills[(int)Skill.Scheduling]=50;
            editor.skills[(int)Skill.Ideation]=60;
            editor.skills[(int)Skill.Encouragement]=80;
            var artist=game.Mangaka.Values.First();
            artist.traits=Array.Empty<string>();
            artist.expertise[1]=0;
            artist.stress=10;
            var title=game.Rivals.Start("Fixture",editor,artist,Genre.Shonen,3,-1,ReleaseCycle.Monthly,1);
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
            Assert.AreEqual(60,artist.inspiration);
            Assert.AreEqual(80,artist.motivation);
            Assert.AreEqual(50,artist.stress);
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
            double expected=previous+10*title.Arc.lockedBase;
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

        [TestCase(0,20,80,.76,.936)]
        [TestCase(50,50,50,.85,.96)]
        [TestCase(100,100,0,1,1)]
        public void EditorConditionsReplaceDrainWithoutAccumulation(int skill,int mood,int stress,double factor,double modifier)
        {
            var (game,title,artist)=Fixture(Difficulty.Normal);
            var editor=game.Publishing.Editor(title);
            foreach (var key in new[]{Skill.Scheduling,Skill.Ideation,Skill.Encouragement})
                editor.skills[(int)key]=skill;
            artist.stress=92;
            artist.inspiration=0;
            artist.motivation=100;
            for (int week=1;week<=3;week++)
            {
                game.Rivals.CloseWeek(week);
                Assert.IsFalse(title.burnout);
                Assert.AreEqual(stress,artist.stress);
                Assert.AreEqual(mood,artist.inspiration);
                Assert.AreEqual(mood,artist.motivation);
                Assert.AreEqual(week*10*1.5*title.Arc.lockedBase*factor*factor*modifier,title.progress,1e-8);
            }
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
