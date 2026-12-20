using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    [Serializable]
    public sealed class RosterSnapshot
    {
        public int version, randomState;
        public GameSettings settings;
        public Publisher[] publishers;
        public Employee[] employees;
        public Mangaka[] mangaka;
        public SavedRelation[] relations;
        public MangaTitle[] titles;
        public int closedWeek, swingPercent, currentTick, tickWeek, eventsThisWeek, eventPercent;
        public bool staffEvents;
        public int rivalState, rivalWeek;
        public MangaTitle[] rivalTitles;
    }

    public sealed class GameState
    {
        readonly Dictionary<Guid,Publisher> publishers = new();
        readonly Dictionary<Guid,Employee> employees = new();
        readonly Dictionary<Guid,Mangaka> mangaka = new();
        public IReadOnlyDictionary<Guid,Publisher> Publishers => publishers;
        public IReadOnlyDictionary<Guid,Employee> Employees => employees;
        public IReadOnlyDictionary<Guid,Mangaka> Mangaka => mangaka;
        public PublishingDesk Publishing { get; }
        public RivalSeriesSimulator Rivals { get; }
        public RelationBook Relations { get; }
        int nextOrder;
        public GameSettings Settings { get; }
        public GameRandom Random { get; }
        public DifficultyRules PlayerRules { get; }
        public DifficultyRules RivalRules { get; } = new(Difficulty.Normal);

        internal GameState(GameSettings settings, int randomState)
        {
            settings.Validate();
            Relations = new RelationBook(this);
            Publishing = new PublishingDesk(this);
            Rivals = new RivalSeriesSimulator(this,settings.seed);
            Settings = settings.Copy();
            PlayerRules = new DifficultyRules(settings.difficulty);
            Random = new GameRandom(randomState);
        }

        internal void Add(Party record)
        {
            // Partner queries match by GUID alone, so IDs must be unique across all three pools.
            Guid id = record.Id;
            if (id == Guid.Empty || publishers.ContainsKey(id) || employees.ContainsKey(id) || mangaka.ContainsKey(id))
                throw new ArgumentException($"Empty or duplicate roster ID {id}.");
            switch (record)
            {
                case Publisher company: publishers.Add(id,company); break;
                case Employee employee: employees.Add(id,employee); break;
                case Mangaka artist: mangaka.Add(id,artist); break;
                default: throw new ArgumentException("Unsupported roster type.");
            }
            record.RosterOrder = nextOrder++;
        }

        // Keep v1 array order stable regardless of dictionary enumeration or slot reuse.
        static T[] SnapshotRows<T>(Dictionary<Guid,T> pool) where T : Party
        {
            var rows = new T[pool.Count];
            pool.Values.CopyTo(rows,0);
            Array.Sort(rows,(a,b) => a.RosterOrder.CompareTo(b.RosterOrder));
            return rows;
        }

        internal void Employ(Employee employee, Publisher company)
        {
            employee.employer = company.id;
            employee.salaryCents = (long)Math.Round(employee.Benchmark(Settings)*100m);
            Relations.FirstHire(employee,company);
        }

        // Serialize this transfer object immediately. Restore builds fresh indexes without rerolling.
        public RosterSnapshot Capture() => new()
        {
            version = 3, currentTick = Publishing.CurrentTick, tickWeek = Publishing.TickWeek,
            eventsThisWeek = Publishing.EventsThisWeek, eventPercent = Publishing.EventPercent,
            staffEvents = Publishing.StaffEvents, settings = Settings.Copy(), randomState = Random.State,
            publishers = SnapshotRows(publishers), employees = SnapshotRows(employees), mangaka = SnapshotRows(mangaka),
            rivalTitles = Rivals.Export(), rivalState = Rivals.RandomState, rivalWeek = Rivals.LastWeek,
            relations = Relations.Export(), titles = Publishing.Export(),
            closedWeek = Publishing.LastWeek, swingPercent = Publishing.SwingPercent
        };

        public static GameState Restore(RosterSnapshot data)
        {
            if (data.version < 1 || data.version > 3) throw new ArgumentException("Unsupported roster version.");
            var settings = data.settings;
            if (data.version < 3)
            {
                // Older saves only had difficulty, work costs and recovery.
                settings = settings.Copy();
                var rates = RivalProductionRates.For(Difficulty.Normal);
                if (settings.overrideRivalProduction) rates.points = settings.customRivalProduction.points;
                settings.customRivalProduction = rates;
            }
            var game = new GameState(settings,data.randomState);
            foreach (var p in data.publishers) game.Add(p);
            foreach (var employee in data.employees)
            {
                if (!string.IsNullOrEmpty(employee.employer) && !game.Publishers.ContainsKey(Guid.Parse(employee.employer)))
                    throw new ArgumentException("Invalid employer.");
                game.Add(employee);
            }
            foreach (var artist in data.mangaka) game.Add(artist);
            foreach (var row in data.relations) game.Relations.Restore(row);
            if (data.version>=2) game.Publishing.RestoreTicks(data);
            else if (data.titles!=null)
            {
                // Legacy bases included ten steps per week and the full release cycle.
                foreach (var title in data.titles)
                {
                    foreach (var arc in title.arcs) arc.lockedBase/=10*title.Weeks;
                    title.pace=(int)title.pace switch { 1=>WorkPace.Easy, 2=>WorkPace.Break, _=>WorkPace.FullProduction };
                }
            }
            if (data.version>=2 || data.titles?.Length > 0 || data.closedWeek > 0)
            {
                game.Publishing.SwingPercent = data.swingPercent;
                game.Publishing.Restore(data.titles,data.closedWeek);
            }
            if (data.rivalTitles!=null) game.Rivals.Restore(data);
            return game;
        }
    }
}
