using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Contracts
{
    public readonly struct BailoutQuote
    {
        public long ContractCents { get; }
        public long ReserveCents { get; }
        public long PrincipalCents { get; }

        internal BailoutQuote(long contractCents, long otherCents, long bankPayoffCents)
        {
            ContractCents = contractCents;
            ReserveCents = checked(contractCents + otherCents);
            PrincipalCents = checked(ReserveCents + bankPayoffCents);
        }
    }

    // One owner per publisher. Outside code can inspect but cannot edit individual entries.
    public sealed class PublisherBudget
    {
        public sealed class ActiveContract
        {
            public int Id { get; }
            public PaymentPlan Plan { get; }
            public int PaidWeeks { get; private set; }
            public int DelayWeeks { get; private set; }
            public int? RemainingWeeks => Plan.TermWeeks - PaidWeeks;
            public long NextCents { get; private set; }

            internal ActiveContract(int id, PaymentPlan plan)
            {
                Id = id;
                Plan = plan;
                NextCents = plan.CentsFor(0, 1);
            }

            public long ForecastCents(int weeks)
            {
                if (weeks < 0) throw new ArgumentOutOfRangeException(nameof(weeks));
                int workingWeeks = Math.Max(0, weeks - DelayWeeks);
                return Plan.CentsFor(PaidWeeks, Math.Min(workingWeeks, RemainingWeeks ?? workingWeeks));
            }

            internal void SetDelay(int weeks)
            {
                if (Plan.Kind == ContractKind.Salary)
                    throw new InvalidOperationException("Salary continues during production delays.");
                if (weeks < 0) throw new ArgumentOutOfRangeException(nameof(weeks));
                DelayWeeks = weeks;
                NextCents = ForecastCents(1);
            }

            internal void Advance()
            {
                if (DelayWeeks > 0) DelayWeeks--;
                else PaidWeeks++;
                NextCents = ForecastCents(1);
            }
        }

        private readonly List<ActiveContract> active = new List<ActiveContract>();
        public IReadOnlyList<ActiveContract> Contracts { get; }
        public int NextWeek { get; private set; } = 1;
        public long CashCents { get; private set; }
        public long WeeklyWagesCents { get; private set; }
        public long WeeklyRentCents { get; private set; }
        public long WeeklyContractCents { get; private set; }
        public long WeeklyExpensesCents => checked(WeeklyWagesCents + WeeklyRentCents + WeeklyContractCents);

        public PublisherBudget(long startingCashCents = 0)
        {
            Contracts = active.AsReadOnly();
            CashCents = startingCashCents;
        }

        public void SetWeeklyCosts(long employeeWagesCents, long rentCents)
        {
            if (employeeWagesCents < 0 || rentCents < 0) throw new ArgumentOutOfRangeException();
            WeeklyWagesCents = employeeWagesCents;
            WeeklyRentCents = rentCents;
        }

        public void Sign(int id, PaymentPlan plan)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
            if (plan.CycleWeeks <= 0) throw new ArgumentException("A signed plan is required.", nameof(plan));
            var entry = new ActiveContract(id, plan);
            long total = checked(WeeklyContractCents + entry.NextCents);
            if (FindIndex(id) >= 0) throw new ArgumentException("Duplicate contract ID.", nameof(id));
            active.Add(entry);
            WeeklyContractCents = total;
        }

        private int FindIndex(int id)
        {
            for (int i = 0; i < active.Count; i++)
                if (active[i].Id == id) return i;
            return -1;
        }

        public bool TryGet(int id, out ActiveContract contract)
        {
            int index = FindIndex(id);
            contract = index < 0 ? null : active[index];
            return index >= 0;
        }

        // The caller handles any separate cancellation fee or relation changes.
        public bool End(int id)
        {
            int index = FindIndex(id);
            if (index < 0) return false;
            var entry = active[index];
            active.RemoveAt(index);
            WeeklyContractCents -= entry.NextCents;
            return true;
        }

        // Number of production weeks to skip starting now. Zero resumes payments.
        public void SetDelay(int id, int weeks)
        {
            if (!TryGet(id, out var entry)) throw new KeyNotFoundException();
            long previous = entry.NextCents;
            entry.SetDelay(weeks);
            WeeklyContractCents = checked(WeeklyContractCents - previous + entry.NextCents);
        }

        public long ForecastContractCents(int weeks)
        {
            if (weeks < 0) throw new ArgumentOutOfRangeException(nameof(weeks));
            if (weeks == 1) return WeeklyContractCents;
            long total = 0;
            foreach (var entry in active)
                total = checked(total + entry.ForecastCents(weeks));
            return total;
        }

        // One projection per quote. Accepting a loan and crediting cash live outside payroll.
        public BailoutQuote QuoteBailout(long bankPayoffCents)
        {
            if (bankPayoffCents < 0) throw new ArgumentOutOfRangeException(nameof(bankPayoffCents));
            return new BailoutQuote(ForecastContractCents(12),
                checked(12 * (WeeklyWagesCents + WeeklyRentCents)), bankPayoffCents);
        }

        // Charge the cached total exactly once. Refresh installments for the next week
        // while advancing terms. Remove expired contracts after enumeration.
        public long PayWeek(int week)
        {
            if (week != NextWeek) throw new InvalidOperationException("Unexpected or already posted week.");
            long amount = WeeklyExpensesCents;
            CashCents = checked(CashCents - amount);
            int kept = 0;
            long nextTotal = 0;
            for (int i = 0; i < active.Count; i++)
            {
                var entry = active[i];
                entry.Advance();
                if (entry.RemainingWeeks == 0) continue;
                if (kept != i) active[kept] = entry;
                kept++;
                nextTotal = checked(nextTotal + entry.NextCents);
            }
            if (kept < active.Count) active.RemoveRange(kept, active.Count - kept);
            WeeklyContractCents = nextTotal;
            NextWeek++;
            return amount;
        }
    }
}
