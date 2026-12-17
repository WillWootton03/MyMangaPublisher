namespace MyMangaPublisher.Contracts
{
    // Fixtures from the design example. No production data or other modules required.
    public static class PayrollExample
    {
        public const long BankPayoffCents = 6400000L;

        public static PublisherBudget Create()
        {
            var publisher = new PublisherBudget(10000000L);
            publisher.SetWeeklyCosts(252000L, 48000L);
            publisher.Sign(1, PaymentPlan.OneShot(800000L));
            publisher.Sign(2, PaymentPlan.Chapters(100000L, 1, 30));
            publisher.Sign(3, PaymentPlan.Arc(760000L, 2, 4));
            publisher.Sign(4, PaymentPlan.Salary(4800000L, 8));
            publisher.Sign(5, PaymentPlan.WholeTitle(360000L, 4));
            return publisher;
        }
    }
}
