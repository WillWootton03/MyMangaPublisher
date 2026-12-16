# Trends

Trends expand genre audiences for [sales](Sales.md#base-purchases-per-release) and [fan acquisition](Fans.md#market-saturation). They also increase new fans in the trending genres.

## Current design

- **One year per trend.** The major genre adds 25% to its baseline audience and the minor genre adds 10%. No other genre loses readers. Only genres trend in the prototype.
- **Fan generation.** Both the major and minor genre give +10% to new fans for titles in that genre for the full trend year, including before discovery. Apply this [fan modifier](Fans.md#trend-and-readership-modifiers) once to every age and gender group, including crossover readers. It does not require a world event or directly multiply sales.
- **Annual ranking.** Sum that year’s copies sold across publishers by genre. Count the outgoing major genre at 75% and minor at 90% to offset their boosts. Rank the adjusted totals. Genres may repeat or switch positions.
- **Overrides.** Use the [world setting](#trend-selection-by-world-setting) for the opening year and historical decade resets.
- **Ties.** Compare adjusted copies sold without rounding. Break ties by higher annual fan growth, then higher average chapter quality, then more chapters published during the year. If still tied, draw randomly once and retain the result for the annual report. Use this order for both positions.
- **Trend visibility.** Both trends affect the market from the start of each year, including the first. Keep their identities hidden until the player completes [Research Market Trends](Research.md#annual-market-trend-research) for that year. Year-end news may announce that new research is available without naming the next pair. Show the current major and minor genres on the market marker only after completion. Preserve ordinary fan and sales statistics throughout.
- **Mangaka.** In a trending genre, [Trend Chaser](Mangaka.md#traits) increases inspiration growth. Its opposite reduces it.

## Starting market shares

1. At game creation, take each of the eight age and gender groups in the reader market separately. Read its six weights across the [Fans table](Fans.md#audience-distribution-by-genre).
2. Divide each weight by its row total. Multiply by the number of readers in that group. Round down to whole readers and distribute leftover readers in descending order of fractional remainder. Break equal remainders in table order.
3. Keep each genre’s eight age and gender counts for [release audience selection](Fans.md#audience-by-target-group). Sum across genders only for age-group reports and across all groups for genre totals. Before trends, each group and the full market must retain their original totals.
4. Apply the starting major and minor boosts to the selected genres after allocation. Keep the baseline separate so expiring bonuses do not compound. The boosts add readers without reducing other genres.

For example, the male teen weights total 87. With 8,700 male teens, the baseline is 500 Kodomo, 5,500 Shonen, 800 Shojo, 1,200 Seinen, 300 Josei and 400 Gekiga readers. A major Shonen trend raises that group’s Shonen audience to 6,875 for the year.

The calculation affects the market only. Follow [Fans](Fans.md#starting-fans-and-classification) for the publisher’s 830 starting fans.

## Trend selection by world setting

Use the [world setting](Game%20Modes%20and%20Tutorial.md) independently of the economy setting. Apply exactly one major trend and one different minor trend per year.

- **Dynamic.** Randomly choose two distinct genres for the first year only. After that, use the simulated annual ranking every year, including decade boundaries. For example, the 1989 results determine the 1990 trends.
- **Historical.** Use the table for the opening year and each decade boundary. In those years the preset replaces the simulated selection for that year only. The 1990 preset overrides the 1989 ranking, then the 1990 sales determine the 1991 trends. The research report reveals the pair that actually applies.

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
