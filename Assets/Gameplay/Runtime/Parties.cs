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
        public bool Has(string trait) => traits != null && Array.IndexOf(traits,trait) >= 0;
    }

    // One shared, derived snapshot per occupied room. Never written into the roster save.
    public sealed class Workplace
    {
        public readonly bool Complete, Kitchen, Bathroom;
        public readonly float RoomMood, ResearchFactor;
        public readonly int Windows;

        public Workplace(bool complete, float roomMood, int windows, bool kitchen, bool bathroom, float researchFactor = 1)
        {
            Complete=complete;
            RoomMood=roomMood;
            Windows=Math.Clamp(windows,0,3);
            Kitchen=kitchen;
            Bathroom=bathroom;
            ResearchFactor=researchFactor;
        }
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
        public int level;
        public float mood, targetMood;
        public bool paidLeave;
        public const int LeaveRecovery = 20, ReturnStress = 30;
        public int LeaveWeeks => paidLeave ? Math.Max(0,(int)Math.Ceiling((stress-ReturnStress)/LeaveRecovery)) : 0;
        public const int EditingCount = (int)Skill.Management + 1;
        public const int SkillCount = (int)Skill.Research + 1;
        // Rebuilt from installed equipment. Rivals and off-map simulations have no office modifiers.
        [NonSerialized] public Workplace workplace;
        public static float ProductivityAtMood(float value) => .75f + .005f * value;
        public float Productivity => paidLeave ? 0f : workplace == null ? 1f : ProductivityAtMood(mood);
        public float Effective(Skill skill) => Math.Min(100f, Rating(skill) * Productivity);
        public float overallXp;
        public int[] skills = new int[SkillCount];
        public float[] xp = new float[SkillCount];
        // Snapshot v4 and later store both salaryCents and raiseRequest as weekly amounts.
        public long salaryCents;
        public Genre mainGenre;

        public int Slots => level >= 25 ? 4 : level >= 15 ? 3 : level >= 5 ? 2 : 1;
        public int PenaltyFreeSlots => Slots + (Has("Workaholic") ? 1 : 0);
        public int Rating(Skill skill) => skills[(int)skill];

        public decimal Average(Role department)
        {
            int start = department == Role.Editor ? 0 : department == Role.Marketer ? (int)Skill.Creativity : (int)Skill.Research;
            int count = department == Role.Editor ? EditingCount : department == Role.Marketer ? 3 : 1;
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

        internal Employee UpgradeSkills()
        {
            // V1–4 stored a retired rating between Morale and Management. Never mutate a reusable checkpoint.
            var migrated = (Employee)MemberwiseClone();
            migrated.skills = Map(skills);
            migrated.xp = Map(xp);
            migrated.traits = Array.FindAll(traits ?? Array.Empty<string>(), t => t != "Smooth Talker");
            return migrated;

            static T[] Map<T>(T[] source)
            {
                if (source == null || (source.Length != SkillCount && source.Length != SkillCount + 1))
                    throw new ArgumentException("Invalid staff skill data.");
                if (source.Length == SkillCount) return (T[])source.Clone();
                const int removed = (int)Skill.Management;
                var result = new T[SkillCount];
                Array.Copy(source, result, removed);
                Array.Copy(source, removed + 1, result, removed, SkillCount - removed);
                return result;
            }
        }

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
        public float EffectiveScouting(Genre genre) => .70f * Effective(Skill.Scouting) + .30f * expertise[(int)genre];

        internal void SettleWorkplace(bool overloaded)
        {
            var room = workplace;
            if (room == null || !room.Complete || string.IsNullOrEmpty(station))
                mood = targetMood = 0;
            else
            {
                float target = room.RoomMood + 2 * room.Windows;
                if (!room.Kitchen && !Has("Brings Lunch")) target -= 10;
                if (!room.Bathroom && !Has("Iron Bladder")) target -= 10;
                // Dining is deferred until that room can be designated in Build.
                if (overloaded) target -= 10;
                if (moodRestores > 0) target -= 10;
                targetMood = Math.Clamp(target,0,100);
                mood += Math.Clamp(targetMood-mood,-5,5);
            }
            stress = Math.Clamp(stress + (mood < 30 ? 1 : mood >= 70 ? -1 : 0),0,100);
        }

        public void CreditSkill(Skill skill, float amount)
        {
            if (paidLeave) return;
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
            if (paidLeave) return;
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
