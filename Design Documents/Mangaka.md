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

Assign one Burning Passion (+25% XP), one Passion (+15%), one Dislike (−15%) and one Hate (−25%) to different skills. The two neutral skills earn normal XP.

**Starting skills.** Use fixed starting values at prestige 1. From prestige 2, roll both passions in the current band, neutrals one band lower (minimum 10) and Dislike and Hate two bands lower. When no lower band exists, use 5 for Dislike and 0 for Hate. Restrict rolls to the tag maximum before drawing a skill or cap. At prestige 5, Burning Passion rolls 80–100 and Passion rolls 80–90. The table shows examples with rounded averages.

| Prestige | Band | Burning | Passion | Neutral | Neutral | Dislike | Hate | Avg skill |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | fixed | 20 | 15 | 10 | 10 | 5 | 0 | 10 |
| 2 | 20-40 | 36 | 27 | 14 | 10 | 5 | 0 | 15 |
| 3 | 40-60 | 55 | 46 | 33 | 24 | 14 | 6 | 30 |
| 4 | 60-80 | 74 | 63 | 52 | 45 | 33 | 24 | 49 |
| 5 | 80-100 | 94 | 85 | 71 | 66 | 52 | 43 | 69 |

## Getting mangaka

Higher publisher prestige attracts better candidates. Direct [editors](Editors.md#pitches) toward desired skills and passions or inspect established creators in the [Top 50](Publishers.md#top-50-and-recruitment).

Dynamic worlds generate all creators. In historical worlds, fictional counterparts have a fixed debut year, skills, tags, caps and preferred genres. Projected first-chapter quality and creator reputation influence which publisher receives a pitch. An editor must have a free slot during the debut year. If the player declines or never receives the pitch that year, the creator joins a rival.

## Growth

Start with each skill’s [chapter XP share](Chapter%20Quality.md#mangaka-skill-xp). Apply its passion tag, Mentoring (+3% per 10 points above 50), [collaboration bonus](Relationships.md#editormangaka-relation-and-xp) and genre preference. Apply the learning trait once, last.

The next point costs **max(10, current skill × 10) XP** up to the hidden cap. Both 0 → 1 and 1 → 2 cost 10 XP. From 2 → 3, the cost is 20 XP.

## Genres

A mangaka has one or two preferred genres and up to two disliked genres. A preferred genre gives +15% chapter points, −15% stress gain and +15% XP. Reverse the signs for a disliked genre.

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
| Crowd Pleaser | New manga start with extra hype | Unknown | New manga start with less hype |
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

| Activity | Chapter production | Weekly stress change (test values) |
| --- | ---: | ---: |
| Normal, weekly release | 100% | +3 |
| Normal, release every two weeks | 100% | +2 |
| Normal, monthly release | 100% | +1 |
| Take it easy | 50% | −3 |
| Between series | 0% | −5 |
| Take a break | 0% | −10 |
| Forced burnout hiatus | 0% | −7 |

- **Weekly stress.** Apply one activity rate per week across ten work steps. Recovery replaces the normal release rate. Keep stress between 0 and 100.
- **Burnout.** At 100 stress, a forced hiatus takes priority over all other activities until stress reaches 30 or below. At the test rate, recovery from 100 to 30 takes 10 weeks. A voluntary break reduces stress by the same 70 points in 7 weeks if taken before burnout.
- **Moods** drift slowly back toward 50. Inspiration rises with preferred genres and good-fit arcs and falls with disliked genres. Motivation rises with sales, popularity and pay and falls after a refused raise. Creativity falls when arc types repeat and recovers during breaks.
- **Between series.** Salary continues. At stress below 20 the creator has [priority for the next successful pitch](Editors.md#pitches). Otherwise they keep resting.

## Raises, poaching and retiring

- Honor active contracts through temporary illness or injury. See [Contracts](Contracts.md#costs-and-raises) for pay increases and [rival bids](Contracts.md#renewals-rival-bids-and-cancellation).
- The usual retirement window is 55–70. A contracted mangaka postpones retirement until the agreement ends. Only uncontracted creators can retire.

### Age-related skill decline

Use the [annual loss table](Employees.md#employee-aging) separately for each of the six skills. Keep earning XP up to each hidden cap. Decline stops at 1. A skill that starts at 0 stays there until it earns its first point.

## Legends

At the end of each decade, rank series by copies sold during that decade. The creators of the three best-selling series earn Legend status, and their publishers receive fans and prestige. Creators can only earn this status through published work. Never assign it at generation.

Legends receive extra launch hype, are harder to poach and command [ten times normal pay](Contracts.md). See [Sales](Sales.md) and [Fans](Fans.md) for the effects of chapter quality on releases by Legends.

## Related documents

[Editors](Editors.md), [Contracts](Contracts.md), [Chapter Quality](Chapter%20Quality.md), [Relationships](Relationships.md), [Sales](Sales.md)

## Open questions

**65A.** Which existing rating should stand for creator reputation when routing historical pitches and calculating launch hype?

**65B.** If a creator has two of the three best-selling series of the decade, do we recognize three titles or three distinct creators? What fan and prestige bonuses do their publishers receive?

**65C.** Prestige 1 has fixed values. What range replaces that band when generating neutral skills at prestige 2 and Dislike or Hate at prestige 3? The examples imply a range without stating its endpoints.
