using System;
using System.Collections.Generic;
using System.Linq;
using MyMangaPublisher.Contracts;

namespace MyMangaPublisher.Gameplay
{
    [Serializable]
    public sealed class Opportunity
    {
        public string id, name, artist, source, presenter, feedback;
        public Genre genre;
        public int topic, second=-1, projected, target, tier, percent, round, accepted, expires;
        public bool renewal, invite, contest, advance, pending, signed, salaryCovered, conclusion;
        public ContractKind primary, alternate;
        public List<Offer> bids=new();
        public Offer PlayerBid => bids.Find(b=>b.player);
    }

    [Serializable]
    public sealed class Offer
    {
        public string publisher,editor;
        public bool player,reserved,submitted;
        public ReleaseCycle cycle;
        public ContractKind kind;
        public int attempts, length, request;
        public long price, initial, ask;
        public double score;
    }

    public sealed partial class FirstYear
    {
        static readonly ContractKind[] FirstChoice={ContractKind.OneShot,ContractKind.PerChapter,
            ContractKind.Salary,ContractKind.PerArc,ContractKind.WholeTitle};
        static readonly ContractKind[] SecondChoice={ContractKind.PerChapter,ContractKind.Salary,
            ContractKind.PerChapter,ContractKind.Salary,ContractKind.PerArc};

        void Reserve(string editor,int change)
        {
            reservations.TryGetValue(editor,out int held);
            int count=held+change;
            if (count<0) throw new InvalidOperationException("Duplicate reservation release.");
            if (count==0) reservations.Remove(editor);
            else reservations[editor]=count;
        }

        void RemoveBid(Opportunity o,Offer bid)
        {
            if (!o.bids.Remove(bid)) return;
            if (bid.reserved) Reserve(bid.editor,-1);
        }

        void Clear(Opportunity o)
        {
            if (!opportunities.Remove(o.id)) return;
            Data.inbox.Remove(o);
            foreach (var bid in o.bids) if (bid.reserved) Reserve(bid.editor,-1);
            if (!o.renewal && !o.advance && !o.salaryCovered)
                game.Market.SetAvailable(Author(o.artist),true);
        }

        public bool Known(Genre g) => (Data.knownGenres&(1<<(int)g))!=0;
        public bool Known(int topic) => topic<0 || (Data.knownTopics&(1<<topic))!=0;
        bool NeedsResearch(Opportunity o) => !Known(o.genre) || !Known(o.topic) || !Known(o.second);
        public bool CanWork(Employee e) => !e.paidLeave &&
            (!Data.checkStations || e.employer!=game.Player.id || !string.IsNullOrEmpty(e.station));

        int Topic(Genre g,bool known,bool unrestricted,int exclude=-1)
        {
            var picks=new List<int>();
            for (int i=0;i<StoryRules.Topics.Count;i++)
                if (StoryRules.Allows(g,i) && i!=exclude && (unrestricted || Known(i)==known)) picks.Add(i);
            if (picks.Count==0 && !known && !unrestricted) return Topic(g,true,false,exclude);
            return picks.Count==0 ? -1 : picks[rng.Next(picks.Count)];
        }

        public static int Project(Employee e,Mangaka a,Genre g,int first,int second)
        {
            double fit=StoryRules.Fit(g,first,second,ArcKind.Beginning)/100d;
            double rate=ChapterProduction.LockedBase(a,g,fit);
            // Cancel just the stress term for the pitch. No mood changes or production draws.
            double points=ChapterProduction.TickPoints(rate,a,e,g,0,0,.002*a.stress);
            return ChapterProduction.Score(points*4*e.WeeklyTicks,ReleaseCycle.Monthly).Quality;
        }

        // Only the initial hire gets a guaranteed roll, before the first week elapses.
        internal void OpeningPitch(Employee editor)
        {
            if (Week==0 && Free(editor)>0) Scout(game.Player,editor,opening:true);
        }

