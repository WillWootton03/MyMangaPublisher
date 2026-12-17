using System;
using NUnit.Framework;

namespace MyMangaPublisher.Contracts.Tests
{
    public class PublisherBudgetTests
    {
        [Test]
        public void ExamplePaysEveryWeekAndOnlyReservesCoveredWeeks()
        {
            var publisher = PayrollExample.Create();
            var quote = publisher.QuoteBailout(PayrollExample.BankPayoffCents);
            Assert.AreEqual(4640000L, quote.ContractCents);
            Assert.AreEqual(8240000L, quote.ReserveCents);
            Assert.AreEqual(14640000L, quote.PrincipalCents);
            Assert.AreEqual(10000000L, publisher.CashCents);
            for (int week = 1; week <= 12; week++)
            {
                long expected = week <= 4 ? 885000L : week <= 8 ? 685000L : 490000L;
                Assert.AreEqual(expected, publisher.WeeklyExpensesCents);
                Assert.AreEqual(expected, publisher.PayWeek(week));
            }
            Assert.AreEqual(10000000L - quote.ReserveCents, publisher.CashCents);
            Assert.AreEqual(2, publisher.Contracts.Count);
            Assert.AreEqual(8240000L, quote.ReserveCents);
        }

        [Test]
        public void AnnualSalaryIsDistributedAcross48WeeksAndExpires()
        {
            var p = new PublisherBudget(4800000);
            p.Sign(1, PaymentPlan.Salary(4800000, 48));
            for (int i = 1; i <= 48; i++) Assert.AreEqual(100000, p.PayWeek(i));
            Assert.AreEqual(0, p.CashCents);
            Assert.AreEqual(0, p.Contracts.Count);
            Assert.AreEqual(0, p.PayWeek(49));
        }

        [Test]
        public void MonthlySalaryAddsToAnnualSalaryAndExpiresAfterFourWeeks()
        {
            var p = new PublisherBudget();
            p.Sign(1, PaymentPlan.Salary(4800000, 48));
            p.Sign(2, PaymentPlan.MonthlySalary(1000000, 4));
            Assert.AreEqual(2200000, p.QuoteBailout(0).ContractCents);
            for (int i = 1; i <= 4; i++) Assert.AreEqual(350000, p.PayWeek(i));
            Assert.AreEqual(100000, p.PayWeek(5));
        }

        [Test]
        public void MonthlyTitleHasNoFourthWeekBalloonPayment()
        {
            var p = new PublisherBudget();
            p.Sign(1, PaymentPlan.WholeTitle(360000, 4));
            for (int i = 1; i <= 12; i++) Assert.AreEqual(90000, p.PayWeek(i));
            Assert.IsTrue(p.End(1));
            Assert.IsFalse(p.End(1));
            Assert.AreEqual(0, p.PayWeek(13));
        }

        [Test]
        public void RejectsDuplicateAndOutOfSequenceCharges()
        {
            var p = PayrollExample.Create();
            Assert.Throws<ArgumentException>(() => p.Sign(1, PaymentPlan.OneShot(10)));
            Assert.AreEqual(585000, p.WeeklyContractCents);
            p.PayWeek(1);
            Assert.Throws<InvalidOperationException>(() => p.PayWeek(1));
            Assert.Throws<InvalidOperationException>(() => p.PayWeek(3));
            Assert.AreEqual(9115000, p.CashCents);
        }

        [Test]
        public void DelayDefersUnpaidWorkButSalaryContinues()
        {
            var p = new PublisherBudget();
            p.Sign(1, PaymentPlan.OneShot(800000));
            p.Sign(2, PaymentPlan.Salary(4800000, 5));
            p.PayWeek(1);
            p.SetDelay(1, 2);
            Assert.Throws<InvalidOperationException>(() => p.SetDelay(2, 1));
            Assert.AreEqual(100000, p.WeeklyContractCents);
            // Two unpaid production weeks, then two installments. Salary covers all four weeks.
            Assert.AreEqual(2 * 200000 + 4 * 100000, p.ForecastContractCents(4));
            Assert.AreEqual(100000, p.PayWeek(2));
            Assert.AreEqual(100000, p.PayWeek(3));
            Assert.AreEqual(300000, p.PayWeek(4));
            Assert.AreEqual(300000, p.PayWeek(5));
            Assert.AreEqual(200000, p.PayWeek(6));
            Assert.AreEqual(0, p.WeeklyContractCents);
        }

