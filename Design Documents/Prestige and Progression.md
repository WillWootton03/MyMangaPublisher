# Prestige and Progression

Annual performance determines a publisher’s prestige level from 1 to 5. Prestige opens access to better candidates, offices and research. Completed research grants permanent benefits. See the [Prestige diagrams](Diagrams/Prestige%20and%20Progression.md).

## Prestige points

| Source | Points (placeholder) |
| --- | --- |
| Chapter quality above 70 | +1 per point above 70, per chapter |
| Chapter quality below 40 | -1 per point below 40, per chapter |
| Sales | +1 per $10,000 |
| Net annual fans gained | +1 per 1,000 |
| Net annual fans lost | -1 per 500 |
| Awards | [10–50 points per win](Awards.md#awards) |
| [Top three manga of the decade](Mangaka.md#publisher-decade-rewards) | 250, 150 or 100 by rank. Count the best placement in full and each additional placement at 50%. |

### Point precision

**13A · Fractional points.** Store the running total as a decimal, including fractions. Use that exact value for comparisons, ranking, saves and reloads. Round the default points label to the nearest whole point. A fraction below 0.5 rounds toward zero. At 0.5 or above, round away from zero. For example, 207.49 displays as 207, 207.50 as 208 and −1.50 as −2. Two publishers with 207.51 and 207.50 both see 208, but 207.51 ranks higher.

**Hover for precision.** Wherever the player sees prestige points, hovering over the rounded number reveals the exact decimal total. Moving the pointer away restores the rounded label. For example, 208.2 appears as **208** by default and **208.2** on hover. Omit trailing zeros and keep all significant fractional digits. Use the saved value for that report, even if the current total has since changed. Hovering never reruns scoring or ranking.

### Release scoring

For each published player or rival chapter, including one-shots, process its [saved score](Manga.md#chapter-history) and [settled revenue](Sales.md#where-the-figures-go) once in the release week. Keep the year’s sum of chapter scores and chapter count for the average quality tiebreaker. Include titles that later close. Never rescan chapter history at month or year end.

- **Quality.** Add the score minus 70 above 70, or the score minus 40 below 40. Scores from 40 through 70 add zero. Every score counts toward the average.
- **Revenue.** Add each release’s revenue divided by 10,000 without rounding. The sum equals year-to-date sales revenue divided by 10,000. Two $5,000 releases contribute 0.5 each, or 1 point together. Use the Sales ledger for the revenue tiebreaker.
- **Rewards.** [Awards](Awards.md#awards) and [Mangaka](Mangaka.md#publisher-decade-rewards) determine recipients and point amounts. Credit each result once before final ranking. Preserve settled totals across reloads and report views.

### Annual fan points

Each publisher saves one integer for this calculation, `LastYearFans`. Initialize it to the publisher’s opening fan count.

1. After December closes, before awards, calculate **net change = current publisher fans − LastYearFans**. Use it for annual fan points and the fan growth tiebreaker. Include bonuses earned on releases.
2. Count fans across all genres and age groups. Divide positive net change by 1,000 and negative net change by 500, keeping the sign and fraction. No change earns zero. Use the same pre-ceremony change for the tiebreaker, without maintaining separate gain and loss counters.
3. After ceremony rewards, [decade rewards](Mangaka.md#publisher-decade-rewards) and promotion or relegation, save the closing total in `LastYearFans`. Direct year-end adjustments earn no fan points in either year. A future [history menu](Ideas%20for%20Development.md#company-history-menu) can archive this value.

| Last year’s fans | Fans before ceremony | Net change | Fan points |
| ---: | ---: | ---: | ---: |
| 100,000 | 180,000 | +80,000 | +80 |
| 100,000 | 100,000 | 0 | 0 |
| 100,000 | 90,000 | −10,000 | −20 |
| 100,000 | 101,750 | +1,750 | +1.75 |
| 100,000 | 99,250 | −750 | −1.5 |

## Prestige ladder

The player begins at prestige 1. Update tiers only at year end. Test annual ranking first. Keep the step ladder available if turnover is excessive.

### Option A — Step ladder (fallback)

Start each publisher at 0 points and rank publishers within each tier. At each boundary, compare the top 10% of the lower tier with the bottom 10% of the higher tier, considering at least one publisher on each side. Swap a pair by one tier only if the lower-tier publisher outscores the higher-tier publisher.

### Option B — Annual ranking (prototype)

1. Initialize the annual total once per playable year, including the first, to 100 × current publisher prestige. Add performance points to that total. Never add the starting points again when reading it.
2. At year end, rank all publishers together by unrounded points, highest first. Break ties by higher annual sales, then greater annual fan growth, then higher average chapter quality for the year. Resolve any remaining tie by random draw once for that ranking. Save the resulting order so reports and reloads never redraw it.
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

- Announce promotions and relegations in [year-end news](Calendar%20and%20Simulation.md#reports), including a year with no changes.
- Promotion adds 2.5% to publisher fans once. Relegation removes 2.5%.

### Monthly standings

At [monthly close](Calendar%20and%20Simulation.md#period-processors), show the current tier, rounded points, the change in points this month, provisional rank (for example, **3rd of 8**) and promotion and relegation lines. Mark fan points **Pending**. Use exact points and year-to-date revenue for this preview. Show unresolved ties as tied, with no random draw. The December report follows the same rule. Opening a report never recalculates rewards or changes the simulation.

**Monthly change.** Subtract the previous monthly report’s exact points from this month’s exact points before rounding. In January, compare against the opening points for the new year. For example, moving from 208.2 to 215.7 shows **216 points (+8)**. Hovering reveals **215.7 (+7.5)**. Use the saved reports without another running counter.

**Example for a Tier 2 publisher.** The hover value comes from the same total used for ranking. This example assumes no other releases, awards or decade rewards.

| Event | Stored / hover | Default display | Tier |
| --- | ---: | ---: | --- |
| Start the year | 200 | 200 | 2 |
| Publish a chapter scoring 76 with $15,000 in revenue | 207.5 | 208 | 2 |
| Close the month and show provisional standings | 207.5 | 208 | 2 |
| Close December with 1,750 more fans than last year | 207.5 | 208 | 2 |
| Apply +1.75 annual fan points and rank in the Tier 3 band | 209.25 | 209 | 3 |
| Start the next playable year | 300 | 300 | 3 |

### Annual settlement

[YearEndProcessor](Calendar%20and%20Simulation.md#period-processors) runs after the last release of week 48 and the December report. Calculate annual fan points, settle awards and any decade rewards, then rank all publishers before changing any tier. Use the publisher’s current tier as the single source for movement. Apply the ±2.5% fan adjustment once per changed publisher, even for a two-tier move. An unchanged tier earns no adjustment.

Show final points, rank and confirmed tier in year-end news, even when the tier stays the same. Keep annual credits separate from the December preview. Notify the affected systems, update rival capacity and save the closing fan total. Preserve the final results for reports before clearing annual scores and chapter totals for the next playable year. December 2029 ends with the final results. See [performance tests](Performance.md#workloads).

## What prestige affects

| Area | Effect | Rule lives in |
| --- | --- | --- |
| Recruitment | Current prestige caps the highest searchable candidate tier. Relegation lowers this cap immediately for new postings. | [Employees](Employees.md#job-postings) |
| Mangaka candidates | Higher prestige attracts stronger candidates from the [shared pool](Mangaka.md#generation-tiers). | [Mangaka](Mangaka.md#getting-mangaka) |
| Turned-down pitches | Rival prestige sets the minimum projected quality for considering a declined pitch | [Editors](Editors.md#declined-pitches) |
| Contract bids | Prestige determines eligibility and the [acceptance modifier](Contracts.md#weekly-bidding) of −20, 0 or +20 points. Eligible rivals also gain 5 percentage points of interest per prestige tier. | [Contracts](Contracts.md#weekly-bidding) |
| Rival staffing | Limit of 10 editors per current prestige tier. Dismiss only the excess, starting with the lowest average across the eight Editing skills. | [Publishers](Publishers.md#rival-editor-limits) |
| Offices | Office tier N unlocks at prestige N | [Offices](Offices.md) |
| Research | Prestige-gated nodes. Research done stays if you drop | [Research](Research.md) |

Employee levels and mangaka skills progress independently of publisher prestige.

## Related documents

[Awards](Awards.md), [Publishers](Publishers.md), [Research](Research.md)
