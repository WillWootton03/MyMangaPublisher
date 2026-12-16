# Editors

Editors scout new creators, assess pitches and guide each assigned series.

## Core rules

- [Employees](Employees.md) covers hiring, the shared pool, pay, levels, XP, needs, stress and traits. Editors have nine role skills plus separate genre expertise.
- Assign one editor per manga. One work slot covers one title. The first regular hire triggers the founder’s [meeting room requirement](Offices.md#rooms).

## Working relations

The founder works off-map and handles senior editor decisions. The game pauses for pitches, contracts and events. [Relationships](Relationships.md) governs staff counteroffers and collaboration XP.

*After the prototype, consider [delegating individual responsibilities](Ideas%20for%20Development.md#senior-editor-delegation) to hired senior editors.*

## Pitches

The [scripted Superhero pitch](Game%20Modes%20and%20Tutorial.md#scripted-superhero-pitch) bypasses the monthly roll and known-topic filters once.

- **Frequency.** Roll once per editor per month. Chance = free manga slots ÷ total slots. With three slots, the chance is 100%, 67%, 33% or 0% as each fills. Overloaded editors have no free slots. Only select a creator after a successful roll.
- **Quality.** Effective Scouting = 0.70 × Scouting + 0.30 × genre expertise. An editor with 80 Scouting and 90 Shonen expertise scores 83 for Shonen pitches. Effective Scouting and Talent Scout affect quality only.
- **Returning creators.** For each successful regular pitch, first check for a mangaka between series with an active time-period contract and stress below 20. Use a qualifying creator if available. Otherwise draw from the available mangaka pool. Becoming eligible does not generate an extra pitch. See [Mangaka](Mangaka.md).
- A pitch you turn down is gone. If its quality is above the threshold for an AI publisher's prestige, that publisher may pick it up.
- **Search filters.** Direct editors or senior editors toward a genre, topic, minimum skill or particular passion. The Top 50 gives you a separate route to established creators.
- **Pitch selection.** After a regular pitch succeeds, roll independently for a known genre (80%) and a known primary topic (70%). Known means the publisher has unlocked it, including starting knowledge. Apply scouting preferences within each eligible pool. If a pool is empty, use the other eligible pool. These weights affect the contents of the pitch only.
- **Overrides.** The two [research filters](Research.md#research-nodes) independently force known genres or known topics. Require both for the first tutorial pitch and all ordinary demo pitches.
- **Research deadlines.** From acceptance, allow two weeks for an unknown topic and four for an unknown genre. Both clocks start together. [Separate teams](Research.md#researchers) can work in parallel. Wait for all unlocks before publication. Missing either deadline triggers [contract cancellation](Contracts.md#renewals-rival-bids-and-cancellation).

With both pools available and no overrides, 100 successful pitches have the following expected mix.

| Genre | Primary topic | Share | Research needed |
| --- | --- | ---: | --- |
| Known | Known | 56% | None |
| Known | Unknown | 24% | Topic |
| Unknown | Known | 14% | Genre |
| Unknown | Unknown | 6% | Both |

## Skills

Skills use the [employee progression rules](Employees.md#skills-and-levels).

| Skill | What it does |
| --- | --- |
| Scouting | Contributes 70% of effective Scouting for pitch quality. Expertise in the relevant genre contributes the other 30%. |
| Story | Feedback on plot, pacing and characters. Contributes 35% of effective editor skill |
| Art Direction | Feedback on layouts and panels. Contributes 35% of effective editor skill |
| Scheduling | Reduces delays and deadline stress |
| Mentoring | How fast their mangaka grow |
| Morale | Reduces burnout and increases positive editor–mangaka relation gains by 0.5% per Morale point |
| Negotiation | Cheaper contracts, smaller raise demands and more accurate [pay and duration estimates](Contracts.md#estimate-accuracy). Maximum error falls from ±50% at skill 0 to zero at 100. |
| Market Sense | Spotting trends and timing releases. Boosts sales |
| Management | Working with other people. Matters most for senior editors and grows with the number of mangaka and editors they work with |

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

An editor has [one to four slots](Employees.md#skills-and-levels). Overload lowers quality across all assigned series and raises weekly stress. Apply the Workaholic exception before assessing overload.

## Traits

| Trait | Effect |
| --- | --- |
| Talent Scout | Higher quality pitches (does not change pitch chance) |
| Tough Love | Mangaka grow faster but get more stressed |
| Nurturer | Mangaka stress drops faster |
| Trendsetter | Bonus to Market Sense when a trend shifts |
| Perfectionist | Higher quality, but chapters run late more often |
| Smooth Talker | Adds five percentage points to the Negotiation discount when signing. Estimate accuracy stays the same. |
| Lone Wolf | Works better on one manga, worse when sharing a team |

Editors can also roll [shared employee traits](Employees.md#shared-traits).

## Campaign start

Choose one of three randomly named editors. Each starts with six skills at 10 and three at 30. Distribute the boosted skills so each of the nine appears at 30 on exactly one candidate.

## Starting genre expertise

When generating a new editor, choose one main genre at random. At prestige 1, the editor starts with 10 expertise in that genre and 5 in every other genre. Each prestige level above 1 adds 15 points to the main genre and 5 to each other genre. These ratings are separate from the nine role skills.

| Publisher prestige | Main genre | Each other genre |
| --- | --- | --- |
| 1 | 10 | 5 |
| 2 | 25 | 10 |
| 3 | 40 | 15 |
| 4 | 55 | 20 |
| 5 | 70 | 25 |

Set expertise once at generation. Later prestige changes leave existing ratings unchanged.

## Related documents

[Employees](Employees.md), [Mangaka](Mangaka.md), [Story Arcs](Story%20Arcs.md), [Research](Research.md), [Relationships](Relationships.md), [Publishers](Publishers.md)

## Open questions

**59A.** All publishers draw from one employee pool. Which prestige tier sets a new editor’s expertise when the candidate is generated before any publisher hires them?

**59B.** How should effective Scouting and Talent Scout influence the quality of a successful pitch, and what quality does each rival prestige tier accept?
