using System;
using System.Collections.Generic;
using System.Linq;
using MyMangaPublisher.Names;

namespace MyMangaPublisher.Gameplay
{
    [Serializable]
    public struct WeeklyMovement
    {
        public int week, fans;
        public long funds, sales;
    }

    [Serializable]
    public sealed class YearSnapshot
    {
        public bool bailed, checkStations;
        public long resale;
        public double researchLeft;
        public int researchTotal;
        public int[] analysis=new int[6];
        public int assistants, talentNetwork, interestDiscount, contractDiscount, equipment;

        public long openingCash;
        public int openingFans;
        public List<WeeklyMovement> recent = new();
        public int week, random, recruitment, knownTopics, knownGenres;
        // Count deliveries since opening the inbox, even if an invitation expires before then.
        public int unreadPitches;
        public bool twoYearLoans, fiveYearLoans;
        public bool chapterDeals, selfPublishing, secondTopics, salary, arcs, whole, bankrupt;
        public string project, notice;
        public List<Posting> jobs = new();
        public List<string> teams = new() { "Editorial" };
        public List<CompanyLedger> books = new();
        public List<Agreement> deals = new();
        public List<Opportunity> inbox = new();
        public List<Loan> loans = new();
        public List<Period> reports = new();
        public List<string> history = new();
        public List<string> previousArtists = new();
        public List<string> breakRequests = new();
        public List<ReleaseEntry> month = new();
    }

    [Serializable]
    public sealed class Posting
    {
        public int min, max, count, due;
        public Role role;
        public bool delivered;
        public List<string> results = new();
    }

    // One shared calendar boundary owns both publishing desks and all financial postings.
    public sealed partial class FirstYear
    {
        readonly GameState game;
        GameRandom rng;
        readonly Dictionary<string,CompanyLedger> books = new();
        readonly Dictionary<string,MangaTitle> titles = new();
        readonly Dictionary<string,Opportunity> opportunities = new();
        readonly Dictionary<string,int> reservations = new();
        public IReadOnlyDictionary<string,Opportunity> OpportunitiesById => opportunities;
        public YearSnapshot Data { get; private set; } = new();
        public int Week => Data.week;
        public int UnreadPitches => Data.unreadPitches;
        public void ReadInbox() => Data.unreadPitches=0;
        public bool DecisionRequired => Data.bankrupt || Data.breakRequests.Count>0 || opportunities.Values.Any(o=>o.renewal && !o.contest);
        public CompanyLedger Player => books[game.Player.id];
        public int Reserved(Employee e) => reservations.TryGetValue(e.id,out int n) ? n : 0;
        public int Free(Employee e) => e.paidLeave ? 0 : Math.Max(0,e.Slots-Reserved(e)-game.Publishing.Assigned(e)-game.Rivals.Assigned(e));
        public double PitchChance(Employee e) => CanWork(e) ? (double)Free(e)/e.Slots : 0;
        public Employee Staff(string id) => game.Employees[Guid.Parse(id)];
        public Mangaka Author(string id) => game.Mangaka[Guid.Parse(id)];
        public Publisher Owner(string id) => game.Publishers[Guid.Parse(id)];
        public MangaTitle Title(string id) => titles[id];
        public CompanyLedger Ledger(Publisher p) => books[p.id];
        internal FirstYear(GameState game)
        {
            this.game=game;
            rng=new GameRandom(game.Settings.seed ^ 0x50484133);
        }

        internal void Open()
        {
            Data.openingCash=game.Player.cashCents;
            Data.openingFans=game.Player.fans;
            Data.knownGenres=(1<<(int)game.Settings.mainGenre)|(1<<(int)game.Settings.secondaryGenre);
            Data.knownTopics=(1<<3)|(1<<9)|(1<<10);
            if (game.Settings.mode==RosterMode.CampaignStart)
            {
                var random=new GameRandom(game.Settings.seed ^ 0x544f5049);
                var topics=Enumerable.Range(0,StoryRules.Topics.Count).ToArray();
                random.Shuffle(topics);
                var main=game.Settings.mainGenre;
                var secondary=game.Settings.secondaryGenre;
                int Fit(Genre genre,int topic) => StoryRules.Allows(genre,topic) ?
                    StoryRules.Fit(genre,topic,-1,ArcKind.Beginning) : 0;
                int first=topics.OrderByDescending(t=>Fit(main,t)).First();
                int second=topics.Where(t=>t!=first).OrderByDescending(t=>Fit(secondary,t)).First();
                int third=topics.Where(t=>t!=first && t!=second).OrderBy(t=>
                    100*Math.Abs(Fit(main,t)-80)+Math.Abs(Fit(secondary,t)-80)).First();
                Data.knownTopics=(1<<first)|(1<<second)|(1<<third);
            }
            foreach (var p in game.Publishers.Values.OrderBy(p=>p.RosterOrder))
            {
                AddBook(p);
                if (!p.IsPlayer) OpeningTitles(p);
            }
            Player.current.startCash=game.Player.cashCents;
            Data.loans.Add(new Loan { principal=game.Player.loanCents, original=game.Player.loanCents, remaining=120, family=true });
        }

