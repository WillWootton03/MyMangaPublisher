# Trends

Dec 15, 2026 · @Someone

Trends are the market's taste: they decide how much of each age group's readers like each genre, which sets every genre's audience. My Manga Publisher is a real-time manga publishing tycoon in Unity, starting in rural Japan in 1980. [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU).

## Current design

All numbers in this doc are placeholders until playtesting.

- **Genre audience.** Each genre's share of an age group's readers is its audience, which Fans uses to cap how many fans a manga can gain. Every genre starts with an equal share, and trends add to it.
- **Genres only.** Trends apply to genres for now. Topics and age groups might get trends later.
- **Major trend.** The top genre at year end gets +25% audience for one year.
- **Minor trend.** The second genre gets +10% audience for one year.
- **New readers.** The boost adds new readers to the genre; no other genre loses any. Taking readers from other genres might come later.
- **Starting trends.** In a Real-life based world, the trends at the start year follow that era's real trends, and each new decade resets them to that decade's real trends. Other years use the year-end pick. In a Dynamic world, the first year's trends are random, then the year-end pick runs every year.
- **Year-end pick.** At the end of each year, genres are ranked by that year's sales across every publisher. Last year's major trend's sales count at 75% and last year's minor trend's at 90%, since their boost inflated them. A trend repeats only if it clearly outsold the rest, and an old major trend can drop to minor.
- **Market events.** A market event, such as a new magazine trend, can shift trends (see Events).
- **Seeing trends.** A year-end news report announces the new trends. A trend marker in the UI always shows the current trends; clicking it opens this year's fans and sales by genre so far.
- **Staff that read trends.** Editors' Market Sense skill spots trends and times releases, and the Trendsetter trait boosts it when a trend shifts (see Editors). The mangaka Trend Chaser trait gains inspiration faster in the trending genre, and its opposite slower (see Mangaka).

## Year-end pick examples

The top 4 genres at the end of a year, with sales across every publisher.

**Example 1: last year's trends hold.**

| Genre | Last year | Sales this year | Counts as | Counted sales | Next year |
| --- | --- | --- | --- | --- | --- |
| Shonen | Major | 120,000 | 75% | 90,000 | Major |
| Romance | Minor | 90,000 | 90% | 81,000 | Minor |
| Sports | None | 78,000 | 100% | 78,000 | None |
| Horror | None | 70,000 | 100% | 70,000 | None |

**Example 2: a new major trend.**

| Genre | Last year | Sales this year | Counts as | Counted sales | Next year |
| --- | --- | --- | --- | --- | --- |
| Sports | None | 78,000 | 100% | 78,000 | Major |
| Shonen | Major | 100,000 | 75% | 75,000 | Minor |
| Romance | Minor | 80,000 | 90% | 72,000 | None |
| Horror | None | 70,000 | 100% | 70,000 | None |

In example 2, Shonen sold the most but needed over 104,000 to stay major.

## Connects to

[Fans](https://claude.ai/artifact/9z7fQx4H3ejPsUKn13kWUF) (genre audience), [Manga](https://claude.ai/artifact/9SbF9R4u3h3RPpytgYtBbK) (genre sales feed the major trend), [Publishers](https://claude.ai/artifact/FzBf2hWPuRPSDxnChAwJB7) (every publisher's sales count), [Events](https://claude.ai/artifact/KFiqAd7TRyMqojqd4ega5N) (market events), [Editors](https://claude.ai/artifact/3ktgYu3mHnVNQZiraxmTp8) (Market Sense, Trendsetter), [Mangaka](https://claude.ai/artifact/Sf2YWEiFSFLBFMjUjYELJh) (Trend Chaser), [Marketing](https://claude.ai/artifact/BretLYe8ujokTCEn1bscS9) (campaigns target a genre).

## Questions to explore

None open. All numbers get tuned in playtesting.
