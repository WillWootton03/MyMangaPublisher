using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Gameplay.Tests
{
    public class RosterTests
    {
        static readonly Guid CompanyId = Guid.Parse("33e03a5a522e4c75883ec84cb63044fd");
        static readonly Guid EditorId = Guid.Parse("56c212acf4a9486da4828ca678a94b4b");
        static readonly Guid ArtistId = Guid.Parse("9af9a316f6d14857bd51062253c9e1c3");

        static GameState Generate(int seed = GameSettings.TestSeed, RosterMode mode = RosterMode.PublishingTest) =>
            WorldGenerator.Generate(new GameSettings { seed = seed, mode = mode });

        [TestCase(19800101)]
        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(int.MinValue)]
        [TestCase(int.MaxValue)]
        public void ReplayIncludesNamesIdsTraitsCapsAndLinks(int seed)
        {
            var first = Generate(seed);
            var json = JsonUtility.ToJson(first.Capture());
            Assert.AreNotEqual(json,JsonUtility.ToJson(Generate(~seed).Capture()));
            Assert.AreEqual(json,JsonUtility.ToJson(Generate(seed).Capture()));
            Assert.AreEqual(4,first.Employees.Count);
            Assert.AreEqual(12,first.Mangaka.Count);
            Assert.AreEqual(12,first.Relations.ActiveCount);
            Assert.AreEqual(8,first.Relations.Partners(first.Publishers.Values.Single().Id).Count());
        }

        [Test]
        public void PinnedPublishingTest()
        {
            var game = Generate();
            Assert.AreEqual(19800101,game.Settings.seed);
            Assert.AreEqual("33e03a5a522e4c75883ec84cb63044fd",game.Publishers[CompanyId].id);
            var editor = game.Employees[EditorId];
            Assert.AreEqual("Oshima Natsumi",editor.name);
            Assert.AreEqual("Endo Hatsu",game.Mangaka[ArtistId].name);
            Assert.AreEqual(2.11f,game.Relations.Score(editor,game.Mangaka[ArtistId]),.00001);
            Assert.AreEqual(17708,editor.salaryCents);
            Assert.AreEqual(5000000,game.Publishers[CompanyId].loanCents);
            CollectionAssert.AreEqual(new[]{10,15,22,17,17,11,21,15,18,6,2,5},editor.skills);
            Assert.AreEqual((1,18,1,Genre.Kodomo),(editor.tier,editor.age,editor.level,editor.mainGenre));
        }

        [Test]
        public void DisablingSampleHistoryOnlyRemovesTheWorkLinks()
        {
            var bare = WorldGenerator.Generate(new GameSettings { sampleHistory = false });
            var test = Generate();
            Assert.AreEqual(4,bare.Relations.ActiveCount);
            foreach (var editor in bare.Employees.Values)
            {
                Assert.AreEqual(50,bare.Relations.Score(editor,bare.Publishers[CompanyId]));
                Assert.AreEqual(1,bare.Relations.Partners(editor.Id).Count());
            }
            foreach (var artist in bare.Mangaka.Values)
            {
                Assert.IsEmpty(bare.Relations.Partners(artist.Id));
                Assert.AreEqual(test.Mangaka[artist.Id].name,artist.name);
            }
        }

        [Test]
        public void AmbitiousBoostsDepartmentAndDerivedLevelXpButNotGenreExpertise()
        {
            var game = Generate();
            var editor = game.Employees[EditorId];
            editor.traits = new[] { "Ambitious" };
            editor.skills[(int)Skill.Negotiation] = 30;
            editor.CreditSkill(Skill.Negotiation, 10);
            Assert.AreEqual(12, editor.xp[(int)Skill.Negotiation]);
            Assert.AreEqual(1.2f, editor.overallXp, .0001f);
            editor.expertise[0] = 10;
            editor.CreditGenre(Genre.Kodomo, 5, game.Settings);
            Assert.AreEqual(5, editor.genreXp[0]);
            Assert.AreEqual(1.2f, editor.overallXp, .0001f);
        }

        [Test]
        public void SnapshotRestoresChangedStateWithoutRerolling()
        {
            var game = Generate();
            var e = game.Employees[EditorId];
            var m = game.Mangaka[ArtistId];
            game.Relations.Change(e,m,.25f);
            e.CreditSkill(Skill.Ideation,6);
            game.Random.Next(100);
            var json = JsonUtility.ToJson(game.Capture());
            var copy = GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(json));
            Assert.AreEqual(json,JsonUtility.ToJson(copy.Capture()));
            Assert.AreSame(copy.Employees[EditorId],copy.Relations.Partners(m.Id).Single(x=>x.Partner is Employee).Partner);
            Assert.AreEqual(game.Random.NextId(),copy.Random.NextId());
            Assert.AreEqual(e.Has("Ambitious") ? .72f : .6f,copy.Employees[EditorId].overallXp,.00001f);
        }

        [Test]
        public void LinksAreSymmetricSparseFractionalAndClamped()
        {
            var game = Generate();
            var e = game.Employees[EditorId];
            var m = game.Mangaka[ArtistId];
            var p = game.Publishers[CompanyId];
            var book = game.Relations;
            Assert.AreEqual(50,book.Score(p,e));
            Assert.AreEqual(2*(1+e.Rating(Skill.Morale)*.005f),book.Score(m,e),.00001);
            Assert.AreEqual(book.Score(e,m),book.Score(m,e));
            book.Change(m,e,200);
            Assert.AreEqual(100,book.Score(e,m));
            book.Change(e,m,-99.75f);
            Assert.AreEqual(.25f,book.Score(e,m));
            book.Change(m,e,-2);
            Assert.AreEqual(0,book.Score(e,m));
            Assert.AreEqual(11,book.ActiveCount);
            Assert.AreEqual(1,book.Partners(e.Id).Count());
            book.Change(m,p,-100);
            book.Change(m,p,5);
            Assert.Zero(book.Score(p,m));
            m.traits = new[]{"Fickle"};
            book.SignedTitle(m,p);
            Assert.AreEqual(22.5f,book.Score(p,m));
            Assert.Throws<ArgumentException>(()=>book.Score(m,m));
        }

        [Test]
        public void SameSeedKeepsEditorIdentitiesAndOnlyAdjustsOpeningTrioSkills()
        {
            var test = Generate();
            var preview = Generate(mode:RosterMode.WorldPreview);
            foreach (var original in test.Employees.Values)
            {
                var candidate = preview.Employees[original.Id];
                Assert.AreEqual(original.name,candidate.name);
                CollectionAssert.AreEqual(original.traits,candidate.traits);
                CollectionAssert.AreEqual(original.skills.Skip(8),candidate.skills.Skip(8));
                if (candidate.openingCandidate)
                {
                    Assert.AreEqual((1,1),(candidate.tier,candidate.level));
                    Assert.AreEqual(5,candidate.skills.Take(8).Count(x => x == 10));
                    Assert.AreEqual(3,candidate.skills.Take(8).Count(x => x == 30));
                }
                else
                {
                    CollectionAssert.AreEqual(original.skills,candidate.skills);
                    CollectionAssert.AreEqual(original.expertise,candidate.expertise);
                    Assert.AreEqual((original.tier,original.level),(candidate.tier,candidate.level));
                }
            }
            Assert.AreEqual(3,test.Employees.Keys.Count(id => preview.Employees[id].openingCandidate));
        }

        [Test]
        public void MangakaTierRollsCoverTheEntirePercentileRange()
        {
            var settings = new GameSettings();
            var weights = settings.mangakaTierPercentages;
            var counts = new int[5];
            for (int roll=1; roll<=100; roll++) counts[weights.TierForRoll(roll)-1]++;
            CollectionAssert.AreEqual(new[] {50,30,14,5,1},counts);

            settings.mangakaTierPercentages.veteran = 4;
            Assert.Throws<ArgumentException>(()=>WorldGenerator.Generate(settings));
            settings.mangakaTierPercentages.veteran = 7;
            settings.mangakaTierPercentages.superElite = -1;
            Assert.Throws<ArgumentException>(()=>WorldGenerator.Generate(settings));
        }

        [TestCase(1, 1,1, 1,1, 1,1)]
        [TestCase(2, 5,10, 1,3, 1,1)]
        [TestCase(3, 15,25, 3,8, 1,3)]
        [TestCase(4, 30,45, 8,15, 3,5)]
        [TestCase(5, 50,70, 15,25, 5,10)]
        public void StartingGenreLevelsFollowTierAndPreference(int tier, int prefMin, int prefMax,
            int neutralMin, int neutralMax, int dislikedMin, int dislikedMax)
        {
            var settings = new GameSettings { testMangaka = 48, mangakaTierPercentages = new MangakaTierChances
            {
                amateur = tier == 1 ? 100 : 0, semiPro = tier == 2 ? 100 : 0, professional = tier == 3 ? 100 : 0,
                veteran = tier == 4 ? 100 : 0, superElite = tier == 5 ? 100 : 0
            }};
            var game = WorldGenerator.Generate(settings);
            bool differentNeutrals = false;
            foreach (var artist in game.Mangaka.Values)
            {
                Assert.AreEqual(tier,artist.tier);
                Assert.AreNotEqual(artist.preferred,artist.disliked);
                Assert.That(artist.expertise[(int)artist.preferred],Is.InRange(prefMin,prefMax));
                Assert.That(artist.expertise[(int)artist.disliked],Is.InRange(dislikedMin,dislikedMax));
                var neutral = artist.expertise.Where((_,i)=>(Genre)i!=artist.preferred && (Genre)i!=artist.disliked).ToArray();
                Assert.AreEqual(4,neutral.Length);
                Assert.True(neutral.All(n=>n>=neutralMin && n<=neutralMax));
                Assert.True(artist.genreXp.All(x=>x==0));
                differentNeutrals |= neutral.Distinct().Count()>1;
            }
            Assert.AreEqual(tier>1,differentNeutrals);
        }

        [Test]
        public void PreferredGenreHasASecondMainPassionAboutSixtyPercentOfTheTime()
        {
            var game = WorldGenerator.Generate(new GameSettings { testMangaka = 10000, sampleHistory = false });
            foreach (Genre genre in Enum.GetValues(typeof(Genre)))
            {
                var artists = game.Mangaka.Values.Where(a=>a.preferred==genre).ToArray();
                Assert.IsNotEmpty(artists,genre.ToString());
                int paired = artists.Count(a=>ChapterProduction.SkillWeight(genre,
                    (ProductionSkill)Array.IndexOf(a.passions,Passion.Passion))==.40);
                Assert.That((double)paired/artists.Length,Is.InRange(.55,.65),genre.ToString());
            }
        }

        [Test]
        public void DislikedGenreOnlyRanksThePreferredGenresMinorPair()
        {
            var game = WorldGenerator.Generate(new GameSettings { testMangaka = 10000, sampleHistory = false });
            var genres = (Genre[])Enum.GetValues(typeof(Genre));
            int[,] counts = new int[genres.Length,genres.Length];
            var tied = new System.Collections.Generic.HashSet<ProductionSkill>();
            foreach (var artist in game.Mangaka.Values)
            {
                var preferred = artist.preferred;
                var disliked = artist.disliked;
                counts[(int)preferred,(int)disliked]++;
                var hate = (ProductionSkill)Array.IndexOf(artist.passions,Passion.Hate);
                var dislike = (ProductionSkill)Array.IndexOf(artist.passions,Passion.Dislike);
                Assert.AreEqual(.025,ChapterProduction.SkillWeight(preferred,hate));
                Assert.AreEqual(.025,ChapterProduction.SkillWeight(preferred,dislike));
                Assert.GreaterOrEqual(ChapterProduction.SkillWeight(disliked,hate),
                    ChapterProduction.SkillWeight(disliked,dislike));

                if (preferred==Genre.Shonen && disliked==Genre.Seinen)
                {
                    Assert.AreEqual(ProductionSkill.Dialogue,hate);
                    Assert.AreEqual(ProductionSkill.Paneling,dislike);
                }
                // Seinen and Josei use the same weights. Both minor skills should sometimes get Hate.
                if (preferred==Genre.Seinen && disliked==Genre.Josei) tied.Add(hate);
            }

            Assert.AreEqual(2,tied.Count);
            foreach (var preferred in genres)
            {
                int total = game.Mangaka.Values.Count(a=>a.preferred==preferred);
                foreach (var disliked in genres)
                {
                    int n = counts[(int)preferred,(int)disliked];
                    if (preferred==disliked) Assert.Zero(n);
                    else Assert.That((double)n/total,Is.InRange(.15,.25),$"{preferred} / {disliked}");
                }
            }
        }

        [Test]
        public void BothRosterModesUseTheSameSeededMangaka()
        {
            var preview = Generate(mode:RosterMode.WorldPreview);
            foreach (var artist in Generate().Mangaka.Values)
                Assert.AreEqual(JsonUtility.ToJson(artist),JsonUtility.ToJson(preview.Mangaka[artist.Id]));
        }

        [Test]
        public void WorldPreviewContainsAllPoolsAndOpeningTrio()
        {
            var game = Generate(mode:RosterMode.WorldPreview);
            var snapshot = JsonUtility.ToJson(game.Capture());
            Assert.AreEqual(snapshot,JsonUtility.ToJson(Generate(mode:RosterMode.WorldPreview).Capture()));
            var restored = GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(snapshot));
            Assert.AreEqual(snapshot,JsonUtility.ToJson(restored.Capture()));
            Assert.AreEqual(5,game.Publishers.Count);
            Assert.AreEqual(300,game.Employees.Count);
            Assert.AreEqual(200,game.Employees.Values.Count(e=>e.role==Role.Editor));
            Assert.AreEqual(50,game.Employees.Values.Count(e=>e.role==Role.Researcher));
            Assert.AreEqual(50,game.Employees.Values.Count(e=>e.role==Role.Marketer));
            Assert.AreEqual(500,game.Mangaka.Count);
            // Pin this seed's draws. Other seeds can land above or below the target percentages.
            CollectionAssert.AreEqual(new[] {256,153,63,19,9},
                Enumerable.Range(1,5).Select(tier=>game.Mangaka.Values.Count(a=>a.tier==tier)));
            Assert.Zero(game.Relations.ActiveCount);
            var trio = game.Employees.Values.Where(e=>e.openingCandidate).ToArray();
            Assert.AreEqual(3,trio.Length);
            Assert.True(trio.All(e=>e.skills.Take(8).Count(x=>x==30)==3));
            Assert.True(Enumerable.Range(0,8).All(i=>trio.Any(e=>e.skills[i]==30)));
            foreach (var a in game.Mangaka.Values)
            {
                Assert.AreNotEqual(a.preferred,a.disliked);
                Assert.True(a.genreXp.All(x=>x==0));
                Assert.AreEqual(2,a.passions.Count(x=>x==Passion.Neutral));
                Assert.AreEqual(5,a.passions.Distinct().Count());
                Assert.LessOrEqual(a.traits.Count(t=>t=="Gifted" || t=="Prodigy" || t=="Slow Learner"),1);
                for (int i=0;i<6;i++)
                {
                    Assert.That(a.caps[i],Is.InRange(a.skills[i],100-10*(int)a.passions[i]));
                    var skill = (ProductionSkill)i;
                    double weight = ChapterProduction.SkillWeight(a.preferred,skill);
                    if (a.passions[i]==Passion.BurningPassion) Assert.AreEqual(.40,weight);
                    if (a.passions[i]==Passion.Passion) Assert.True(weight==.40 || weight==.075);
                    if (a.passions[i]==Passion.Dislike || a.passions[i]==Passion.Hate) Assert.AreEqual(.025,weight);
                }
            }
        }

        [Test]
        public void PartnerLinksResolveTheSameRecordsInBothDirections()
        {
            var game = Generate();
            var editor = game.Employees[EditorId];
            var artist = game.Mangaka[ArtistId];
            var publisher = game.Publishers[CompanyId];
            foreach (var (a,b) in new (Party,Party)[] { (editor,artist), (editor,publisher), (artist,publisher) })
            {
                var forward = game.Relations.Partners(a.Id).Single(link => link.Partner == b);
                var reverse = game.Relations.Partners(b.Id).Single(link => link.Partner == a);
                Assert.AreEqual(forward.Score,reverse.Score);
                Assert.AreEqual(game.Relations.Score(a,b),forward.Score);
            }
        }

        [Test]
        public void RestoreRejectsDuplicateIdsAcrossPopulations()
        {
            var data = JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(Generate().Capture()));
            data.mangaka[0].id = data.employees[0].id;
            Assert.Throws<ArgumentException>(() => GameState.Restore(data));
        }

        [Test]
        public void RestorePreservesSnapshotOrderAndMatchesPeopleById()
        {
            var data = Generate().Capture();
            Array.Reverse(data.employees);
            Array.Reverse(data.mangaka);
            var game = GameState.Restore(data);
            Assert.AreEqual(2.11f,game.Relations.Score(game.Employees[EditorId],game.Mangaka[ArtistId]),.00001);
            Assert.AreEqual(JsonUtility.ToJson(data),JsonUtility.ToJson(game.Capture()));
        }

        [Test]
        public void OnlyMainGenreRollsWithinEditorTier()
        {
            var world=Generate(GameSettings.TestSeed,RosterMode.WorldPreview);
            int[] low={0,10,15,30,50,70}, high={0,15,30,50,70,90};
            var editors=world.Employees.Values.Where(e=>e.role==Role.Editor).ToArray();
            Assert.AreEqual(3,editors.Count(e=>e.openingCandidate));
            foreach (var e in editors)
            {
                for(int g=0;g<6;g++)
                {
                    if ((Genre)g!=e.mainGenre) Assert.AreEqual(5*e.tier,e.expertise[g]);
                    else if (e.openingCandidate) Assert.AreEqual(10,e.expertise[g]);
                    else Assert.That(e.expertise[g],Is.InRange(low[e.tier],high[e.tier]));
                }
            }
        }

        [Test]
        public void GrowthKeepsSalaryAndExpertiseSeparate()
        {
            var game = Generate();
            var e = game.Employees[EditorId];
            e.skills = new[]{30,30,30,10,10,10,10,10,12,12,12,8};
            Assert.AreEqual(19271,e.WeeklyBenchmarkCents(game.Settings));
            var salary = e.salaryCents;
            e.expertise[0]=10;
            e.CreditGenre(Genre.Kodomo,52,game.Settings);
            Assert.AreEqual(11,e.expertise[0]);
            Assert.AreEqual(2,e.genreXp[0]);
            Assert.Zero(e.overallXp);
            e.CreditSkill(Skill.Ideation,100);
            Assert.AreEqual(2,e.level);
            Assert.AreEqual(salary,e.salaryCents);
            foreach(var (level,slots) in new[]{(1,1),(4,1),(5,2),(15,3),(25,4),(30,4)})
            {
                e.level = level;
                Assert.AreEqual(slots,e.Slots);
            }
        }

        [Test]
        public void ChangingPoolSizeAndDifficultyDoesNotRerollOtherPeople()
        {
            var a = Generate(mode:RosterMode.WorldPreview);
            var b = WorldGenerator.Generate(new GameSettings { mode = RosterMode.WorldPreview,
                difficulty = Difficulty.Hard, editors = 10, rivals = 6 });
            Assert.AreEqual(JsonUtility.ToJson(a.Mangaka[ArtistId]),JsonUtility.ToJson(b.Mangaka[ArtistId]));
            Assert.AreEqual(3750000,b.Publishers[CompanyId].loanCents);
            Assert.AreEqual(b.Publishers[CompanyId].loanCents,b.Publishers[CompanyId].cashCents);
            Assert.AreEqual(1,b.RivalRules.Cost);
            Assert.AreEqual(1.25m,b.PlayerRules.Cost);
            Assert.Throws<ArgumentException>(()=>WorldGenerator.Generate(new GameSettings{testMangaka = 0}));
        }
    }
}
