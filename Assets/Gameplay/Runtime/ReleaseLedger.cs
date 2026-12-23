using System;
using System.Collections.Generic;
using System.Linq;

namespace MyMangaPublisher.Gameplay
{
    [Serializable]
    public sealed class TitleLedger
    {
        public int expected, lastCopies, lastGain, lastLoss, lastPublisherGain, lastLate, seriesFans;
        public long copies, revenue, lastRevenue, grossFans, yearCopies;
        public bool direct, qualified, invited, artworkReady;
        public string ending;
        public int[] fans=new int[8], both=new int[8], credit=new int[8], arcEligible=new int[8];
        public int[] weekly=new int[96];

        public int TopicFans(int group,bool secondary,bool twoTopics)
        {
            int total=fans[group];
            int first=twoTopics ? (int)((total*7L+5)/10) : total;
            return secondary ? total-first : first;
        }
    }

    [Serializable]
    public sealed class ReleaseEntry
    {
        public string title;
        public int copies;
        public long revenue;
    }

    public sealed partial class FirstYear
    {
        static readonly int[] Standards={10,20,35,50,65};
        static readonly double[] ChapterRate={.01,.02,.03,.05,.075,.10,.125,.15};
        static readonly double[] TierLoss={1,1,11,2.5,21,5,30,9};
        static readonly double[] ArcLoss={10,1,15,1.5,20,2.5,25,4,30,6};
        static int Round(double value) => (int)Math.Round(value,MidpointRounding.AwayFromZero);
        static int Band(double q) => Math.Max(0,(int)(q/10)-3);

        static double Curve(double x,double[] points)
        {
            if (x<points[0]) return 0;
            for (int i=2;i<points.Length;i+=2)
                if (x<=points[i]) return points[i-1]+(points[i+1]-points[i-1])*(x-points[i-2])/(points[i]-points[i-2]);
            return points[^1];
        }

        public static double LossRate(int tier,int quality,double prior,bool compareArc) =>
            (Curve(Standards[tier-1]-quality,TierLoss)+(compareArc ? Curve(prior-quality,ArcLoss) : 0))/100;

        public static int LateIntervals(int week,int expected,int interval) =>
            Math.Clamp((week-expected+interval-1)/interval,0,8);

        // Keep fractional demand until all eight groups are known. The same buffers are reused
        // synchronously for one release at a time. Only monthly rankings need release records.
        readonly decimal[] demand=new decimal[24];
        readonly int[] limits=new int[24], buyers=new int[24];
        readonly int[] eligible=new int[8];

        public static (decimal series,decimal publisher,decimal outside) DemandForGroup(
            int readers,int series,int publisherOnly,int outside,int quality,decimal hype,
            ReleaseCycle cycle,decimal factor)
        {
            decimal schedule=cycle switch {ReleaseCycle.Weekly=>1,ReleaseCycle.Biweekly=>1.5m,_=>3};
            return (Math.Min(series,factor*series),
                Math.Min(publisherOnly,publisherOnly*(.007m*quality+.003m*hype)*factor),
                Math.Min(outside,Math.Min(outside,.05m*(readers-series))*(.007m*hype+.003m*quality)*schedule*factor));
        }

        int Buyers(MangaTitle t,CompanyLedger book,int quality,decimal difficulty)
        {
            var l=t.ledger;
            decimal total=0;
            int audience=0;
            decimal hype=(decimal)t.popularity;
            bool player=t.publisherId==game.Player.id;
            decimal factor=difficulty*(player && t.genre==game.Settings.secondaryGenre ? 1.05m : 1m);
            for (int i=0;i<8;i++)
            {
                int k=8*(int)t.genre+i, j=3*i;
                int n=LaunchMarket.Groups[k], s=Math.Min(n,l.fans[i]), p=Math.Min(n,book.followers[k]);
                int overlap=Math.Clamp(l.both[i],Math.Max(0,s+p-n),Math.Min(s,p));
                int u=LaunchMarket.Target[k] ? p-overlap : 0, o=LaunchMarket.Target[k] ? n-s-u : 0;
                limits[j]=s; limits[j+1]=u; limits[j+2]=o;
                (demand[j],demand[j+1],demand[j+2])=DemandForGroup(n,s,u,o,quality,hype,t.cycle,factor);
                total+=demand[j]+demand[j+1]+demand[j+2];
                audience+=s+u+o;
            }
            decimal extra=player && t.genre==game.Settings.mainGenre && audience>total ?
                Math.Min(1,.10m*total/(audience-total)) : 0;
            l.lastLate=LateIntervals(t.lastReleaseWeek,l.expected,t.Weeks);
            decimal late=1-.1m*l.lastLate, running=0;
            int settled=0;
            for (int j=0;j<24;j++)
            {
                running+=(demand[j]+extra*(limits[j]-demand[j]))*late;
                int next=(int)decimal.Round(running,0,MidpointRounding.AwayFromZero);
                buyers[j]=next-settled;
                settled=next;
            }
            return settled;
        }

