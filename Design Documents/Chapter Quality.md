# Chapter Quality

Score player chapters at release. [Rival publishers](Publishers.md#rival-series-simulation) use a simplified production model.

## From skills to points

1. Weight the six skills using the genre table. For Seinen, Story 80, Dialogue 70, Art 40, Characters 50, Paneling 30 and Worldbuilding 20 give an effective skill of 68.
2. Convert effective skill to points per step. Count each main skill below 15 and each secondary skill below 10. Deduct 10% of base points per shortfall in one combined penalty.
3. Multiply the adjusted points per step by scheduled steps and [arc fit](Story%20Arcs.md#calculating-fit). Lock this base for the arc. Gains in the mangaka’s six production skills affect the next arc.
4. Accumulate [weekly production points](#modifiers-and-diminishing-returns). At release, cap the chapter total at 130% of the locked arc base, then apply diminishing returns once.
5. Divide credited points by the cycle maximum, multiply by 100, clamp to 0–100 and round once to a whole score. Give each published chapter equal weight in arc and series averages.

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

Read the publication schedule from the current contract. Derive the production weeks from that schedule and multiply by the calendar’s work steps per week. Use the monthly schedule for a one-shot and its separate [XP award](#mangaka-skill-xp). Keep the cycle maximum in [Settings](Settings.md#chapter-quality-and-xp).

Each uninterrupted [release schedule](Calendar%20and%20Simulation.md#release-schedules) uses 480 steps per year. Scoring targets differ by cycle.

| Cycle | Work steps per chapter | Max points |
| --- | --- | --- |
| Weekly | 10 | 110 |
| Every two weeks | 20 | 210 |
| Monthly | 40 | 350 |

**Sample quality at 80% fit.** Each schedule shows the unmodified score and the score at the 130% production cap.

| Effective skill | Points per work step | Weekly | Every two weeks | Monthly |
| --- | --- | --- | --- | --- |
| 30 | 3 | 22 / 28 | 23 / 30 | 27 / 36 |
| 50 | 5 | 36 / 47 | 38 / 50 | 46 / 59 |
| 75 | 7.5 | 55 / 71 | 57 / 74 | 69 / 85 |
| 90 | 9 | 65 / 83 | 69 / 85 | 81 / 92 |
| 100 | 10 | 73 / 87 | 76 / 90 | 86 / 96 |

## Modifiers and diminishing returns

**87 · Weekly accumulation (A, testing).** Divide the locked chapter base by the scheduled production weeks (1, 2 or 4). Each active week, apply that week’s pace and modifiers to its share only.

**Weekly points = max(0, (locked chapter base ÷ scheduled weeks) × pace × (1 + sum of modifiers))**

**3A · Minimum weekly production.** Apply the floor to each active week before adding its contribution to chapter progress. With 100 base points, normal pace and −106% in modifiers, the week contributes zero. If the chapter already had 60 points, it keeps all 60. The active week still counts toward the schedule.

Add [genre expertise](Mangaka.md#genre-expertise-and-production), traits, research, editor skill, [editor overload](Editors.md#editor-overload), moods, stress and random variation once. Use decimal rates. Calculate XP separately.

Save the unrounded running total and progress. A paused week adds no points and consumes no production week. Changes in stress, mood, pace or assigned editor never alter completed work. At release, use the accumulated total without reapplying modifiers.

**Saved progress and debugging.** [Manga](Manga.md#player-interface-and-saves) keeps the locked base, completed production weeks and unrounded accumulated points needed to resume an unfinished chapter. On release, use that total as the raw input. Calculate capped and credited points once, then store the final score in chapter history and the specialist results in [annual totals](Awards.md#specialist-scores). Clear the completed chapter’s working total. The [debug view](Performance.md#debug-view) can capture all three intermediate values during scoring. Keep those details out of player screens and permanent chapter history.

**Monthly example.** With a locked base of 240, each week starts at 60 points. An editor giving +10% for two weeks contributes 66 points each week. A replacement giving −10% contributes 54 each week. With full pace and all other modifiers at zero, 66 + 66 + 54 + 54 = 240. This is below both the cap and the first diminishing-returns threshold. Quality rounds to **69** (240 ÷ 350 × 100).

### Cap alternatives for later testing

For a base of 100, assume ordinary modifiers total +40%, traits add +10% and research adds +10%. Each bonus uses the original base. The table shows raw points before diminishing returns.

| Rule | Apply before the 130% limit | Add after the limit | Raw points |
| --- | --- | --- | ---: |
| A — prototype | All modifiers | None | 130 |
| B — alternative | Ordinary modifiers | Trait and research bonuses | 150 |
| C — alternative | Ordinary modifiers and traits | Research bonuses | 140 |

All three retain diminishing returns and the final 100 ceiling.

### Chapter modifier values

| Modifier | Effect on points |
| --- | --- |
| Stress | A (testing) subtracts 0.2 percentage points per stress point from chapter production, up to 20% at 100 stress. |
| Inspiration | -10% at 0, no change at 50, +10% at 100 |
| Motivation | -10% at 0, no change at 50, +10% at 100 |
| Creativity | -10% at 0, no change at 50, +10% at 100 |
| Effective editor skill | -15% at 0, no change at 50, +15% at 100 |
| Random swing | Default ±10%, adjustable from 0% to ±10%. Each active player title rolls once per working week. Add the result to that week’s production modifiers. |

🟡 <span style="color:#FFEB3B;background-color:#161B22"><strong>Light · Balancing</strong></span> **Weekly production swing.** Compare ±10% with the previous ±5% and a 0% control. Replay the same titles and starting conditions across multiple seeds. Check whether weekly releases feel too erratic or obscure the impact of mood and stress. Compare with two- and four-week schedules, which combine several rolls. At normal pace a 60-point weekly base can gain or lose up to 6 points from the roll. Apply the usual chapter cap and scoring rules at release.

**80 · Stress (A, testing).** Apply the penalty once using fractional stress. Stress of 50 gives −10% and 80 gives −16%. Reaching 100 during production still allows a scheduled release that week. The [mandatory hiatus](Mangaka.md#pace-stress-and-moods) begins the following week.

**Alternative C (inactive).** If low stress hurts production too much, test no penalty through 50 stress. Above 50, subtract 0.4 percentage points per excess point, reaching 20% at 100. Replace A with C for that test.

For each of the three moods, every 5 points above or below 50 adds or subtracts 1 percentage point from the production modifier.

**Editor influence (prototype).** Read the assigned [editor’s effective skill](Editors.md#skills) for the series genre without rounding. Add (effective editor skill − 50) × 0.3 percentage points to the chapter point modifiers, limited to ±15%. For example, Story 80, Art Direction 60 and genre expertise 70 give an effective 70 and a +6% modifier.

Test low- and high-skill editors with the same strong mangaka before trying the [optional editor ceilings](Ideas%20for%20Development.md#editor-quality-ceilings).

At effective skill 75, production is 7.5 points per step. With no skill penalties, ten steps at 80% fit give a base of 60. Three moods at 75 add 15% together. Editor skill 70 adds 6%. Level 1 genre expertise adds 0.15%. With no stress or random swing, 60 × 1.2115 = 72.69. This stays below the first weekly diminishing-returns threshold of 88. The final weekly quality is 72.69 ÷ 110 × 100 = **66**.

**Diminishing returns.** The following costs apply to successive bands of credited points. Scoring 100 requires raw points equal to 130% of the cycle maximum. The production cap uses the locked arc base instead.

| Credited share of the maximum | Raw points per 1 point |
| --- | --- |
| Up to 80% | 1 |
| 80% to 90% | 2 |
| 90% to 100% | 3 |

**Prototype A.** At 10 points per step and 100% fit, the current formulas produce these limits without a separate score cap.

| Schedule | Locked base | Raw cap | Raw points needed for 100 | Best rounded score |
| --- | ---: | ---: | ---: | ---: |
| Weekly | 100 | 130 | 143 | 96 |
| Every two weeks | 200 | 260 | 273 | 98 |
| Monthly | 400 | 520 | 455 | 100 |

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

**Seinen examples.** Compare typical and maximum-modifier quality at 80% fit. Use the midpoint of each [starting range](Mangaka.md#skills-and-passions) in table order, using the neutral midpoint twice. The fully developed cap examples use 100, 90, 80, 80, 70, 60. Assign them in the following order.

- Seinen-shaped build — Story, Dialogue, Art, Characters, Paneling, Worldbuilding.
- Kodomo-shaped build — Art, Characters, Story, Paneling, Dialogue, Worldbuilding.

Rates are shown before the combined minimum-skill penalty. Apply that penalty once when calculating the base. The weekly gap compares the two rounded typical weekly scores.

| Mangaka | Effective skill | Points per step | Penalty | Weekly | Every two weeks | Monthly | Weekly gap |
| --- | ---: | ---: | ---: | --- | --- | --- | ---: |
| Seinen-shaped, prestige 2 | 26.375 | 2.6375 | 0% | 19 / 25 | 20 / 26 | 24 / 31 |  |
| Kodomo-shaped, prestige 2 | 12.875 | 1.2875 | 10% | 8 / 11 | 9 / 11 | 11 / 14 | 11 |
| Seinen-shaped, prestige 3 | 45.75 | 4.575 | 0% | 33 / 43 | 35 / 45 | 42 / 54 |  |
| Kodomo-shaped, prestige 3 | 28.5 | 2.85 | 0% | 21 / 27 | 22 / 28 | 26 / 34 | 12 |
| Seinen-shaped, prestige 4 | 64.25 | 6.425 | 0% | 47 / 61 | 49 / 64 | 59 / 76 |  |
| Kodomo-shaped, prestige 4 | 44.25 | 4.425 | 0% | 32 / 42 | 34 / 44 | 40 / 53 | 15 |
| Seinen-shaped, prestige 5 | 76.25 | 7.625 | 0% | 55 / 72 | 58 / 76 | 70 / 85 |  |
| Kodomo-shaped, prestige 5 | 62.75 | 6.275 | 0% | 46 / 59 | 48 / 62 | 57 / 75 | 9 |
| Seinen-shaped, max skills | 91.25 | 9.125 | 0% | 66 / 83 | 70 / 85 | 82 / 93 |  |
| Kodomo-shaped, max skills | 77.75 | 7.775 | 0% | 57 / 74 | 59 / 77 | 71 / 86 | 9 |
| Perfect (all 100) | 100 | 10 | 0% | 73 / 87 | 76 / 90 | 86 / 96 | |

The typical weekly gap ranges from 9 to 15 points at prestige levels 2–5 and is 9 points at the example caps.

## Related documents

[Chapter Quality UML](Diagrams/Chapter%20Quality.md#class-diagram) · [System relationships](Diagrams/Chapter%20Quality.md#relation-diagram)

[Manga](Manga.md), [Mangaka](Mangaka.md), [Story Arcs](Story%20Arcs.md), [Editors](Editors.md)
