# Trends

Trends expand genre audiences for [sales](Sales.md#base-purchases-per-release) and [fan acquisition](Fans.md#market-saturation). They also increase new fans in the trending genres.

[Selection](Diagrams/Trends.md#trend-selection) · [Market allocation](Diagrams/Trends.md#market-allocation) · [Discovery and history](Diagrams/Trends.md#discovery-and-history)

## Current design

- **One year per trend.** The major genre adds 25% to its baseline audience and the minor genre adds 10%. No other genre loses readers. Only genres trend in the prototype.
- **Fan generation.** Both trends grant [10% extra new fans](Fans.md#trend-and-readership-modifiers) once per release across every demographic, including crossover readers. The bonus applies before discovery and independently of world events. It has no direct sales multiplier.
- **Annual ranking.** Read [Sales’ six unadjusted genre totals](Sales.md#sales-history) for the closing calendar year. Count the outgoing major at 75%, the outgoing minor at 90% and all others at 100%. Use decimal arithmetic without rounding. Genres may repeat or switch positions.
- **Overrides.** Use the [world setting](#trend-selection-by-world-setting) for the opening year and historical decade resets.
- **Ties (21A · A).** For equal adjusted copies, compare [new series fans gained during the year](#annual-selection-and-tiebreakers), then average chapter quality, then chapter count. Higher wins at each step. Resolve remaining ties once with a saved random order. Use the same order for both positions.
- **Trend visibility.** Both trends affect the market from the start of each year, including the first. Keep their identities hidden until the player completes [Research Market Trends](Research.md#annual-market-trend-research) for that year. Year-end news may announce that new research is available without naming the next pair. Show the current major and minor genres on the market marker only after completion. Preserve ordinary fan and sales statistics throughout.
- **Mangaka.** In a trending genre, [Trend Chaser](Mangaka.md#traits) increases inspiration growth. Its opposite reduces it.

## Annual selection and tiebreakers

After December week 4 and the monthly close, [YearEndProcessor.CloseYear](Calendar%20and%20Simulation.md#period-processors) prepares the next playable year before clearing annual figures. Include the last week’s releases. End the campaign in December 2029 without selecting a 2030 pair or issuing another research reminder.

For a ranked selection, read the [effective settings](Settings.md#trends-and-events). Use one pass over [Manga’s annual title records](Manga.md#sales-comparisons) to collect the tiebreakers in six temporary genre rows. Include every player and rival title with at least one release that year, including one-shots and titles that have since closed. No chapter history scan is needed.

| Priority | Comparison | Calculation |
| --- | --- | --- |
| 1 | Adjusted copies | Read the year’s raw genre copies from Sales. Multiply by the outgoing genre’s factor using `decimal`. Leave the ledger unchanged. |
| 2 | New series fans | Sum `SeriesFansGainedThisYear` by genre. Count actual gains once. Later losses, closure and publisher or mangaka conversions do not change this total. |
| 3 | Average chapter quality | Divide the genre’s summed `QualitySumThisYear` by its summed `ChaptersThisYear`. Keep full precision. A genre with no releases has no quality score. |
| 4 | Chapter count | Compare total chapters published during the closing year. |
| 5 | Random order | Resolve any remaining tied group once. Save the resulting order with the annual results so reports and reloads reuse it. |

**Fan example.** At equal adjusted sales, Shonen with 300,000 new series fans ranks above Seinen with 250,000, even if Seinen had greater net publisher growth. [Prestige](Prestige%20and%20Progression.md#annual-fan-points) keeps its separate net change calculation.

**Quality example.** A title averaging 80 over 48 chapters contributes 3,840 points. One averaging 60 over 12 contributes 720. If these are the genre’s only releases, its quality is (3,840 + 720) ÷ 60 = **76**. For testing, rank a genre with a published score ahead of one with no score. If neither has releases, skip the division and continue through the remaining tiebreakers.

## Starting market shares

1. Trends calculates the genre split and trend adjustments. [Fans](Fans.md#reader-market) stores the baseline and current reader counts. At game creation and whenever the decade population changes, take each of the eight age and gender groups separately. Read its six weights across the [Fans table](Fans.md#audience-distribution-by-genre).
2. Divide each weight by its row total. Multiply by the number of readers in that group. Round down to whole readers and distribute leftover readers in descending order of fractional remainder. Break equal remainders in table order.
3. Keep each genre’s eight age and gender counts for [release audience selection](Fans.md#audience-by-target-group). Sum across genders only for age-group reports and across all groups for genre totals. Before trends, each group and the full market must retain their original totals.
4. At game creation and each decade population change, finish the new baseline before applying the selected pair. In other years reuse the existing baseline. Each year rebuild all 48 current counts from baseline, then apply the major and minor increases once. Prior boosts expire even if the same genre wins again. Other genres keep their baseline readers.

For example, the male teen weights total 87. With 8,700 male teens, the baseline is 500 Kodomo, 5,500 Shonen, 800 Shojo, 1,200 Seinen, 300 Josei and 400 Gekiga readers. A major Shonen trend raises that group’s Shonen audience to 6,875 for the year.

This calculation allocates the [reader market](Fans.md#reader-market). Publisher fans are separate. The [player starts at zero](Fans.md#starting-fans-and-classification) by default.

## Trend selection by world setting

Choose one major genre and one different minor genre each year. The [world setting](Game%20Modes%20and%20Tutorial.md) controls selection independently of the economy.

- **Dynamic.** Randomly choose two distinct genres for the first year only. After that, use the simulated annual ranking every year, including decade boundaries. For example, the 1989 results determine the 1990 trends.
- **Historical.** Use the preset in 1980 and at each decade boundary. For example, the 1990 preset overrides the 1989 ranking. Sales in 1990 then determine the 1991 trends. Research reveals the active pair.

### Discovery and saved history

Save the active year, its two distinct genres, the selection source and current-year discovery by publisher. Completing [Research Market Trends](Research.md#annual-market-trend-research) reveals the saved pair for that publisher. It never redraws the pair or reapplies bonuses. Reloading restores discovery and unfinished research separately.

Archive each closing year once using only its year, major genre, minor genre and source (random, ranked or historical preset). Discard old discovery data when the year closes. Start each playable year hidden. Historical evidence stays in the design table below. The runtime preset needs only the year and two genres.

### Historical presets for playtesting

These are design estimates based on readership indicators near each reset. Magazine circulation and individual series sales cover different markets. Neither provides a complete national ranking across all six game genres.

| Year | Major audience (+25%) | Minor audience (+10%) | Basis for the choice |
| --- | --- | --- | --- |
| 1980 | Shonen | Shojo | [Weekly Shonen Jump](https://www.jstage.jst.go.jp/article/mscom/75/0/75_KJ00005704572/_pdf/-char/ja) reached about 3 million copies in 1980. [Ribon circulation](https://kurashidata.com/1079) reached 1.5 million in 1982. |
| 1990 | Shonen | Shojo | [Jump circulation](https://kurashidata.com/1079) passed 6 million in 1991. [Ribon editors](https://mediag.bunka.go.jp/article/syojomanga_furoku/) recall the magazine’s 1990s peak of 2.55 million. |
| 2000 | Shonen | Kodomo | [Jump circulation](https://kurashidata.com/1079) remained around 3 million in the early 2000s. [CoroCoro’s editor](https://corocoro-news.jp/news/83886/) recalls reaching 2 million before his 1999 tenure. |
| 2010 | Shonen | Kodomo | [2010 magazine figures](https://www.digital-dokusho.jp/bestseller/2010-magazinecirculation/) put Jump near 2.88 million and CoroCoro near 951,000. |
| 2020 | Shonen | Seinen | [Annual series sales](https://nendai-ryuukou.com/2020/comic.html) put Demon Slayer and Kingdom first and second. |

## Year-end pick examples

These examples rank four genres by copies sold across all publishers. The previous trend labels refer to the bonuses active during the measured year.

### Example 1 — Both trends hold

| Genre | Last year | Sales this year | Counts as | Counted sales | Next year |
| --- | --- | --- | --- | --- | --- |
| Shonen | Major | 120,000 | 75% | 90,000 | Major |
| Shojo | Minor | 90,000 | 90% | 81,000 | Minor |
| Seinen | None | 78,000 | 100% | 78,000 | None |
| Josei | None | 70,000 | 100% | 70,000 | None |

### Example 2 — A new major trend

| Genre | Last year | Sales this year | Counts as | Counted sales | Next year |
| --- | --- | --- | --- | --- | --- |
| Seinen | None | 78,000 | 100% | 78,000 | Major |
| Shonen | Major | 100,000 | 75% | 75,000 | Minor |
| Shojo | Minor | 80,000 | 90% | 72,000 | None |
| Josei | None | 70,000 | 100% | 70,000 | None |

In example 2, Shonen would tie Seinen at 104,000 copies and win outright above that threshold.

## Related documents

[Fans](Fans.md), [Sales](Sales.md), [Events](Events.md)
