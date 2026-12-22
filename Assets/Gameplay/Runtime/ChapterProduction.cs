using System;

namespace MyMangaPublisher.Gameplay
{
    public readonly struct ChapterScore
    {
        public readonly double Raw, TargetPercent, ExactQuality, QualityFactor;
        public readonly int Quality;

        internal ChapterScore(double raw, double share, double exact, int quality, double qualityFactor)
        {
            Raw = raw; TargetPercent = share; ExactQuality = exact; Quality = quality;
            QualityFactor = qualityFactor;
        }
    }

    public static class ChapterProduction
    {
        // Story, Art, Characters, Dialogue, Paneling, Worldbuilding. Units are 1/40.
        static readonly int[,] Weights =
        {
            { 3,16,16, 1, 3, 1 }, // Kodomo
            {16, 3,16, 1, 1, 3 }, // Shonen
            { 3,16,16, 3, 1, 1 }, // Shojo
            {16, 3, 3,16, 1, 1 }, // Seinen
            {16, 3, 3,16, 1, 1 }, // Josei
            {16,16, 1, 3, 3, 1 }  // Gekiga
        };
        static readonly double[] PassionRates = { .25,.15,0,-.15,-.25 };

        public static double SkillWeight(Genre genre, ProductionSkill skill) => Weights[(int)genre,(int)skill]/40d;

        public static int Weeks(ReleaseCycle cycle) => cycle switch
        {
            ReleaseCycle.Weekly => 1, ReleaseCycle.Biweekly => 2,
            ReleaseCycle.Monthly or ReleaseCycle.OneShot => 4,
            _ => throw new ArgumentOutOfRangeException(nameof(cycle))
        };
        public static int Maximum(ReleaseCycle cycle) => Weeks(cycle) switch { 1=>150, 2=>270, _=>480 };

        public static double LockedBase(Mangaka artist, Genre genre, double fit)
        {
            int weighted = 0, penalties = 0;
            for (int i=0; i<6; i++)
            {
                int weight = Weights[(int)genre,i], skill = artist.skills[i];
                weighted += weight*skill;
                if ((weight==16 && skill<15) || (weight==3 && skill<10)) penalties++;
            }
            // Keep the fractional weights and fit in decimal until the arc base is stored.
            // Binary intermediates can turn 0.946 into 0.945999999999999 before a JSON round trip.
            decimal effective = weighted/40m;
            decimal points = effective < 10 ? .5m+.05m*effective : effective/10;
            return (double)(points*(1-.1m*penalties)*(decimal)fit);
        }

        public static int Overload(Employee editor, int assigned) =>
            Math.Max(0,assigned-editor.PenaltyFreeSlots);

        public const float StressRecovery = 2;
        public static float MoodRecovery(float supportSkill) => 2+.05f*supportSkill;

        public static double OverloadPenalty(int overload) => Math.Min(.50,.025*overload*(overload+1));

        public static double EditorModifier(int expertise) => Math.Clamp(.004*(expertise-50),-.20,.20);

        public static double TickPoints(double rate, Mangaka artist, Employee editor, Genre genre,
            int overload, double swing, double eventBonus = 0)
        {
            return ProductionPoints(rate,artist,editor,genre,overload,swing,eventBonus,1d);
        }

        // Influence scales the gap from perfect working conditions, never the editor's genre bonus.
        internal static double ProductionPoints(double rate, Mangaka artist, Employee editor, Genre genre,
            int overload, double swing, double eventBonus, double influence)
        {
            int g = (int)genre;
            double modifier = .0015*artist.expertise[g] - .002*influence*artist.stress
                + EditorModifier(editor.expertise[g]) - OverloadPenalty(overload)
                + swing + eventBonus;
            if (artist.Has("Perfectionist")) modifier += .10;
            if (artist.Has("Slapdash")) modifier -= .10;
            double inspiration = .25+.0075*artist.inspiration;
            double motivation = .25+.0075*artist.motivation;
            if (influence!=1d)
            {
                inspiration = 1d-(1d-inspiration)*influence;
                motivation = 1d-(1d-motivation)*influence;
            }
            return Math.Max(0,rate*inspiration*motivation*(1+modifier));
        }

