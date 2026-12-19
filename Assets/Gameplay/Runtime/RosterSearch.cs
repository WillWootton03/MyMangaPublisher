using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace MyMangaPublisher.Gameplay
{
    public enum RosterPool { Employees, Mangaka, Publishers }

    // One reusable result buffer for the open directory. Only rebuild on input changes.
    public sealed class RosterSearch
    {
        public const double LimitMs = 1.0;
        public readonly struct Field
        {
            public readonly string Label;
            public readonly Func<Party,double> Read;
            public Field(string label, Func<Party,double> read) { Label = label; Read = read; }
        }

        public readonly struct Row
        {
            public readonly Party Party;
            public readonly double Value;
            public Row(Party party, double value) { Party = party; Value = value; }
        }

        public static readonly Field Original = new("Roster order",p => p.RosterOrder);
        static readonly Field[] Staff = PersonFields(true);
        static readonly Field[] Artists = PersonFields(false);
        static readonly Field[] Companies =
        {
            new("Prestige tier",p => ((Publisher)p).tier),
            new("Prestige points",p => ((Publisher)p).prestige),
            new("Fans",p => ((Publisher)p).fans)
        };

        static Field[] PersonFields(bool staff)
        {
            var fields = new List<Field>();
            if (staff)
            {
                foreach (Skill skill in Enum.GetValues(typeof(Skill)))
                    fields.Add(new Field(skill == Skill.ArtDirection ? "Art direction" : skill.ToString(),
                        p => ((Employee)p).Rating(skill)));
                fields.Add(new Field("Overall level",p => ((Employee)p).level));
            }
            else
            {
                foreach (ProductionSkill skill in Enum.GetValues(typeof(ProductionSkill)))
                    fields.Add(new Field(skill.ToString(),p => ((Mangaka)p).skills[(int)skill]));
                fields.Add(new Field("Preferred prestige",p => ((Mangaka)p).PreferredPrestige));
                fields.Add(new Field("Fans",p => ((Mangaka)p).fans));
            }
            fields.Add(new Field("Age",p => ((Person)p).age));
            fields.Add(new Field("Tier",p => ((Person)p).tier));
            foreach (Genre genre in Enum.GetValues(typeof(Genre)))
                fields.Add(new Field(genre + " expertise",p => ((Person)p).expertise[(int)genre]));
            return fields.ToArray();
        }

        public static string Occupation(Party p) => p switch
        {
            Employee e => e.role switch { Role.Editor => "Editor", Role.Marketer => "Marketer", _ => "Researcher" },
            Mangaka => "Mangaka",
            Publisher company => company.IsPlayer ? "Your company" : "Rival",
            _ => ""
        };

        public RosterPool Pool { get; private set; }
        public string Query = "";
        public Role? Department;
        public int FilterIndex, SortIndex = -1;
        public bool HighestFirst = true;
        public string Minimum = "", Maximum = "";
        public IReadOnlyList<Field> Fields => Pool switch
        {
            RosterPool.Employees => Staff,
            RosterPool.Mangaka => Artists,
            _ => Companies
        };
        public Field Filter => Fields[FilterIndex];
        public Field Sort => SortIndex < 0 ? Original : Fields[SortIndex];
        public string Error { get; private set; }
        public double LastMs { get; private set; }
        readonly List<Row> results = new(500);
        public IReadOnlyList<Row> Results => results;
        public void ClearResults() => results.Clear();

        public void Reset(RosterPool pool)
        {
            Pool = pool;
            Department = null;
            Query = Minimum = Maximum = "";
            FilterIndex = 0;
            SortIndex = -1;
            HighestFirst = true;
            Error = null;
            ClearResults();
        }

        static bool TryLimit(string input, out double value)
        {
            if (input.IndexOf('.') < 0)
            {
                bool valid = uint.TryParse(input,NumberStyles.None,CultureInfo.InvariantCulture,out uint whole);
                value = whole;
                return valid;
            }
            return double.TryParse(input,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out value)
                && double.IsFinite(value) && value >= 0;
        }

        bool TryBounds(out double min,out double max)
        {
            min = 0;
            max = double.PositiveInfinity;
            if ((Minimum.Length > 0 && !TryLimit(Minimum,out min)) ||
                (Maximum.Length > 0 && !TryLimit(Maximum,out max)))
            {
                Error = "Enter positive numbers or zero. Leave a limit blank to keep it open.";
                return false;
            }
            if (min > max)
            {
                Error = "Minimum must be less than or equal to maximum.";
                return false;
            }
            return true;
        }

        static int Ascending(Row a, Row b) => a.Value != b.Value ? a.Value.CompareTo(b.Value)
            : a.Party.RosterOrder.CompareTo(b.Party.RosterOrder);
        static int Descending(Row a, Row b) => a.Value != b.Value ? b.Value.CompareTo(a.Value)
            : a.Party.RosterOrder.CompareTo(b.Party.RosterOrder);
        static readonly Comparison<Row> Low = Ascending, High = Descending;

        // Bounded skill scores can be ordered in one pass after counting their frequencies.
        // Input must be in roster order so equal scores stay in their original order.
        readonly int[] offsets = new int[101];
        Row[] buffer = Array.Empty<Row>();

        void OrderScores()
        {
            int start = 0;
            for (int i=0; i<offsets.Length; i++)
            {
                int key = HighestFirst ? offsets.Length-1-i : i;
                int count = offsets[key];
                offsets[key] = start;
                start += count;
            }
            if (buffer.Length < results.Count) buffer = new Row[results.Capacity];
            results.CopyTo(buffer);
            for (int i=0; i<results.Count; i++)
            {
                var row = buffer[i];
                results[offsets[(int)row.Value]++] = row;
            }
            Array.Clear(buffer,0,results.Count);
        }

        public void Run(GameState game, Action<string> warning = null)
        {
            long start = warning == null ? 0 : Stopwatch.GetTimestamp();
            results.Clear();
            Error = null;
            if (TryBounds(out double min,out double max))
            {
                IEnumerable<Party> source = Pool switch
                {
                    RosterPool.Employees => game.Employees.Values,
                    RosterPool.Mangaka => game.Mangaka.Values,
                    _ => game.Publishers.Values
                };
                var filter = Filter.Read;
                var sort = Sort.Read;
                bool bounded = Minimum.Length != 0 || Maximum.Length != 0;
                bool inRosterOrder = true, scores = SortIndex >= 0;
                if (scores) Array.Clear(offsets,0,offsets.Length);
                int previous = -1;
                string lastRole = null;
                bool roleMatches = false;
                foreach (var party in source)
                {
                    if (Department.HasValue && party is Employee employee && employee.role != Department.Value)
                        continue;
                    double value = bounded ? filter(party) : 0;
                    if (bounded && (value < min || value > max)) continue;
                    if (Query.Length > 0)
                    {
                        string role = Occupation(party);
                        if (role != lastRole)
                        {
                            lastRole = role;
                            roleMatches = role.IndexOf(Query,StringComparison.OrdinalIgnoreCase) >= 0;
                        }
                        if (!roleMatches && party.name.IndexOf(Query,StringComparison.OrdinalIgnoreCase) < 0) continue;
                    }
                    // Compute expensive sort keys such as preferred prestige once per candidate.
                    var row = new Row(party,bounded && FilterIndex == SortIndex ? value : sort(party));
                    // Creation order is common, but dictionary iteration can change after removals.
                    if (party.RosterOrder < previous) inRosterOrder = false;
                    previous = party.RosterOrder;
                    if (scores)
                    {
                        int key = (int)row.Value;
                        if (key < 0 || key >= offsets.Length || key != row.Value) scores = false;
                        else offsets[key]++;
                    }
                    results.Add(row);
                }
                if (inRosterOrder && scores) OrderScores();
                else if (!inRosterOrder || SortIndex >= 0)
                    results.Sort(SortIndex >= 0 && HighestFirst ? High : Low);
            }
            LastMs = warning == null ? 0 : (Stopwatch.GetTimestamp()-start)*1000d/Stopwatch.Frequency;
            if (warning != null) WarnIfSlow(LastMs,warning);
        }

        public void WarnIfSlow(double elapsedMs, Action<string> warning)
        {
            if (elapsedMs <= LimitMs) return;
            string role = Department.HasValue ? $" / {Department}" : "";
            string text = Query.Length > 0 ? " / name or role search" : "";
            string range = Minimum.Length + Maximum.Length > 0 ? $" / {Filter.Label} [{Minimum}..{Maximum}]" : "";
            string direction = SortIndex < 0 ? "" : HighestFirst ? " descending" : " ascending";
            warning(FormattableString.Invariant($"Roster search exceeded {LimitMs} ms: {Pool}{role}{text}{range} / {Sort.Label}{direction}, {results.Count} matches in {elapsedMs:F6} ms."));
        }
    }
}
