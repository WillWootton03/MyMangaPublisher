using System;
using MyMangaPublisher.Names;

namespace MyMangaPublisher.Gameplay
{
    public static class WorldGenerator
    {
        // Keep each pool independent, including its IDs and names.
        public static GameState Generate(GameSettings settings)
        {
            if (settings.IsStart)
            {
                settings = settings.Copy();
                if (settings.playableYear) settings.SetWorldSize(settings.rivals);
                else settings.researchers = 0;
                if (settings.mode == RosterMode.TutorialDemo)
                {
                    settings.ApplyTutorialRules();
                    if (!settings.playableYear) settings.rivals = Genres.Length-1;
                }
            }
            var game = new GameState(settings,settings.seed);
            var companies = game.Random.Fork();
            var staff = game.Random.Fork();
            var artists = game.Random.Fork();
            bool test = settings.mode == RosterMode.PublishingTest;
            int openingFans = settings.IsStart ? 0 : 830;
            var player = new Publisher
            {
                id = companies.NextId().ToString("N"), name = settings.company, tier = 1, officeTier = 1,
                fans = openingFans, lastYearFans = openingFans, cashCents = game.PlayerRules.Loan*100L, loanCents = game.PlayerRules.Loan*100L
            };
            game.Add(player);
            if (!test) AddRivals(game,companies);

            // Changing expertise must not shift names, traits, IDs or the mangaka stream.
            var expertise = new GameRandom(settings.seed ^ 0x45585054);
            var names = new NameGenerator(staff.Next);
            // Keep only the opening editors for setup. Never select by dictionary order.
            var opening = new Employee[test ? 4 : 3];
            int editorCount = test ? opening.Length : settings.editors;
            var specialties = settings.IsStart ? GenreDistribution.Assign(editorCount,new GameRandom(settings.seed ^ 0x45444954)) : null;
            for (int i = 0; i < editorCount; i++)
            {
                var editor = Worker(settings,staff,names,Role.Editor,expertise,specialties?[i]);
                game.Add(editor);
                if (i < opening.Length) opening[i] = editor;
                if (test) game.Employ(editor,player);
            }
            if (!test)
            {
                StartingTrio(opening,staff);
                foreach (var candidate in opening) game.Market.RefreshEditor(candidate);
                for (int i = 0; i < settings.marketers; i++) game.Add(Worker(settings,staff,names,Role.Marketer));
                for (int i = 0; i < settings.researchers; i++) game.Add(Worker(settings,staff,names,Role.Researcher));
            }

            names = new NameGenerator(artists.Next);
            int count = test ? settings.testMangaka : settings.mangaka;
            var preferences = settings.IsStart ? GenreDistribution.Assign(count,new GameRandom(settings.seed ^ 0x41525453)) : null;
            for (int i = 0; i < count; i++)
            {
                int tier = game.Settings.mangakaTierPercentages.TierForRoll(artists.Range(1,100));
                var artist = Artist(artists,names,tier,preferences?[i]);
                game.Add(artist);
                if (test && settings.sampleHistory && i < opening.Length)
                {
                    // Simulate historical work only in the developer fixture. No active contracts.
                    game.Relations.SignedTitle(artist,player);
                    game.Relations.Change(opening[i],artist,2);
                }
            }
            if (settings.IsStart) game.Rivals.RecruitOpeningStaff();
            game.Year?.Open();
            return game;
        }

        static readonly string[] Imprints = { "Aoba", "Hoshi", "Kumo", "Minato", "Sora", "Haruka",
            "Kitsune", "Asahi", "Hana", "Yuki", "Tsubasa", "Midori" };
        static readonly int[] Budgets = { 100000,250000,600000,1500000,4000000 };
        static readonly int[] Fans = { 830,5000,25000,100000,500000 };

        static void AddRivals(GameState game, GameRandom rng)
        {
            var names = (string[])Imprints.Clone();
            rng.Shuffle(names);
            var focuses = GenreDistribution.Rivals(game.Settings);
            int index = 0;
            for (int i = 0; i < game.Settings.rivals; i++)
            {
                int roll = rng.Range(1,100);
                int tier = roll <= 20 ? 1 : roll <= 45 ? 2 : roll <= 75 ? 3 : roll <= 90 ? 4 : 5;
                string name;
                do
                {
                    name = names[index%names.Length]+" Press"+(index>=names.Length ? " "+(1+index/names.Length) : "");
                    index++;
                } while (name==game.Settings.company);
                game.Add(new Publisher
                {
                    id = rng.NextId().ToString("N"), name = name, tier = tier, officeTier = tier,
                    style = (PublisherStyle)rng.Range(1,4), cashCents = Budgets[tier-1]*100L,
                    rivalFocus = focuses[i], openingSalaryBudgetCents = Budgets[tier-1]*30L,
                    fans = Fans[tier-1], lastYearFans = Fans[tier-1]
                });
            }
        }

