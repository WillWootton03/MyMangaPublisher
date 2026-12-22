using System;
using MyMangaPublisher.Names;

namespace MyMangaPublisher.Gameplay
{
    // Unity's JSON serializer cannot round-trip Guid or decimal directly.
    [Serializable]
    public abstract class Party
    {
        public string id, name;
        // Assigned on generation or restore. The snapshot already preserves this order.
        [field: NonSerialized] public int RosterOrder { get; internal set; }
        [NonSerialized] Guid key;
        public Guid Id => key == Guid.Empty ? key = Guid.ParseExact(id, "N") : key;
    }

    [Serializable]
    public sealed class Publisher : Party
    {
        public PublisherStyle style;
        public Genre rivalFocus;
        public long openingSalaryBudgetCents;
        public int tier, officeTier, fans, lastYearFans;
        public float prestige;
        public long cashCents, loanCents;
        public bool IsPlayer => style == PublisherStyle.Player;
    }

    [Serializable]
    public abstract class Person : Party
    {
        [NonSerialized] internal int marketSlot;
        public Gender gender;
        public int age, birthWeek, tier;
        public string[] traits;
        public float stress;
        public int[] expertise = new int[6];
        public float[] genreXp = new float[6];
        public bool Has(string trait) => Array.IndexOf(traits,trait) >= 0;
    }

    [Serializable]
    public sealed class Employee : Person
    {
        public Role role;
        public string employer;
        public System.Collections.Generic.List<string> previousEmployers;
        public bool openingCandidate, retired;
        public int unemployedMonths, salaryLevel, moodRestores;
        public long raiseRequest;
        public string team, station;
        public int level, mood = 50, targetMood = 50;
        public float overallXp;
        public int[] skills = new int[12];
        public float[] xp = new float[12];
        // Snapshot v4 and later store both salaryCents and raiseRequest as weekly amounts.
        public long salaryCents;
        public Genre mainGenre;

        public int Slots => level >= 25 ? 4 : level >= 15 ? 3 : level >= 5 ? 2 : 1;
        public int PenaltyFreeSlots => Slots + (Has("Workaholic") ? 1 : 0);
        public int Rating(Skill skill) => skills[(int)skill];

        public decimal Average(Role department)
        {
            int start = department == Role.Editor ? 0 : department == Role.Marketer ? 8 : 11;
            int count = department == Role.Editor ? 8 : department == Role.Marketer ? 3 : 1;
            decimal sum = 0;
            for (int i = start; i < start+count; i++) sum += skills[i];
            return sum/count;
        }

        public const int PayWeeks = 48;

        public long WeeklyBenchmarkCents(GameSettings settings)
        {
            decimal best = Math.Max(Average(Role.Editor),Math.Max(Average(Role.Marketer),Average(Role.Researcher)));
            return WeeklyCents(settings.salaryFactor * (level + best) * 100m);
        }

        internal static long WeeklyCents(decimal annualCents) =>
            (long)Math.Round(annualCents / PayWeeks, MidpointRounding.AwayFromZero);

        internal Employee WithWeeklyPay()
        {
            // A checkpoint can be loaded more than once. Leave the legacy values intact.
            var migrated = (Employee)MemberwiseClone();
            migrated.salaryCents = WeeklyCents(salaryCents);
            migrated.raiseRequest = WeeklyCents(raiseRequest);
            return migrated;
        }

        public int WeeklyTicks => level >= 24 ? 12 : level >= 18 ? 11 : level >= 12 ? 10 : level >= 6 ? 9 : 8;
        // One live editor effect. A second event supersedes both the target and expiration.
        public string effectTitle;
        public int effectEndWeek, productionBonus;
        public float EffectiveScouting(Genre genre) => .70f * Rating(Skill.Scouting) + .30f * expertise[(int)genre];

        public void CreditSkill(Skill skill, float amount)
        {
            int i = (int)skill;
            if (amount <= 0 || !float.IsFinite(amount)) throw new ArgumentOutOfRangeException(nameof(amount));
            // The overall level uses the same credited points. Genre XP is a separate award.
            if (traits != null && Has("Ambitious")) amount *= 1.2f;
            if (skills[i] < 100)
            {
                xp[i] += amount;
                while (skills[i] < 100 && xp[i] >= skills[i]*10)
                    xp[i] -= skills[i]++ * 10;
                if (skills[i] == 100) xp[i] = 0;
            }
            overallXp += amount/10f;
            while (level < 30 && overallXp >= level * 10)
                overallXp -= level++ * 10;
            if (level == 30) overallXp = 0;
        }

        public void CreditGenre(Genre genre, float amount, GameSettings settings)
        {
            if (amount <= 0 || !float.IsFinite(amount)) throw new ArgumentOutOfRangeException(nameof(amount));
            int i = (int)genre;
            genreXp[i] += amount;
            while (expertise[i] < 100 && genreXp[i] >= expertise[i] * settings.editorGenreXpCost)
                genreXp[i] -= expertise[i]++ * settings.editorGenreXpCost;
            if (expertise[i] == 100) genreXp[i] = 0;
        }
    }

    [Serializable]
    public sealed class Mangaka : Person
    {
        public int[] skills = new int[6], caps = new int[6];
        public float[] xp = new float[6];
        public Passion[] passions = new Passion[6];
        public Genre preferred, disliked;
        public int fans, freeAfter;
        public bool published;
        public double lastQuality;
        public float inspiration = 50, motivation = 50;
        public const int Creativity = 50;
        public int PreferredPrestige
        {
            get
            {
                int best = 1;
                foreach (int skill in skills) best = Math.Max(best,skill);
                return (best+19)/20;
            }
        }
    }
}
