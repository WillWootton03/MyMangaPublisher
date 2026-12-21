# Chapter Quality

Player titles earn points per production tick. [Rivals](Publishers.md#rival-series-simulation) earn one contribution from the production share of each week. The [AI defaults](Settings.md#rival-production-difficulty) apply 40% of the mood and stress penalties and 150% output before difficulty. Both paths score accumulated points with curve B at release.

## From skills to points

1. Weight the six skills using the genre table. For Seinen, Story 80, Dialogue 70, Art 40, Characters 50, Paneling 30 and Worldbuilding 20 give an effective skill of 68.
2. Convert effective skill to points per step. Count each main skill below 15 and each secondary skill below 10. Deduct 10% of base points per shortfall in one combined penalty.
3. Multiply the adjusted rate by final [arc fit](Story%20Arcs.md#calculating-fit) once. Store that **per-production-tick base** on the arc. Changes to the six skills affect the next arc.
4. The [calendar](Calendar%20and%20Simulation.md#period-processors) advances 12 ticks per week. For the player, only [allocated production ticks](Mangaka.md#pace-stress-and-moods) add points. Other activities can affect later ticks.
5. At publication score the accumulated total once using [curve B](#modifiers-and-diminishing-returns). Give every released chapter equal weight in arc and series averages.

| Genre | Main (40% each) | Secondary (7.5% each) | Minor (2.5% each) |
| --- | --- | --- | --- |
| Kodomo | Art, Characters | Story, Paneling | Dialogue, Worldbuilding |
| Shonen | Story, Characters | Worldbuilding, Art | Paneling, Dialogue |
| Shojo | Characters, Art | Story, Dialogue | Paneling, Worldbuilding |
| Seinen | Story, Dialogue | Art, Characters | Paneling, Worldbuilding |
| Josei | Dialogue, Story | Characters, Art | Paneling, Worldbuilding |
| Gekiga | Story, Art | Dialogue, Paneling | Characters, Worldbuilding |

### Points per work step

Use the unrounded effective skill S throughout production.

- For S from 0 to 10, use 0.5 + 0.05 × S.
- For S from 10 to 100, use S ÷ 10.

Both formulas give 1 at skill 10. The 0.5 minimum applies before skill penalties, arc fit and chapter modifiers. A break still produces zero points.

| Effective skill | 0 | 2 | 6 | 10 | 30 | 65 | 72 | 72.5 | 100 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Points per work step | 0.5 | 0.6 | 0.8 | 1 | 3 | 6.5 | 7.2 | 7.25 | 10 |

## Production schedules

**2C · Option B.** The signed schedule determines active production weeks. Use the [calendar](Calendar%20and%20Simulation.md#release-schedules) and the assigned editor’s [weekly budget](Editors.md#skills). Breaks defer production. Split schedules spend some usable ticks on recovery. No minimum point gate or production size applies.

| Release schedule | Active weeks | Clock ticks | Usable ticks at full production | Target for 100% |
| --- | ---: | ---: | ---: | ---: |
| Weekly | 1 | 12 | 8–12 | 150 |
| Every two weeks | 2 | 24 | 16–24 | 270 |
| Monthly | 4 | 48 | 32–48 | 480 |
| One-shot | 4 | 48 | 32–48 | 480 |

At 10 points per tick and 12 production ticks per week, a monthly title earns 480 points. Weekly and biweekly titles earn 120 and 240. These reference totals are before situational bonuses. With curve B the three scores are 100%, 96% and 98% respectively. A one-shot follows monthly scoring and keeps its [separate XP](#mangaka-skill-xp).

## Modifiers and diminishing returns

**Each production tick.** Read current values before charging that tick’s costs. Use decimal rates. Multiply the locked rate by the two mood factors and one additive factor.

`earned = max(0, lockedRate × inspirationFactor × motivationFactor × (1 + sumOfSignedModifiers))`

For example, at rate 8, both moods 50, stress 50, editor expertise 75, mangaka expertise 20 and no other effects, earn `8 × 0.625 × 0.625 × (1 − 0.10 + 0.10 + 0.03) = 3.21875`. Add to the unrounded title total. Then apply [tick costs](Mangaka.md#pace-stress-and-moods). Recovery never subtracts prior points. A zero-point work tick still counts.

**2D · Option B.** At release set `x = clamp(100 × accumulatedPoints ÷ target, 0, 100)`. Find the band containing x. Quality equals its lower quality endpoint plus the weight times the amount of x above its lower input endpoint. Keep the exact fraction 1/3. This gives the unrounded base quality. For player titles, use that value directly. For rivals, apply the final-quality roll below. Clamp to 0–100 and round once to the nearest whole percent, halves up. If accumulated points fall short of the full target, cap the saved and displayed score at 99. For example, a calculated 99.6% below target scores 99%.

| Share of target reached | Chapter quality | Weight within this band |
| --- | --- | ---: |
| 0–20% | 0–60% | 3 |
| 20–40% | 60–80% | 1 |
| 40–60% | 80–90% | 1/2 |
| 60–75% | 90–95% | 1/3 |
| 75–100% | 95–100% | 1/5 |

At 50% of the target, quality is 80 + (50 − 40) × 1/2 = 85%. The joins give exactly 60, 80, 90 and 95%. A score of zero stays zero.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Point targets and scoring curve.** Compare the 150, 270 and 480 targets across all five tiers, editor budgets and schedules. Watch for excessive scores above 95, particularly on monthly titles. Verify that early weekly chapters earn useful quality without flattening the difference between veterans and elites.

**Save and debug.** [Manga](Manga.md#player-interface-and-saves) owns the locked rate, running points, completed weeks, current allocation and cursor. Save pending decisions and deterministic random state with the clock. Never replay work after reload, a pace change or an editor replacement. Record accrued totals before resetting chapter progress. Only debugging exposes point calculations. Show the player quality percentages.

### Rival chapter quality

At publication, draw one seeded multiplier from **0.95 to 1.05** on the rival stream. Multiply the **unrounded quality from curve B** by that factor before applying the shared rounding and 100% rule. This replaces the former chapter points roll. Keep the separate ±10% arc-start factor locked in the rate. Never reroll on reload or on the intervening weeks of a longer schedule.

| Example | Base quality | Final result |
| --- | ---: | --- |
| 45 of 150 points | 70% | 66.5–73.5% before rounding, 67–74% saved at the endpoints |
| Less than the target | 99.6% | Even a positive roll can save at most 99% |
| Full target | 100% | 95–100% after the roll and cap |

Use the same saved score for chapter history, arc averages, popularity, sales, fan changes and awards. The modifier is relative to base quality. A 70% chapter can move by 3.5 percentage points.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **AI final quality.** Test ±5% against ±2%, ±10% and ±15% on the same chapters and seeds. Compare tier pass rates and fan losses near the cutoffs.

### Cap alternatives for later testing

For comparison only, the retired 130% cap test used base 100, ordinary bonuses +40%, traits +10% and research +10%. Capping everything gave 130, exempting traits and research gave 150, and exempting research alone gave 140. Keep these inactive together with the [editor ceiling experiments](Ideas%20for%20Development.md#editor-quality-ceilings).

### Chapter modifier values

| Input | Test value |
| --- | --- |
| Inspiration | Multiply by `0.25 + 0.0075 × Inspiration` for available potential. |
| Motivation | Multiply available potential by `0.25 + 0.0075 × Motivation` for realized output. |
| Stress | Subtract 0.002 per point from the additive factor. Stress 50 gives −10%. |
| Editor genre expertise E | Add `0.004 × (E − 50)`, bounded to ±20%. Use the manga’s genre. |
| Mangaka genre expertise | Add 0.0015 per level in the published genre. |
| Player swing | Unity already draws one seeded modifier per production tick, default ±10% and adjustable from 0 to 10%. Recovery and publication draw nothing for the player. |
| Other effects | Add applicable trait, research and event rates once. Subtract the [editor overload penalty](Editors.md#editor-overload) once. |

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Editor genre expertise.** Each level adds 0.4 percentage points to the production modifier. Compare 0, 25, 50, 75 and 100 (−20%, −10%, 0%, +10%, +20%) against the ±10% alternative. Hold level, title and moods fixed. Check whether a mismatched editor still lets an elite mangaka reach 100 too easily.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Compounding moods.** Both moods at 50 yield 39.0625% of potential before other modifiers. Test sustained publishing and recovery from low values over a full arc, including an eight-tick editor. Track any spiral of low scores and falling moods.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Production swing.** Replay identical seeds at 0%, ±5% and ±10%. Compare score variance across week lengths and verify that saves never reroll completed ticks.

**80 · Stress (A, testing).** Apply the penalty once using fractional stress. Stress of 50 gives −10% and 80 gives −16%. Reaching 100 during production still allows a scheduled release that week. The [mandatory hiatus](Mangaka.md#pace-stress-and-moods) begins the following week.

**Alternative C (inactive).** If low stress hurts production too much, test no penalty through 50 stress. Above 50, subtract 0.4 percentage points per excess point, reaching 20% at 100. Replace A with C for that test.

**Score guide.** Low scores are expected for new publishers. Interpret results in light of prestige.

| Score | Meaning |
| --- | --- |
| 50 | Average |
| 60 | Better than average |
| 70 | Good |
| 80 | Very good |
| 90 | Exceptional |
| 100 | Masterpiece |

## Art and Characters scores

Use the final chapter quality and the mangaka’s skills immediately before chapter XP for player and rival releases. These award scores leave quality and XP unchanged.

| Prototype score | Formula | Example with overall quality 80 |
| --- | --- | --- |
| Art | 0.70 × Art skill + 0.30 × overall quality | Art 95 gives 90.5 |
| Characters | 0.70 × Characters skill + 0.30 × overall quality | Characters 60 gives 66 |

Keep fractional scores in the [annual award totals](Awards.md#specialist-scores). Later skill gains leave past scores unchanged.

### Alternative for testing later

The prototype has one combined target per release cycle. A future model could assign each of the six skills its own point target for a score of 100 and track actual points by manga and mangaka across the year. See [skill targets and annual totals](Ideas%20for%20Development.md#skill-targets-and-annual-totals) for an example.

## Mangaka skill XP

**Prototype B.** At publication, derive the serialized chapter’s XP pool from its scheduled production weeks × the configured rate (100 base XP per week). A one-shot earns **600 base XP** once on publication. Both use the 70/30 split. Postponements add no XP.

| Schedule | Base XP per release | Releases per uninterrupted 48-week year | Annual base XP |
| --- | ---: | ---: | ---: |
| Weekly | 100 | 48 | 4,800 |
| Every two weeks | 200 | 24 | 4,800 |
| Monthly | 400 | 12 | 4,800 |

Split the chapter pool before applying growth modifiers. Allocate 70% using the [genre weights](#from-skills-to-points) and divide 30% equally across all six skills. Each skill receives a baseline of 5% even at skill level zero. Preserve fractional XP across chapters.

**Base XP per skill = chapter XP pool × (0.70 × genre weight + 0.05)**

| Skill role | Shonen example | Genre weight per skill | Share of XP per skill | XP per skill from 100 |
| --- | --- | ---: | ---: | ---: |
| Main | Story, Characters | 40% | 33% | 33 |
| Secondary | Worldbuilding, Art | 7.5% | 10.25% | 10.25 |
| Minor | Paneling, Dialogue | 2.5% | 6.75% | 6.75 |

The six shares total 100% before modifiers. Apply the [growth formula](Mangaka.md#growth) separately to each skill up to its hidden cap. Award [mangaka genre XP](Mangaka.md#genres) separately at publication.

## Balancing reference

**Calculator regression test.** Compare the same preferred-genre title across editor levels at full production. Use the highest starting rolls with both positive tags on main skills. Hold both moods and stress at 50 for this control, with editor expertise 100, full fit and no other modifiers or swing. In an ordinary game the moods and stress change each tick. Maximum Potential uses the highest possible skill caps and genre level 100. It is an endgame benchmark.

| Mangaka | Effective skill | Genre expertise | Weekly, 8 ticks | Weekly, 10 ticks | Weekly, 12 ticks | Monthly or one-shot, 12 ticks per week |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Amateur | 15.625 | 1 | 11% | 13% | 16% | 20% |
| Semi-pro | 31.125 | 10 | 22% | 27% | 33% | 41% |
| Professional | 50.75 | 25 | 36% | 45% | 54% | 63% |
| Veteran | 69.25 | 45 | 51% | 61% | 65% | 72% |
| Super Elite | 81.25 | 70 | 60% | 65% | 71% | 78% |
| Maximum Potential | 91.25 | 100 | 64% | 70% | 76% | 82% |

Also replay the [starting skill ranges](Mangaka.md#skills-and-passions) at their midpoints on Seinen with 80% fit. Compare Story, Dialogue, Art, Characters, Paneling, Worldbuilding against Art, Characters, Story, Paneling, Dialogue, Worldbuilding in descending passion order. Apply each shortfall once. Compare ordinary and maximum rolls using the current curve.

## Related documents

[Chapter Quality UML](Diagrams/Chapter%20Quality.md#class-diagram) · [System relationships](Diagrams/Chapter%20Quality.md#relation-diagram)

[Manga](Manga.md), [Mangaka](Mangaka.md), [Story Arcs](Story%20Arcs.md), [Editors](Editors.md)
