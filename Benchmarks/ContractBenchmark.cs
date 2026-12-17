using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using MyMangaPublisher.Contracts;
using Entry = MyMangaPublisher.Contracts.PublisherBudget.ActiveContract;

// Compile together with the runtime sources. Only the dictionary baseline uses internal access.
public static class ContractBenchmark
{
    private static long checksum;
    private static StreamWriter output;
    private static int count;

    private static void Measure(string task, Func<long> action)
    {
        // Calibrate each batch, then take the median of seven independent batches.
        var watch = new Stopwatch();
        int iterations = 1;
        do
        {
            watch.Restart();
            for (int i = 0; i < iterations; i++) checksum ^= action();
            watch.Stop();
            if (watch.Elapsed.TotalMilliseconds >= 10) break;
            iterations *= 2;
        } while (iterations < 8388608);
        double[] times = new double[7];
        for (int k = 0; k < times.Length; k++)
        {
            watch.Restart();
            for (int i = 0; i < iterations; i++) checksum ^= action();
            watch.Stop();
            times[k] = watch.Elapsed.TotalMilliseconds * 1000 / iterations;
        }
        Array.Sort(times);
        output.WriteLine("{0},{1},{2:F6},{3:F6},{4:F6},{5}", count, task, times[3], times[0], times[6], iterations);
    }

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args.Length == 2 && args[0] == "--example")
        {
            ExportExample(args[1]);
            return;
        }
        using (output = new StreamWriter(args[0]))
        {
            output.WriteLine("ActiveContracts,Operation,MedianMicroseconds,MinMicroseconds,MaxMicroseconds,IterationsPerBatch");
            foreach (int n in new[] {5, 10, 50, 100, 200, 500, 1000, 10000})
            {
                count = n;
                Run(n);
                output.Flush();
                Console.WriteLine("Finished " + n);
            }
        }
        Console.WriteLine("Checksum " + checksum);
    }

    // The delivery comparison is specific to the five sample agreements, all starting in week 1.
    private static void ExportExample(string path)
    {
        var p = PayrollExample.Create();
        long reserve = p.QuoteBailout(0).ReserveCents;
        long deliveryTotal = 0, weeklyTotal = 0;
        using (var csv = new StreamWriter(path))
        {
            csv.WriteLine("Week,OpeningContracts,EmployeeWages,Rent,MangakaInstallments,WeeklyExpenses,DeliveryExpenses,WeeklyClosingCash,DeliveryClosingCash");
            long deliveryCash = p.CashCents;
            for (int week = 1; week <= 12; week++)
            {
                long delivery = p.WeeklyWagesCents + p.WeeklyRentCents + 100000;
                if (week <= 8) delivery += 100000; // Salary
                if (week == 4) delivery += 800000; // One-shot
                if (week <= 8 && week % 2 == 0) delivery += 190000; // Arc
                if (week % 4 == 0) delivery += 360000; // Whole title
                deliveryCash -= delivery;
                deliveryTotal += delivery;
                int active = p.Contracts.Count;
                long installments = p.WeeklyContractCents;
                long charge = p.PayWeek(week);
                weeklyTotal += charge;
                csv.WriteLine("{0},{1},{2:F2},{3:F2},{4:F2},{5:F2},{6:F2},{7:F2},{8:F2}",
                    week, active, p.WeeklyWagesCents / 100m, p.WeeklyRentCents / 100m,
                    installments / 100m, charge / 100m, delivery / 100m, p.CashCents / 100m, deliveryCash / 100m);
            }
        }
        if (deliveryTotal != reserve || weeklyTotal != reserve)
            throw new Exception("The 12-week example does not reconcile.");
        Console.WriteLine("Both schedules reconcile to $" + (reserve / 100m).ToString("N2"));
    }

    private static void Run(int n)
    {
        var budget = new PublisherBudget();
        budget.SetWeeklyCosts(252000, 48000);
        var map = new Dictionary<int, Entry>(n);
        var ids = new int[4096];
        var rng = new Random(1980);
        for (int i = 0; i < ids.Length; i++) ids[i] = rng.Next(1, n + 1);
        var plans = new[] { PaymentPlan.OneShot(800000), PaymentPlan.Chapters(100000, 1, 30),
            PaymentPlan.Arc(760000, 2, 4), PaymentPlan.Salary(4800000, 8), PaymentPlan.WholeTitle(360000, 4) };
        for (int id = 1; id <= n; id++)
        {
            budget.Sign(id, plans[(id - 1) % 5]);
            Entry entry;
            budget.TryGet(id, out entry);
            map.Add(id, entry);
        }
        if (budget.WeeklyContractCents != n / 5 * 585000L ||
            budget.QuoteBailout(0).ContractCents != n / 5 * 4640000L)
            throw new Exception("Example totals do not match");
        int cursor = 0;
        Measure("List lookup", () => {
            Entry entry;
            if (!budget.TryGet(ids[cursor++ & 4095], out entry)) throw new Exception();
            return entry.NextCents;
        });
        cursor = 0;
        Measure("Dictionary lookup", () => map[ids[cursor++ & 4095]].NextCents);
        Measure("List sum", () => {
            long sum = 0;
            var entries = budget.Contracts;
            for (int k = 0; k < entries.Count; k++) sum += entries[k].NextCents;
            return sum;
        });
        Measure("Dictionary sum", () => {
            long sum = 0;
            foreach (var entry in map.Values) sum += entry.NextCents;
            return sum;
        });
        Measure("Cached sum", () => budget.WeeklyContractCents);
        Measure("12-week quote", () => budget.QuoteBailout(6400000).PrincipalCents);
        cursor = 0;
        long mapTotal = budget.WeeklyContractCents;
        Measure("Dictionary end and sign", () => {
            int id = ids[cursor++ & 4095];
            mapTotal -= map[id].NextCents;
            map.Remove(id);
            var replacement = new Entry(id, plans[(id - 1) % 5]);
            map.Add(id, replacement);
            mapTotal += replacement.NextCents;
            return mapTotal;
        });
        cursor = 0;
        Measure("List end and sign", () => {
            int id = ids[cursor++ & 4095];
            if (!budget.End(id)) throw new Exception();
            budget.Sign(id, plans[(id - 1) % 5]);
            return budget.WeeklyContractCents;
        });
        if (mapTotal != budget.WeeklyContractCents) throw new Exception("Total mismatch");
        // Long-lived titles keep the population constant across timed batches.
        var recurring = new PublisherBudget();
        for (int i = 1; i <= n; i++)
            recurring.Sign(i, PaymentPlan.WholeTitle(90001 + i, 1 << (i % 3)));
        Measure("Post recurring week", () => recurring.PayWeek(recurring.NextWeek));
    }
}