        static void Identify(Person person, GameRandom rng, NameGenerator names)
        {
            person.id = rng.NextId().ToString("N");
            person.gender = (Gender)rng.Next(2);
            person.name = names.Generate(person.gender).FamilyNameFirst;
            person.birthWeek = rng.Range(1,48);
        }

        static readonly string[] StaffTraits = { "Loyal","Workaholic","Ambitious","Brings Lunch",
            "Eats at Desk","Iron Bladder","Talent Scout","Tough Love","Nurturer","Perfectionist","Lone Wolf" };

        // Min/max primary skill, min/max level, main and secondary expertise.
        static readonly (int low,int high,int minLevel,int maxLevel,int main,int other,int mainMin,int mainMax)[] Candidates =
        {
            (10,25,1,5,10,5,10,15), (25,40,1,10,25,10,15,30), (40,60,5,15,40,15,30,50),
            (60,80,10,25,55,20,50,70), (80,100,15,30,70,25,70,90)
        };

        internal static Employee Worker(GameSettings settings, GameRandom rng, NameGenerator names, Role role,
            GameRandom editorExpertise = null, Genre? specialty = null)
        {
            int roll = rng.Range(1,100);
            int tier = roll <= 40 ? 1 : roll <= 70 ? 2 : roll <= 88 ? 3 : roll <= 97 ? 4 : 5;
            var band = Candidates[tier-1];
            var employee = new Employee
            {
                tier = tier, role = role, age = rng.Range(settings.employeeMinAge,settings.employeeMaxAge),
                level = rng.Range(band.minLevel,band.maxLevel), mainGenre = (Genre)rng.Next(6)
            };
            // Preserve the original stream for names, IDs and skills regardless of genre allocation.
            if (specialty.HasValue) employee.mainGenre = specialty.Value;
            Identify(employee,rng,names);
            for (int i = 0; i < employee.skills.Length; i++)
            {
                // Keep the seed stream aligned with previously generated employees and names.
                if (i == (int)Skill.Management) rng.Next(2);
                var department = i < Employee.EditingCount ? Role.Editor : i < (int)Skill.Research ? Role.Marketer : Role.Researcher;
                employee.skills[i] = role == department ? rng.Range(band.low,band.high) : rng.Range(1,20);
            }
            int main = editorExpertise?.Range(band.mainMin,band.mainMax) ?? band.main;
            for (int i = 0; i < 6; i++)
                employee.expertise[i] = (Genre)i == employee.mainGenre ? main : band.other;
            var traits = new string[role == Role.Editor ? StaffTraits.Length : 6];
            Array.Copy(StaffTraits,traits,traits.Length);
            if (role == Role.Editor) rng.Next(2); // Preserve the removed trait's shuffle draw.
            rng.Shuffle(traits);
            Array.Resize(ref traits,rng.Range(1,3));
            employee.traits = traits;
            return employee;
        }

        static void StartingTrio(Employee[] opening, GameRandom rng)
        {
            var skills = new int[Employee.EditingCount];
            for (int i=0; i<skills.Length; i++) skills[i]=i;
            rng.Shuffle(skills);
            for (int i = 0; i < 3; i++)
            {
                var e = opening[i];
                e.openingCandidate = true;
                e.level = e.tier = 1;
                for (int j = 0; j < 6; j++) e.expertise[j] = (Genre)j == e.mainGenre ? 10 : 5;
                for (int j = 0; j < skills.Length; j++) e.skills[j] = 10;
                for (int j = 0; j < 3; j++) e.skills[skills[(i*3+j)%skills.Length]] = 30;
            }
        }

        // Columns follow Passion. The two Neutral skills roll independently.
        static readonly (int lo,int hi)[,] Bands =
        {
            { (20,20),(15,15),(10,10),(5,5),(0,0) },
            { (30,40),(20,30),(10,20),(5,5),(0,0) },
            { (50,60),(40,50),(30,40),(10,20),(0,10) },
            { (70,80),(60,70),(40,50),(30,40),(20,30) },
            { (80,90),(70,80),(60,70),(50,60),(40,50) }
        };

