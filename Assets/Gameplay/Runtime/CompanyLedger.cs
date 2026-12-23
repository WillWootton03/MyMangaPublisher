using System;
using System.Linq;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    [Serializable]
    public sealed class TitleSales
    {
        public string title;
        public long copies, revenue;
    }

    [Serializable]
    public sealed class Period
    {
        public int week, fans;
        public bool hasDetails;
        public long startCash, debt, seriesChange, publisherChange, marketCopies;
        public long CashChange => cash-startCash;
        public long Expenses => wages+installments+rent;
        public string chapterTitle, arcTitle;
        public int chapterNumber, chapterQuality, arcNumber;
        public double arcQuality;

        internal void IncludeChapter(string id,int number,int quality)
        {
            if (!string.IsNullOrEmpty(id) && (string.IsNullOrEmpty(chapterTitle) || quality>chapterQuality))
                (chapterTitle,chapterNumber,chapterQuality)=(id,number,quality);
        }

        internal void IncludeArc(string id,int number,double quality)
        {
            if (!string.IsNullOrEmpty(id) && (string.IsNullOrEmpty(arcTitle) || quality>arcQuality))
                (arcTitle,arcNumber,arcQuality)=(id,number,quality);
        }

        public List<TitleSales> byTitle;
        public List<string> notes;
        public double MarketPercent => marketCopies==0 ? 0 : 100d*copies/marketCopies;
        public long cash, copies, sales, wages, installments, rent, other, payments;
        internal void AddNotice(string message)
        {
            notes ??= new List<string>();
            notes.Insert(0,message);
        }
        public long Profit => sales-Expenses;
    }

    [Serializable]
    public sealed class CompanyLedger
    {
        public string publisher;
        public int negative, openingTarget, openingCount;
        public bool closed;
        public long[] weekly=new long[12], byGenre=new long[6];
        public int[] followers=new int[48];
        public List<string> active=new();
        public Period current=new(), last=new();
        public long annualRevenue, annualProfit;
    }

    [Serializable]
    public sealed class Loan
    {
        public long principal, original, paid, interest;
        public double rate;
        public int remaining;
        public bool family, bailout;
        public long Interest => (long)Math.Round(principal*rate/12,MidpointRounding.AwayFromZero);
        public long Payment => remaining<=1 ? principal+Interest : rate==0 ?
            (long)Math.Round(principal/(double)remaining,MidpointRounding.AwayFromZero) :
            (long)Math.Round(principal*(rate/12)/(1-Math.Pow(1+rate/12,-remaining)),MidpointRounding.AwayFromZero);
    }

    public sealed partial class FirstYear
    {
        static readonly int[] Rent={480,900,1950,4800,26700};
        public long WeeklyRent(Publisher p) => (long)(Rent[p.officeTier-1]*100*(p.IsPlayer ? game.PlayerRules.Cost : 1));
        public long WeeklyWages => game.Employees.Values.Where(e=>e.employer==game.Player.id).Sum(e=>e.salaryCents);
        public long Scheduled(int weeks) => Data.deals.Where(d=>d.publisher==game.Player.id).Sum(d=>d.Forecast(weeks));
        public long Expenses => WeeklyRent(game.Player)+WeeklyWages+Scheduled(1);
        public long BankLimit => LoanLimit(1);
        public long LoanLimit(int years) => game.PlayerRules.BankLimit*100L+48L*years*Expenses+Data.resale;
        public bool LoanUnlocked(int years) => years switch
        {
            1=>true, 2=>Data.twoYearLoans, 5=>Data.fiveYearLoans, _=>false
        };
        public long BankDebt => Data.loans.Where(l=>!l.family).Sum(l=>l.principal);
        public long BailoutReserve => 12*(WeeklyRent(game.Player)+WeeklyWages)+Scheduled(12);
        public double BankRate
        {
            get
            {
                long debt=BankDebt, assets=Data.resale+Math.Max(0,game.Player.cashCents-debt);
                double rate=(double)game.PlayerRules.BankRate+(debt==0 ? 0 : assets==0 ? .2 : Math.Min(.2,.10*debt/assets));
                return rate*(1-.05*Data.interestDiscount);
            }
        }

        void AddBook(Publisher p)
        {
            var b=new CompanyLedger { publisher=p.id };
            Data.books.Add(b);
            books.Add(p.id,b);
            int main=(int)(p.IsPlayer ? game.Settings.mainGenre : p.rivalFocus);
            int second=p.IsPlayer ? (int)game.Settings.secondaryGenre : (main+1)%6;
            var weights=new[]{20,20,20,20,20,20};
            weights[main]=500; weights[second]=250;
            var split=GenreDistribution.Allocate(p.fans,weights);
            for (int g=0;g<6;g++)
                Array.Copy(GenreDistribution.Allocate(split[g],LaunchMarket.Columns[g]),0,b.followers,g*8,8);
        }

        public void BuildingCost(long difference,long resale)
        {
            if (difference!=0) Spend(difference);
            Data.resale=resale;
        }

        void Spend(long amount)
        {
            game.Player.cashCents-=amount;
            Player.current.other+=amount;
        }

        public bool Borrow(long cents,int years=1)
        {
            if (!LoanUnlocked(years) || cents<=0 || cents>LoanLimit(years) || Data.loans.Count>=game.PlayerRules.LoanSlots || Data.bankrupt) return false;
            Data.loans.Add(new Loan { principal=cents,original=cents,remaining=12*years,rate=BankRate });
            game.Player.cashCents+=cents;
            Player.negative=0;
            return true;
        }

        public bool Bailout()
        {
            if (Data.bailed || Data.bankrupt) return false;
            long reserve=BailoutReserve, amount=reserve+BankDebt;
            Data.loans.RemoveAll(l=>!l.family);
            Data.loans.Add(new Loan { principal=amount,original=amount,remaining=60,rate=(double)game.PlayerRules.BailoutRate,
                family=true,bailout=true });
            Data.bailed=true;
            game.Player.cashCents+=reserve;
            Player.negative=0;
            return true;
        }

        public bool Repay(Loan loan,int percent)
        {
            if (!Data.loans.Contains(loan) || percent is not (5 or 10 or 50 or 100)) return false;
            long amount=Math.Max(1,(loan.principal*percent+50)/100);
            if (game.Player.cashCents<amount) return false;
            Pay(loan,amount,0);
            return true;
        }

        void Pay(Loan loan,long principal,long interest)
        {
            game.Player.cashCents-=principal+interest;
            Player.current.payments+=principal+interest;
            loan.paid+=principal;
            loan.interest+=interest;
            loan.principal-=principal;
            if (loan.family && !loan.bailout) game.Player.loanCents=loan.principal;
            if (loan.principal!=0) return;
            Data.loans.Remove(loan);
            if (loan.family && !loan.bailout)
            {
                game.Player.cashCents+=game.PlayerRules.Gift*100L;
                Log("Starting loan paid off. Family gift received.");
            }
        }

        void PayLoans()
        {
            foreach (var loan in Data.loans.ToArray())
            {
                Pay(loan,Math.Min(loan.principal,loan.Payment-loan.Interest),loan.Interest);
                loan.remaining--;
            }
        }

        // Staff who finish recovery at this close cannot work or scout until the next week.
        readonly List<Employee> returning = new();

        void SettleEmployee(Employee e)
        {
            if (e.paidLeave)
            {
                e.stress=Math.Max(0,e.stress-Employee.LeaveRecovery);
                if (e.stress<=Employee.ReturnStress) returning.Add(e);
                return;
            }
            if (Data.checkStations && e.stress<100)
                e.SettleWorkplace(game.Publishing.Assigned(e)>e.PenaltyFreeSlots);
            if (e.stress<100) return;
            e.stress=100;
            e.paidLeave=true;
            game.PlayerStaffVersion++;
            game.Relations.Change(e,game.Player,-5);
            int paused=game.Publishing.Assigned(e);
            string notice=$"{e.name} started four weeks of paid leave.";
            if (paused>0) notice+=paused==1 ? " One title paused." : $" {paused} titles paused.";
            Log(notice);
            Data.notice ??= notice;
        }

        void ReturnStaff()
        {
            foreach (var e in returning)
            {
                e.paidLeave=false;
                game.PlayerStaffVersion++;
                Log($"{e.name} returned from paid leave.");
            }
            returning.Clear();
        }

        void PayStaffAndRent()
        {
            foreach (var e in game.Employees.Values)
            {
                if (string.IsNullOrEmpty(e.employer)) continue;
                if (e.employer==game.Player.id) SettleEmployee(e);
                if (e.moodRestores>0 && Week>=e.moodRestores) e.moodRestores=0;
                if (e.salaryLevel<e.level && e.employer==game.Player.id)
                {
                    e.salaryLevel=e.level;
                    long ask=e.WeeklyBenchmarkCents(game.Settings);
                    if (ask>e.salaryCents)
                    {
                        e.raiseRequest=ask;
                        Log(e.name+"    •    Raise requested    •    Staff");
                    }
                }
                long wage=e.salaryCents;
                Owner(e.employer).cashCents-=wage;
                books[e.employer].current.wages+=wage;
            }
            foreach (var b in Data.books)
            {
                if (b.closed) continue;
                var p=Owner(b.publisher);
                long rent=WeeklyRent(p);
                b.current.rent+=rent;
                p.cashCents-=rent;
            }
        }

        Period cachedYear;
        int cachedYearIndex=-1;

        // A year uses flows summed over its months and balances from the last close.
        public Period YearReport(int yearIndex)
        {
            if (yearIndex<0 || yearIndex>=(Data.reports.Count+11)/12) throw new ArgumentOutOfRangeException(nameof(yearIndex));
            if (cachedYearIndex==yearIndex && cachedYear!=null) return cachedYear;
            var rows=Data.reports.Skip(yearIndex*12).Take(12).ToArray();
            var last=rows.Last();
            var result=new Period {hasDetails=rows.All(m=>m.hasDetails),week=last.week, fans=last.fans, cash=last.cash, debt=last.debt,
                startCash=rows[0].startCash, notes=new List<string>()};
            var sold=new Dictionary<string,TitleSales>();
            foreach (var row in rows)
            {
                result.sales+=row.sales;
                result.copies+=row.copies;
                result.wages+=row.wages;
                result.installments+=row.installments;
                result.rent+=row.rent;
                result.other+=row.other;
                result.payments+=row.payments;
                result.seriesChange+=row.seriesChange;
                result.publisherChange+=row.publisherChange;
                result.marketCopies+=row.marketCopies;
                result.IncludeChapter(row.chapterTitle,row.chapterNumber,row.chapterQuality);
                result.IncludeArc(row.arcTitle,row.arcNumber,row.arcQuality);
                if (row.byTitle!=null)
                    foreach (var item in row.byTitle) Accumulate(sold,item.title,item.copies,item.revenue);
            }
            for (int i=rows.Length-1;i>=0;i--)
                if (rows[i].notes!=null) result.notes.AddRange(rows[i].notes);
            result.byTitle=RankTitles(sold);
            cachedYearIndex=yearIndex;
            cachedYear=result;
            return result;
        }

        static void Accumulate(Dictionary<string,TitleSales> sold,string title,long copies,long revenue)
        {
            if (!sold.TryGetValue(title,out var row)) sold.Add(title,row=new TitleSales {title=title});
            row.copies+=copies;
            row.revenue+=revenue;
        }

        static List<TitleSales> RankTitles(Dictionary<string,TitleSales> sold) =>
            sold.Values.OrderByDescending(item=>item.copies).ThenBy(item=>item.title,StringComparer.Ordinal).ToList();

        void Report()
        {
            foreach (var b in Data.books)
            {
                if (b.closed) continue;
                var p=Owner(b.publisher);
                var report=b.current;
                report.week=Week;
                report.fans=p.fans;
                report.cash=p.cashCents;
                b.annualProfit+=report.Profit;
                b.annualRevenue+=report.sales;
                b.last=report;
                if (p.IsPlayer)
                {
                    report.hasDetails=true;
                    report.debt=Data.loans.Sum(loan=>loan.principal);
                    report.publisherChange=p.fans-(Data.reports.Count>0 ? Data.reports[^1].fans : p.lastYearFans);
                    // Cash includes loans, purchases and gifts that never enter operating profit.
                    if (Data.reports.Count>0) report.startCash=Data.reports[^1].cash;
                    cachedYear=null;
                    Data.reports.Add(report);
                }
                b.current=new Period();
                if (Week%48==0) p.lastYearFans=p.fans;
            }
            Log($"Month {Week/4} closed.",false);
        }

        void CheckCash()
        {
            foreach (var b in Data.books.ToArray())
            {
                if (b.closed) continue;
                var p=Owner(b.publisher);
                b.negative=p.cashCents<0 ? b.negative+1 : 0;
                if (p.IsPlayer)
                {
                    if (b.negative==1) Data.notice="Cash below zero. Recover before the fourth negative close.";
                    if (b.negative>=4) { Data.bankrupt=true; Data.notice="Bankrupt after four consecutive negative weeks."; }
                }
                else if (b.negative>=4 && p.tier==1) CloseRival(p,b);
            }
        }

        void CloseRival(Publisher p,CompanyLedger b)
        {
            b.closed=true;
            foreach (var o in Data.inbox.ToArray())
                foreach (var bid in o.bids.Where(x=>x.publisher==p.id).ToArray()) RemoveBid(o,bid);
            foreach (var d in Data.deals.Where(d=>d.publisher==p.id).ToArray()) Terminate(d,false);
            foreach (var e in game.Market.Staff(p).ToArray()) game.ReleaseEditor(e);
            p.fans=0;
            p.cashCents=0;
            Array.Clear(b.followers,0,48);
            var next=new Publisher { id=rng.NextId().ToString("N"),name="New Press "+Data.books.Count,
                rivalFocus=p.rivalFocus,officeTier=1,tier=1,style=(PublisherStyle)rng.Range(1,4),
                fans=830,lastYearFans=830,cashCents=10000000,openingSalaryBudgetCents=3000000 };
            game.Add(next);
            AddBook(next);
            game.Rivals.Staff(next,next.rivalFocus);
            OpeningTitles(next);
        }
    }
}
