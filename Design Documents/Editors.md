# Editors

Editors scout new mangaka, assess pitches and guide each assigned series. See the [Editors diagrams](Diagrams/Editors.md) for implementation details.

## Core rules

- [Employees](Employees.md) covers hiring, the shared pool, pay, levels, XP, needs, stress and traits. Editors have seven role skills plus separate genre expertise.
- Assign one editor to each manga. See [workload](#workload) for title limits.
- Any editor appointed to lead an [editing team](Teams.md#team-leadership) becomes its senior editor. Teams can operate without a lead.

## Working relations

The founder works off-map and manages editors directly in the prototype. Pause for manual decisions. Later, the player can [delegate individual decisions](Teams.md#delegation) to a team lead.

See [Relationships](Relationships.md) for staff counteroffers and collaboration XP.

## Pitches

[OpportunitiesById](Publishers.md#looking-up-a-reservation) stores each live pitch and its editor reservations. The pitch editor identifies who presented the idea. Slot ownership comes from the publisher’s reservation. Keep the same opportunity ID through direct negotiation, including any saved research deadline reference.

The [scripted Superhero pitch](Game%20Modes%20and%20Tutorial.md#scripted-superhero-pitch) bypasses the monthly roll, known-topic filters and pitch comparison once.

- **Frequency.** Roll once per editor each month. Chance = free slots ÷ total slots. With three slots, the chance falls from 100% to about 67%, 33% and finally 0% as assignments fill. Count [rival reservations](Publishers.md#editor-slot-reservations) as occupied. Full or overloaded editors cannot roll.
- **Quality.** [Weighted pitch selection](#weighted-pitch-selection) determines which single pitch the player sees. Scouting and Talent Scout leave the monthly odds unchanged.
- **Returning mangaka.** After a successful roll, give priority to a [salaried mangaka](Mangaka.md#pace-stress-and-moods) between series with stress below 20. Otherwise use the available pool. A returning mangaka receives no extra pitch.
- **Search filters.** Direct editors or senior editors toward a genre, topic, minimum skill or particular passion. The Top 50 gives you a separate route to established mangaka.
- **Pitch pool.** Roll independently for a known genre (80%) and known primary topic (70%). Known includes starting and researched content. Apply scouting preferences within the chosen pools. If a pool is empty, use the other eligible pool. Rival editors consider only their main genre. Skip the pitch if that genre is ineligible.
- **Secondary topic (testing).** After [Secondary topic research](Research.md#research-nodes), roll once per successful regular pitch. There is a **30%** chance of a second topic. If present, roll independently for **70% known** and **30% unknown**. Exclude the primary topic and respect genre restrictions. Use the same empty-pool fallback as above within the allowed topics. If no distinct eligible topic exists, keep just the primary.
- **Overrides.** The two [research filters](Research.md#research-nodes) independently force known genres or known topics. The “Known topics only” filter covers both topic slots. Require a known genre and all topics known for the first tutorial pitch and all ordinary demo pitches.
- **Research deadlines.** At acceptance, check current research. Each unknown topic is due in two weeks and an unknown genre in four. All clocks start together, so two unknown topics share the same deadline. [Separate teams](Research.md#researchers) can work in parallel. Wait for all unlocks before publication. On a [missed deadline](Contracts.md#missed-pitch-research-deadlines), drop only the proposed title if an existing salary covered it. Otherwise cancel the agreement signed for this pitch.

With both pools available and no overrides, the following mix covers the genre and primary topic alone. An unknown secondary topic adds a research requirement to any row.

| Genre | Primary topic | Share | Research needed |
| --- | --- | ---: | --- |
| Known | Known | 56% | None |
| Known | Unknown | 24% | Topic |
| Unknown | Known | 14% | Genre |
| Unknown | Unknown | 6% | Both |

🟡 <span style="color:#FFEB3B;background-color:#161B22"><strong>Light · Balancing</strong></span> **Balance check.** Per 100 eligible pitches after the unlock, expect 70 with one topic, 21 with a known second topic and 9 with an unknown second topic. With independent rolls and no filters or fallback, 2.7% of pitches require two topics in two weeks (30% × 30% × 30%). Track missed deadlines for this group during testing.

### Weighted pitch selection

**83 and 86 · Pitch projections (testing).** For pitch selection and rival checks on declined pitches, assume zero stress (A) and a [monthly first chapter](Chapter%20Quality.md#production-schedules) with four weeks, 32–48 usable ticks and a 480-point target. Eligibility still uses actual stress. Production uses actual stress and the signed schedule. One-shots remain monthly. Project Full Production using the evaluating editor’s budget and expertise, current moods and Beginning fit. Apply curve B with zero random swing and no simulated events. A preview never spends ticks, changes moods or consumes release RNG.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Projection bias.** At 5 points per tick, 80% fit, 10 ticks a week, full moods and neutral modifiers, monthly production reaches 160 of 480 and scores 73%. Weekly production reaches 40 of 150 and scores 67%. At stress 50 the weekly score drops to 64%, below the prestige 5 cutoff of 65. Track projection errors by schedule.

1. Choose the genre once. Keep the genre, topic count and known or unknown pool for each topic fixed across all candidate ideas. Extra ideas from Talent Scout use the same rolls. Apply the same search filters to every idea.
2. Calculate **Effective Scouting = 0.70 × Scouting + 0.30 × expertise in the selected genre**. Use the unrounded value to determine how many ideas the editor can evaluate. Talent Scout adds two.
3. For regular pitches, apply [Talent Network](#talent-network) when drawing eligible mangaka. Compare the eligible ideas by projected first-chapter quality, up to the limit below. Use [Beginning fit](Story%20Arcs.md#calculating-fit) with every topic in the idea, including for one-shots. When a returning mangaka has priority, compare only their ideas.
4. Present only the highest-rated pitch. The other ideas do not count as player rejections. Scouting adds no points to the published chapter or the mangaka’s skills. Generate the [private chapter target](Manga.md#hidden-story-length-and-ending-notice) only when the player accepts the pitch.

| Effective Scouting | Ideas evaluated | With Talent Scout |
| --- | ---: | ---: |
| Below 20 | 1 | 3 |
| 20 to below 40 | 2 | 4 |
| 40 to below 60 | 3 | 5 |
| 60 to below 80 | 4 | 6 |
| 80–100 | 5 | 7 |

For example, 80 Scouting and 90 Shonen expertise give 83 Effective Scouting. With Talent Scout, the editor compares up to seven Shonen ideas and presents one.

### Talent Network

**Candidate selection.** [Talent Network research](Research.md#research-nodes) favours mangaka with stronger production skills for the selected genre. Scouting still determines the number of ideas. Use the usual pitch odds and topic rolls. The research adds no points to projected or published quality.

**Option C · prototype test value.** For each idea, draw an eligible mangaka as usual. Each completed level adds **10 percentage points** to the chance of comparing a second mangaka. The chance starts at 0% and caps at **50% at level V**. Roll once per idea. On success, draw a different eligible mangaka from the same filtered pool. Compare their unrounded [genre-weighted effective skill](Chapter%20Quality.md#from-skills-to-points). Keep the stronger candidate, retaining the first on a tie. Generate and score just one idea from that comparison. The other candidate remains available and receives no rejection penalty.

Skip the comparison for scripted pitches, a priority returning mangaka, or fewer than two eligible candidates. Use the existing eligible pool without sorting the roster.

#### Talent Network balance checks

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Balance risk.** In the historical six-person test before curve B, level V raised mean projected quality by 5.75 points with one idea and 1.26 with five. With five ideas the strongest mangaka won 95.90% of searches. Check whether small pools repeatedly produce the same picks and whether research narrows the benefit of improving Scouting too much. Compare selection frequency and mean projected quality by eligible pool size and idea count in larger and more varied pools. Retain 3% and 5% per level as alternatives for retesting.

**Historical controlled test, before curve B.** Six eligible mangaka have effective Shonen skills of 25, 35, 45, 55, 65 and 75. With Effective Scouting 50 and no Talent Scout, compare three ideas. For this test, draw uniformly from the remaining pool, removing only the mangaka chosen for each idea. Keep Fantasy fixed (86% fit). Use the monthly projection at zero stress with no other modifiers. The tables give exact expectations for this pool, rounded to two decimals. The last table varies the idea count.

**Mean projected first-chapter quality with three ideas**

| Level | 3% per level | 5% per level | **10% per level (test)** |
| --- | ---: | ---: | ---: |
| None | 66.50 | 66.50 | 66.50 |
| I | 66.74 | 66.90 | 67.29 |
| II | 66.98 | 67.29 | 68.01 |
| III | 67.21 | 67.66 | 68.67 |
| IV | 67.44 | 68.01 | 69.27 |
| V | 67.66 | 68.35 | 69.81 |

**Chance the strongest mangaka wins with three ideas**

| Level | 3% per level | 5% per level | **10% per level (test)** |
| --- | ---: | ---: | ---: |
| None | 50.00% | 50.00% | 50.00% |
| I | 51.17% | 51.93% | 53.82% |
| II | 52.31% | 53.82% | 57.44% |
| III | 53.44% | 55.65% | 60.87% |
| IV | 54.56% | 57.44% | 64.12% |
| V | 55.65% | 59.18% | 67.19% |

**Mean projected first-chapter quality by number of ideas at level V**

| Ideas | No research | 3% per level | 5% per level | **10% per level (test)** |
| ---: | ---: | ---: | ---: | ---: |
| 1 | 49.17 | 50.89 | 52.04 | 54.92 |
| 3 | 66.50 | 67.66 | 68.35 | 69.81 |
| 5 | 72.33 | 72.84 | 73.11 | 73.59 |

### Declined pitches

A declined pitch leaves the inbox. Apply the [rejection penalty](Relationships.md#mangakapublisher-relation) once for a previously signed mangaka. Rivals need a [free slot in the pitch’s genre](Publishers.md#editor-slot-reservations) and projected first-chapter quality at or above their threshold. Test A first.

| Minimum projected first-chapter quality | Prestige 1 | Prestige 2 | Prestige 3 | Prestige 4 | Prestige 5 |
| --- | ---: | ---: | ---: | ---: | ---: |
| **A. Prototype** | 10 | 20 | 35 | 50 | 65 |
| C. Alternative for later testing | 20 | 35 | 50 | 65 | 80 |

*If rivals publish too many low-quality manga from declined pitches, test Option C in place of A. Compare the actual first-chapter scores and the number of titles rivals publish under each option.*

## Skills

Skills use the [employee progression rules](Employees.md#skills-and-levels). The recovery and work stress rules below apply to player titles. For [rival titles](Publishers.md#ai-editor-targets), overall level sets both weekly capacity and the thresholds for intervention. Encouragement improves Motivation recovery, Ideation improves Inspiration recovery and Scheduling reduces stress from work. Allocate exact percentages of capacity once per working week.

| Skill | What it does |
| --- | --- |
| Scouting | Supplies 70% of Effective Scouting for pitch selection and forecasts. Genre expertise supplies 30%. |
| Ideation | Each Inspiration tick restores 2 plus 0.05 per skill level. |
| Encouragement | Each Motivation tick restores 2 plus 0.05 per skill level. |
| Scheduling | At 50, normal work stress. Each level below adds 0.2 percentage points, each level above subtracts 0.4. The stress multiplier ranges from 1.10 at 0 to 0.80 at 100. |
| Mentoring | Increases [mangaka production skill XP](Mangaka.md#growth). The editor earns [support XP](Employees.md#task-based-skill-xp) each active week. |
| Morale | Reduces burnout and increases positive editor–mangaka relation gains by 0.5% per Morale point |
| Management | Develops through work with editors and mangaka. A [future delegation option](Ideas%20for%20Development.md#senior-editor-delegation) would use this skill to unlock more demanding responsibilities. |

**Production.** Match expertise to the title’s genre. Each production tick adds `(expertise − 50) × 0.004` to the [production modifier](Chapter%20Quality.md#chapter-modifier-values). At 25, 50 and 75 this gives −10%, 0% and +10%. At 0 and 100 the limits are −20% and +20%. Zero is the calculator’s lower bound. The minimum rating is 1. Starting ratings follow the [tier table](#starting-genre-expertise). Keep [overload](#editor-overload) separate.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Editor genre expertise.** Each level adds 0.4 percentage points to the production modifier. Compare 0, 25, 50, 75 and 100 (−20%, −10%, 0%, +10%, +20%) against the ±10% alternative. Hold level, title and moods fixed. Check whether a mismatched editor still lets an elite mangaka reach 100 too easily.

**Weekly allocation.** Overall level grants a budget per active title. This is separate from simultaneous manga slots. The [selected preset](Mangaka.md#pace-stress-and-moods) divides these ticks between work and recovery.

| Editor level | Usable ticks per week |
| --- | ---: |
| 1–5 | 8 |
| 6–11 | 9 |
| 12–17 | 10 |
| 18–23 | 11 |
| 24–30 | 12 |

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> Compare sustained chapter quality, stress and mood recovery at each editor threshold with the same seed and mangaka. Check that split schedules offer meaningful choices and that a weak start is recoverable. See the [prototype test plan](Prototype.md#mangaka-moods-and-stress).

For [arc proposals](Story%20Arcs.md#choosing-the-next-arc), average both collaborators' matching expertise. For [rival length selection](Publishers.md#rival-arc-length), use the editor’s alone. Scouting controls the estimates shown to the player.

Each genre has a 1–100 expertise rating. The editor earns [genre XP](Employees.md#genre-expertise-xp) only when a chapter in that genre is published.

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

One active manga uses one slot. [Overall level](Employees.md#skills-and-levels) grants one slot at 1–4, two at 5–14, three at 15–24 and four at 25–30. Rivals can overload only [after relegation](Publishers.md#temporary-overload-after-relegation).

### Editor overload

**Option C · prototype.** Count unprotected extra titles as **n = max(0, assigned titles − normal slots − Workaholic allowance)**. Workaholic protects one extra assignment. Recalculate when assignments or capacity change. Protected assignments do not create new pitch slots.

| Extra titles after allowance | Chapter production modifier on every assigned title | Added editor stress per week |
| ---: | ---: | ---: |
| 0 | 0% | 0 |
| 1 | −5% | +2 |
| 2 | −15% | +5 |
| 3 | −30% | +9 |
| 4 | −50% | +14 |
| 5 | −50% | +20 |

Apply these [testing formulas](Settings.md#editor-overload) to player editors and during [temporary rival overload](Publishers.md#temporary-overload-after-relegation).

- Subtract **min(50, 2.5 × n × (n + 1))** percentage points from [chapter production](Chapter%20Quality.md#modifiers-and-diminishing-returns) once per assigned title.
- Add **n × (n + 3) ÷ 2** stress once per editor per week, regardless of release frequency. Stress continues to rise beyond four extra titles.
- After capping the production penalty at 50%, multiply both penalties by **1 − 0.10 × Workload Planning level** (0–5). Keep fractional stress up to the normal limit of 100.

For player staff, any unprotected overload also reduces the [mood target](Employees.md#mood) by 10 and costs [1 employee–publisher relation point](Relationships.md#employeepublisher-relation) per week. Both remain flat. At zero overload, stop applying these effects.

Example: an editor with two normal slots, Workaholic and five titles has two unprotected extras. Workload Planning II reduces the 15% production penalty to 12% on all five titles and the weekly stress increase from 5 to 4.

### Editor unavailable

**Lost workstation.** If a move or remodel leaves an employed editor [without a station](Offices.md#workstation-assignments), keep the editor assigned and pause affected manga. Preserve progress and use the production rules below. Restore the station or assign a suitable one. Skip vacancy and auto-hiring actions for this cause alone.

**Paid leave.** On [mandatory burnout leave](Employees.md#stress), keep the editor and all assigned titles together. Suspend work, scouting and XP for four recovery weeks. The player cannot select a substitute. No vacancy opens. The editor resumes after recovery, provided the workstation is accessible. Regular deadline checks and late sales rules still apply.

When an editor retires, resigns, is dismissed or leaves for another publisher, identify the affected team before removing membership. If the editor is its lead, apply the [senior editor availability rules](Teams.md#senior-editor-availability) first. Then check [assignment and hiring permissions](Teams.md#delegation). An absent lead cannot reassign their own titles.

**Manual assignment.** Pause the game and show one notice naming the editor, explaining what happened and listing affected manga. For example, “Aiko Tanaka has retired. River Lights needs a new editor.” Let the player assign replacements directly from the notice. Refresh open slots after each assignment and link to [hiring](Employees.md#job-postings) if needed. Closing the notice lets time advance while vacancies remain.

**Delegated assignment.** Keep the game running. The team lead fills open slots immediately. If every title gets coverage, production continues without interruption.

- **Auto-hiring on for this team.** Automatically recruit and assign a replacement for uncovered work using normal hiring rules. Recheck outstanding vacancies before hiring so the team avoids duplicate hires.
- **Auto-hiring off for this team.** Send a nonblocking message naming the unavailable editor and affected manga. Include actions to reassign or hire. Send the same message if recruitment fails.

**Production.** Keep uncovered titles Ongoing and preserve chapter and arc progress. For a permanent vacancy assign a replacement. For paid leave wait for the original editor. Resume once all causes of the pause clear. Shift release by the time missed and follow the [postponement payment rules](Contracts.md#weekly-installments). The [paused manga indicator](Manga.md#paused-manga-indicator) applies during automatic hiring too.

## Traits

| Trait | Effect |
| --- | --- |
| Talent Scout | Evaluate two extra ideas for each successful regular pitch search. |
| Tough Love | Mangaka grow faster but get more stressed |
| Nurturer | Mangaka stress drops faster |
| Perfectionist | Higher quality, but chapters run late more often |
| Lone Wolf | Works better on one manga, worse when sharing a team |

Editors can also roll [shared employee traits](Employees.md#shared-traits).

## Campaign start

Choose one of three randomly named editors. Generate them once inside the shared pool. Reserve all three while rivals recruit at world creation, then return the two unchosen editors to the pool. Each starts with four Editing skills at 10 and three at 30. For testing, cover all seven skills across the three candidates. Give two different skills a second appearance at 30 on another candidate. Each candidate must have three distinct strengths.

## Starting genre expertise

At creation, roll a whole number from 1 to 100 for each editor in the [shared pool](Employees.md#hiring-firing-and-poaching), including replacement candidates. Assign the candidate tier once. For opening pools take the main genre from the [seeded allocation](Settings.md#genre-demographics-and-roster-generation). Genre expertise is separate from the seven role skills, including the starting trio’s skill assignments.

| Roll | Candidate tier | Chance | Main genre | Each other genre |
| --- | ---: | ---: | ---: | ---: |
| 1–40 | 1 | 40% | 10–15 | 5 |
| 41–70 | 2 | 30% | 15–30 | 10 |
| 71–88 | 3 | 18% | 30–50 | 15 |
| 89–97 | 4 | 9% | 50–70 | 20 |
| 98–100 | 5 | 3% | 70–90 | 25 |

Publisher prestige affects willingness to join and caps the [candidate tier search range](Employees.md#job-postings). Hiring, rehiring, changing publishers and changes in publisher prestige leave the editor’s tier and earned expertise intact. An editor can still develop expertise by [publishing chapters](Employees.md#task-based-skill-xp).

Save the chosen main genre with the editor. Roll its rating uniformly over the inclusive tier range. Give the same fixed value to all five other genres. A tier 5 Shonen editor starts with 70–90 in Shonen and 25 in each other genre. The three opening candidates still have 10 in their specialty and 5 elsewhere. Both sides use the same pool.

**Assignment.** [Rival publishers](Publishers.md#editor-slot-reservations) prefer specialists. When none is available, a same-tier editor can qualify through earned expertise. That assignment never changes the saved specialty. Original editor pitches still use their main genre. Player titles can use any editor and apply the rating for the manga’s actual genre.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Performance</strong></span> **Specialist generation and matching.** Use an independent seeded stream and existing expertise arrays. Measure setup and reassignment separately from weekly production. Check scarcity and time spent locating a suitable editor in [Performance](Performance.md#rival-production-comparison).

## Related documents

[Employees](Employees.md), [Mangaka](Mangaka.md), [Story Arcs](Story%20Arcs.md), [Research](Research.md), [Relationships](Relationships.md), [Publishers](Publishers.md)
