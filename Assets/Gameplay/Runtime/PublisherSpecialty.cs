using System;

namespace MyMangaPublisher.Gameplay
{
    public readonly struct PublisherSpecialty
    {
        readonly bool main, secondary;

        public PublisherSpecialty(GameSettings settings, Publisher company, Genre genre)
        {
            bool enabled = settings.IsStart && company.IsPlayer;
            main = enabled && genre == settings.mainGenre;
            secondary = enabled && genre == settings.secondaryGenre;
        }

        public float ExpertiseRate => main ? 1.10f : 1f;
        public decimal FanBonus => main ? .15m : secondary ? .05m : 0m;

        // Secondary stays additive with campaign/award bonuses. Main applies once to total
        // on-time sales, before lateness so a sold-out issue still pays its full delay penalty.
        public decimal Demand(decimal copies, long eligible, decimal groupedBonus = 0m)
        {
            if (copies < 0 || eligible < 0) throw new ArgumentOutOfRangeException();
            decimal grouped = Math.Max(0m, 1m + groupedBonus + (secondary ? .05m : 0m));
            return Math.Min(eligible,copies * grouped * (main ? 1.10m : 1m));
        }
    }

    // F4 quotes an on-time release in the starting market, before trends and fan ledgers.
    // With no existing followers, only the outside source contributes.
    internal static class LaunchMarket
    {
        internal static readonly int[][] Columns = new int[6][];
        internal static readonly int[] Groups = new int[48];
        internal static readonly bool[] Target = new bool[48];
        static readonly int[] Readers = StartingReaders();

        static int[] StartingReaders()
        {
            int[][] weights = {
                new[]{40,10,2,1,1,1}, new[]{40,2,10,1,1,1},
                new[]{5,55,8,12,3,4}, new[]{5,10,55,3,12,4},
                new[]{4,15,5,60,10,15}, new[]{4,5,15,10,60,15},
                new[]{1,2,2,10,3,30}, new[]{1,1,3,3,10,30}
            };
            // Release targets in Fans.md, independent of staffing's 70/30 pairs.
            int[][] targets = {
                new[]{0,1}, new[]{0,2}, new[]{1,3}, new[]{2,4}, new[]{3,5}, new[]{4,5,6,7}
            };
            var result = new int[targets.Length];
            for (int i=0; i<weights.Length; i++)
            {
                int[] split = GenreDistribution.Allocate(GenreDistribution.Readers(i),weights[i]);
                for (int g=0; g<targets.Length; g++)
                    {
                    (Columns[g] ??= new int[8])[i]=weights[i][g];
                    Groups[g*8+i] = split[g];
                    Target[g*8+i] = Array.IndexOf(targets[g],i)>=0;
                    if (Target[g*8+i]) result[g] += split[g];
                }
            }
            return result;
        }

        internal static (long sales,long fans) Quote(MangaTitle title, PublisherSpecialty specialty, float difficulty)
        {
            int available = Readers[(int)title.genre];
            decimal schedule = title.cycle switch { ReleaseCycle.Weekly => 1m, ReleaseCycle.Biweekly => 1.5m, _ => 3m };
            decimal effectiveness = (.70m*(decimal)title.popularity + .30m*title.scores[^1])/100m;
            decimal copies = available * .05m * effectiveness * schedule * (decimal)difficulty;
            long sales = (long)decimal.Round(specialty.Demand(copies,available),0,MidpointRounding.AwayFromZero);
            // A magazine launch has no returning series buyers. Apply each acquisition bonus once.
            decimal gains = sales * .02m * title.scores[^1]/80m * 1.15m * (1m+specialty.FanBonus) * (decimal)difficulty;
            return (sales,(long)decimal.Round(Math.Min(sales,gains),0,MidpointRounding.AwayFromZero));
        }
    }
}