        internal void Sell(MangaTitle t,double prior)
        {
            var l=t.ledger;
            if (l==null) throw new InvalidOperationException("Missing release agreement.");
            var p=Owner(t.publisherId);
            var a=game.Publishing.Artist(t);
            var book=books[p.id];
            int q=t.scores[^1], offset=(int)t.genre*8;
            decimal difficulty=p.IsPlayer ? (decimal)game.PlayerRules.Audience : 1;
            int sold=Buyers(t,book,q,difficulty);
            l.expected=t.dueWeek;
            l.lastCopies=sold;
            l.weekly[(t.lastReleaseWeek-1)%96]=sold;
            l.copies+=sold;
            l.yearCopies+=sold;
            long cash=sold*(l.direct ? 100L : 50L);
            l.lastRevenue=cash;
            l.revenue+=cash;
            p.cashCents+=cash;
            book.current.sales+=cash;
            book.current.copies+=sold;
            book.byGenre[(int)t.genre]+=sold;
            book.weekly[(t.lastReleaseWeek-1)%12]+=sold;
            Data.month.Add(new ReleaseEntry {title=t.id,copies=sold,revenue=cash});
            if (p.IsPlayer)
            {
                book.current.IncludeChapter(t.id,t.scores.Count,q);
                if (t.cycle!=ReleaseCycle.OneShot && t.ChaptersInArc==t.Arc.length)
                    book.current.IncludeArc(t.id,t.arcs.Count,t.ArcQuality);
            }
            decimal conversion=.02m*q/80*(l.direct ? 1 : 1.15m)*difficulty*
                (1+new PublisherSpecialty(game.Settings,p,t.genre).FanBonus);
            double loss=LossRate(a.tier,q,prior,t.ChaptersInArc>1 && t.cycle!=ReleaseCycle.OneShot);
            int lost=Round(l.seriesFans*loss);
            decimal raw=0;
            double removed=0;
            l.lastGain=l.lastLoss=l.lastPublisherGain=0;
            for (int i=0;i<8;i++)
            {
                int fromPublisher=buyers[i*3+1], available=fromPublisher+buyers[i*3+2];
                raw+=Math.Min(Math.Max(0,LaunchMarket.Groups[offset+i]-l.fans[i]),Math.Min(available,available*conversion));
                int gain=(int)decimal.Round(raw,0,MidpointRounding.AwayFromZero)-l.lastGain;
                int known=available==0 ? 0 : Round((double)gain*fromPublisher/available);
                removed+=lost*(double)l.fans[i]/Math.Max(1,l.seriesFans);
                int drop=Round(removed)-l.lastLoss;
                l.both[i]-=Round((double)drop*l.both[i]/Math.Max(1,l.fans[i]));
                l.fans[i]+=gain-drop;
                l.both[i]=Math.Min(book.followers[offset+i],l.both[i]+known);
                eligible[i]=gain-known;
                l.arcEligible[i]=Math.Min(l.fans[i]-l.both[i],l.arcEligible[i]+eligible[i]);
                l.lastGain+=gain;
                l.lastLoss+=drop;
            }
            l.seriesFans+=l.lastGain-l.lastLoss;
            l.grossFans+=l.lastGain;
            if (p.IsPlayer) book.current.seriesChange+=l.lastGain-l.lastLoss;
            a.fans+=Round(l.lastGain*Math.Min(.35,.05*(1+Band(t.Overall))));
            ConvertFans(t,book,eligible,ChapterRate[Band(q)]);
            if (t.ChaptersInArc==t.Arc.length && t.cycle!=ReleaseCycle.OneShot)
            {
                if (t.ArcQuality>=60) ConvertFans(t,book,l.arcEligible,ChapterRate[Band(t.ArcQuality)]);
                Array.Clear(l.arcEligible,0,8);
            }
            p.fans+=l.lastPublisherGain;
            t.launchPreview=(sold,l.lastGain);
            if (t.cycle==ReleaseCycle.OneShot && q>=60) l.qualified=true;
        }

