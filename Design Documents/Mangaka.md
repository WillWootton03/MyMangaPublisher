# Mangaka

A mangaka works on one title at a time. Skills and preferences affect production and career growth.

## Stats

| Stat | Range | What it does |
| --- | --- | --- |
| 6 skills | 0–100 each | Genre weights determine each skill’s contribution |
| Potential cap | Hidden per skill | Draw between starting skill and the tag maximum. The maxima are 100 for Burning Passion, 90 for Passion, 80 for Neutral, 70 for Dislike and 60 for Hate. Show [Scouting estimates](Editors.md#scouting-forecasts). |
| Inspiration and Motivation | 0–100 each | Multiply [production](Chapter%20Quality.md#chapter-modifier-values) by each mood’s effectiveness. Creativity is reserved at 50 with no effect or editable control. |
| Stress | 0–100 | [Linear production penalty](Chapter%20Quality.md#chapter-modifier-values) of 0.2 percentage points per stress point. At 100, finish the current production week before the hiatus |
| Personal fans | 0 or more | A share of new series fans also follow the mangaka, based on [series quality](Fans.md#mangaka-fans). This following carries across publishers and determines the contract fan tier. Keep the year’s personal gains across all titles for [Awards](Awards.md#annual-fan-gains). |
| Age | 18-35 at generation | Informs career progression and retirement |

## Generation tiers

**1A · B, prototype.** Draw a tier once for each randomly generated mangaka. Use the same tier for [starting skills](#skills-and-passions) and [starting genre expertise](#starting-genre-expertise). Each draw is independent. A small roster can have no Super Elite mangaka. Use the same rules for the initial pool and random retirement replacements.

| Tier | Classification | Chance | Default roll (1–100) | Expected per 500 |
| ---: | --- | ---: | ---: | ---: |
| 1 | Amateur | 50% | 1–50 | 250 |
| 2 | Semi-Pro | 30% | 51–80 | 150 |
| 3 | Professional | 14% | 81–94 | 70 |
| 4 | Veteran | 5% | 95–99 | 25 |
| 5 | Super Elite | 1% | 100 | 5 |

Keep the generation tier on the profile. [Preferred publisher prestige](#preferred-publisher-prestige) depends on current skills and [contract asking tier](Contracts.md#what-the-mangaka-requests) depends on career results. Publisher prestige affects recruitment. It does not reroll the shared pool.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Elite availability.** Test whether publishers can find experienced mangaka while 80% of the pool starts in tiers 1–2. Compare several seeds and check availability after rival hiring. If the pool is too bottom-heavy, try the other distributions in tier 1–5 order. **A** uses 45% / 30% / 17% / 7% / 1%. **C** uses 40% / 30% / 20% / 9% / 1%. Both retain the 1% Super Elite target.

## Skills and passions

| Skill | Covers |
| --- | --- |
| Story | Plot and arcs |
| Art | Drawing quality |
| Characters | Character design and depth |
| Dialogue | Writing and voice |
| Paneling | Layout and flow |
| Worldbuilding | Setting and lore |

Choose [both genres](#genre-preference-generation) before rolling skills. Use the preferred genre’s two main, two secondary and two minor skills from the [chapter weights](Chapter%20Quality.md#from-skills-to-points). Assign the tags once at generation. Pitches, scouting and later genre choices leave them unchanged.

| Tag | Starting assignment | Skill XP |
| --- | --- | ---: |
| Burning Passion | Either main skill, equally likely | +25% |
| Passion | 60% the other main skill, 40% either secondary skill with equal odds | +15% |
| Neutral ×2 | The two remaining main or secondary skills | 0% |
| Dislike and Hate | Only the preferred genre’s minor skills. Give Hate to the one weighted more heavily by the disliked genre. Break ties evenly. | −15% and −25% |

For Shonen, Story or Characters gets Burning Passion. The other gets Passion 60% of the time. Art and Worldbuilding each have a 20% chance of Passion. Dialogue and Paneling split Dislike and Hate.

**Starting skills for prototype testing.** After assigning tags, draw each skill independently and uniformly from the inclusive integer ranges below. Roll the two neutral skills separately. Fixed values need no roll. Keep the existing hidden potential caps for later growth.

| Generation tier | Burning Passion | Passion | Neutral (each) | Dislike | Hate |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 20 | 15 | 10 | 5 | 0 |
| 2 | 30–40 | 20–30 | 10–20 | 5 | 0 |
| 3 | 50–60 | 40–50 | 30–40 | 10–20 | 0–10 |
| 4 | 70–80 | 60–70 | 40–50 | 30–40 | 20–30 |
| 5 | 80–90 | 70–80 | 60–70 | 50–60 | 40–50 |

The [previous ranges](Ideas%20for%20Development.md#wider-mangaka-starting-ranges) remain available for balance testing.

## Preferred publisher prestige

**Prototype A.** For competitive recruitment, use the highest of the six current skills. A score of 20 maps to tier 1 and 21 maps to tier 2.

| Best current skill | Preferred prestige |
| --- | ---: |
| 0–20 | 1 |
| 21–40 | 2 |
| 41–60 | 3 |
| 61–80 | 4 |
| 81–100 | 5 |

**Alternative for testing (C).** If one exceptional skill pushes too many mangaka into higher tiers, test the average of their three highest current skills against the same upper limits. For example, scores of 90, 60 and 45 give an average of 65 (tier 4) versus a highest skill of 90 (tier 5).

Keep this separate from the [asking tier](Contracts.md#what-the-mangaka-requests), which uses fans and previous manga quality. Do not expose hidden skill caps.

## Getting mangaka

**Tutorial reservation.** Exclude a mangaka reserved by the [first tutorial serialization invitation](Contracts.md#tutorial-serialization-hold) from new pitches, hiring and bidding for every publisher. Check the existing catalog reservation when selecting candidates. Do not start a stress break merely for being reserved.

**Recruitment stress break.** Start a break of four full game weeks when [weekly bidding](Contracts.md#weekly-acceptance-check) closes without a winner or when the player declines or fails the [one-time serialization negotiation](Contracts.md#one-shot-catalog-and-serialization). A [missed serialization research deadline](Contracts.md#serialization-research-window) or a [winning advance offer that cannot activate](Contracts.md#pending-advance-agreements) returns the mangaka to the market without a break. Block offers from every publisher during the break. When it ends, reopen recruitment with fresh attempts if the mangaka is still eligible.

Higher publisher prestige attracts better candidates. Direct [editors](Editors.md#pitches) toward desired skills and passions or inspect established mangaka in the [Top 50](Publishers.md#top-50-and-recruitment).

Dynamic worlds generate all mangaka. In historical worlds, fictional counterparts have a fixed debut year, skills, tags, caps and preferred genres. [Projected first-chapter quality](Editors.md#weighted-pitch-selection) and the mangaka’s personal fan count influence which publisher receives a pitch. An editor must have a free slot during the debut year. If the player declines or never receives the pitch that year, the mangaka joins a rival.

## Growth

**81 · Option A (prototype).** Start with each [production skill’s chapter XP share](Chapter%20Quality.md#mangaka-skill-xp). Add the signed bonuses for passion, genre preference and Mentoring (+3% per 10 points above 50). Use decimal rates in the formula.

**Skill XP = base share × (1 + passion + genre preference + Mentoring) × [relation multiplier](Relationships.md#editormangaka-relation-and-xp) × learning trait multiplier.**

Apply each factor once, with the learning trait last. Keep fractional XP and respect the hidden skill cap. [Genre XP](#genres) is separate.

For example, 100 Story XP with Burning Passion (+25%), a preferred genre (+15%) and Mentoring 70 (+6%) gives 146 XP. Relation 50 raises it to 160.60 XP. Gifted brings the final gain to **200.75 XP**.

The next point costs **max(10, current skill × 10) XP** up to the hidden cap. Both 0 → 1 and 1 → 2 cost 10 XP. From 2 → 3, the cost is 20 XP.

## Genres

### Starting genre expertise

**1B · A, prototype.** After [choosing preferences](#genre-preference-generation), draw each of the six starting levels from the mangaka’s generation tier. Use inclusive, uniform integer rolls. Roll each of the four neutral genres independently. A fixed value needs no roll. Start each genre with zero XP toward its next level. Preserve existing levels and XP on load.

| Generation tier | Preferred | Neutral (each) | Disliked |
| --- | ---: | ---: | ---: |
| 1 · Amateur | 1 | 1 | 1 |
| 2 · Semi-Pro | 5–10 | 1–3 | 1 |
| 3 · Professional | 15–25 | 3–8 | 1–3 |
| 4 · Veteran | 30–45 | 8–15 | 3–5 |
| 5 · Super Elite | 50–70 | 15–25 | 5–10 |

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Starting advantage.** Check early chapter quality, stress and growth for equal skill profiles with different starting expertise. At level 70, expertise alone adds 10.5 percentage points to production before scoring and reduces stress generation by 10.5%. If that lead is too large, test raising only the preferred genre and keeping the others at 1. Compare [publication history](Ideas%20for%20Development.md#past-manga-for-established-mangaka) once available.

### Genre XP per release

**Genre experience.** On each player or rival release, award XP once in the published genre. Include one-shots. No other activity grants genre XP. Keep progress across titles and publishers, including after [weekly bidding](Contracts.md#weekly-bidding).

**Prototype B — base genre XP per release.** Use the scheduled interval. Postponements grant no extra XP. Each uninterrupted 48-week year of serialization in one genre grants 240 base XP in that genre.

| Release | Base genre XP | Chapters per uninterrupted year |
| --- | ---: | ---: |
| Weekly | 5 | 48 |
| Every two weeks | 10 | 24 |
| Monthly | 20 | 12 |
| One-shot | 30 once on publication | — |

Keep genre XP separate from [editor expertise](Employees.md#genre-expertise-xp) and the six skill shares. The player’s main genre multiplies the release award by 1.10 once. For example, a weekly base grant of 5 becomes 5.5. This does not change the six skill shares. Personal genre preference leaves genre XP unchanged.

### Genre expertise leveling

**Prototype A.** Each genre caps at level 100. The next level costs the current level in XP. After each release, subtract the cost and advance one level as often as the balance allows. Carry unused XP forward in that genre. For example, 5 XP at level 1 pays 1 XP and then 2 XP, leaving level 3 with 2 XP toward level 4.

**Balance options.** If expertise grows too quickly, increase the level cost multiplier while keeping the XP awards per release unchanged. Apply only one formula at a time.

| Option | XP required for the next level | Total XP from level 1 to 100 |
| --- | ---: | ---: |
| A — active prototype | Current level × 1 | 4,950 |
| B — slower | Current level × 2 | 9,900 |
| C — slowest | Current level × 10 | 49,500 |

Projected levels for a level 1 start at 240 base XP per year in a single genre, with no breaks or modifiers.

| Years publishing | A | B | C |
| ---: | ---: | ---: | ---: |
| 1 | 22 | 16 | 7 |
| 5 | 49 | 35 | 16 |
| 10 | 69 | 49 | 22 |
| 20 | 98 | 69 | 31 |

### Genre expertise and production

**Prototype A.** Add 0.15 percentage points per level in the manga’s genre in the tick modifier. Use the level before chapter XP. Level 1 adds 0.15% and level 100 adds 15%.

For normal production, multiply base stress gain by **1 − 0.0015 × genre level** before other stress modifiers. At level 50, a weekly chapter adds 3 × 0.925 = 2.775 stress. This 0.15% reduction per level affects new stress only. Recovery and the [production penalty for current stress](Chapter%20Quality.md#chapter-modifier-values) use their own rules.

| Genre level | Chapter production | Stress gain |
| ---: | ---: | ---: |
| 1 | +0.15% | −0.15% |
| 25 | +3.75% | −3.75% |
| 50 | +7.50% | −7.50% |
| 75 | +11.25% | −11.25% |
| 100 | +15% | −15% |

**Balance alternatives for production only.** Let L be the current genre level. Each formula gives the percentage change to production. Test only one column at a time.

| Level | A — active, 0.15 × L | B — 0.2 × (L − 50) | C — 0.3 × (L − 50) |
| ---: | ---: | ---: | ---: |
| 1 | +0.15% | −9.8% | −14.7% |
| 25 | +3.75% | −5% | −7.5% |
| 50 | +7.5% | 0% | 0% |
| 75 | +11.25% | +5% | +7.5% |
| 100 | +15% | +10% | +15% |

### Genre preference generation

Each randomly generated mangaka has one preferred genre, one disliked genre and four neutral genres. Use these preferences for [starting expertise](#starting-genre-expertise). They do not restrict future titles or change genre XP earned per release.

1. After rolling the tier, take the next preference from the seeded [70/30 genre allocation](Settings.md#genre-demographics-and-roster-generation). Choose the disliked genre uniformly from the other five. The original uniform test fixtures keep a 1 in 30 chance for each ordered pair.
2. **The preferred genre takes priority.** Assign [passions and neutral tags](#skills-and-passions) to its two main and two secondary skills. Keep those tags even when the disliked genre relies on the same skills.
3. Compare only the preferred genre’s two minor skills using the disliked genre’s [chapter weights](Chapter%20Quality.md#from-skills-to-points). Give Hate to the higher-weight skill and Dislike to the other. On a tie, either skill has a 50% chance of Hate.
4. Roll skills and hidden caps by tag and tier, then [starting expertise](#starting-genre-expertise). Save both preferences. Preserve authored historical profiles and existing saves.

| Preferred | Disliked | Protected skills | Negative tags |
| --- | --- | --- | --- |
| Shonen | Seinen | Story, Characters, Art, Worldbuilding | Dialogue gets Hate (40% in Seinen). Paneling gets Dislike (2.5%). Story stays protected despite its 40% weight in both genres. |
| Seinen | Josei | Story, Dialogue, Art, Characters | Paneling and Worldbuilding each weigh 2.5% in Josei. Randomly split Hate and Dislike between them. |

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Disliked genre distribution.** Deriving the disliked genre from Hate produced 44.31% Shonen dislikes. [Rolling both genres first](Prototype.md#mangaka-generation) reduced this to 16.57% across the same 50,000 mangaka. Monitor the mix as genres change.

**Preference effects.** Apply the title’s genre modifier once to each of the six production skill XP shares. Preferences have no direct modifier to chapter production or stress gain. The existing Inspiration effects still apply.

| Genre preference | Production skill XP |
| --- | ---: |
| Preferred | +15% |
| Neutral | 0% |
| Disliked | −15% |

## Traits

At creation, a mangaka receives one trait (50%), two (35%) or three (15%). Opposites exclude each other. Show a single trait by name. For multiple traits, combine an adjective and a noun. Prodigy and Iron Will produce “Tireless Prodigy.”

| Trait | Effect | Opposite | Effect |
| --- | --- | --- | --- |
| Gifted | 1.25× all XP gains | Slow Learner | 0.75× all XP gains |
| Prodigy | 2× all XP gains | Slow Learner | 0.75× all XP gains |
| Iron Will | −25% stress gain | Volatile | +25% stress gain |
| Perfectionist | +10% chapter points, +25% stress gain | Slapdash | −10% chapter points, −25% stress gain |
| Trend Chaser | Inspiration rises faster in the trending genre | Contrarian | Inspiration rises slower in the trending genre |
| Loyal | Mangaka–publisher relation gains increase by 25%. Requests 90–110% of projected duration | Fickle | Mangaka–publisher relation gains decrease by 25%. Requests 30–100% of projected duration |
| Diva | More motivation from pay | Humble | Less motivation from pay |
| Crowd Pleaser | +10 [starting popularity](Manga.md#popularity) for each new manga | — | — |
| Versatile | Disliked-genre penalty halved | Picky | Disliked-genre penalty doubled |
| Ambitious | Prefers shorter contracts to renegotiate sooner | — | — |

**Learning traits.** Allow at most one of Gifted, Prodigy and Slow Learner. Apply the multiplier once, last. An adjusted gain of 100 XP becomes 125, 200 or 75 respectively. Starting skills and caps stay unchanged. Legend status must be earned.

### Contract duration ranges

These prototype values apply to [per-chapter and salary requests](Contracts.md#requested-duration). Each relevant trait supplies a minimum and maximum fraction of the projected remaining work. Other traits leave the range unchanged.

| Trait | Minimum | Maximum | Requested duration | Example for 200 chapters |
| --- | ---: | ---: | ---: | ---: |
| No matching trait | 0.70 | 1.30 | 70–130% | 140–260 |
| Loyal | 0.90 | 1.10 | 90–110% | 180–220 |
| Fickle | 0.30 | 1.00 | 30–100% | 60–200 |
| Ambitious | 0.10 | 0.70 | 10–70% | 20–140 |

Average the minimums and maximums separately across matching traits only. A single match uses its own range. Exclude the default and unrelated traits from both averages. Roll once within the resulting range.

| Combination | Minimum | Maximum | Requested duration | Example for 200 chapters |
| --- | ---: | ---: | ---: | ---: |
| Loyal + Ambitious | (0.90 + 0.10) / 2 | (1.10 + 0.70) / 2 | 50–90% | 100–180 |
| Fickle + Ambitious | (0.30 + 0.10) / 2 | (1.00 + 0.70) / 2 | 20–85% | 40–170 |

Loyal and Fickle remain opposites. Ambitious affects contract duration only for mangaka. Its employee effects apply only to employees.

## Pace, stress and moods

**Player titles** use the presets and ongoing mood changes below. [Rivals](Publishers.md#ai-editor-targets) carry Motivation, Inspiration and Stress forward. At weekly close use their opening values to score production, then apply the net costs and recovery once. The editor allocates fractional shares of the week to reach and maintain level-based targets. Complete any existing break from an older save first. Rivals start no new burnout breaks.

**Signing.** Set Inspiration and Motivation from current stress and recent successes and failures. The weights remain open. Use 50 each for controlled tests only. Keep live values across chapters, arcs, new titles under the same agreement and saves. Clamp each to 0–100. Creativity stays fixed at 50 and contributes nothing to production or arc selection.

Choose a weekly preset. The [editor’s level](Editors.md#skills) sets the usable ticks. The [calendar](Calendar%20and%20Simulation.md#period-processors) always runs twelve. Full Production and Break are available at the start. Unlock the other six separately through [research](Research.md#research-nodes). The player cannot choose individual tick counts.

| Preset | Production | Motivation | Inspiration | Stress recovery | Access |
| --- | ---: | ---: | ---: | ---: | --- |
| Full Production | 100% | 0% | 0% | 0% | Starting |
| Encouragement | 80% | 20% | 0% | 0% | Research |
| Ideation | 80% | 0% | 20% | 0% | Research |
| Balanced | 70% | 10% | 10% | 10% | Research |
| Take It Easy | 80% | 0% | 0% | 20% | Research |
| Creative Recovery | 60% | 20% | 20% | 0% | Research |
| Relaxed Production | 60% | 0% | 0% | 40% | Research |
| Break | 0% | 0% | 0% | 100% | Starting |

**1C · Option A — weekly rounding.** Multiply each share by the usable ticks, round down, then give the remaining ticks to the largest fractional remainders. Start fresh every week, including after a preset change. Carry no fractions or activity debt between weeks. For example, Balanced at eight ticks yields five production ticks and one of each recovery type. Preserve the current week’s plan across saves. Apply a changed preset to the next unstarted week. When remainders are equal, the prototype comparison uses table order.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> Check rounding at every budget from 8 to 12. At eight ticks Creative Recovery gives 4.8, 1.6 and 1.6 before rounding. Check for persistent bias when Motivation and Inspiration tie for the last tick.

**Work and recovery.** After scoring each production tick, spend 1 Inspiration and 1 Motivation and add 1 base stress. An Inspiration tick adds `2 + 0.05 × Ideation`. A Motivation tick adds `2 + 0.05 × Encouragement`. A stress recovery tick removes 2 stress. Each recovery tick affects only its own value and adds no points. Retain fractional changes, clamping each value to 0–100 after the tick.

Apply Scheduling, mangaka genre expertise, traits, health research and difficulty only to work stress. Each week locks the editor budget and preset on the first clock tick. Spend the budget on consecutive ticks starting at tick 1. A title with 8 usable ticks finishes at tick 8 and skips ticks 9–12. Spend production first, then Motivation, Inspiration and stress relief. A new preset or editor takes effect next week. The same sequence runs during fast-forward.

| Activity | Points | Motivation | Inspiration | Stress |
| --- | ---: | ---: | ---: | ---: |
| Production | Current tick | −1 | −1 | +1 before modifiers |
| Motivation | 0 | +2 + 0.05 × Encouragement | 0 | 0 |
| Inspiration | 0 | 0 | +2 + 0.05 × Ideation | 0 |
| Stress relief | 0 | 0 | 0 | −2 |

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Work costs and recovery.** Test 8–12 ticks for every schedule. At 10 ticks, Balanced spends seven on work and one per recovery type. With both support skills at 60 and neutral stress modifiers, the net change is −2 to each mood and +5 stress before clamping. Check whether frequent burnout or mood depletion makes sustained production impractical, especially for monthly titles. Compare against the previous weekly base stress of 3, 1 or 0.25 by schedule and 5 base mood recovery.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Timing alternative.** Keep live per-tick effects for testing. Compare with a single week-end update using opening values if depletion is too punitive. Skipping time still processes every remaining tick under the current rule.

| Recovery activity | Chapter production | Weekly stress change (test values) |
| --- | ---: | ---: |
| Between series | 0% | −5 |
| Voluntary Break | 0% | −2 per usable tick (−16 to −24) |
| Illness or writer’s block | 0% | −10 once per paused week |
| Forced burnout hiatus | 0% | −7 |

- **Recovery priority.** Break spends the full weekly budget on stress recovery and pauses publication. Resolve illness, writer’s block, burnout and between-series rest once per eligible week instead of a tick plan. Never credit a second week-end recovery. Split schedules advance the chapter even when their production ticks yield zero.
- **Illness and writer’s block.** For each week paused by either [event](Events.md), remove 10 stress for the paused week. Apply it once, with no production or additional recovery. A mandatory burnout hiatus still takes priority.
- **85 · Burnout (A, testing).** If stress reaches 100 during production, finish that week. If the chapter is complete, publish it and resolve sales, fans, XP and any completion rewards before the hiatus. Otherwise preserve progress. For example, a monthly chapter pauses after week 2 if burnout occurs then, but publishes if burnout occurs in week 4. Starting the following week, the mandatory hiatus takes priority until stress falls to 30 or below. At the test rate, recovery from 100 to 30 takes 10 weeks. A voluntary Break with 10 usable ticks removes up to 20 stress in one week.
- **Release feedback.** Score the completed work first. Apply changes from genre preference and arc fit to Inspiration, and from reception, popularity and pay to Motivation, only for future work. Keep these amounts open for tuning. Do not charge a second chapter stress amount or apply passive drift. Preserve the explicit award and research effects.
- **Between series.** Salary continues. At stress below 20 the mangaka has [priority for the next successful pitch](Editors.md#pitches). Otherwise they keep resting.

## Pay, poaching and retiring

- Honor active contracts through temporary illness or injury. Pay is set only when a contract is signed or renewed and never changes during it ([Contracts](Contracts.md#costs)). See [rival bids](Contracts.md#renewals-rival-bids-and-cancellation).

### Retirement and replacement

**26A · Prototype.** On each birthday from age 55, use the [employee retirement probabilities](Employees.md#retirement) for the age reached. Check once per birthday until retirement is confirmed. The six-month employee notice period applies only to staff.

| Age | Annual retirement chance |
| --- | ---: |
| Under 55 | 0% |
| 55–59 | 5% |
| 60–64 | 15% |
| 65–69 | 30% |
| 70 | 100% |

- **No active contract.** Retire immediately when the check succeeds.
- **Active contract.** Save the decision and stop further rolls. Block new contracts and renewals. Honor the current agreement, including a [salary term between titles](Contracts.md#contract-types) and any required [Conclusion extension](Contracts.md#conclusion-arc-coverage). Retire at its actual end, even past age 70. Resolve retirement before activating a pending deal or returning the mangaka to recruitment.
- **One replacement per retirement.** As soon as the mangaka retires, remove them from the active pool and generate one new mangaka aged 18–35 using the [standard generation rules](#generation-tiers). Give the newcomer a fresh ID and add them to the available pool. Keep the retiree’s history and titles under the original ID. Save retirement and replacement together so reloading cannot generate another replacement. Scheduled [historical debuts](#getting-mangaka) remain separate.

For example, a mangaka turning 70 with six salary weeks left continues under that agreement. Generate the replacement only when the term actually ends.

### Age-related skill decline

Use the [annual loss table](Employees.md#employee-aging) separately for each of the six skills. Keep earning XP up to each hidden cap. Decline stops at 1. A skill that starts at 0 stays there until it earns its first point.

## Legends

At decade end, rank titles by copies sold in that decade. Award Legend status once to each distinct mangaka behind the top three. Multiple titles by one mangaka keep their places. One to three mangaka can qualify. Publishers earn the rewards below.

Legends receive +15 [starting popularity](Manga.md#popularity) for each new manga, are harder to poach and command [ten times normal pay](Contracts.md). See [Sales](Sales.md) and [Fans](Fans.md) for the effects of chapter quality on releases by Legends.

### Publisher decade rewards

**Prototype C.** Group the three winning titles by publisher. Award each publisher the full bonus for its highest placement and half the normal bonus for each additional placement, even when the same mangaka wrote multiple titles. Add the percentages and apply the total once to the publisher’s fan count before this reward. Credit the listed prestige points once before the decade’s final annual ranking.

| Ranks held by one publisher | Publisher fans | Direct prestige points |
| --- | ---: | ---: |
| 1 | +15% | +250 |
| 2 | +10% | +150 |
| 3 | +5% | +100 |
| 1, 2 | +20% | +325 |
| 1, 3 | +17.5% | +300 |
| 2, 3 | +12.5% | +200 |
| 1, 2, 3 | +22.5% | +375 |

## Related documents

[Class diagram](Diagrams/Mangaka.md#class-diagram) · [System relationships](Diagrams/Mangaka.md#relation-diagram)

[Editors](Editors.md), [Contracts](Contracts.md), [Chapter Quality](Chapter%20Quality.md), [Relationships](Relationships.md), [Sales](Sales.md)
