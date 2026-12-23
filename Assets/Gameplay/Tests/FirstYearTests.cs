using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using MyMangaPublisher.Contracts;

namespace MyMangaPublisher.Gameplay.Tests
{
    public class FirstYearTests
    {
        static GameState Start(int count=10,bool tutorial=true)
        {
            var s=new GameSettings {mode=tutorial ? RosterMode.TutorialDemo : RosterMode.CampaignStart};
            s.SetWorldSize(count);
            var game=WorldGenerator.Generate(s);
            Assert.AreEqual(3,game.Employees.Values.Count(e=>e.openingCandidate && string.IsNullOrEmpty(e.employer)));
            game.ChooseOpeningEditor(game.Employees.Values.First(e=>e.openingCandidate));
            game.Publishing.EventPercent=0;
            return game;
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void StarterEditorBringsOneReadyPitchBeforeTimeAdvances(int choice)
        {
            var s=new GameSettings {mode=RosterMode.TutorialDemo,seed=600+choice};
            s.SetWorldSize(10);
            var g=WorldGenerator.Generate(s);
            Assert.Zero(g.Year.UnreadPitches);
            var editor=g.Employees.Values.Where(e=>e.openingCandidate).ElementAt(choice);
            g.ChooseOpeningEditor(editor);
            Assert.Throws<ArgumentException>(()=>g.ChooseOpeningEditor(editor));
            var o=g.Year.Data.inbox.Single(p=>p.PlayerBid!=null);
            Assert.AreEqual(0,g.Year.Week);
            Assert.AreEqual(1,g.Year.UnreadPitches);
            Assert.AreEqual(editor.id,o.PlayerBid.editor);
            Assert.AreEqual(1,g.Year.Reserved(editor));
            Assert.AreEqual(g.Settings.mainGenre,o.genre);
            Assert.True(g.Year.Known(o.topic) && g.Year.Known(o.second));
            Assert.AreEqual(ContractKind.OneShot,o.PlayerBid.kind);
            Assert.IsEmpty(g.Publishing.Catalog);
            g=Reload(g);
            var pitch=g.Year.Data.inbox.Single(p=>p.PlayerBid!=null);
            Assert.AreEqual(o.id,pitch.id);
            g.Year.AcceptPitch(pitch);
            var b=pitch.PlayerBid;
            Assert.True(g.Year.Submit(pitch,b.ask*2,b.request));
            Assert.AreEqual(1,g.Publishing.Catalog.Single().startWeek);
        }

        [Test]
        public void DecliningTheStarterLeavesRegularMonthlyScoutingIntact()
        {
            var g=Start();
            var first=g.Year.Data.inbox.Single(o=>o.PlayerBid!=null);
            var editor=g.Year.Staff(first.PlayerBid.editor);
            g.Year.ReadInbox();
            g.Year.Decline(first);
            Assert.Zero(g.Year.Reserved(editor));
            for (int i=1;i<4;i++) g.Year.CloseWeek(i);
            Assert.Zero(g.Year.UnreadPitches);
            g.Year.CloseWeek(4);
            Assert.AreEqual(1,g.Year.UnreadPitches);
            Assert.AreNotEqual(first.id,g.Year.Data.inbox.Single(o=>o.PlayerBid!=null).id);
        }

        [Test]
        public void InboxCountsUnopenedPlayerMailAcrossWeeksAndReloads()
        {
            var g=Start();
            for(int week=1;week<=4;week++) g.Year.CloseWeek(week);
            Assert.AreEqual(1,g.Year.UnreadPitches);
            g=Reload(g);
            Assert.AreEqual(1,g.Year.UnreadPitches);
            g.Year.CloseWeek(5);
            Assert.AreEqual(1,g.Year.UnreadPitches,"An old pitch is not a new delivery.");
            for (int month=2;month<=3;month++)
            {
                // Remove the previous opportunity without visiting the inbox, freeing its slot.
                g.Year.Decline(g.Year.Data.inbox.Single(o=>o.PlayerBid!=null));
                Assert.AreEqual(month-1,g.Year.UnreadPitches);
                while (g.Year.Week<month*4) g.Year.CloseWeek(g.Year.Week+1);
                Assert.AreEqual(month,g.Year.UnreadPitches);
            }
            g.Year.ReadInbox();
            Assert.AreEqual(0,g.Year.UnreadPitches);
            var restored=Reload(g);
            Assert.AreEqual(0,restored.Year.UnreadPitches);
            Assert.True(restored.Year.Data.inbox.Any(o=>o.PlayerBid!=null),"Reading must preserve actionable pitches.");
        }

        static GameState Reload(GameState game) =>
            GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(game.Capture())));
        static void Through(GameState g,int end,bool signImmediately=false)
        {
            while (g.Year.Week<end && !g.Year.Data.bankrupt)
            {
                while (g.Publishing.Pending!=null)
                {
                    var t=g.Publishing.Pending;
                    var k=t.choices[0].kind;
                    g.Publishing.Choose(t,k,StoryRules.Range(k,t.cycle).min);
                }
                foreach (var pitch in g.Year.Data.inbox.Where(p=>p.PlayerBid!=null && !p.contest).ToArray())
                {
                    // Month-end scenarios wait until the first report before signing.
                    if (!signImmediately && g.Year.Week<4) continue;
                    if (pitch.signed || pitch.invite && !g.Year.Data.chapterDeals) continue;
                    g.Year.AcceptPitch(pitch);
                    if (!g.Year.OpportunitiesById.ContainsKey(pitch.id)) continue;
                    var b=pitch.PlayerBid;
                    Assert.True(g.Year.Submit(pitch,b.ask*2,b.request));
                }
                g.Year.CloseWeek(g.Year.Week+1);
            }
        }

