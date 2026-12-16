# Ideas for Development

Keep these proposals for review after the prototype, tutorial and demo. Where a table includes the current rule, it serves as a comparison for later tests.

## Anime adaptations

A hit manga can get an anime, which boosts its sales and fans.

- An anime studio approaches the publisher about a popular series.
- An airing anime boosts the manga's sales and new fans, and likely the publisher's fans too.
- Consider Best Anime Adaptation as a separate decade award.

## Award campaigns and scandals

Ways to sway the yearly awards, which for now come only from the year's work.

- A publisher could pay to promote a series or creator for a small score bonus.
- A scandal could lower a nominee’s score or disqualify the nominee.

## More things that change with difficulty

Current difficulty settings cover starting cash, costs, loans, sales and fan gains. Future versions could vary rival aggression and release delays.

- Test rival bids and poaching at 1.25 times the Normal frequency on Hard and 0.75 times on Easy.

## AI publisher loans

AI publishers could take bank loans like the player. For the prototype they never do. They run on their budget ([Finances and Economy](Finances%20and%20Economy.md)).

## Deferred game modes and markets

Sandbox could allow open-ended play, selectable starting cash, rival count and starting year, with no tutorial, family debt or bailout. For late starts, earlier historical titles would already exist. International publishing remains a possible expansion. The current Campaign stays in Japan.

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

