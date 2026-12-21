using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace MyMangaPublisher.Gameplay.Tests
{
    public sealed class RosterMarketTests
    {
        static GameState Reload(GameState game)
        {
            string json = JsonUtility.ToJson(game.Capture());
            StringAssert.DoesNotContain("marketSlot",json);
            // Unity can round the last digit of a double while parsing. Isolate index reconstruction.
            var parsed = JsonUtility.FromJson<RosterSnapshot>(json);
            string beforeRestore = JsonUtility.ToJson(parsed);
            var copy = GameState.Restore(parsed);
            Assert.AreEqual(beforeRestore,JsonUtility.ToJson(copy.Capture()));
            return copy;
        }

        // Independent oracle from original dictionaries and the caller's expected assignments.
        static void Verify(GameState game,params Guid[] unavailable)
        {
            var market = game.Market;
            var blocked = new HashSet<Guid>(unavailable);
            var seen = new HashSet<Person>();
            var employees = game.Employees.Values;
            var artists = game.Mangaka.Values;
            foreach (var p in game.Publishers.Values)
            {
                var team = market.Staff(p).Take(game.Employees.Count+1).ToArray();
                CollectionAssert.AreEquivalent(employees.Where(e=>e.role==Role.Editor && e.employer==p.id),team);
                foreach (var e in team) Assert.True(seen.Add(e));
            }
            for (int tier=1; tier<=5; tier++)
            foreach (Genre g in Enum.GetValues(typeof(Genre)))
            {
                var expected = employees.Where(e=>e.role==Role.Editor && !e.openingCandidate &&
                    string.IsNullOrEmpty(e.employer) && e.tier==tier && e.mainGenre==g);
                var actual = market.AvailableEditors(tier,g).Take(game.Employees.Count+1).ToArray();
                CollectionAssert.AreEquivalent(expected,actual);
                foreach (var e in actual) Assert.True(seen.Add(e));

                var free = artists.Where(a=>a.tier==tier && a.preferred==g && !blocked.Contains(a.Id));
                var found = market.AvailableMangaka(tier,g,true).Take(game.Mangaka.Count+1).ToArray();
                CollectionAssert.AreEquivalent(free,found);
                CollectionAssert.AreEquivalent(free.Where(a=>a.stress<100),
                    market.AvailableMangaka(tier,g).Take(game.Mangaka.Count+1));
                foreach (var a in found) Assert.True(seen.Add(a));
            }
            foreach (var a in artists)
            {
                Assert.AreSame(a,game.Mangaka[a.Id]);
                Assert.AreEqual(blocked.Contains(a.Id) || a.stress>=100,game.Publishing.Busy(a));
            }
            foreach (var e in employees) Assert.AreSame(e,game.Employees[e.Id]);
            Assert.False(game.Mangaka.ContainsKey(Guid.Empty));
            Assert.False(game.Employees.ContainsKey(Guid.Empty));
        }

        [TestCase(RosterMode.WorldPreview)]
        [TestCase(RosterMode.TutorialDemo)]
        [TestCase(RosterMode.CampaignStart)]
        [TestCase(RosterMode.PublishingTest)]
        public void EveryBucketMatchesCanonicalRosterBeforeAndAfterRestore(RosterMode mode)
        {
            var game = WorldGenerator.Generate(new GameSettings { mode=mode });
            Verify(game);
            game = Reload(game);
            Verify(game);
            if (!game.AwaitingEditor) return;
            var options = game.Employees.Values.Where(e=>e.openingCandidate).ToArray();
            game.ChooseOpeningEditor(options[1]);
            Assert.AreSame(options[1],game.Market.Staff(game.Player).Single());
            Verify(game);
            Verify(Reload(game));
        }

        [Test]
        public void RepeatedTransfersAndPromotionsPreserveOneMembershipPerRecord()
        {
            var game = WorldGenerator.Generate(new GameSettings { mode=RosterMode.CampaignStart, rivals=10 });
            var chosen = game.Employees.Values.First(e=>e.openingCandidate);
            game.ChooseOpeningEditor(chosen);
            var editors = game.Employees.Values.Where(e=>e.role==Role.Editor).ToArray();
            var authors = game.Mangaka.Values.ToArray();
            var rng = new System.Random(19800101);
            for (int pass=0; pass<12; pass++)
            {
                for (int i=0; i<256; i++)
                {
                    var e = editors[rng.Next(editors.Length)];
                    var a = authors[rng.Next(authors.Length)];
                    game.Market.ChangeSpecialty(e,rng.Next(1,6),(Genre)rng.Next(6));
                    game.Market.ChangeSpecialty(a,rng.Next(1,6),(Genre)rng.Next(6));
                }
                Verify(game);
            }
            Assert.True(game.ReleaseEditor(chosen));
            Assert.False(game.ReleaseEditor(chosen));
            Assert.AreEqual(0,chosen.salaryCents);
            Assert.Contains(game.Player.id,chosen.previousEmployers);
            Verify(Reload(game));
        }

        [Test]
        public void ForeignPeopleInvalidKeysAndNonEditorsCannotCorruptTheLists()
        {
            var g = WorldGenerator.Generate(new GameSettings { mode=RosterMode.CampaignStart });
            var foreign = Reload(g);
            var m = g.Market;
            Assert.Throws<ArgumentException>(()=>m.ChangeSpecialty(foreign.Mangaka.Values.First(),1,Genre.Josei));
            Assert.Throws<ArgumentException>(()=>m.RefreshEditor(foreign.Employees.Values.First()));
            Assert.Throws<ArgumentException>(()=>m.Staff(foreign.Player));
            Assert.Throws<ArgumentException>(()=>m.RefreshEditor(g.Employees.Values.First(e=>e.role==Role.Marketer)));
            Assert.Throws<ArgumentOutOfRangeException>(()=>m.AvailableEditors(0,Genre.Shojo));
            Assert.Throws<ArgumentOutOfRangeException>(()=>m.AvailableMangaka(6,Genre.Josei).ToArray());
            Assert.Throws<ArgumentOutOfRangeException>(()=>m.ChangeSpecialty(g.Mangaka.Values.First(),1,(Genre)6));
            Assert.False(g.ReleaseEditor(foreign.Employees.Values.First(e=>!string.IsNullOrEmpty(e.employer))));
            Verify(g);
        }

        [Test]
        public void InterleavedSaveOrderAndChangingPoolSizesDoNotShiftLinks()
        {
            var game = WorldGenerator.Generate(new GameSettings { mode=RosterMode.CampaignStart, editors=80 });
            var snapshot = game.Capture();
            snapshot.employees = snapshot.employees.OrderBy(e=>e.name).ToArray();
            Array.Reverse(snapshot.mangaka);
            snapshot.settings.editors=3;
            snapshot.settings.mangaka=2;
            Verify(GameState.Restore(snapshot));
        }

        [Test]
        public void PlayerSeriesAndBurnoutHoldOnlyTheAffectedPeopleThroughReload()
        {
            var game = WorldGenerator.Generate(new GameSettings { sampleHistory=false });
            var desk = game.Publishing;
            desk.EventPercent=0;
            desk.StaffEvents=false;
            var editor = game.Employees.Values.First();
            var author = game.Mangaka.Values.First();
            var title = desk.Start("One",editor,author,Genre.Shonen,3,-1,ReleaseCycle.OneShot,1,1);
            Assert.False(game.ReleaseEditor(editor));
            game.Market.ChangeSpecialty(author,5,Genre.Josei);
            Verify(game,author.Id);
            for (int week=1; week<=3; week++) desk.CloseWeek(week);
            author.stress=99.99f;
            desk.CloseWeek(4);
            Assert.True(title.completed && title.burnout);
            game = Reload(game);
            Verify(game,author.Id);
            Assert.True(game.ReleaseEditor(game.Employees[editor.Id]));
            for (int week=5; week<=13; week++) game.Publishing.CloseWeek(week);
            Verify(game,author.Id);
            game.Publishing.CloseWeek(14);
            Verify(game);
            Assert.AreSame(game.Mangaka[author.Id],game.Market.AvailableMangaka(5,Genre.Josei).Single(a=>a.Id==author.Id));
        }

        [Test]
        public void ScheduledEditorCannotBeReleasedUntilReassignmentClears()
        {
            var game = WorldGenerator.Generate(new GameSettings());
            var team = game.Market.Staff(game.Player).ToArray();
            var desk = game.Publishing;
            var t = desk.Start("One",team[0],game.Mangaka.Values.First(),Genre.Shonen,3,-1,ReleaseCycle.Weekly,5,1);
            desk.AdvanceTick(1,1);
            desk.Assign(t,team[1]);
            Assert.False(game.ReleaseEditor(team[1]));
            Assert.False(game.ReleaseEditor(team[0]));
            desk.CloseWeek(1);
            Assert.True(game.ReleaseEditor(team[0]));
            Assert.False(game.ReleaseEditor(team[1]));
            Verify(game,Guid.Parse(t.artistId));
        }

        static (GameState game,Publisher publisher,Employee[] candidates) SingleMarket(int count)
        {
            var g = WorldGenerator.Generate(new GameSettings {mode=RosterMode.CampaignStart,editors=count+1,
                marketers=0,mangaka=count,seed=19800101});
            g.ChooseOpeningEditor(g.Employees.Values.First(e=>e.openingCandidate));
            var p = g.Publishers.Values.First(x=>!x.IsPlayer);
            p.tier=3;
            p.cashCents=p.openingSalaryBudgetCents=100000000;
            var candidates = g.Employees.Values.Where(e=>e.employer!=g.Player.id).ToArray();
            foreach (var e in candidates)
            {
                if (!string.IsNullOrEmpty(e.employer)) Assert.True(g.ReleaseEditor(e));
                g.Market.ChangeSpecialty(e,3,Genre.Shonen);
                e.level=1;
                Array.Fill(e.skills,20);
                e.expertise[1]=50;
            }
            foreach (var a in g.Mangaka.Values) g.Market.ChangeSpecialty(a,3,Genre.Shonen);
            return (g,p,candidates);
        }

        [TestCase(0)] [TestCase(8)] [TestCase(16)]
        public void HireAndReleaseAtHeadMiddleAndTail(int position)
        {
            var (game,p,_) = SingleMarket(17);
            var market = game.Market;
            var editor = market.AvailableEditors(3,Genre.Shonen).ElementAt(position);
            var author = market.AvailableMangaka(3,Genre.Shonen).ElementAt(position);
            editor.expertise[1]=100;
            for (int i=0; i<4; i++)
            {
                var t = game.Rivals.TryStartPitch(p,"Spring",author,Genre.Shonen,3,-1,ReleaseCycle.OneShot,i*4+1);
                Assert.AreSame(editor,game.Publishing.Editor(t));
                Assert.AreSame(editor,market.Staff(p).Single());
                Assert.False(game.ReleaseEditor(editor));
                Assert.Throws<ArgumentException>(()=>game.Rivals.TryStartPitch(p,"Duplicate",author,
                    Genre.Shonen,3,-1,ReleaseCycle.OneShot,i*4+1));
                Verify(game,author.Id);
                Verify(Reload(game),author.Id);
                for (int w=1; w<=4; w++) game.Rivals.CloseWeek(4*i+w);
                Assert.True(t.completed);
                Assert.AreSame(editor,market.Staff(p).Single());
                Assert.True(game.ReleaseEditor(editor));
                Assert.False(game.ReleaseEditor(editor));
                Assert.AreSame(author,market.AvailableMangaka(3,Genre.Shonen,true).First());
                Assert.AreSame(editor,market.AvailableEditors(3,Genre.Shonen).First());
                Verify(game);
            }
            Assert.AreEqual(1,editor.previousEmployers.Count(id=>id==p.id));
            Verify(Reload(game));
        }

        [Test]
        public void FullStressBlocksOnlyPlayerAndDeclinedPitchReservesNobody()
        {
            var (game,p,_) = SingleMarket(8);
            var a = game.Mangaka.Values.First();
            a.stress=100;
            p.openingSalaryBudgetCents=0;
            Assert.IsNull(game.Rivals.TryStartPitch(p,"Spring",a,Genre.Shonen,3,-1,ReleaseCycle.Weekly,1));
            Verify(game);
            Assert.True(game.Publishing.Busy(a));
            p.openingSalaryBudgetCents=p.cashCents;
            Assert.NotNull(game.Rivals.TryStartPitch(p,"Spring",a,Genre.Shonen,3,-1,ReleaseCycle.Weekly,1));
            Verify(game,a.Id);
        }

        [Test]
        public void MovingCurrentMembersWhileEnumeratingDoesNotFollowTheirNewTeam()
        {
            var (game,p,candidates) = SingleMarket(9);
            int count=0;
            foreach (var artist in game.Market.AvailableMangaka(3,Genre.Shonen))
            {
                var t = game.Rivals.TryStartPitch(p,"Series",artist,Genre.Shonen,3,-1,ReleaseCycle.OneShot,1);
                Assert.AreEqual(candidates.OrderBy(e=>e.RosterOrder).ElementAt(count++).id,t.editorId);
            }
            Assert.AreEqual(9,count);
            Verify(game,game.Mangaka.Keys.ToArray());
            for (int w=1; w<=4; w++) game.Rivals.CloseWeek(w);
            foreach (var e in game.Market.Staff(p)) Assert.True(game.ReleaseEditor(e));
            Assert.IsEmpty(game.Market.Staff(p));
            Verify(game);
        }

        // Keep timings out of correctness runs. No wall-clock threshold on a developer machine.
        static void TimeLookup<T>(string label,int count,Func<int,T> find,T[] expected) where T : Person
        {
            for (int i=0; i<32; i++) Assert.AreSame(expected[i%expected.Length],find(i));
            var found = new T[count];
            var timer = System.Diagnostics.Stopwatch.StartNew();
            for (int i=0; i<count; i++) found[i] = find(i);
            timer.Stop();
            for (int i=0; i<count; i++)
                if (found[i]!=expected[i%expected.Length]) Assert.Fail("Lookup changed at "+i);
            Debug.Log(FormattableString.Invariant($"{label} | {count} checks | {timer.Elapsed.TotalMilliseconds/count:F7} ms per lookup"));
        }

        static T Find<T>(IEnumerable<T> people,Guid id) where T : Person
        {
            foreach (var person in people) if (person.Id==id) return person;
            return null;
        }

        [Test,Explicit("Run in an isolated Unity Editor"),Category("Performance")]
        public void MarketLookupTiming()
        {
            var game = WorldGenerator.Generate(new GameSettings {mode=RosterMode.CampaignStart,editors=1000,
                marketers=500,mangaka=3000,rivals=10,seed=19800101});
            game.ChooseOpeningEditor(game.Employees.Values.First(e=>e.openingCandidate));
            var market = game.Market;
            var allEditors = game.Employees.Values.Where(e=>e.role==Role.Editor).ToArray();
            var allArtists = game.Mangaka.Values.ToArray();
            var eIds = allEditors.Select(e=>e.Id).ToArray();
            var aIds = allArtists.Select(a=>a.Id).ToArray();
            TimeLookup("Editor GUID",100000,i=>game.Employees[eIds[i%eIds.Length]],allEditors);
            TimeLookup("Mangaka GUID",120000,i=>game.Mangaka[aIds[i%aIds.Length]],allArtists);

            var editors = market.AvailableEditors(1,Genre.Shonen).ToArray();
            var artists = market.AvailableMangaka(1,Genre.Shonen).ToArray();
            Guid eLast=editors.Last().Id, aLast=artists.Last().Id;
            TimeLookup("Editor tail "+editors.Length,2000,i=>Find(market.AvailableEditors(1,Genre.Shonen),eLast),
                new[]{editors.Last()});
            TimeLookup("Mangaka tail "+artists.Length,2000,i=>Find(market.AvailableMangaka(1,Genre.Shonen),aLast),
                new[]{artists.Last()});
            TimeLookup("All employees "+game.Employees.Count,1000,i=>Find(game.Employees.Values,Guid.Empty),new Employee[]{null});
            TimeLookup("All mangaka "+allArtists.Length,1000,i=>Find(game.Mangaka.Values,Guid.Empty),new Mangaka[]{null});

            foreach (var e in allEditors)
            {
                if (!string.IsNullOrEmpty(e.employer)) Assert.True(game.ReleaseEditor(e));
                market.ChangeSpecialty(e,1,Genre.Shonen);
            }
            foreach (var a in allArtists) market.ChangeSpecialty(a,1,Genre.Shonen);
            TimeLookup("Single group miss 1000 editors",1000,i=>Find(market.AvailableEditors(1,Genre.Shonen),Guid.Empty),
                new Employee[]{null});
            TimeLookup("Single group miss 3000 mangaka",1000,i=>Find(market.AvailableMangaka(1,Genre.Shonen),Guid.Empty),
                new Mangaka[]{null});
            Verify(game);
        }

        [Test]
        public void SkewedMarketFindsTheLastEligibleEditorAndReturnsAllArtists()
        {
            var (game,p,_) = SingleMarket(1000);
            var last = game.Market.AvailableEditors(3,Genre.Shonen).Last();
            last.expertise[1] = 100;
            var artist = game.Market.AvailableMangaka(3,Genre.Shonen).Last();
            var t = game.Rivals.TryStartPitch(p,"Final",artist,Genre.Shonen,3,-1,ReleaseCycle.OneShot,1);
            Assert.AreEqual(last.id,t.editorId);
            Verify(game,artist.Id);
            for (int w=1; w<=4; w++) game.Rivals.CloseWeek(w);
            Assert.True(game.ReleaseEditor(last));
            Verify(game);
        }
    }
}
