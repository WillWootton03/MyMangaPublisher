using System;

namespace MyMangaPublisher.Gameplay
{
    // Demographics are male/female pairs in ascending age order. Staffing and sales
    // use the same reader pool, but have different audience weights.
    internal static class GenreDistribution
    {
        static readonly int[] Market = { 10,10,29,17,19,13,1,1 };
        static readonly (int primary,int secondary)[] Targets = { (0,1),(2,4),(3,1),(4,2),(5,3),(6,7) };
        internal static int Readers(int group) => Market[group]*100000;

        internal static int[] Allocate(int count, int[] weights)
        {
            long total = 0;
            foreach (int weight in weights) total += weight;
            var counts = new int[weights.Length];
            var remainder = new long[weights.Length];
            int left = count;
            for (int i=0; i<weights.Length; i++)
            {
                long part = (long)count*weights[i];
                counts[i] = (int)(part/total);
                remainder[i] = part%total;
                left -= counts[i];
            }
            while (left-- > 0)
            {
                int best = 0;
                for (int i=1; i<weights.Length; i++)
                    if (remainder[i]>remainder[best]) best = i;
                counts[best]++;
                remainder[best] = -1;
            }
            return counts;
        }

        internal static Genre[] Assign(int count, GameRandom random)
        {
            var weights = new int[Targets.Length];
            for (int i=0; i<weights.Length; i++)
            {
                var (primary,secondary) = Targets[i];
                weights[i] = 7*Market[primary]+3*Market[secondary];
            }
            int[] counts = Allocate(count,weights);
            var result = new Genre[count];
            int next=0;
            for (int i=0; i<counts.Length; i++)
                for (int n=0; n<counts[i]; n++) result[next++] = (Genre)i;
            random.Shuffle(result);
            return result;
        }

        internal static Genre[] Rivals(GameSettings settings)
        {
            var rng = new GameRandom(settings.seed ^ 0x464F4355);
            if (settings.mode != RosterMode.TutorialDemo) return Assign(settings.rivals,rng);
            var others = Array.FindAll((Genre[])Enum.GetValues(typeof(Genre)),g=>g!=settings.mainGenre);
            rng.Shuffle(others);
            if (!settings.playableYear) return others;
            // Guarantee coverage once, then distribute remaining slots by reader share.
            var weights = new int[Targets.Length];
            foreach (var g in others)
            {
                var (primary,secondary) = Targets[(int)g];
                weights[(int)g] = 7*Market[primary]+3*Market[secondary];
            }
            var counts = Allocate(settings.rivals-others.Length,weights);
            var result = new Genre[settings.rivals];
            int index = 0;
            foreach (var g in others)
                for (int j=0; j<=counts[(int)g]; j++) result[index++] = g;
            rng.Shuffle(result);
            return result;
        }
    }
}
