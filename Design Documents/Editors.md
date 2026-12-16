# Editors

Editors scout new creators, assess pitches and guide each assigned series.

## Core rules

- [Employees](Employees.md) covers hiring, the shared pool, pay, levels, XP, needs, stress and traits. Editors have eight role skills plus separate genre expertise.
- Assign one editor per manga. One work slot covers one title.
- Any editor appointed to lead an [editing team](Teams.md#team-leadership) becomes its senior editor. Teams can operate without a lead.

## Working relations

The founder works off-map and manages editors directly in the prototype. The game pauses for pitches, contracts and events. [Relationships](Relationships.md) governs staff counteroffers and collaboration XP.

*After the prototype, the player can [delegate individual decisions](Teams.md#delegation) to an appointed team lead.*

## Pitches

The [scripted Superhero pitch](Game%20Modes%20and%20Tutorial.md#scripted-superhero-pitch) bypasses the monthly roll and known-topic filters once.

- **Frequency.** Roll once per editor per month. Chance = free manga slots ÷ total slots. With three slots, the chance is 100%, 67%, 33% or 0% as each fills. Overloaded editors have no free slots. Only select a creator after a successful roll. For rivals, subtract [reserved slots](Publishers.md#editor-slot-reservations) before rolling.
- **Quality.** After a successful roll, use [weighted pitch selection](#weighted-pitch-selection) to choose the single pitch the player sees. Scouting and Talent Scout leave the monthly odds unchanged.
- **Returning creators.** For each successful regular pitch, first check for a mangaka between series with an active time-period contract and stress below 20. Use a qualifying creator if available. Otherwise draw from the available mangaka pool. Becoming eligible does not generate an extra pitch. See [Mangaka](Mangaka.md).
- **Search filters.** Direct editors or senior editors toward a genre, topic, minimum skill or particular passion. The Top 50 gives you a separate route to established creators.
- **Pitch pool.** After a successful monthly roll, roll once for a known genre (80%) and independently for a known primary topic (70%). Known means unlocked by the publisher, including starting knowledge. Apply scouting preferences within each eligible pool. If a pool is empty, use the other eligible pool.
- **Overrides.** The two [research filters](Research.md#research-nodes) independently force known genres or known topics. Require both for the first tutorial pitch and all ordinary demo pitches.
- **Research deadlines.** From acceptance, allow two weeks for an unknown topic and four for an unknown genre. Both clocks start together. [Separate teams](Research.md#researchers) can work in parallel. Wait for all unlocks before publication. Missing either deadline triggers [contract cancellation](Contracts.md#renewals-rival-bids-and-cancellation).

With both pools available and no overrides, 100 successful pitches have the following expected mix.

| Genre | Primary topic | Share | Research needed |
| --- | --- | ---: | --- |
| Known | Known | 56% | None |
| Known | Unknown | 24% | Topic |
| Unknown | Known | 14% | Genre |
| Unknown | Unknown | 6% | Both |

### Weighted pitch selection

1. Choose the genre once and keep the primary topic’s known or unknown status fixed for this search. All candidates must satisfy those choices and the active filters. This preserves the probabilities above even when the editor compares several ideas.
2. Calculate **Effective Scouting = 0.70 × Scouting + 0.30 × expertise in the selected genre**. Use the unrounded value to determine how many ideas the editor can evaluate. Talent Scout adds two.
3. Compare eligible ideas by projected first-chapter quality. When a returning creator has priority, compare that creator’s ideas. Otherwise use available mangaka. If fewer ideas qualify than the limit, compare those available.
4. Present only the highest-rated pitch. The other ideas do not count as player rejections. Scouting adds no points to the published chapter or the creator’s skills. Generate the [private chapter target](Manga.md#hidden-story-length-and-ending-notice) only when the player accepts the pitch.

| Effective Scouting | Ideas evaluated | With Talent Scout |
| --- | ---: | ---: |
| Below 20 | 1 | 3 |
| 20 to below 40 | 2 | 4 |
| 40 to below 60 | 3 | 5 |
| 60 to below 80 | 4 | 6 |
| 80–100 | 5 | 7 |

For example, 80 Scouting and 90 Shonen expertise give 83 Effective Scouting. With Talent Scout, the editor compares up to seven Shonen ideas and presents one. The scripted Superhero pitch bypasses this comparison.

### Declined pitches

A pitch the player declines leaves their inbox. Apply the [pitch rejection penalty](Relationships.md#mangakapublisher-relation) once if the publisher has signed the creator before. A rival may pick it up if the creator is available and the projected first-chapter quality meets the rival’s minimum. Use Option A for prototype testing. A score equal to the minimum qualifies.

| Minimum projected first-chapter quality | Prestige 1 | Prestige 2 | Prestige 3 | Prestige 4 | Prestige 5 |
| --- | ---: | ---: | ---: | ---: | ---: |
| **A. Prototype** | 10 | 20 | 35 | 50 | 65 |
| C. Alternative for later testing | 20 | 35 | 50 | 65 | 80 |

*If rivals publish too many low-quality manga from declined pitches, test Option C in place of A. Compare the actual first-chapter scores and the number of titles rivals publish under each option.*

## Skills

Skills use the [employee progression rules](Employees.md#skills-and-levels).

| Skill | What it does |
| --- | --- |
| Scouting | Supplies 70% of Effective Scouting for pitch selection and forecasts. Genre expertise supplies 30%. |
| Story | Feedback on plot, pacing and characters. Contributes 35% of effective editor skill |
| Art Direction | Feedback on layouts and panels. Contributes 35% of effective editor skill |
| Scheduling | Reduces delays and deadline stress |
| Mentoring | How fast their mangaka grow |
| Morale | Reduces burnout and increases positive editor–mangaka relation gains by 0.5% per Morale point |
| Negotiation | Cheaper contracts, smaller raise demands and more accurate [pay and duration estimates](Contracts.md#estimate-accuracy). Maximum error falls from ±50% at skill 0 to zero at 100. |
| Management | Develops through work with editors and mangaka. A [future delegation option](Ideas%20for%20Development.md#senior-editor-delegation) would use this skill to unlock more demanding responsibilities. |

Each genre has a 1–100 expertise rating. It increases only when the editor publishes a chapter in that genre. It supplies the remaining 30% of [effective editor skill](Chapter%20Quality.md#modifiers-and-diminishing-returns).

## Scouting forecasts

The [Top 50](Publishers.md#top-50-and-recruitment) shows exact current skills in the prototype. The full game uses the same forecast method for scouting current skills in a title’s genre.

Use effective Scouting to estimate each hidden mangaka skill cap and proposed arc fit. Scouting affects precision only.

| Effective Scouting | Maximum error per endpoint | Widest range for a true rating of 60 |
| --- | --- | --- |
| 90 or more | 0 | 60 |
| 80 to under 90 | 5 | 55–65 |
| 70 to under 80 | 10 | 50–70 |
| 60 to under 70 | 15 | 45–75 |
| 50 to under 60 | 20 | 40–80 |
| 40 to under 50 | 25 | 35–85 |
| 30 to under 40 | 30 | 30–90 |
| 20 to under 30 | 35 | 25–95 |
| 10 to under 20 | 40 | 20–100 |
| Under 10 | 45 | 15–100 |

For a true rating T and maximum error E, roll the two endpoints independently. Both limits are inclusive.

- Lower endpoint ranges from max(minimum valid rating, T − E) to T. Use 0 for ratings that can reach zero and 1 for ratings starting at one.
- Upper endpoint ranges from T to min(100, T + E).

The range always includes T. If both endpoints match, display a single value. For a true rating of 60 and effective Scouting of 70, the lower endpoint can be 50–60 and the upper endpoint can be 60–70. Possible displays include 54–68, 60–66 and 52–60.

## Workload

One active manga uses one slot. [Overall level](Employees.md#skills-and-levels) gives 1 slot at levels 1–4, 2 at 5–14, 3 at 15–24 and 4 at 25–30. Workaholic lets a player’s editor handle one additional title without penalty. Overload lowers quality across all assigned series and raises weekly stress. Rival editors follow the standard limits except during [temporary overload after relegation](Publishers.md#temporary-overload-after-relegation).

## Traits

| Trait | Effect |
| --- | --- |
| Talent Scout | Evaluate two extra ideas for each successful regular pitch search. |
| Tough Love | Mangaka grow faster but get more stressed |
| Nurturer | Mangaka stress drops faster |
| Perfectionist | Higher quality, but chapters run late more often |
| Smooth Talker | Adds five percentage points to the Negotiation discount when signing. Estimate accuracy stays the same. |
| Lone Wolf | Works better on one manga, worse when sharing a team |

Editors can also roll [shared employee traits](Employees.md#shared-traits).

## Campaign start

Choose one of three randomly named editors. Each starts with five Editing skills at 10 and three at 30. For testing, cover all eight skills across the three candidates. Choose one skill at random to appear at 30 on two different candidates. The other seven appear at 30 once each.

## Starting genre expertise

At creation, roll a whole number from 1 to 100 for each editor in the [shared pool](Employees.md#hiring-firing-and-poaching), including replacement candidates. Assign the candidate tier once and choose a main genre at random. Genre expertise is separate from the eight role skills, including the starting trio’s skill assignments.

| Roll | Candidate tier | Chance | Main genre | Each other genre |
| --- | ---: | ---: | ---: | ---: |
| 1–40 | 1 | 40% | 10 | 5 |
| 41–70 | 2 | 30% | 25 | 10 |
| 71–88 | 3 | 18% | 40 | 15 |
| 89–97 | 4 | 9% | 55 | 20 |
| 98–100 | 5 | 3% | 70 | 25 |

Publisher prestige affects willingness to join and caps the [candidate tier search range](Employees.md#job-postings). Hiring, rehiring, changing publishers and changes in publisher prestige leave the editor’s tier and earned expertise intact. An editor can still develop expertise by [publishing chapters](Employees.md#task-based-skill-xp).

## Related documents

[Employees](Employees.md), [Mangaka](Mangaka.md), [Story Arcs](Story%20Arcs.md), [Research](Research.md), [Relationships](Relationships.md), [Publishers](Publishers.md)
