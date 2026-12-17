# Fans

Track fans of each series separately from fans of its publisher. See the [Fans diagrams](Diagrams/Fans.md) for the data flow. A reader can follow multiple titles, including competing series. Each title draws on the same audience independently.

## Publisher fans

Track the publisher’s own followers by genre, topic, age group and gender. Apply +15% to sales and new fan gains in the main specialty and +5% in the secondary specialty. [AI publishers](Publishers.md#rival-series-simulation) use the same demographic counters, release conversions, ending losses and [monthly inactivity](#monthly-inactivity) as the player. Their simplified chapter scores feed the same fan calculations.

## Starting fans and classification

Use the [six genres and 24 topics](Manga.md#series-data). A genre subtotal and a topic subtotal can include the same reader. Sum the matching groups once.

After setting the two genres and [three starting topics](Research.md#starting-knowledge), divide the player’s **830 publisher fans** by genre, then topic and demographic group.

| Genre | Fans per genre | Total fans |
| --- | ---: | ---: |
| Main genre | 500 | 500 |
| Secondary genre | 250 | 250 |
| Four remaining genres | 20 | 80 |
| **Total** | | **830** |

**Rival setup.** Use [the rival’s opening fan total](Publishers.md#starting-rival-fans) in place of the player total. Scale the six starting genre weights proportionally (500, 250 and 20 for each other genre at default settings). Allocate whole fans by flooring the shares and distributing the remaining fans to the largest fractional remainders, breaking ties in the existing genre order. Then use the same starting topic and demographic rules below. Preserve the exact opening total. Keep the player’s 830 default unchanged.

### Starting topic distribution

Within each genre, assign 20% to each of the three starting topics. Divide the remaining 40% as evenly as possible across the other 21. Preserve whole genre totals. Later research leaves existing fans in their original groups.

| Genre | Fans per researched topic | All three researched topics | Other 21 topics combined | Total |
| --- | ---: | ---: | ---: | ---: |
| Main | 100 | 300 | 200 | 500 |
| Secondary | 50 | 150 | 100 | 250 |
| Each of the four others | 4 | 12 | 8 | 20 |
| **All six genres** | **166** | **498** | **332** | **830** |

### Audience distribution by genre

- **Publisher and series fans.** Read down a genre column to split its fans across eight demographic groups. Apply this after assigning starting genres and topics. Do not apply decade estimates again.
- **Reader market.** Read across a demographic row and normalize its six weights using [Trends](Trends.md#starting-market-shares). This allocates a known population among genres.

| Demographic | Kodomo | Shonen | Shojo | Seinen | Josei | Gekiga |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Male children | 40% | 10% | 2% | 1% | 1% | 1% |
| Female children | 40% | 2% | 10% | 1% | 1% | 1% |
| Male teens | 5% | 55% | 8% | 12% | 3% | 4% |
| Female teens | 5% | 10% | 55% | 3% | 12% | 4% |
| Male adults | 4% | 15% | 5% | 60% | 10% | 15% |
| Female adults | 4% | 5% | 15% | 10% | 60% | 15% |
| Male elderly | 1% | 2% | 2% | 10% | 3% | 30% |
| Female elderly | 1% | 1% | 3% | 3% | 10% | 30% |
| Total | 100% | 100% | 100% | 100% | 100% | 100% |

For example, 500 starting Shonen fans include 275 male teens, 50 female teens and 175 readers in the other six groups. Round to whole fans while preserving the topic and genre totals. For small groups, use the percentages as targets across the genre so that rounding each topic separately does not bias the distribution.

Preserve age group and gender when a reader comes from an existing group. Otherwise use the genre column for new series fans.

## Allocating new series fans

Every new follower counts once under the title's genre. A single topic receives all new fans. For two topics, allocate 70% to the primary topic and 30% to the secondary topic. For example, 1,000 new fans of a Shonen title with Fantasy first and Horror second add 700 to Shonen/Fantasy and 300 to Shonen/Horror. Preserve the original total when rounding to whole fans.

## Audience filters

Select an active series or the publisher. Within each filter accept any selected value. Across gender, age, genre and topic require all selected filters. An empty filter includes every value. Sum each matching counter once.

For example, suppose a publisher has the following male readers among its teens and adults. Each row shows an independent query. The Fantasy column includes every genre.

| Male audience | All genres and topics | Shonen, any topic | Fantasy, any genre | Shonen and Fantasy |
| --- | ---: | ---: | ---: | ---: |
| Teens | 600 | 500 | 420 | 350 |
| Adults | 200 | 200 | 140 | 140 |
| Teens and adults | 800 | 700 | 560 | 490 |

Of the 420 male teens in Fantasy, 350 are in Shonen and 70 are in another genre. The 350 also appear in the Shonen total. Adding the two columns would count them twice.

A publisher needs at most 2 genders × 4 age groups × 6 genres × 24 topics = 1,152 groups. A male teen query checks at most 144, Shonen narrows it to 24, Fantasy alone to 6, and both to 1.

An active title has one genre, so it needs only 8 or 16 demographic counters per breakdown for one or two topics. Keep a separate [publisher attribution record](#tracking-publisher-fans-by-title) of the same size. Sum titles for follows and use publisher groups for publisher fans.

## Launches, gains and losses

- **Chapter one (Option A).** Before calculating [first-release sales](Sales.md#base-purchases-per-release), draw 10% of publisher fans in the matching genre and age group and 2% from other genres. Add these followers to the series once, including for a one-shot. They count as existing series fans for the first purchase calculation. Exclude them from both chapter and arc publisher conversions because they already follow the publisher.
- **Every release.** Immediately after sales in the [publication week](Sales.md#release-timing), calculate [new series fans](#market-saturation) once for chapter one, chapter two, every later chapter and one-shots. Apply the release’s conversions and any closing arc bonus in that week. Do not repeat them between releases. Only the initial draw from publisher fans is limited to the first release. [Popularity](Manga.md#popularity) drives the acquisition rate. Quality can affect both popularity and fan losses.
- **Inactive audiences.** Apply [monthly inactivity](#monthly-inactivity) once to publisher fans in unprotected genre and age groups.
- **Series endings.** Apply the [loss for the final status](#tracking-publisher-fans-by-title) once.
- **Legend penalty.** Below quality 70, [reverse a share of projected chapter fan gains](#legend-fan-penalty).
- **Other changes.** Difficulty, events, awards, campaigns, prestige and trends affect fan totals. [Sales](Sales.md#base-purchases-per-release) calculates purchases separately.

### Audience by target group

**Option A — prototype.** For sales and the series fan ceiling, sum the [trend-adjusted readership](Trends.md#starting-market-shares) of the listed age and gender groups once. Use each group in full. Shonen targets male children and male teens. This determines audience size and full marketing eligibility. Fans from any group can still follow a title.

| Genre | Male target groups | Female target groups | Age groups protected from monthly loss (both genders) |
| --- | --- | --- | --- |
| Kodomo | Children | Children | Children |
| Shonen | Children, teens | — | Children, teens |
| Shojo | — | Children, teens | Children, teens |
| Seinen | Teens, adults | — | Teens, adults |
| Josei | — | Teens, adults | Teens, adults |
| Gekiga | Adults, elderly | Adults, elderly | Adults, elderly |

Use the resulting audience for [base purchases](Sales.md#base-purchases-per-release). Multiply it by 1.30 only for the series fan ceiling. For example, 13,000 male children and 8,000 male teens already allocated to Shonen give an audience of 21,000 and a fan ceiling of 27,300. The separate publisher and series fan distribution rules still apply.

#### Alternatives for balance testing

**Option B — proportional overlap (inactive).** Only this alternative uses the former numerical targets of children 0–7 for Kodomo, boys 8–17 for Shonen, girls 8–17 for Shojo, men 18–40 for Seinen, women 18–40 for Josei and readers 41+ for Gekiga. Assume ages are uniformly distributed inside each group. Multiply that group’s genre readership by the number of eligible ages divided by all ages in the group, counting both endpoints. Keep the gender filter. For Shonen the same example becomes:

| Group | Tracked ages | Target overlap | Fraction included | Shonen readers included |
| --- | --- | --- | ---: | ---: |
| Male children | 0–12 | 8–12 | 5/13 (38.46%) | 5,000 of 13,000 |
| Male teens | 13–20 | 13–17 | 5/8 (62.50%) | 5,000 of 8,000 |

Use exact fractions before rounding. The resulting audience is 10,000 and the 130% ceiling is 13,000.

**Option C — all eight groups.** Use the existing [audience distribution table](#audience-distribution-by-genre). For each age and gender group, divide the genre’s weight by the sum of all six weights in that row and multiply by the group’s population. Reuse the [market allocation](Trends.md#starting-market-shares) with trends applied once. Sum the genre’s counts across all eight groups, including those outside its target. Keep the age and gender counts for reporting. Do not multiply by the distribution weights again.

For example, if the other six groups contribute another 4,000 Shonen readers, Option C uses 25,000 readers. Holding the ceiling at 130% for comparison gives 32,500. Since crossover readers are already included, also compare a 100% ceiling in a separate test. Use only one audience method per run.

### Monthly inactivity

**Monthly protection · Option B (8A).** At [month end](Calendar%20and%20Simulation.md#work-by-system), check the player and each AI publisher independently using only that publisher’s active series. A genre with at least one active series protects the age groups listed in the last column of the [target table](#audience-by-target-group). Protection covers both genders and every topic in those genre and age groups. An Ongoing title keeps its coverage during a temporary production pause. When the last active title in a genre ends, that genre loses coverage.

Apply the 1% monthly loss once to each unprotected genre and age group. Preserve [publisher attribution](#tracking-publisher-fans-by-title) as counts fall. This leaves series followers and personal fans unchanged. Active Shonen protects all Shonen children and teens, including girls. Shonen adults and elderly readers still lose 1%. A Shonen title gives no protection to a Shojo group.

Use active title counts by genre. At most 6 genres × 4 age groups = 24 coverage checks per publisher each month. Skip protected or empty groups. Only the affected publisher counts and their sources require updates. No individual reader records are needed.

**Monthly calculation.** For each exposed genre and age pair, sum both genders across all topics once. The loss is 1% of that subtotal. Deduct the same whole-fan amount from the publisher counts and their matching sources. Use [Option A](#tracking-publisher-fans-by-title) for every active title. Each one-topic title contributes 8 counters and each two-topic title contributes 16. Only the publisher needs the full 1,152 combinations.

**Prototype rounding used in the benchmark.** Carry fractional deductions between source entries within that pair, rounding down once for the pair. For example, two exposed sources of 60 and 90 fans lose one fan in total. Clear the remainder before the next pair. See the [measured baseline and limits](Performance.md#monthly-fan-decline).

### Market saturation

Use current popularity, including [award gains](Awards.md#popularity-at-the-ceremony). The prototype’s maximum base conversion is **2% per release**.

1. Set **one ceiling per series** at 130% of the [selected genre audience](#audience-by-target-group) to allow for crossover readers. The ceiling covers all eight demographic groups together.
2. Subtract the total current series following across all groups, including initial followers. Use zero if the result is negative.
3. Calculate base new fans = remaining audience × (popularity ÷ 100) × 0.02. Split that total across all eight groups using the [genre column](#audience-distribution-by-genre). Preserve the source group for any gains already classified.
4. Apply [trend and readership modifiers](#trend-and-readership-modifiers) and other fan gain modifiers, including [demographic targeting](Marketing.md#demographic-targeting) for running campaigns and any active four-week award bonus.
5. Multiply each group’s unrounded gain once by the [release schedule multiplier](Sales.md#release-schedule-multipliers). Use ×1 weekly, ×1.5 every two weeks, ×3 monthly or ×3 for a one-shot. Use the signed schedule even after a delay. If the combined unrounded gain exceeds the remaining audience, scale every group by the same ratio (remaining audience ÷ combined gain). Round once while preserving the allowed total. Split by topic and credit actual gains only after the [Legend check](#legend-fan-penalty). A smaller market alone never removes existing fans.
6. Use actual new series fans for mangaka and publisher conversions and the arc total. Never multiply those conversions, the arc completion bonus or the initial follower draw by the schedule again.

For example, with a ceiling of 100,000 and 25,000 current fans, 75,000 readers remain. Popularity of 80 converts 1.6% of them into 1,200 new fans before modifiers. With no other modifiers, those 1,200 become 1,200 weekly, 1,800 every two weeks or 3,600 monthly or for a one-shot. At 90,000 current fans, the same popularity attracts 160 before modifiers.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Balance risk · shared ceiling.** For 1,000 base Shonen fans, the genre weights assign 100 to male children, 550 to male teens and 350 to crossover groups. Compare crossover share, time to saturation and the impact of targeted campaigns as the series nears its ceiling. Check that readers outside the target can still join and the combined gain never exceeds the remaining audience.

### Trend and readership modifiers

After calculating the trend-adjusted audience and base new fans, keep each group's gains separate. Either [annual trend](Trends.md#current-design) gives +10% to every demographic for a title in that genre, including readers outside its target. Use the same rate for each group without changing its demographic classification. A group with zero base gains remains at zero.

For testing, add the matching [readership event](Events.md#dynamic-research-and-readership-events) percentage to the trend percentage. Apply the combined percentage once to that group’s new series fans before the schedule multiplier and remaining audience limit. Use actual gains for publisher conversions and arc totals. Do not apply these percentages again to fans converted from the same gains.

With 100 base new fans per group for a trending Shonen title, male children and elderly men each gain 110. A Male Children Boost raises the boys' gain to 125, while a Male Children Problem lowers it to 95. Elderly men still gain 110 in either case. After June, only the trend bonus remains through December.

### Award bonuses

Read the two [award windows](Awards.md#series-awards) independently. For four elapsed weeks, each recipient gets +10% for the first series win and +5 percentage points for each additional win, capped at +30% per recipient.

- Apply the manga’s own bonus once to its new series fans before the schedule multiplier and shared ceiling.
- Apply the publisher’s catalog-wide bonus once to new publisher fans at conversion, including eligible arc bonuses. The publisher window continues if the winning title ends. Keep the separate +5% Publisher of the Year reward outside these windows.

### Legend fan penalty

**Option C — prototype.** For a Legend’s chapter scoring 70 or higher, award normal fan gains. Below 70, first calculate the usual [new series fans](#market-saturation) and [publisher chapter conversion](#publisher-fan-conversion) for this release. Replace each gain with a loss equal to that gain multiplied by the reversal rate. Never credit the projected gains first. Keep this calculation independent of [copies sold](Sales.md#sales-modifiers-and-pricing).

**Reversal rate = min(100%, (70 − chapter quality) × 5%)** for scores below 70.

| Chapter quality | Share of each projected gain reversed |
| ---: | ---: |
| 70 or higher | Normal gains |
| 65 | 25% |
| 60 | 50% |
| 55 | 75% |
| 50 or lower | 100% |

At quality 65, a projected 1,000 series fans would normally convert to 50 publisher fans. The release instead loses 250 series fans and 12.5 publisher fans before rounding. Round each loss once to a whole fan, with halves rounded up. Deduct only available series fans and [publisher fans attributed to this title](#tracking-publisher-fans-by-title). Keep counts at or above zero.

Count no projected gains toward lifetime fans, mangaka conversions or the arc’s new fan total. A completed arc still receives its separate bonus on actual gains during that arc.

## Mangaka fans

Apply the following rate once to new series fans on this release using the unrounded series average through the latest chapter. Changes in quality leave previous conversions intact.

| Series quality | Share of new series fans who also follow the mangaka |
| --- | ---: |
| Below 40 | 5% |
| 40 to below 50 | 10% |
| 50 to below 60 | 15% |
| 60 to below 70 | 20% |
| 70 to below 80 | 25% |
| 80 to below 90 | 30% |
| 90 and above | 35% |

For example, at series quality 85, a release that gains 1,000 fans adds 300 to the mangaka's personal following. All 1,000 remain series fans. This calculation leaves publisher fans unchanged. The mangaka keeps their following across series and publishers. [Contracts](Contracts.md#what-the-mangaka-requests) uses this personal total to determine the fan tier.

## Publisher fan conversion

The last chapter of every completed arc earns **both** conversions, even when it ends the series.

1. **Chapter conversion.** Apply the chapter rate to new series fans gained from this release. Use the individual chapter score even when it differs from the series average.
2. **Arc completion.** Multiply actual new series fans across the arc, including the last chapter, by the final arc quality’s bonus rate. Pay this in addition to the chapter conversion and reset the arc count. Unfinished arcs and one-shots earn no arc bonus. A one-shot scoring 85 with 1,000 eligible new fans earns 100 publisher fans.
3. **Attribution.** Credit both gains to the [originating series](#tracking-publisher-fans-by-title).

| Quality | Chapter conversion, using chapter quality | Completion bonus, using arc quality |
| --- | ---: | ---: |
| Below 40 | 1% | 0% |
| 40 to below 50 | 2% | 0% |
| 50 to below 60 | 3% | 0% |
| 60 to below 70 | 5% | 5% |
| 70 to below 80 | 7.5% | 7.5% |
| 80 to below 90 | 10% | 10% |
| 90 to below 100 | 12.5% | 12.5% |
| 100 | 15% | 15% |

**Example.** A final chapter scores 85 and attracts 1,000 new series fans. It earns 100 publisher fans. If the arc scores 75 and attracted 8,000 new fans including the last chapter, its bonus is 600. The closing release earns 700 publisher fans in total. Earlier chapters keep their original conversions.

**Arc tracking.** Fans owns the active arc’s actual new followers by demographic group and topic. Add each eligible gain once and derive the total by summing those counters. Exclude the launch draw and reversed projections. Include the last chapter before allocating the bonus from the arc breakdown, then clear the counters. Earlier losses do not erase actual gains earned during the arc. Manga retains arc progress and scores without a second fan total.

## Tracking publisher fans by title

Track groups from the first release. Use aggregate counts without individual profiles.

- **Series fans.** Assign each new follower once using the [demographic rules](#audience-distribution-by-genre). Existing publisher fans can follow a series without counting as new publisher fans.
- **Publisher conversions.** Allocate each [chapter and arc conversion](#publisher-fan-conversion) proportionally across eligible groups. Distribute rounding remainders to preserve each total.
- **Source tracking.** Within each publisher group, record the contribution from each active title separately from starting and independent gains. A new conversion raises the group and its source count by the same amount. Reduce both when fans leave.
- **Active title storage (Option A, confirmed).** Key each publisher’s attribution records by manga ID. Use eight demographic rows and one column per locked topic (8 or 16 counters). Read the genre and topic IDs from [Manga](Manga.md#series-data). Map each local column to the matching publisher topic. The publisher’s full 1,152 combinations remain available for queries. The source counters explain the publisher total and must never be added to it again.
- **Ending a series.** Allocate the loss proportionally among that title’s remaining contributions, preserving whole totals. Other titles, independent publisher fans, series readership records and the mangaka’s following are unaffected. See [archiving](#archiving-a-title) for the order of operations.

| Final status | Share lost | Lost from 1,000 credited fans | Retained |
| --- | ---: | ---: | ---: |
| Completed | 0% | 0 | 1,000 |
| Canceled | 70% | 700 | 300 |
| Discontinued | 30% | 300 | 700 |

For example, a Shonen chapter scoring 85 attracts 1,000 eligible new fans, including 400 male teens who favor Fantasy. At 10% conversion the publisher gains 100 fans, including 40 in that same group. The title still gained 1,000 series fans. The 40 are part of the 100. If Fantasy is primary, record those 40 in the title’s male teen row under primary and in the publisher’s male teen / Shonen / Fantasy total.

### Archiving a title

Track lifetime series gains while active. Add positive gains once. Losses reduce the current following only. Publisher and mangaka conversions leave the series total unchanged.

For Completed, Canceled and Discontinued titles, finalize once in this order.

1. Settle any final chapter and completed arc conversions. Apply the ending penalty once to the remaining publisher fans credited to this title.
2. Leave retained fans in their current publisher groups. Merge their source counts into a shared balance for archived titles without adding those fans again. Keep the title’s annual gains available to Awards and [Trends](Trends.md#annual-selection-and-tiebreakers) through year-end settlement. [Manga](Manga.md#sales-comparisons) owns this record.
3. Save one lifetime fan count for the title. Release its demographic and arc counters and clear its attribution records on both the title and publisher. Never recreate these counters on load.

Archived titles show lifetime fan gains only. Detailed audience filters remain available for active series and the publisher. Aggregate counts track gains, so a reader who leaves and returns can contribute more than once.

## Reader market

Use completed age to group readers as children (0–12), teens (13–20), adults (21–64) or elderly (65+). Split each by gender for eight [event groups](Events.md#dynamic-research-and-readership-events). A 20-year-old male Seinen reader belongs to the male teen group. At 21 he belongs to the male adult group.

**Reader shares for prototype testing.** Apply the decade column once to the total reader market. Preserve the total when rounding to whole readers. Pass population counts and [demographic weights](#audience-distribution-by-genre) to [Trends](Trends.md#starting-market-shares) for allocation and trend adjustments. Store baseline and current counts separately so yearly boosts never compound. Series and publisher fan counts use their own distribution.

| Demographic | 1980 | 1990 | 2000 | 2010 | 2020 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Male children | 10% | 8% | 6% | 5% | 4% |
| Female children | 10% | 7% | 5% | 5% | 3% |
| Male teens | 29% | 21% | 16% | 15% | 10% |
| Female teens | 17% | 12% | 9% | 8% | 5% |
| Male adults | 19% | 28% | 33% | 33% | 36% |
| Female adults | 13% | 20% | 24% | 25% | 28% |
| Male elderly | 1% | 2% | 4% | 5% | 8% |
| Female elderly | 1% | 2% | 3% | 4% | 6% |
| Total | 100% | 100% | 100% | 100% | 100% |

Use the Total column below for market size. The older youth and adult estimates use different age boundaries and serve only as background.

The historical setting follows the decade estimates. In Dynamic games, vary the growth rate by roughly 20–30 percentage points on either side. For example, a baseline of +150% could become +120% to +170%.

| Year | Youth readers (age 6-18) | Adult readers | Total | Change from last decade |
| --- | --- | --- | --- | --- |
| 1980 | \~19.5M | \~10M | \~30M | Start |
| 1990 | \~18M | \~20M | \~38M | about +27% |
| 2000 | \~13M | \~22M | \~35M | about −8% |
| 2010 | \~10M | \~20M | \~30M | about −14% |
| 2020 | \~8.5M | \~30M | \~38M | about +27% |

Background references include [population estimates for ages 0–14](https://www.indexmundi.com/facts/japan/indicator/SP.POP.0014.TO), [school reading surveys](https://www.docswell.com/s/ichiiida/5MX7XN-2024-09-29-113849) and [market revenue](https://www.nippon.com/ja/japan-data/h02328/). They do not directly measure manga readership by age for each decade. Use the table as a design estimate.

## Related documents

[Sales](Sales.md), [Trends](Trends.md), [Manga](Manga.md), [Publishers](Publishers.md)
