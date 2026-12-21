using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Gameplay
{
    public sealed partial class RivalSeriesSimulator
    {
        static readonly int[] MinimumExpertise = { 10,25,40,50,60 };

        static bool Qualified(Publisher company, Employee editor, Genre genre) =>
            editor.role == Role.Editor && (editor.mainGenre == genre ||
                editor.tier == company.tier && company.tier is >= 1 and <= 5 &&
                editor.expertise[(int)genre] >= MinimumExpertise[company.tier-1]);

        static bool InHiringRange(Publisher company, Employee editor) =>
            editor.tier == company.tier || editor.tier == company.tier-1;

        public int Assigned(Employee editor) => loads.TryGetValue(editor,out int count) ? count : 0;
        bool HasSlot(Employee editor) => Assigned(editor) + (game.Year?.Reserved(editor) ?? 0) < editor.Slots;

        internal void RecruitOpeningStaff()
        {
            // Same one opening attempt per rival as the staffing trial. Later pitches can trigger more hires.
            var companies = new List<Publisher>();
            foreach (var p in game.Publishers.Values) if (!p.IsPlayer) companies.Add(p);
            companies.Sort((a,b)=>a.RosterOrder.CompareTo(b.RosterOrder));
            foreach (var company in companies) Staff(company,company.rivalFocus);
        }

        // A failed search leaves the payroll and the title list untouched.
        public MangaTitle TryStartPitch(Publisher company, string name, Mangaka artist, Genre genre,
            int topic, int secondTopic, ReleaseCycle cycle, int week)
        {
            if (company == null || company.IsPlayer || !game.Publishers.TryGetValue(company.Id,out var owner) ||
                owner != company || week <= LastWeek || string.IsNullOrWhiteSpace(name) ||
                artist == null || !game.Mangaka.TryGetValue(artist.Id,out var person) || person != artist ||
                game.Publishing.AssignedOrResting(artist) || !Enum.IsDefined(typeof(ReleaseCycle),cycle))
                throw new ArgumentException("Invalid rival pitch.");
            StoryRules.Fit(genre,topic,secondTopic,ArcKind.Beginning);
            var editor = Staff(company,genre);
            return editor == null ? null : Start(name,editor,artist,genre,topic,secondTopic,cycle,week);
        }

        // The last tie-break is roster order, independent of insertion or rehire order.
        struct Selection
        {
            public Employee editor;
            int rank,skill;
            public bool Specialist => editor!=null && rank<4;
            long cost;
            public bool employed;
            public void Consider(Employee e,int priority,int expertise,long pay,bool own)
            {
                if(editor!=null)
                {
                    if(priority>rank) return;
                    if(priority==rank)
                    {
                        if(expertise<skill) return;
                        if(expertise==skill && (own!=employed ? employed :
                            pay>cost || pay==cost && e.RosterOrder>editor.RosterOrder)) return;
                    }
                }
                editor=e; rank=priority; skill=expertise; cost=pay; employed=own;
            }
        }

        void SearchMarket(Publisher company,Genre genre,int tier,Genre specialty,int rank,
            long remaining,ref Selection best)
        {
            var market = game.Market;
            for (var e=market.FirstEditor(tier,specialty); e!=null; e=market.NextEditor(e))
            {
                if (e.openingCandidate || !string.IsNullOrEmpty(e.employer) || e.tier!=tier ||
                    e.mainGenre!=specialty || !Qualified(company,e,genre) || !HasSlot(e)) continue;
                long pay = e.WeeklyBenchmarkCents(game.Settings);
                if (pay<=remaining) best.Consider(e,rank,e.expertise[(int)genre],pay,false);
            }
        }

        internal Employee Staff(Publisher company, Genre genre, bool hire = true)
        {
            var market = game.Market;
            int count = 0;
            long payroll = 0;
            var best = new Selection();
            for (var e=market.FirstStaff(company); e!=null; e=market.NextEditor(e))
            {
                if (e.employer!=company.id || e.role!=Role.Editor) continue;
                loads.TryGetValue(e,out int assigned);
                if (assigned>e.Slots) return null;
                count++;
                payroll += e.salaryCents;
                if (!HasSlot(e) || !InHiringRange(company,e) || !Qualified(company,e,genre)) continue;
                int rank = e.mainGenre==genre ? company.tier-e.tier : 4;
                best.Consider(e,rank,e.expertise[(int)genre],e.salaryCents,true);
            }
            // Existing specialists outrank hires. An existing substitute can still compete at the staff cap.
            if (best.Specialist || count>=company.tier*10) return best.editor;
            // Both limits cover a full year. Compare all offers and commitments in weekly cents.
            long remaining = Math.Min(company.cashCents / Employee.PayWeeks,
                company.openingSalaryBudgetCents / Employee.PayWeeks - payroll);
            SearchMarket(company,genre,company.tier,genre,2,remaining,ref best);
            if (!best.Specialist && company.tier>1)
                SearchMarket(company,genre,company.tier-1,genre,3,remaining,ref best);

            // Only the same tier qualifies for an off-specialty assignment.
            if (!best.Specialist)
                for (int i=0; i<RosterMarket.GenreCount; i++)
                    if (i!=(int)genre) SearchMarket(company,genre,company.tier,(Genre)i,4,remaining,ref best);

            if (hire && best.editor!=null && !best.employed) game.Employ(best.editor,company);
            return best.editor;
        }
    }
}
