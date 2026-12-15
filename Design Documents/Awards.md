# My Manga Publisher: Awards

Dec 14, 2026 · @Someone

Once a year, 11 fixed awards name the best work across all publishers, and each win adds prestige. All numbers are placeholders until playtesting. [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU).

## Ceremony

- Last week of December. The game auto-pauses; a skippable screen (about 1 minute) shows the nominees, then the winner, for each award, with a big fanfare.
- Every publisher competes: the player and all AI publishers at every prestige level.
- Runs before the year-end prestige ladder, so award points count toward that year's promotion or relegation ([Prestige doc](https://claude.ai/artifact/V8iBZhdQAy4ysBvWRVDoQW)).

## Awards

| Award | Prestige | Scored on (weights) |
| --- | --- | --- |
| Publisher of the Year | +50 | Sales 40%, fans gained 30%, average quality of manga released that year 30% |
| Mangaka of the Year | +30 | Same as Publisher of the Year, from that mangaka's work |
| Manga of the Year | +30 | Quality 40%, sales 35%, fans gained 25% |
| Best New Series | +20 | As Manga of the Year, series that started this year only |
| Best Series: Kids, Teen boys, Teen girls, Adults | +10 each | As Manga of the Year, manga for that age group only |
| Best Art | +15 | The manga's art score for the year |
| Best Characters | +15 | The manga's character score for the year |
| Best Arc | +15 | Highest arc score among arcs finished this year |

## Picking winners

- Each measure is scaled 0-100 against the year's best in that award, then weighted as in the table.
- The top 5 are nominees; the winner is the highest score after a ±10% random roll.
- A manga needs at least 6 chapters out that year. One manga or mangaka can win several awards in a year.
- **Art and character scores:** per chapter, the Art (or Characters) points it made ÷ the points a 100-quality chapter of that genre and cycle would need; averaged over the year's chapters, so art-light genres can still win.
- **AI publisher manga** (arc scores only): arc score x (mangaka's Art or Characters skill ÷ average of their 6 skills), capped at 100.

## Rewards besides prestige

- Winning manga: +5 popularity and +10% new fans for 4 weeks.
- Winning mangaka: +10 motivation and +10 relation with their publisher; may ask for a raise sooner ([Mangaka doc](https://claude.ai/artifact/Sf2YWEiFSFLBFMjUjYELJh) has raise rules).
- Publisher of the Year: +5% publisher fans.

## Computing cost

Scores are computed once at year end from the year's chapters. Ballpark for 120 manga (70% weekly, 20% bi-weekly, 10% monthly) is 5,136 chapters a year (84 x 52 + 24 x 26 + 12 x 12), about 99 a week. Estimated at a few ms in Unity C#, from counting operations, not measured.

**Backup (Will's idea), if year end is slow in testing:** keep running yearly totals per manga, updated at each chapter release (about 10 additions each). Year end then only scales, weights, sorts, and resets.

## Connects to

Manga, Mangaka, Fans, Prestige, Publishers. Later ideas (Best Anime Adaptation, award campaigns, scandals) live in [Ideas for development](https://claude.ai/artifact/XUKHyujBaGcCWsiwfVDJQo).

## Open questions

None.
