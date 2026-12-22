using System;
using System.Linq;
using MyMangaPublisher.Contracts;

namespace MyMangaPublisher.Gameplay
{
    [Serializable]
    public sealed class Agreement
    {
        public string publisher,artist,title;
        public ContractKind kind;
        public int start,paid,term,interval,coveredArc;
        public long price,totalPaid;
        public bool checkedBids;
        public PaymentPlan Plan => kind switch
        {
            ContractKind.OneShot=>PaymentPlan.OneShot(price),
            ContractKind.Salary=>PaymentPlan.Salary(price,term),
            ContractKind.PerArc=>PaymentPlan.Arc(price,interval,term/interval),
            ContractKind.WholeTitle=>PaymentPlan.WholeTitle(price,interval),
            _=>PaymentPlan.Chapters(price,interval,Math.Max(1,term/interval))
        };
        public long Forecast(int weeks) => Plan.CentsFor(paid,Math.Max(0,Math.Min(weeks,term-paid)));
    }

    public sealed partial class FirstYear
    {
        public bool Unlocked(ContractKind kind) => kind switch
        {
            ContractKind.OneShot=>true, ContractKind.PerChapter=>Data.chapterDeals,
            ContractKind.Salary=>Data.salary, ContractKind.WholeTitle=>Data.whole, ContractKind.PerArc=>Data.arcs,_=>false
        };

        Offer AddBid(Opportunity o,Employee e,ContractKind kind,ReleaseCycle cycle)
        {
            var b=new Offer { editor=e.id,publisher=e.employer,player=e.employer==game.Player.id,reserved=!o.renewal };
            if (b.reserved)
            {
                if (Free(e)==0) throw new InvalidOperationException("No editor slot.");
                Reserve(e.id,1);
            }
            o.bids.Add(b);
            Quote(o,b,kind,cycle);
            return b;
        }

        static long Money(double cents) => Math.Max(1,(long)Math.Round(cents,MidpointRounding.AwayFromZero));
        static long WeeklyValue(Offer b) => Money((double)b.price/(b.length*ChapterProduction.Weeks(b.cycle)));

        void Quote(Opportunity o,Offer b,ContractKind kind,ReleaseCycle cycle)
        {
            var e=Staff(b.editor);
            var a=Author(o.artist);
            b.kind=kind;
            b.cycle=cycle;
            int interval=ChapterProduction.Weeks(cycle);
            int chapters=Math.Max(1,o.target);
            int arc=StoryRules.Range(ArcKind.Beginning,cycle).min;
            if (o.renewal)
            {
                var t=Title(o.source);
                arc=Math.Max(1,t.Arc.length-t.ChaptersInArc);
                chapters=Math.Max(arc,t.target-t.scores.Count);
            }
            double annual=a.skills.Average()*100000d*(1-.002*e.Rating(Skill.Negotiation)-(e.Has("Smooth Talker") ? .05 : 0));
            if (b.player) annual*=(double)game.PlayerRules.Cost*(1-.02*Data.contractDiscount);
            b.request=kind switch {
                ContractKind.OneShot=>1, ContractKind.PerArc=>arc, ContractKind.WholeTitle=>1,
                _=>Math.Max(1,(int)Math.Ceiling(chapters*o.percent/100d*(kind==ContractKind.Salary ? interval : 1)))
            };
            double unit=annual/48*(kind==ContractKind.Salary ? 1 : interval);
            b.ask=Money(unit*b.request*(kind switch {
                ContractKind.OneShot=>2,ContractKind.PerArc=>.95,ContractKind.WholeTitle=>.90,_=>1 }));
            // Reopening a draft or switching types uses the same estimate fractions.
            double error=Math.Max(0,.5-.005*e.Rating(Skill.Negotiation));
            var estimate=new GameRandom(Guid.Parse(o.id).GetHashCode()^e.Id.GetHashCode());
            double lo=1-error*estimate.Next(10001)/10000,hi=1+error*estimate.Next(10001)/10000;
            b.low=Math.Max(1,(long)Math.Ceiling(b.ask*lo));
            b.high=(long)Math.Floor(b.ask*hi);
            b.lowTerm=(int)Math.Ceiling(b.request*lo);
            b.highTerm=(int)Math.Floor(b.request*hi);
            b.price=b.low+(long)((b.high-b.low)*estimate.Next(10001)/10000d);
            b.length=kind is ContractKind.Salary or ContractKind.PerChapter ? estimate.Range(b.lowTerm,b.highTerm) : b.request;
        }

