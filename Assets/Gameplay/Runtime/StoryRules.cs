using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    public enum ReleaseCycle { Weekly, Biweekly, Monthly, OneShot }
    public enum ArcKind { Tournament, Training, Rescue, Mystery, Confession, War, Beginning, Conclusion }

    [Serializable]
    public struct ArcOffer
    {
        public ArcKind kind;
        public int low, high;
    }

    public static class StoryRules
    {
        // Ratings from Story Arcs.md, in Genre and ArcKind order respectively.
        public static readonly IReadOnlyList<string> Topics = Array.AsReadOnly(new string[]
        {
            "Detective",
            "Drama",
            "Ecchi / Erotic",
            "Fantasy",
            "Harem",
            "Historical",
            "Horror",
            "Magical / Magical Girl",
            "Martial Arts",
            "Mecha",
            "Monster / Kaiju",
            "Psychological",
            "Romance",
            "Romantic Comedy",
            "School",
            "Science Fiction",
            "Shōjo-ai / Yuri",
            "Shōnen-ai / Yaoi",
            "Slice of Life",
            "Sports",
            "Spy",
            "Superhero",
            "Supernatural",
            "Thriller",
        });
        static readonly sbyte[,] GenreTopic =
        {
            // Kodomo, Shonen, Shojo, Seinen, Josei, Gekiga. -2 means unavailable.
            {  0, -1, -1,  1,  0,  1 }, // Detective
            { -1, -1,  0,  0,  1,  1 }, // Drama
            { -2, -2, -2,  1,  0, -1 }, // Ecchi / Erotic
            {  1,  1,  0,  0, -1, -1 }, // Fantasy
            { -1,  1,  1,  0,  0, -1 }, // Harem
            { -1, -1,  0,  1,  0,  1 }, // Historical
            { -1,  0, -1,  1,  0,  1 }, // Horror
            {  1,  0,  1, -1,  0, -1 }, // Magical / Magical Girl
            {  0,  1, -1,  0, -1,  1 }, // Martial Arts
            {  1,  1, -1,  0, -1,  0 }, // Mecha
            {  1,  1, -1,  0, -1,  0 }, // Monster / Kaiju
            { -1, -1,  0,  1,  1,  0 }, // Psychological
            { -1, -1,  1,  0,  1,  0 }, // Romance
            {  0,  0,  1, -1,  1, -1 }, // Romantic Comedy
            {  0,  1,  1, -1,  0, -1 }, // School
            {  1,  0, -1,  1, -1,  0 }, // Science Fiction
            {  0, -1,  1,  0,  1, -1 }, // Shōjo-ai / Yuri
            {  0,  0,  1, -1,  1, -1 }, // Shōnen-ai / Yaoi
            {  1, -1,  0, -1,  1,  0 }, // Slice of Life
            {  0,  1,  0, -1, -1,  1 }, // Sports
            { -1,  0, -1,  1,  0,  1 }, // Spy
            {  1,  1, -1,  0, -1,  0 }, // Superhero
            {  1,  0,  1, -1, -1,  0 }, // Supernatural
            { -1, -1,  0,  1,  0,  1 }, // Thriller
        };
        static readonly sbyte[,] ArcTopic =
        {
            // Tournament, Training, Rescue, Mystery, Confession, War.
            { -1,  0,  1,  1,  0, -1 }, // Detective
            { -1, -1,  0,  0,  1,  1 }, // Drama
            {  1,  1,  0, -1,  0, -1 }, // Ecchi / Erotic
            {  1,  0,  0, -1, -1,  1 }, // Fantasy
            { -1,  1,  0, -1,  1,  0 }, // Harem
            {  0, -1, -1,  1,  0,  1 }, // Historical
            { -1, -1,  1,  1,  0,  0 }, // Horror
            {  1,  0,  1, -1, -1,  0 }, // Magical / Magical Girl
            {  1,  1, -1,  0, -1,  0 }, // Martial Arts
            {  0,  1, -1, -1,  0,  1 }, // Mecha
            {  0, -1,  1,  0, -1,  1 }, // Monster / Kaiju
            { -1, -1,  0,  1,  1,  0 }, // Psychological
            { -1,  0,  1,  0,  1, -1 }, // Romance
            {  1,  1, -1,  0,  0, -1 }, // Romantic Comedy
            {  1,  0, -1,  0,  1, -1 }, // School
            { -1,  0, -1,  1,  0,  1 }, // Science Fiction
            {  0,  1,  0, -1,  1, -1 }, // Shōjo-ai / Yuri
            {  0, -1,  1,  0,  1, -1 }, // Shōnen-ai / Yaoi
            { -1,  1, -1,  0,  1,  0 }, // Slice of Life
            {  1,  1, -1, -1,  0,  0 }, // Sports
            {  0, -1,  1,  1, -1,  0 }, // Spy
            {  0,  0,  1, -1, -1,  1 }, // Superhero
            {  1,  0,  0,  1, -1, -1 }, // Supernatural
            {  0, -1,  0,  1, -1,  1 }, // Thriller
        };
        static readonly sbyte[,] ArcGenre =
        {
            {  0,  1, -1,  0, -1,  1 }, // Tournament
            {  1,  1,  0, -1,  0, -1 }, // Training
            {  1,  0,  1,  0, -1, -1 }, // Rescue
            {  0, -1, -1,  1,  1,  0 }, // Mystery / Case
            { -1,  0,  1, -1,  1,  0 }, // Confession
            { -1, -1,  0,  1,  0,  1 }, // War
        };
        static readonly int[] Fits = {60,66,73,80,86,93,100};
        static readonly double[] ExpertiseWeights = {.25,.5,.75,1,1.5,1.75,2};
        static readonly (int min,int max)[] Lengths = {(48,69),(11,21),(22,32),(33,47),(5,10),(70,100)};

        public static bool Allows(Genre genre, int topic) => topic >= 0 && topic < Topics.Count &&
            (uint)genre < 6 && GenreTopic[topic,(int)genre] >= -1;

        static int Pair(int first, int second) => first == second ? first : 0;

        static int Rating(Genre genre, int topic, int second, ArcKind arc)
        {
            if (!Allows(genre,topic) || (second != -1 && (!Allows(genre,second) || topic == second)))
                throw new ArgumentException("Choose valid, distinct topics.");
            int g = (int)genre, a = (int)arc;
            int score = GenreTopic[topic,g];
            if (second >= 0) score = Pair(score,GenreTopic[second,g]);
            if (arc == ArcKind.Beginning || arc == ArcKind.Conclusion) return score;
            int story = ArcTopic[topic,a];
            if (second >= 0) story = Pair(story,ArcTopic[second,a]);
            return score + story + ArcGenre[a,g];
        }

        public static int Fit(Genre genre, int topic, int second, ArcKind arc) =>
            Fits[3+Rating(genre,topic,second,arc)];

        public static (int min,int max) Range(ArcKind kind, ReleaseCycle cycle)
        {
            if (cycle == ReleaseCycle.OneShot) return (1,1);
            var (low,high) = kind == ArcKind.Beginning ? (5,10) : Lengths[(int)kind];
            int quarters = cycle == ReleaseCycle.Weekly ? 4 : cycle == ReleaseCycle.Biweekly ? 3 : 2;
            return ((low*quarters+2)/4,(high*quarters+2)/4);
        }

        // Knowledge changes the guidance, never the actual scoring interval.
        public static (int min,int max) SuggestedLength(ArcKind arc,ReleaseCycle cycle,int analysis)
        {
            var (low,high)=Range(arc,cycle);
            if(arc is ArcKind.Beginning or ArcKind.Conclusion || cycle==ReleaseCycle.OneShot) return (low,high);
            if(analysis>=3) return SafeBand(low,high);
            int center=(low+high+1)/2;
            int margin=center*(analysis==2 ? 20 : analysis==1 ? 40 : 100)/100;
            return (Math.Max(1,center-margin),center+margin);
        }

        public static int LengthHint(ArcKind arc,ReleaseCycle cycle,int analysis,int length)
        {
            if(analysis==0) return 0;
            bool In((int min,int max) band) => length>=band.min && length<=band.max;
            if(analysis>=2 && In(SuggestedLength(arc,cycle,analysis))) return 3;
            return In(analysis>=3 ? Range(arc,cycle) : SuggestedLength(arc,cycle,1)) ? 2 : 1;
        }

        internal static (int min,int max) SafeBand(int low,int high)
        {
            int middle=(low+high+1)/2, leeway=(high-low+2)/5;
            return (middle-leeway,middle+leeway);
        }

        public static double AdjustFit(double baseFit, ArcKind kind, ReleaseCycle cycle,
            int length, IReadOnlyList<StoryArc> history)
        {
            if (kind == ArcKind.Beginning || kind == ArcKind.Conclusion) return baseFit;
            var (low,high) = Range(kind,cycle);
            var (min,max)=SafeBand(low,high);
            int outside=Math.Max(0,Math.Max(min-length,length-max));
            int last = history.Count-1, repeats = 0;
            while (last >= 0 && history[last--].kind == kind) repeats++;
            double repeatFactor = repeats > 0 ? Math.Pow(.70,repeats) :
                history.Count >= 2 && history[history.Count-2].kind == kind ? .85 : 1;
            return baseFit*(1-.01*outside)*repeatFactor;
        }

        internal static ArcKind PickRivalArc(GameRandom rng, MangaTitle title, double jointExpertise)
        {
            Span<double> weights=stackalloc double[6];
            double total=FillWeights(title,jointExpertise,weights);
            double roll=rng.Next(1000000)*total/1000000;
            int pick=0;
            while (pick<weights.Length-1 && roll>=weights[pick]) roll-=weights[pick++];
            return (ArcKind)pick;
        }

        static double FillWeights(MangaTitle title,double jointExpertise,Span<double> weights)
        {
            double total=0;
            for (int i=0;i<weights.Length;i++)
            {
                int rating=Rating(title.genre,title.topic,title.secondTopic,(ArcKind)i);
                weights[i]=1+(ExpertiseWeights[3+rating]-1)*jointExpertise/100;
                total+=weights[i];
            }
            return total;
        }

        // Roll only at an arc boundary. Reopening the panel never consumes a draw.
        internal static ArcOffer[] Propose(GameRandom rng, MangaTitle title, double jointExpertise, float scouting)
        {
            Span<double> weights=stackalloc double[6];
            double total=FillWeights(title,jointExpertise,weights);
            int error = Math.Max(0,9-(int)(scouting/10))*5;
            var offers = new ArcOffer[3];
            for (int i=0; i<offers.Length; i++)
            {
                double roll = rng.Next(1000000)*total/1000000;
                int pick = 0;
                while (pick<weights.Length-1 && roll>=weights[pick]) roll -= weights[pick++];
                total -= weights[pick];
                weights[pick] = 0;
                var kind = (ArcKind)pick;
                int fit = Fit(title.genre,title.topic,title.secondTopic,kind);
                offers[i] = new ArcOffer { kind=kind, low=rng.Range(Math.Max(0,fit-error),fit),
                    high=rng.Range(fit,Math.Min(100,fit+error)) };
            }
            return offers;
        }

        internal static int StoryTarget(GameRandom rng)
        {
            int roll = rng.Range(1,1000);
            if (roll<=150) return rng.Range(10,24);
            if (roll<=400) return rng.Range(25,49);
            if (roll<=650) return rng.Range(50,99);
            if (roll<=800) return rng.Range(100,149);
            if (roll<=900) return rng.Range(150,199);
            if (roll<=960) return rng.Range(200,299);
            if (roll<=990) return rng.Range(300,499);
            if (roll<=999) return rng.Range(500,999);
            return rng.Range(1000,1500);
        }
    }
}
