# Contracts

A contract defines pay, publication schedule and duration. The player begins with one-shots. See [Research](Research.md#research-nodes) for later unlocks.

## Contract types

Base annual value = mean of the mangaka’s six skills × $1,000. Use the [scheduled release count](Calendar%20and%20Simulation.md#release-schedules) when pricing chapters. Round only for display.

| Type | Agreed at signing | Pay | Ends |
| --- | --- | --- | --- |
| One-shot | One chapter on a fixed [one-month schedule](#one-shot-timing) | 2× the monthly per-chapter fee | On publication, including any postponement |
| Per chapter | Fee and chapter count | Annual value ÷ scheduled releases per year | At the agreed count, subject to the Conclusion adjustment |
| Per arc | One story arc with a locked chapter count | [95% of the standard rate](#per-arc-compensation), spread over the arc | At the arc boundary. Negotiate again for each new arc. |
| Per time period | A salary and a term based on the release schedule | Yearly value × contracted weeks ÷ 48 | At the agreed end date, with automatic coverage for an unfinished Conclusion already underway |
| Per completed manga | One title only | 10% off the per-chapter fee, spread over each chapter cycle | When that title ends. A second title requires a separate agreement. |

| Avg skill | Yearly | Per chapter, weekly | Per chapter, every two weeks | Per chapter, monthly | One-shot |
| --- | --- | --- | --- | --- | --- |
| 10 | $10K | $208 | $417 | $833 | $1,667 |
| 30 | $30K | $625 | $1,250 | $2,500 | $5,000 |
| 50 | $50K | $1,042 | $2,083 | $4,167 | $8,333 |
| 70 | $70K | $1,458 | $2,917 | $5,833 | $11,667 |

- **Per chapter.** A player can offer more chapters than the hidden target. On completion, pay for delivered work only. Unused chapters carry no fee or relation penalty. This waiver applies only to per-chapter agreements.
- **Salary.** Pay through the end of the term, even between series. A rested mangaka has [pitch priority](Editors.md#pitches). Starting a new title leaves the salary term intact. On accepting a pitch, check for active salary coverage with this publisher before opening a negotiation. If covered, attach the title to that agreement, apply the [new-title relation gain](Relationships.md#mangakapublisher-relation) once and continue the same payroll entry. Otherwise open direct negotiation for an eligible pitch. An unrelated contract cannot cover the title.

### Missed pitch research deadlines

If a [topic or genre deadline](Editors.md#pitches) passes with required research missing, resolve the pitch once. Clear its remaining deadlines and free its editor slot.

- **Salary already in force when the pitch was accepted.** Drop only the proposed title. The mangaka resumes resting between series. Keep the same pay and end date. The proposal never counts as a canceled series, a declined pitch or a broken contract. Charge no termination fee and apply no relation penalty.
- **New agreement signed for this pitch.** Apply [normal contract cancellation](#renewals-rival-bids-and-cancellation) once, even if multiple requirements were missed.

### Weekly installments

Use the signed price after discounts. Spread a one-shot over four production weeks, a chapter fee over its one, two or four scheduled weeks, and an arc total over the scheduled production weeks in that arc. Whole-manga deals use the discounted chapter rate each cycle. Divide annual salary by 48 or monthly salary by four. Carry rounding differences forward so a full cycle pays exactly the agreed amount.

The [publisher’s weekly budget](Finances%20and%20Economy.md#weekly-operating-expenses) charges each installment once. Publication adds no further charge. During a postponement, pause unpaid production installments and continue salary. Keep cancellation fees separate.

### One-shot timing

After required research, produce the one-shot on a fixed [four-week schedule](Calendar%20and%20Simulation.md#release-schedules) (48 clock ticks). Publish at the end of week four. A one-week postponement moves publication to week five and keeps the agreement active.

### Per-arc compensation

1. Calculate the standard chapter rate for the agreed release schedule. Multiply it by 0.95 and the arc’s locked chapter count to get the base arc price.
2. Divide the negotiated arc total by that chapter count to get the agreed payment per chapter. The 5% discount is already included in the base price.
3. Pay in weekly installments. Remaining value equals the agreed arc total less installments already paid.

For example, a 30-chapter arc at a standard rate of $2,000 per chapter has a base price of $57,000. If signed at that price, each chapter accounts for $1,900. After 10 deliveries, $19,000 has been paid and $38,000 remains.

### Conclusion arc coverage

Show the [ending notice](Manga.md#hidden-story-length-and-ending-notice) only after the qualifying arc’s final chapter and rewards. It offers the Conclusion as the sole next arc. The notice itself never extends a contract.

**Expiry at the boundary (Option C).** If the last covered chapter triggers the notice, show the length, cost and two choices before production. Closing the window leaves the decision pending.

- **Continue.** For chapter or salary deals, confirm coverage for the Conclusion at the existing rate. For a per-arc deal, negotiate the final arc. Start production only once covered.
- **Discontinue.** Let the agreement expire. Mark the series Discontinued and apply the [fan loss](Fans.md#archiving-a-title) once. No termination fee or cancellation relation penalty applies. A failed per-arc negotiation has the same outcome.

For example, if chapter 150 ends the agreement and the mangaka proposes 15 more chapters at $2,000 each, the player can approve $30,000 of work or stop at chapter 150.

**Active coverage.** A whole-title deal includes the Conclusion. Use existing coverage first. Ending the series early under an active contract counts as [cancellation](#renewals-rival-bids-and-cancellation).

**Expiry during the Conclusion.** Once the Conclusion is underway, automatically extend coverage at the existing rate for the remaining work only.

**Per chapter.** Pay weekly through the final chapter. Remove any unused chapters when the story ends without a premium, cancellation fee or relation penalty.

| Chapters remaining before notice | Announced length | Adjustment | Remaining pay at $2,000 per chapter if all 15 are delivered |
| ---: | ---: | --- | ---: |
| 60 | 15 | Remove 45 unused chapters | $30,000 |
| 15 | 15 | No change | $30,000 |
| 5 | 15 | Extend by 10 when the first 5 are used | $30,000 |

If coverage expires during the Beginning or a regular arc, use [normal renewal](#renewals-rival-bids-and-cancellation). An ending notice cannot revive a discontinued series.

#### Salary coverage during the Conclusion arc

**Salary.** Extend an expiring term through the final release only if the Conclusion is underway. Preserve any longer term. The player may choose a later end date. Continue the existing salary without a per-chapter charge.

| Schedule | Time to publish 15 more chapters | Already covered | Automatic extension |
| --- | ---: | ---: | ---: |
| Weekly | 15 weeks | 5 weeks | 10 weeks |
| Every two weeks | 30 weeks | 5 weeks | 25 weeks |
| Monthly | 15 months (60 weeks) | 5 months (20 weeks) | 10 months (40 weeks) |

Use the actual release dates and [four-week months](Calendar%20and%20Simulation.md#release-schedules).

## One-shot catalog and serialization

Keep a permanent catalog entry when a one-shot earns quality 60+ or meets the [monthly sales cutoff](Sales.md#monthly-one-shot-sales-cutoff). Rank all individual releases in the publication month by copies sold. Round the top 25% up to a whole position and include every tie at that position. The catalog remains available before series contracts unlock. Qualifying both ways creates only one entry.

1. **First opportunity (17A · A).** Show one direct serialization invitation at the start of the week after the title first qualifies. For **quality 60 or higher**, qualify on actual publication and prompt the following week. For **sales only**, wait for the [month’s final ranking](Sales.md#sales-history) after week 4 and prompt in week 1 of the next playable month. Include the closing week’s releases before ranking. The [first tutorial invitation](#tutorial-serialization-hold) has its own hold. Keep the catalog entry and prompt state by title ID. Recheck availability and never repeat a prompt, payout or fan gain on a reload or a second qualification.
2. **Check research.** If Per chapter contracts is already unlocked, enable **Negotiate now** immediately. Otherwise hold the original mangaka for the [two-week research window](#serialization-research-window).
3. **Negotiate now.** Clicking the enabled button opens [direct negotiation](#acceptance-score) with the original mangaka for up to three offers. This is the one-time exception to weekly bidding. Reopening an unfinished discussion resumes its existing terms and attempts.
4. **Decline or fail.** Declining the invitation or ending the direct negotiation unsigned starts the [four-week recruitment break](Mangaka.md#getting-mangaka) once. A rejected offer with attempts remaining keeps the negotiation open unless the mangaka walks away. If the break starts at the beginning of week 2, weeks 2–5 are blocked and offers reopen at the beginning of week 6.
5. **Later attempts.** Keep the entry available for viewing. After any applicable break, use [weekly bidding](#weekly-bidding) for every later approach. Never reissue the direct invitation.

Check the [player approach rule](#player-initiated-recruitment), availability and unlocked contract types before offering terms. A rival contract temporarily blocks the offer. The one-shot stays listed. Signing creates a linked series with the [original private target](Manga.md#hidden-story-length-and-ending-notice). The one-shot remains closed.

**Timing example.** A January week 1 one-shot scoring 60 prompts in January week 2. A score of 55 qualifies only if that individual release ranks in the top quarter across all January releases. In that case the prompt is due in February week 1. Start the research window when the invitation opens. A quality qualifier that later ranks in the top quarter gets no second invitation.

### Tutorial serialization hold

For the [qualifying Mission 10 one-shot](Game%20Modes%20and%20Tutorial.md#first-tutorial-serialization-invitation), reserve its mangaka in the catalog before returning them to the hiring pool. The reservation blocks all publishers’ other approaches and new pitches. It creates no contract, payment or recruitment stress break. Only this title’s direct invitation can use the reservation.

Save the hold, original IDs and pending prompt with the catalog entry. Schedule one job for the first playable week after both Mission 14 and qualification. For a sales-only title, use the month-end result even if Mission 14 finished earlier. Never replace an already delivered prompt. Preserve the same reservation through scheduling, display and research. While the tutorial is active, this first invitation has no two-week expiry. The usual three offers, decline, failed signing and successful signing rules apply once the player acts. Clear the reservation on resolution.

**Interrupted tutorial.** If the tutorial fails or reaches its time limit before the invitation can appear, clear the hold and pending job, retain the catalog entry and release the mangaka without a break. If research is still pending on an already displayed invitation when the tutorial ends, start the standard research window at that point without showing another prompt. Preserve any negotiation in progress.

### Serialization research window

Except for the [tutorial hold](#tutorial-serialization-hold), when the invitation opens with [Per chapter contracts](Research.md#research-nodes) still locked, show the remaining RP and a two-week countdown beside **Negotiate now**. Keep the button disabled until research finishes. Reserve the mangaka for this opportunity during the countdown. Use the existing research project and progress. Opening or reloading the invitation never restarts the timer.

- **Complete on time.** Credit the final work step of the second week before checking expiry. On completion, stop the countdown and enable **Negotiate now** immediately. The deadline applies to research only. The player opens negotiations with the button.
- **Miss the deadline.** End the direct opportunity and return the mangaka to the normal market immediately. Keep the one-shot in the catalog. No four-week break, failed offer, cancellation fee or relation loss applies. Research completed later unlocks the contract type without restoring the invitation. Future approaches use [weekly bidding](#weekly-bidding).

**Example.** An ordinary quality-qualified release in week 1 opens its invitation at the start of week 2. Weeks 2 and 3 count toward research. If the project is still incomplete after week 3’s last step, the mangaka is available on the open market at the start of week 4.

## What the mangaka requests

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

For a new series, use the [private chapter target](Manga.md#hidden-story-length-and-ending-notice). At renewal, use the remaining plan. If a locked arc has already passed the target, use its remaining chapters. Once announced, the Conclusion schedule sets the minimum salary extension.

Combine the [duration traits](Mangaka.md#contract-duration-ranges) before the draw. Without a matching trait use 70–130%. Keep full precision until the final count.

Roll one percentage uniformly per negotiation. Multiply by remaining chapters for chapter deals or projected weeks through the final release for salary deals. Round up to a whole chapter or week, minimum one. Hide the roll and target. The publisher may offer terms outside this range.

| Agreement | Projected work | Base request | If the story finishes early |
| --- | --- | --- | --- |
| Per chapter | 200 chapters | 140–260 chapters | Stop installments after the final chapter. Waive unused chapters. |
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

Shorter and longer offers incur the same penalty for an equal percentage difference. Deduct 0.25 acceptance points per percentage point.

**Penalty = 25 × absolute difference in length ÷ requested length**

Compare chapter counts for per-chapter offers and weeks for salary offers. Use the request for the offered contract type. A one-shot, single arc or single title has no adjustable duration and no duration penalty. Preserve fractional points until the outcome is decided.

| Requested | Offered | Difference | Points deducted |
| ---: | ---: | ---: | ---: |
| 100 | 25 | 75% short | 18.75 |
| 100 | 50 or 150 | 50% | 12.5 |
| 100 | 75 or 125 | 25% | 6.25 |
| 100 | 100 | 0% | 0 |
| 1,000 | 999 or 1,001 | 0.1% | 0.025 |
| 1,000 | 750 or 1,250 | 25% | 6.25 |

### Proportional compensation (Option A)

For chapter and salary offers, preserve the original requested rate per chapter or week. Recalculate from the original discounted ask on each edit. Fixed-scope contracts keep their ask.

**Adjusted ask = original total ask × offered length ÷ requested length**

Use the adjusted ask for pay points, pay feedback and the above-ask signing bonus. Keep the original requested length for the duration penalty. Matching the requested rate earns 100 pay points at any length.

For a first offer of $100,000 against a request for 100 chapters at $1,000 each, with no other modifiers, the scores are as follows.

| Chapters offered | Adjusted ask | Pay points | Duration deduction | Final points |
| ---: | ---: | ---: | ---: | ---: |
| 50 | $50,000 | 300 | 12.5 | 287.5 |
| 100 | $100,000 | 100 | 0 | 100 |
| 150 | $150,000 | 33.33 | 12.5 | 20.83 |

At the requested rate, $50,000 for 50 chapters and $150,000 for 150 chapters both score 87.5. Round only for display.

### Acceptance score

**Tutorial exception.** In [Missions 9 and 11](Game%20Modes%20and%20Tutorial.md#guided-one-shot-negotiations), guide the player to a guaranteed offer before the negotiation can close unsuccessfully. Keep normal scoring and the three-offer limit.

Allow three direct offers per incoming pitch. Use [weekly bidding](#weekly-bidding) for targeted recruitment. Start at zero. Every submission uses one turn, even if unchanged. Save the preference roll, attempts, score and outcome to prevent rerolls.

For negotiated renewals only, check the [mangaka–publisher relation](Relationships.md#renewal-acceptance) before accepting offers. At zero, refuse renewal immediately without using a turn. Initial contracts and automatic Conclusion adjustments skip the renewal modifier. A player who initiates recruitment must still pass the [approach check](#player-initiated-recruitment).

1. Calculate pay points = 200 × (offered compensation ÷ adjusted ask) − 100 for a positive ask.
2. Subtract the contract type penalty, the duration penalty and 15 points for each previous submission. Add the signed renewal modifier once per offer when applicable. Compute each offer from scratch and retain the full score until all modifiers have been applied.
3. Keep the full score above 100. Floor it at −100. Compare unrounded points when ranking competing offers. Display points separately from probability, which stays between 0% and 100%. Show the offer number, result and attempts left.

| Offer | Turn penalty | Primary pay for 100 | Secondary pay for 100 | Other eligible type pay for 100 |
| --- | ---: | ---: | ---: | ---: |
| 1 of 3 | 0 | $20,000 | $22,500 | $26,500 |
| 2 of 3 | −15 | $21,500 | $24,000 | $28,000 |
| 3 of 3 | −30 | $23,000 | $25,500 | $29,500 |

These examples assume a $20,000 ask, matching duration and no relation modifier. Each failed round raises the guaranteed signing price by 7.5% of the adjusted ask. The requested rate stays fixed.

| Direct negotiation score | Offers 1 and 2 | Offer 3 |
| --- | --- | --- |
| −100 | End negotiations immediately and reduce the mangaka–publisher relation by 10 | Same |
| Above −100 through 0 | Reject this offer. Allow another offer. | Decline and close negotiations |
| Above 0 and below 100 | Roll once using the score as the percentage chance of acceptance. On failure, allow another offer. | Decline and close negotiations without a roll |
| 100 or higher | Sign immediately | Sign immediately |

Explain before the third direct offer that it must reach 100 points. Failed negotiations create no contract or early termination fee. Outbound recruitment uses the [weekly acceptance bands](#weekly-acceptance-check).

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
| $21,000 | 110 | 85 | 45 |
| $22,500 | 125 | 100 | 60 |
| $25,000 | 150 | 125 | 85 |
| $26,500 | 165 | 140 | 100 |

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

Name the rolled preferences in feedback and explain how extra pay affects acceptance.

**Worked example.** With the primary type, a $14,400 opening offer for 80 chapters against a $20,000 and 100-chapter request has an adjusted ask of $16,000. It earns 80 pay points and loses 5 for length. The first offer has 75 points and a 75% chance. If declined, show both low pay and too few chapters. A second offer of $21,500 for 100 chapters earns 115 pay points minus 15 for the prior attempt, guaranteeing acceptance.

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
- **Salary expiry mid-chapter (Option A).** Outside an unfinished [Conclusion](#conclusion-arc-coverage), if the salary term expires without renewal, stop production immediately. Pay through the last covered week, discard the unfinished chapter and mark the series Discontinued. Apply the [30% discontinuation loss](Fans.md#tracking-publisher-fans-by-title) once to the remaining publisher fans credited to that title. No early termination fee or cancellation relation penalty applies.
  - If coverage ends after two active weeks of a four-week chapter, pay for two weeks. The editor keeps [support XP](Employees.md#task-based-skill-xp) earned for those weeks. The unfinished chapter earns no sales or publication XP. Earlier chapters stay in the catalog.
- **Renewal.** Recalculate the ask from current skills, fans and last manga quality. Apply the [renewal modifier](Relationships.md#renewal-acceptance). Automatic extensions during an unfinished Conclusion skip negotiation.
- **Advance offers.** Check [rival interest](#rival-bid-chances) once when a whole-title deal enters the Conclusion or a fixed term enters its last 10%. If a rival bids, open week one immediately and let the current publisher respond. With no bids, follow normal expiry or renewal rules and skip the stress break.
- **Keeping a mangaka.** The current publisher may counter at any relation score. Use the same [bid ranking](#ranking-competing-offers) for everyone. Apply normal relation gains for completed contracts and signed renewals. Uncontested renewals follow the [renewal rules](Relationships.md#renewal-acceptance).
- **Timing.** Resolve the [last available round](#weekly-acceptance-check) before the current contract expires. A winning advance bid creates a [pending agreement](#pending-advance-agreements) for future work. The current agreement stays in force. A player may [approach a rival’s mangaka](Publishers.md#top-50-and-recruitment) only after expiry without renewal.
- **Early termination.** Only the publisher may cancel. Charge 20% of the unpaid contract value. Exclude installments already paid. Deduct 30 [mangaka–publisher relation points](Relationships.md#mangakapublisher-relation) for breaking the contract and another 20 only if the publisher cancels a serialized title before its Conclusion arc begins. A [one-shot cancellation](Relationships.md#mangakapublisher-relation) costs 30 relation points in total. Completion, expiry and [rival bankruptcy](Publishers.md#rival-bankruptcy) carry no early termination fee.
- **Per completed manga.** For early cancellation, remaining value covers only unpaid installments in the current arc. Exclude future arcs and the hidden chapter target. With 20 chapters left in the arc at $2,000 each, the fee is 20% × 20 × $2,000 = **$8,000**.
- **Illness and retirement.** Illness delays work without ending the contract. Even during a four-week illness, a publisher that cancels owes the full 20% fee. Once [retirement is confirmed](Mangaka.md#retirement-and-replacement), block new signings and renewals. Honor current coverage, including required Conclusion extensions. At its actual end, retire the mangaka before any pending agreement can activate. Release outstanding offers and reservations without a recruitment break.

### Pending advance agreements

An active negotiation, bidding contest or pending agreement occupies the current stage of one [opportunity record](Publishers.md#looking-up-a-reservation). Keep the contest’s ID when replacing its details with the winning advance terms. Resolve the editor through the winning publisher’s reservation on that entry. A new offer in the same contest never creates another slot.

When an advance bid wins, save its agreed offer, the mangaka, the current contract and the winning opportunity’s [editor reservation](Publishers.md#editor-slot-reservations). Release losing reservations. Keep the winning offer pending through any required Conclusion extension. It carries no payroll charge or signing gain until activated. Loading a save must preserve the winning terms and reservation without another bidding round.

**4A · At the actual end of the current contract**, check the mangaka’s availability, the winning publisher’s budget and editor capacity. Count its own reserved slot as available. If that editor is unavailable, check other eligible editors at the same publisher. For a rival, both the reserved editor and any replacement must [qualify for the title’s genre](Publishers.md#editor-slot-reservations). Player assignments remain unrestricted by genre.

- **Checks pass.** Sign once on the accepted terms and convert the reservation to an assignment when work starts. Charge only the active agreement.
- **Checks fail.** Withdraw the pending agreement and release its reservation. If the mangaka is otherwise eligible, return them to the available pool immediately. No four-week break, runner-up offer or automatic rebid. This is a failed activation after a win, distinct from a contest that closed without a winner.

### Player-initiated recruitment

The player can approach an available mangaka only if they previously signed a contract together and still have a [mangaka–publisher relation](Relationships.md#starting-values-and-limits) **strictly above 0**. Check before opening negotiations and again before submitting an offer. A missing relation or a score of 0 blocks the approach without spending an attempt. Prestige cannot bypass this rule.

Relationships checks prior signing and current relation. Contracts checks availability, including existing commitments and recruitment breaks. Apply both checks to the Top 50, mangaka profiles, the one-shot catalog and any other player-initiated approach. An incoming pitch can lead to a first signing or rebuild a zero score. Apply the [new-title gain](Relationships.md#mangakapublisher-relation) once the work is under contract. Responding to a competing offer as the current publisher follows its own rules. Ordinary negotiated renewals still require a positive relation.

### Weekly bidding

Use weekly bidding for [advance offers](#renewals-rival-bids-and-cancellation) and for direct recruitment of an available mangaka through the Top 50, a list or another approach. Allow the player and interested rivals one offer each per week for up to three weeks. Before entering, a rival must [reserve a qualified editor’s slot](Publishers.md#editor-slot-reservations) for the proposed work. Resolve competing offers together. A winning bid ends the contest immediately. After three failed offers, lock the bidder out for this opportunity, even if it changes editors. An offer at −100 eliminates that bidder immediately. Incoming pitches needing a new agreement and the [first serialization invitation](#one-shot-catalog-and-serialization) use up to three direct offers. An ordinary renewal does not open a weekly contest by itself.

**Eligibility and prestige.** Compare current company prestige with [preferred publisher prestige](Mangaka.md#preferred-publisher-prestige). An AI publisher cannot target a mangaka above its prestige. For competitive bids, add the following modifier once after scoring terms and prior submissions. Treat the lower tier as a player-only case for testing.

| Publisher compared with preferred tier | AI can enter | Points |
| --- | --- | ---: |
| Below | No | −20 for an eligible player |
| Equal | Yes | 0 |
| Above by any amount | Yes | +20 |

**Opening target (Option B).** Use the highest Scouting skill on the rival’s editor roster. Draw a target uniformly from 0.75 × Scouting through 100. At Scouting 20, 50 and 80 the minimums are 15, 37.5 and 60. The target guides the offer amount using the editor’s compensation estimate. It never adds points to an offer. Score the actual terms with the same pay, preference, duration and prior-offer rules as the player. Apply prestige once. Publisher budgets limit what they can offer.

#### Rival spending by personality (Option C)

Apply each increase to the original opening offer, subject to the publisher’s budget. Score the actual compensation with the usual prior-submission penalties. Scouting still guides the opening bid.

| Publisher style | Week 2 | Week 3 | Example with a $20,000 opening bid |
| --- | ---: | ---: | --- |
| Safe | +5% | +10% | $20,000 → $21,000 → $22,000 |
| Niche | +10% | +20% | $20,000 → $22,000 → $24,000 |
| Trend Chaser | +15% | +30% | $20,000 → $23,000 → $26,000 |
| Talent Hunter | +20% | +40% | $20,000 → $24,000 → $28,000 |

#### Ranking competing offers

1. Compare the final, unrounded acceptance points of all eligible bids together. The highest score of at least 70 advances to the weekly acceptance check. Rank all offers before signing. If bids score 110 and 140, the 140 wins automatically regardless of submission order. For advance offers, winning reserves the future agreement until the current contract ends.
2. For an exact tie at the top, compare the mangaka’s existing [mangaka–publisher relation](Relationships.md#starting-values-and-limits) with each tied bidder. The highest relation wins. Use the scores before signing. Compensation already affects acceptance and gets no separate tiebreak.
3. If relation scores also tie or no comparable history exists, draw uniformly among the remaining leaders. Save the result.

For example, with bids of 140, 140 and 110, compare relations only for the two bids at 140. A relation of 65 beats 45. Equal relations give each of those two publishers a 50% chance.

#### Weekly acceptance check

Apply the same bands each week after all modifiers, including −15 points per previous submission. Exclude scores below 70 without rounding. Resolve ties first, then make at most one acceptance roll per mangaka that week. Only the leader can sign. Save the result.

| Leading score | Chance to sign |
| --- | ---: |
| Below 70 | Ineligible |
| 70 to under 80 | 30% |
| 80 to under 90 | 40% |
| 90 to under 100 | 50% |
| 100 or higher | 100%. The leading bid wins without a roll. Advance winners remain pending until activation. |

With bids of 92, 85 and 69, only the 92 gets a roll at 50%. If it fails, the 85 gets no roll that week. If everyone scores below 70, skip the roll.

If the round produces no winner, continue next week unless three rounds have elapsed, all bidders have been eliminated or the current contract expires in an advance contest. When a live contest closes without a winner, release all reservations and start the mangaka’s [four-week stress break](Mangaka.md#getting-mangaka) once.

**Advance bidding at expiry (23A).** If the contest is still open in the contract’s final week, resolve that week’s round once before expiry. Account for any required Conclusion extension. A final-round winner goes through the [activation checks](#pending-advance-agreements) at expiry. Never carry unused rounds past expiry or add a second roll in the final week.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Short bidding windows.** A 20-week contract opens bidding in week 19. If the contest remains open, week 20 is the final round. Short windows give publishers fewer chances to improve their bids. Compare signing rates and four-week break frequency across contests with one, two and three rounds available at opening.

### Rival bid chances

Rivals fill most openings through [pitches](Publishers.md#ai-publishers). An AI publisher may pursue a mangaka for new work if **at least one** condition applies when interest is checked.

| Qualification | Test |
| --- | --- |
| Established mangaka | The mangaka’s [asking tier](#what-the-mangaka-requests) is 4 or 5. |
| Bestselling title | At least one of their titles ranks 1–10 in Japan by [calendar-year copies sold to date](Sales.md#top-50-rankings), regardless of the player’s selected sort. |
| Recent award | The mangaka or their work won a [qualifying December award](Awards.md#recruitment-eligibility). This qualifies the mangaka from January through June of the following year only. |

From July week 1, new and revised AI offers require the asking tier or sales qualification. Honor previously won bids. These tests govern rival interest only. A tier 2 mangaka with a top-ten title still requests tier 2 terms. Multiple qualifications grant one roll.

For each opportunity, check prestige, budget and available editor slots before rolling interest once per eligible rival. Use the same check for advance offers and direct recruitment. Carry existing offers forward without rolling interest again. No rival is guaranteed to bid. Interest chance = 10% × asking tier + 5% × rival prestige. The asking tier and preferred publisher prestige can differ. Only actual bids enter the acceptance check.

| Mangaka asking tier | Rival prestige 1 | Rival prestige 3 | Rival prestige 5 |
| --- | --- | --- | --- |
| 1 | 15% | 25% | 35% |
| 3 | 35% | 45% | 55% |
| 4 | 45% | 55% | 65% |
| 5 | 55% | 65% | 75% |

## Costs

- **Difficulty.** Apply the [contract cost multiplier](Game%20Modes%20and%20Tutorial.md#difficulty) once.
- **Legends** cost ten times the usual rate. A $10,000 annual contract becomes $100,000.
- **Pay is fixed per contract.** A mangaka never asks for a raise. Pay is set only when a contract is signed or renewed, from the mangaka's current skills, fans and last manga quality.

## Related documents

[Mangaka](Mangaka.md), [Manga](Manga.md), [Relationships](Relationships.md), [Research](Research.md), [Finances and Economy](Finances%20and%20Economy.md)
