# Mangaka

A mangaka works on one title at a time. Skills and preferences affect production and career growth.

## Stats

| Stat | Range | What it does |
| --- | --- | --- |
| 6 skills | 0–100 each | Genre weights determine each skill’s contribution |
| Potential cap | Hidden per skill | Draw between starting skill and the tag maximum. The maxima are 100 for Burning Passion, 90 for Passion, 80 for Neutral, 70 for Dislike and 60 for Hate. Show [Scouting estimates](Editors.md#scouting-forecasts). |
| Inspiration, Motivation, Creativity | 0–100 | Each changes [chapter points](Chapter%20Quality.md#chapter-modifier-values) by 1% per 5 points away from 50 |
| Stress | 0–100 | Reduces chapter points by up to 20% at 100 |
| Personal fans | 0 or more | A share of new series fans also follow the creator, based on [series quality](Fans.md#mangaka-fans). This following carries across publishers and determines the contract fan tier. |
| Age | 18-35 at generation | Informs career progression and retirement |

## Skills and passions

| Skill | Covers |
| --- | --- |
| Story | Plot and arcs |
| Art | Drawing quality |
| Characters | Character design and depth |
| Dialogue | Writing and voice |
| Paneling | Layout and flow |
| Worldbuilding | Setting and lore |

For each randomly generated mangaka, shuffle the six skills uniformly before choosing a manga genre. Assign Burning Passion (+25% XP), Passion (+15%), Dislike (−15%) and Hate (−25%) to the first four distinct skills in order. The remaining two are neutral. Any two different skills can receive the two passions, including Characters and Worldbuilding. Never reroll tags to match a genre, pitch or scouting request. Compare genres using the [skill weights and penalties](Chapter%20Quality.md#from-skills-to-points) after generation.

**Starting skills for prototype testing.** After assigning tags, draw each skill independently and uniformly from the inclusive integer ranges below. Roll the two neutral skills separately. Fixed values need no roll. Keep the existing hidden potential caps for later growth.

| Prestige | Burning Passion | Passion | Neutral (each) | Dislike | Hate |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 20 | 15 | 10 | 5 | 0 |
| 2 | 30–40 | 20–30 | 10–20 | 5 | 0 |
| 3 | 50–60 | 40–50 | 30–40 | 10–20 | 0–10 |
| 4 | 70–80 | 60–70 | 40–50 | 30–40 | 20–30 |
| 5 | 80–90 | 70–80 | 60–70 | 50–60 | 40–50 |

The [previous ranges](Ideas%20for%20Development.md#wider-mangaka-starting-ranges) remain available for balance testing.

## Preferred publisher prestige

**Prototype (A).** Use the highest of the creator’s six current skills to determine preferred publisher prestige for [competitive recruitment](Contracts.md#weekly-bidding). Use the ranges below for recruitment. A best skill of 20 maps to tier 1 and 21 maps to tier 2.

| Best current skill | Preferred prestige |
| --- | ---: |
| 0–20 | 1 |
| 21–40 | 2 |
| 41–60 | 3 |
| 61–80 | 4 |
| 81–100 | 5 |

**Alternative for testing (C).** If one exceptional skill pushes too many creators into higher tiers, test the average of their three highest current skills against the same upper limits. For example, scores of 90, 60 and 45 give an average of 65 (tier 4) versus a highest skill of 90 (tier 5).

Keep this separate from the [asking tier](Contracts.md#what-the-creator-requests), which uses fans and previous manga quality. Do not expose hidden skill caps.

## Getting mangaka

**Recruitment stress break.** After [weekly bidding](Contracts.md#weekly-acceptance-check) closes without a signing, the mangaka takes one month (four full game weeks) off. Block offers from every publisher during the break. When it ends, reopen recruitment with fresh attempts if the mangaka is still eligible.

Higher publisher prestige attracts better candidates. Direct [editors](Editors.md#pitches) toward desired skills and passions or inspect established creators in the [Top 50](Publishers.md#top-50-and-recruitment).

Dynamic worlds generate all mangaka. In historical worlds, fictional counterparts have a fixed debut year, skills, tags, caps and preferred genres. Projected first-chapter quality and the mangaka’s personal fan count influence which publisher receives a pitch. An editor must have a free slot during the debut year. If the player declines or never receives the pitch that year, the creator joins a rival.

## Growth

Start with each skill’s [chapter XP share](Chapter%20Quality.md#mangaka-skill-xp). Apply its passion tag, Mentoring (+3% per 10 points above 50), [collaboration bonus](Relationships.md#editormangaka-relation-and-xp) and genre preference. Apply the learning trait once, last.

The next point costs **max(10, current skill × 10) XP** up to the hidden cap. Both 0 → 1 and 1 → 2 cost 10 XP. From 2 → 3, the cost is 20 XP.

## Genres

**Genre experience.** Track XP separately for each genre. Every debut mangaka starts at level 1 with 0 earned XP in each of the six genres, regardless of prestige, preferences or passion assignments. This applies to player and rival publishers alike. For both player and AI publishers, award genre XP once on publication of a chapter, including a one-shot, in that title’s genre only. Use the rival’s simulated release for AI titles. A pitch, signing, arc setup, postponement, break or idle week grants none. Retain progress across titles and publishers.

**Prototype B — base genre XP per release.** Use the scheduled interval. Postponements grant no extra XP. Each uninterrupted 48-week year of serialization in one genre grants 240 base XP in that genre.

| Release | Base genre XP | Chapters per uninterrupted year |
| --- | ---: | ---: |
| Weekly | 5 | 48 |
| Every two weeks | 10 | 24 |
| Monthly | 20 | 12 |
| One-shot | 30 once on publication | — |

Genre XP is separate from the six skill shares and [editor expertise](Employees.md#genre-expertise-xp). Genre preference does not modify genre XP.

### Genre expertise leveling

**Prototype A.** Each genre starts at level 1 and caps at 100. The next level costs the current level in XP. After each release, subtract the cost and advance one level as often as the balance allows. Carry unused XP forward in that genre. For example, 5 XP at level 1 pays 1 XP and then 2 XP, leaving level 3 with 2 XP toward level 4.

**Balance options.** If expertise grows too quickly, increase the level cost multiplier while keeping the XP awards per release unchanged. Apply only one formula at a time.

| Option | XP required for the next level | Total XP from level 1 to 100 |
| --- | ---: | ---: |
| A — active prototype | Current level × 1 | 4,950 |
| B — slower | Current level × 2 | 9,900 |
| C — slowest | Current level × 10 | 49,500 |

Projected levels at 240 base XP per year in a single genre, with no breaks or modifiers.

| Years publishing | A | B | C |
| ---: | ---: | ---: | ---: |
| 1 | 22 | 16 | 7 |
| 5 | 49 | 35 | 16 |
| 10 | 69 | 49 | 22 |
| 20 | 98 | 69 | 31 |

### Genre expertise and production

**Prototype A.** For the manga’s genre, add 0.15 percentage points per expertise level to the chapter production modifier. Level 1 gives +0.15% and level 100 gives +15%. Apply once before the production cap, using the level before this chapter awards XP. This replaces the flat preference bonus or penalty to production.

For every genre, expertise also reduces stress generated during normal production by 0.15% per level. Multiply the base stress gain by 1 − 0.0015 × level before other stress modifiers. Leave recovery unchanged. At level 50 a weekly chapter generates 3 × 0.925 = 2.775 stress before other modifiers.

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

Each randomly generated mangaka has one preferred genre, one disliked genre and four neutral genres. Preferences do not restrict future titles or change starting expertise.

1. Assign the six skill tags first. Use Burning Passion for the preferred genre and Hate for the disliked genre. Keep all tags fixed.
2. For each tag, find genres that use its skill as a [main skill worth 40%](Chapter%20Quality.md#from-skills-to-points). If none qualify, use the secondary matches worth 7.5%. The same table applies to both tags.
3. Choose the preferred genre uniformly among candidates that leave at least one distinct disliked option. Exclude the chosen genre from the Hate candidates and choose uniformly from the rest. Save both choices.

| Burning Passion or Hate skill | Eligible genres | Role |
| --- | --- | --- |
| Story | Shonen, Seinen, Josei, Gekiga | Main |
| Art | Kodomo, Shojo, Gekiga | Main |
| Characters | Kodomo, Shonen, Shojo | Main |
| Dialogue | Seinen, Josei | Main |
| Paneling | Kodomo, Gekiga | Secondary |
| Worldbuilding | Shonen | Secondary |

For example, Hate in Worldbuilding makes Shonen the only disliked option. If Burning Passion is Characters, choose the preferred genre equally between Kodomo and Shojo. If Burning Passion is Story, choose equally among Seinen, Josei and Gekiga.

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
| Diva | Asks for raises more often, more motivation from pay | Humble | Asks for raises less often, less motivation from pay |
| Crowd Pleaser | +10 [starting popularity](Manga.md#popularity) for each new manga | — | — |
| Versatile | Disliked-genre penalty halved | Picky | Disliked-genre penalty doubled |
| Ambitious | Prefers shorter contracts to renegotiate sooner | — | — |

**Learning traits.** For prototype testing, a mangaka can have at most one of Gifted, Prodigy and Slow Learner. Apply its multiplier once to each XP gain after other modifiers. An adjusted gain of 100 XP becomes 125 for Gifted, 200 for Prodigy or 75 for Slow Learner. Starting skills and hidden potential caps stay unchanged. No learning trait grants Legend status or guarantees a breakout creator each decade.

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

At high stress, the player or mangaka can change pace.

**Normal production (test values).** Spread each chapter’s base stress evenly across its scheduled production weeks at 100% pace. Keep fractional stress between weeks. Do not add stress again at publication.

| Schedule | Production weeks | Base stress per chapter | Stress per normal week |
| --- | ---: | ---: | ---: |
| Weekly | 1 | +3 | +3 |
| Every two weeks | 2 | +2 | +1 |
| Monthly | 4 | +1 | +0.25 |

| Recovery activity | Chapter production | Weekly stress change (test values) |
| --- | ---: | ---: |
| Take it easy | 50% | −3 |
| Between series | 0% | −5 |
| Take a break | 0% | −10 |
| Forced burnout hiatus | 0% | −7 |

- **Weekly stress.** Apply one activity rate per week across ten work steps. Use the normal weekly rate for the active schedule before stress modifiers. Recovery replaces the normal release rate. Keep stress between 0 and 100.
- **Burnout.** At 100 stress, a forced hiatus takes priority over all other activities until stress reaches 30 or below. At the test rate, recovery from 100 to 30 takes 10 weeks. A voluntary break reduces stress by the same 70 points in 7 weeks if taken before burnout.
- **Moods** drift slowly back toward 50. Inspiration rises with preferred genres and good-fit arcs and falls with disliked genres. Motivation rises with sales, popularity and pay and falls after a refused raise. Creativity falls when arc types repeat and recovers during breaks.
- **Between series.** Salary continues. At stress below 20 the creator has [priority for the next successful pitch](Editors.md#pitches). Otherwise they keep resting.

## Raises, poaching and retiring

- Honor active contracts through temporary illness or injury. See [Contracts](Contracts.md#costs-and-raises) for pay increases and [rival bids](Contracts.md#renewals-rival-bids-and-cancellation).
- The usual retirement window is 55–70. A contracted mangaka postpones retirement until the agreement ends. Only uncontracted creators can retire.

### Age-related skill decline

Use the [annual loss table](Employees.md#employee-aging) separately for each of the six skills. Keep earning XP up to each hidden cap. Decline stops at 1. A skill that starts at 0 stays there until it earns its first point.

## Legends

At the end of each decade, rank series by copies sold during that decade. For prototype testing, honor the three best-selling titles. Each distinct mangaka behind those titles earns Legend status once. If one mangaka holds two places, both titles count and fourth place stays fourth. A decade can therefore recognize one to three distinct mangaka. Their publishers receive fans and prestige. Never assign Legend status at generation.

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

[Editors](Editors.md), [Contracts](Contracts.md), [Chapter Quality](Chapter%20Quality.md), [Relationships](Relationships.md), [Sales](Sales.md)
