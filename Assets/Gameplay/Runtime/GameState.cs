using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    [Serializable]
    public sealed class RosterSnapshot
    {
        public int version, randomState;
        public YearSnapshot year;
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
        public FirstYear Year { get; }
        public RosterMarket Market { get; }
        public Publisher Player { get; private set; }
        // Lets the office refresh its models without polling the entire hiring pool.
        public int PlayerStaffVersion { get; internal set; }
        public bool AwaitingEditor { get; private set; }
        public RelationBook Relations { get; }
        int nextOrder;
        public GameSettings Settings { get; }
        public GameRandom Random { get; }
        public DifficultyRules PlayerRules { get; }
        public DifficultyRules RivalRules { get; } = new(Difficulty.Normal);

        internal GameState(GameSettings settings, int randomState)
        {
            settings.Validate();
            Market = new RosterMarket(this,settings);
            Relations = new RelationBook(this);
            Publishing = new PublishingDesk(this);
            Rivals = new RivalSeriesSimulator(this,settings.seed);
            Settings = settings.Copy();
            AwaitingEditor = settings.IsStart;
            PlayerRules = new DifficultyRules(settings.difficulty);
            Random = new GameRandom(randomState);
            if (settings.playableYear) Year = new FirstYear(this);
        }

        internal void RetireCandidate(Employee candidate)
        {
            candidate.retired = true;
            if (candidate.role == Role.Editor) Market.RefreshEditor(candidate);
            employees.Remove(candidate.Id);
            Relations.Forget(candidate.Id);
        }

        internal void Add(Party record)
        {
            // Partner queries match by GUID alone, so IDs must be unique across all three pools.
            Guid id = record.Id;
            if (id == Guid.Empty || publishers.ContainsKey(id) || employees.ContainsKey(id) || mangaka.ContainsKey(id))
                throw new ArgumentException($"Empty or duplicate roster ID {id}.");
            switch (record)
            {
                case Publisher company:
                    publishers.Add(id,company);
                    if (company.IsPlayer) Player = company;
                    break;
                case Employee employee: employees.Add(id,employee); break;
                case Mangaka artist: mangaka.Add(id,artist); break;
                default: throw new ArgumentException("Unsupported roster type.");
            }
            record.RosterOrder = nextOrder++;
            Market.Register(record);
        }

        // Keep v1 array order stable regardless of dictionary enumeration or slot reuse.
        static T[] SnapshotRows<T>(Dictionary<Guid,T> pool) where T : Party
        {
            var rows = new T[pool.Count];
            pool.Values.CopyTo(rows,0);
            Array.Sort(rows,(a,b) => a.RosterOrder.CompareTo(b.RosterOrder));
            return rows;
        }

        public void ChooseOpeningEditor(Employee candidate)
        {
            if (!AwaitingEditor || candidate == null || !candidate.openingCandidate ||
                candidate.role != Role.Editor || !string.IsNullOrEmpty(candidate.employer) ||
                !employees.TryGetValue(candidate.Id,out var record) || record != candidate)
                throw new ArgumentException("Choose one of the three available opening editors.");
            Employ(candidate,Player);
            foreach (var employee in employees.Values)
            {
                if (!employee.openingCandidate) continue;
                employee.openingCandidate = false;
                Market.RefreshEditor(employee);
            }
            AwaitingEditor = false;
            Year?.OpeningPitch(candidate);
        }

        internal void Employ(Employee employee, Publisher company)
        {
            employee.unemployedMonths = 0;
            employee.salaryLevel = employee.level;
            employee.raiseRequest = 0;
            employee.employer = company.id;
            employee.workplace = null;
            employee.mood = employee.targetMood = company.IsPlayer && Year != null ? 0 : 50;
            employee.moodRestores = 0;
            if (company.IsPlayer) PlayerStaffVersion++;
            if (company.IsPlayer && employee.role == Role.Editor) employee.team = "Editorial";
            employee.salaryCents = employee.WeeklyBenchmarkCents(Settings);
            if (employee.role==Role.Editor) Market.RefreshEditor(employee);
            Relations.FirstHire(employee,company);
        }

        // Ending a title frees a slot. Only an actual departure returns an editor to the market.
        public bool ReleaseEditor(Employee editor)
        {
            if (editor==null || editor.paidLeave || editor.role!=Role.Editor || string.IsNullOrEmpty(editor.employer) ||
                !employees.TryGetValue(editor.Id,out var record) || record!=editor ||
                (Year?.Reserved(editor) ?? 0)>0 || Publishing.Assigned(editor)>0 || Rivals.HasAssignments(editor)) return false;
            foreach (var title in Publishing.Active)
                if (title.nextEditorId==editor.id) return false;
            editor.team = editor.station = null;
            editor.workplace = null;
            if (editor.employer == Player.id) PlayerStaffVersion++;
            editor.employer = null;
            editor.salaryCents = 0;
            editor.raiseRequest = 0;
            Market.RefreshEditor(editor);
            return true;
        }

        // Serialize this transfer object immediately. Restore builds fresh indexes without rerolling.
        public RosterSnapshot Capture() => new()
        {
            year = Year?.Capture(), version = 5, currentTick = Publishing.CurrentTick, tickWeek = Publishing.TickWeek,
            eventsThisWeek = Publishing.EventsThisWeek, eventPercent = Publishing.EventPercent,
            staffEvents = Publishing.StaffEvents, settings = Settings.Copy(), randomState = Random.State,
            publishers = SnapshotRows(publishers), employees = SnapshotRows(employees), mangaka = SnapshotRows(mangaka),
            rivalTitles = Rivals.Export(), rivalState = Rivals.RandomState, rivalWeek = Rivals.LastWeek,
            relations = Relations.Export(), titles = Publishing.Export(),
            closedWeek = Publishing.LastWeek, swingPercent = Publishing.SwingPercent
        };

        public static GameState Restore(RosterSnapshot data)
        {
            if (data.version < 1 || data.version > 5) throw new ArgumentException("Unsupported roster version.");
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
            game.AwaitingEditor = false;
            foreach (var record in data.employees)
            {
                var employee = data.version < 4 ? record.WithWeeklyPay() : record;
                if (data.version < 5) employee = employee.UpgradeSkills();
                if (employee.skills?.Length != Employee.SkillCount || employee.xp?.Length != Employee.SkillCount)
                    throw new ArgumentException("Invalid staff skill count.");
                if (!string.IsNullOrEmpty(employee.employer) && !game.Publishers.ContainsKey(Guid.Parse(employee.employer)))
                    throw new ArgumentException("Invalid employer.");
                game.Add(employee);
                if (settings.IsStart && employee.openingCandidate) game.AwaitingEditor = true;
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
            game.Year?.Restore(data.year, data.version < 5);
            return game;
        }
    }
}