        internal YearSnapshot Capture()
        {
            Data.random=rng.State;
            return Data;
        }

        internal void Restore(YearSnapshot data, bool refreshDrafts = false)
        {
            if (data==null || data.week!=game.Publishing.LastWeek || data.week!=game.Rivals.LastWeek)
                throw new ArgumentException("Incomplete year or mismatched calendar.");
            data.breakRequests ??= new List<string>();
            Data=data;
            rng=new GameRandom(data.random);
            foreach (var b in data.books) books.Add(b.publisher,b);
            // JsonUtility restores shared references as copies. Keep one canonical player report.
            if (data.reports.Count==0 && Player.current.startCash==0)
                Player.current.startCash=game.PlayerRules.Loan*100L;
            if (data.reports.Count>0) Player.last=data.reports[^1];
            foreach (var t in game.Publishing.Catalog.Concat(game.Rivals.Catalog)) titles.Add(t.id,t);
            foreach (var row in Data.inbox)
            {
                opportunities.Add(row.id,row);
                if (!row.renewal && !row.advance) game.Market.SetAvailable(Author(row.artist),false);
                foreach (var bid in row.bids)
                {
                    if (bid.reserved) Reserve(bid.editor,1);
                    if (!bid.player || row.signed || row.pending || bid.submitted || row.salaryCovered || row.conclusion)
                        continue;
                    if (!refreshDrafts)
                    {
                        RoundPlayerRequest(bid);
                        if (bid.attempts==0) bid.price=bid.ask;
                    }
                    else
                    {
                        var price=bid.price;
                        var length=bid.length;
                        Quote(row,bid,bid.kind,bid.cycle);
                        if (bid.attempts>0) { bid.price=price; bid.length=length; }
                    }
                }
            }
            foreach (var d in Data.deals)
                if (string.IsNullOrEmpty(d.title)) game.Market.SetAvailable(Author(d.artist),false);
        }

        void Log(string message,bool recap=true)
        {
            if (recap) Player.current.AddNotice(message);
            Data.history.Insert(0,$"W{Week}   {message}");
            if (Data.history.Count>80) Data.history.RemoveAt(80);
        }

        public void CloseWeek(int week)
        {
            if (week<=Week || Data.bankrupt || game.AwaitingEditor) return;
            if (week!=Week+1 || DecisionRequired || game.Publishing.Pending!=null)
                throw new InvalidOperationException("Resolve the current week before advancing.");
            foreach (var b in Data.books)
            {
                b.weekly[(week-1)%12]=0;
                if (week%48!=1) continue;
                b.annualProfit=b.annualRevenue=0;
                Array.Clear(b.byGenre,0,6);
            }
            if (week%48==1) foreach (var t in titles.Values) t.ledger.yearCopies=0;
            long salesBefore=Player.current.sales;
            game.Publishing.CloseWeek(week);
            game.Rivals.CloseWeek(week);
            Data.week=week;
            DeliverPostings();
            ResolveOpportunities();
            PayContracts();
            PayStaffAndRent();
            if (week%4==0)
            {
                RankReleases();
                CheckBreakRequests();
                Turnover();
                MonthlyPitches();
                Inactivity();
                PayLoans();
            }
            ReturnStaff();
            if (week%4==0) Report();
            InviteQualified();
            CheckCash();
            if (Data.bankrupt) Data.breakRequests.Clear();
            var period=week%4==0 ? Player.last : Player.current;
            if (Data.recent.Count>=3) Data.recent.RemoveAt(0);
            Data.recent.Add(new WeeklyMovement {
                week=week, funds=game.Player.cashCents-Data.openingCash,
                fans=game.Player.fans-Data.openingFans, sales=period.sales-salesBefore
            });
            Data.openingFans=game.Player.fans;
            Data.openingCash=game.Player.cashCents;
        }

        public int HiringLimit => new[]{10,20,30,50}[Data.recruitment];
        public long PostingFee(int count,int min,int max)
        {
            if (min<1 || max<min || max>game.Player.tier || count<1 || count>HiringLimit)
                throw new ArgumentException("Check candidate count and tier range.");
            return (250+50*count+new[]{0,100,300,500,1000,5000}[max])*100L;
        }

        public Posting Post(Role role,int count,int min,int max)
        {
            long fee=PostingFee(count,min,max);
            if (game.AwaitingEditor || !Enum.IsDefined(typeof(Role),role) || game.Player.cashCents<fee)
                throw new InvalidOperationException("Cannot place this posting.");
            var job=new Posting { role=role,min=min,max=max,count=count,due=Week+rng.Range(1,2) };
            Spend(fee);
            Data.jobs.Add(job);
            return job;
        }

        static bool Available(Employee e,Posting job) => !e.retired && !e.openingCandidate &&
            string.IsNullOrEmpty(e.employer) && e.role==job.role && e.tier>=job.min && e.tier<=job.max;

