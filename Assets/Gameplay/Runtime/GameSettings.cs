using System;

namespace MyMangaPublisher.Gameplay
{
    public enum RosterMode { PublishingTest, WorldPreview, TutorialDemo, CampaignStart }
    public enum Difficulty { Easy, Normal, Hard }
    public enum Genre { Kodomo, Shonen, Shojo, Seinen, Josei, Gekiga }
    public enum Role { Editor, Marketer, Researcher }
    public enum Skill { Scouting, Ideation, Encouragement, Scheduling, Mentoring, Morale, Negotiation, Management,
        Creativity, Budgeting, Targeting, Research }
    public enum ProductionSkill { Story, Art, Characters, Dialogue, Paneling, Worldbuilding }
    public enum Passion { BurningPassion, Passion, Neutral, Dislike, Hate }
    public enum PublisherStyle { Player, Safe, TrendChaser, TalentHunter, Niche }

    [Serializable]
    public struct MangakaTierChances
    {
        public int amateur, semiPro, professional, veteran, superElite;

        public static MangakaTierChances Default => new()
        {
            amateur = 50, semiPro = 30, professional = 14, veteran = 5, superElite = 1
        };

        public void Validate()
        {
            if (amateur < 0 || semiPro < 0 || professional < 0 || veteran < 0 || superElite < 0 ||
                (long)amateur + semiPro + professional + veteran + superElite != 100)
                throw new ArgumentException("Mangaka tier percentages must be nonnegative and total 100.");
        }

        // Settings are validated once before generation. Each mangaka gets an independent roll.
        public int TierForRoll(int percentile)
        {
            if (percentile < 1 || percentile > 100) throw new ArgumentOutOfRangeException(nameof(percentile));
            if (percentile <= amateur) return 1;
            if (percentile <= amateur + semiPro) return 2;
            if (percentile <= amateur + semiPro + professional) return 3;
            return percentile <= 100 - superElite ? 4 : 5;
        }
    }

    [Serializable]
    public struct RivalProductionRates
    {
        public const float Minimum = .50f, Maximum = 1.25f;
        public const int DefaultOutput = 150, DefaultInfluence = 40;
        // Keep campaign difficulty separate from the two experimental editor controls.
        public float points;
        public int outputPercent, influencePercent;
        public double Output => points * (outputPercent / 100d);
        public double Influence => influencePercent / 100d;

        public static RivalProductionRates For(Difficulty difficulty) => new()
        {
            points = difficulty switch
            {
                Difficulty.Easy => .75f,
                Difficulty.Normal => 1f,
                Difficulty.Hard => 1.25f,
                _ => throw new ArgumentOutOfRangeException(nameof(difficulty))
            },
            outputPercent = DefaultOutput,
            influencePercent = DefaultInfluence
        };

        public void Validate()
        {
            if (!(points>=Minimum && points<=Maximum) || outputPercent<50 || outputPercent>200 ||
                influencePercent<0 || influencePercent>100)
                throw new ArgumentOutOfRangeException(nameof(RivalProductionRates),
                    "Expected 0.50–1.25 difficulty, 50–200% points per tick and 0–100% skill influence.");
        }
    }

    [Serializable]
    public sealed class GameSettings
    {
        public const int TestSeed = 19800101;
        public int seed = TestSeed;
        public RosterMode mode;
        public Genre mainGenre = Genre.Shonen, secondaryGenre = Genre.Kodomo;
        public bool playableYear;
        public void SetWorldSize(int count)
        {
            if (count < 10 || count > 200) throw new ArgumentOutOfRangeException(nameof(count));
            playableYear = true;
            rivals = count;
            editors = count*5;
            marketers = (count*5+1)/2;
            researchers = 100;
            mangaka = count*15;
        }
        // Configure a separate draft so backing out of setup cannot alter a running world.
        public GameSettings Tutorial(int count)
        {
            var draft = Copy();
            draft.mode = RosterMode.TutorialDemo;
            draft.SetWorldSize(count);
            draft.ApplyTutorialRules();
            return draft;
        }

        internal void ApplyTutorialRules()
        {
            difficulty = Difficulty.Normal;
            mainGenre = Genre.Shonen;
            secondaryGenre = Genre.Kodomo;
        }

        public bool IsStart => mode is RosterMode.TutorialDemo or RosterMode.CampaignStart;
        public Difficulty difficulty = Difficulty.Normal;
        public bool overrideRivalProduction;
        public RivalProductionRates customRivalProduction = RivalProductionRates.For(Difficulty.Normal);

        // The base difficulty still owns player costs, loans and progression.
        public RivalProductionRates RivalProduction => overrideRivalProduction
            ? customRivalProduction : RivalProductionRates.For(difficulty);

