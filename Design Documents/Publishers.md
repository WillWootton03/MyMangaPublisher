# Publishers

The player and 4–10 rivals compete in Japan. All publishers share a reader market, staff pools, annual awards and prestige rankings.

## Shared rules

- Track company identity, office tier, staff, signed creators, active series, catalogue, [weekly finances](Finances%20and%20Economy.md) and [fans](Fans.md).
- Compare [market share](Sales.md#where-the-figures-go) over 12 weeks. Use the same [awards](Awards.md) and [annual prestige ladder](Prestige%20and%20Progression.md) for all publishers.
- Rivals can take declined pitches, recruit available creators and make [contract-end bids](Contracts.md#renewals-rival-bids-and-cancellation). Player recruitment follows the restrictions below.

## Top 50 and recruitment

Open **Top 50** from the menu as a compact dropdown list of Japan’s best-selling manga. Default to [calendar-year copies sold](Sales.md#top-50-rankings). Offer all six sorting options and update the metric column and ranking when the player changes the sort. Each row has two independent links.

| Rank | Cover | Manga title | Mangaka | Copies sold, year to date | Latest chapter | Overall score |
| ---: | --- | --- | --- | ---: | ---: | ---: |
| 1 | Small cover thumbnail | Sample title | Creator name | 825,000 | 104 | 87/100 |

- **Select the title** to open the manga profile. Show the cover, publisher, genre, topics, publication status, release schedule, sales compared with the same period last year and [chapter history](Manga.md#chapter-history). Keep the latest published chapter and its saved score visible during delays.
- **Select the mangaka** to open their profile even while they are signed elsewhere. Show their current publisher, contract type, remaining commitment and agreed compensation with its payment unit. Show remaining weeks or chapters for fixed terms. For one-arc or one-title deals, show the contractual endpoint without revealing hidden story length. If unsigned, show “Available” and clear the previous contract details.
- **Current skills**\* — Show all six current skill ratings exactly during prototype testing. Hidden potential caps remain private.

\* **Full game.** Send an editor to scout the creator before revealing current skill estimates. Use the editor’s [Scouting forecasts](Editors.md#scouting-forecasts) to display a range for each skill. Viewing a profile alone reveals no skill ratings.

Disable recruitment offers while the creator is under contract with another publisher, including the final 10%. Explain why the offer is unavailable. Check availability again before submitting an offer. A renewal keeps the creator unavailable.

Recruit free mangaka for new work only. Existing titles remain with their publisher and follow the [series ending rules](Manga.md#from-pitch-to-ending). Rehiring a creator never revives or transfers an old series. Editors still handle new pitches.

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
- **Editors.** Recruit from the [shared pool](Employees.md) after the player chooses a first editor. Reserve 30% of starting funds for first-year salaries. Hire the best affordable editor, then the next until the next hire would exceed that budget. Fill their slots without overload. Rival editors do not pitch.
- **Marketers.** Hire actual marketers from the shared employee pool. They can be poached. Automate [campaign selection and allocation](Marketing.md#campaigns) for rivals.
- **Resizing.** After promotion or relegation an AI publisher moves to the matching office tier, and its editors and manga grow or shrink over a few months.
- **Styles.** Safe publishers favor proven genres and rarely poach. Trend chasers react quickly to market shifts. Talent hunters bid aggressively and poach often. Niche publishers specialize in one or two genres and retain staff.
- **Bankruptcy.** Only prestige 1 rivals can fail. Replace them as described below.
- **Automatic unlocks.** AI publishers instantly unlock every research node for their prestige level when they reach it, and every decade node when the decade changes ([Research](Research.md)).

### Rival bankruptcy

When a prestige 1 rival closes under the [bankruptcy rules](Finances%20and%20Economy.md#bankruptcy), resolve the following before generating its replacement.

| Record | Outcome |
| --- | --- |
| Editors, marketers and other employees | Return to the unemployed pool. Record the closure as their last employment date. |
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
5. **Everything else.** Popularity, fans, sales, awards and legends follow the same rules as your manga, so the two can be compared directly.

## Related documents

[Editors](Editors.md), [Contracts](Contracts.md), [Chapter Quality](Chapter%20Quality.md), [Prestige and Progression](Prestige%20and%20Progression.md), [Finances and Economy](Finances%20and%20Economy.md)

## Open questions

**71A.** Rival editors never pitch. How do rivals replace finished series if the player has not declined enough pitches to fill their slots?

**71B.** Does the 30% first-year salary budget cover only editors or also marketers?
