using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MyMangaPublisher.Gameplay.Tests
{
    public class RosterSearchTests
    {
        static GameState Preview() => WorldGenerator.Generate(new GameSettings { mode = RosterMode.WorldPreview });

        static int Field(RosterSearch search, string label) =>
            Enumerable.Range(0,search.Fields.Count).Single(i => search.Fields[i].Label == label);

        [Test]
        public void RecruitingFiltersApplyTogetherAndKeepSortWhenRemoved()
        {
            var game = Preview();
            var search = new RosterSearch();
            search.Reset(RosterPool.Employees, 1);
            search.Department = Role.Editor;
            search.FilterIndex = Field(search,"Scouting");
            search.Minimum = "10";
            Assert.True(search.AddFilter());
            search.FilterIndex = Field(search,"Ideation");
            search.Maximum = "30";
            Assert.True(search.AddFilter());
            Assert.False(search.HasBounds);
            Assert.AreEqual(3,search.Ranges.Count);
            search.SortIndex = Field(search,"Age");
            search.Run(game);
            var expected = game.Employees.Values.Where(e=>e.role==Role.Editor && e.tier==1 &&
                e.Rating(Skill.Scouting)>=10 && e.Rating(Skill.Ideation)<=30);
            Assert.IsNotEmpty(search.Results);
            CollectionAssert.AreEqual(expected.OrderByDescending(e=>e.age).ThenBy(e=>e.RosterOrder),
                search.Results.Select(row=>row.Party));
            search.RemoveFilter(2);
            search.Run(game);
            Assert.AreEqual(game.Employees.Values.Count(e=>e.role==Role.Editor && e.tier==1 &&
                e.Rating(Skill.Scouting)>=10),search.Results.Count);
            search.ClearFilters();
            search.Run(game);
            Assert.AreEqual(game.Employees.Values.Count(e=>e.role==Role.Editor),search.Results.Count);
            Assert.AreEqual("Age",search.Sort.Label);
        }

        [Test]
        public void RecruitingTierCanBeReplacedWithoutLosingOtherRangesOrHidingPublishers()
        {
            var game = Preview();
            var search = new RosterSearch();
            search.Reset(RosterPool.Mangaka, 2);
            search.Run(game);
            Assert.IsNotEmpty(search.Results);
            Assert.AreEqual(game.Mangaka.Values.Count(m=>m.tier==2),search.Results.Count);
            Assert.IsTrue(search.Results.All(row=>((Mangaka)row.Party).tier==2));
            search.FilterIndex = Field(search,"Story");
            search.Minimum = "5";
            Assert.True(search.AddFilter());
            search.FilterIndex = Field(search,"Tier");
            search.Minimum = "3";
            search.Maximum = "1";
            Assert.False(search.AddFilter());
            Assert.AreEqual(2,search.Ranges.Count);
            search.Minimum = "1";
            search.Run(game);
            Assert.IsTrue(search.Results.All(row=>((Mangaka)row.Party).tier==1));
            Assert.True(search.AddFilter());
            Assert.AreEqual(2,search.Ranges.Count);
            search.Run(game);
            Assert.AreEqual(game.Mangaka.Values.Count(m=>m.tier==1 && m.skills[(int)ProductionSkill.Story]>=5),
                search.Results.Count);
            search.Reset(RosterPool.Publishers, 2);
            search.Run(game);
            Assert.IsEmpty(search.Ranges);
            Assert.AreEqual(game.Publishers.Count,search.Results.Count);
            search.Reset(RosterPool.MyStaff, 2);
            Assert.IsEmpty(search.Ranges);
        }

        [Test]
        public void EmployeeRoleAndInclusiveBoundsAreIndependentOfSort()
        {
            var game = Preview();
            var search = new RosterSearch { Department = Role.Editor, Minimum = "0", Maximum = "10" };
            search.FilterIndex = Field(search,"Scouting");
            search.SortIndex = Field(search,"Ideation");
            var editors = game.Employees.Values.Where(e => e.role == Role.Editor && e.Rating(Skill.Scouting) <= 10);
            search.Run(game);
            Assert.AreEqual(5,search.Results.Count);
            CollectionAssert.AreEqual(editors.OrderByDescending(e=>e.Rating(Skill.Ideation)).ThenBy(e=>e.RosterOrder),
                search.Results.Select(x=>x.Party));
            search.HighestFirst = false;
            search.Run(game);
            CollectionAssert.AreEqual(editors.OrderBy(e=>e.Rating(Skill.Ideation)).ThenBy(e=>e.RosterOrder),
                search.Results.Select(x=>x.Party));
            search.Minimum = "11";
            search.Run(game);
            Assert.IsEmpty(search.Results);
            Assert.IsNotNull(search.Error);
            search.Reset(RosterPool.Employees);
            search.Query = "RESEARCHER";
            search.Run(game);
            Assert.AreEqual(50,search.Results.Count);
            Assert.IsNull(search.Error);
            Assert.Zero(search.LastMs);
        }

        [Test]
        public void MangakaAndPublisherFieldsUseTheirOwnRecords()
        {
            var game = Preview();
            var search = new RosterSearch();
            search.Reset(RosterPool.Mangaka);
            search.FilterIndex = Field(search,"Paneling");
            search.Maximum = "10";
            search.SortIndex = Field(search,"Worldbuilding");
            search.Run(game);
            var expected = game.Mangaka.Values.Where(m=>m.skills[(int)ProductionSkill.Paneling]<=10)
                .OrderByDescending(m=>m.skills[(int)ProductionSkill.Worldbuilding]).ThenBy(m=>m.RosterOrder);
            Assert.That(search.Results.Count,Is.InRange(1,game.Mangaka.Count-1));
            CollectionAssert.AreEqual(expected,search.Results.Select(x=>x.Party));
            search.Reset(RosterPool.Mangaka);
            search.SortIndex = Field(search,"Preferred prestige");
            search.Run(game);
            Assert.AreEqual(500,search.Results.Count);
            Assert.IsTrue(search.Results.All(row=>row.Value==((Mangaka)row.Party).PreferredPrestige));
            search.Reset(RosterPool.Publishers);
            search.SortIndex = Field(search,"Fans");
            search.Run(game);
            CollectionAssert.AreEqual(game.Publishers.Values.OrderByDescending(p=>p.fans).ThenBy(p=>p.RosterOrder),
                search.Results.Select(x=>x.Party));
        }

        [Test]
        public void EverySortPreservesRosterOrderForTiesAndSupportsLargeAndFractionalValues()
        {
            var game = Preview();
            var first = game.Publishers.Values.First();
            first.prestige = .25f;
            first.fans = 200000;
            var search = new RosterSearch();
            foreach (RosterPool pool in Enum.GetValues(typeof(RosterPool)))
            {
                search.Reset(pool);
                search.Run(game);
                var roster = search.Results.Select(row=>row.Party).ToArray();
                for (int i=0; i<search.Fields.Count; i++)
                {
                    search.SortIndex = i;
                    foreach (bool high in new[] {true,false})
                    {
                        search.HighestFirst = high;
                        search.Run(game);
                        var ordered = high ? roster.OrderByDescending(search.Sort.Read) : roster.OrderBy(search.Sort.Read);
                        CollectionAssert.AreEqual(ordered.ThenBy(p=>p.RosterOrder),search.Results.Select(row=>row.Party),
                            $"{pool} / {search.Sort.Label} high first = {high}");
                    }
                }
            }
        }

        [Test]
        public void PublisherRangeSupportsDecimalPrestigeAndRejectsInvalidText()
        {
            var game = Preview();
            var publisher = game.Publishers.Values.First();
            publisher.prestige = 208.25f;
            var search = new RosterSearch();
            search.Reset(RosterPool.Publishers);
            search.FilterIndex = Field(search,"Prestige points");
            search.Minimum = search.Maximum = "208.25";
            search.Run(game);
            Assert.AreSame(publisher,search.Results.Single().Party);
            foreach (var invalid in new[] {"abc","-1","1.2.3","Infinity","NaN"})
            {
                search.Minimum = invalid;
                search.Run(game);
                Assert.IsEmpty(search.Results);
                Assert.IsNotNull(search.Error);
            }
        }

        [Test]
        public void WarnOnEverySearchStrictlyAboveLimit()
        {
            var search = new RosterSearch { Maximum="10", Department=Role.Editor };
            search.SortIndex = Field(search,"Ideation");
            var warnings = new List<string>();
            search.WarnIfSlow(.999999,warnings.Add);
            search.WarnIfSlow(1.0,warnings.Add);
            Assert.IsEmpty(warnings);
            search.WarnIfSlow(1.000001,warnings.Add);
            search.WarnIfSlow(1.2,warnings.Add);
            Assert.AreEqual(2,warnings.Count);
            StringAssert.Contains("1 ms",warnings[0]);
            StringAssert.Contains("Scouting",warnings[0]);
            StringAssert.Contains("Ideation descending",warnings[0]);
            StringAssert.Contains("Employees",warnings[0]);
            LogAssert.Expect(LogType.Warning,warnings[0]);
            search.WarnIfSlow(1.000001,message => Debug.LogWarning(message));
        }

        // Run explicitly on the reference machine. A single spike fails the maximum check.
        [Test, Explicit("Time individual searches in an isolated Unity run"), Category("Performance")]
        public void SearchMaximum()
        {
            var game = Preview();
            var cases = new List<RosterSearch>();
            foreach (RosterPool pool in Enum.GetValues(typeof(RosterPool)))
            {
                var fields = new RosterSearch();
                fields.Reset(pool);
                for (int i=-1; i<fields.Fields.Count; i++)
                    foreach (bool high in new[]{true,false})
                    {
                        if (i<0 && !high) continue;
                        var test = new RosterSearch();
                        test.Reset(pool);
                        test.SortIndex = i;
                        test.HighestFirst = high;
                        cases.Add(test);
                    }
            }
            var employees = new RosterSearch { Minimum="0", Maximum="10", Department=Role.Editor };
            employees.SortIndex = Field(employees,"Ideation");
            cases.Add(employees);
            var artists = new RosterSearch();
            artists.Reset(RosterPool.Mangaka);
            artists.Maximum = "10";
            artists.FilterIndex = Field(artists,"Paneling");
            artists.SortIndex = Field(artists,"Worldbuilding");
            cases.Add(artists);
            cases.Add(new RosterSearch { Query = "researcher" });
            var names = new RosterSearch();
            names.Reset(RosterPool.Mangaka);
            names.Query = "ta";
            names.SortIndex = Field(names,"Story");
            cases.Add(names);
            foreach (var test in cases)
                for (int i=0; i<100; i++) test.Run(game);
            var violations = new List<string>();
            Action<string> report = violations.Add;
            const int repetitions = 100;
            var times = new double[repetitions*cases.Count];
            int sample = 0;
            for (int i=0; i<repetitions; i++)
                foreach (var test in cases)
                {
                    test.Run(game,report);
                    times[sample++] = test.LastMs;
                }
            foreach (var message in violations) Debug.LogWarning(message);
            Array.Sort(times);
            double peak = times[times.Length-1];
            Debug.Log($"Directory timing: {times.Length} queries, median {times[times.Length/2]:F6} ms, " +
                $"p99 {times[times.Length*99/100-1]:F6} ms, peak {peak:F6} ms, {violations.Count} above limit.");
            Assert.LessOrEqual(peak,RosterSearch.LimitMs);
        }
    }
}
