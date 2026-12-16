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

## Additional balance experiments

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

## Ordinary renewal after an ending notice

After the prototype, consider letting the publisher offer an ordinary contract to continue the series when a mangaka announces the ending. Decide how the creator responds and when another notice can occur. The prototype starts the [Conclusion arc automatically](Contracts.md#automatic-conclusion-arc).

## Founder on the office map

After the prototype, consider showing the founder as a character in the [office](Offices.md). Revisit whether the founder needs a workstation if this feature is added.

## Alternative prestige system

Keep the step ladder as a fallback to the [annual ranking prototype](Prestige%20and%20Progression.md#prestige-ladder). Start each year at zero and rank publishers within each tier. Pair the top 10% of the lower tier with the bottom 10% of the adjacent higher tier, considering at least one pair when both tiers have publishers. Swap only when the lower-tier publisher scores more. Limit movement to one tier per year.

Consider letting players adjust the annual ranking percentages at setup. Keep the default split for the prototype.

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

After the first decade, tutorial and demo are playable, let players choose among twelve responsibilities for each senior editor. Resolve delegated choices automatically. Pause for decisions the player retains. The [prototype founder](Editors.md#working-relations) makes all such decisions.

| Area | Responsibilities |
| --- | --- |
| Scouting | Set scouting preferences. Accept or reject pitches. |
| Contracts | Negotiate and sign contracts. Renew contracts. Approve mangaka raises. |
| Series | Select story arcs. Handle manga-related events. Cancel ongoing manga. |
| Staffing | Assign editors to manga. Manage workloads. Hire editors. Fire editors. |

## Open questions

22. When should anime offers start, what should studios pay, how long should benefits last, can a poor adaptation hurt sales, and how often should its award run?
23. Should Marketing manage award campaigns and Events handle scandals? What should they cost, how much can they sway voting, and can rivals participate?
24. Should difficulty change rival bids, poaching, release delays or prestige rankings, and how should those changes interact with rival styles?