        const int OtherMainPassionPercent = 60;
        static readonly Genre[] Genres = (Genre[])Enum.GetValues(typeof(Genre));
        static readonly ProductionSkill[] Skills = (ProductionSkill[])Enum.GetValues(typeof(ProductionSkill));

        static void ChooseGenrePreferences(Mangaka artist, GameRandom rng, Genre? preference)
        {
            int preferred = preference.HasValue ? (int)preference.Value : rng.Next(Genres.Length);
            int disliked = rng.Next(Genres.Length-1);
            // Skip the preferred entry, giving each remaining genre the same chance.
            artist.preferred = Genres[preferred];
            artist.disliked = Genres[disliked < preferred ? disliked : disliked+1];
        }

        static void AssignPassions(Mangaka artist, GameRandom rng)
        {
            // Randomize which skill leads each pair, independently of its position in the weights table.
            var order = (ProductionSkill[])Skills.Clone();
            rng.Shuffle(order);
            bool bothMain = rng.Next(100) < OtherMainPassionPercent;
            var main = Passion.BurningPassion;
            var secondary = bothMain ? Passion.Neutral : Passion.Passion;
            int hate = -1, dislike = -1;
            foreach (var skill in order)
            {
                int i = (int)skill;
                switch (ChapterProduction.SkillWeight(artist.preferred,skill))
                {
                    case .40:
                        artist.passions[i] = main;
                        main = bothMain ? Passion.Passion : Passion.Neutral;
                        break;
                    case .075:
                        artist.passions[i] = secondary;
                        secondary = Passion.Neutral;
                        break;
                    case .025:
                        if (hate < 0) hate = i;
                        else dislike = i;
                        break;
                    default:
                        throw new InvalidOperationException("Unexpected genre skill weight.");
                }
            }

            // Only the preferred genre's minor pair can receive negative tags. The shuffle breaks ties.
            if (ChapterProduction.SkillWeight(artist.disliked,(ProductionSkill)dislike) >
                ChapterProduction.SkillWeight(artist.disliked,(ProductionSkill)hate))
                (hate,dislike) = (dislike,hate);
            artist.passions[hate] = Passion.Hate;
            artist.passions[dislike] = Passion.Dislike;
        }

        static readonly string[][] TraitGroups =
        {
            new[]{"Gifted","Prodigy","Slow Learner"}, new[]{"Iron Will","Volatile"},
            new[]{"Perfectionist","Slapdash"}, new[]{"Trend Chaser","Contrarian"},
            new[]{"Loyal","Fickle"}, new[]{"Diva","Humble"}, new[]{"Crowd Pleaser"},
            new[]{"Versatile","Picky"}, new[]{"Ambitious"}
        };

        // Inclusive starting levels. Each of the four neutral genres rolls separately.
        static readonly ((int lo,int hi) preferred, (int lo,int hi) neutral, (int lo,int hi) disliked)[] StartingExpertise =
        {
            ((1,1),   (1,1),  (1,1)),
            ((5,10),  (1,3),  (1,1)),
            ((15,25), (3,8),  (1,3)),
            ((30,45), (8,15), (3,5)),
            ((50,70), (15,25),(5,10))
        };

        static void RollStartingExpertise(Mangaka artist, GameRandom rng)
        {
            var bands = StartingExpertise[artist.tier-1];
            for (int i = 0; i < artist.expertise.Length; i++)
            {
                var genre = (Genre)i;
                var band = genre == artist.preferred ? bands.preferred :
                    genre == artist.disliked ? bands.disliked : bands.neutral;
                artist.expertise[i] = rng.Range(band.lo,band.hi);
            }
        }

        static Mangaka Artist(GameRandom rng, NameGenerator names, int tier, Genre? preference)
        {
            var a = new Mangaka { tier = tier, age = rng.Range(18,35) };
            Identify(a,rng,names);
            ChooseGenrePreferences(a,rng.Fork(),preference);
            AssignPassions(a,rng);
            for (int i = 0; i < 6; i++)
            {
                int tag = (int)a.passions[i];
                var band = Bands[tier-1,tag];
                a.skills[i] = rng.Range(band.lo,band.hi);
                a.caps[i] = rng.Range(a.skills[i],100-10*tag);
            }
            int roll = rng.Range(1,100);
            a.traits = new string[roll <= 50 ? 1 : roll <= 85 ? 2 : 3];
            var groups = (string[][])TraitGroups.Clone();
            rng.Shuffle(groups);
            for (int i = 0; i < a.traits.Length; i++)
                a.traits[i] = groups[i][rng.Next(groups[i].Length)];
            RollStartingExpertise(a,rng);
            return a;
        }
    }
}
