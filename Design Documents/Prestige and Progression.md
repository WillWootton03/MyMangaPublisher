# My Manga Publisher: Prestige and Progression

Dec 15, 2026 · @Someone

Every publisher, the player and AI alike, has a prestige of 1 to 5. Each year it earns prestige points, and the yearly ladder uses them to move its prestige. Prestige only unlocks things; long-term bonuses come from research. [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU). All numbers are placeholders until playtesting.

## Prestige points

| Source | Points (placeholder) |
| --- | --- |
| Chapter quality above 70 | +1 per point above 70, per chapter |
| Chapter quality below 40 | -1 per point below 40, per chapter |
| Sales | +1 per $10,000 |
| Fans gained | +1 per 1,000 |
| Fans lost | -1 per 500 |
| Award won | +10 to +50 per award won (per-award values live in the [Awards doc](https://claude.ai/artifact/CK1pf2YqWG5efcdVWHbd1h)) |

AI publishers' chapters count at their arc score ±10%, rolled per chapter, for prestige points only. Fans count across all genres and age groups. Points reset each year.

## Prestige ladder

The player starts at prestige 1 in both modes. Prestige changes only at year end, through the ladder. Two options are built and compared in playtesting; Will leans toward B.

**Option A: step ladder.** Points start at 0 and are ranked only against publishers at the same prestige. The top 10% at each prestige move up one and the bottom 10% of the prestige above move down one, at least one each way, but only if the one moving up outscored the one moving down.

**Option B: year-end re-rank.**

1. Each year starts with 100 points per prestige (prestige 1 = 100, prestige 5 = 500).
2. At year end, all publishers are ranked together by points.
3. The ranking is cut into fixed bands: top 10% prestige 5, next 15% prestige 4, next 30% prestige 3, next 25% prestige 2, last 20% prestige 1 (rounded, at least one per band). A new-game setting can change the split ([Run Goals and Game Modes doc](https://claude.ai/artifact/QzmqnuxZrYai6jnjnPc6Wm)).
4. Each publisher moves to its band, at most 2 steps a year. An uncapped version is also built for testing; uncapped is fine if jumps over 2 prove nearly impossible.

Example, 11 publishers: 1 at prestige 5, 2 at 4, 3 at 3, 3 at 2, 2 at 1.

## Ladder results and standing

- Year end: a news headline breaks down who rose and who fell, or says no one moved.
- Promotion: +2.5% publisher fans, once. Relegation: -2.5%.
- Monthly report: a ladder table with your points so far, your rank, and the promotion and relegation lines.

## What prestige affects

| Area | Effect | Rule lives in |
| --- | --- | --- |
| Editor candidates | Better hiring pools at higher prestige | [Editors](https://claude.ai/artifact/3ktgYu3mHnVNQZiraxmTp8) |
| Mangaka candidates | Starting skill bands by prestige | [Mangaka](https://claude.ai/artifact/Sf2YWEiFSFLBFMjUjYELJh) |
| Turned-down pitches | AI publisher picks one up if it clears a bar for its prestige | [Editors](https://claude.ai/artifact/3ktgYu3mHnVNQZiraxmTp8) |
| Contract bids | AI bid chance +5% per AI publisher prestige | [Contracts](https://claude.ai/artifact/SH2FTbtnZnMaJKEqDSDKxw) |
| AI publisher setup | Starting prestige, budget and staff | [Publishers](https://claude.ai/artifact/FzBf2hWPuRPSDxnChAwJB7) |
| Offices | Office tier N unlocks at prestige N | [Offices](https://claude.ai/artifact/EkZqk232qyLHcBRYNqv59L) |
| Research | Prestige-gated nodes; research done stays if you drop | [Research](https://claude.ai/artifact/X4xRXDqDgb9y52Ep2LcDtN) |

Staff and mangaka level up on their own, separately from prestige.