        Opportunity Scout(Publisher p,Employee e,bool opening=false)
        {
            bool tutorial=p.IsPlayer && game.Settings.mode==RosterMode.TutorialDemo;
            bool starter=p.IsPlayer && opening;
            Genre g=e.mainGenre;
            if (starter) g=game.Settings.mainGenre;
            else if (p.IsPlayer)
            {
                bool known=tutorial || rng.Next(100)<80;
                var genres=Enum.GetValues(typeof(Genre)).Cast<Genre>().Where(x=>Known(x)==known).ToArray();
                g=genres.Length>0 ? genres[rng.Next(genres.Length)] : game.Settings.mainGenre;
            }
            var salary=Data.deals.Find(d=>d.publisher==p.id && string.IsNullOrEmpty(d.title) &&
                Author(d.artist).stress<20 && !Data.inbox.Exists(o=>o.artist==d.artist));
            bool knownTopic=starter || tutorial || rng.Next(100)<70;
            bool two=Data.secondTopics && p.IsPlayer && rng.Next(100)<30;
            bool otherKnown=tutorial || rng.Next(100)<70;
            var choices=new List<Mangaka>();
            if (salary!=null) choices.Add(Author(salary.artist));
            else
            {
                void FindArtists(Genre genre)
                {
                    for (int tier=1;tier<=p.tier;tier++)
                        foreach (var a in game.Market.AvailableMangaka(tier,genre))
                            if (a.PreferredPrestige<=p.tier && a.freeAfter<=Week) choices.Add(a);
                }
                FindArtists(g);
                if (starter && choices.Count==0)
                {
                    g=game.Settings.secondaryGenre;
                    FindArtists(g);
                    // A depleted specialty pool can still supply a debut in the studio's main genre.
                    if (choices.Count==0)
                    {
                        g=game.Settings.mainGenre;
                        foreach (Genre specialty in Enum.GetValues(typeof(Genre))) FindArtists(specialty);
                    }
                }
                if (choices.Count==0) return null;
                choices.Sort((x,y)=>x.RosterOrder.CompareTo(y.RosterOrder));
            }
            int tries=Math.Min(5,1+(int)(e.EffectiveScouting(g)/20))+(e.Has("Talent Scout") ? 2 : 0);
            Opportunity best=null;
            for (int i=0;i<tries;i++)
            {
                int first=Topic(g,knownTopic,!p.IsPlayer);
                if (first<0) continue;
                int second=two ? Topic(g,otherKnown,false,first) : -1;
                int pick=rng.Next(choices.Count);
                var a=choices[pick];
                if (choices.Count>1) choices.RemoveAt(pick);
                int score=Project(e,a,g,first,second);
                if (p.IsPlayer && Data.talentNetwork>0 && choices.Count>0 && salary==null &&
                    rng.Next(100)<10*Data.talentNetwork)
                {
                    int alternate=rng.Next(choices.Count);
                    var candidate=choices[alternate];
                    int other=Project(e,candidate,g,first,second);
                    if (other>score)
                    {
                        choices[alternate]=a;
                        a=candidate;
                        score=other;
                    }
                }
                if (best!=null && score<=best.projected) continue;
                best=new Opportunity { presenter=e.id,artist=a.id,genre=g,topic=first,second=second,projected=score,
                    salaryCovered=salary!=null, name=StoryRules.Topics[first]+" · "+a.name };
            }
            if (best==null) return null;
            Prepare(best);
            var kind=(p.IsPlayer && !Data.chapterDeals) || (!opening && best.primary==ContractKind.OneShot) ?
                ContractKind.OneShot : ContractKind.PerChapter;
            if (salary!=null) kind=ContractKind.Salary;
            AddBid(best,e,kind,kind==ContractKind.OneShot ? ReleaseCycle.OneShot : ReleaseCycle.Weekly);
            return best;
        }

        void Prepare(Opportunity o)
        {
            var a=Author(o.artist);
            int byFans=a.fans switch { <1000=>1,<10000=>2,<50000=>3,<200000=>4,_=>5 };
            int byQuality=a.lastQuality switch { <30=>1,<50=>2,<65=>3,<80=>4,_=>5 };
            o.tier=a.published ? (byFans+byQuality)/2 : 1;
            o.id=rng.NextId().ToString("N");
            o.percent=rng.Range(70,130);
            o.primary=FirstChoice[o.tier-1];
            o.alternate=SecondChoice[o.tier-1];
            if (rng.Next(100)>=70) (o.primary,o.alternate)=(o.alternate,o.primary);
            Data.inbox.Add(o);
            opportunities.Add(o.id,o);
            if (!o.renewal && !o.advance) game.Market.SetAvailable(a,false);
        }

