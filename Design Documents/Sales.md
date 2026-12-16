# Sales

Each player or rival chapter earns one payout on release, including the final chapter. Earlier chapters generate no additional income.

## Copies and revenue

### Base purchases per release

Count [initial followers](Fans.md#launches-gains-and-losses) before the first sale. Use the same pre-sale fan count for purchases and remaining audience. Add new fans from that release afterward.

Existing fans buy at a 70% rate for testing. For example, 1,000 initial followers produce 700 base purchases before modifiers. Count those 1,000 followers only once when calculating the casual audience. Remaining audience = max(0, [genre audience from the selected demographic groups](Fans.md#audience-by-target-group) − existing series fans). Reserve the 130% crossover ceiling for [fan gains](Fans.md#market-saturation).

Let P be current manga popularity divided by 100 and Q be the released chapter’s overall quality divided by 100. The casual purchase rate starts at 2% for testing. Tune it independently of the fan acquisition rate.

**Option C — prototype**\*

Casual buyers = remaining audience × (0.70 × P + 0.30 × Q) × 0.02

\* **Alternatives for later testing.** Use one formula per test run. Keep the same audience, fan count and purchase rate when comparing results.

- **A — Popularity only.** Casual buyers = remaining audience × P × 0.02
- **B — Popularity multiplied by quality.** Casual buyers = remaining audience × P × Q × 0.02

Add fan purchases and casual purchases to get base copies sold. Casual purchases do not automatically create fans. For a genre audience of 1,000,000 with 100,000 existing series fans, popularity 60 and chapter quality 80, the remaining audience is 900,000.

| Formula | Fan purchases | Casual buyers | Base copies |
| --- | ---: | ---: | ---: |
| C (prototype) | 70,000 | 11,880 | 81,880 |
| A | 70,000 | 10,800 | 80,800 |
| B | 70,000 | 8,640 | 78,640 |

### Sales modifiers and pricing

**Option C — grouped modifiers (prototype)**\*

**Copies sold = round(base copies × (1 + combined bonus) × economy × difficulty × Legend multiplier)**

1. Calculate purchases by existing series fans.
2. Calculate casual purchases using popularity and chapter quality.
3. Add both counts. Keep fractional copies until step 8.
4. Add [company specialty](Fans.md#publisher-fans), running campaigns and active award bonuses. Apply once to base copies. For running campaigns, apply [demographic targeting](Marketing.md#demographic-targeting) to each group and sum unrounded results. Launch hype already contributes through popularity.
5. Multiply by the applicable economic sales factor. A 10% recession uses 0.90. Follow [Events](Events.md) for the selected economy. Audience-only events do not directly change sales.
6. Apply the [difficulty multiplier](Game%20Modes%20and%20Tutorial.md#difficulty) once.
7. Apply the Legend multiplier. Use 1 for a standard mangaka. For a Legend use 5 at chapter quality 70 or higher and 0.5 below 70. Apply the [Legend fan penalty](Fans.md#legend-fan-penalty) separately.
8. Round once to whole copies sold.
9. Multiply rounded copies by the era price and record revenue in the weekly ledger.

\* **Balance tests.** Keep A and B as alternatives to steps 4 and 5. Use the same base purchases, difficulty, Legend rule and final rounding in all three tests. These options are independent of the casual buyer formulas above.

| Sales stacking rule | Equation for the same release | Copies sold |
| --- | --- | ---: |
| C — grouped | 100,000 × (1 + 0.15 + 0.20 + 0.10) × 0.90 | 130,500 |
| A — additive | 100,000 × (1 + 0.15 + 0.20 + 0.10 − 0.10) | 135,000 |
| B — multiplicative | 100,000 × 1.15 × 1.20 × 1.10 × 0.90 | 136,620 |

The example uses the primary genre, a 20% effective campaign boost, a 10% award bonus and a 10% recession. Difficulty is Normal and the mangaka is a standard mangaka. Under C, sales reach 145,000 before the recession and fall by 14,500 copies. At the 1980 price, the release earns $195,750.

| Year from | Price per copy |
| --- | --- |
| 1980 | $1.50 |
| 1990 | $1.75 |
| 2000 | $2.00 |
| 2010 | $2.25 |
| 2020 | $2.50 |

## Where the figures go

Calculate market share over the last 12 weeks as publisher copies divided by all publishers’ copies. Show it in the [monthly report](Calendar%20and%20Reporting.md#reports). [Prestige](Prestige%20and%20Progression.md#prestige-points) uses revenue and trends use copies.

## Top 50 rankings

**Calendar year (prototype).** Reset each January and retain the previous year’s figures. Compare copies sold over the same elapsed period, such as weeks 1–24 at the end of June. Keep the 12-week market share chart separate.

**Sorting.** Apply the selected metric to all titles with at least one release this year. Show the highest 50 in the [menu](Publishers.md#top-50-and-recruitment) and the full sales comparison in each profile.

| Sort | Calculation |
| --- | --- |
| Total copies sold (default) | Sum copies sold this calendar year to date. |
| Average sales per chapter | Divide year-to-date copies by chapters released this year. |
| Total revenue | Sum release revenue earned this year. |
| Average chapter quality | Average the saved scores of chapters released this year. |
| Total fans | Use lifetime fans generated for the title, including for archived series. Label this column Lifetime fans. |
| Year-over-year growth | Divide the change in copies sold by the previous comparable total and multiply by 100. Show N/A for missing or zero previous totals and place these entries after measured growth rates. |

\* **Alternative period selector.** If January resets hinder scouting, try [rolling 12 months](Ideas%20for%20Development.md#top-50-period-selector) by default, alongside current year, previous year and all-time sales. Keep all six sorts.

## Related documents

[Fans](Fans.md), [Marketing](Marketing.md), [Publishers](Publishers.md), [Finances and Economy](Finances%20and%20Economy.md), [Trends](Trends.md)
