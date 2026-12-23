using System;

namespace MyMangaPublisher.Gameplay
{
    public sealed partial class FirstYear
    {
        public MangaTitle PendingBreak => Data.breakRequests.Count==0 ? null : Title(Data.breakRequests[0]);

        public static int BreakChance(float stress) =>
            stress>=100 ? 100 : stress>=90 ? 50 : stress>=80 ? 30 : stress>=70 ? 15 : 0;

        // Active player series have one artist each. Store the result before the monthly autosave.
        void CheckBreakRequests()
        {
            foreach (var t in game.Publishing.Active)
            {
                if (t.cycle==ReleaseCycle.OneShot || t.startWeek>Week || t.burnout) continue;
                var artist=game.Publishing.Artist(t);
                int chance=BreakChance(artist.stress);
                if (chance==100)
                {
                    t.burnout=true;
                    if (!t.vacant) game.Relations.Change(game.Publishing.Editor(t),artist,-5);
                    continue;
                }
                if (chance==0 || t.vacant || t.workedWeek!=Week || game.Publishing.Editor(t).paidLeave) continue;
                if (rng.Next(100)<chance) Data.breakRequests.Add(t.id);
            }
        }

        public static int BreakFanLoss(MangaTitle title) => Round(title.ledger.seriesFans*.02);

        public bool DecideBreak(MangaTitle title,bool approve)
        {
            if (title==null || title!=PendingBreak) return false;
            Data.breakRequests.RemoveAt(0);
            var artist=game.Publishing.Artist(title);
            if (approve)
            {
                title.approvedBreak=true;
                int loss=BreakFanLoss(title);
                RemoveSeriesFans(title.ledger,loss);
                Player.last.seriesChange-=loss;
                game.Relations.Change(artist,game.Player,5);
                RecordDecision($"{artist.name}    •    1 week off    •    {title.name}    •    {(-loss):+#,0;−#,0;0} series {(loss==1 ? "fan" : "fans")}");
            }
            else
            {
                title.illnessRiskThrough=Week+4;
                artist.stress=Math.Min(100,artist.stress+5);
                game.Relations.Change(artist,game.Player,-10);
                if (artist.stress>=100)
                {
                    title.burnout=true;
                    game.Relations.Change(game.Publishing.Editor(title),artist,-5);
                }
                RecordDecision($"{artist.name}    •    Break denied    •    "+(title.burnout ? "Burnout" : "Illness risk ↑    4 weeks"));
            }
            return true;
        }

        void RecordDecision(string message)
        {
            cachedYear=null;
            Log(message,false);
            Player.last.AddNotice(message);
        }

        // Remove one rounded total across demographic groups. Publisher followers are unchanged.
        static void RemoveSeriesFans(TitleLedger l,int loss)
        {
            if (loss==0) return;
            int cumulative=0,removed=0;
            for (int i=0;i<l.fans.Length;i++)
            {
                int before=l.fans[i];
                cumulative+=before;
                int target=Round((double)cumulative*loss/l.seriesFans);
                int drop=target-removed;
                removed=target;
                if (drop==0) continue;
                l.fans[i]-=drop;
                l.both[i]-=Round((double)drop*l.both[i]/before);
                l.arcEligible[i]=Math.Min(l.arcEligible[i],l.fans[i]-l.both[i]);
            }
            l.seriesFans-=removed;
        }
    }
}
