# Awards

Each December, all publishers compete for 13 awards. Each win earns prestige.

## Ceremony

Pause in the last week of December for a skippable one-minute ceremony. Show nominees and announce each winner with a fanfare. Apply prestige points before the [annual ranking](Prestige%20and%20Progression.md#prestige-ladder).

## Awards

| Award | Prestige | Scoring |
| --- | ---: | --- |
| Publisher of the Year | +50 | All chapters published by the company |
| Mangaka of the Year | +30 | All chapters by the creator |
| Manga of the Year | +30 | All chapters of the series |
| Best New Series | +20 | Series that debuted this year |
| Best in genre (six awards) | +10 each | Rank Kodomo, Shonen, Shojo, Seinen, Josei and Gekiga separately |
| Best Art | +15 | Average Art score |
| Best Characters | +15 | Average Characters score |
| Best Arc | +15 | Highest score among arcs completed this year |

| Annual weights | Sales | Fans gained | Average quality |
| --- | ---: | ---: | ---: |
| Publisher, Mangaka and Manga of the Year | 50% | 35% | 15% |
| Best New Series and each genre award | 35% | 25% | 40% |

### Annual fan gains

**Option A — prototype.** For awards that score fan gains, use each nominee’s own new fans during the award year. Count new series fans for a manga, new [mangaka fans](Fans.md#mangaka-fans) for a mangaka and new publisher fans for a publisher. Count each gain once. Keep the existing award weights and normalization.

**Option B — balance alternative.** If testing favors scoring the combined reach of a nominee’s work, replace the mangaka and publisher figures with the sum of new series fans earned on their releases that year. Use that sum alone. Individual manga scoring stays the same.

For example, two series by the same mangaka at one publisher gain 100,000 and 50,000 fans. The mangaka gains 30,000 followers and the publisher gains 15,000.

| Nominee | A · Own gains | B · Combined series gains |
| --- | ---: | ---: |
| First manga | 100,000 | 100,000 |
| Second manga | 50,000 | 50,000 |
| Mangaka | 30,000 | 150,000 |
| Publisher | 15,000 | 150,000 |

## Eligibility and nominations

- A series competes only in its [editorial genre](Manga.md#series-data), regardless of its readers’ demographics.
- A series needs at least six chapters published during the award year to compete for a manga award. A series or creator can win multiple awards.
- A creator or publisher qualifies with one chapter in the award year. Include one-shots and short runs. Total sales and fan gains for the year and average the year’s chapter scores.
- Nominate the top five eligible entries by weighted score, or all entries if fewer qualify. A sole nominee wins automatically.
- If no one qualifies, skip that award, grant no rewards and show a brief notice such as “No series qualified for Best New Series this year.”

## Scoring and selection

1. For each measure, find the highest value among eligible entries for that award. When the highest value is positive, each entry earns 100 × its value ÷ the highest value. A zero earns zero points.
2. If every entry has zero for a measure, omit it for everyone before dividing. Redistribute its weight proportionally across the remaining measures. For example, if no publisher gains fans, the sales and quality weights become 50/65 and 15/65. If every measure is zero, all scores are zero.
3. For awards with multiple nominees, apply the ±10% random adjustment to each nominee’s weighted score. The highest adjusted score wins.

### Example for Mangaka of the Year

A creator publishes one perfect one-shot and reaches 10% of the leading sales and 10% of the leading fan gains. With the highest quality score, the creator earns 5 + 3.5 + 15 = **23.5 points**. A creator who leads both sales and fan gains with average quality 70 earns 50 + 35 + 10.5 = **95.5 points** before the random adjustment.

### Specialist scores

For player and rival titles, add each chapter’s [Art and Characters scores](Chapter%20Quality.md#art-and-characters-scores) to separate annual sums. Increment the shared chapter count once. Retain these three values through saves and title closure. At the ceremony, divide each sum by the count for eligible titles, score the awards and reset. Only overall quality needs permanent chapter history.

## Rewards besides prestige

### Popularity at the ceremony

For each ongoing series, count its own wins plus Mangaka of the Year if its current creator wins. Exclude Publisher of the Year. Closed titles retain their awards without a popularity boost or transfer.

Add 15 popularity for the first qualifying win and 7.5 per additional win that December. Bypass the chapter cap and [slowdown](Manga.md#diminishing-popularity-gains). Keep fractions below 99.95 and round 99.95 or higher to 100.

| Wins at one ceremony | Popularity added before the cap |
| --- | ---: |
| 1 | 15 |
| 2 | 22.5 |
| 3 | 30 |
| 4 | 37.5 |

A title at 60 wins Manga of the Year and its creator wins Mangaka of the Year. Its popularity rises to 82.5 and stays there when the temporary bonuses expire, unless another event or release changes it.

### Recruitment eligibility

A December award for a mangaka or their work qualifies the creator for [AI recruitment](Contracts.md#rival-bid-chances) from January through June of the following year (six months, 24 game weeks). Multiple wins share one cutoff. Nominations and Publisher of the Year do not qualify. Starting July week 1, rivals need another qualifying reason to bid. This window is separate from the sales and fan bonuses below.

### Series awards

For **four elapsed weeks** after the ceremony, count series awards separately for each manga and publisher. The first win adds **10%** and each additional win adds **5 percentage points**. Apply the combined bonus once. Every win shares the same expiry date regardless of release schedule.

| Qualifying wins | 0 | 1 | 2 | 3 | 4 | 5 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Bonus | 0% | +10% | +15% | +20% | +25% | +30% |

| Recipient | Wins counted | Effect |
| --- | --- | --- |
| Winning manga | Its own series awards | Boost copies sold and new series fans on each release. Unused bonuses expire if the series ends. |
| Publisher | Series awards across its catalogue | Boost new publisher fans across all audiences for the full window, including when a winning title has ended. |

For example, one publisher has two manga with two wins and one win respectively. The manga receive +15% and +10% each. The publisher has three wins, so 10,000 new publisher fans become 12,000. The separate rewards below stay unchanged.

### Creator and publisher awards

- The winning creator gains 10 motivation and [10 mangaka–publisher relation points](Relationships.md#mangakapublisher-relation) once and may request a raise sooner.
- Publisher of the Year increases the winner’s publisher fans by 5%.

## Computing cost

For 120 active manga, 84 weekly, 24 every two weeks and 12 monthly, the [annual load](Calendar%20and%20Reporting.md#release-schedules) is 84 × 48 + 24 × 24 + 12 × 12 = 4,752 chapters, or 99 a week. Profile year-end scoring in Unity. If needed, accumulate other totals at release (about ten additions per chapter) and leave normalization, weighting, sorting and reset for December.

## Related documents

[Chapter Quality](Chapter%20Quality.md), [Prestige and Progression](Prestige%20and%20Progression.md), [Ideas for Development](Ideas%20for%20Development.md)
