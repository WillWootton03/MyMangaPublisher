# Fans

Track fans of each series separately from fans of its publisher. A reader can follow multiple titles, including competing series. Each title draws on the same audience independently.

## Publisher fans

Track the publisher’s own followers by genre, topic, age group and gender. Apply +15% to sales and new fan gains in the main specialty and +5% in the secondary specialty. Rivals follow the same audience rules.

## Starting fans and classification

Use the [six genres and 24 topics](Manga.md#series-data). A genre subtotal and a topic subtotal can include the same reader. Sum the matching groups once.

For initial playtesting, the player starts with **830 publisher fans** across six genres. Topic and demographic breakdowns divide these counts without adding fans.

| Genre | Fans per genre | Total fans |
| --- | ---: | ---: |
| Main genre | 500 | 500 |
| Secondary genre | 250 | 250 |
| Four remaining genres | 20 | 80 |
| **Total** | | **830** |

### Starting topic distribution

Generate starting fans only after the two genres and [three starting topics](Research.md#starting-knowledge) are set.

Use those same three topics across all six genres. Within each genre, give each researched topic 20% of its fans. Divide the remaining 40% as evenly as possible among the other 21 topics. Preserve each genre total when rounding to whole fans. This allocation runs once at setup. Later research leaves existing fans in their groups.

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

Choose one active series or the publisher's own following. Filter by any combination of gender, age group, genre and topic. An omitted filter includes every value in that category. Selecting multiple values within a category includes any of them. Across categories, a group must match every selected filter. Sum each matching counter once.

For example, suppose a publisher has the following male readers among its teens and adults. Each row shows an independent query. The Fantasy column includes every genre.

| Male audience | All genres and topics | Shonen, any topic | Fantasy, any genre | Shonen and Fantasy |
| --- | ---: | ---: | ---: | ---: |
| Teens | 600 | 500 | 420 | 350 |
| Adults | 200 | 200 | 140 | 140 |
| Teens and adults | 800 | 700 | 560 | 490 |

Of the 420 male teens in Fantasy, 350 are in Shonen and 70 are in another genre. The 350 also appear in the Shonen total. Adding the two columns would count them twice.

A publisher needs at most 2 genders × 4 age groups × 6 genres × 24 topics = 1,152 groups. A male teen query checks at most 144, Shonen narrows it to 24, Fantasy alone to 6, and both to 1.

An active title has one genre, so it needs only 8 or 16 demographic counters per breakdown for one or two topics. Keep publisher attribution separately. Sum titles for follows and use publisher groups for publisher fans.

## Launches, gains and losses

- **Chapter one.** Draw 10% of publisher fans in the matching genre and age group and 2% from other genres. Following another title never creates an extra publisher fan.
- **Active series.** [Popularity](Manga.md#popularity) drives the acquisition rate. Quality can affect both popularity and fan losses.
- **Inactive audiences.** Lose 1% per month in each genre and age group with no active series.
- **Series endings.** Apply the [loss for the final status](#tracking-publisher-fans-by-title) once.
- **Legend penalty.** Below quality 70, subtract the fans the copies sold would have attracted from both the series and publisher.
- **Other changes.** Difficulty, events, awards, campaigns, prestige and trends affect fan totals. [Sales](Sales.md#base-purchases-per-release) calculates purchases separately.

### Market saturation

Use current popularity, including [award gains](Awards.md#popularity-at-the-ceremony). The maximum conversion rate is **2% per release** for testing.

1. Set the audience ceiling to 130% of the genre audience in the target age group, including crossover readers.
2. Subtract the current series fan count from that ceiling. Use zero if the result is negative.
3. Calculate base new fans = remaining audience × (popularity ÷ 100) × 0.02.
4. Apply relevant fan gain modifiers, including any active four-week award bonus. Limit final gains to the remaining audience. A smaller market alone never removes existing fans.

For example, with a ceiling of 100,000 and 25,000 current fans, 75,000 readers remain. Popularity of 80 converts 1.6% of them into 1,200 new fans before modifiers. At 90,000 current fans, the same popularity attracts 160.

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

For example, at series quality 85, a release that gains 1,000 fans adds 300 to the mangaka's personal following. All 1,000 remain series fans. This calculation leaves publisher fans unchanged. The mangaka keeps their following across series and publishers. [Contracts](Contracts.md#what-the-creator-requests) uses this personal total to determine the fan tier.

## Publisher fan conversion

The last chapter of every completed arc earns **both** conversions, even when it ends the series.

1. **Chapter conversion.** Apply the chapter rate to new series fans gained from this release. Use the individual chapter score even when it differs from the series average.
2. **Arc completion.** Track all new series fans gained during the current arc, including those from its final chapter. When the arc ends, multiply that total by the bonus rate for the completed arc's quality. Award the bonus once and start the next arc's count at zero. The chapter conversion still counts in full. An unfinished arc earns no completion bonus.
3. **Attribution.** Credit both gains to the originating series. Use the remaining contribution to calculate any cancellation or discontinuation loss.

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

## Tracking publisher fans by title

Track groups from the first release. Use aggregate counts without individual profiles.

- **Series fans.** Allocate new followers to groups once. Keep the groups of readers drawn from an existing audience. Readers who already follow the publisher can follow the series without earning the publisher another fan.
- **Publisher conversions.** Calculate the chapter conversion and completed arc bonus separately. Apply each once. The closing chapter counts toward both. Allocate proportionally across eligible groups and distribute rounding remainders so each total is preserved.
- **Source tracking.** Within each publisher group, record the contribution from each active title separately from starting and independent gains. A new conversion raises the group and its source count by the same amount. Reduce both when fans leave.
- **Ending a series.** Apply the loss once to the remaining publisher contribution from that title. Allocate it proportionally among its groups, preserving whole totals. Leave other titles, independent publisher fans, series readership records and the creator's following untouched.

| Final status | Share lost | Lost from 1,000 credited fans | Retained |
| --- | ---: | ---: | ---: |
| Completed | 0% | 0 | 1,000 |
| Canceled | 70% | 700 | 300 |
| Discontinued | 30% | 300 | 700 |

For example, a Shonen chapter scoring 85 attracts 1,000 eligible new fans, including 400 male teens who favor Fantasy. At 10% conversion the publisher gains 100 fans, including 40 in that same group. The title still gained 1,000 series fans. The 40 are part of the 100.

### Archiving a title

While a title is active, keep a running count of lifetime series fans gained. Count each positive series gain once. Losses affect the current following but do not reduce this historical total. Publisher and creator conversions do not add to it.

For Completed, Canceled and Discontinued titles, finalize once in this order.

1. Settle any final chapter and completed arc conversions. Apply the ending penalty once to the remaining publisher fans credited to this title.
2. Leave retained fans in their current publisher groups. Merge their source counts into a shared balance for archived titles without adding those fans again. Preserve any annual totals needed for awards separately.
3. Save only one integer for this title's fan data, the lifetime series fans generated. Release its demographic counters, publisher attribution and arc counters. Remove any per-title attribution from the publisher as well. Never regenerate these counters on load.

Archived titles show lifetime fan gains only. Detailed audience filters remain available for active series and the publisher. Aggregate counts track gains, so a reader who leaves and returns can contribute more than once.

## Reader market

Use completed age to group readers as children (0–12), teens (13–20), adults (21–64) or elderly (65+). Split each by gender for eight [event groups](Events.md#dynamic-research-and-readership-events). A 20-year-old Seinen reader counts as a teen even though the genre targets men aged 18–40.

**Historical estimates for testing.** These older shares split only teens by gender and omit a separate elderly group. Use them as a reference pending a full eight-group allocation. The rounded percentages and population estimates use different age bands and need not match exactly.

| Year | Kids | Teen boys | Teen girls | Adults |
| --- | --- | --- | --- | --- |
| 1980 | 20% | 29% | 17% | 34% |
| 1990 | 15% | 21% | 12% | 52% |
| 2000 | 11% | 16% | 9% | 64% |
| 2010 | 10% | 15% | 8% | 67% |
| 2020 | 7% | 10% | 5% | 78% |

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

## Open questions

**66A.** What proportions should divide each decade’s market into all eight demographic groups, including elderly readers?

**66B.** Which audience should the launch draw and 130% ceiling use when genre targets cut across age groups, such as Shonen ages 8–17 versus fans aged 0–12 and 13–20?

**66C.** When a Legend publishes a chapter below 70, what fan gain should become a loss? Casual purchases do not automatically create fans.