        void DeliverPostings()
        {
            foreach (var job in Data.jobs)
            {
                if (job.delivered || job.due>Week) continue;
                var choices=game.Employees.Values.Where(e=>Available(e,job)).OrderBy(e=>e.RosterOrder).ToArray();
                rng.Shuffle(choices);
                foreach (var e in choices.Take(job.count)) job.results.Add(e.id);
                job.delivered=true;
                Log($"{job.results.Count} of {job.count} {job.role} applicants ready.");
            }
        }

        public bool Hire(Posting job,Employee e)
        {
            if (!Data.jobs.Contains(job) || !job.delivered || !Available(e,job) || !job.results.Contains(e.id)
                || job.max>game.Player.tier || !game.Employees.TryGetValue(e.Id,out var current) || current!=e) return false;
            game.Employ(e,game.Player);
            foreach (var ad in Data.jobs) ad.results.Remove(e.id);
            Log($"Hired {e.name} as {e.role}.");
            return true;
        }

        public bool Dismiss(Employee e)
        {
            if (e.paidLeave || e.employer!=game.Player.id || !game.Employees.TryGetValue(e.Id,out var current) || e!=current) return false;
            if (e.role==Role.Editor)
            {
                foreach (var o in Data.inbox.Where(o=>o.PlayerBid?.editor==e.id).ToArray())
                {
                    var replacement=game.Market.Staff(game.Player).FirstOrDefault(x=>x!=e && Free(x)>0 && CanWork(x));
                    if (replacement!=null)
                    {
                        if (o.PlayerBid.reserved) { Reserve(e.id,-1); Reserve(replacement.id,1); }
                        o.PlayerBid.editor=replacement.id;
                        if (o.renewal) game.Publishing.Assign(Title(o.source),replacement);
                    }
                    else if (o.contest)
                    {
                        RemoveBid(o,o.PlayerBid);
                        if (o.bids.Count==0) Clear(o);
                    }
                    else if (o.renewal) Decline(o);
                    else Clear(o);
                }
                if (game.Publishing.Assigned(e)>0)
                {
                    Data.notice=e.name+" left. Open Titles to assign a replacement.";
                    game.Publishing.Vacate(e);
                }
                foreach (var t in game.Publishing.Active)
                    if (t.nextEditorId==e.id) t.nextEditorId=null;
                if (!game.ReleaseEditor(e)) return false;
            }
            else game.PlayerStaffVersion++;
            e.employer=e.station=e.team=null;
            e.workplace=null;
            e.salaryCents=0;
            e.raiseRequest=0;
            e.unemployedMonths=0;
            Log($"{e.name} left the company.");
            return true;
        }

        public bool AddTeam(string name)
        {
            if (game.Settings.mode==RosterMode.TutorialDemo || string.IsNullOrWhiteSpace(name) || Data.teams.Contains(name.Trim())) return false;
            Data.teams.Add(name.Trim());
            return true;
        }

        public bool Transfer(Employee e,string team)
        {
            if (e.paidLeave || e.employer!=game.Player.id || e.role!=Role.Editor || !Data.teams.Contains(team)) return false;
            e.team=team;
            return true;
        }

        public bool Seat(Employee e,string station,IEnumerable<string> compatible)
        {
            if (e.paidLeave || e.employer!=game.Player.id || (!string.IsNullOrEmpty(station) &&
                (!compatible.Contains(station) || game.Employees.Values.Any(other=>other!=e && other.station==station)))) return false;
            e.station=station;
            return true;
        }

        public bool DecideRaise(Employee e,bool accept)
        {
            if (e.paidLeave || e.employer!=game.Player.id || e.raiseRequest<=0) return false;
            long amount=e.raiseRequest;
            e.raiseRequest=0;
            if (accept) e.salaryCents=amount;
            else
            {
                game.Relations.Change(e,game.Player,-10);
                double chance=(100-game.Relations.Score(e,game.Player))*.005*(e.Has("Ambitious") ? 1.5 : 1);
                if (rng.Next(1000000)<chance*1000000) return Dismiss(e);
                e.moodRestores=Week+8;
            }
            return true;
        }

        void Turnover()
        {
            var expired=new List<Employee>();
            foreach (var e in game.Employees.Values)
            {
                if (!string.IsNullOrEmpty(e.employer))
                {
                    game.Relations.Change(e,Owner(e.employer),1);
                    continue;
                }
                if (!e.openingCandidate && ++e.unemployedMonths>=12) expired.Add(e);
            }
            var names=new NameGenerator(rng.Next);
            foreach (var e in expired.OrderBy(x=>x.RosterOrder))
            {
                foreach (var job in Data.jobs) job.results.Remove(e.id);
                game.RetireCandidate(e);
                game.Add(WorldGenerator.Worker(game.Settings,rng,names,e.role,rng,e.mainGenre));
            }
        }
    }
}
