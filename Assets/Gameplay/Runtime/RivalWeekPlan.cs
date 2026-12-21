using System;

namespace MyMangaPublisher.Gameplay
{
    public enum RivalWeekMode { Balanced, Recovery, Maintain }

    // Shares of one weekly budget. Never round to player actions or allocate a tick array.
    public readonly struct RivalWeekPlan
    {
        public readonly RivalWeekMode Mode;
        public readonly double Production, Motivation, Inspiration, Stress;
        public readonly float ClosingMotivation, ClosingInspiration, ClosingStress;

        public static double Target(int level) => 30 + 70d * (level - 1) / 29;

        // A negative gap is spare capacity. It can absorb work before recovery is needed.
        readonly struct Need
        {
            readonly double gap, cost, recovery;
            public Need(double gap, double cost, double recovery)
            {
                this.gap = gap;
                this.cost = cost;
                this.recovery = recovery;
            }

            public double Units(double work) => Math.Max(0, gap + cost * work) / recovery;
            public double Change(double work, double units) => units * recovery - cost * work;

            public void AddDemand(double work, ref double fixedUnits, ref double slope)
            {
                if (gap + cost * work <= 0) return;
                fixedUnits += gap / recovery;
                slope += cost / recovery;
            }
        }

        // Solve work + sum(max(0, gap + work * cost) / recovery) = budget.
        // Starting at full work, each correction can remove a condition from the sum.
        static double MaxWork(int budget, Need m, Need i, Need s)
        {
            double work = budget;
            for (int pass = 0; pass < 4; pass++)
            {
                double fixedUnits = 0, slope = 1;
                m.AddDemand(work, ref fixedUnits, ref slope);
                i.AddDemand(work, ref fixedUnits, ref slope);
                s.AddDemand(work, ref fixedUnits, ref slope);
                double next = (budget - fixedUnits) / slope;
                if (next <= budget * .25) return budget * .25;
                if (next >= work) break;
                work = next;
            }
            return work;
        }

        public RivalWeekPlan(Employee editor, Mangaka artist, Genre genre, bool hasIntervened)
        {
            int budget = editor.WeeklyTicks, extra = budget - 8;
            double target = Target(editor.level), ceiling = 100 - target;
            int scheduling = editor.Rating(Skill.Scheduling) - 50;
            double stressCost = (1 - scheduling * (scheduling < 0 ? .002 : .004))
                              * (1 - .0015 * artist.expertise[(int)genre]);
            var m = new Need(target - artist.motivation, 1, 2 + .05 * editor.Rating(Skill.Encouragement) + extra);
            var i = new Need(target - artist.inspiration, 1, 2 + .05 * editor.Rating(Skill.Ideation) + extra);
            var s = new Need(artist.stress - ceiling, stressCost, 4.5 + extra);

            double work = budget - 3, motivation = 1, inspiration = 1, stress = 1;
            // Compare at the precision of saved conditions to avoid false breaches at fractional targets.
            bool breach = artist.motivation < (float)target || artist.inspiration < (float)target ||
                          artist.stress > (float)ceiling;
            bool maintain = hasIntervened && !breach &&
                (m.Units(work) > 1 || i.Units(work) > 1 || s.Units(work) > 1);
            Mode = breach ? RivalWeekMode.Recovery : maintain ? RivalWeekMode.Maintain : RivalWeekMode.Balanced;
            if (breach || maintain)
            {
                work = MaxWork(budget, m, i, s);
                motivation = m.Units(work);
                inspiration = i.Units(work);
                stress = s.Units(work);
                double total = motivation + inspiration + stress;
                if (total > budget - work)
                {
                    // The work floor leaves too little recovery time. Share it in proportion to need.
                    double scale = (budget - work) / total;
                    motivation *= scale;
                    inspiration *= scale;
                    stress *= scale;
                }
            }

            Production = work / budget;
            Motivation = motivation / budget;
            Inspiration = inspiration / budget;
            Stress = stress / budget;
            ClosingMotivation = (float)Math.Clamp(artist.motivation + m.Change(work, motivation), 0, 100);
            ClosingInspiration = (float)Math.Clamp(artist.inspiration + i.Change(work, inspiration), 0, 100);
            double remainingStress = artist.stress - s.Change(work, stress);
            // Round off cancellation noise at the level-30 ceiling of exactly zero.
            ClosingStress = remainingStress < 1e-10 ? 0 : (float)Math.Min(100, remainingStress);
        }
    }
}
