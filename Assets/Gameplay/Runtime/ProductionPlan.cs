using System;

namespace MyMangaPublisher.Gameplay
{
    public enum WorkPace { FullProduction, Encouragement, Ideation, Balanced, Easy, CreativeRecovery, Relaxed, Break }
    public enum TickAction { Idle, Production, Motivation, Inspiration, Stress }
    public enum ProductionEvent { None, WritersBlock, Illness, Eureka, Slump }

    // Reuse the 40 possible allocations. Never build an action array per title or per week.
    public readonly struct ProductionPlan
    {
        public const int ClockTicks = 12;
        public readonly int Work, Motivation, Inspiration, Stress;
        public int Total => Work+Motivation+Inspiration+Stress;

        static readonly int[,] Tenths = {
            {10,0,0,0}, {8,2,0,0}, {8,0,2,0}, {7,1,1,1},
            {8,0,0,2}, {6,2,2,0}, {6,0,0,4}, {0,0,0,10}
        };
        public static string Split(WorkPace pace)
        {
            int i=(int)pace;
            return $"{10*Tenths[i,0]}%   {10*Tenths[i,1]}%   {10*Tenths[i,2]}%   {10*Tenths[i,3]}%";
        }

        static readonly ProductionPlan[,] Plans = Build();
        static ProductionPlan[,] Build()
        {
            var plans = new ProductionPlan[Tenths.GetLength(0),5];
            for (int p=0;p<plans.GetLength(0);p++)
                for (int n=8;n<=12;n++) plans[p,n-8] = new ProductionPlan(p,n);
            return plans;
        }

        ProductionPlan(int preset, int ticks)
        {
            var counts = new int[4];
            var remainder = new int[4];
            int left = ticks;
            for (int i=0;i<4;i++)
            {
                int product = ticks*Tenths[preset,i];
                counts[i] = product/10;
                remainder[i] = product%10;
                left -= counts[i];
            }
            // Largest remainder, with ties settled in table order.
            while (left-- > 0)
            {
                int best = 0;
                for (int i=1;i<4;i++) if (remainder[i]>remainder[best]) best=i;
                counts[best]++;
                remainder[best]=-1;
            }
            Work=counts[0]; Motivation=counts[1]; Inspiration=counts[2]; Stress=counts[3];
        }

        public static ProductionPlan For(WorkPace pace, int budget) => Plans[(int)pace,budget-8];

        // A title uses the first Total ticks of the shared week, with work before recovery.
        public TickAction At(int tick)
        {
            if (tick<1 || tick>ClockTicks) throw new ArgumentOutOfRangeException(nameof(tick));
            if (tick>Total) return TickAction.Idle;
            if (tick<=Work) return TickAction.Production;
            if (tick<=Work+Motivation) return TickAction.Motivation;
            return tick<=Work+Motivation+Inspiration ? TickAction.Inspiration : TickAction.Stress;
        }
    }
}
