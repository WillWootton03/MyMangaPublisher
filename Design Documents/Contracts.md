# Contracts

A contract defines pay, publication schedule and duration. The player begins with one-shots. See [Research](Research.md#research-nodes) for later unlocks.

## Contract types

Base annual value = mean of the six creator skills × $1,000. Use the [scheduled release count](Calendar%20and%20Reporting.md#release-schedules) when pricing chapters. Round only for display.

| Type | Agreed at signing | Pay | Ends |
| --- | --- | --- | --- |
| One-shot | One chapter produced over a month | 2× the monthly per-chapter fee | After that chapter |
| Per chapter | Fee and chapter count | Annual value ÷ scheduled releases per year | At the agreed count, subject to the Conclusion adjustment |
| Per arc | One story arc | Price pending | At the arc boundary. Negotiate again for each new arc. |
| Per time period | A salary and a term based on the release schedule | Yearly value × contracted weeks ÷ 48 | At the agreed end date, extended if necessary for the Conclusion arc |
| Per completed manga | One title only | 10% off the per-chapter fee, paid as chapters are delivered | When that title ends. A second title requires a separate agreement. |

| Avg skill | Yearly | Per chapter, weekly | Per chapter, every two weeks | Per chapter, monthly | One-shot |
| --- | --- | --- | --- | --- | --- |
| 10 | $10K | $208 | $417 | $833 | $1,667 |
| 30 | $30K | $625 | $1,250 | $2,500 | $5,000 |
| 50 | $50K | $1,042 | $2,083 | $4,167 | $8,333 |
| 70 | $70K | $1,458 | $2,917 | $5,833 | $11,667 |

- **Per chapter.** A player can offer more chapters than the hidden target. On completion, pay for delivered work only. Unused chapters carry no fee or relation penalty. This waiver applies only to per-chapter agreements.
- **Salary.** Pay through the end of the term, even between series. A rested creator has [pitch priority](Editors.md#pitches). Starting a new title leaves the salary term intact.

### Automatic Conclusion arc

The [ending notice](Manga.md#hidden-story-length-and-ending-notice) announces the Conclusion once. It requires no approval. Apply the coverage rule for the current agreement before production.

> I’m going to wrap up this manga within the next 15 chapters. The final arc starts now.

**Per chapter.** Replace the remaining contracted count with the announced length. Keep the existing rate and schedule and pay once per delivered chapter. Leave prior payments untouched. The adjustment has no premium, cancellation fee or relation penalty.

| Chapters remaining before notice | Announced length | Adjustment | Remaining pay at $2,000 per chapter if all 15 are delivered |
| ---: | ---: | --- | ---: |
| 60 | 15 | Remove 45 unused chapters | $30,000 |
| 15 | 15 | No change | $30,000 |
| 5 | 15 | Add 10 chapters at the existing rate | $30,000 |

**Other coverage.** A whole-title agreement includes the Conclusion. A per-arc agreement requires new terms for it. If coverage expired before the qualifying arc ended, use [normal renewal](#renewals-rival-bids-and-cancellation). A notice cannot revive a discontinued series.

#### Salary coverage during the Conclusion arc

**Salary.** Extend the term automatically through the scheduled final release if necessary. Keep a longer term intact. The player can choose a later end date without delaying the arc. Pay the existing salary through that date with no additional per-chapter charge.

| Schedule | Time to publish 15 more chapters | Already covered | Automatic extension |
| --- | ---: | ---: | ---: |
| Weekly | 15 weeks | 5 weeks | 10 weeks |
| Every two weeks | 30 weeks | 5 weeks | 25 weeks |
| Monthly | 15 months (60 weeks) | 5 months (20 weeks) | 10 months (40 weeks) |

Use actual release dates when the salary term and publication cycle use different units. Each monthly release cycle spans four [game weeks](Calendar%20and%20Reporting.md#release-schedules).

## One-shot catalog and serialization

Notify the player and permanently list a one-shot when it earns quality 60+ or ranks in the top quarter of that month’s releases by sales. The catalog remains available even before series contracts unlock.

Once a suitable contract is unlocked, offer it to the original creator if available. A rival contract temporarily blocks the offer. The one-shot stays listed. Signing creates a linked series with the [original private target](Manga.md#hidden-story-length-and-ending-notice). The one-shot remains closed.

## What the creator requests

Find the tier for [personal fans](Fans.md#mangaka-fans) and for the last manga’s quality. Average the two tiers and round down. Use tier 1 for a debut. Legends follow the same rule before the price multiplier.

| Asking tier | Mangaka fans | Last manga quality | Primary preference roll |
| --- | --- | --- | --- |
| 1 | Under 1,000 | Under 30 | 70% one-shot, 30% per chapter |
| 2 | 1,000–9,999 | 30 to 49 | 70% per chapter, 30% per time period |
| 3 | 10,000–49,999 | 50 to 64 | 70% per time period, 30% per chapter |
| 4 | 50,000–199,999 | 65 to 79 | 70% per arc, 30% per time period |
| 5 | 200,000+ | 80 or higher | 70% per completed manga, 30% per arc |

Roll the primary choice once per negotiation. The other listed type becomes secondary. Keep both across revisions. Preferences never override eligibility. Use each tier’s lower bound inclusively.

### Requested duration

For a new series, use the private chapter target from [Manga](Manga.md#hidden-story-length-and-ending-notice). At renewal, use the remaining planned work. A locked arc can run past the target. Use the scheduled arc work still to be delivered if the target has already passed. Once the Conclusion is announced, its actual schedule governs the minimum salary extension.

Combine the [duration traits](Mangaka.md#contract-duration-ranges) before the draw. Without a matching trait use 70–130%. Keep full precision until the final count.

Draw one percentage uniformly within the resulting range per negotiation. Multiply by the remaining chapters for a per-chapter offer or by the projected weeks from signing through the final release for a salary offer. Use actual scheduled dates for monthly releases. Round up to at least one whole chapter or week. Keep the roll and planned story length private. The range guides the request and does not limit the publisher’s offer.

| Agreement | Projected work | Base request | If the story finishes early |
| --- | --- | --- | --- |
| Per chapter | 200 chapters | 140–260 chapters | Close the contract and pay only for delivered chapters |
| Salary, weekly release | 200 chapters over 200 weeks | 140–260 weeks | Salary continues through the agreed term |
| Salary, every two weeks | 200 chapters over 400 weeks | 280–520 weeks | Salary continues through the agreed term |

A request above 100% leaves the story plan unchanged. A one-shot covers one chapter, a per-arc contract covers one arc and a completed-manga contract covers one title. These fixed agreements skip the duration roll.

## Negotiation

Offer pay, schedule and any adjustable duration. Apply the editor discount and other price modifiers before estimating pay.

### Opening offer and estimates

Estimate the requested terms, never the hidden story length. For each adjustable field, use the handling editor’s [estimate accuracy](#estimate-accuracy).

1. Round the outer limits inward to whole currency units, chapters or weeks, with a minimum of one.
2. Draw each endpoint independently between its limit and the request. The range always contains the request.
3. Prefill a random whole value inside the displayed range. The player can edit beyond the range.

| Field | Private request | Outer limits at Negotiation 0 | Example displayed estimate | Example editable opening offer |
| --- | ---: | ---: | ---: | ---: |
| Chapters | 100 | 50–150 | 65–125 | 80 |
| Total compensation | $20,000 | $10,000–$30,000 | $13,000–$26,000 | $18,000 |

Opening or editing a draft costs no turn. Keep the draft, request and estimates when reopening the menu.

### Duration penalty

For either a shorter or longer offer, deduct 0.25 acceptance points per percentage point away from the requested length. Calculate the relative difference using the requested length as the denominator.

**Penalty = 25 × |offered length − requested length| ÷ requested length**

Compare chapter counts for per-chapter offers and weeks for salary offers. Use the request for the offered contract type. A one-shot, single arc or single title has no adjustable duration and no duration penalty. Preserve fractional points until the outcome is decided.

| Requested | Offered | Difference | Points deducted |
| ---: | ---: | ---: | ---: |
| 100 | 25 | 75% short | 18.75 |
| 100 | 50 or 150 | 50% | 12.5 |
| 100 | 75 or 125 | 25% | 6.25 |
| 100 | 100 | 0% | 0 |
| 1,000 | 999 or 1,001 | 0.1% | 0.025 |
| 1,000 | 750 or 1,250 | 25% | 6.25 |

### Acceptance score

Start at zero with three offers. Each submission uses one turn, including unchanged resubmissions. Save the preference roll, offers used, last score and result. Never reroll a submitted offer.

For negotiated renewals only, check the [mangaka–publisher relation](Relationships.md#renewal-acceptance) before accepting offers. At zero, refuse renewal immediately without using a turn. Initial contracts and automatic Conclusion adjustments skip this check.

1. Calculate pay points = 200 × (offered compensation ÷ requested compensation) − 100 for a positive ask.
2. Subtract the contract type penalty, the duration penalty and 15 points for each previous submission. Add the signed renewal modifier once per offer when applicable. Compute each offer from scratch and retain the full score until all modifiers have been applied.
3. Clamp the result to −100 through 100. Resolve the offer using the unrounded score. Show the offer number, score, acceptance percentage, result and remaining offers after every submission, including the last.

| Offer | Turn penalty | Primary pay for 100 | Secondary pay for 100 | Other eligible type pay for 100 |
| --- | ---: | ---: | ---: | ---: |
| 1 of 3 | 0 | $20,000 | $22,500 | $26,500 |
| 2 of 3 | −15 | $21,500 | $24,000 | $28,000 |
| 3 of 3 | −30 | $23,000 | $25,500 | $29,500 |

All pay reference tables assume no duration penalty and a zero relation modifier. The amounts above assume a $20,000 ask. Each unsuccessful round raises the amount needed for guaranteed acceptance by 7.5% of the original ask. The ask itself stays fixed.

| Score | Offers 1 and 2 | Offer 3 |
| --- | --- | --- |
| −100 | End negotiations immediately and reduce the mangaka–publisher relation by 10 | Same |
| Above −100 through 0 | Reject this offer. Allow another offer. | Decline and close negotiations |
| Above 0 and below 100 | Roll once using the score as the percentage chance of acceptance. On failure, allow another offer. | Decline and close negotiations without a roll |
| 100 | Sign immediately | Sign immediately |

Explain the 100-point requirement before offer three. Display score and chance separately. Negative scores and any third offer below 100 have a 0% chance. A failed negotiation creates no contract or early termination fee.

### First-offer reference

| Offered type | Penalty | Score at the asking price | Pay needed for 100 |
| --- | ---: | ---: | ---: |
| Primary | 0 | 100 | 100% of ask |
| Secondary | 25 | 75 | 112.5% of ask |
| Other eligible type | 65 | 35 | 132.5% of ask |

The same pay formula and contract penalties apply to all five tiers.

### First offer with a $20,000 ask

A tier 1 mangaka rolls per chapter as their first choice. One-shot becomes secondary. A time-period contract falls into the other category if available.

| Total offer | Per chapter | One-shot | Per time period |
| ---: | ---: | ---: | ---: |
| $0 | -100 | -100 | -100 |
| $10,000 | 0 | -25 | -65 |
| $12,500 | 25 | 0 | -40 |
| $15,000 | 50 | 25 | -15 |
| $17,500 | 75 | 50 | 10 |
| $18,000 | 80 | 55 | 15 |
| $19,000 | 90 | 65 | 25 |
| $20,000 | 100 | 75 | 35 |
| $21,000 | 100 | 85 | 45 |
| $22,500 | 100 | 100 | 60 |
| $25,000 | 100 | 100 | 85 |
| $26,500 | 100 | 100 | 100 |

A signed offer above the ask improves the mangaka–publisher relation. Reaching the three-offer limit alone does not reduce that relation. The −100 walk-away rule still applies on every turn.

### Offer feedback

On failure, show all applicable reasons together. Compare the submitted terms with the actual request. Keep the private story length hidden.

| Condition | Example feedback |
| --- | --- |
| Pay below the request | “I need more money for this work.” |
| Pay meets the request but other deductions remain | “The pay works for me. I’d like to change the terms.” |
| Too many chapters | “I’m looking for a shorter commitment. Could we reduce the chapter count?” |
| Too few chapters | “I need more chapters to tell this story.” |
| Salary period too long or too short | “Could we shorten the term?” or “I’d like a longer commitment.” |
| Secondary type | “I’d prefer a per-chapter agreement, but I’d consider a one-shot.” |
| Other type | “I’m looking for a per-chapter agreement or a one-shot.” |

Use the actual rolled preferences in the dialogue. Extra pay helps acceptance. Never label it a failure. Show the next turn deduction when another offer is available. On the last offer explain that 100 points were required.

**Worked example.** With the primary type, an $18,000 opening offer for 80 chapters against a $20,000 and 100-chapter request earns 80 pay points and loses 5 for length. The first offer has 75 points and a 75% chance. If declined, show both low pay and too few chapters. A second offer of $21,500 for 100 chapters earns 115 pay points minus 15 for the prior attempt, guaranteeing acceptance.

### Editor negotiation skill

The handling editor's Negotiation lowers the asking price by 0.2% per point. Smooth Talker adds five percentage points to the discount.

| Negotiation | Discount | With Smooth Talker |
| --- | --- | --- |
| 10 | 2% | 7% |
| 30 | 6% | 11% |
| 50 | 10% | 15% |
| 100 | 20% | 25% |

#### Estimate accuracy

Each point of Negotiation reduces the maximum error by 0.5 percentage points for both total compensation and adjustable contract length (chapters or salary weeks). For testing, use **maximum error = (100 − Negotiation) ÷ 2 percent**. Smooth Talker affects the price discount only.

The table shows the widest possible estimates for a requested 100 chapters and $20,000 after discounts. Roll the actual bounds separately as described under [Opening offer and estimates](#opening-offer-and-estimates).

| Negotiation | Maximum error | Chapters | Total compensation |
| ---: | ---: | ---: | ---: |
| 0 | ±50% | 50–150 | $10,000–$30,000 |
| 20 | ±40% | 60–140 | $12,000–$28,000 |
| 40 | ±30% | 70–130 | $14,000–$26,000 |
| 60 | ±20% | 80–120 | $16,000–$24,000 |
| 80 | ±10% | 90–110 | $18,000–$22,000 |
| 100 | 0% | 100 | $20,000 |

At Negotiation 100, prefill the exact requested terms. The planned story length remains hidden at every skill level.

## Renewals, rival bids and cancellation

- **Mid-arc expiry.** The Beginning or a regular arc may start with partial coverage. Renew at expiry to preserve length, fit and progress. Otherwise mark the title Discontinued. An unfinished arc earns no completion bonus or Conclusion notice.
- **Renewal.** Recalculate the ask from current skills, fans and last manga quality. Apply the [renewal modifier](Relationships.md#renewal-acceptance). Automatic adjustments after an ending notice skip negotiation.
- **Rival bids.** In the last 10% of the contract, each rival rolls to bid. Chance = 10% × asking tier + 5% × rival prestige. Show bids at renewal. Counter only with a mangaka–publisher relation above 50. The player can [approach a rival’s creator](Publishers.md#top-50-and-recruitment) only after their contract ends without renewal.
- **Early termination.** Only the publisher may cancel. Charge 20% of remaining value and subtract 20 mangaka–publisher relation points. Completion, expiry and [rival bankruptcy](Publishers.md#rival-bankruptcy) carry no early termination fee.
- **Illness and retirement.** Illness delays work without ending the contract. Even during a four-week illness, a publisher that cancels owes the full 20% fee. A mangaka can retire only when no contract is active.

### Rival bid chances

| Mangaka tier | Rival prestige 1 | Rival prestige 3 | Rival prestige 5 |
| --- | --- | --- | --- |
| 1 | 15% | 25% | 35% |
| 3 | 35% | 45% | 55% |
| 5 | 55% | 65% | 75% |

## Costs and raises

- **Difficulty.** Apply the [contract cost multiplier](Game%20Modes%20and%20Tutorial.md#difficulty) once.
- **Legends** cost ten times the usual rate. A $10,000 annual contract becomes $100,000.
- **Raises.** A mangaka asks when any skill crosses a multiple of 10 or a manga reaches high popularity. The new pay is their base value from current skills, +10% for a popularity raise, for the rest of the contract. Refusing lowers motivation and the mangaka–publisher relation.

## Related documents

[Mangaka](Mangaka.md), [Manga](Manga.md), [Relationships](Relationships.md), [Research](Research.md), [Finances and Economy](Finances%20and%20Economy.md)

## Open questions

**61A.** What is the per-arc price, and how do we calculate remaining value and the final 10% bidding window for a whole-title contract without revealing the hidden length?

**61B.** When offered duration changes, should acceptance compare compensation for the offered term or keep the original total ask? The latter can reward longer deals at a lower rate.

**61C.** If the last covered chapter also triggers the ending notice, does automatic coverage apply before expiry? What happens if a required per-arc Conclusion deal fails?