        [Test]
        public void DelaysAndResumingUpdateTheCacheImmediately()
        {
            var p = new PublisherBudget();
            p.Sign(1, PaymentPlan.Chapters(100001, 2, 1));
            Assert.AreEqual(50001, p.PayWeek(1));
            p.SetDelay(1, 14);
            Assert.AreEqual(0, p.QuoteBailout(0).ReserveCents);
            Assert.AreEqual(0, p.WeeklyContractCents);
            p.SetDelay(1, 0);
            Assert.AreEqual(50000, p.WeeklyContractCents);
            Assert.AreEqual(50000, p.PayWeek(2));
            Assert.AreEqual(-100001, p.CashCents);
        }

        [Test]
        public void UnevenCentsAlwaysSettleToSignedTotals()
        {
            var p = new PublisherBudget();
            p.Sign(1, PaymentPlan.OneShot(10001));
            p.Sign(2, PaymentPlan.Arc(10007, 2, 3));
            p.Sign(3, PaymentPlan.Chapters(12345, 4, 3));
            p.Sign(4, PaymentPlan.Salary(1000001, 48));
            p.Sign(5, PaymentPlan.WholeTitle(997, 4, 12));
            long total = 10001 + 10007 + 3 * 12345 + 1000001 + 3 * 997;
            Assert.AreEqual(total, p.ForecastContractCents(48));
            for (int i = 1; i <= 48; i++) p.PayWeek(i);
            Assert.AreEqual(-total, p.CashCents);
            Assert.AreEqual(0, p.Contracts.Count);
        }

        [Test]
        public void ClosingEarlyStopsOnlyFuturePayments()
        {
            var p = new PublisherBudget();
            p.Sign(1, PaymentPlan.Arc(120000, 4, 3));
            Assert.AreEqual(10000, p.PayWeek(1));
            Assert.IsTrue(p.End(1));
            Assert.AreEqual(0, p.QuoteBailout(0).ReserveCents);
            Assert.AreEqual(-10000, p.CashCents);
        }

        [Test]
        public void ForecastMatchesWeekByWeekSimulationFromPartialTerms()
        {
            var p = new PublisherBudget();
            var random = new Random(1980);
            for (int id = 1; id <= 500; id++)
            {
                int interval = 1 << random.Next(3);
                p.Sign(id, PaymentPlan.Chapters(random.Next(1, 1000000), interval, random.Next(1, 16)));
                p.SetDelay(id, random.Next(4));
            }
            p.PayWeek(1);
            p.PayWeek(2);
            long forecast = p.ForecastContractCents(12);
            long paid = 0;
            for (int i = 3; i <= 14; i++)
            {
                long check = 0;
                foreach (var c in p.Contracts) check += c.NextCents;
                Assert.AreEqual(check, p.WeeklyContractCents);
                paid += p.PayWeek(i);
            }
            Assert.AreEqual(forecast, paid);
        }

        [Test]
        public void InvalidTermsCannotChangeTheBudget()
        {
            var p = new PublisherBudget();
            Assert.Throws<ArgumentException>(() => p.Sign(1, default(PaymentPlan)));
            Assert.Throws<ArgumentOutOfRangeException>(() => PaymentPlan.Salary(0, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => PaymentPlan.Chapters(100, 3, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => PaymentPlan.Arc(100, 1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => PaymentPlan.WholeTitle(100, 4, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => p.SetWeeklyCosts(100, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => p.QuoteBailout(-1));
            Assert.AreEqual(0, p.WeeklyExpensesCents);
        }
    }
}
