# My Manga Publisher: Contracts

Dec 14, 2026 · @Will

Contracts are the main decision point: how you sign people shapes cash flow and risk. My Manga Publisher is a real-time manga publishing tycoon in Unity, starting in rural Japan in 1980. [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU).

## Contract types

Every contract sets the type, release cycle (weekly, bi-weekly or monthly) and pay. Pay comes from the mangaka's **base yearly value**: the average of their 6 skills × $1,000. All numbers in this doc are placeholders.

| Type | Agreed at signing | Pay | Ends |
| --- | --- | --- | --- |
| One-shot | A single month-long chapter | 2× the monthly per-chapter fee | After that chapter |
| Per chapter | A fee per chapter and a chapter count (for example 10, 20 or 150) | Yearly value ÷ chapters per year (52 weekly, 26 bi-weekly, 12 monthly) | When the chapter count is reached |
| Per time period | A salary for 6 months to 1 year | Yearly value, prorated | At the end of the period |
| Per completed manga | A chapter count for the whole manga | Per-chapter fee × chapter count, 10% cheaper, paid chapter by chapter | When the chapter count is reached |

| Avg skill | Yearly | Per chapter, weekly | Per chapter, bi-weekly | Per chapter, monthly | One-shot |
| --- | --- | --- | --- | --- | --- |
| 10 | $10K | $192 | $385 | $833 | $1,667 |
| 30 | $30K | $577 | $1,154 | $2,500 | $5,000 |
| 50 | $50K | $962 | $1,923 | $4,167 | $8,333 |
| 70 | $70K | $1,346 | $2,692 | $5,833 | $11,667 |

- **One-shot to series:** if a one-shot reaches quality 60+ or sales in the top 25% of that month's releases, you are prompted at once to turn it into a series.
- **Series ends early on a per time period contract:** you keep paying; the mangaka rests, then pitches a new manga under the same contract.

## Asking contract

Each mangaka asks for a type, terms and price. The asking tier is the average of their fan tier and their last manga's quality tier, rounded down. A mangaka with no previous manga asks at tier 1.

| Tier | Mangaka's fans | Last manga's quality | Asks for | Typical terms |
| --- | --- | --- | --- | --- |
| 1 | Under 1K | Under 30 | One-shot or per chapter | 10 to 20 chapters |
| 2 | 1K to 10K | 30 to 49 | Per chapter | 20 to 50 chapters |
| 3 | 10K to 50K | 50 to 64 | Per chapter or per time period | 50 chapters or 6 months |
| 4 | 50K to 200K | 65 to 79 | Per time period | 6 months to 1 year |
| 5 and Legends | 200K+ | 80+ | Per completed manga | Full series chapter count |

Fan bands wait on the Fans doc's scale.

## Negotiation

- You set the pay and release cycle, plus the chapter count or length.
- **At or above the asking price:** they accept. Paying more than they ask raises their relation with your publisher.
- **Below the asking price:** they counter or refuse. Each offer adds 2 **dissatisfaction** per 1% under (0 to 100), and their asking price drops by a quarter of the gap. Lowballing costs no relation.
- **Walking away:** at 100 dissatisfaction they walk away and their relation with you drops. This is the only relation loss in negotiation.
- Dissatisfaction is saved if you leave the menu mid-negotiation, and resets to 0 once the contract is signed.
- **Offering a different contract type:** you can offer a type other than the one they ask for, for example when you haven't researched their type yet. Their asking price is then 15% higher, and the wrong type adds dissatisfaction to each offer (amount to decide; suggested +10).

### Editor Negotiation

The handling editor's Negotiation lowers the asking price by 0.2% per point. The Smooth Talker trait takes a flat 5% more off.

| Negotiation | Discount | With Smooth Talker |
| --- | --- | --- |
| 10 | 2% | 7% |
| 30 | 6% | 11% |
| 50 | 10% | 15% |
| 100 | 20% | 25% |

Below Negotiation 90 you see a price range, not the exact ask. Each edge can be off by up to 5% per 10 points under 90 (max 45%). Each edge is rolled separately from 0% to that max, once per mangaka, so the true price can sit anywhere in the range.

| Negotiation | Max each way | Widest possible, true ask $577 | Example roll |
| --- | --- | --- | --- |
| 90 to 100 | Exact | $577 | $577 |
| 80 to 89 | 5% | $548 to $606 | $560 to $606 |
| 70 to 79 | 10% | $519 to $635 | $577 to $620 |
| 60 to 69 | 15% | $490 to $664 | $510 to $590 |
| 50 to 59 | 20% | $462 to $692 | $462 to $577 |
| 40 to 49 | 25% | $433 to $721 | $500 to $700 |
| 30 to 39 | 30% | $404 to $750 | $420 to $640 |
| 20 to 29 | 35% | $375 to $779 | $560 to $770 |
| 10 to 19 | 40% | $346 to $808 | $380 to $600 |
| 1 to 9 | 45% | $317 to $837 | $330 to $820 |

## Renewals, rival bids and cancelling

- **Renewal:** as a contract nears its end you choose to renew or cancel. The mangaka makes a fresh ask from their current skills, fans and last manga quality. They may leave if relation is low.
- **Rival bids:** in the last 10% of a contract, each rival rolls to bid. The chance is 10% per mangaka asking tier plus 5% per rival prestige level. You see the bid at renewal and can beat it only if relation is over 50.
- **Cancelling early:** you pay 20% of the remaining contract value, and their relation with you drops.

| Mangaka tier | Rival prestige 1 | Rival prestige 3 | Rival prestige 5 |
| --- | --- | --- | --- |
| 1 | 15% | 25% | 35% |
| 3 | 35% | 45% | 55% |
| 5 | 55% | 65% | 75% |

## Costs and raises

- **Difficulty:** Easy ×0.75, Normal ×1, Hard ×1.25 (may move to a difficulty doc later).
- **Legends** cost 10× their normal contract: $10K a year becomes $100K.
- **Raises:** a mangaka asks when any skill crosses a multiple of 10 or a manga reaches high popularity. The new pay is their base value from current skills, +10% for a popularity raise, for the rest of the contract. Refusing lowers motivation and relation.

## Rules kept in other docs

- Stress per release cycle and burnout: Mangaka. Point budgets per cycle: Manga.
- Income only from the newest chapter, and the player alone ends a series: Manga.
- Poaching (counter only at relation over 50), editor salary, editor raises and free firing: Editors.
- Relation amounts: the later relationship doc.
- Which contract types you can offer: you start with One-shot only, and the others are unlocked through research ([Research](https://claude.ai/artifact/X4xRXDqDgb9y52Ep2LcDtN)).

## Connects to

Mangaka, Editors, Manga, Fans, Finances, Rivals, Run Goals/Modes (difficulty).
