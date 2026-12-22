using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Gameplay.Tests
{
    public class StartupTests
    {
        static GameState Reload(GameState game) =>
            GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(game.Capture())));

        [TestCase(10, 50, 25, 150)]
        [TestCase(11, 55, 28, 165)]
        [TestCase(200, 1000, 500, 3000)]
        public void TutorialSetupMatchesTheGeneratedWorldWithoutChangingDefaults(int rivals, int editors, int marketers, int artists)
        {
            var original = new GameSettings { mode=RosterMode.CampaignStart, difficulty=Difficulty.Hard,
                mainGenre=Genre.Seinen, secondaryGenre=Genre.Josei, rivals=7, seed=314 };
            var draft = original.Tutorial(rivals);
            draft.company = "First Chapter";
            Assert.AreEqual(7,original.rivals);
            Assert.False(original.playableYear);
            Assert.AreEqual(Genre.Seinen,original.mainGenre);
            Assert.AreNotEqual(draft.company,original.company);
            Assert.AreEqual(RosterMode.TutorialDemo,draft.mode);
            Assert.AreEqual(Difficulty.Normal,draft.difficulty);
            Assert.AreEqual(Genre.Shonen,draft.mainGenre);
            Assert.AreEqual(Genre.Kodomo,draft.secondaryGenre);
            var game = WorldGenerator.Generate(draft);
            Assert.AreEqual("First Chapter",game.Player.name);
            Assert.AreEqual(314,game.Settings.seed);
            Assert.AreEqual(rivals+1,game.Publishers.Count);
            Assert.AreEqual(editors,game.Employees.Values.Count(e=>e.role==Role.Editor));
            Assert.AreEqual(marketers,game.Employees.Values.Count(e=>e.role==Role.Marketer));
            Assert.AreEqual(100,game.Employees.Values.Count(e=>e.role==Role.Researcher));
            Assert.AreEqual(artists,game.Mangaka.Count);
            Assert.True(game.AwaitingEditor);
            Assert.AreEqual(3,game.Employees.Values.Count(e=>e.openingCandidate));
            Assert.NotNull(game.Year);
        }

        [Test]
        public void TutorialProtectsThePlayerAndHiresFromTheGeneratedPool()
        {
            var input = new GameSettings { mode=RosterMode.TutorialDemo, mainGenre=Genre.Josei,
                secondaryGenre=Genre.Seinen, difficulty=Difficulty.Hard, rivals=10 };
            var game = WorldGenerator.Generate(input);
            Assert.AreEqual(10,input.rivals);
            Assert.AreEqual(Genre.Shonen,game.Settings.mainGenre);
            Assert.AreEqual(Genre.Kodomo,game.Settings.secondaryGenre);
            Assert.AreEqual(Difficulty.Normal,game.Settings.difficulty);
            Assert.Zero(game.Player.fans);
            Assert.AreEqual(6,game.Publishers.Count);
            var rivals = game.Publishers.Values.Where(p=>!p.IsPlayer).ToArray();
            CollectionAssert.AreEquivalent(new[]{Genre.Kodomo,Genre.Shojo,Genre.Seinen,Genre.Josei,Genre.Gekiga},
                rivals.Select(p=>p.rivalFocus));
            var staff=game.Employees.Values;
            Assert.AreEqual(250,game.Employees.Count);
            Assert.AreEqual(50,staff.Count(e=>e.role==Role.Marketer && string.IsNullOrEmpty(e.employer)));
            Assert.Zero(staff.Count(e=>e.role==Role.Researcher));
            Assert.AreEqual(3,staff.Count(e=>e.openingCandidate && string.IsNullOrEmpty(e.employer)));
            Assert.IsTrue(game.AwaitingEditor);
            foreach (var p in rivals)
            {
                var hire=staff.SingleOrDefault(e=>e.employer==p.id);
                TestContext.WriteLine($"{p.name} tier {p.tier} {p.rivalFocus} / {hire?.name ?? "Vacant"} {hire?.tier} / {hire?.salaryCents/100m}");
                if (hire==null)
                {
                    Assert.False(staff.Any(e=>e.role==Role.Editor && !e.openingCandidate && string.IsNullOrEmpty(e.employer) &&
                        e.mainGenre==p.rivalFocus && e.tier<=p.tier && e.tier>=p.tier-1 &&
                        e.WeeklyBenchmarkCents(game.Settings)*Employee.PayWeeks<=p.openingSalaryBudgetCents));
                    continue;
                }
                Assert.AreEqual(Role.Editor,hire.role);
                Assert.AreEqual(p.rivalFocus,hire.mainGenre);
                Assert.That(hire.tier,Is.InRange(Math.Max(1,p.tier-1),p.tier));
                Assert.That(hire.salaryCents*Employee.PayWeeks,Is.InRange(1L,p.cashCents*3/10));
                Assert.AreEqual(50,game.Relations.Score(hire,p));
            }
            Assert.True(staff.Any(e=>!string.IsNullOrEmpty(e.employer)));
            var saved=Reload(game);
            Assert.True(saved.AwaitingEditor);
            var choices=saved.Employees.Values.Where(e=>e.openingCandidate).ToArray();
            Assert.Throws<ArgumentException>(()=>saved.ChooseOpeningEditor(game.Employees.Values.First()));
            saved.ChooseOpeningEditor(choices[1]);
            Assert.Throws<ArgumentException>(()=>saved.ChooseOpeningEditor(choices[0]));
            Assert.False(saved.Employees.Values.Any(e=>e.openingCandidate));
            Assert.AreEqual(1,saved.Employees.Values.Count(e=>e.employer==saved.Player.id));
            Assert.AreEqual(2,choices.Count(e=>string.IsNullOrEmpty(e.employer)));
            var restored=Reload(saved);
            Assert.False(restored.AwaitingEditor);
            Assert.AreEqual(JsonUtility.ToJson(saved.Capture()),JsonUtility.ToJson(restored.Capture()));
        }

        [Test]
        public void OpeningSearchIsSafeAcrossSeedsAndWhenThereAreNoApplicants()
        {
            int hires=0;
            for (int seed=1; seed<=100; seed++)
            {
                var game=WorldGenerator.Generate(new GameSettings { mode=RosterMode.TutorialDemo,seed=seed });
                var staff=game.Employees.Values.Where(e=>!string.IsNullOrEmpty(e.employer)).ToArray();
                hires+=staff.Length;
                Assert.AreEqual(staff.Length,staff.Select(e=>e.employer).Distinct().Count());
                Assert.AreEqual(3,game.Employees.Values.Count(e=>e.openingCandidate));
                foreach (var e in staff)
                {
                    var rival=game.Publishers[Guid.Parse(e.employer)];
                    Assert.False(rival.IsPlayer || e.openingCandidate);
                    Assert.AreEqual(Role.Editor,e.role);
                    Assert.AreEqual(rival.rivalFocus,e.mainGenre);
                    Assert.That(rival.tier-e.tier,Is.InRange(0,1));
                    Assert.LessOrEqual(e.salaryCents*Employee.PayWeeks,rival.openingSalaryBudgetCents);
                }
            }
            TestContext.WriteLine($"Seeds 1–100 / {hires} hires / {500-hires} unfilled");
            var scarce=WorldGenerator.Generate(new GameSettings { mode=RosterMode.TutorialDemo,editors=3 });
            Assert.True(scarce.Employees.Values.All(e=>string.IsNullOrEmpty(e.employer)));
            Assert.IsNull(Pitch(scarce,scarce.Publishers.Values.First(p=>!p.IsPlayer)));
            Assert.AreEqual(3,scarce.Employees.Values.Count(e=>e.role==Role.Editor));
        }

        [Test]
        public void CampaignSpecialtyFollowsThePlayersChoice()
        {
            var game=WorldGenerator.Generate(new GameSettings { mode=RosterMode.CampaignStart,
                mainGenre=Genre.Gekiga,secondaryGenre=Genre.Josei });
            var restored=Reload(game);
            var main=new PublisherSpecialty(restored.Settings,restored.Player,Genre.Gekiga);
            var other=new PublisherSpecialty(restored.Settings,restored.Player,Genre.Shonen);
            Assert.AreEqual(1100m,main.Demand(1000,2000));
            Assert.AreEqual(1.1f,main.ExpertiseRate);
            Assert.AreEqual(1000m,other.Demand(1000,2000));
            Assert.AreEqual(1f,other.ExpertiseRate);
            Assert.Zero(other.FanBonus);
        }

        [Test]
        public void CampaignDistributesIndependentSeededGenreQuotas()
        {
            var input=new GameSettings { mode=RosterMode.CampaignStart, mainGenre=Genre.Shojo, secondaryGenre=Genre.Shonen, rivals=10 };
            var game=WorldGenerator.Generate(input);
            Assert.AreEqual(Genre.Shojo,game.Settings.mainGenre);
            Assert.AreEqual(Genre.Shonen,game.Settings.secondaryGenre);
            var genres=(Genre[])Enum.GetValues(typeof(Genre));
            CollectionAssert.AreEqual(new[]{23,59,34,50,32,2},genres.Select(g=>game.Employees.Values.Count(e=>e.role==Role.Editor && e.mainGenre==g)));
            CollectionAssert.AreEqual(new[]{57,147,84,125,81,6},genres.Select(g=>game.Mangaka.Values.Count(a=>a.preferred==g)));
            CollectionAssert.AreEqual(new[]{1,3,2,2,2,0},genres.Select(g=>game.Publishers.Values.Count(p=>!p.IsPlayer && p.rivalFocus==g)));
            Assert.AreEqual(JsonUtility.ToJson(game.Capture()),JsonUtility.ToJson(WorldGenerator.Generate(input).Capture()));
            input.secondaryGenre=Genre.Shojo;
            Assert.Throws<ArgumentException>(()=>WorldGenerator.Generate(input));
        }

        static (GameState game,Publisher rival,Employee[] pool) Market(int tier)
        {
            var game=WorldGenerator.Generate(new GameSettings { mode=RosterMode.TutorialDemo, editors=7, marketers=0, mangaka=5 });
            var rival=game.Publishers.Values.First(p=>!p.IsPlayer);
            rival.tier=tier;
            rival.cashCents=100000000;
            rival.openingSalaryBudgetCents=30000000;
            var pool=game.Employees.Values.Where(e=>!e.openingCandidate).ToArray();
            foreach (var e in pool)
            {
                if (!string.IsNullOrEmpty(e.employer)) Assert.True(game.ReleaseEditor(e));
                e.level=1;
                game.Market.ChangeSpecialty(e,tier,Genre.Kodomo);
                e.expertise[(int)Genre.Shonen]=0;
            }
            return (game,rival,pool);
        }

        static MangaTitle Pitch(GameState game,Publisher rival,int index=0) =>
            game.Rivals.TryStartPitch(rival,"Spring",game.Mangaka.Values.ElementAt(index),Genre.Shonen,3,-1,ReleaseCycle.Weekly,1);

        [TestCase(1,10)] [TestCase(2,25)] [TestCase(3,40)] [TestCase(4,50)] [TestCase(5,60)]
        public void FallbackNeedsCurrentTierAndExpertiseAndSurvivesWeeklyClose(int tier,int cutoff)
        {
            var (game,rival,pool)=Market(tier);
            pool[0].expertise[1]=cutoff-1;
            game.Market.ChangeSpecialty(pool[1],tier==1 ? 2 : tier-1,Genre.Kodomo);
            pool[1].expertise[1]=100;
            Assert.IsNull(Pitch(game,rival));
            Assert.IsEmpty(game.Rivals.Catalog);
            Assert.True(pool.All(e=>string.IsNullOrEmpty(e.employer)));
            pool[0].expertise[1]=cutoff;
            var title=Pitch(game,rival);
            Assert.AreEqual(pool[0].id,title.editorId);
            Assert.AreEqual(Genre.Kodomo,pool[0].mainGenre);
            var restored=Reload(game);
            Assert.AreEqual(1,restored.Rivals.CloseWeek(1));
            Assert.AreEqual(1,restored.Rivals.Catalog.Single().scores.Count);
            restored.Employees[pool[0].Id].expertise[1]--;
            Assert.Zero(restored.Rivals.CloseWeek(2));
            Assert.AreEqual(1,restored.Rivals.Catalog.Single().scores.Count);
        }

        [Test]
        public void UseOpenSlotThenHireSpecialistsThenHighestQualifiedSubstitute()
        {
            var (game,rival,pool)=Market(3);
            pool[0].employer=rival.id;
            game.Market.ChangeSpecialty(pool[0],2,Genre.Shonen);
            game.Market.ChangeSpecialty(pool[1],3,Genre.Shonen);
            pool[1].expertise[1]=30;
            pool[2].expertise[1]=70;
            pool[3].expertise[1]=80;
            Assert.AreEqual(pool[0].id,Pitch(game,rival).editorId);
            Assert.AreEqual(pool[1].id,Pitch(game,rival,1).editorId);
            Assert.AreEqual(pool[3].id,Pitch(game,rival,2).editorId);
            Assert.AreEqual(pool[2].id,Pitch(game,rival,3).editorId);
            Assert.IsNull(Pitch(game,rival,4));
        }

        [Test]
        public void ExcludeOtherEmployersAndWrongTiersAndRespectTheRemainingBudget()
        {
            var (game,rival,pool)=Market(4);
            game.Market.ChangeSpecialty(pool[0],5,Genre.Shonen);
            game.Market.ChangeSpecialty(pool[1],2,Genre.Shonen);
            pool[2].employer=game.Player.id;
            game.Market.ChangeSpecialty(pool[2],4,Genre.Shonen);
            game.Market.ChangeSpecialty(pool[3],3,Genre.Shonen);
            rival.openingSalaryBudgetCents=pool[3].WeeklyBenchmarkCents(game.Settings)*Employee.PayWeeks-1;
            Assert.IsNull(Pitch(game,rival));
            rival.openingSalaryBudgetCents++;
            Assert.AreEqual(pool[3].id,Pitch(game,rival).editorId);
            Assert.True(game.ReleaseEditor(pool[2]));
            Assert.IsNull(Pitch(game,rival,1));
        }

        [Test]
        public void NewSpecialistHiresPreferOwnTierAndDoNotDoubleBook()
        {
            var (game,rival,pool)=Market(3);
            game.Market.ChangeSpecialty(pool[0],2,Genre.Shonen);
            game.Market.ChangeSpecialty(pool[1],3,Genre.Shonen);
            pool[0].expertise[1]=100;
            pool[1].expertise[1]=30;
            Assert.AreEqual(pool[1].id,Pitch(game,rival).editorId);
            Assert.AreEqual(pool[0].id,Pitch(game,rival,1).editorId);
            Assert.IsNull(Pitch(game,rival,2));
            Assert.AreEqual(2,game.Rivals.Catalog.Count);
        }

        [Test]
        public void HeadcountStopsHiringButAllowsAnotherExistingSlot()
        {
            var game=WorldGenerator.Generate(new GameSettings { mode=RosterMode.TutorialDemo,
                editors=14,marketers=0,mangaka=2 });
            var rival=game.Publishers.Values.First(p=>!p.IsPlayer);
            rival.tier=1;
            rival.openingSalaryBudgetCents=100000000;
            var pool=game.Employees.Values.Where(e=>!e.openingCandidate).ToArray();
            for (int i=0; i<pool.Length; i++)
            {
                var e=pool[i];
                e.employer=i<10 ? rival.id : null;
                game.Market.ChangeSpecialty(e,1,i==10 ? Genre.Shonen : Genre.Kodomo);
                e.expertise[1]=5;
            }
            Assert.IsNull(Pitch(game,rival));
            Assert.IsNull(pool[10].employer);
            game.Market.ChangeSpecialty(pool[2],1,Genre.Shonen);
            Assert.AreEqual(pool[2].id,Pitch(game,rival).editorId);
        }

        [Test]
        public void PlayerSpecialtyCapsDemandAndDoesNotApplyToRivals()
        {
            var (game,rival,_)=Market(3);
            var main=new PublisherSpecialty(game.Settings,game.Player,Genre.Shonen);
            var secondary=new PublisherSpecialty(game.Settings,game.Player,Genre.Kodomo);
            var ai=new PublisherSpecialty(game.Settings,rival,rival.rivalFocus);
            Assert.AreEqual(1100m,main.Demand(1000,2000));
            Assert.AreEqual(1050m,main.Demand(1000,1050));
            Assert.AreEqual(1000m,main.Demand(1000,1000));
            Assert.AreEqual(0m,main.Demand(1000,0));
            Assert.AreEqual(128700m,main.Demand(90000,200000,.30m));
            Assert.AreEqual(.15m,main.FanBonus);
            Assert.AreEqual(1050m,secondary.Demand(1000,2000));
            Assert.AreEqual(.05m,secondary.FanBonus);
            Assert.AreEqual(1000m,ai.Demand(1000,2000));
            Assert.AreEqual(1f,ai.ExpertiseRate);
            Assert.Zero(ai.FanBonus);
        }

        [TestCase(Genre.Shonen,1.1f)] [TestCase(Genre.Kodomo,1f)] [TestCase(Genre.Seinen,1f)]
        public void ReleaseBoostsGenreExperienceOnly(Genre genre,float rate)
        {
            var game=WorldGenerator.Generate(new GameSettings { mode=RosterMode.CampaignStart });
            var editor=game.Employees.Values.First(e=>e.openingCandidate);
            editor.traits=Array.Empty<string>();
            game.ChooseOpeningEditor(editor);
            var artist=game.Mangaka.Values.First();
            artist.traits=Array.Empty<string>();
            artist.expertise[(int)genre]=60;
            var desk=game.Publishing;
            desk.EventPercent=0;
            desk.StaffEvents=false;
            var cycle=ReleaseCycle.Weekly;
            var title=desk.Start("Launch",editor,artist,genre,3,-1,cycle,StoryRules.Range(ArcKind.Beginning,cycle).min,1);
            desk.CloseWeek(1);
            desk.CloseWeek(1);
            Assert.AreEqual(5f*rate,editor.genreXp[(int)genre],.001);
            Assert.AreEqual(ChapterProduction.GenreAward(cycle)*rate,artist.genreXp[(int)genre],.001);
            Assert.AreEqual(5f,editor.xp[(int)Skill.Mentoring],.001);
            Assert.Greater(title.launchPreview.sales,0);
            decimal fanRate=genre==Genre.Shonen ? 1.15m : genre==Genre.Kodomo ? 1.05m : 1m;
            decimal expected=title.launchPreview.sales*.02m*title.scores[0]/80m*1.15m*fanRate;
            Assert.AreEqual((long)Math.Round(expected,MidpointRounding.AwayFromZero),title.launchPreview.fans);
        }
    }
}
