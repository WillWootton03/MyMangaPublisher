# Sales

[Release calculation](Diagrams/Sales.md#release-calculation) · [Sales history](Diagrams/Sales.md#sales-history) · [Market share](Diagrams/Sales.md#market-share) · [Rankings](Diagrams/Sales.md#rankings)

## Release timing

For player and rival publishers, credit the full sales revenue once at publication, then apply that release’s [fan changes](Fans.md#launches-gains-and-losses) once. This applies to weekly, every-two-week and monthly series, including final chapters, and to one-shots. A delay moves both results to the actual release week. Production weeks without a release generate no sales or fans from that chapter.

For example, a monthly chapter published in week 4 earns $10,000 and attracts 2,000 new series fans. Credit both in full in week 4. The player enters the next week with those results already recorded. The same chapter contributes $0 and zero additional fans in later weeks. A December week 4 release counts toward the year that just ended.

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

### Release schedule multipliers

Use the signed schedule for player and rival titles. A delay changes the date only. These prototype values apply once per release.

| Schedule | Copies sold | [New series fans](Fans.md#market-saturation) |
| --- | ---: | ---: |
| Weekly | ×1 | ×1 |
| Every two weeks | ×1.5 | ×1.5 |
| Monthly | ×3 | ×3 |
| One-shot | ×3 | ×3 |

Multiply the combined fan and casual purchases before rounding. A one-shot uses ×3 once, even though its production cycle is monthly. [Popularity changes](Manga.md#publication-frequency) use their own schedule rule.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Balance issue to test.** At the 70% purchase rate, 100,000 existing fans account for 70,000 copies per weekly release, 105,000 per biweekly release and 210,000 per monthly release or one-shot, before casual purchases and other modifiers. The latter two rates exceed one copy per existing fan. In debug mode, track copies attributed to existing fans separately from casual purchases. Keep intermediate amounts out of the save. Leave this component uncapped for the prototype. Compare both per-release and four-week totals.

### Sales modifiers and pricing

**Option C — grouped modifiers (prototype)**\*

**Copies sold = round(sum of group subtotals × economy × difficulty × Legend multiplier × sales schedule multiplier)**

Each group subtotal is (fan purchases + casual purchases) × (1 + specialty + running campaign boost for that group + title award bonus). With a uniform bonus this equals base copies × (1 + combined bonus) before the remaining factors.

1. Read the eight [fan groups](Fans.md#audience-by-target-group) before new gains. Combine both topic counts within each group. Apply the purchase rate to existing fans in their own groups, including crossover fans.
2. Calculate casual purchases once from the remaining target audience above. Split that total across eligible groups in proportion to their trend-adjusted genre readership. A target audience of zero gives zero casual purchases. Subtract existing fans only in the original combined calculation. The 130% ceiling applies only to fan gains.
3. Combine fan and casual purchases within each group. Keep fractional copies until step 8.
4. Apply [company specialty](Fans.md#publisher-fans), the shared eight-group [running campaign result](Marketing.md#demographic-targeting) and the active [title award bonus](Awards.md#rewards-besides-prestige) once per group. Sum the eight unrounded subtotals. Launch hype already contributes through popularity. The publisher’s award fan bonus and the trend fan bonus do not multiply sales.
5. Multiply by the applicable economic sales factor. A 10% recession uses 0.90. Follow [Events](Events.md) for the selected economy. Audience-only events do not directly change sales.
6. Apply the [difficulty multiplier](Game%20Modes%20and%20Tutorial.md#difficulty) once.
7. Apply the Legend multiplier. Use 1 for a standard mangaka. For a Legend use 5 at chapter quality 70 or higher and 0.5 below 70. Apply the [Legend fan penalty](Fans.md#legend-fan-penalty) separately.
8. Apply the [sales schedule multiplier](#release-schedule-multipliers) once and round the total to whole copies.
9. Multiply rounded copies by the era price and record revenue in the weekly ledger.

\* **Balance tests.** Keep A and B as alternatives to steps 4 and 5. Use the same base purchases, difficulty, Legend rule, schedule and final rounding in all three tests. These options are independent of the casual buyer formulas above.

| Sales stacking rule | Equation for the same release | Copies sold |
| --- | --- | ---: |
| C — grouped | 100,000 × (1 + 0.15 + 0.20 + 0.10) × 0.90 | 130,500 |
| A — additive | 100,000 × (1 + 0.15 + 0.20 + 0.10 − 0.10) | 135,000 |
| B — multiplicative | 100,000 × 1.15 × 1.20 × 1.10 × 0.90 | 136,620 |

**Targeting check.** A running campaign adds 20% to 700 base purchases from target groups and 10% to 300 from crossover groups. The subtotal is 840 + 330 = 1,170 copies before other factors.

The stacking table uses a weekly release (×1), the primary genre, a 20% effective campaign boost, a 10% award bonus and a 10% recession. Difficulty is Normal and the mangaka is a standard mangaka. Under C, sales reach 145,000 before the recession and fall by 14,500 copies. At the 1980 price, the release earns $195,750.

| Year from | Price per copy |
| --- | --- |
| 1980 | $1.50 |
| 1990 | $1.75 |
| 2000 | $2.00 |
| 2010 | $2.25 |
| 2020 | $2.50 |

## Sales history

Settle a release once using its manga ID and chapter number. A temporary result carries these identifiers, the publisher ID, actual week, whole copies and revenue. Pass the same result to all consumers. Finances owns the money entry. Sales never pays it a second time. Save the committed release and pending work together so loading or opening a report cannot replay a sale.

| Owner and data | Stored values | When to clear |
| --- | --- | --- |
| Sales, current month | One compact row per release with manga ID, chapter number and copies. Include every schedule, player and rival. | After [one-shot qualification](Contracts.md#one-shot-catalog-and-serialization) and monthly best-sellers are committed, including any pending invitation. |
| Sales, publisher | Twelve weekly copy totals in a circular buffer and a separate calendar-year revenue total. | Replace only the expired week, including in weeks with no sales. Reset revenue after annual scoring. |
| [Manga](Manga.md#chapter-history), by title | Up to 48 weekly copy totals for each of this year and last year. Reuse its chapter counts, score sums, year revenue and lifetime fan gains. | Keep the closing year for comparisons after December scoring. Release older weekly data. Preserve existing chapter scores and lifetime fans. |
| Sales, current-year participants | IDs of titles with a release this year, including titles that subsequently close. | Rebuild from Manga on load. Clear after year-end readers finish. |
| Sales, genre | Calendar-year copies for each of the six genres. | After [Trends](Trends.md#annual-selection-and-tiebreakers) finishes any ranked selection. Clear only after all year-end readers finish. |
| Sales, decade | A copy total by manga ID for each title with a release in the decade. | After [Legend selection](Mangaka.md#legends) and the decade report have consumed the totals, including at campaign end. |

Use 64-bit whole counts for copies and decimal values for revenue and ranking calculations. Discard per-release purchase estimates and temporary annual ranking rows. A [complete chapter sales archive](Ideas%20for%20Development.md#sales-history-and-all-time-rankings) remains optional.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Performance</strong></span> **Sales history.** [Profile monthly settlement and ranking](Performance.md#sales-storage-and-ranking-comparison) at both ordinary and long-campaign sizes. Verify the ledger stays bounded and no routine week scans the chapter archive.

### Monthly one-shot sales cutoff

At month close, rank all individual releases from all publishers by copies sold, highest first. Include all four weeks, all schedules and one-shots. If there are no releases, skip the sales check.

For **N** releases, use position **ceil(N × 25%)**, counting from 1. Every release with at least as many copies as the release at that position qualifies, including **all ties**. Pass qualifying one-shots to [Contracts](Contracts.md#one-shot-catalog-and-serialization) once. The monthly best-seller report and all-time lists use their own ranking rules.

For example, 10 releases put the cutoff at position 3. If positions 3, 4 and 5 each sold 8,000 copies and position 6 sold fewer, the top five releases meet the sales threshold.

### All-time manga and chapter rankings

Keep two sets of nine top 100 lists for testing. Each set ranks copies sold overall and within each of the six genres, new series fans generated and quality. The manga set ranks lifetime copies, lifetime fan gains and mean published chapter score. The chapter set ranks copies, new series fans and score for that individual release. A manga may hold several chapter positions. Include closed titles and never reset these lists in January. The [calendar-year Top 50](#top-50-rankings) remains independent.

- Store the manga GUID and ranking value in each title row. Chapter rows also carry the published chapter number. Read the manga record by GUID for display. The row index plus one gives its rank. Break exact ties by GUID, then chapter number for this test.
- After crediting sales and fans, update four lists per set once, covering overall copies, that genre’s copies, fans and quality. Keep one 64-bit lifetime copies total per title and use the [title’s lifetime score sum and count](Manga.md#sales-comparisons) with its existing lifetime fan gains. A corrected title replaces its old position. A reload must never insert the same release twice.
- Each list holds up to 100 rows, best first. Compare unranked entries to the last row only when full, including the tie key. Binary search finds the insertion point. Move lower entries down and drop the old last row if needed. If a ranked title’s average falls below the previous cutoff, rebuild that quality list from title totals before the next read.
- Rebuild title lists from totals on load. **Preserve the chapter lists in saves** when individual release totals are discarded. Annual history cannot reconstruct them. Serialize only populated rows, retain stable IDs and restore without reapplying rewards. See [storage and lookup tests](Performance.md#sales-storage-and-ranking-comparison).

🟡 <span style="color:#FFEB3B;background-color:#161B22"><strong>Light · Performance</strong></span> **All-time rankings.** Keep all 18 top 100 lists for the prototype. [Profile release updates and quality rebuilds](Performance.md#chapter-lists-and-rank-three) in Unity with a long campaign. Check that loading restores the same chapter ranks without replaying releases.

## Where the figures go

At month close, use the last 12 consecutive game weeks, including the closing week and any weeks from the previous year. Count unplayed weeks as zero. For each publisher, divide its copies by the market’s total copies. Retain sales made by publishers that closed within the window until those weeks expire. Keep replacement publishers separate by ID.

If the market sold zero copies, return **0% for everyone**. The [Dominate achievement](Game%20Modes%20and%20Tutorial.md#achievements) gets no qualifying month. Apply the existing reset rule once on closing the month. Report views have no effect.

🟡 <span style="color:#FFEB3B;background-color:#161B22"><strong>Light · Balancing</strong></span> **Empty market.** Check how often zero-sales windows interrupt Dominate streaks, especially in small markets. Flag false leaders or an unexplained empty chart.

The [monthly report](Calendar%20and%20Simulation.md#reports) uses that share and ranks the player’s five best-selling titles by copies in the closing four-week month. Sum releases by title for this list only. Rank individual releases for [one-shot eligibility](Contracts.md#one-shot-catalog-and-serialization). [Prestige](Prestige%20and%20Progression.md#prestige-points) uses settled revenue. Trends use copies.

## Top 50 rankings

**Calendar year (prototype).** Reset each January and retain the previous year’s figures. Compare copies sold over the same elapsed period, such as weeks 1–24 at the end of June. Keep the 12-week market share chart separate.

The [Publishers menu](Publishers.md#top-50-and-recruitment) owns the selected sort. Build rows only on request from the current-year participants and Manga’s saved totals. The [rival bidding check](Contracts.md#rival-bid-chances) always uses the ten leading titles by year-to-date copies nationwide, regardless of the menu sort. Neither ranking reads chapter history.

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
