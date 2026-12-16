# Employees

These rules apply to all office staff. See the [project-wide playtesting rule](00%20Overview.md) for provisional values.

## Employee types

| Type | Their work | Role guide |
| --- | --- | --- |
| Editor | Brings pitches and guides manga | [Editors](Editors.md) |
| Researcher | Contributes points to a shared research project | [Research](Research.md) |
| Marketer | Runs campaigns | [Marketing](Marketing.md) |

Employees age, may lose skill and eventually retire. Mangaka work under separate contracts.

## What every employee has

| Part | Range | Notes |
| --- | --- | --- |
| Name | | Random |
| Skills | 1 to 100 each | 12 role skills across three departments |
| Overall level | 1 to 30 | Unlocks work slots |
| Traits | 1 to 3 | Rolled at creation. No new traits from levels for now |
| Salary | | Set by the highest departmental average and overall level |
| Employee–publisher relation | 0–100 | Starts at 50. Determines eligibility for counteroffers |
| Mood | 0 to 100 | Sets productivity |
| Stress | 0 to 100 | |

### Starting skills and transfers

**Option C — prototype testing values.** For each ordinary candidate, including replacements, roll the starting overall level once and each primary department skill independently within the candidate’s tier. Use inclusive whole-number ranges. Overlapping levels allow candidates in different tiers to have similar experience.

| Candidate tier | Each primary department skill | Starting overall level |
| ---: | ---: | ---: |
| 1 | 10–25 | 1–5 |
| 2 | 25–40 | 1–10 |
| 3 | 40–60 | 5–15 |
| 4 | 60–80 | 10–25 |
| 5 | 80–100 | 15–30 |