**Rival pitch selection.** If rivals regularly publish weak titles from pitches the player declined, try [Option C in Editors](Editors.md#declined-pitches). Keep the scouting rules unchanged when comparing it with Option A.

Consider extending bankruptcy beyond prestige 1 for AI rivals, adding topic or demographic trends, and testing whether a trending genre should draw readers away from other genres.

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

## Past manga for established mangaka

After prototyping, consider generating previous titles for some mangaka at game start. Derive their starting genre experience from that publication history. Keep debut mangaka without prior publications. Leave generated back catalogs out of the prototype.

## Variable Conclusion length

If the [fixed 10% Conclusion](Manga.md#hidden-story-length-and-ending-notice) feels too predictable, test Option C with a single 5–10% draw. Compare pacing and how easily players can infer the hidden target.

## Ordinary renewal after an ending notice

After the prototype, consider letting the publisher offer an ordinary contract to continue the series when a mangaka announces the ending. Decide how the creator responds and when another notice can occur. At expiry the prototype offers only [Continue with the Conclusion or Discontinue](Contracts.md#conclusion-arc-coverage).

## Room size and staffing

After testing [workstation capacity](Offices.md#rooms), consider a maximum worker count based on room area. Use the lower of the room’s size limit and the number of complete workstations. Leave the tile thresholds for later testing.

## Founder on the office map

After the prototype, consider showing the founder as a character in the [office](Offices.md). Revisit whether the founder needs a workstation if this feature is added.

## Company history menu

**Deferred until after prototyping.** Let the player revisit every completed year of the campaign. Show each year’s figures alongside the previous year, with increases and decreases in both numbers and percentages where meaningful.

| Measure | What the player can compare |
| --- | --- |
| Publisher fans | Year-end fan total and growth or decline since the previous year |
| Sales | Annual copies sold and sales revenue |
| Manga contracts | New contracts signed during the year and active contracts at year-end |
| Company size | Year-end employee count, editing teams and office tier |

A future implementation could archive one summary per year. The prototype keeps only [last year’s fan total](Prestige%20and%20Progression.md#annual-fan-points) for prestige scoring. No history menu or multi-year archive is required yet.

## Alternative prestige system

Keep the step ladder as a fallback to the [annual ranking prototype](Prestige%20and%20Progression.md#prestige-ladder). Start each year at zero and rank publishers within each tier. Pair the top 10% of the lower tier with the bottom 10% of the adjacent higher tier, considering at least one pair when both tiers have publishers. Swap only when the lower-tier publisher scores more. Limit movement to one tier per year.

Consider letting players adjust the annual ranking percentages at setup. Keep the default split for the prototype.

## Preferred publisher prestige

If specialists qualify for higher tiers too often, test the average of the three highest current skills (C) using the [existing prestige thresholds](Mangaka.md#preferred-publisher-prestige). Compare the number of eligible publishers per creator against the prototype’s highest-skill rule (A).

## Editor introductions

**Option C for future testing.** Let a successful editor introduction establish a [mangaka–publisher relation](Relationships.md#starting-values-and-limits) before the first contract. Test whether this gives the player a practical way to pursue unfamiliar creators while keeping pitches the main source of new talent. The prototype requires a signed contract.

## Top 50 recruitment shortlist

Future option C. Let the player register interest in a creator at any time and receive a notification when the final 10% of their contract begins. Allow advance negotiations during that window for work starting after expiry. The prototype keeps [recruitment](Publishers.md#top-50-and-recruitment) closed until the creator is free.

## Editor quality ceilings

Keep these alternatives for later testing if the [prototype modifier](Chapter%20Quality.md#modifiers-and-diminishing-returns) gives weak editors too little influence. Compare the same talented mangaka under different editors and check whether excellent chapters remain achievable.

- **Option B, hard ceiling.** Limit final chapter quality to 75 + 0.25 × effective editor skill. At skill 20 the ceiling is 80. At skill 80 it is 95.
- **Option C, soft ceiling.** Keep quality up to the threshold and apply diminishing returns only to the excess. Tune the threshold and reduction rate in playtesting.

## Skill targets and annual totals

Consider this alternative after testing the [70/30 specialist scores](Chapter%20Quality.md#art-and-characters-scores). It would measure the work produced in each skill independently of the XP distributed to the creator.

1. For each genre and release cycle, set a target for each of the six skills. One possible starting point is the cycle maximum multiplied by the genre weight. A weekly Shonen chapter has 110 available credited points. Story and Characters would each target 44, Worldbuilding and Art 8.25 each, and Paneling and Dialogue 2.75 each.
2. Calculate actual contributions independently for each skill. For example, test evaluating each skill on the points curve with the chapter’s production conditions, then weighting the credited result by that skill’s genre share. Splitting the same combined result by those weights would give every skill an identical percentage of its target.
3. Score a skill as 100 × earned points divided by its target, capped at 100. Earning 6.6 of 8.25 Art points gives 80. Decide in testing whether all six targets must be met for overall quality 100.
4. Add earned points and available targets to annual totals for both the title and its creator at release. A creator’s totals span all their titles that year. Keep Art, Story and the other four skills separate. Compare raw totals, which reward volume, with the percentage of available points earned, which accounts for different chapter counts, genres and schedules. Test both on weekly and monthly series before changing awards.

## Dedicated One-Shot arc

After testing the [prototype one-shot rules](Story%20Arcs.md#length-and-selection), consider a dedicated One-Shot arc type with its own genre and topic compatibility ratings. Compare the resulting quality and serialization eligibility against the current Beginning arc calculation.

## Editor–mangaka relation and XP

**Prototype A.** Both people gain 0.2% extra XP per point of editor–mangaka relation for work they do together. Multiply each eligible XP gain once by 1 + 0.002 × R, where R is this pair's relation. At 50, 100 base XP becomes 110 for each person earning that amount. Apply the bonus only to XP attributable to this pair. Keep fractional XP. Morale affects how fast the relation grows.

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

## Top 50 period selector

If the January reset makes early-year rankings less useful for scouting, test option C alongside the [calendar-year prototype](Sales.md#top-50-rankings). Offer a dropdown for rolling 12 months (default for this experiment), current calendar year, previous calendar year and all-time sales. Keep the six sort options available independently. Compare how easily players find established titles and recent releases in January.

## Senior editor delegation

After the first decade, tutorial and demo are playable, test [delegation by editing team](Teams.md#delegation). The twelve candidate responsibilities are listed there.

**Optional Management requirements.** Test minimum Management scores for selected categories of delegated work. For example, assigning editors to titles could require less Management than hiring or dismissing staff. Keep decisions above the lead’s skill level with the player. Choose categories and thresholds during testing. This proposal concerns delegated tasks only. Creating a team and appointing a lead remain unrestricted by Management.

## Tutorial funding alternatives

The prototype uses the [one-time Mission 10 gift](Game%20Modes%20and%20Tutorial.md#first-one-shot-gift). Keep these alternatives for later testing if players frequently run out of money during Missions 12–14.

- **C. Pause the deadline.** Resume gameplay so the player can earn money while the Superhero research deadline stays frozen. Restart the countdown when the player can afford the required setup.
- **D. Cover the shortfall with a loan.** Offer a separate repayable tutorial loan for only the amount missing from required expenses.

## Open questions

22. When should anime offers start, what should studios pay, how long should benefits last, can a poor adaptation hurt sales, and how often should its award run?
23. Should Marketing manage award campaigns and Events handle scandals? What should they cost, how much can they sway voting, and can rivals participate?
24. Should difficulty change rival bids, poaching, release delays or prestige rankings, and how should those changes interact with rival styles?
