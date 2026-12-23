# Sales

[Release calculation](Diagrams/Sales.md#release-calculation) · [Sales history](Diagrams/Sales.md#sales-history) · [Market share](Diagrams/Sales.md#market-share) · [Rankings](Diagrams/Sales.md#rankings)

## Release timing

For player and rival publishers, **sales** count purchases (whole copies sold). **Monetary sales** are revenue from those purchases. **Fan sales** are new series fans gained from buyer conversion. At publication, settle sales once, post revenue and apply that release’s [fan changes](Fans.md#launches-gains-and-losses) once. This applies to weekly, every-two-week and monthly series, including final chapters, and to one-shots. A delay reduces sales for the late chapter and moves both results to the actual release week. Production weeks without a release generate no sales or fans from that chapter.

For example, a magazine chapter with 10,000 settled purchases in week 4 earns $5,000 that week. If 4,000 buyers already follow the series, only 6,000 can join. At quality 80 with no other bonuses, 6,000 × 2% × 1.15 gives 138 new series fans. The player enters the next week with both results recorded. Later weeks earn nothing from the same release. A December week 4 chapter counts toward the year that just ended.

## Late chapters

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Timing penalty.** At publication, compare the actual absolute week with the chapter’s [original due week](Manga.md#from-pitch-to-ending). Count each started interval late, including a partial interval. The signed schedule sets the interval at 1 week for weekly, 2 for biweekly and 4 for monthly. A one-shot uses its four-week cycle. Month and year boundaries do not reset the count.

- `weeksLate = max(0, actualWeek − nextReleaseWeek)`
- `intervalsLate = ceil(weeksLate / intervalWeeks)` using fractional division
- `salesFactor = 1 − min(0.80, 0.10 × intervalsLate)`

Apply this factor once to the combined purchases after the schedule multiplier and before rounding. Each missed interval costs 10 percentage points of the original sales, up to 80%. The release always retains at least 20% of its otherwise expected purchases before rounding. Never reduce the price per copy or charge the penalty again on revenue or fan conversion.

| Weeks late | Weekly loss | Biweekly loss | Monthly loss |
| ---: | ---: | ---: | ---: |
| 0 | 0% | 0% | 0% |
| 1 | 10% | 10% | 10% |
| 2 | 20% | 10% | 10% |
| 3 | 30% | 20% | 10% |
| 4 | 40% | 20% | 10% |
| 5 | 50% | 30% | 20% |
| 8 | 80% | 40% | 20% |
| 16 | 80% | 80% | 40% |
| 32 or more | 80% | 80% | 80% |

**Reset after publication.** A weekly chapter due July week 1 that arrives in week 2 loses 10%. In week 4 it loses 30%. With 1,000 expected outside buyers, 700 sales remain. At quality 80 a self-published chapter earns $700 and 14 new series fans before other modifiers. The next chapter is due August week 1 without that penalty. Canceled chapters earn nothing.

## Copies and revenue

### Base purchases per release

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Audience and purchase rates.** Check low-Hype launches and mature titles in small and large markets. Compare with [Change Log 1 Sales and AI Publishing](Changelogs/Change%20Log%201%20Sales%20and%20AI%20Publishing.md). The same rules apply to the player and rivals, from the first chapter through the last, including one-shots. No automatic publisher draw.

Resolve each age and gender group separately. Use the [genre-specific reader count](Fans.md#audience-by-target-group) for that group after trends. Use chapter quality `Q` and the title’s updated [popularity](Manga.md#popularity) `H`, called **Hype** in the calculator. Both are scores from 0 to 100. There is no second Hype stat. Topic fit already affects quality.

| Opening counts within one group | Meaning |
| --- | --- |
| N | Readers allocated to the manga’s genre |
| S | Readers following this series |
| P | Readers following this publisher in the matching genre, summed across topics once |
| B | Readers following both, regardless of which they followed first |

Read [overlap](Fans.md#tracking-publisher-fans-by-title) before any changes. For the purchase calculation only, limit S and P to N and B to the feasible interval `max(0, S + P − N) … min(S, P)`. A smaller market never deletes saved fans. Let `U = P − B` and `O = N − S − U`. This partitions the audience into three distinct groups. Never count attribution as additional people.

| Buyer group | Eligible readers | Base demand before modifiers |
| --- | ---: | --- |
| Series followers, including B | S | 100% × S |
| Publisher followers outside the series | U | U × (0.70 × Q + 0.30 × H) ÷ 100 |
| Outside both followings | O | min(O, 0.05 × (N − S)) × (0.70 × H + 0.30 × Q) ÷ 100 |

Use the latter two sources for the genre’s [target groups](Fans.md#audience-by-target-group). Count existing crossover series followers once in their own group. Never apply the genre weights twice. Five percent is the audience reached before the buy rate. The limit of O stops an almost saturated group from supplying duplicate buyers. The three groups combined cannot exceed N.

### Release example

The male-teen Shonen group in an even 10 million market contains 1,250,000 × 55/87 ≈ 790,230 genre readers. Use 1,000 series fans, 2,500 publisher fans and 100 following both. At quality 65 and Hype 20, 2,400 publisher-only readers buy at 51.5%. Outside reach is 39,461.5 readers at 33.5%. Keep fractions until settlement. Assume on time, Normal, no other modifiers and room for all buyers.

| Schedule | Series | Publisher only | Outside both before rounding | Whole copies | Magazine revenue | Self-published revenue |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Weekly | 1,000 | 1,236 | 13,219.6025 | 15,456 | $7,728 | $15,456 |
| Biweekly | 1,000 | 1,236 | 19,829.40375 | 22,065 | $11,032.50 | $22,065 |
| Monthly or one-shot | 1,000 | 1,236 | 39,658.8075 | 41,895 | $20,947.50 | $41,895 |

The weekly sale has 14,456 buyers eligible for [new series conversion](Fans.md#market-saturation). At 2% × 65/80 that gives 235 self-published gains or 270 magazine gains. Calculate any series loss separately.

### Previous purchase formulas for comparison

The [change log](Changelogs/Change%20Log%201%20Sales%20and%20AI%20Publishing.md) distinguishes the committed model, the interim draft and the current rules. For historical comparisons with the original 2% casual rate, test popularity alone, popularity × quality, or 70% popularity + 30% quality on normalized scores. None stacks with current reach.

### Release schedule multipliers

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Outside sales only.** Multiply only demand from readers who follow neither the publisher nor the series. An outside buyer who joins this series can buy as a follower on the next release. Test across four-week periods and near saturation. The signed schedule survives delays.

| Schedule | Outside purchase multiplier |
| --- | ---: |
| Weekly | ×1 |
| Every two weeks | ×1.5 |
| Monthly | ×3 |
| One-shot | ×3 |

Apply the multiplier before rounding, capped by the remaining distinct outside readers. With 1,000 series purchases, 200 publisher-only purchases and 1,000 outside purchases, weekly sales are 2,200, biweekly 2,700 and monthly or one-shot 4,200 when enough readers remain. The schedule never multiplies the first two groups, conversion rates or gains a second time. [Popularity](Manga.md#publication-frequency) follows its own schedule rule.

### Sales modifiers and pricing

**Option C — grouped modifiers.** For each group add the player’s secondary specialty bonus if applicable, [running campaign](Marketing.md#demographic-targeting) and title award bonuses. Multiply each source’s demand by `(1 + grouped bonus) × economy × difficulty × Legend`. Only outside demand also receives the schedule multiplier.

1. Read all eight groups and sum each group’s topic counts once. Calculate the [three demands](#base-purchases-per-release) without rounding. Launch promotions already affect Hype. The direct trend fan bonus, readership events and publisher award conversion bonus do not multiply sales.
2. Apply the [secondary specialty](Fans.md#publisher-fans) (+5% for the player), campaign and [title award](Awards.md#rewards-besides-prestige) rates once. Use the same campaign snapshot for sales and fan conversion. A 10% recession gives 0.90. Apply the applicable [difficulty](Game%20Modes%20and%20Tutorial.md#difficulty) once. Use 1 for standard mangaka, 5 for a Legend scoring 70 or higher and 0.5 for a Legend below 70. Keep the [Legend fan rule](Fans.md#legend-fan-penalty) separate.
3. Apply [schedule](#release-schedule-multipliers) only to outside sales. Bound each source to its own distinct audience (S, U or O). For a player main-genre release, multiply the on-time total by **1.10** once, capped at all eligible readers. Allocate only the additional copies in proportion to remaining eligible nonbuyers in each source. A full source contributes zero extra purchases. Apply the [late factor](#late-chapters) once after the cap so even a sold-out release pays its full delay penalty.
4. Round the total once, halves up. Preserve the buyer breakdown by differencing rounded running totals in stable demographic order and, within each group, series then publisher-only then outside. The source counts must sum to settled copies. Pass the latter two source counts by group to Fans. A zero group contributes zero.
5. Multiply whole copies by the release’s [format price](#publication-format). Send one result to the ledger, rankings and fan calculations. Only distinct buyers outside the series can convert. The debug view may inspect source subtotals. Do not keep a permanent per-chapter buyer ledger.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Balance tests.** Retain A and B as alternatives to the grouped stacking rule. For each comparison assume enough eligible readers and no delay. Keep the same difficulty, Legend, schedule, caps and final rounding.

| Sales stacking rule | Equation for the same release | Copies sold |
| --- | --- | ---: |
| C — grouped | 100,000 × (1 + 0.20 + 0.10) × 0.90 × 1.10 | 128,700 |
| A — additive | 100,000 × (1 + 0.20 + 0.10 − 0.10) × 1.10 | 132,000 |
| B — multiplicative | 100,000 × 1.20 × 1.10 × 0.90 × 1.10 | 130,680 |

**Targeting check.** In an isolated modifier test before source caps, a running campaign adds 20% to 700 base purchases from target groups and 10% to 300 from crossover groups. The subtotal is 840 + 330 = 1,170 copies before other factors.

The stacking comparison uses a weekly release, main specialty, +20% campaign, +10% award, 10% recession, Normal difficulty and a standard mangaka. Under C, 130,000 becomes 117,000 in the recession and 128,700 with the main specialty. That earns $64,350 in a magazine or $128,700 when self-published. A main-genre release with 1,000 purchases and room for 100 more sells 1,100 copies. With only 1,000 eligible readers it stays at 1,000. Fan conversion uses the actual buyers once.

### Publication format

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Revenue and audience growth.** Compare cash flow and acquisition for first issues and established series. Choose one available format for each release. Until changed, use the title’s selected format. Default to Magazine. Check access before publication and settle the chosen format only once. Changing format affects future chapters only.

| Format | Availability | Revenue per settled copy | Multiplier on new series fans |
| --- | --- | ---: | ---: |
| Magazine | From the start | $0.50 | ×1.15 |
| Self-published standalone chapter | [Business research](Research.md#research-nodes) at prestige 2 | $1.00 | ×1.00 |

The format changes revenue and acquisition, leaving demand unchanged. The magazine bonus applies once before fan rounding. No decade price multiplier, print inventory, printer fee or recurring income applies. Keep [printing and the +25% alternative](Ideas%20for%20Development.md#magazine-and-public-releases) for later tests. Rivals use the same format rules and their existing automatic research unlocks.

## Sales history

Settle a release once using its manga ID and chapter number. A temporary result carries these identifiers, the publisher ID, actual week, format, whole copies, temporary buyer counts by source and group, and revenue. Pass the same result to all consumers. Finances owns the money entry. Sales never pays it a second time. Save the committed release and pending work together so loading or opening a report cannot replay a sale.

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

The [monthly recap](Calendar%20and%20Simulation.md#reports) uses the closing four weeks for both market share and the five best-selling titles by copies. Sum actual revenue at each release price per title. Annual recaps combine the closed months by title before ranking, and show the top earner in place of the share chart. Keep the trailing 12 weeks for competition and achievements. Rank individual releases for [one-shot eligibility](Contracts.md#one-shot-catalog-and-serialization). [Prestige](Prestige%20and%20Progression.md#prestige-points) uses settled revenue. Trends use copies.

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
