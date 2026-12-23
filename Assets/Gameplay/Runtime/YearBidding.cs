using System;
using System.Linq;
using MyMangaPublisher.Contracts;

namespace MyMangaPublisher.Gameplay
{
    public sealed partial class FirstYear
    {
        void AdvanceContest(Agreement d,MangaTitle t)
        {
            if (d.kind==ContractKind.OneShot || Data.inbox.Exists(x=>x.artist==d.artist)) return;
            var o=new Opportunity { name=t.name+" II",artist=d.artist,genre=t.genre,topic=t.topic,second=t.secondTopic,
                presenter=t.editorId,source=t.id,contest=true,advance=true,accepted=Week+1,target=StoryRules.StoryTarget(rng) };
            Prepare(o);
            AddCompetitors(o);
            if (o.bids.Count==0) { Clear(o); return; }
            var owner=Owner(d.publisher);
            var incumbent=game.Market.Staff(owner).FirstOrDefault(e=>Free(e)>0 && CanWork(e) &&
                (owner.IsPlayer || e.mainGenre==o.genre));
            if (incumbent!=null && (!owner.IsPlayer || Data.chapterDeals))
            {
                var b=AddBid(o,incumbent,ContractKind.PerChapter,ReleaseCycle.Weekly);
                b.initial=b.ask;
                if (owner.IsPlayer) Data.notice="A rival bid is open. Check your inbox to counter.";
            }
        }

        void AddCompetitors(Opportunity o)
        {
            var a=Author(o.artist);
            if (o.tier<4 && !titles.Values.OrderByDescending(x=>x.ledger.yearCopies).Take(10)
                .Any(t=>t.artistId==a.id && t.ledger.yearCopies>0)) return;
            foreach (var book in Data.books)
            {
                var p=Owner(book.publisher);
                if (book.closed || p.IsPlayer || p.tier<a.PreferredPrestige ||
                    o.advance && Title(o.source).publisherId==p.id) continue;
                var e=game.Rivals.Staff(p,o.genre,false);
                if (e==null || p.cashCents<100 || rng.Next(100)>=10*o.tier+5*p.tier) continue;
                if (string.IsNullOrEmpty(e.employer)) game.Employ(e,p);
                var bid=AddBid(o,e,ContractKind.PerChapter,ReleaseCycle.Weekly);
                int scout=game.Market.Staff(p).Max(x=>x.Rating(Skill.Scouting));
                double target=rng.Range(75*scout,10000)/100d;
                bid.initial=Money(bid.price*(target+100+(o.primary==bid.kind ? 0 : o.alternate==bid.kind ? 25 : 65))/200);
            }
        }

        void RoundOfBids(Opportunity o,bool last)
        {
            var a=Author(o.artist);
            Offer leader=null;
            float relation=0;
            int ties=0;
            foreach (var b in o.bids.ToArray())
            {
                var p=Owner(b.publisher);
                if (!Valid(b)) { RemoveBid(o,b); continue; }
                if (b.player && !b.submitted) continue;
                if (!b.player)
                {
                    double raise=p.style switch { PublisherStyle.Safe=>.05,PublisherStyle.Niche=>.1,
                        PublisherStyle.TrendChaser=>.15,_=>.20 };
                    b.price=Math.Min(p.cashCents,Money(b.initial*(1+raise*o.round)));
                    if (b.price<=0) { RemoveBid(o,b); continue; }
                    b.score=ScoreBid(o,b);
                    b.attempts++;
                    if (b.score<=-100) { RemoveBid(o,b); game.Relations.Change(a,p,-10); continue; }
                }
                b.submitted=false;
                if (b.score<70) continue;
                float r=game.Relations.Score(a,p);
                if (leader!=null)
                {
                    if (b.score<leader.score || b.score==leader.score && r<relation) continue;
                    if (b.score==leader.score && r==relation)
                    {
                        if (rng.Next(++ties)!=0) continue;
                    }
                    else ties=1;
                }
                else ties=1;
                leader=b;
                relation=r;
            }
            o.round++;
            int chance=leader==null ? 0 : leader.score>=100 ? 100 : leader.score>=90 ? 50 : leader.score>=80 ? 40 : 30;
            if (leader!=null && (chance==100 || rng.Next(100)<chance))
            {
                if (o.advance)
                {
                    foreach (var b in o.bids.Where(x=>x!=leader).ToArray()) RemoveBid(o,b);
                    o.pending=true;
                }
                else Sign(o,leader);
                return;
            }
            if (o.round>=3 || last || o.bids.Count==0)
            {
                Clear(o);
                if (!o.advance) a.freeAfter=Week+4;
            }
        }

