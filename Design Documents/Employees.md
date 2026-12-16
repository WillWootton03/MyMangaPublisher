# Employees

Employees are the staff you hire into your office. These rules cover all roles. Each role has its own skill list and assignments. All values remain provisional until explicitly confirmed as final. See the [project-wide playtesting rule](00%20Overview.md).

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
| Skills | 1 to 100 each | The skill list depends on the type |
| Overall level | 1 to 30 | Unlocks work slots |
| Traits | 1 to 3 | Rolled at creation. No new traits from levels for now |
| Salary | | Set by skills and overall level |
| Employee–publisher relation | 0–100 | Starts at 50. Determines eligibility for counteroffers |
| Mood | 0 to 100 | Sets productivity |
| Stress | 0 to 100 | |

## Hiring, firing and poaching

Each role has a shared pool of candidates generated at game start. The player and rival publishers recruit from the same pools. Higher company prestige attracts better candidates. A reception area increases the chance of a rare star walk-in ([Offices](Offices.md)).

### Job postings

Choose a role and a candidate limit. Pay the quoted base fee plus the charge for the number requested. After 1–2 weeks return up to that many available matches. A request for 20 costs the same whether 20, 8 or 0 match. A shortage never generates extra candidates.

| Staff research completed | Maximum candidates per posting |
| --- | --- |
| None | 10 |
| Recruitment I | 20 |
| Recruitment II | 30 |
| Recruitment III | 50 |

Minimum skill and specific trait filters each require separate [Staff research](Research.md). Both start locked. For example, once both are unlocked, the player can request editors with at least 60 Scouting and the Talent Scout trait.

### Tracking unemployment

Track the year and month each employee last left a job. For a candidate who has never worked, use their creation month as the start of unemployment. Hiring ends the current unemployment period. If the employee leaves again, start a fresh 12-month period.

Once per game month, scan every employee record in the shared pools once. Skip employed staff. Replace each candidate who has been continuously unemployed for at least 12 months with a new candidate for the same role. A candidate who left in December 1980 is first eligible in December 1981. If hired in March 1981 and released in November 1981, they remain eligible for recruitment until the November 1982 refresh unless hired again.

At 500 or more employees or after adding several roles, review [employee pool scaling](Ideas%20for%20Development.md#employee-pool-scaling) for the workload estimates and optional hash map approach.

### Dismissal and poaching

- You can dismiss employees at any time without a fee.
- **Poaching.** Other publishers can poach employees. If the employee–publisher relation is over 50, you can counter the offer. Otherwise they leave automatically.

## Skills and levels

- **Skill XP.** Each skill runs 1 to 100, and the next point costs (current skill × 10) XP. Skills rise slowly through work.
- **Overall level.** Levels range from 1 to 30. The next level costs current level × 10 overall XP.
- **Overall XP.** Every 10 skill XP also grant 1 overall XP. Keep the skill XP and carry remainders across tasks and roles. For example, 6 Story XP plus 4 Scheduling XP grant 1 overall XP. Compare slot unlock times across roles when testing this ratio.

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

| Work performed | Skill or expertise developed |
| --- | --- |
| Find a new manga pitch | Scouting |
| Negotiate a contract | Negotiation |
| Complete a chapter as its editor | Story, Art Direction and Scheduling |
| Publish a chapter as its editor | Expertise in that manga's genre |
| Support a mangaka | Mentoring and Morale |
| Manage employees | Management |
| Contribute research points to a project | Research |
| Promote a chapter | Creativity, Budgeting and Targeting, scaled by [campaign size](Marketing.md) |

An editor can earn Scouting XP from finding a pitch even if the publisher declines it. Genre expertise increases only when a chapter the editor worked on is published.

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

Yearly salary = average skill × $500 + overall level × $500, paid weekly at 1/48 of annual salary (placeholder). A starting editor (six skills at 10 and three at 30, level 1) costs about $8,833 a year. Employees ask for a raise when they level up and may quit if refused.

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

For editors, the employee–publisher relation is called the editor–publisher relation. It grows faster with the Loyal trait and falls with unmet office needs and refused raises. See [Relationships](Relationships.md).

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

## Open questions

**60A.** When an employee changes roles, how do new skills start and which skills determine pay?

**60B.** How much skill XP does each task grant? What earns Market Sense XP, and does genre expertise count toward the 10:1 overall XP conversion?

**60C.** What base fee and per-candidate charge should apply to a job posting?