        public void AcceptPitch(Opportunity o)
        {
            if (!opportunities.ContainsKey(o.id) || o.PlayerBid==null || o.accepted>0) return;
            o.accepted=Week+1;
            if (string.IsNullOrWhiteSpace(o.name)) o.name=StoryRules.Topics[o.topic];
            if (o.target==0) o.target=StoryRules.StoryTarget(rng);
            var b=o.PlayerBid;
            Quote(o,b,b.kind,b.cycle);
            if (o.salaryCovered) Sign(o,b);
        }

        public void ReviewConclusion(Opportunity o,bool proceed)
        {
            if (!opportunities.ContainsKey(o.id) || !o.conclusion || !o.renewal) return;
            if (proceed) Activate(o,o.bids[0]);
            else { Clear(o); Discontinue(Title(o.source)); }
        }

        public bool SetTerms(Opportunity o,ContractKind kind,ReleaseCycle cycle)
        {
            var b=o.PlayerBid;
            if (!opportunities.ContainsKey(o.id) || b==null || b.submitted || o.signed || !Unlocked(kind) ||
                !Enum.IsDefined(typeof(ReleaseCycle),cycle) || (kind==ContractKind.OneShot)!=(cycle==ReleaseCycle.OneShot) ||
                (o.renewal || o.invite || o.contest) && kind==ContractKind.OneShot ||
                o.renewal && b.cycle!=cycle) return false;
            Quote(o,b,kind,cycle);
            return true;
        }

        public static double Acceptance(long price,long ask,int length,int request,int preferencePenalty,int attempts)
        {
            if (price<0 || ask<=0 || length<=0 || request<=0) throw new ArgumentOutOfRangeException();
            return 200d*price*request/(ask*(double)length)-100-preferencePenalty-
                25d*Math.Abs(length-request)/request-15*attempts;
        }

        double ScoreBid(Opportunity o,Offer b)
        {
            int penalty=b.kind==o.primary ? 0 : b.kind==o.alternate ? 25 : 65;
            double score=Acceptance(b.price,b.ask,b.length,b.request,penalty,b.attempts);
            var a=Author(o.artist);
            var p=Owner(b.publisher);
            if (o.renewal)
                score+=game.Relations.Score(a,p) switch { <10=>-40,<20=>-25,<30=>-10,<50=>0,<70=>5,<90=>10,_=>15 };
            if (o.contest) score+=20*Math.Sign(p.tier-a.PreferredPrestige);
            return Math.Max(-100,score);
        }

        public bool Submit(Opportunity o,long cents,int length)
        {
            var b=o.PlayerBid;
            if (!opportunities.ContainsKey(o.id) || b==null || b.submitted || o.signed || o.pending ||
                b.attempts>=3 || !Unlocked(b.kind) || o.accepted==0 || cents<0 || cents>100000000000L ||
                length<1 || length>100000 || b.kind is not (ContractKind.PerChapter or ContractKind.Salary) && length!=b.request ||
                !Valid(b) || o.renewal && Title(o.source).NeedsArc) return false;
            var a=Author(o.artist);
            if ((o.renewal || o.contest && !o.advance || o.invite) && game.Relations.Score(a,game.Player)<=0) return false;
            b.price=cents; b.length=length;
            b.score=ScoreBid(o,b);
            b.attempts++;
            o.feedback=$"Offer declined. Score {b.score:0.0}. {3-b.attempts} offers left.";
            if (b.score<=-100) game.Relations.Change(a,game.Player,-10);
            if (o.contest)
            {
                if (b.score<=-100) Decline(o);
                else
                {
                    b.submitted=true;
                    o.feedback="Bid submitted. Waiting for the weekly decision.";
                }
                return true;
            }
            if (b.score>=100 || b.attempts<3 && b.score>0 && rng.Next(1000000)<b.score*10000)
                Sign(o,b);
            else if (b.attempts==3 || b.score<=-100)
            {
                Log("Negotiation closed. "+o.feedback);
                if (o.renewal || o.invite) Decline(o);
                else Clear(o);
            }
            return true;
        }