        static void ConvertFans(MangaTitle t,CompanyLedger b,int[] source,double rate)
        {
            double amount=0;
            int applied=0;
            var l=t.ledger;
            for (int i=0;i<8;i++)
            {
                int k=(int)t.genre*8+i;
                amount+=Math.Min(source[i]*rate,Math.Max(0,LaunchMarket.Groups[k]-b.followers[k]));
                int delta=Round(amount)-applied;
                b.followers[k]+=delta;
                l.credit[i]+=delta;
                l.both[i]+=delta;
                l.arcEligible[i]=Math.Max(0,l.arcEligible[i]-delta);
                l.lastPublisherGain+=delta;
                applied+=delta;
            }
        }

        void RankReleases()
        {
            if (Data.month.Count==0) return;
            Data.month.Sort((x,y)=>y.copies.CompareTo(x.copies));
            int cutoff=Data.month[(Data.month.Count-1)/4].copies;
            var sold=new Dictionary<string,TitleSales>();
            foreach (var r in Data.month)
            {
                var t=titles[r.title];
                // Count only this four-week month, including releases from companies that closed.
                Player.current.marketCopies+=r.copies;
                if (t.publisherId==game.Player.id) Accumulate(sold,t.id,r.copies,r.revenue);
                if (r.copies>=cutoff && t.cycle==ReleaseCycle.OneShot) t.ledger.qualified=true;
            }
            if (sold.Count>0) Player.current.byTitle=RankTitles(sold);
            Data.month.Clear();
        }

        void Archive(MangaTitle t,string status)
        {
            var l=t.ledger;
            if (!string.IsNullOrEmpty(l.ending)) return;
            l.ending=status;
            double rate=status=="Canceled" ? .70 : status=="Discontinued" ? .30 : 0;
            var book=books[t.publisherId];
            double total=0;
            int applied=0;
            for (int i=0;i<8;i++)
            {
                int k=(int)t.genre*8+i;
                total+=rate*l.credit[i];
                int loss=Math.Min(book.followers[k],Round(total)-applied);
                applied+=loss;
                book.followers[k]-=loss;
                l.credit[i]-=loss;
                l.both[i]=Math.Min(l.both[i],book.followers[k]);
            }
            Owner(t.publisherId).fans-=applied;
        }

        void Inactivity()
        {
            foreach (var b in Data.books)
            {
                var owner=Owner(b.publisher);
                int active=0;
                foreach (var id in b.active)
                    active|=1<<(int)titles[id].genre;
                for (int k=0;k<48;k+=2)
                {
                    if ((active&(1<<(k/8)))!=0 && (LaunchMarket.Target[k] || LaunchMarket.Target[k+1])) continue;
                    int sum=b.followers[k]+b.followers[k+1];
                    int total=Round(sum*.01);
                    if (total==0) continue;
                    int first=Round((double)b.followers[k]*total/sum);
                    b.followers[k]-=first;
                    b.followers[k+1]-=total-first;
                    owner.fans-=total;
                    foreach (var id in b.active)
                    {
                        var t=titles[id];
                        if ((int)t.genre!=k/8) continue;
                        for (int i=k%8;i<k%8+2;i++)
                        {
                            var l=t.ledger;
                            l.credit[i]=Round(l.credit[i]*(1-total/(double)sum));
                            l.both[i]=Math.Min(b.followers[k/8*8+i],Round(l.both[i]*(1-total/(double)sum)));
                        }
                    }
                }
            }
        }
    }
}