        void ResolveOpportunities()
        {
            foreach (var o in Data.inbox.ToArray())
            {
                if (o.pending) continue;
                if (o.signed)
                {
                    var b=o.PlayerBid;
                    if (!NeedsResearch(o))
                    {
                        if (Valid(b)) Activate(o,b);
                        else if (!Staff(b.editor).paidLeave) Log("Restore the reserved editor’s workstation to start "+o.name);
                    }
                    else if (Week>=o.accepted+3 || Week>=o.accepted+1 && (!Known(o.topic) || !Known(o.second)))
                    {
                        if (!o.salaryCovered)
                        {
                            Spend((b.price+2)/5);
                            game.Relations.Change(Author(o.artist),game.Player,b.kind==ContractKind.OneShot ? -30 : -50);
                        }
                        Log("Research deadline missed. Dropped "+o.name);
                        Clear(o);
                    }
                }
                else if (o.contest)
                {
                    var current=o.advance ? Data.deals.Find(d=>d.artist==o.artist) : null;
                    RoundOfBids(o,current!=null && (current.paid+1>=current.term || Title(o.source).completed));
                }
                else if (o.invite && !Data.chapterDeals && Week>=o.expires)
                {
                    Log("Serialization hold expired. The one-shot stays in the catalog.");
                    Clear(o);
                }
            }
        }

        public int Analysis(ArcKind arc) => (uint)arc < 6 ? Data.analysis[(int)arc] : 0;

        public int ResearchLevel(string track) => track switch
        {
            "Assistants"=>Data.assistants, "Talent network"=>Data.talentNetwork,
            "Loan interest"=>Data.interestDiscount, "Contract costs"=>Data.contractDiscount,
            "Office equipment"=>Data.equipment+1, "Recruitment"=>Data.recruitment+1,
            _=>0
        };

        public (int rp,int cost) ProjectCost(string project)
        {
            int tier=game.Player.tier;
            if (string.IsNullOrEmpty(project)) return (0,0);
            if(project.StartsWith("Analysis ",StringComparison.Ordinal))
            {
                for(int i=0;i<6;i++)
                    if(project=="Analysis "+(ArcKind)i && Data.analysis[i]<Math.Min(3,tier))
                        return (200<<Data.analysis[i],0);
                return (0,0);
            }
            if(project is "Assistants" or "Talent network" or "Contract costs" or "Loan interest" or "Office equipment")
            {
                int next=ResearchLevel(project)+1;
                if(next>tier || next>5) return (0,0);
                if(project is "Contract costs" or "Loan interest" or "Office equipment" && next>1+Week/480)
                    return (0,0);
                return (next switch { 1=>200,2=>500,3=>900,4=>1400,_=>2000 },0);
            }
            if(project.StartsWith("Genre ",StringComparison.Ordinal) || project.StartsWith("Topic ",StringComparison.Ordinal))
            {
                for (int g=0;g<6;g++) if (project=="Genre "+(Genre)g && !Known((Genre)g)) return (200,30000);
                for (int i=0;i<StoryRules.Topics.Count;i++)
                    if (project=="Topic "+StoryRules.Topics[i] && !Known(i)) return (100,10000);
            }
            return project switch
            {
                "Chapter deals" when !Data.chapterDeals && game.Publishing.Catalog.Any(t=>t.cycle==ReleaseCycle.OneShot && t.scores.Count>0)=>(200,10000),
                "Two-year bank loans" when tier>=2 && !Data.twoYearLoans=>(500,25000),
                "Five-year bank loans" when tier>=4 && !Data.fiveYearLoans=>(1400,100000),
                "Per arc" when tier>=2 && !Data.arcs=>(500,25000),
                "Salary" when tier>=3 && !Data.salary=>(900,50000),
                "Whole title" when tier>=4 && !Data.whole=>(1400,100000),
                "Self-publish" when tier>=2 && !Data.selfPublishing=>(500,25000),
                "Second topic" when tier>=2 && !Data.secondTopics=>(500,25000),
                "Recruitment" when Data.recruitment<3 && tier>=Data.recruitment+2=>
                    (new[]{500,900,1400}[Data.recruitment],25000<<Data.recruitment),
                _=>(0,0)
            };
        }