        bool Valid(Offer b)
        {
            var e=Staff(b.editor);
            if (e.employer!=b.publisher || !CanWork(e)) return false;
            return !b.reserved || game.Publishing.Assigned(e)+game.Rivals.Assigned(e)+Reserved(e)<=e.Slots;
        }

        void Sign(Opportunity o,Offer b)
        {
            if (b.player) o.feedback="Offer accepted.";
            if (b.player && !o.renewal && NeedsResearch(o))
            {
                o.signed=true;
                o.accepted=Week+1;
                Log("Agreement held for research. Topics due in two weeks, genre in four.");
            }
            else Activate(o,b);
        }

        void Activate(Opportunity o,Offer b)
        {
            var p=Owner(b.publisher);
            var a=Author(o.artist);
            var e=Staff(b.editor);
            Clear(o);
            int first=Week+1+(game.Publishing.CurrentTick>0 ? 1 : 0);
            MangaTitle t;
            if (o.renewal)
            {
                t=Title(o.source);
                if (!o.conclusion) game.Relations.Change(a,p,3);
            }
            else
            {
                game.Market.SetAvailable(a,true);
                var length=StoryRules.Range(ArcKind.Beginning,b.cycle).min;
                if (p.IsPlayer)
                {
                    t=game.Publishing.Start(o.name,e,a,o.genre,o.topic,o.second,b.cycle,length,first);
                    if (!Data.previousArtists.Contains(a.id)) Data.previousArtists.Add(a.id);
                }
                else
                {
                    t=game.Rivals.Start(o.name,e,a,o.genre,o.topic,o.second,b.cycle,first);
                    game.Relations.SignedTitle(a,p);
                }
                if (o.target>0) t.target=o.target;
                t.ledger=new TitleLedger { expected=t.dueWeek };
                books[p.id].active.Add(t.id);
                titles.Add(t.id,t);
            }
            if (o.salaryCovered)
            {
                Data.deals.Find(x=>x.artist==a.id && x.kind==ContractKind.Salary).title=t.id;
                return;
            }
            long unit=b.kind switch { ContractKind.Salary=>Money(48d*b.price/b.length),
                ContractKind.PerChapter=>Money((double)b.price/b.length), _=>b.price };
            int term=b.kind switch { ContractKind.Salary=>b.length,ContractKind.WholeTitle=>int.MaxValue,
                ContractKind.PerArc=>Math.Max(1,t.Arc.length-t.ChaptersInArc)*t.Weeks,_=>b.length*t.Weeks };
            Data.deals.Add(new Agreement { publisher=p.id,artist=a.id,title=t.id,kind=b.kind,price=unit,
                start=first,interval=t.Weeks,term=term,coveredArc=t.arcs.Count });
            int bonus=(int)Math.Min(10,Math.Floor((b.price*(double)b.request/(b.ask*(double)b.length)-1)*20+1e-8));
            if (bonus>0) game.Relations.Change(a,p,bonus);
            if (p.IsPlayer) Log($"{t.name} signed. {b.kind} starts week {first}.");
        }

        void Discontinue(MangaTitle t)
        {
            if (t.completed) return;
            var p=Owner(t.publisherId);
            if (p.IsPlayer) game.Publishing.Stop(t); else game.Rivals.Stop(t);
            books[p.id].active.Remove(t.id);
            Archive(t,"Discontinued");
        }

        public long CancellationCost(Agreement d)
        {
            int remaining=d.term-d.paid;
            if (d.kind==ContractKind.WholeTitle)
            {
                var t=Title(d.title);
                remaining=Math.Max(0,(t.Arc.length-t.ChaptersInArc)*t.Weeks-t.workWeeks);
            }
            return (d.Forecast(remaining)+2)/5;
        }

        public bool Cancel(Agreement d)
        {
            if (!Data.deals.Contains(d) || d.publisher!=game.Player.id) return false;
            Spend(CancellationCost(d));
            Terminate(d,true);
            return true;
        }

        void Terminate(Agreement d,bool cancel)
        {
            Data.deals.Remove(d);
            var a=Author(d.artist);
            foreach (var o in Data.inbox.Where(x=>x.artist==a.id).ToArray()) Clear(o);
            if (string.IsNullOrEmpty(d.title))
            {
                game.Market.SetAvailable(a,true);
                if (cancel) game.Relations.Change(a,Owner(d.publisher),-30);
                return;
            }
            var t=Title(d.title);
            if (cancel)
            {
                game.Relations.Change(a,Owner(d.publisher),t.cycle!=ReleaseCycle.OneShot && t.Arc.kind!=ArcKind.Conclusion ? -50 : -30);
                Archive(t,"Canceled");
            }
            Discontinue(t);
        }