All employees have 12 departmental skills. The primary department covers eight Editing skills, three Marketing skills or one Research skill. Roll each skill outside that department independently from 1 to 20. Generate [editor genre expertise](Editors.md#starting-genre-expertise) separately. Use the actual [overall level](#skills-and-levels) for work slots.

Keep the special ratings for the [three starting editors](Editors.md#campaign-start) and the [Mission 13 researcher](Game%20Modes%20and%20Tutorial.md#scripted-superhero-pitch) with Research 50.

Transfers and rehiring preserve all skills, XP, overall level and partial progress. Employees develop the skills they use.

## Hiring, firing and poaching

Each role has a shared pool of candidates generated at game start. The player and rival publishers recruit from the same pools. Higher company prestige attracts stronger candidates. Each [editor’s candidate tier](Editors.md#starting-genre-expertise) is set before recruitment and stays with the editor. A reception area increases the chance of a rare star walk-in ([Offices](Offices.md)).

### Job postings

Choose a role, candidate count and inclusive tier range. Both tier selectors are available from the start.

- Set both endpoints to the same value to search one tier.
- At submission, require **1 ≤ minimum tier ≤ maximum tier ≤ current publisher prestige**. Recheck saved searches before charging. If a range is no longer valid, ask the player to revise it.
- After a fall from prestige 5 to 3, only tiers 1–3 are searchable. Regaining prestige restores access to the corresponding tiers. Completed recruitment research still determines the number of candidates the player can request.

**Posting fee = $250 + ($50 × candidates requested) + one surcharge for the selected maximum tier.**

Charge the full quote at submission. After 1–2 weeks, return up to the requested number of available matches within the chosen range. A shortage never triggers extra candidate generation or a refund. Unlocked skill and trait filters add no fee.

| Maximum tier selected | Surcharge per posting | Total for 10 requested | Total for 50 requested |
| --- | ---: | ---: | ---: |
| 1 | $100 | $850 | $2,850 |
| 2 | $300 | $1,050 | $3,050 |
| 3 | $500 | $1,250 | $3,250 |
| 4 | $1,000 | $1,750 | $3,750 |
| 5 | $5,000 | $5,750 | $7,750 |

For example, a prestige 5 publisher requesting 10 candidates in tiers 2–3 pays $250 + $500 + $500 = **$1,250**. Searching only tier 3 costs the same. The 50-candidate column requires Recruitment III.

| Staff research completed | Maximum candidates per posting |
| --- | --- |
| None | 10 |
| Recruitment I | 20 |
| Recruitment II | 30 |
| Recruitment III | 50 |

Minimum skill and specific trait filters each require separate [Staff research](Research.md). Both start locked. For example, once both are unlocked, the player can request editors with at least 60 Scouting and the Talent Scout trait.

### Tracking unemployment

Track the year and month each employee last left a job. For a candidate who has never worked, use their creation month as the start of unemployment. Hiring ends the current unemployment period. If the employee leaves again, start a fresh 12-month period.

Each month, scan the shared pools once. Skip employed staff. Replace anyone unemployed for 12 consecutive months with a candidate in the same role. Someone leaving in December 1980 qualifies in December 1981. Rehiring them in March 1981 and releasing them in November moves replacement to November 1982.

At 500 or more employees or after adding several roles, review [employee pool scaling](Ideas%20for%20Development.md#employee-pool-scaling) for the workload estimates and optional hash map approach.

### Dismissal and poaching

- You can dismiss employees at any time without a fee.
- **Poaching.** A [relation above 50](Relationships.md) lets the current publisher counter an accepted offer. Otherwise the employee leaves automatically.

## Skills and levels

- **Skill XP.** Each skill runs 1 to 100, and the next point costs (current skill × 10) XP. Skills rise slowly through work.
- **Overall level.** Levels range from 1 to 30. The next level costs current level × 10 overall XP.
- **Overall XP.** Employees also earn 1 overall XP for every 10 departmental skill XP. Keep the skill XP and carry remainders across roles. For example, 6 Story XP and 4 Scheduling XP grant 1 overall XP. Exclude [genre XP](#genre-expertise-xp). Test slot unlock times across roles.

| Level | Unlock |
| --- | --- |
| 1 | 1 work slot |
| 5 | 2nd work slot |
| 15 | 3rd work slot |
| 25 | 4th work slot |
| 30 | Level cap |

An editor slot covers one series. A marketer slot covers one campaign. Researchers pool their work on a single team project.

- **Overload.** Working beyond available slots weakens all assignments. Workaholic allows one extra assignment without the penalty.

### Task-based skill XP

Award XP for work performed. Moving an editor into research grants no XP until they contribute to a project. Staff can change roles and develop new skills.

| Work performed | Departmental skill | Base XP for testing |
| --- | --- | ---: |
| Present a pitch, even if declined | Scouting | 10 per pitch presented |
| Negotiate a contract | Negotiation | 10 per negotiation |
| Complete a chapter as its editor | Story, Art Direction and Scheduling | 5 each |
| Support an assigned mangaka during active production | Mentoring and Morale | 5 each per mangaka per active production week |
| Manage employees | Management | 2 per employee managed per week |
| Contribute research points to a project | Research | 1 per 10 RP contributed |
| Promote a chapter | Creativity, Budgeting and Targeting | 5 each × [campaign size multiplier](Marketing.md#marketers) |

**82 · Weekly support (B, testing).** Count each assigned mangaka once per active week. Skip fully paused weeks. Publication adds no extra Mentoring or Morale XP. Before modifiers, four active weeks on a monthly chapter or one-shot give 20 XP in each skill. One title active for all 48 weeks gives 240 in each at any release frequency.

**Example without modifiers or prior XP carryover.** Chapter completion alone gives 5 XP each to Story, Art Direction and Scheduling. Those 15 departmental XP grant 1 overall XP with 5 carried forward. If the editor also supported one mangaka that week, add 5 Mentoring and 5 Morale XP. The week then totals 25 departmental XP, or 2 overall XP with 5 carried forward. The 5 [genre XP](#genre-expertise-xp) stay separate.

### Genre expertise XP

On publication, give the editor **5 genre XP** in the title’s genre. Track each genre separately from departmental and overall XP.

**Expertise progression (prototype).** The next point costs current genre expertise × [editor genre XP cost multiplier](Settings.md#editor-genre-expertise). Start with ×5 for testing. Deduct the cost, raise expertise by one and recalculate the cost. Carry unused XP within the same genre. Stop at expertise 100. This setting applies only to editors.

At expertise 10, the next point costs 50 XP. Ten releases at 5 XP each raise expertise to 11. The next point costs 55 XP.

## Employee aging

Starting at age 55, roll the annual loss separately for each employee skill using the ranges below. A skill cannot fall below 1. Genre expertise is exempt from age-related decline.

| Employee age | Annual loss per skill (playtesting values) |
| --- | --- |
| Under 55 | None |
| 55–59 | 0–1 point |
| 60–64 | 0–2 points |
| 65 and older | 1–3 points |

Employees continue earning XP from relevant work at every age. Skill gains can offset some or all of the annual loss. For example, a 62-year-old editor who gains two Story points through work and loses one to aging finishes the year one point ahead.

### Retirement

Six months before each birthday from 55 through 70, check once whether the employee will retire on that birthday. Use the age they will turn. If they will retire, notify the publisher immediately. The employee continues working during the six-month notice period.

| Age on upcoming birthday | Annual retirement chance |
| --- | --- |
| Under 55 | 0% |
| 55–59 | 5% |
| 60–64 | 15% |
| 65–69 | 30% |
| 70 | 100% |

Only age affects the probability. Employees still working at 69 years and six months give notice then and retire on their 70th birthday.

## Salary and raises

Calculate a separate average for each department using the employee’s current skill ratings. Keep full precision until the final payment calculation.

| Department | Skills included | Calculation |
| --- | --- | --- |
| [Editing](Editors.md#skills) | Scouting, Story, Art Direction, Scheduling, Mentoring, Morale, Negotiation and Management | Sum ÷ 8 |
| [Marketing](Marketing.md#marketers) | Creativity, Budgeting and Targeting | Sum ÷ 3 |
| [Research](Research.md#researchers) | Research | Research rating |

**Annual salary = $500 × (highest departmental average + overall level)**

Compare all three averages regardless of the employee’s assignment. Genre expertise is separate from the eight Editing skills and does not enter the salary calculation. Pay 1/48 of the annual salary each week. A transfer alone leaves pay unchanged. Employees ask for a raise when they level up and may quit if refused.

**Example.** A level 1 starting editor has five Editing skills at 10 and three at 30, giving an average of 140 ÷ 8 = 17.5. If Marketing averages 12 and Research is 8, Editing sets annual pay at $9,250. If Research is 18 instead, it sets annual pay at $9,500 even while the employee works in Editing.

## Office needs

Check workstations individually. For each [facility shortage](Offices.md#rooms), every employee in that office gains 3 stress and loses 1 employee–publisher relation point per week. Reduce the mood target by 10 for as long as it lasts. Kitchen and bathroom shortages together give everyone +6 stress, −2 relation per week and −20 to the mood target.

## Mood

Mood scales the effectiveness of employee skills. Productivity = 100% + (mood − 50) × 0.5 percentage points.

| Mood | State | Productivity | Stress |
| --- | --- | --- | --- |
| 70 to 100 | Happy | 110–125% | −1 per week |
| 30 to 69 | Content | 90–109.5% | No change |
| 0 to 29 | Upset | 75–89.5% | +1 per week |

At mood 50, the employee works at 100% productivity.

Each week, mood moves five points toward a target equal to 50 plus the following modifiers.

| Modifier | Mood |
| --- | --- |
| Each window in their room | +2, up to +10 |
| Office has a staff room | +5 |
| Each unmet office need | -10 |
| Overloaded | -10 |
| Raise refused in the last 8 weeks | -10 |
| Traits | Set by each trait |

## Stress

Stress runs 0 to 100. It rises from unmet office needs, overload and an Upset mood, and falls with a Happy mood and a staff room. At 100 stress, an employee burns out and takes mandatory paid leave.

**Burnout recovery (playtesting value).** During leave, the employee loses 20 stress per week and returns when stress reaches 30 or less. Starting at 100, stress falls to 80, 60, 40 and then 20 over four weeks. Normal workplace stress modifiers are suspended during leave. The employee earns their usual salary, performs no work and gains no XP. The player can temporarily reassign their responsibilities to other employees.

## Relation

For editors, this score is the editor–publisher relation. Loyal increases gains. Unmet office needs and refused raises reduce the score. See [relation changes](Relationships.md#employeepublisher-relation).

See [rival staffing](Publishers.md#ai-publishers) for simplified employee simulation.

## Shared traits

Any employee type can roll these traits. See the individual roles for their other traits.

| Trait | Effect |
| --- | --- |
| Loyal | Employee–publisher relation gains increase by 25% |
| Workaholic | Can take one work slot over their limit without the overload penalty, but asks for raises more often |
| Ambitious | Earns XP faster, but quits sooner if passed over for raises |
| Brings Lunch | Doesn't need the office kitchen |
| Eats at Desk | Doesn't need the dining hall |
| Iron Bladder | Doesn't need a bathroom |

## Related documents

[Editors](Editors.md), [Marketing](Marketing.md), [Research](Research.md), [Offices](Offices.md), [Relationships](Relationships.md)