        public bool Research(string project)
        {
            var (rp,cost)=ProjectCost(project);
            if (rp==0 || !string.IsNullOrEmpty(Data.project) || game.Player.cashCents<cost*100L) return false;
            Spend(cost*100L);
            Data.project=project;
            Data.researchTotal=rp;
            Data.researchLeft=rp;
            return true;
        }

        readonly System.Collections.Generic.List<(Employee worker, double points)> contributions = new();

        // Keep the same step boundaries on fast-forward. A skill earned this step affects the next one.
        internal void ResearchSteps(int steps)
        {
            if (steps<=0 || string.IsNullOrEmpty(Data.project)) return;
            contributions.Clear();
            foreach (var e in game.Employees.Values)
                if (e.role==Role.Researcher && e.employer==game.Player.id && CanWork(e))
                    contributions.Add((e,0));
            while (steps-- > 0)
            {
                double total=0;
                for (int i=0;i<contributions.Count;i++)
                {
                    var e=contributions[i].worker;
                    double points=e.Effective(Skill.Research)*(double)game.PlayerRules.Research*
                        (e.workplace?.ResearchFactor ?? 1)/ProductionPlan.ClockTicks;
                    contributions[i]=(e,points);
                    total+=points;
                }
                if (total<=0) return;
                double credited=Math.Min(total,Data.researchLeft);
                foreach (var (worker,points) in contributions)
                {
                    float xp=(float)(points/total*credited/10);
                    if (xp>0) worker.CreditSkill(Skill.Research,xp);
                }
                Data.researchLeft-=credited;
                if (Data.researchLeft<=1e-8) break;
            }
            if (Data.researchLeft>1e-8) return;
            for (int g=0;g<6;g++) if (Data.project=="Genre "+(Genre)g) Data.knownGenres|=1<<g;
            for (int i=0;i<StoryRules.Topics.Count;i++)
                if (Data.project=="Topic "+StoryRules.Topics[i]) Data.knownTopics|=1<<i;
            for(int i=0;i<6;i++)
                if(Data.project=="Analysis "+(ArcKind)i) Data.analysis[i]++;
            switch (Data.project)
            {
                case "Assistants": Data.assistants++; break;
                case "Talent network": Data.talentNetwork++; break;
                case "Contract costs": Data.contractDiscount++; break;
                case "Loan interest": Data.interestDiscount++; break;
                case "Office equipment": Data.equipment++; break;
                case "Chapter deals": Data.chapterDeals=true; break;
                case "Two-year bank loans": Data.twoYearLoans=true; break;
                case "Five-year bank loans": Data.fiveYearLoans=true; break;
                case "Per arc": Data.arcs=true; break;
                case "Salary": Data.salary=true; break;
                case "Whole title": Data.whole=true; break;
                case "Self-publish": Data.selfPublishing=true; break;
                case "Second topic": Data.secondTopics=true; break;
                case "Recruitment": Data.recruitment++; break;
            }
            Log("Completed "+Data.project);
            Data.project=null;
            Data.researchLeft=0;
            Data.researchTotal=0;
        }
    }
}
