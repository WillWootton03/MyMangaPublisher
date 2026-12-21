# Fans

Track fans of each series separately from fans of its publisher. See the [Fans diagrams](Diagrams/Fans.md) for the data flow. A reader can follow multiple titles, including competing series. Each title draws on the same audience independently.

## Publisher fans

Track the publisher’s own followers by genre, topic, age group and gender. For the **player** apply +10% to [sales](Sales.md#sales-modifiers-and-pricing), +15% to new fan gains and +10% to both the [editor’s](Employees.md#genre-expertise-xp) and [mangaka’s](Mangaka.md#genre-xp-per-release) genre expertise XP on a main-genre release. Secondary gives +5% sales and +5% new fans only. Rival focus guides hiring and grants none of these bonuses. [AI publishers](Publishers.md#rival-series-simulation) use the same demographic counters, release conversions, ending losses and [monthly inactivity](#monthly-inactivity) as the player. Their simplified chapter scores feed the same fan calculations.

## Starting fans and classification

Use the [six genres and 24 topics](Manga.md#series-data). A genre subtotal and a topic subtotal can include the same reader. Sum the matching groups once.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **New game audience.** Start the player with **0 publisher fans** and zero fans for each new title. Set the opening publisher count in [new-game settings](Settings.md#fans-and-reader-markets). Save the actual opening value as the annual comparison baseline. Do not credit opening fans as earned gains.

For a nonzero custom start or a rival, set the two genres and [three starting topics](Research.md#starting-knowledge) first. Scale the following original 830-fan example as relative weights, preserving the requested total.

| Genre | Fans per genre | Total fans |
| --- | ---: | ---: |
| Main genre | 500 | 500 |
| Secondary genre | 250 | 250 |
| Four remaining genres | 20 | 80 |
| **Total** | | **830** |

**Rival setup.** Use the [rival’s opening tier total](Publishers.md#starting-rival-fans) independently of the player setting. Floor proportional shares and award remaining readers by largest fractional remainder, breaking ties in genre order. Distribute topics and demographics the same way. Skip the allocation when the opening count is zero.

### Starting topic distribution

Within each genre, assign 20% to each of the three starting topics. Divide the remaining 40% as evenly as possible across the other 21. Preserve whole genre totals. Later research leaves existing fans in their original groups. The example below uses the 830-fan distribution above.

| Genre | Fans per researched topic | All three researched topics | Other 21 topics combined | Total |
| --- | ---: | ---: | ---: | ---: |
| Main | 100 | 300 | 200 | 500 |
| Secondary | 50 | 150 | 100 | 250 |
| Each of the four others | 4 | 12 | 8 | 20 |
| **All six genres** | **166** | **498** | **332** | **830** |

### Audience distribution by genre

- **Opening fans.** Use a genre column when allocating unclassified followers, such as a custom nonzero start or a rival’s opening fans. During release conversion keep each buyer’s actual demographic.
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

- **Chapter one and one-shots.** Start with zero series followers. Do not draw fans automatically from the publisher. Publisher followers must buy and convert under the same rules as later chapters.
- **Every release.** Save the previous arc mean before the new score enters it. After [sales](Sales.md#base-purchases-per-release) settle, calculate [new series fans](#market-saturation) and [quality losses](#series-fan-losses) independently. Post both once in the publication week. Apply chapter conversions and any completed arc bonus. Never repeat a payout between chapters.
- **Inactive audiences.** Apply [monthly inactivity](#monthly-inactivity) once to publisher fans in unprotected genre and age groups.
- **Series endings.** Apply the [loss for the final status](#tracking-publisher-fans-by-title) once.
- **Legend penalty.** Below quality 70, [reverse a share of projected chapter fan gains](#legend-fan-penalty).
- **Other changes.** Difficulty, events, awards, campaigns, prestige and trends affect fan totals. [Sales](Sales.md#base-purchases-per-release) supplies the purchase count before conversion.

### Audience by target group

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Genre-specific readership.** For each target age and gender, use the [trend-adjusted genre count](Trends.md#starting-market-shares) in that group. For example, Shonen sells to male children and male teens in their respective Shonen pools. The calculator’s single-group example isolates male teens. Use each group once and retain its identity through [sales](Sales.md#base-purchases-per-release), marketing and conversion. Existing crossover followers remain in their actual groups.

| Genre | Male target groups | Female target groups | Age groups protected from monthly loss (both genders) |
| --- | --- | --- | --- |
| Kodomo | Children | Children | Children |
| Shonen | Children, teens | — | Children, teens |
| Shojo | — | Children, teens | Children, teens |
| Seinen | Teens, adults | — | Teens, adults |
| Josei | — | Teens, adults | Teens, adults |
| Gekiga | Adults, elderly | Adults, elderly | Adults, elderly |

For example, 13,000 male children and 8,000 male teens allocated to Shonen give 21,000 target readers. Do not add a crossover allowance. Each title has its own following. A reader may buy other titles independently. When a market shrinks, limit current purchases and gains without deleting stored followers.

#### Alternatives for balance testing

The following are inactive comparisons using the former shared ceiling. Never apply those limits to the active per-group calculation.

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

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Conversion from eligible buyers.** Use the two groups of [settled buyers](Sales.md#sales-modifiers-and-pricing) who did not follow this series before publication. A repeat series purchase earns revenue but cannot create another series fan. A publisher-only buyer can join this manga without joining the publisher twice. A lost follower cannot rejoin from this same purchase.

1. For each demographic, eligible buyers = publisher-only purchases + outside purchases. Retain both counts. Never calculate acquisition on all copies or the unsold audience. Zero eligible buyers means zero gains.
2. Use **quality-based conversion** by default. Multiply the **2%** base by chapter quality ÷ 80. At scores 40, 65, 80 and 100 the rates are 1%, 1.625%, 2% and 2.5%. The flat test uses 2% at every score. [Settings](Settings.md#fans-and-reader-markets) exposes the base independently of sales reach.
3. Multiply the unrounded gain by **1.15 for a magazine** or **1.00 for self-publishing**. Apply applicable [trend and readership](#trend-and-readership-modifiers), specialty, campaign, difficulty and [title award](#award-bonuses) modifiers once at conversion. Schedule and lateness are already in the purchases. Clamp to eligible buyers and remaining genre readers in that group. Use differences between rounded cumulative gains in demographic order, preserving the whole total.
4. Preserve each group. Attribute its rounded gains to publisher-only buyers in proportion to their share of eligible purchases, rounding halves up. Assign the rest to outside buyers. Split by [topic](#allocating-new-series-fans) without inflating totals. For publisher conversion, exclude readers already following the publisher.
5. Resolve the [Legend exception](#legend-fan-penalty) before crediting projected gains. Actual new followers count toward personal, annual and lifetime gains even when net series growth is negative. Only eligible gains feed publisher conversions. A purchase never becomes two new series fans.

In the [weekly example](Sales.md#release-example), a self-published chapter gains 235 series fans. Of these, 100 already follow the publisher, leaving 135 eligible for publisher conversion. At quality 65 the 5% chapter rate yields 7 new publisher fans. These 7 also follow the series. They do not increase copies sold.

### Series fan losses

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Two separate quality checks.** Use the **mangaka’s tier**, not the publisher’s prestige. Use the released chapter’s score, not its average with prior chapters. Compare it against the floor below and the unrounded mean of the **earlier** chapters in this arc. Skip only the arc check on the first chapter of each arc and for a one-shot. The [popularity curve](Manga.md#base-popularity-curve-for-playtesting) uses different cutoffs and includes the current chapter.

| Mangaka tier | Amateur | Semi-pro | Professional | Veteran | Super Elite |
| --- | ---: | ---: | ---: | ---: | ---: |
| Quality floor | 10 | 20 | **35** | 50 | 65 |

Measure shortfalls in **quality points**. At or above the tier floor there is no tier loss. Arc loss begins **10 points below** the prior mean, including equality. Use **reversed piecewise linear** interpolation by default. Each pair below is (shortfall, percent of opening series fans lost). Use zero before the first point, interpolate between adjacent points and hold the final percentage from 30 points onward.

| Component | Reversed · active | Standard · comparison |
| --- | --- | --- |
| Tier · up to 9% | (1, 1), (11, 2.5), (21, 5), (30, 9) | (1, 1), (10, 5), (20, 7.5), (30, 9) |
| Arc · up to 6% | (10, 1), (15, 1.5), (20, 2.5), (25, 4), (30, 6) | (10, 1), (15, 3), (20, 4.5), (25, 5.5), (30, 6) |

**Mutually exclusive is off.** Add the two percentages before rounding. Their default combined cap is **15%**. Lose `round(opening series fans × combined rate)`, halves up, allocated proportionally across opening groups and topics. Reduce shared membership proportionally. This ordinary loss never removes publisher followers. End with `opening − losses + actual gains`, never below zero. Keep gross gains separate from net change. If the exclusive comparison is enabled, either positive rate blocks new gains before rounding losses. Sales stay unchanged.

| Test with 1,000 followers and prior average 70 | Tier loss | Arc loss | Fans lost before gains |
| --- | ---: | ---: | ---: |
| Professional, chapter 20 quality | 3.5% | 6% | 95 |
| Super Elite, quality 65 | 0% | 0% | 0 |
| Super Elite, quality 60 | 1.6% | 1% | 26 |
| Super Elite, quality 40 | 6.778% | 6% | 128 |
| Super Elite, quality 35 | 9% | 6% | 150 |

Use unrounded rates in calculations. The 30-point limit applies independently to each gap. See [Settings](Settings.md#sales-and-fan-balancing) for slider behavior. Check both curve directions, first chapters, small audiences and repeated releases. The [historical alternatives](Changelogs/Change%20Log%201%20Sales%20and%20AI%20Publishing.md) are comparison cases only.

### Trend and readership modifiers

After calculating the trend-adjusted audience and base new fans, keep each group's gains separate. Either [annual trend](Trends.md#current-design) gives +10% to every demographic for a title in that genre, including readers outside its target. Use the same rate for each group without changing its demographic classification. A group with zero base gains remains at zero.

For testing, add the matching [readership event](Events.md#dynamic-research-and-readership-events) percentage to the trend percentage. Apply the combined percentage once to that group’s new series fans before the eligible buyer and audience limits. Use actual gains for publisher conversions and arc totals. Do not apply these percentages again to fans converted from the same gains.

With 100 base new fans in each target group for a trending Shonen title, male children and male teens each gain 110. A Male Children Boost raises the children’s gain to 125, while a Male Children Problem lowers it to 95. Male teens still gain 110 in either case. After June, only the trend bonus remains through December.

### Award bonuses

Read the two [award windows](Awards.md#series-awards) independently. For four elapsed weeks, each recipient gets +10% for the first series win and +5 percentage points for each additional win, capped at +30% per recipient.

- Apply the manga’s own bonus once to new followers before capping them to eligible buyers.
- Apply the publisher’s catalog-wide bonus once to new publisher fans at conversion, including eligible arc bonuses. The publisher window continues if the winning title ends. Keep the separate +5% Publisher of the Year reward outside these windows.

### Legend fan penalty

**Option C — prototype.** For a Legend’s chapter scoring 70 or higher, award normal fan gains. Below 70, first calculate the usual [new series fans](#market-saturation) and [publisher chapter conversion](#publisher-fan-conversion) for this release. Replace each gain with a loss equal to that gain multiplied by the reversal rate. Never credit the projected gains first. The reversal affects fan counts only. Keep [settled sales and revenue](Sales.md#sales-modifiers-and-pricing) unchanged.

Keep this special reversal separate from ordinary series quality losses. The existing amateur exception suppresses only a Legend reversal if an amateur ever holds Legend status. The regular tier and arc checks still apply. Cap combined losses at the opening following. Leave unrelated events independent.

**Reversal rate = min(100%, (70 − chapter quality) × 5%)** for scores below 70.

| Chapter quality | Share of each projected gain reversed |
| ---: | ---: |
| 70 or higher | Normal gains |
| 65 | 25% |
| 60 | 50% |
| 55 | 75% |
| 50 or lower | 100% |

At quality 65, 1,000 projected series fans who do not follow the publisher would normally convert to 50 publisher fans. The release instead loses 250 series fans and 12.5 publisher fans before rounding. Round each loss once to a whole fan, with halves rounded up. Deduct only available series fans and [publisher fans attributed to this title](#tracking-publisher-fans-by-title). Keep counts at or above zero.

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

1. **Chapter conversion.** Apply the chapter rate to actual new series fans who did not already follow the publisher. Use this chapter’s score. Increase the publisher, this title’s credit and shared membership together. Never include those existing publisher followers in the conversion base.
2. **Arc completion.** Apply the final arc quality’s bonus to actual new series fans across the completed arc who remain eligible to join the publisher. Include the closing chapter. Exclude existing followers and already credited conversions. Award this separately after the chapter conversion, then reset arc counters. Unfinished arcs and one-shots earn no arc bonus. A one-shot at 85 with 1,000 eligible gains earns 100 publisher fans.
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

**Example.** A final chapter scores 85 and attracts 1,000 new series fans who do not yet follow the publisher. It earns 100 publisher fans. If the arc scores 75 and 8,000 new fans across the arc remain eligible after chapter conversions, its bonus is 600. The closing release earns 700 publisher fans in total. Earlier chapters keep their original conversions.

**Arc tracking.** Fans keeps actual gains by group and topic and the number still eligible for publisher conversion. Remove prior publisher members and chapter conversions from eligibility. Keep gross gains for annual and lifetime reporting. Skip reversed projections. Include the closing release before calculating the bonus and preserve totals during allocation.

## Tracking publisher fans by title

Track groups from the first release with aggregate counts. For each title and demographic, keep the **current series following** and the **number also following the publisher**. The publisher’s separate source record, keyed by title ID, holds the remaining **publisher fans gained through this title**. A publisher fan who discovers the series increases overlap without increasing that source. A reader who drops the series can still count in its publisher credit.

**Overlap update.** Subtract the proportional share of series losses from overlap. Add publisher-only buyers who joined the series and outside buyers who also converted to the publisher. Apply the same membership rule to arc conversions. On a publisher loss, reduce its source and the applicable overlap without automatically dropping series fans. Keep overlap between zero and the smaller following. Reconcile the publisher-eligible arc count with remaining members before awarding a completion bonus. When forming the [buyer pools](Sales.md#base-purchases-per-release), enforce the minimum overlap implied by the market. These are aggregate estimates, not individual readership histories.

For example, if 100 people follow both and 60 originally joined the publisher through this title, subtract **100** from the matching publisher count when calculating publisher-only demand. Use **60** as the contribution at risk on cancellation. Never add either number to sales.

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

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **New-game market.** Standard starts at **10 million in 1980** and adds **10 million per decade** through 2020 (10 / 20 / 30 / 40 / 50 million). Historical starts retain the decade estimates below. Market size and demographic split are separate settings. Use the existing historical weights by default. A Historical world starts with Historical market size unless overridden. Even gives each group one eighth. Randomized uses eight positive weights from the world seed, normalized and stored for repeatable loads. Allocate whole readers by largest remainder with ties in table order.

Apply the selected split once to the total. [Trends](Trends.md#starting-market-shares) normalizes the six genre weights across each row and stores baseline and adjusted counts separately. Do not use the demographic split again on followers. The following table supplies the historical split.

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

For **Historical** market size, use the Total column below. Earlier youth and adult estimates use different age boundaries and serve only as background.

Retain the older Dynamic growth variation for comparison only. A baseline of +150% could vary by roughly 20–30 percentage points either way, for example +120% to +170%. Standard growth is independent of annual sales. See [Ideas for Development](Ideas%20for%20Development.md#new-game-settings-and-market-growth) for a market driven by last year’s purchases.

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