        public void SetRivalProduction(RivalProductionRates? custom)
        {
            custom?.Validate();
            customRivalProduction = custom ?? RivalProductionRates.For(Difficulty.Normal);
            overrideRivalProduction = custom.HasValue;
        }

        public string company = "First Issue";
        public int testMangaka = 12;
        public bool sampleHistory = true;
        public int rivals = 4, editors = 200, marketers = 50, researchers = 50, mangaka = 500;
        public MangakaTierChances mangakaTierPercentages = MangakaTierChances.Default;
        public int employeeMinAge = 18, employeeMaxAge = 35;
        public int salaryFactor = 500, editorGenreXpCost = 5;

        public GameSettings Copy() => (GameSettings)MemberwiseClone();

        public void Validate()
        {
            if (IsStart && (mainGenre == secondaryGenre || !Enum.IsDefined(typeof(Genre),mainGenre) ||
                !Enum.IsDefined(typeof(Genre),secondaryGenre)))
                throw new ArgumentException("Choose two different publisher genres.");
            mangakaTierPercentages.Validate();
            if (overrideRivalProduction) customRivalProduction.Validate();
            if (!Enum.IsDefined(typeof(RosterMode),mode) || !Enum.IsDefined(typeof(Difficulty),difficulty)
                || string.IsNullOrWhiteSpace(company)) throw new ArgumentException("Invalid company or preset.");
            if (testMangaka < 1 || testMangaka > 10000 || rivals < 4 || rivals > (playableYear ? 200 : 10) || playableYear && (!IsStart || rivals<10) ||
                editors < 3 || marketers < 0 || researchers < 0 || mangaka < 1 ||
                (long)editors + marketers + researchers + mangaka > 100000)
                throw new ArgumentException("Check pool sizes. Use 10–200 rivals in a playable year or 4–10 in a preview.");
            if (employeeMinAge < 18 || employeeMaxAge > 69 || employeeMaxAge < employeeMinAge ||
                salaryFactor < 1 || editorGenreXpCost < 1) throw new ArgumentException("Invalid employee settings.");
        }
    }

    public readonly struct DifficultyRules
    {
        public readonly int Loan, Gift, LoanSlots, BankLimit;
        public readonly decimal BankRate, BailoutRate, Cost;
        public readonly float Audience, Research, WorkStress, SkillXp;
        public DifficultyRules(Difficulty difficulty)
        {
            int offset = (int)difficulty - (int)Difficulty.Normal;
            Loan = 50000 - offset * 12500;
            Gift = 10000 - offset * 2500;
            LoanSlots = 2 - offset;
            BankLimit = 25000 - offset * 6250;
            BankRate = .05m + offset * .025m;
            BailoutRate = .05m + offset * .0125m;
            Cost = 1m + offset * .25m;
            Audience = 1f - offset * .25f;
            Research = SkillXp = 1f - offset * .1f;
            WorkStress = 1f + offset * .1f;
        }
    }

    // Fixed integer operations keep draws independent of UnityEngine.Random and runtime versions.
    // Store State to resume a stream. A setup seed alone restarts it from the beginning.
    public sealed class GameRandom
    {
        uint state;
        public int State => unchecked((int)state);
        public GameRandom(int seed) => state = unchecked((uint)seed);

        uint Draw()
        {
            unchecked
            {
                uint x = state += 0x9e3779b9u;
                x = (x ^ (x >> 16)) * 0x21f0aaadu;
                x = (x ^ (x >> 15)) * 0x735a2d97u;
                return x ^ (x >> 15);
            }
        }

        public GameRandom Fork() => new GameRandom(unchecked((int)Draw()));

        public int Next(int count)
        {
            if (count <= 0) throw new ArgumentOutOfRangeException(nameof(count));
            uint n = (uint)count, threshold = unchecked(0u - n) % n;
            uint value;
            do value = Draw(); while (value < threshold);
            return (int)(value % n);
        }

        public int Range(int min, int max) => min == max ? min : min + Next(max-min+1);

        public void Shuffle<T>(T[] items)
        {
            for (int i = items.Length - 1; i > 0; --i)
            {
                int j = Next(i + 1);
                (items[i],items[j]) = (items[j],items[i]);
            }
        }

        public Guid NextId()
        {
            unchecked
            {
                uint a = Draw(), b = Draw(), c = Draw(), d = Draw();
                return new Guid((int)a, (short)b, (short)((b >> 16 & 0xfff) | 0x4000),
                    (byte)((c & 63) | 128), (byte)(c >> 8), (byte)(c >> 16), (byte)(c >> 24),
                    (byte)d, (byte)(d >> 8), (byte)(d >> 16), (byte)(d >> 24));
            }
        }
    }
}
