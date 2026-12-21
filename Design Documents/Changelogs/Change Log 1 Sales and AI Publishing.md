# Change Log 1 Sales and AI Publishing

## Sales and fans

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Approved for testing.** Sales, fan conversion and revenue settlement are still pending in Unity. [Sales](../Sales.md), [Fans](../Fans.md) and [Settings](../Settings.md#sales-and-rankings) own the current rules.

| Area | Previous design | New design |
| --- | --- | --- |
| Opening audience | 830 player fans. Before chapter one, 10% of matching and 2% of other publisher fans followed the series. | Default to zero player fans and no free series followers. Use the same purchase and conversion rules for every chapter and one-shot. |
| Market | Historical decade estimates | Standard starts at 10 million readers in 1980 and adds 10 million per decade through 2020. Keep Historical market size. Choose historical, even or randomized demographic weights independently. |
| Buyers | 70% of series followers plus casual demand from the remaining audience | Count shared followers once under the series. Series followers buy at 100% before modifiers. Publisher-only demand weights quality 70% and Hype 30%. Reach 5% of remaining genre readers after series fans, limited to people following neither. Outside demand weights Hype 70% and quality 30%. |
| Frequency | Schedule scaled all purchases and originally also scaled fan acquisition | Only outside demand scales by 1 weekly, 1.5 biweekly or 3 monthly and for one-shots. Cap each group separately. Keep the draft late penalty of 10% per started interval, maximum 80%, once before rounding. |
| New series fans | Popularity drove growth independently of purchases. The interim version used 10% of all settled copies. | Only buyers outside the series can join. Apply 2% × chapter quality ÷ 80, then applicable bonuses. No second schedule multiplier. Track joint followers separately from publisher fans credited to a title. |
| Retention | No standard combined tier and arc loss | Deduct from opening series fans even when the chapter also gains fans. Use reversed piecewise lines. Mangaka floors 10 / 20 / **35** / 50 / 65 cost up to 9%. Starting 10 points below the prior arc mean costs up to another 6%. Both max out at a 30-point gap. Skip the arc check on its opening chapter. |
| Revenue | $1.50 / $1.75 / $2.00 / $2.25 / $2.50 per copy from the 1980s to 2020s | Magazine pays $0.50 and adds 15% to new series gains. Self-publishing pays $1.00 with no format bonus after prestige 2 Business research. Pay once at release. |

## Comparison cases

The committed design at `57f64da` used 2% × (70% Hype + 30% quality) on remaining readers. Its fan formula used 2% × Hype on the space below a 130% ceiling. The interim draft moved that space into purchases, weighted by 2% × quality. Rates here use normalized scores.

For a neutral weekly release with 1 million genre readers, 100,000 series followers, Hype 60 and quality 80, the committed model sold 81,880 copies. Its Hype-only and Hype-times-quality alternatives sold 80,800 and 78,640. The interim draft sold 89,200 and gained 8,920 fans. See the [current worked example](../Sales.md#release-example) and [timing comparison](../Performance.md#sales-and-fan-settlement).

Earlier experiments included automatic purchases by all publisher fans, 30% outside reach, a flat 20% loss below publisher prestige floors of 5 / 10 / 20 / 30 / 50 and allowing only gains or losses. These are inactive. The current thresholds use mangaka tier.

## AI publishing

**Unity baseline at 3456609.** This entry records the fixed conditions, full production budget and ±10% chapter points roll used in that revision. [Change Log 2 AI](Change%20Log%202%20AI.md) describes the approved replacement. The specialist requirement and player tick system carry forward.

| Area | Previous behavior | Behavior in this revision |
| --- | --- | --- |
| [Starting expertise](../Editors.md#starting-genre-expertise) | Ordinary editors started at 10 / 25 / 40 / 55 / 70 in their main genre by tier. | Roll the main rating once from 10–15 / 15–30 / 30–50 / 50–70 / 70–90. Each of the other five starts at 5 / 10 / 15 / 20 / 25 by tier. The three World Preview starters keep 10 in their main genre and 5 elsewhere. |
| [Eligible editors](../Publishers.md#rival-series-simulation) | A rival could start a title outside the assigned editor’s specialty. | Require the editor’s saved main genre to match the manga. Reject a new mismatch. Keep old mismatched titles and their history without adding points. Players can assign any genre. |
| Weekly work | Balanced used one tick each for Motivation, Inspiration and stress recovery. Repeated losses could exhaust the mangaka. | Use all 8–12 ticks from the editor’s overall level for production in one calculation. No per-tick events, mood drain or new burnout breaks. Finish existing breaks under their original rules. |
| Working conditions | Work and recovery changed the previous week’s values. | Each working week sets Motivation to max(20, Encouragement), Inspiration to max(20, Ideation) and stress to min(80, 100 − Scheduling). |
| [Rival AI settings](../Settings.md#rival-production-difficulty) | Difficulty adjusted output, work costs and recovery. | Default to 150% points per tick. Apply 40% of the normal mood and stress penalties. Keep genre expertise, traits and overload at full strength. Apply difficulty once to new points only (Easy ×0.75, Normal ×1, Hard ×1.25). |
| Release and saves | Chapters accumulated points across weeks. | Keep accumulated points and published scores. Apply one chapter factor at release and score with curve B. Earlier saves keep their difficulty multiplier and adopt the new defaults. |

**Staffing is planned for [Phase 3](../Prototype.md#roadmap).** Unity checks an editor supplied to the simulator. Choosing an available specialist, hiring another or deferring the title is still future work.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Performance</strong></span> Compare [weekly and release timings](../Performance.md#rival-production-comparison) against the former Balanced model. Check [pass rates by tier](../Prototype.md#rival-difficulty-test) with the standard editor pool as well as the expanded test pool.
