using System;

namespace MyMangaPublisher.Gameplay
{
    public readonly struct ChapterScore
    {
        public readonly double Raw, Capped, Credited;
        public readonly int Quality;

        internal ChapterScore(double raw, double capped, double credited, int quality)
        {
            Raw = raw; Capped = capped; Credited = credited; Quality = quality;
        }
    }

    // Chapter Quality.md. Keep the arc's base fixed and sample live modifiers once per active week.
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
        public static int Maximum(ReleaseCycle cycle) => Weeks(cycle) switch { 1=>110, 2=>210, _=>350 };

        public static double LockedBase(Mangaka artist, Genre genre, ReleaseCycle cycle, double fit)
        {
            int weighted = 0, penalties = 0;
            for (int i=0; i<6; i++)
            {
                int weight = Weights[(int)genre,i], skill = artist.skills[i];
                weighted += weight*skill;
                if ((weight==16 && skill<15) || (weight==3 && skill<10)) penalties++;
            }
            // Keep the fractional weights and fit in decimal until the arc base is stored.
            // Binary intermediates can turn 9.46 into 9.459999999999999 before a JSON round trip.
            decimal effective = weighted/40m;
            decimal points = effective < 10 ? .5m+.05m*effective : effective/10;
            return (double)(points*(1-.1m*penalties)*Weeks(cycle)*10*(decimal)fit);
        }

        public static int Overload(Employee editor, int assigned) =>
            Math.Max(0,assigned-editor.PenaltyFreeSlots);

        public static double WeeklyPoints(double lockedBase, ReleaseCycle cycle, WorkPace pace,
            Mangaka artist, Employee editor, Genre genre, int overload, double swing)
        {
            if (pace==WorkPace.Break) return 0;
            double modifier = .0015*artist.expertise[(int)genre] - .002*artist.stress
                + .002*(artist.inspiration+artist.motivation+artist.creativity-150)
                + Math.Clamp(.003*(editor.EffectiveEditing(genre)-50),-.15,.15)
                - Math.Min(.50,.025*overload*(overload+1)) + swing;
            if (artist.Has("Perfectionist")) modifier += .10;
            if (artist.Has("Slapdash")) modifier -= .10;
            return Math.Max(0,lockedBase/Weeks(cycle)*(pace==WorkPace.Easy ? .5 : 1)*(1+modifier));
        }

        public static ChapterScore Score(double raw, double lockedBase, ReleaseCycle cycle)
        {
            double max = Maximum(cycle);
            double capped = Math.Clamp(raw,0,lockedBase*1.30);
            double credited = Math.Min(capped,.8*max)
                + Math.Clamp(capped-.8*max,0,.2*max)/2
                + Math.Clamp(capped-max,0,.3*max)/3;
            int score = (int)Math.Round(credited*100/max,MidpointRounding.AwayFromZero);
            return new ChapterScore(raw,capped,credited,Math.Clamp(score,0,100));
        }

        internal static float StressGain(Mangaka artist, Genre genre, ReleaseCycle cycle, WorkPace pace)
        {
            if (pace==WorkPace.Easy) return -3;
            float amount = Weeks(cycle) switch { 1=>3, 2=>1, _=>.25f };
            amount *= 1-.0015f*artist.expertise[(int)genre];
            if (artist.Has("Iron Will")) amount *= .75f;
            if (artist.Has("Volatile")) amount *= 1.25f;
            if (artist.Has("Perfectionist")) amount *= 1.25f;
            if (artist.Has("Slapdash")) amount *= .75f;
            return amount;
        }

        public static int SkillPool(ReleaseCycle cycle) => cycle==ReleaseCycle.OneShot ? 600 : 100*Weeks(cycle);
        public static int GenreAward(ReleaseCycle cycle) => cycle==ReleaseCycle.OneShot ? 30 : 5*Weeks(cycle);

        internal static void AwardArtist(Mangaka artist, Employee editor, Genre genre, ReleaseCycle cycle, float xpRate)
        {
            double preference = genre==artist.preferred ? .15 : genre==artist.disliked ? -.15 : 0;
            if (preference<0) preference *= artist.Has("Versatile") ? .5 : artist.Has("Picky") ? 2 : 1;
            double mentor = Math.Max(0,editor.Rating(Skill.Mentoring)-50)*.003;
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

            artist.genreXp[g] += GenreAward(cycle)*xpRate*learning;
            while (artist.expertise[g]<100 && artist.genreXp[g]>=artist.expertise[g])
            {
                artist.genreXp[g] -= artist.expertise[g];
                artist.expertise[g]++;
            }
            if (artist.expertise[g]==100) artist.genreXp[g] = 0;
        }
    }
}