        [TestCase(10,true)]
        [TestCase(11,false)]
        [TestCase(200,true)]
        [TestCase(200,false)]
        public void ScaleAndFullYear(int count,bool tutorial)
        {
            var g=Start(count,tutorial);
            var companies=g.Publishers.Values.Where(p=>!p.IsPlayer).ToArray();
            Assert.AreEqual(count,companies.Select(p=>p.name).Distinct().Count());
            if (tutorial) Assert.AreEqual(5,companies.Where(p=>p.rivalFocus!=Genre.Shonen).Select(p=>p.rivalFocus).Distinct().Count());
            Assert.AreEqual(100,g.Employees.Values.Count(e=>e.role==Role.Researcher));
            Assert.AreEqual(count*5,g.Employees.Values.Count(e=>e.role==Role.Editor));
            Assert.AreEqual((count*5+1)/2,g.Employees.Values.Count(e=>e.role==Role.Marketer));
            Assert.AreEqual(count*15,g.Mangaka.Count);
            int initial=g.Rivals.Catalog.Count;
            foreach (var p in companies)
            {
                int slots=g.Market.Staff(p).Sum(e=>e.Slots);
                Assert.LessOrEqual(g.Year.Ledger(p).openingCount,(slots*(3+p.tier)+5)/10);
            }
            Through(g,48,signImmediately:true);
            Assert.AreEqual(48,g.Year.Week);
            Assert.AreEqual(12,g.Year.Data.reports.Count);
            Assert.AreEqual(100,g.Employees.Values.Count(e=>e.role==Role.Researcher));
            Assert.Greater(g.Rivals.Catalog.Count,0);
            Assert.AreEqual(g.Year.Data.reports.Sum(x=>x.sales),g.Publishing.Catalog.Sum(t=>t.ledger.revenue));
            Assert.AreEqual(g.Year.Data.reports.Sum(x=>x.copies),g.Publishing.Catalog.Sum(t=>t.ledger.copies));
            foreach (var b in g.Year.Data.books) Assert.AreEqual(b.followers.Sum(),g.Year.Owner(b.publisher).fans);
            foreach (var t in g.Publishing.Catalog.Concat(g.Rivals.Catalog))
            {
                var l=t.ledger;
                Assert.AreEqual(l.seriesFans,l.fans.Sum());
                Assert.AreEqual(l.lastCopies*(l.direct ? 100L : 50L),l.lastRevenue);
                for (int i=0;i<8;i++) Assert.True(l.both[i]>=0 && l.both[i]<=l.fans[i]);
            }
            var restored=Reload(g);
            Assert.AreEqual(g.Player.cashCents,restored.Player.cashCents);
            TestContext.WriteLine($"Rivals {count}, tutorial {tutorial}, opening titles {initial}, player {g.Publishing.Releases}, rival releases {g.Rivals.Catalog.Sum(t=>t.scores.Count)}, reports {g.Year.Data.reports.Count}");
        }

        [TestCase(Role.Editor)]
        [TestCase(Role.Marketer)]
        [TestCase(Role.Researcher)]
        public void MyStaffOnlyShowsCurrentEmployeesAndIncludesTheFirstEditor(Role role)
        {
            var game = Start();
            var opening = game.Employees.Values.Single(e=>e.employer==game.Player.id);
            var search = new RosterSearch { Query="stale", Department=Role.Researcher };
            search.Reset(RosterPool.MyStaff);
            search.Run(game);
            Assert.AreSame(opening,search.Results.Single().Party);

            var job = game.Year.Post(role,10,1,1);
            Through(game,2);
            var recruit = game.Year.Staff(job.results.First());
            Assert.True(game.Year.Hire(job,recruit));
            Assert.AreEqual(recruit.WeeklyBenchmarkCents(game.Settings),recruit.salaryCents);
            Assert.AreEqual(opening.salaryCents+recruit.salaryCents,game.Year.WeeklyWages);
            search.Run(game);
            CollectionAssert.AreEquivalent(new[]{opening,recruit}, search.Results.Select(r=>r.Party));
            search.Department = role;
            search.Query = recruit.name;
            search.Run(game);
            Assert.AreSame(recruit,search.Results.Single().Party);
            Assert.True(game.Year.Dismiss(recruit));
            Assert.Zero(recruit.salaryCents);
            Assert.AreEqual(opening.salaryCents,game.Year.WeeklyWages);
            search.Reset(RosterPool.MyStaff);
            search.Run(game);
            Assert.AreSame(opening,search.Results.Single().Party);
            search.Reset(RosterPool.Employees);
            search.Run(game);
            Assert.AreEqual(game.Employees.Count,search.Results.Count);
        }

