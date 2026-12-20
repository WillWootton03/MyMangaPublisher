# Ideas for Development

Review these proposals after the prototype, tutorial and demo unless the [roadmap](Prototype.md#roadmap) schedules them earlier. Tables include current rules for comparison only.

## Anime adaptations

A hit manga can get an anime, which boosts its sales and fans.

- An anime studio approaches the publisher about a popular series.
- An airing anime boosts the manga's sales and new fans, and likely the publisher's fans too.
- Consider Best Anime Adaptation as a separate decade award.

## Award campaigns and scandals

Ways to sway the yearly awards, which for now come only from the year's work.

- A publisher could pay to promote a series or mangaka for a small score bonus.
- A scandal could lower a nominee’s score or disqualify the nominee.

## More things that change with difficulty

The [current difficulty presets](Settings.md#difficulty-presets) cover the starting loan, costs, borrowing, sales, fan gains, research output, stress and skill XP. Future versions could vary rival aggression and release delays.

- Test rival bids and poaching at 1.25 times the Normal frequency on Hard and 0.75 times on Easy.

### Rival difficulty options

**Future experiments beyond production.** The [prototype supports rival production overrides](Settings.md#rival-production-difficulty). Other rival difficulty fields remain at Normal. Keep world generation and the separate bidding-frequency experiment independent.

| Option | How rival modifiers work |
| --- | --- |
| B — Shared | Give rivals the same effective multipliers as the player, including custom overrides. |
| C — Inverse | Mirror each multiplier around ×1.00. For these tests, rival multiplier = 2 − player multiplier. |
| Custom AI | Extend independent rival multipliers to sales, fan growth, research and expenses, starting from Normal. Show the resulting player and AI values together. |

| Hard example | Player | A · Normal AI | B · Shared | C · Inverse |
| --- | ---: | ---: | ---: | ---: |
| Copies sold | ×0.75 | ×1.00 | ×0.75 | ×1.25 |
| New fans | ×0.75 | ×1.00 | ×0.75 | ×1.25 |
| Mangaka contract costs | ×1.25 | ×1.00 | ×1.25 | ×0.75 |
| Weekly office rent | ×1.25 | ×1.00 | ×1.25 | ×0.75 |

On Easy, player sales of ×1.25 would give rivals ×0.75 under C. Compare one option at a time. Apply each modifier once. Use inversion only for multipliers. Counts, fixed amounts and loan terms need separate rules. Check extreme custom inputs before combining them with C, since ×2.00 would mirror to zero.

## Monthly income and expenses

**Future experiment.** Compare [weekly cash flow](Finances%20and%20Economy.md#ledger-and-starting-cash) with settling the publisher’s accounts at the end of each four-week month.

**Closing cash = opening cash + monthly cash inflows − monthly cash outflows.**

Record each release and expense once when it occurs. In the monthly experiment, apply the combined cash change once at month-end. Include loans and repayments in cash flow and keep [operating profit](Finances%20and%20Economy.md#monthly-operating-profit) separate. Test how delayed settlement affects spending, borrowing and the four-week bankruptcy warning. Keep fan gains tied to publication.

The prototype settles cash weekly. Its monthly report summarizes transactions already posted.

## AI publisher loans

AI publishers could take bank loans like the player. For the prototype they never do. They run on their budget ([Finances and Economy](Finances%20and%20Economy.md)).

## Deferred game modes and markets

Sandbox could allow open-ended play, selectable starting cash, rival count and starting year, with no tutorial, family debt or bailout. For late starts, earlier historical titles would already exist. International publishing remains a possible expansion. The current Campaign stays in Japan.

## Ten contribution ticks per week

**Future experiment only.** The [prototype](Research.md#immediate-completion) uses a flat weekly rate. For a later test, give each character ten opportunities to contribute points per game week. Use the same schedule for other point-producing work if the research trial feels right.

Multiply both requirements and the matching weekly point output by 10. Spread the scaled output over ten ticks. An uninterrupted week preserves the original completion time. Only a missed tick slows progress.

| Example | Project cost | Points per successful tick | Successful ticks | Weekly output |
| --- | ---: | ---: | ---: | ---: |
| Current rate | 100 RP | — | — | 7 RP |
| All ticks worked | 1,000 RP | 7 RP | 10 | 70 RP |
| Two ticks missed | 1,000 RP | 7 RP | 8 | 56 RP |

A proposed Slow trait could limit a character to eight contributions a week. Low mood could lead to a water break or rest that costs two ticks. Show why the character stopped contributing. Test whether missed ticks should replace the existing mood productivity modifier to avoid penalizing the same cause twice.

Scale related point thresholds or convert back to the original units for XP, reports and other systems. Compare completion times, XP, missed pitch deadlines and processing time against the flat-rate prototype before adopting the change.

## Four-week market trend estimates

**Future balance test.** Keep the permanent [Market Trend Analysis unlock](Research.md#annual-market-trend-research). Test a four-week annual research room assignment in place of the prototype’s 800 RP completion requirement. Even one researcher with Research skill 1 can finish the report. Always use the full four weeks. Extra staff improve accuracy.

1. Sum the team’s RP output over four weeks. Use 1,000 RP as the reference for full accuracy. There is no minimum RP requirement.
2. Set accuracy A = min(1, RP generated ÷ 1,000). For each genre with true current market share S, the estimate can range from A × S to (2 − A) × S.
3. Draw one estimate uniformly inside each range and save it with the annual report. Reopening the report preserves the estimate. Keep the underlying market and trend bonuses unchanged.

| Four-week output | Accuracy | Range relative to actual share | Example if actual share is 20% |
| ---: | ---: | ---: | ---: |
| 4 RP | 0.4% | 0.4%–199.6% | 0.08%–39.92% |
| 300 RP | 30% | 30%–170% | 6%–34% |
| 500 RP | 50% | 50%–150% | 10%–30% |
| 800 RP | 80% | 80%–120% | 16%–24% |
| 1,000 RP or more | 100% | 100% | 20% |

At 300 RP a genre with a true 20% share might appear as 27%. Show the sampled estimate only. Showing both exact bounds would reveal the true share at their midpoint. Test whether low-skill reports are too useful or too noisy. Independent estimates may sum to more or less than 100%, so label them as estimates.

## Additional balance experiments

**Optional rival work schedules.** Test whether an editor’s personality, the mangaka’s moods and stress, and recent chapter quality should influence a weekly choice between production, recovery and a break. Compare quality and burnout against the [current weekly calculation](Publishers.md#rival-series-simulation) using the same seed and assignments. Keep the decision at weekly close and use the separate rival random stream.

**Rival pitch selection.** If rivals regularly publish weak titles from pitches the player declined, try [Option C in Editors](Editors.md#declined-pitches). Keep the scouting rules unchanged when comparing it with Option A.

Consider extending bankruptcy beyond prestige 1 for AI rivals, adding topic or demographic trends, and testing whether a trending genre should draw readers away from other genres.

### Mood-based event probabilities

**7B · Option C, future test.** Use employee mood to set the probability of a positive outcome for an independent editor or marketer event. For a research project, use the mean mood of its contributing researchers. Higher mood would favour a positive result. The negative probability is the remainder. Choose the mood curve when testing this idea.

Compare with [A (50/50) and B (60/40)](Events.md#independent-staff-and-project-outcomes). Keep the weekly triggers, three-event limit and series weights unchanged. Check whether negative outcomes become too frequent for low-mood teams, especially in marketing.

## Employee pool scaling

**Current choice (A).** Keep the [monthly scan](Employees.md#tracking-unemployment). Review it at 500 or more employees or when adding five or six employee types. Count people across all shared pools once, even if several publishers recruit from them.

**When to consider option B.** Use the Unity Profiler to time the monthly scan separately from creating replacement employees. Compare typical months with months when many candidates expire together. Consider a hash map if checking records causes a measurable slowdown. A larger pool alone does not require a switch.

### Estimated checks for option A

| Total employees | Per month | Per year | 50-year Campaign |
| --- | ---: | ---: | ---: |
| 200 | 200 | 2,400 | 120,000 |
| 300 | 300 | 3,600 | 180,000 |
| 500 | 500 | 6,000 | 300,000 |
| 1,000 | 1,000 | 12,000 | 600,000 |
| 10,000 | 10,000 | 120,000 | 6,000,000 |

These estimates assume a constant population and 600 monthly scans. They exclude replacement generation. Measure actual timings in Unity.

### Comparing the two approaches

| Consideration | A. Monthly scan | B. Hash map by due month |
| --- | --- | --- |
| Monthly checks | Every employee | Entries due this month |
| Implementation | One pass through the pools | Maintain lists of employee IDs by month |
| Extra memory | Unemployment dates | Dates plus a schedule of IDs |
| Hiring and rehiring | Update employment status and date | Remove or skip outdated entries |
| Save and load | Save employment records | Rebuild the schedule from saved records |
| Large pools | Checks grow with total staff | Checks grow with the number due that month |

### Option B example schedule

Use a year and month together as the key. Schedule each candidate for 12 months after leaving a job or, if never employed, after creation.

| Due month | Example employee IDs |
| --- | --- |
| January 1982 | 12, 47, 82 |
| February 1982 | 15, 19, 56, 92 |
| March 1982 | 23, 38 |
| April 1982 | 41, 72, 81 |

In January 1982, check only IDs 12, 47 and 82. Skip anyone who has since been hired or whose unemployment period restarted. Schedule each new unemployment period separately.

### Rehire example for either approach

| Month | Event | Result |
| --- | --- | --- |
| December 1980 | Employee leaves a job | Replacement due December 1981 |
| March 1981 | Hired again | Old deadline no longer applies |
| November 1981 | Leaves the new job | Replacement due November 1982 |
| December 1981 | Original deadline passes | Keep the candidate after just one month unemployed |
| November 1982 | 12 months since leaving | Replace only if still continuously unemployed |

## Dynamic topic allocation

For two-topic manga, test weighting new fans by the existing audience for each topic. For example, if Fantasy and Horror have 650 and 350 interested readers in the target audience, split 1,000 new fans into 650 and 350. Compare this with the [prototype allocation](Fans.md#allocating-new-series-fans) of 700 and 300. Check whether popular topics become too dominant or niche topics struggle to attract their first readers.

## Wider mangaka starting ranges

Keep this earlier table for comparison with the [prototype ranges](Mangaka.md#skills-and-passions). Use the same random passion assignments and inclusive uniform rolls in both tests. Compare the spread of starting quality and the frequency of exceptional debut chapters.

| Prestige | Burning Passion | Passion | Neutral (each) | Dislike | Hate |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 20 | 15 | 10 | 5 | 0 |
| 2 | 20–40 | 20–40 | 10–20 | 5 | 0 |
| 3 | 40–60 | 40–60 | 20–40 | 0–20 | 0–20 |
| 4 | 60–80 | 60–80 | 40–60 | 20–40 | 20–40 |
| 5 | 80–100 | 80–90 | 60–80 | 40–60 | 40–60 |

### Earlier sample rolls

| Prestige | Band | Burning | Passion | Neutral | Neutral | Dislike | Hate | Avg skill |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | fixed | 20 | 15 | 10 | 10 | 5 | 0 | 10 |
| 2 | 20-40 | 36 | 27 | 14 | 10 | 5 | 0 | 15 |
| 3 | 40-60 | 55 | 46 | 33 | 24 | 14 | 6 | 30 |
| 4 | 60-80 | 74 | 63 | 52 | 45 | 33 | 24 | 49 |
| 5 | 80-100 | 94 | 85 | 71 | 66 | 52 | 43 | 69 |

## Mangaka tier distribution and starting genre experience

The prototype now uses [weighted generation tiers](Mangaka.md#generation-tiers) and [starting expertise by genre preference](Mangaka.md#starting-genre-expertise). The two Medium balancing flags there retain the alternative distributions and the preferred-genre-only option. Compare the current starting levels with the publication history idea below.

## Mangaka moods and stress during production

### Proposed weekly tick allocation

The [calendar](Calendar%20and%20Simulation.md#period-processors), [editor budgets](Editors.md#skills), [weekly presets](Mangaka.md#pace-stress-and-moods), [chapter scoring](Chapter%20Quality.md) and [Settings](Settings.md#chapter-quality-and-xp) now own the test rules. The [ten-tick research experiment](#ten-contribution-ticks-per-week) remains a separate future idea.

**Comparison options only.** For production, compare editor genre expertise ±20% with ±10%. For mood effectiveness compare the 25% baseline with a 5% floor or a 50% baseline. For scoring compare linear and curves A and C with B. For output quality 0, 60, 80, 90, 95 and 100, input percentages are 0, 30, 50, 65, 80, 100 for A and 0, 15, 35, 55, 75, 100 for C. Compare weekly, biweekly and monthly targets of 120/240/480 or 180/300/480 against 150/270/480. One-shots use monthly targets.

### Popularity decline by mangaka tier

The [Manga popularity rules](Manga.md#base-popularity-curve-for-playtesting) now own the test cutoffs. Compare the same title at adjacent tier boundaries.

### Earlier mood playtest and alternatives

An earlier test at zero stress moved chapter quality from roughly 50 to 70 when all mood controls went from 50 to 100. This predates the new curve. Keep it as historical context only.

Give players ways to influence [moods and stress](Mangaka.md#pace-stress-and-moods) through ordinary publishing decisions. Show the cause of each change and a practical way to recover.

| Value | Changes to test |
| --- | --- |
| Inspiration | Reward preferred genres and well-matched arcs. Test a decline when the mangaka works in a disliked genre. |
| Motivation | Compare a chapter’s reception with expectations. Test gains after strong releases and losses after weak ones. Include sales and pay once available. |
| Future starting skill | Consider a use for the reserved value after the two active moods are balanced. |
| Stress | Show the cost of the selected schedule and how reducing pace or resting changes recovery. Compare full and split work budgets. |

Test recovery from a disappointing release before the tutorial. Keep passive drift toward 50 as a future alternative. See the [test plan](Prototype.md#mangaka-moods-and-stress).

## Production size and audience reach

**Shelved for future consideration.** Exclude production sizes, their point requirements, research unlocks and reach multipliers from the prototype. The following is the previous 2A proposal in case the idea is revisited.

**Archived Option A.** Apply production size once to the unrounded [copies sold](Sales.md#copies-and-revenue) and once to the unrounded [new series fan gains](Fans.md#market-saturation) after the other release multipliers. Preserve the existing audience ceiling for fans and round once. Leave existing followers and the initial follower draw unchanged. Revenue uses the resulting copies, so it gets no second size multiplier.

| Production size | Prestige for access | Copies and new fans |
| --- | --- | ---: |
| Very Small | 1, available at start | ×0.20 |
| Small | 2, research | ×0.50 |
| Medium | 3, research | ×1.00 |
| Large | 4, research | ×1.50 |
| Very Large | 5, research | ×2.00 |

Give smaller productions lower chapter point requirements and more quality per point so a new team can publish weekly and gain experience. The minimum points, quality targets and consequences of missing the minimum remain open.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Very Large at ×2 combined with a monthly or one-shot release at ×3 yields ×6 before other bonuses and fan saturation. Compare weekly and four-week totals, purchases per existing fan and time to saturation. Test first at equal quality and popularity, then at equal production points.

## New-game settings and market growth

Make every independent [setting](Settings.md) editable when creating a new game. Include opening fans, reader counts and splits, purchase rates, loss curves and format pricing. Validate combinations, preview dependent values and save the chosen configuration and seed. Keep totals calculated from their inputs.

**Future market option.** Explore growth driven by purchases in the previous year. For example, test 15 million annual copies against a 10 million reader market. Repeat purchases do not identify new people, so compare against [fixed decade totals](Fans.md#reader-market) before choosing a growth rate. Keep the historical market available.

## Magazine and public releases

The active [format rules](Sales.md#publication-format) now use magazines at $0.50 with +15% series fans and standalone chapters at $1.00. A magazine lets the player test an unproven pairing before switching to self-publishing.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Alternatives only.** Test +25% if magazines see little use. With 3,000 projected new fans and enough eligible buyers, +15% gives 3,450 and +25% gives 3,750. Test prestige 3 instead of prestige 2 if early self-publishing dominates. Keep timing, audience and quality constant when comparing.

### In-house and contracted printing

**Future development.** For standalone chapters, let the publisher print in-house or negotiate a print run with an outside printer. The contract specifies quantity, an upfront fee and a percentage of gross sales revenue. Leave the fee and percentage negotiable.

Limit actual copies sold to the lesser of demand and available printed copies. With 100,000 printed and demand of 89,200, sell 89,200 and leave 10,800 unsold. Calculate the printer's share only on copies sold. Charge the upfront fee once when ordering. Decide later how to handle unsold stock.

## Past manga for established mangaka

After prototyping, consider generating previous titles for some mangaka at game start. Derive their starting genre experience from that publication history. Keep debut mangaka without prior publications. Leave generated back catalogs out of the prototype.

## Variable Conclusion length

If the [fixed 10% Conclusion](Manga.md#hidden-story-length-and-ending-notice) feels too predictable, test Option C with a single 5–10% draw. Compare pacing and how easily players can infer the hidden target.

## Ordinary renewal after an ending notice

After the prototype, consider letting the publisher offer an ordinary contract to continue the series when a mangaka announces the ending. Decide how the mangaka responds and when another notice can occur. At expiry the prototype offers only [Continue with the Conclusion or Discontinue](Contracts.md#conclusion-arc-coverage).

## Office floor navigation

- **Recent floors.** If [profiling](Performance.md#office-floor-switching) warrants it, keep visuals for the three most recently visited floors, including the current floor. Evict the least recently used visuals on the fourth distinct visit. Retain every floor’s layout, purchases, history and simulation data. Compare memory savings against the cost of returning to an evicted floor.
- **Direct floor entry.** Let the player edit the floor number on the stair control and press Enter to jump directly from floor 1 to floor 8, for example. Validate the destination against the building’s floor count and retain the same furniture transfer rules.

## Building inventory

After the prototype, let the player keep furnishings in the build menu when moving instead of [automatically selling everything](Offices.md#moving-buildings). Preserve each stored item’s model and purchase price. Count it once toward owned resale value and exclude it from room functionality until placed again.

## Compact 2 × 2 dining set

Try shrinking the [dining table](Offices.md#dining-tables-and-chairs) horizontally and tucking all four chairs inside the original four tiles. Keep one chair per side and one centered tabletop accessory. Compare the chair spacing, leg clearance, selection and staff access on round and rectangular tables with the current layout, which reserves an extra row for each occupied side.

## Room size and staffing

After testing [workstation capacity](Offices.md#rooms), consider a maximum worker count based on room area. Use the lower of the room’s size limit and the number of complete workstations. Leave the tile thresholds for later testing.

## Founder on the office map

After the prototype, consider showing the founder as a character in the [office](Offices.md). Revisit whether the founder needs a workstation if this feature is added.

## Company history menu

**Deferred.** Compare completed Campaign years side by side. Show absolute changes and percentages when the earlier value is positive.

| Measure | What the player can compare |
| --- | --- |
| Publisher fans | Year-end fan total and growth or decline since the previous year |
| Sales | Annual copies sold and sales revenue |
| Manga contracts | New contracts signed during the year and active contracts at year-end |
| Company size | Year-end employee count, editing teams and office tier |

Archive one summary per year in a future build. The prototype needs only [last year’s fan total](Prestige%20and%20Progression.md#annual-fan-points) for prestige.

## Alternative prestige system

Keep the step ladder as a fallback to the [annual ranking prototype](Prestige%20and%20Progression.md#prestige-ladder). Start each year at zero and rank publishers within each tier. Pair the top 10% of the lower tier with the bottom 10% of the adjacent higher tier, considering at least one pair when both tiers have publishers. Swap only when the lower-tier publisher scores more. Limit movement to one tier per year.

Consider letting players adjust the annual ranking percentages at setup. Keep the default split for the prototype.

## Preferred publisher prestige

If specialists qualify for higher tiers too often, test the average of the three highest current skills (C) using the [existing prestige thresholds](Mangaka.md#preferred-publisher-prestige). Compare the number of eligible publishers per mangaka against the prototype’s highest-skill rule (A).

## Editor introductions

**Option C for future testing.** Let a successful editor introduction establish a [mangaka–publisher relation](Relationships.md#starting-values-and-limits) before the first contract. Test whether this gives the player a practical way to pursue unfamiliar mangaka while keeping pitches the main source of new talent. The prototype requires a signed contract.

## Top 50 recruitment shortlist

Future option C. Let the player register interest in a mangaka at any time and receive a notification when the final 10% of their contract begins. Allow advance negotiations during that window for work starting after expiry. The prototype keeps [recruitment](Publishers.md#top-50-and-recruitment) closed until the mangaka is free.

## Editor quality ceilings

Keep these alternatives for later testing if the [prototype modifier](Chapter%20Quality.md#modifiers-and-diminishing-returns) gives weak editors too little influence. Compare the same talented mangaka under different editors and check whether excellent chapters remain achievable.

- **Option B, hard ceiling.** Limit final chapter quality to 75 + 0.25 × editor genre expertise. At skill 20 the ceiling is 80. At skill 80 it is 95.
- **Option C, soft ceiling.** Keep quality up to the threshold and apply diminishing returns only to the excess. Tune the threshold and reduction rate in playtesting.

## Skill targets and annual totals

Consider this alternative after testing the [70/30 specialist scores](Chapter%20Quality.md#art-and-characters-scores). It would measure the work produced in each skill independently of the XP distributed to the mangaka.

1. For each genre and release cycle, set a target for each of the six skills. One possible starting point is the cycle maximum multiplied by the genre weight. A weekly Shonen chapter has a 150-point target. Story and Characters would each target 60, Worldbuilding and Art 11.25 each, and Paneling and Dialogue 3.75 each.
2. Calculate actual contributions independently for each skill. For example, test evaluating each skill on the points curve with the chapter’s production conditions, then weighting the credited result by that skill’s genre share. Splitting the same combined result by those weights would give every skill an identical percentage of its target.
3. Score a skill as 100 × earned points divided by its target, capped at 100. Earning 9 of 11.25 Art points gives 80. Decide in testing whether all six targets must be met for overall quality 100.
4. Add earned points and available targets to annual totals for both the title and its mangaka at release. A mangaka’s totals span all their titles that year. Keep Art, Story and the other four skills separate. Compare raw totals, which reward volume, with the percentage of available points earned, which accounts for different chapter counts, genres and schedules. Test both on weekly and monthly series before changing awards.

## Randomized compatibility tables

Three independent future options for [Story Arcs](Story%20Arcs.md#fit-tables). Keep the authored tables for the prototype. For each enabled option, draw Good, neutral or Poor once per eligible cell at world creation. Save the resulting tables for that campaign. Keep N/A combinations unavailable and preserve the existing scoring and two-topic rules.

1. **Genre and topic.** Randomize how each genre fits each allowed topic. For example, Fantasy could fit Shonen differently in another campaign.
2. **Genre and base arc.** Randomize how each of the six regular base arcs fits each genre, such as Tournament with Josei. Keep the base arc’s topic ratings independent.
3. **Genre-specific arcs.** Randomize the allowed topic ratings for the twelve genre-exclusive arcs separately, such as Power Awakening with Fantasy. Preserve each arc’s owning genre, automatic Good genre match and research order.

## Dedicated One-Shot arc

After testing the [prototype one-shot rules](Story%20Arcs.md#length-and-selection), consider a dedicated One-Shot arc type with its own genre and topic compatibility ratings. Compare the resulting quality and serialization eligibility against the current Beginning arc calculation.

## Editor–mangaka relation and XP

**Prototype A.** Use the [collaboration formula](Relationships.md#editormangaka-relation-and-xp) only for work this pair does together. Each relation point adds 0.2% to both partners’ eligible XP. At relation 50, 100 XP × (1 + 0.002 × 50) gives 110 for either partner. Keep fractions. Morale affects how quickly the relation grows.

**Alternatives for later testing.** Select only one model at a time. B gives unfamiliar pairs a penalty, with a percentage change of 0.4 × R − 10. C rewards long partnerships with a percentage change of 0.005 × R².

| Relation | A · Linear (prototype) | B · Initial unfamiliarity | C · Accelerating growth |
| ---: | ---: | ---: | ---: |
| 0 | 0% | -10% | 0% |
| 10 | +2% | -6% | +0.5% |
| 20 | +4% | -2% | +2% |
| 30 | +6% | +2% | +4.5% |
| 40 | +8% | +6% | +8% |
| 50 | +10% | +10% | +12.5% |
| 60 | +12% | +14% | +18% |
| 70 | +14% | +18% | +24.5% |
| 80 | +16% | +22% | +32% |
| 90 | +18% | +26% | +40.5% |
| 100 | +20% | +30% | +50% |

Compare both alternatives against [the prototype](Relationships.md) using the same editor and mangaka over a year of releases.

## Sales history and all-time rankings

For the [all-time ranking test](Sales.md#all-time-manga-and-chapter-rankings), keep the [prototype’s annual Top 50](Sales.md#top-50-rankings) independent of all-time rankings. See [storage and query measurements](Performance.md#sales-storage-and-ranking-comparison).

For an all-time leaderboard, add a 64-bit lifetime copy counter to each title and a decimal lifetime revenue total if needed. Use existing lifetime fan gains, chapter score sum and published count. Rank **titles** by copies, fan gains or average quality. Keep final values for closed titles. Historical revenue must sum actual release prices.

If players need individual chapter breakdowns, test one chronological list of `(newSeriesFans, copiesSold)` value tuples on each manga. Use the same chapter index as the byte score archive. An alternative central dictionary maps manga GUIDs to lists for every title or to compact arrays only after closure. Keep only one owner per history. A completed-only dictionary still needs a source for active titles. Store actual revenue or the price era too if historical dollar amounts are needed. Neither the optional list nor the leaderboard replaces the monthly and weekly windows.

### Top 100 implementation notes

- Keep up to 100 distinct manga per list, best first. Six genre lists by lifetime copies plus overall copies, lifetime fans and mean chapter quality make nine. Revenue would be a tenth. Use a deterministic title ID tiebreak in this experiment.
- On a release, update the title totals once. Check just its genre list and the affected overall lists. Before a list fills, any newcomer qualifies. Once full, read slot 100 directly as the cutoff. The last row already holds the score and tie key.
- For an unranked title below the cutoff, do nothing. For one that qualifies, find its position by binary search, shift at most 99 entries and evict the last if full. Reposition a ranked title using its old key. Never duplicate it or evict an unrelated title on a simple update.
- Cumulative copies and lifetime fan gains can only rise. Average quality can fall. If a ranked title falls below the old full-list cutoff, mark that list stale. Rebuild it once from all eligible title totals before the next read, so the previous number 101 can enter. No chapter scan is needed. Until that read, keep updating title totals.
- Rebuild manga lists from totals. Save chapter lists unless a full chapter archive supports rebuilding them. They do not control rival bids, awards or the calendar-year menu. The [18 prototype lists](Sales.md#all-time-manga-and-chapter-rankings) are active for testing. Extra revenue lists and the full chapter archive remain optional.

## Top 50 period selector

If the January reset makes early-year rankings less useful for scouting, test option C alongside the [calendar-year prototype](Sales.md#top-50-rankings). Offer a dropdown for rolling 12 months (default for this experiment), current calendar year, previous calendar year and all-time sales. Keep the six sort options available independently. Compare how easily players find established titles and recent releases in January.

## Senior editor delegation

After the first decade, tutorial and demo are playable, test [delegation by editing team](Teams.md#delegation). The team has eleven responsibilities and a separate vacancy auto-hiring switch. [Appointments](Teams.md#membership-and-appointments) open the existing settings for review.

**Optional Management requirements.** Test minimum Management scores for selected categories of delegated work. For example, assigning editors to titles could require less Management than hiring or dismissing staff. Keep decisions above the lead’s skill level with the player. Choose categories and thresholds during testing. This proposal concerns delegated tasks only. Creating a team and appointing a lead remain unrestricted by Management.

## Tutorial funding alternatives

The prototype uses the [one-time Mission 10 gift](Game%20Modes%20and%20Tutorial.md#first-one-shot-gift). Keep these alternatives for later testing if players frequently run out of money during Missions 12–14.

- **C. Pause the deadline.** Resume gameplay so the player can earn money while the Superhero research deadline stays frozen. Restart the countdown when the player can afford the required setup.
- **D. Cover the shortfall with a loan.** Offer a separate repayable tutorial loan for only the amount missing from required expenses.

## Open questions

22. When should anime offers start, what should studios pay, how long should benefits last, can a poor adaptation hurt sales, and how often should its award run?
23. Should Marketing manage award campaigns and Events handle scandals? What should they cost, how much can they sway voting, and can rivals participate?
24. Should difficulty change rival bids, poaching, release delays or prestige rankings, and how should those changes interact with rival styles?