        void OpeningTitles(Publisher p)
        {
            var staff=game.Market.Staff(p).ToArray();
            var b=books[p.id];
            b.openingTarget=(staff.Sum(e=>e.Slots)*(3+p.tier)+5)/10;
            foreach (var e in staff)
            {
                while (b.openingCount<b.openingTarget && Free(e)>0)
                {
                    var pitch=Scout(p,e,true);
                    if (pitch==null || !RivalSign(pitch)) break;
                    b.openingCount++;
                }
            }
        }

        bool RivalSign(Opportunity o)
        {
            var bid=o.bids[0];
            bid.price=bid.ask;
            bid.length=bid.request;
            if (Owner(bid.publisher).cashCents<WeeklyValue(bid)) { Clear(o); return false; }
            Activate(o,bid);
            return true;
        }

        void MonthlyPitches()
        {
            var staff=game.Employees.Values.Where(e=>e.role==Role.Editor && !string.IsNullOrEmpty(e.employer))
                .OrderBy(e=>e.RosterOrder).ToArray();
            foreach (var e in staff)
            {
                if (!CanWork(e) || Free(e)==0 || rng.Next(e.Slots)>=Free(e)) continue;
                var p=Owner(e.employer);
                var o=Scout(p,e);
                if (o==null) continue;
                if (!p.IsPlayer) RivalSign(o);
                else
                {
                    e.CreditSkill(Skill.Scouting,10);
                    Log($"New {o.genre} pitch from {e.name}.");
                }
            }
        }

        public void Decline(Opportunity o)
        {
            if (!opportunities.ContainsKey(o.id) || o.signed || o.pending) return;
            if (o.contest)
            {
                if (o.PlayerBid!=null) RemoveBid(o,o.PlayerBid);
                if (o.bids.Count==0) Clear(o);
                return;
            }
            var a=Author(o.artist);
            Clear(o);
            if (o.renewal) { Discontinue(titles[o.source]); return; }
            if (o.invite) { a.freeAfter=Week+4; return; }
            if (Data.previousArtists.Contains(a.id)) game.Relations.Change(a,game.Player,-10);
            if (o.salaryCovered) return;
            foreach (var book in Data.books)
            {
                var p=Owner(book.publisher);
                if (p.IsPlayer || book.closed || p.tier<a.PreferredPrestige) continue;
                var e=game.Rivals.Staff(p,o.genre,false);
                if (e==null || Project(e,a,o.genre,o.topic,o.second)<Standards[p.tier-1]) continue;
                if (string.IsNullOrEmpty(e.employer)) game.Employ(e,p);
                o.bids.Clear();
                Prepare(o);
                AddBid(o,e,ContractKind.PerChapter,ReleaseCycle.Weekly);
                RivalSign(o);
                break;
            }
        }

        public bool Approach(MangaTitle t,Employee e,bool invitation=false)
        {
            if (t==null || t.publisherId!=game.Player.id || !t.completed || !titles.ContainsKey(t.id) ||
                !Data.chapterDeals && !invitation || e==null || e.employer!=game.Player.id || e.role!=Role.Editor ||
                !CanWork(e) || Free(e)==0 || invitation && (!t.ledger.qualified || t.ledger.invited)) return false;
            var a=game.Publishing.Artist(t);
            if (game.Publishing.Busy(a) || a.freeAfter>Week || game.Relations.Score(a,game.Player)<=0) return false;
            var o=new Opportunity { artist=a.id,presenter=e.id,source=t.id,genre=t.genre,topic=t.topic,second=t.secondTopic,
                name=t.name,accepted=Week+1,invite=invitation,contest=!invitation,expires=Week+2,target=t.target };
            Prepare(o);
            // Only an invitation is incoming mail. A manual bid was initiated by the player.
            AddBid(o,e,ContractKind.PerChapter,ReleaseCycle.Weekly,incoming:invitation);
            if (invitation) t.ledger.invited=true;
            else AddCompetitors(o);
            return true;
        }

        void InviteQualified()
        {
            foreach (var t in game.Publishing.Catalog)
            {
                if (!t.ledger.qualified || t.ledger.invited || t.ledger.ending!="Completed") continue;
                var e=game.Market.Staff(game.Player).FirstOrDefault(x=>Free(x)>0 && CanWork(x));
                if (e==null) return;
                if (Approach(t,e,true)) Log("Serialization invitation for "+t.name);
            }
        }
    }
}
