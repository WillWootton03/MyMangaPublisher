# Prestige and Progression

Annual performance determines a publisher’s prestige level from 1 to 5. Prestige opens access to better candidates, offices and research. Completed research grants permanent benefits.

## Prestige points

| Source | Points (placeholder) |
| --- | --- |
| Chapter quality above 70 | +1 per point above 70, per chapter |
| Chapter quality below 40 | -1 per point below 40, per chapter |
| Sales | +1 per $10,000 |
| Fans gained | +1 per 1,000 |
| Fans lost | -1 per 500 |
| Awards | [10–50 points per win](Awards.md#awards) |

Use each [saved chapter score](Manga.md#chapter-history) once for player and rival titles. Count fans across all genres and age groups. Reset points annually.

## Prestige ladder

The player begins at prestige 1. Update tiers only at year end. Test annual ranking first. Keep the step ladder available if turnover is excessive.

### Option A — Step ladder (fallback)

Points start at 0 and are ranked only against publishers at the same prestige. The top 10% at each prestige move up one and the bottom 10% of the prestige above move down one, at least one each way, but only if the one moving up outscored the one moving down.

### Option B — Annual ranking (prototype)

1. At the start of each year, reset every publisher's annual score to 100 × its current prestige tier. Award this amount once, including in the first year. Add the year's performance points to this starting score.
2. At year end, rank all publishers together by points, highest first. Break ties by higher annual sales, then greater annual fan growth, then higher average chapter quality for the year. Resolve any remaining tie by random draw once for that ranking.
3. Assign ranked publishers to target bands 5 through 1 in proportions of 10%, 15%, 30%, 25% and 20%. Use the [allocation rule](#allocating-target-positions) below. A configurable split remains a [future option](Ideas%20for%20Development.md#alternative-prestige-system).
4. Move each publisher toward its assigned band by at most two tiers in either direction.

#### Annual starting points

| Current prestige | Prototype (100 × tier) | Alternative (10 × tier, reference only) |
| ---: | ---: | ---: |
| 1 | 100 | 10 |
| 2 | 200 | 20 |
| 3 | 300 | 30 |
| 4 | 400 | 40 |
| 5 | 500 | 50 |

The 400-point gap between tiers 1 and 5 equals the quality points from 40 chapters scoring 80. During testing, track how often publishers reach the movement cap and how quickly new publishers advance.

#### Annual movement options

If a tier 1 publisher ranks first, its target is tier 5. These alternatives apply equally to promotion and relegation. Use option B for the prototype.

| Option | Maximum change in one year | Result from tier 1 |
| --- | --- | ---: |
| A | 1 tier | 2 |
| B | 2 tiers (prototype) | 3 |
| C | 3 tiers | 4 |
| D | No cap | 5 |

#### Allocating target positions

Count the player and four to ten rivals. Multiply each band percentage by the total publisher count. Round down, giving any empty band one position first. Assign remaining positions in descending order of fractional remainder, skipping bands already rounded up to one. For testing, break equal remainders in favor of higher prestige. Apply movement limits only after assigning target positions. Actual levels may differ from these targets.

| Publishers | Prestige 5 | Prestige 4 | Prestige 3 | Prestige 2 | Prestige 1 |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 5 | 1 | 1 | 1 | 1 | 1 |
| 6 | 1 | 1 | 2 | 1 | 1 |
| 7 | 1 | 1 | 2 | 2 | 1 |
| 8 | 1 | 1 | 2 | 2 | 2 |
| 9 | 1 | 1 | 3 | 2 | 2 |
| 10 | 1 | 2 | 3 | 2 | 2 |
| 11 | 1 | 2 | 3 | 3 | 2 |

## Ladder results and standing

- Announce promotions and relegations in [year-end news](Calendar%20and%20Reporting.md#reports), including a year with no changes.
- Promotion adds 2.5% to publisher fans once. Relegation removes 2.5%.
- The monthly report shows your points so far, your rank, and the promotion and relegation lines.

## What prestige affects

| Area | Effect | Rule lives in |
| --- | --- | --- |
| Editor candidates | Better hiring pools at higher prestige | [Editors](Editors.md) |
| Mangaka candidates | Starting skill bands by prestige | [Mangaka](Mangaka.md) |
| Turned-down pitches | AI publisher picks one up if it clears a bar for its prestige | [Editors](Editors.md) |
| Contract bids | AI bid chance +5% per AI publisher prestige | [Contracts](Contracts.md) |
| AI publisher setup | Starting prestige, budget and staff | [Publishers](Publishers.md) |
| Offices | Office tier N unlocks at prestige N | [Offices](Offices.md) |
| Research | Prestige-gated nodes. Research done stays if you drop | [Research](Research.md) |

Employee levels and mangaka skills progress independently of publisher prestige.

## Related documents

[Awards](Awards.md), [Publishers](Publishers.md), [Research](Research.md)

## Open questions

**73.** Which gains and losses count for annual fan points, and do ceremony rewards and the one-time 2.5% movement adjustment contribute?
