using System;

namespace MyMangaPublisher.Contracts
{
    public enum ContractKind { OneShot, PerChapter, PerArc, Salary, WholeTitle }

    // Signed amounts are in cents, after negotiation, discounts and difficulty.
    public readonly struct PaymentPlan
    {
        public ContractKind Kind { get; }
        public long PriceCents { get; }
        public int CycleWeeks { get; }
        public int? TermWeeks { get; }

        private PaymentPlan(ContractKind kind, long price, int cycle, int? term)
        {
            if (price <= 0) throw new ArgumentOutOfRangeException(nameof(price));
            if (cycle <= 0 || term <= 0) throw new ArgumentOutOfRangeException(nameof(term));
            Kind = kind;
            PriceCents = price;
            CycleWeeks = cycle;
            TermWeeks = term;
        }

        private static int Interval(int weeks)
        {
            if (weeks != 1 && weeks != 2 && weeks != 4)
                throw new ArgumentOutOfRangeException(nameof(weeks), "Use 1, 2 or 4 weeks per release.");
            return weeks;
        }

        public static PaymentPlan OneShot(long totalCents) =>
            new PaymentPlan(ContractKind.OneShot, totalCents, 4, 4);

        public static PaymentPlan Chapters(long perChapterCents, int interval, int chapters) =>
            new PaymentPlan(ContractKind.PerChapter, perChapterCents, Interval(interval),
                checked(interval * chapters));

        public static PaymentPlan Arc(long negotiatedTotalCents, int interval, int chapters)
        {
            int weeks = checked(Interval(interval) * chapters);
            return new PaymentPlan(ContractKind.PerArc, negotiatedTotalCents, weeks, weeks);
        }

        public static PaymentPlan Salary(long annualCents, int weeks) =>
            new PaymentPlan(ContractKind.Salary, annualCents, 48, weeks);

        public static PaymentPlan MonthlySalary(long monthlyCents, int weeks) =>
            new PaymentPlan(ContractKind.Salary, monthlyCents, 4, weeks);

        // Omit the end date until an ending is known. Never query the hidden story target.
        public static PaymentPlan WholeTitle(long perChapterCents, int interval, int? knownWeeks = null) =>
            new PaymentPlan(ContractKind.WholeTitle, perChapterCents, Interval(interval), knownWeeks);

        // Difference between two rounded cumulative amounts. The remainder calculation
        // limits rounding to half a cent, even for a partial year or an uneven arc total.
        public long CentsFor(int paidWeeks, int count)
        {
            if (paidWeeks < 0 || count < 0) throw new ArgumentOutOfRangeException();
            if (count == 0) return 0;
            long remainder = PriceCents % CycleWeeks;
            long carry = ((long)(paidWeeks % CycleWeeks) * remainder + CycleWeeks / 2) % CycleWeeks;
            return checked((PriceCents / CycleWeeks) * count + (carry + remainder * count) / CycleWeeks);
        }
    }
}