        void PayContracts()
        {
            // Newly activated agreements begin next week. Never charge a release twice.
            foreach (var d in Data.deals.ToArray())
            {
                if (d.start>Week) continue;
                var p=Owner(d.publisher);
                var a=Author(d.artist);
                var t=string.IsNullOrEmpty(d.title) ? null : Title(d.title);
                bool work=t!=null && t.workedWeek==Week;
                if (d.kind==ContractKind.Salary || work)
                {
                    long amount=d.Forecast(1);
                    p.cashCents-=amount;
                    books[p.id].current.installments+=amount;
                    d.totalPaid+=amount;
                    d.paid++;
                }
                if (t!=null && t.completed)
                {
                    Archive(t,"Completed");
                    books[p.id].active.Remove(t.id);
                    a.published=true;
                    a.lastQuality=t.Overall;
                    if (d.kind==ContractKind.Salary && d.paid<d.term)
                    {
                        d.title=null;
                        game.Market.SetAvailable(a,false);
                        continue;
                    }
                }
                if (t!=null && !t.completed && t.Arc.kind==ArcKind.Conclusion && (t.ChaptersInArc+t.workWeeks>0 || d.paid<d.term) &&
                    d.kind is ContractKind.PerChapter or ContractKind.Salary)
                    d.term=d.kind==ContractKind.Salary
                        ? Math.Max(d.term,d.paid+(t.Arc.length-t.ChaptersInArc)*t.Weeks-t.workWeeks)
                        : d.paid+(t.Arc.length-t.ChaptersInArc)*t.Weeks-t.workWeeks;
                bool expires=d.paid>=d.term || t!=null && t.completed;
                if (t!=null && !t.completed && !t.vacant && !d.checkedBids &&
                    (d.kind==ContractKind.WholeTitle ? t.Arc.kind==ArcKind.Conclusion : d.paid*10L>=d.term*9L))
                {
                    d.checkedBids=true;
                    if (!expires) AdvanceContest(d,t);
                }
                if (!expires) continue;
                Data.deals.Remove(d);
                game.Relations.Change(a,p,5);
                var contest=Data.inbox.Find(o=>o.artist==a.id && o.advance);
                if (contest!=null && !contest.pending) Clear(contest);
                var won=contest!=null && contest.pending ? contest : null;
                if (won!=null)
                {
                    if (t!=null && !t.completed) Discontinue(t);
                    won.advance=false;
                    var bid=won.bids[0];
                    if (Valid(bid) && Owner(bid.publisher).cashCents>=WeeklyValue(bid))
                        Activate(won,bid);
                    else Clear(won);
                    continue;
                }
                if (t==null)
                {
                    foreach (var o in Data.inbox.Where(x=>x.artist==a.id).ToArray()) Clear(o);
                    game.Market.SetAvailable(a,true);
                    continue;
                }
                if (t.completed) continue;
                if (t.vacant || game.Relations.Score(a,p)<=0) { Discontinue(t); continue; }
                var renewal=new Opportunity { artist=a.id,presenter=t.editorId,name=t.name,topic=t.topic,
                    second=t.secondTopic,source=t.id,genre=t.genre,target=t.target,renewal=true,accepted=Week+1 };
                Prepare(renewal);
                var terms=AddBid(renewal,Staff(t.editorId),d.kind,t.cycle);
                if (t.Arc.kind==ArcKind.Conclusion && d.kind is ContractKind.PerChapter or ContractKind.Salary)
                {
                    renewal.conclusion=true;
                    terms.length=t.Arc.length*(d.kind==ContractKind.Salary ? t.Weeks : 1);
                    terms.price=d.Plan.CentsFor(d.paid,t.Arc.length*t.Weeks);
                    terms.ask=terms.price;
                    terms.request=terms.length;
                    if (!p.IsPlayer) ReviewConclusion(renewal,true);
                }
                else if (!p.IsPlayer && !RivalSign(renewal)) Discontinue(t);
            }
        }
    }
}
