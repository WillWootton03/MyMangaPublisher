# Publishers

The player and 4–10 rivals compete in Japan. All publishers share a reader market, staff pools, annual awards and prestige rankings.

## Shared rules

- Track company identity, office tier, staff, signed creators, active series, catalogue, [weekly finances](Finances%20and%20Economy.md) and [fans](Fans.md).
- Each publisher keeps one list of active mangaka contracts and a [cached weekly expense total](Finances%20and%20Economy.md#weekly-operating-expenses). Weekly processing visits every agreement. For occasional individual lookups, search the list by contract ID.
- Compare [market share](Sales.md#where-the-figures-go) over 12 weeks. Use the same [awards](Awards.md) and [annual prestige ladder](Prestige%20and%20Progression.md) for all publishers.
- Rivals receive pitches, can take eligible declined pitches and can [bid for available creators](Contracts.md#weekly-bidding). Player recruitment follows the restrictions below.

## Top 50 and recruitment

Open **Top 50** from the menu as a compact dropdown list of Japan’s best-selling manga. Default to [calendar-year copies sold](Sales.md#top-50-rankings). Offer all six sorting options and update the metric column and ranking when the player changes the sort. Each row has two independent links.

| Rank | Cover | Manga title | Mangaka | Copies sold, year to date | Latest chapter | Overall score |
| ---: | --- | --- | --- | ---: | ---: | ---: |
| 1 | Small cover thumbnail | Sample title | Creator name | 825,000 | 104 | 87/100 |

- **Select the title** to open the manga profile. Show the cover, publisher, genre, topics, publication status, release schedule, sales compared with the same period last year and [chapter history](Manga.md#chapter-history). Keep the latest published chapter and its saved score visible during delays.
- **Select the mangaka** to open their profile even while they are signed elsewhere. Show their current publisher, contract type, remaining commitment and agreed compensation with its payment unit. Show remaining weeks or chapters for fixed terms. For one-arc or one-title deals, show the contractual endpoint without revealing hidden story length. If unsigned, clear the previous contract details. During a [recruitment stress break](Mangaka.md#getting-mangaka), show the return date and disable offers for all publishers. Otherwise show “Available” when eligible.
- **Current skills**\* — Show all six current skill ratings exactly during prototype testing. Hidden potential caps remain private.

\* **Full game.** Send an editor to scout the creator before revealing current skill estimates. Use the editor’s [Scouting forecasts](Editors.md#scouting-forecasts) to display a range for each skill. Viewing a profile alone reveals no skill ratings.

Disable recruitment offers while the creator is under contract with another publisher, including the final 10%. Explain why the offer is unavailable. Check availability again before submitting an offer. A renewal keeps the creator unavailable.

An unsigned mangaka may still be ineligible for a [player-initiated offer](Contracts.md#player-initiated-recruitment). Keep the profile visible. Disable the offer button if the player has no existing relation with the mangaka or the score is zero. Explain that a positive mangaka–publisher relation is required.

Approaching an eligible free mangaka for new work opens [weekly bidding](Contracts.md#weekly-bidding). Existing titles remain with their publisher and follow the [series ending rules](Manga.md#from-pitch-to-ending). Rehiring a creator never revives or transfers an old series. Editors still handle new pitches.

## The player's publisher

Follow [new-game setup](Game%20Modes%20and%20Tutorial.md#new-game-setup). The first editor joins when hired. Only the player builds rooms, directs research, takes bank loans and can request a family bailout.

## AI publishers

In a historical world use fictional counterparts of real publishers. Otherwise generate rivals at random. Starting prestige determines budget, office tier, roster, catalogue and fan base.

| Prestige | Starting chance | Budget |
| --- | --- | --- |
| 1 | 20% | $100,000 |
| 2 | 25% | $250,000 |
| 3 | 30% | $600,000 |
| 4 | 15% | $1,500,000 |
| 5 | 10% | $4,000,000 |

- **Staff.** Rival employees can be poached. Keep their skills, levels and salaries current. Assume 100% productivity and skip mood, stress, facility needs and burnout.
- **Editors only.** Rival publishers hire editors from the [shared pool](Employees.md#hiring-firing-and-poaching) after the player picks a starting editor. Reserve 30% of starting funds for first-year editor salaries. Hire the best affordable editors within both budget and headcount limits. A limit does not guarantee a full roster.
- **Monthly pitches.** Each rival editor uses the [monthly pitch check and selection rules](Editors.md#pitches). A rival can receive original pitches even if the player never declines one. A full editor has no monthly pitch chance. Apply the [declined pitch thresholds](Editors.md#declined-pitches) only to work passed over by the player.
- **Production.** Assign each running title to one editor. Sum the roster’s normal [manga slots](Editors.md#workload) for company capacity. Rivals may exceed normal capacity only to keep existing series running [after relegation](#temporary-overload-after-relegation). A vacancy on the payroll alone does not create a manga slot. Check [available slots](#editor-slot-reservations) before pursuing new work.
- **Other departments.** Rivals hire no marketers or researchers in the prototype. Unemployed candidates still follow the [12-month replacement rule](Employees.md#tracking-unemployment). Rivals receive automatic research unlocks.
- **Resizing.** Apply the editor limit immediately when prestige changes. Move to the corresponding office tier over the following months.
- **New titles.** Most rival titles should come from editor pitches, including eligible pitches declined elsewhere. Review the share of new titles from pitches versus targeted recruitment during testing. All rival styles follow the [selective bidding rules](Contracts.md#rival-bid-chances). The current publisher can respond to an advance offer for its own creator.
- **Styles.** Safe publishers favor proven genres and rarely poach. Trend chasers react quickly to market shifts. Talent hunters bid more aggressively for eligible creators. See [weekly bid increases by style](Contracts.md#rival-spending-by-personality-option-c). Niche publishers specialize in one or two genres and retain staff.
- **Bankruptcy.** Only prestige 1 rivals can fail. Replace them as described below.
- **Automatic unlocks.** AI publishers instantly unlock every research node for their prestige level when they reach it, and every decade node when the decade changes ([Research](Research.md)).

### Rival editor limits

Use the rival’s current prestige × 10. The player’s staffing capacity remains tied to [workstations](Offices.md#rooms).

| Current prestige | Editor limit | Titles with full staff at level 1 | Titles with full staff at level 25+ |
| --- | ---: | ---: | ---: |
| 1 | 10 | 10 | 40 |
| 2 | 20 | 20 | 80 |
| 3 | 30 | 30 | 120 |
| 4 | 40 | 40 | 160 |
| 5 | 50 | 50 | 200 |

On relegation, dismiss only editors above the new headcount limit. **Dismissals = max(0, current editor count − 10 × new prestige tier).** For example, a drop to tier 3 dismisses seven editors from a roster of 37 and none from a roster of 28.

Rank editors by the mean of their [eight Editing skills](Employees.md#salary-and-raises) and dismiss the lowest averages first until the roster meets the limit. Exclude genre expertise, overall level and skills from other departments. Return dismissed editors to the shared pool and start their unemployment clock that month. Reassign active titles to free slots before pending bids.

### Temporary overload after relegation

**Prototype rule.** Fill normal slots first. If active titles still exceed capacity, spread the remaining titles across the retained editors. Keep every series running. Apply the usual [overload penalties](Editors.md#workload) to affected editors, including reduced quality across their assignments and higher weekly stress.

While any editor is overloaded, the rival cannot pursue or sign new titles. Withdraw bids that no longer have a slot. Use newly available slots to relieve overloaded editors first. Resume recruitment for new titles only when all editors are within their normal limits and a free slot remains.

For example, 80 active series and 70 normal slots leave 10 temporary assignments above capacity. At 70 series the overload ends. With unchanged capacity and no reservations, the publisher can pursue a new title at 69 series.

### Editor slot reservations

Use the same level-based manga slots for every publisher. Prestige caps the rival’s editor headcount. An individual editor’s overall level determines their title capacity.

**Free slots per editor = max(0, normal manga slots − assigned titles − pending reservations).** Sum free slots across editors. For example, levels 4, 9 and 17 provide 1 + 2 + 3 = 6 slots. With five running series and one pending bid, the publisher has zero free slots.

1. Before considering an incoming pitch, a declined pitch or an outbound bid for new work, check for a free slot on an actual editor. With none free, skip the search or bid. Use free slots after reservations for monthly pitch odds.
2. Reserve one slot on an eligible editor when pursuing a new title. Count the reservation once across all three offers or weeks. The best scout may advise the bid even if a different editor holds the slot.
3. Recheck capacity before submitting and signing. If an editor leaves, reassign active titles first, then move outstanding reservations to free slots. Withdraw an unsupported bid before it can win. Never double-book a slot.
4. For a winning advance bid, keep the slot reserved until the current contract ends. Convert the reservation into an assignment when the new work starts. Keep it between weekly rounds. Release it on final refusal, withdrawal, loss or expiry. Renewing the same active title uses its existing slot. An approach for new work cannot rely on a projected vacancy.

### Rival bankruptcy

When a prestige 1 rival closes under the [bankruptcy rules](Finances%20and%20Economy.md#bankruptcy), resolve the following before generating its replacement.

| Record | Outcome |
| --- | --- |
| Editors | Return to the unemployed pool. Record the closure as their last employment date. |
| Mangaka | Release all contracts without fees or mangaka–publisher relation penalties. Retain personal fans. |
| Ongoing series | Mark Discontinued and archive under the former publisher. |
| Finished titles, awards and achievements | Preserve historical records, including chapter scores. |
| Publisher fans | Remove the closed company’s active following. No fans transfer to its successor. |
| Outstanding debts | Write them off. |
| Replacement | Generate a new prestige 1 publisher with its own staff, budget and catalogue. It inherits no contracts or titles. |

## Rival series simulation

Use the [chapter production schedule](Chapter%20Quality.md#production-schedules) to generate one baseline per arc and one saved score per release.

1. **Arc baseline.** Multiply points per work step by the scheduled chapter steps and arc fit. Compare the result with the cycle maximum. Apply a random swing of up to ±10% to represent mood, editor input and stress.
2. **Chapters.** At each release, multiply the fixed arc baseline by an independent random factor from 0.90 to 1.10. Clamp to 0–100 and round once to a whole number. Save this score for sales, fan calculations, prestige, awards and chapter history. Never reroll on load or reuse the previous chapter as the baseline. Rivals skip detailed stress, pacing and other chapter modifiers.
3. **Arc length.** Each rival arc gets a generated chapter count within its range for the cycle, so its length is known when it starts. A skilled editor usually lands it inside the no-penalty range. A weak editor is more likely to land outside it, which lowers arc fit as usual.
4. **Quality averages.** Update the arc and series totals and counts at publication. Use the unrounded mean of published chapter scores for each arc or series, including the closing chapter. The baseline serves only to generate scores.
5. **Genre XP.** Each simulated publication grants the mangaka [genre XP](Mangaka.md#genres) once in the published genre. Generating the arc baseline grants none.
6. **Everything else.** Popularity, fans, sales, awards and legends follow the same rules as your manga, so the two can be compared directly.

## Related documents

[Editors](Editors.md), [Contracts](Contracts.md), [Chapter Quality](Chapter%20Quality.md), [Prestige and Progression](Prestige%20and%20Progression.md), [Finances and Economy](Finances%20and%20Economy.md)