        public static ChapterScore Score(double raw, ReleaseCycle cycle, double qualityFactor = 1d)
        {
            int target = Maximum(cycle);
            double x = Math.Clamp(raw*100/target,0,100);
            double quality = x switch
            {
                <20 => 3*x, <40 => 60+x-20, <60 => 80+(x-40)/2,
                <75 => 90+(x-60)/3, _ => 95+(x-75)/5
            };
            // A rival's release roll adjusts curve B before rounding. Raw points stay intact.
            quality = Math.Clamp(quality * qualityFactor, 0, 100);
            int whole = (int)Math.Round(quality, MidpointRounding.AwayFromZero);
            if (raw < target) whole = Math.Min(99, whole);
            return new ChapterScore(raw,x,quality,whole,qualityFactor);
        }

        public static float StressGain(Mangaka artist, Employee editor, Genre genre)
        {
            float delta = editor.Effective(Skill.Scheduling)-50;
            float amount = 1-delta*(delta<0 ? .002f : .004f);
            amount *= 1-.0015f*artist.expertise[(int)genre];
            if (artist.Has("Iron Will")) amount *= .75f;
            if (artist.Has("Volatile")) amount *= 1.25f;
            if (artist.Has("Perfectionist")) amount *= 1.25f;
            if (artist.Has("Slapdash")) amount *= .75f;
            return amount;
        }

        public static int SkillPool(ReleaseCycle cycle) => cycle==ReleaseCycle.OneShot ? 600 : 100*Weeks(cycle);
        public static int GenreAward(ReleaseCycle cycle) => cycle==ReleaseCycle.OneShot ? 30 : 5*Weeks(cycle);

        internal static void AwardArtist(Mangaka artist, Employee editor, Genre genre, ReleaseCycle cycle,
            float xpRate, float expertiseRate)
        {
            double preference = genre==artist.preferred ? .15 : genre==artist.disliked ? -.15 : 0;
            if (preference<0) preference *= artist.Has("Versatile") ? .5 : artist.Has("Picky") ? 2 : 1;
            double mentor = Math.Max(0,editor.Effective(Skill.Mentoring)-50)*.003;
            float learning = artist.Has("Prodigy") ? 2 : artist.Has("Gifted") ? 1.25f :
                artist.Has("Slow Learner") ? .75f : 1;
            int g = (int)genre;
            for (int i=0; i<6; i++)
            {
                if (artist.skills[i]>=artist.caps[i]) continue;
                double share = SkillPool(cycle)*(.05+.7*Weights[g,i]/40);
                double bonus = PassionRates[(int)artist.passions[i]] + preference + mentor;
                artist.xp[i] += (float)(share*(1+bonus)*xpRate*learning);
                while (artist.skills[i]<artist.caps[i])
                {
                    int cost = Math.Max(10,artist.skills[i]*10);
                    if (artist.xp[i]<cost) break;
                    artist.xp[i] -= cost;
                    artist.skills[i]++;
                }
                if (artist.skills[i]==artist.caps[i]) artist.xp[i] = 0;
            }

            AwardGenre(artist,genre,cycle,xpRate*learning*expertiseRate);
        }

        internal static void AwardGenre(Mangaka artist, Genre genre, ReleaseCycle cycle, float rate)
        {
            int g=(int)genre;
            artist.genreXp[g] += GenreAward(cycle)*rate;
            while (artist.expertise[g]<100 && artist.genreXp[g]>=artist.expertise[g])
            {
                artist.genreXp[g] -= artist.expertise[g];
                artist.expertise[g]++;
            }
            if (artist.expertise[g]==100) artist.genreXp[g] = 0;
        }
    }
}