        [Test]
        public void PreSkillsSaveKeepsLaterDepartmentsXpAndPay()
        {
            var data=Start().Capture();
            data.version=4;
            var old=data.employees.First(x=>x.openingCandidate==false && x.role==Role.Editor &&
                x.employer==data.publishers.Single(p=>p.IsPlayer).id);
            old.skills=Enumerable.Range(20,12).ToArray();
            old.xp=Enumerable.Range(1,12).Select(x=>x+.25f).ToArray();
            old.overallXp=3.5f;
            old.salaryCents=19271;
            old.traits=new[] { "Ambitious", "Smooth Talker" };
            var restored=GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(data)));
            var e=Reload(restored).Employees[old.Id];
            CollectionAssert.AreEqual(new[] {20,21,22,23,24,25,27,28,29,30,31},e.skills);
            CollectionAssert.AreEqual(new[] {1.25f,2.25f,3.25f,4.25f,5.25f,6.25f,8.25f,9.25f,10.25f,11.25f,12.25f},e.xp);
            CollectionAssert.AreEqual(new[] { "Ambitious" },e.traits);
            Assert.AreEqual(19271,e.salaryCents);
            Assert.AreEqual(3.5f,e.overallXp);
            Assert.AreEqual(27,e.Rating(Skill.Management));
            Assert.AreEqual(31,e.Rating(Skill.Research));
            Assert.AreEqual(12,old.skills.Length);
        }

        [TestCase(166100,167000)]
        [TestCase(166775,167000)]
        [TestCase(167000,167000)]
        [TestCase(167001,168000)]
        public void DraftRequestsRoundUpToTenDollarsWithoutChangingCounteroffers(long original,long expected)
        {
            var g=Start();
            var bid=g.Year.Data.inbox.Single(o=>o.PlayerBid!=null).PlayerBid;
            bid.ask=bid.price=original;
            var draft=Reload(g).Year.Data.inbox.Single(o=>o.PlayerBid!=null).PlayerBid;
            Assert.AreEqual(expected,draft.ask);
            Assert.AreEqual(expected,draft.price);
            bid.attempts=1;
            bid.price=166701;
            var counter=Reload(g).Year.Data.inbox.Single(o=>o.PlayerBid!=null).PlayerBid;
            Assert.AreEqual(expected,counter.ask);
            Assert.AreEqual(166701,counter.price);
        }

        [Test]
        public void WeeklySalaryRequestRoundsUpAndAnExactWeeklyOfferIsPaid()
        {
            var g=Start();
            var year=g.Year;
            var pitch=year.Data.inbox.Single(o=>o.PlayerBid!=null);
            year.AcceptPitch(pitch);
            year.Data.salary=true;
            Assert.True(year.SetTerms(pitch,ContractKind.Salary,ReleaseCycle.Weekly));
            var bid=pitch.PlayerBid;
            Assert.AreEqual(0,bid.ask%(1000L*bid.request));
            long weekly=bid.ask/bid.request*2+123;
            Assert.True(year.Submit(pitch,weekly*bid.request,bid.request));
            var deal=year.Data.deals.Single(d=>d.publisher==g.Player.id);
            Assert.AreEqual(weekly,deal.Forecast(1));
        }

        [Test]
        public void StudioQuoteStartsAtExactPriceAndTermWithNoStaffAward()
        {
            var g=Start();
            Through(g,4);
            var pitch=g.Year.Data.inbox.Single(o=>o.PlayerBid!=null);
            var editor=g.Year.Staff(pitch.presenter);
            var before=editor.xp.ToArray();
            g.Year.AcceptPitch(pitch);
            var bid=pitch.PlayerBid;
            Assert.AreEqual(bid.ask,bid.price);
            Assert.AreEqual(bid.request,bid.length);
            var artist=g.Year.Author(pitch.artist);
            double annual=artist.skills.Average()*100000d*(double)g.PlayerRules.Cost;
            long raw=(long)Math.Round(annual/48*ChapterProduction.Weeks(bid.cycle)*2,MidpointRounding.AwayFromZero);
            Assert.AreEqual((long)Math.Ceiling(raw/1000m)*1000,bid.ask);
            // A low offer that leaves room to counter even if One-Shot is the alternate.
            Assert.True(g.Year.Submit(pitch,bid.ask/4,bid.request));
            Assert.That(bid.score,Is.GreaterThan(-100).And.LessThan(0));
            Assert.True(g.Year.Submit(pitch,bid.ask*2,bid.request));
            CollectionAssert.AreEqual(before,editor.xp);
        }

        [Test]
        public void LeaveKeepsTheEditorAndPausesAllFourPaidWeeks()
        {
            var g=Start();
            var job=g.Year.Post(Role.Editor,10,1,1);
            Through(g,5);
            var t=g.Publishing.Active.Single();
            var editor=g.Publishing.Editor(t);
            var other=g.Year.Staff(job.results.First(id=>string.IsNullOrEmpty(g.Year.Staff(id).employer)));
            Assert.True(g.Year.Hire(job,other));
            g.Year.Data.checkStations=true;
            editor.station="desk";
            editor.stress=99;
            g.Year.CloseWeek(6);
            Assert.True(editor.paidLeave);
            Assert.AreEqual(4,editor.LeaveWeeks);
            Assert.AreEqual(2,t.workWeeks);
            var points=t.progress;
            float xp=editor.overallXp;
            long wages=g.Year.WeeklyWages;
            g.Publishing.Assign(t,other);
            Assert.False(g.Year.Dismiss(editor));
            for (int i=1;i<=4;i++)
            {
                if (i==3) g=Reload(g);
                var y=g.Year;
                t=g.Publishing.Active.Single();
                editor=y.Staff(editor.id);
                Assert.False(y.CanWork(editor));
                Assert.Zero(y.PitchChance(editor));
                long before=y.Player.current.wages;
                y.CloseWeek(6+i);
                var period=i==2 ? y.Player.last : y.Player.current;
                Assert.AreEqual(wages,period.wages-before);
                Assert.AreEqual(100-i*20,editor.stress);
                Assert.AreEqual(i<4,editor.paidLeave);
                Assert.AreEqual("desk",editor.station);
                Assert.AreSame(editor,g.Publishing.Editor(t));
                Assert.AreEqual(xp,editor.overallXp);
                Assert.AreEqual(points,t.progress);
                Assert.Zero(t.ticksUsed);
                Assert.AreEqual(2,t.workWeeks);
                Assert.AreEqual(2,y.Data.deals.Single(d=>d.publisher==g.Player.id).paid);
            }
            Assert.True(g.Year.CanWork(editor));
            g.Year.CloseWeek(11);
            g.Year.CloseWeek(12);
            Assert.AreEqual(1,t.ledger.lastLate);
            Assert.AreEqual(12,t.lastReleaseWeek);
            Assert.AreEqual(1,t.lastCalculation.Value.QualityFactor);
            Assert.AreEqual(ChapterProduction.Score(t.lastCalculation.Value.Raw,t.cycle).Quality,t.scores[0]);
        }

        [Test]
        public void LeavePausesResearchAndXpUntilReturn()
        {
            var g=Start();
            var y=g.Year;
            var job=y.Post(Role.Researcher,10,1,1);
            Through(g,2);
            var worker=y.Staff(job.results[0]);
            Assert.True(y.Hire(job,worker));
            worker.stress=100;
            worker.skills[(int)Skill.Research]=30;
            y.CloseWeek(3);
            Assert.True(y.Research("Analysis "+ArcKind.Tournament));
            double before=y.Data.researchLeft;
            var xp=worker.overallXp;
            for (int i=4;i<=7;i++) y.CloseWeek(i);
            Assert.AreEqual(before,y.Data.researchLeft);
            Assert.AreEqual(xp,worker.overallXp);
            y.CloseWeek(8);
            Assert.Less(y.Data.researchLeft,before);
            Assert.Greater(worker.overallXp,xp);
        }

        [TestCase(69.99f,0)]
        [TestCase(70,15)]
        [TestCase(79.9f,15)]
        [TestCase(80,30)]
        [TestCase(89.99f,30)]
        [TestCase(90,50)]
        [TestCase(100,100)]
        public void LeaveRequestBands(float stress,int chance) => Assert.AreEqual(chance,FirstYear.BreakChance(stress));

        static GameState BeforeBreakCheck(float stress)
        {
            var g=Start();
            Through(g,4);
            var y=g.Year;
            y.Data.chapterDeals=true;
            var o=y.Data.inbox.Single(x=>x.PlayerBid!=null);
            y.AcceptPitch(o);
            Assert.True(y.SetTerms(o,ContractKind.PerChapter,ReleaseCycle.Weekly));
            var b=o.PlayerBid;
            Assert.True(y.Submit(o,b.ask*2,b.request));
            Through(g,7);
            var t=g.Publishing.Active.Single();
            if (t.NeedsArc)
            {
                var k=t.choices[0].kind;
                g.Publishing.Choose(t,k,StoryRules.Range(k,t.cycle).min);
            }
            g.Publishing.AdvanceTick(8,12);
            g.Publishing.Artist(t).stress=stress;
            // Pin the first month-end draw inside the lowest non-zero probability band.
            var snapshot=g.Capture();
            snapshot.year.random=Enumerable.Range(1,1000).First(seed=>new GameRandom(seed).Next(100)<15);
            return GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(JsonUtility.ToJson(snapshot)));
        }

        [Test]
        public void LeaveApprovalSurvivesSaveAndOnlyDeductsOnce()
        {
            var g=BeforeBreakCheck(86.5f);
            g.Year.CloseWeek(8);
            Assert.NotNull(g.Year.PendingBreak);
            g=Reload(g);
            var y=g.Year;
            var t=y.PendingBreak;
            Assert.NotNull(t);
            Assert.Throws<InvalidOperationException>(()=>y.CloseWeek(9));
            var a=g.Publishing.Artist(t);
            a.traits=Array.Empty<string>();
            float rel=g.Relations.Score(a,g.Player);
            var l=t.ledger;
            l.fans=new[]{503,497,0,0,0,0,0,0};
            l.seriesFans=1000;
            l.both=new[]{125,400,0,0,0,0,0,0};
            int follows=g.Player.fans;
            long delta=y.Player.last.seriesChange;
            Assert.True(y.DecideBreak(t,true));
            Assert.False(y.DecideBreak(t,true));
            Assert.AreEqual(rel+5,g.Relations.Score(a,g.Player),.001f);
            Assert.AreEqual(980,l.seriesFans);
            Assert.AreEqual(980,l.fans.Sum());
            Assert.AreEqual(follows,g.Player.fans);
            Assert.AreEqual(delta-20,y.Data.reports[^1].seriesChange);
            g=Reload(g);
            Assert.Null(g.Year.PendingBreak);
            t=g.Publishing.Active.Single();
            int chapters=t.scores.Count;
            Through(g,9);
            Assert.AreEqual(76.5,g.Publishing.Artist(t).stress,.001);
            Assert.AreEqual(chapters,t.scores.Count);
            Assert.False(t.approvedBreak);
            Through(g,10);
            Assert.AreEqual(chapters+1,t.scores.Count);
            Assert.AreEqual(1,t.ledger.lastLate);
        }

        [TestCase(90,false)]
        [TestCase(95,true)]
        public void LeaveRefusalIncreasesRiskAndCanTriggerBurnout(float stress,bool burnout)
        {
            var g=BeforeBreakCheck(stress);
            var y=g.Year;
            y.CloseWeek(8);
            var t=y.PendingBreak;
            Assert.NotNull(t);
            var a=g.Publishing.Artist(t);
            float before=g.Relations.Score(a,g.Player);
            Assert.True(y.DecideBreak(t,false));
            Assert.AreEqual(before-10,g.Relations.Score(a,g.Player),.001f);
            Assert.AreEqual(stress+5,a.stress);
            Assert.AreEqual(burnout,t.burnout);
            Assert.AreEqual(12,Reload(g).Publishing.Active.Single().illnessRiskThrough);
            var rolls=Enumerable.Range(0,150).Select(PublishingDesk.IncreasedRiskBucket).ToArray();
            CollectionAssert.AreEqual(new[]{20,60,28,12,15,15},
                new[]{0,20,35,42,45,60}.Select((lo,i)=>rolls.Count(r=>r>=lo && r<new[]{20,35,42,45,60,75}[i])));
        }

        [Test]
        public void LeaveDoesNotRequestAnotherBreakWhileEditorIsOut()
        {
            var g=BeforeBreakCheck(93);
            var t=g.Publishing.Active.Single();
            var e=g.Publishing.Editor(t);
            e.stress=100;
            g.Year.CloseWeek(8);
            Assert.True(e.paidLeave);
            Assert.Null(g.Year.PendingBreak);
            int count=t.scores.Count;
            Through(g,12);
            Assert.Null(g.Year.PendingBreak);
            Assert.AreEqual(count,t.scores.Count);
            Through(g,13);
            Assert.AreEqual(4,t.ledger.lastLate);
            Assert.AreEqual(count+1,t.scores.Count);
        }

        [Test]
        public void LeaveReportsPreserveClosingBalancesAndRankTitlesByCombinedCopies()
        {
            var g=BeforeBreakCheck(10);
            g.Year.CloseWeek(8);
            var t=g.Publishing.Active.Single();
            var p=g.Year.Player.last;
            Assert.AreEqual(g.Player.cashCents,p.cash);
            Assert.AreEqual(g.Year.Data.loans.Sum(l=>l.principal),p.debt);
            Assert.AreEqual(t.ledger.copies,p.byTitle.Single().copies);
            Assert.AreEqual(t.ledger.seriesFans,p.seriesChange);
            Assert.AreEqual(g.Player.fans,p.publisherChange);
            Assert.AreEqual(g.Year.Data.books.Sum(b=>b.weekly.Skip(4).Take(4).Sum()),p.marketCopies);
            Assert.AreEqual(g.Year.Data.reports[0].cash,p.startCash);
            Assert.AreEqual(p.cash-p.startCash,p.CashChange);
            Assert.AreEqual(p.sales,p.byTitle.Single().revenue);
            Assert.AreEqual(t.scores.Max(),p.chapterQuality);
            Assert.AreEqual(t.id,p.chapterTitle);
            var y=Reload(g).Year;
            var report=y.YearReport(0);
            Assert.AreEqual(y.Data.reports.Sum(m=>m.Profit),report.Profit);
            Assert.AreEqual(p.debt,report.debt);
            Assert.AreEqual(p.cash,report.cash);
            Assert.AreEqual(p.copies,report.byTitle.Single().copies);
        }

        [Test]
        public void LeaveReportAnnualTotalsUseDecemberBalancesAndEveryMonthsTitles()
        {
            // Fixed ledger rows only. No full-year playthrough.
            var y=Start().Year;
            for (int i=1;i<=12;i++)
                y.Data.reports.Add(new Period {startCash=1000*(i-1)+250, week=4*i, sales=300, wages=50, installments=20, rent=10,
                    debt=2400-100*i, cash=1000*i, fans=25*i, publisherChange=25, seriesChange=-2,
                    byTitle=new() { new TitleSales {title="weekly",copies=10,revenue=i*100}, new TitleSales {title="single"+i,copies=100} }});
            var annual=y.YearReport(0);
            Assert.AreEqual(48,annual.week);
            Assert.AreEqual(2640,annual.Profit);
            Assert.AreEqual(1200,annual.debt);
            Assert.AreEqual(12000,annual.cash);
            Assert.AreEqual(300,annual.publisherChange);
            Assert.AreEqual(-24,annual.seriesChange);
            Assert.AreEqual("weekly",annual.byTitle[0].title);
            Assert.AreEqual(250,annual.startCash);
            Assert.AreEqual(11750,annual.CashChange);
            Assert.AreEqual(7800,annual.byTitle[0].revenue);
            Assert.AreEqual(120,annual.byTitle[0].copies);
        }

        [Test]
        public void LeaveRecapCapturesCashOutsideProfitAndAllInboxRows()
        {
            var g=Start();
            var y=g.Year;
            long opening=g.Player.cashCents;
            Assert.True(y.Borrow(1000000));
            y.BuildingCost(12345,0);
            for (int i=0;i<10;i++) y.Post(Role.Editor,1,1,1);
            Through(g,4);
            var p=Reload(g).Year.Player.last;
            Assert.AreEqual(opening,p.startCash);
            Assert.AreEqual(g.Player.cashCents-opening,p.CashChange);
            Assert.AreEqual(p.Profit-p.other-p.payments+1000000,p.CashChange);
            Assert.GreaterOrEqual(p.notes.Count,10);
        }

        [Test]
        public void LeaveRecapSumsActualPricesAndPreservesCompletedArc()
        {
            var g=BeforeBreakCheck(5);
            var t=g.Publishing.Active.Single();
            long firstThree=t.ledger.revenue;
            t.ledger.direct=true;
            t.Arc.length=t.ChaptersInArc+1;
            g.Year.CloseWeek(8);
            var report=Reload(g).Year.YearReport(0);
            Assert.AreEqual(firstThree+t.ledger.lastCopies*100L,report.byTitle.Single().revenue);
            Assert.AreEqual(t.id,report.arcTitle);
            Assert.AreEqual(t.arcs[0].qualitySum/(double)t.arcs[0].length,report.arcQuality,.01);
            Assert.AreEqual(1,report.arcNumber);
        }

        [Test]
        public void WeeklyMoodFollowsTheTargetAndEssentialLossOverridesEverything()
        {
            var g=Start();
            var e=g.Employees.Values.Single(x=>x.employer==g.Player.id);
            g.Year.Data.checkStations=true;
            e.station="desk";
            e.traits=Array.Empty<string>();
            e.workplace=new Workplace(true,40,2,false,false);
            Assert.Zero(e.mood);
            Assert.AreEqual(.75f,e.Productivity);
            g.Year.CloseWeek(1);
            Assert.AreEqual(24,e.targetMood);
            Assert.AreEqual(5,e.mood);
            Assert.AreEqual(1,e.stress);
            g.Year.CloseWeek(1);
            Assert.AreEqual(5,e.mood);
            e.mood=75.25f;
            e.workplace=new Workplace(true,100,3,true,true);
            g.Year.CloseWeek(2);
            Assert.AreEqual(80.25f,e.mood);
            Assert.AreEqual(100,e.targetMood);
            Assert.Zero(e.stress);
            e.workplace=new Workplace(false,100,3,true,true);
            g.Year.CloseWeek(3);
            Assert.Zero(e.mood);
            Assert.Zero(e.targetMood);
            Assert.AreEqual(1,e.stress);
            Assert.True(g.Year.CanWork(e));
            e.workplace=new Workplace(true,100,0,true,true);
            g.Year.CloseWeek(4);
            Assert.AreEqual(5,e.mood);
        }

        [TestCase(1)]
        [TestCase(12)]
        public void ResearchSharesOnlyTheLastSixPoints(int advance)
        {
            var g=Start();
            var year=g.Year;
            var job=year.Post(Role.Researcher,10,1,1);
            Through(g,2);
            var people=job.results.Take(2).Select(year.Staff).ToArray();
            Assert.AreEqual(2,people.Length);
            foreach (var e in people)
            {
                Assert.True(year.Hire(job,e));
                e.traits=Array.Empty<string>();
                e.workplace=new Workplace(true,50,0,true,true);
                e.mood=50;
            }
            people[0].traits=new[]{"Ambitious"};
            people[0].skills[(int)Skill.Research]=96;
            people[1].skills[(int)Skill.Research]=48;
            Assert.True(year.Research("Analysis Tournament"));
            year.Data.researchLeft=6;
            g.Publishing.AdvanceTick(3,advance);
            Assert.AreEqual(.48f,people[0].xp[(int)Skill.Research],1e-6);
            Assert.AreEqual(.2f,people[1].xp[(int)Skill.Research],1e-6);
            Assert.AreEqual(.048f,people[0].overallXp,1e-6);
            Assert.AreEqual(1,year.Analysis(ArcKind.Tournament));
            Assert.Zero(year.Data.researchLeft);
        }

        [Test]
        public void AgreedWeeklyWagesMatchForecastAndAllFourInstallments()
        {
            var game=Start();
            var editor=game.Employees.Values.Single(e=>e.employer==game.Player.id);
            long pay=editor.WeeklyBenchmarkCents(game.Settings);
            Assert.AreEqual(20387,pay);
            Assert.AreEqual(pay,editor.salaryCents);
            var year=game.Year;
            long start=game.Player.cashCents;
            long rent=year.WeeklyRent(game.Player);
            for (int week=1;week<=4;week++)
            {
                Assert.AreEqual(pay,year.WeeklyWages);
                year.CloseWeek(week);
                var report=week==4 ? year.Player.last : year.Player.current;
                Assert.AreEqual(pay*week,report.wages);
                if (week<4) Assert.AreEqual(start-(rent+pay)*week,game.Player.cashCents);
            }
        }

        [Test]
        public void WeeklyRaiseChangesPayrollOnlyOnApprovalAndSurvivesReload()
        {
            var game=Start();
            var e=game.Employees.Values.Single(x=>x.employer==game.Player.id);
            long original=e.salaryCents;
            e.level++;
            long offer=e.WeeklyBenchmarkCents(game.Settings);
            Assert.Greater(offer,original);
            game.Year.CloseWeek(1);
            Assert.AreEqual(original,game.Year.Player.current.wages);
            Assert.AreEqual(offer,e.raiseRequest);
            game=Reload(game);
            e=game.Employees[e.Id];
            Assert.AreEqual(original,game.Year.WeeklyWages);
            Assert.AreEqual(offer,e.raiseRequest);
            Assert.True(game.Year.DecideRaise(e,true));
            Assert.AreEqual(offer,game.Year.WeeklyWages);
            game.Year.CloseWeek(2);
            Assert.AreEqual(original+offer,game.Year.Player.current.wages);
            Assert.Zero(e.raiseRequest);
        }

        [Test]
        public void LegacyAnnualAmountsConvertOnlyOnceAndKeepAgreedPay()
        {
            var data=Start().Capture();
            data.version=3;
            var editor=data.employees.Single(e=>e.employer==data.publishers.Single(p=>p.IsPlayer).id);
            editor.salaryCents=850000;
            editor.raiseRequest=925000;
            for (int i=0;i<2;i++)
            {
                var game=GameState.Restore(data);
                Assert.AreEqual(17708,game.Year.WeeklyWages);
                Assert.AreEqual(19271,game.Employees[editor.Id].raiseRequest);
                Assert.AreEqual(17708,Reload(game).Year.WeeklyWages);
            }
        }

        [Test]
        public void PostingChargesOnceAndExpiredApplicantsCannotBeHired()
        {
            var g=Start();
            var y=g.Year;
            var job=y.Post(Role.Editor,10,1,1);
            Assert.AreEqual(5000000-85000,g.Player.cashCents);
            Assert.Throws<ArgumentException>(()=>y.Post(Role.Editor,11,1,1));
            Through(g,2);
            var e=y.Staff(job.results.First());
            Assert.True(y.Hire(job,e));
            Assert.False(y.Hire(job,e));
            Assert.True(y.Dismiss(e));
            Assert.Contains(e,g.Market.AvailableEditors(e.tier,e.mainGenre).ToList());
            Assert.False(y.Hire(job,e));
        }

        [Test]
        public void InboxReservesOnceThenSignsAndCancels()
        {
            var g=Start();
            Through(g,4);
            g=Reload(g);
            var y=g.Year;
            var o=y.Data.inbox.Single(x=>x.PlayerBid!=null);
            var e=y.Staff(o.presenter);
            Assert.AreEqual(0,y.Free(e));
            Assert.IsFalse(g.ReleaseEditor(e));
            y.AcceptPitch(o);
            var bid=o.PlayerBid;
            Assert.True(y.Submit(o,bid.ask/4,bid.request));
            Assert.That(bid.score,Is.GreaterThan(-100).And.LessThan(0));
            Assert.AreEqual(1,y.Reserved(e));
            Assert.True(y.Submit(o,bid.ask*2,bid.request));
            Assert.AreEqual(0,y.Reserved(e));
            Assert.AreEqual(1,g.Publishing.Assigned(e));
            var d=y.Data.deals.Single(x=>x.publisher==g.Player.id);
            Through(g,5);
            Assert.AreEqual(1,d.paid);
            long fee=y.CancellationCost(d),before=g.Player.cashCents;
            Assert.True(y.Cancel(d));
            Assert.IsFalse(y.Cancel(d));
            Assert.AreEqual(before-fee,g.Player.cashCents);
            Assert.AreEqual(1,y.Free(e));
            Assert.IsFalse(g.Publishing.Busy(y.Author(o.artist)));
        }

        [Test]
        public void LastChapterRevenueSurvivesDistributionChangeAndReload()
        {
            var game=Start();
            Through(game,5);
            var title=game.Publishing.Active[0];
            title.ledger.direct=true;
            Through(game,8);
            var copies=title.ledger.lastCopies;
            Assert.Greater(copies,0);
            title.ledger.direct=false;
            var saved=Reload(game).Publishing.Catalog.Single(t=>t.id==title.id);
            Assert.AreEqual(copies*100L,saved.ledger.lastRevenue);
        }

        [Test]
        public void LateLossAndInstallmentsAreIndependentOfReload()
        {
            Assert.AreEqual(.15,FirstYear.LossRate(5,20,70,true),1e-7);
            Assert.AreEqual(.01,FirstYear.LossRate(3,35,45,true),1e-7);
            Assert.AreEqual(0,FirstYear.LossRate(3,35,45,false));
            Assert.AreEqual(1,FirstYear.LateIntervals(4,2,2));
            Assert.AreEqual(2,FirstYear.LateIntervals(5,2,2));
            Assert.AreEqual(8,FirstYear.LateIntervals(100,3,4));
            var g=Start();
            Through(g,5);
            g.Publishing.Active[0].interruptedWeeks=1;
            var copy=Reload(g);
            Through(g,9); Through(copy,9);
            var t=g.Publishing.Catalog[0];
            Assert.AreEqual(1,t.ledger.lastLate);
            Assert.AreEqual(1,g.Publishing.Releases);
            Assert.AreEqual(t.ledger.copies,copy.Publishing.Catalog[0].ledger.copies);
            Assert.AreEqual(g.Player.cashCents,copy.Player.cashCents);
            long before=g.Player.cashCents;
            g.Year.CloseWeek(9);
            Assert.AreEqual(before,g.Player.cashCents);
        }

        [Test]
        public void VacancyAndWorkstationLossPauseTitlesWithoutChargingTwice()
        {
            var g=Start();
            var job=g.Year.Post(Role.Editor,10,1,1);
            Through(g,5);
            var t=g.Publishing.Active[0];
            var editor=g.Publishing.Editor(t);
            var substitute=g.Year.Staff(job.results.First(id=>string.IsNullOrEmpty(g.Year.Staff(id).employer)));
            Assert.True(g.Year.Hire(job,substitute));
            Assert.True(g.Year.Dismiss(editor));
            Assert.True(t.vacant);
            g=Reload(g);
            t=g.Publishing.Active[0];
            var agreement=g.Year.Data.deals.Single(x=>x.publisher==g.Player.id);
            Through(g,6);
            Assert.AreEqual(1,agreement.paid);
            g.Year.Data.checkStations=true;
            substitute=g.Year.Staff(substitute.id);
            g.Publishing.Assign(t,substitute);
            Through(g,7);
            Assert.AreEqual(1,t.workWeeks);
            Assert.AreEqual(1,agreement.paid);
            Assert.True(g.Year.Seat(substitute,"desk",new[]{"desk"}));
            Through(g,10);
            Assert.AreEqual(4,agreement.paid);
            Assert.AreEqual(agreement.price,agreement.totalPaid);
            Assert.AreEqual(1,t.ledger.lastLate);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void AcceptedPitchAddsOnePlayerTitleOnlyWhenReady(bool research)
        {
            var game=Start();
            Through(game,4);
            var year=game.Year;
            var pitch=year.Data.inbox.Single(o=>o.PlayerBid!=null);
            if (research) year.Data.knownTopics &= ~(1<<pitch.topic);
            year.AcceptPitch(pitch);
            var bid=pitch.PlayerBid;
            Assert.IsTrue(year.Submit(pitch,bid.ask/2,bid.request));
            StringAssert.Contains("declined",pitch.feedback);
            Assert.IsEmpty(game.Publishing.Catalog);
            Assert.IsTrue(year.Submit(pitch,bid.ask*2,bid.request));
            StringAssert.Contains("accepted",pitch.feedback);
            if (research)
            {
                Assert.IsTrue(pitch.signed);
                Assert.IsEmpty(game.Publishing.Catalog);
                year.Data.knownTopics |= 1<<pitch.topic;
                year.CloseWeek(5);
            }
            var title=game.Publishing.Catalog.Single();
            Assert.AreEqual(pitch.artist,title.artistId);
            Assert.AreEqual(pitch.name,title.name);
            Assert.IsFalse(year.OpportunitiesById.ContainsKey(pitch.id));
        }

        [Test]
        public void NegotiationScoresAndSalesFloor()
        {
            Assert.AreEqual(100,FirstYear.Acceptance(2000000,2000000,100,100,0,0));
            Assert.AreEqual(75,FirstYear.Acceptance(2000000,2000000,100,100,25,0));
            Assert.AreEqual(100,FirstYear.Acceptance(2550000,2000000,100,100,25,2),.00001);
            Assert.AreEqual(287.5,FirstYear.Acceptance(2000000,2000000,50,100,0,0));
            Assert.AreEqual(.025,FirstYear.LossRate(3,24,0,false),.00001);
        }

        [Test]
        public void RivalFailureReplacesTheCompanyAndRestoresAssignments()
        {
            var g=Start(50);
            var p=g.Publishers.Values.First(x=>!x.IsPlayer && x.tier==1);
            p.cashCents=-1000000000;
            Through(g,4);
            Assert.True(g.Year.Ledger(p).closed);
            Assert.AreEqual(51,g.Year.Data.books.Count(x=>!x.closed));
            Assert.False(g.Market.Staff(p).Any());
            Assert.False(g.Year.Data.deals.Any(d=>d.publisher==p.id));
            Through(Reload(g),12);
        }

        [Test]
        public void CheckpointPreservesPartialWeekAndTermRequests()
        {
            var g=Start();
            Through(g,4);
            var o=g.Year.Data.inbox.Single(x=>x.PlayerBid!=null);
            g.Year.AcceptPitch(o);
            var bid=o.PlayerBid;
            var copy=Reload(g);
            var restored=copy.Year.OpportunitiesById[o.id];
            Assert.AreEqual(bid.ask,restored.PlayerBid.ask);
            Assert.AreEqual(bid.request,restored.PlayerBid.request);
            Through(g,5); Through(copy,5);
            g.Publishing.AdvanceTick(6,5);
            copy.Publishing.AdvanceTick(6,5);
            copy=Reload(copy);
            Through(g,16); Through(copy,16);
            Assert.AreEqual(g.Player.fans,copy.Player.fans);
            Assert.AreEqual(g.Player.cashCents,copy.Player.cashCents);
            Assert.AreEqual(g.Rivals.Catalog.Sum(t=>t.ledger.copies),copy.Rivals.Catalog.Sum(t=>t.ledger.copies));
        }

        [TestCase(ReleaseCycle.Weekly,15456)]
        [TestCase(ReleaseCycle.Biweekly,22065)]
        [TestCase(ReleaseCycle.Monthly,41895)]
        [TestCase(ReleaseCycle.OneShot,41895)]
        public void MatchesWorkedBuyerExamples(ReleaseCycle schedule,int expected)
        {
            var d=FirstYear.DemandForGroup(790230,1000,2400,786830,65,20,schedule,1);
            Assert.AreEqual(1000m,d.series);
            Assert.AreEqual(1236m,d.publisher);
            Assert.AreEqual((decimal)expected,decimal.Round(d.series+d.publisher+d.outside,0,MidpointRounding.AwayFromZero));
        }

        [Test]
        public void RenewalsHoldProductionUntilTheEditorSignsOrDeclines()
        {
            var g=Start();
            Through(g,4);
            var y=g.Year;
            y.Data.chapterDeals=true;
            var o=y.Data.inbox.Single(x=>x.PlayerBid!=null);
            y.AcceptPitch(o);
            Assert.True(y.SetTerms(o,ContractKind.PerChapter,ReleaseCycle.Weekly));
            var b=o.PlayerBid;
            Assert.True(y.Submit(o,b.ask*2,1));
            Through(g,5);
            Assert.True(y.DecisionRequired);
            var renewal=y.Data.inbox.Single(x=>x.renewal && x.PlayerBid!=null);
            Assert.AreEqual(0,y.Reserved(y.Staff(renewal.presenter)));
            Assert.Throws<InvalidOperationException>(()=>y.CloseWeek(6));
            y.Decline(renewal);
            Assert.AreEqual("Discontinued",g.Publishing.Catalog[0].ledger.ending);
            Assert.False(y.DecisionRequired);
            Through(g,6);
        }

        [Test]
        public void BidsSurviveReloadAndConsumeExactlyOneSlot()
        {
            var g=Start();
            Through(g,8);
            var t=g.Publishing.Catalog[0];
            var y=g.Year;
            y.Data.chapterDeals=true;
            foreach (var p in y.Data.inbox.Where(p=>p.PlayerBid!=null).ToArray()) y.Decline(p);
            y.Author(t.artistId).freeAfter=0;
            Assert.True(y.Approach(t,g.Publishing.Editor(t)));
            g=Reload(g);
            y=g.Year;
            var o=y.Data.inbox.Single(x=>x.PlayerBid!=null);
            var bid=o.PlayerBid;
            var e=y.Staff(bid.editor);
            Assert.AreEqual(1,y.Reserved(e));
            Assert.True(y.Submit(o,3*bid.ask,bid.request));
            Assert.False(y.Submit(o,3*bid.ask,bid.request));
            y.CloseWeek(9);
            Assert.AreEqual(0,y.Reserved(e));
            Assert.AreEqual(1,g.Publishing.Assigned(e));
        }

        [Test]
        public void AResearcherCanUnlockSerializationWithoutAFreeContract()
        {
            var g=Start();
            var y=g.Year;
            var job=y.Post(Role.Researcher,10,1,1);
            Through(g,2);
            var e=y.Staff(job.results[0]);
            Assert.True(y.Hire(job,e));
            e.skills[(int)Skill.Research]=50;
            Assert.False(y.Research("Chapter deals"));
            Through(g,8);
            long before=g.Player.cashCents;
            Assert.True(y.Research("Chapter deals"));
            Assert.AreEqual(before-1000000,g.Player.cashCents);
            g.Publishing.AdvanceTick(9,6);
            Assert.AreEqual(175,y.Data.researchLeft,1e-6);
            g.Publishing.AdvanceTick(9,6);
            Assert.AreEqual(175,y.Data.researchLeft,1e-6);
            Through(g,11);
            Assert.False(y.Data.chapterDeals);
            Through(g,12);
            Assert.True(y.Data.chapterDeals);
            Assert.False(y.Research("Chapter deals"));
        }

        [Test]
        public void DashboardUsesRealNetChangesAndRetainsThreeClosedWeeks()
        {
            var g=Start();
            var y=g.Year;
            for (int week=1;week<=5;week++)
            {
                long before=g.Player.cashCents;
                int fans=g.Player.fans;
                if (week==1) y.Post(Role.Editor,1,1,1);
                Through(g,week);
                var movement=y.Data.recent.Last();
                Assert.AreEqual(week,movement.week);
                Assert.AreEqual(g.Player.cashCents-before,movement.funds);
                Assert.AreEqual(g.Player.fans-fans,movement.fans);
                Assert.AreEqual(Math.Min(3,week),y.Data.recent.Count);
                Assert.AreEqual(g.Player.cashCents,y.Data.openingCash);
            }
            var copy=Reload(g);
            CollectionAssert.AreEqual(new[]{3,4,5},copy.Year.Data.recent.Select(x=>x.week));
            Assert.AreEqual(y.Data.openingCash,copy.Year.Data.openingCash);
        }

        [Test]
        public void BankTermsRequireResearchAndUseTheirOwnInstallmentCount()
        {
            var y=Start().Year;
            Assert.False(y.Borrow(20000,2));
            Assert.False(y.Borrow(20000,5));
            Assert.False(y.Borrow(20000,3));
            y.Data.twoYearLoans=true;
            Assert.Greater(y.LoanLimit(2),y.LoanLimit(1));
            Assert.True(y.Borrow(y.LoanLimit(2),2));
            var loan=y.Data.loans.Last();
            Assert.AreEqual(24,loan.remaining);
            Assert.Greater(loan.Payment,loan.Interest);
        }

        [Test]
        public void ResearchIsPerArcAndSurvivesCheckpoint()
        {
            var g=Start();
            var y=g.Year;
            var job=y.Post(Role.Researcher,10,1,1);
            Through(g,2);
            var e=y.Staff(job.results[0]);
            Assert.True(y.Hire(job,e));
            e.skills[(int)Skill.Research]=100;
            Assert.False(y.Research("Second topic"));
            Assert.True(y.Research("Analysis Tournament"));
            Assert.AreEqual(200,y.Data.researchTotal);
            Assert.False(y.Research("Analysis Rescue"));
            Through(g,3);
            g=Reload(g);
            Assert.AreEqual(100,g.Year.Data.researchLeft,.001);
            Through(g,4);
            Assert.AreEqual(1,g.Year.Analysis(ArcKind.Tournament));
            Assert.AreEqual(0,g.Year.Analysis(ArcKind.Rescue));
            Assert.AreEqual(0,g.Year.Analysis(ArcKind.Beginning));
            Assert.AreEqual(0,g.Year.ProjectCost("Analysis Tournament").rp);
            Assert.AreEqual(200,g.Year.ProjectCost("Analysis Rescue").rp);
            g.Player.tier=2;
            Assert.AreEqual(400,g.Year.ProjectCost("Analysis Tournament").rp);
            Assert.AreEqual(500,g.Year.ProjectCost("Second topic").rp);
            Assert.True(g.Year.Research("Second topic"));
            Through(g,9);
            Assert.True(g.Year.Data.secondTopics);
            Assert.False(g.Year.Research("Second topic"));
        }

        [Test]
        public void ArcHintsRespectAnalysisAndProductionSharesComeFromThePlan()
        {
            const ArcKind kind=ArcKind.Tournament;
            const ReleaseCycle cycle=ReleaseCycle.Weekly;
            Assert.AreEqual((1,118),StoryRules.SuggestedLength(kind,cycle,0));
            Assert.AreEqual((55,63),StoryRules.SuggestedLength(kind,cycle,3));
            Assert.AreEqual(0,StoryRules.LengthHint(kind,cycle,0,59));
            Assert.AreEqual(2,StoryRules.LengthHint(kind,cycle,1,59));
            Assert.AreEqual(3,StoryRules.LengthHint(kind,cycle,2,59));
            Assert.AreEqual(1,StoryRules.LengthHint(kind,cycle,3,47));
            Assert.AreEqual(2,StoryRules.LengthHint(kind,cycle,3,48));
            Assert.AreEqual(3,StoryRules.LengthHint(kind,cycle,3,55));
            Assert.AreEqual(3,StoryRules.LengthHint(kind,cycle,3,63));
            Assert.AreEqual(2,StoryRules.LengthHint(kind,cycle,3,64));
            Assert.AreEqual(1,StoryRules.LengthHint(kind,cycle,3,70));
            Assert.AreEqual("70%   10%   10%   10%",ProductionPlan.Split(WorkPace.Balanced));
        }

        [Test]
        public void LoanAndNegativeCashDecision()
        {
            var g=Start();
            var y=g.Year;
            Assert.IsTrue(y.Borrow(100000));
            Assert.IsFalse(y.Borrow(100000));
            g.Player.cashCents=-1;
            Through(g,1);
            Assert.AreEqual(1,y.Player.negative);
            Assert.True(y.Bailout());
            Assert.False(y.Bailout());
            Assert.AreEqual(0,y.BankDebt);
            g.Player.cashCents=-2000000;
            Through(g,7);
            Assert.True(y.Data.bankrupt);
            Assert.AreEqual(5,y.Week);
        }
    }
}
