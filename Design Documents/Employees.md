# Employees

These rules apply to all office staff. See the [Employees diagrams](Diagrams/Employees.md) for implementation details. See the [project-wide playtesting rule](00%20Overview.md) for provisional values.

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
| Salary | | Store agreed weekly pay in cents. Use the highest departmental average and overall level to calculate the [salary benchmark](#salary-and-raises). |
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

All employees have 11 departmental skills. The primary department covers seven Editing skills, three Marketing skills or one Research skill. Roll each skill outside that department independently from 1 to 20. Generate [editor genre expertise](Editors.md#starting-genre-expertise) separately. Use the actual [overall level](#skills-and-levels) for work slots.

Keep the special ratings for the [three starting editors](Editors.md#campaign-start) and the [Mission 13 researcher](Game%20Modes%20and%20Tutorial.md#scripted-superhero-pitch) with Research 50.

Transfers and rehiring preserve all skills, XP, overall level and partial progress. Employees develop the skills they use.

## Hiring, firing and poaching

Generate the shared candidate pools at game start. For the first-year playtest, generate editors, marketers and the fixed pool of 100 researchers. [Rivals recruit editors immediately](Publishers.md#editor-slot-reservations), excluding the three protected opening choices. The later tutorial researcher remains scripted. The player and rival publishers recruit from the same pools. Higher company prestige attracts stronger candidates. Each [editor’s candidate tier](Editors.md#starting-genre-expertise) is set before recruitment and stays with the editor. A reception area increases the chance of a rare star walk-in ([Offices](Offices.md)).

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

Minimum skill and specific trait filters each require separate [Staff research](Research.md#staff-recruitment). Both start locked. Before charging, check the requested count against the recruitment limit and verify each selected filter against completed research, including on saved searches. Ask the player to revise invalid postings without charging them. For example, once both are unlocked, the player can request editors with at least 60 Scouting and the Talent Scout trait.

### Tracking unemployment

Track the year and month each employee last left a job. For a candidate who has never worked, use their creation month as the start of unemployment. Hiring ends the current unemployment period. If the employee leaves again, start a fresh 12-month period.

Each month, scan the shared pools once. Skip employed staff. Replace anyone unemployed for 12 consecutive months with a candidate in the same role. Someone leaving in December 1980 qualifies in December 1981. Rehiring them in March 1981 and releasing them in November moves replacement to November 1982.

At 500 or more employees or after adding several roles, review [employee pool scaling](Ideas%20for%20Development.md#employee-pool-scaling) for the workload estimates and optional hash map approach.

### Dismissal and poaching

- You can dismiss employees at any time without a fee.
- **Poaching.** A [relation above 50](Relationships.md) lets the current publisher counter an accepted offer. Otherwise the employee leaves automatically.

**Staff changes.** When an editor departs or starts burnout leave, update [team leadership](Teams.md#senior-editor-availability) first, even if the lead has no titles. Send permanent departures to [editor reassignment](Editors.md#editor-unavailable) once. During paid leave keep every title assigned and pause production. On return, resume delegation only if the employee is still the appointed lead. A departure ends employment. Paid leave keeps the employee on payroll. [Rival relegation](Publishers.md#temporary-overload-after-relegation) uses its own reassignment rules.

## Skills and levels

- **Skill XP.** Each skill runs 1 to 100, and the next point costs (current skill × 10) XP. Skills rise slowly through work.
- **Overall level.** Levels range from 1 to 30. The next level costs current level × 10 overall XP.
- **Overall XP.** Employees also earn 1 overall XP for every 10 departmental skill XP. Keep the skill XP and carry remainders across roles. For example, 6 Ideation XP and 4 Scheduling XP grant 1 overall XP. Exclude [genre XP](#genre-expertise-xp). Test slot unlock times across roles.

| Level | Unlock |
| --- | --- |
| 1 | 1 work slot |
| 5 | 2nd work slot |
| 15 | 3rd work slot |
| 25 | 4th work slot |
| 30 | Level cap |

An editor slot covers one series. A marketer slot covers one [active campaign](Marketing.md#campaign-lifecycle). Suspend and unassign affected campaigns on leave, departure or transfer out of Marketing. Apply [marketing overload](Marketing.md#marketer-overload) stress once per working employee at weekly close. Researchers pool their work on a single team project.

- **Overload.** Working beyond available slots weakens all assignments. Workaholic allows one extra assignment without the penalty.

### Task-based skill XP

Award XP for work performed. Moving an editor into research grants no XP until they contribute to a project. Staff can change roles and develop new skills. The editor earns Scouting XP for presenting a pitch. The studio handles the offer and the signing, so neither action awards editor XP.

| Work performed | Departmental skill | Base XP for testing |
| --- | --- | ---: |
| Present a pitch, even if declined | Scouting | 10 per pitch presented |
| Complete a chapter as its editor | Ideation, Encouragement and Scheduling | 5 each |
| Support an assigned mangaka during active production | Mentoring and Morale | 5 each per mangaka per active production week |
| Manage employees | Management | 2 per employee managed per week |
| Contribute research points to a project | Research | 1 base XP per 10 [credited RP](Research.md#final-contribution-and-xp). Keep fractions. Excess RP earns no XP. |
| Promote a chapter | Creativity, Budgeting and Targeting | 5 each × [campaign size multiplier](Marketing.md#marketers) |

**82 · Weekly support (B, testing).** Count each assigned mangaka once per active week. Skip fully paused weeks. Publication adds no extra Mentoring or Morale XP. Before modifiers, four active weeks on a monthly chapter or one-shot give 20 XP in each skill. One title active for all 48 weeks gives 240 in each at any release frequency.

**Example without modifiers or prior XP carryover.** Chapter completion alone gives 5 XP each to Ideation, Encouragement and Scheduling. Those 15 departmental XP grant 1 overall XP with 5 carried forward. If the editor also supported one mangaka that week, add 5 Mentoring and 5 Morale XP. The week then totals 25 departmental XP, or 2 overall XP with 5 carried forward. The 5 [genre XP](#genre-expertise-xp) stay separate.

For work performed together, apply the [editor–mangaka XP multiplier](Relationships.md#editormangaka-relation-and-xp) once to each partner’s eligible XP. Preserve fractions. A relation of 50 increases 5 base XP to 5.5. Other work receives no bonus from that pair.

### Genre expertise XP

On publication, give the editor **5 base genre XP** in the title’s genre. The player’s main genre grants ×1.10 (5.5 before other factors). Track each genre separately from departmental and overall XP.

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
| [Editing](Editors.md#skills) | Scouting, Ideation, Encouragement, Scheduling, Mentoring, Morale and Management | Sum ÷ 7 |
| [Marketing](Marketing.md#marketers) | Creativity, Budgeting and Targeting | Sum ÷ 3 |
| [Research](Research.md#researchers) | Research | Research rating |

**Weekly salary = $500 × (highest departmental average + overall level) ÷ 48**

Compare all three averages regardless of assignment. Exclude genre expertise. Use this calculation to price a hire and assess raises. Round once to the nearest cent, rounding half cents up. Store the **agreed weekly salary** on hire or raise approval. Use that amount for every weekly payment, including paid leave. For example, a $9,250 annual equivalent gives $192.71 per week, or $9,250.08 over 48 weeks. Skill changes, transfers, aging and level gains do not change agreed pay automatically.

**Raise requests (6B · A).** Check for a raise only when an employed worker’s **overall level** increases. Use the new overall level and current departmental averages. Request the calculated weekly salary only if it exceeds agreed pay. Otherwise skip the request. A skill increase, genre expertise gain or partial XP progress alone never triggers the check. This applies to all roles and traits.

Keep paying the agreed amount while a request is pending or after refusal if they stay. An approved raise, voluntary raise or accepted salary counteroffer sets the new agreed amount. Update the publisher’s [weekly expense cache](Finances%20and%20Economy.md#weekly-operating-expenses) once by the change in weekly wages on hiring, a pay change or departure.

**Example.** A level 1 starting editor has four Editing skills at 10 and three at 30. Editing averages 130 ÷ 7. With Marketing at 12 and Research at 8, Editing sets weekly pay at $500 × (130 ÷ 7 + 1) ÷ 48 = **$203.87**. Research at 20 on hire would instead give $218.75. If Research rises to 20 after hiring, keep the agreed $203.87 until a level change triggers a check. At level 2 the new benchmark is $229.17 per week. If agreed pay is already at least that high, skip the request.

### Refused raises

**6C · Option B (prototype).** Resolve a refused employee raise immediately, once per request.

1. Apply the [−10 employee–publisher relation change](Relationships.md#employeepublisher-relation) once. Use the resulting relation R, floored at zero. Preserve fractions.
2. Roll once with **resignation chance = (100 − R) × 0.5%**. Multiply that chance by **1.5** for Ambitious employees. A refusal at 70 relation leaves 60, giving a 20% chance, or 30% with Ambitious.
3. If the employee resigns, remove their wages, return them to the [shared pool](#tracking-unemployment) and follow the [departure rules](#dismissal-and-poaching) for uncovered work. If they stay, keep their agreed salary and reduce their **target mood by 10 for eight weeks**. Weekly mood updates and reloading a resolved decision never repeat the resignation roll.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Balance risk · too many or too few resignations.** During playtesting, count refused requests and resignations caused by those refusals. Compare resignations per refusal with the average rolled probability by post-refusal relation band and Ambitious status. Check how often departures disrupt production and how often repeated refusals have little cost. If resignations are too frequent or too rare, retest the 0.5% rate first. Adjust the 1.5× multiplier separately if the issue is specific to Ambitious staff.

## Office needs

Check [workstations](Offices.md#workstation-assignments) individually. Staff without a suitable station stay employed, idle and paid. A broken station suspends the affected work immediately. Recheck assignments on edits, moves and load.

**First-year playtest.** Check the final layout once at weekly close. A functional kitchen or bathroom covers that need for the whole office. Its presence avoids a penalty and earns no extra mood. Ignore the number of places in this test. Each missing facility lowers the target by 10 unless the employee has the matching [trait](#shared-traits). Defer dining hall checks until that room is available. Defer the capacity, direct stress and relationship penalties below during this test. Missing a shared facility differs from an incomplete [workroom](#mood), which forces mood to zero.

**Full capacity model, for later testing.** Count every employee in the office toward each facility’s demand. Compare final demand with functional capacity once per office at weekly close. Ignore shortages resolved before the check. A matching trait prevents all three penalties for its facility only.

Each remaining shortage adds **3 stress** and costs **1 employee–publisher relation point** per week. It also lowers the mood target by **10** while the shortage lasts. Count each facility once, regardless of how many places are missing. Rebuild the target from the base each week. Apply the [room check and mood step](#mood) once. A shortage that persists counts again at the next weekly close. Work steps, layout changes, pauses, reloads and monthly or yearly close never repeat these effects.

**Full capacity example.** If the kitchen and bathroom are short, an employee without protection gets +6 stress, −2 relation and −20 target mood. Brings Lunch protects against the kitchen shortage, leaving +3 stress, −1 relation and −10 target mood. Adding Iron Bladder removes the remaining penalties. Demand stays the same in all three cases.

## Mood

**Player staff start at 0 mood.** The first-year test uses zero as the base for every room. At 0 an employee works at 75% and gains 1 stress per working week. Mood 50 still gives 100% productivity. This does not change mangaka Motivation or Inspiration. Rivals keep their existing simplified rules.

1. **Check essentials first.** Every room needs a water cooler and a trash can for mood. A workroom must also pass its [room checklist](Offices.md#rooms), including at least one complete workstation with a desk, a connected computer and a connected chair. If any essential is missing, set both actual and target mood to **0** for everyone working in that room at weekly close. Skip all positive modifiers and the usual five-point step. If the last station disappears, losing the assignment cannot preserve the previous mood. A paid employee left without a usable workstation has zero workroom mood until reassigned.
2. **Share the room score.** Use the [occupied office tier and installed items](Offices.md#shared-room-mood) to calculate up to 60 mood from complete workstations and 40 from supplemental items. Everyone in that room receives the full score. Headcount and publisher prestige have no effect. Spare incomplete desks earn nothing. One equipped editor can fill both categories in a small office.
3. **Apply individual modifiers.** Start at the shared room score, apply the adjustments below and clamp the target to 0–100. Keep fractions. During the first year a room by itself earns no mood points.
4. **Move actual mood once per weekly close** by up to 5 points toward the target, stopping at the target. After repair, resume from zero. A temporary problem repaired before close has no effect. Rebuild room totals on load and preserve actual employee mood without replaying the weekly update.

| Modifier | Target adjustment |
| --- | ---: |
| First three windows in the workroom | +2 each, up to +6 |
| Each unmet office need after trait protection | −10 |
| Overloaded | −10 |
| Refused raise in the last eight weeks | −10 |
| Traits and researched Staff comfort | Apply each once when available |
| Staff room, full model only | +5 once per office |

**Productivity = 75% + 0.5 percentage points × actual mood.** Evaluate the band before rounding the display.

| Actual mood | State | Productivity | Weekly stress |
| --- | --- | --- | ---: |
| Below 30 | Upset | 75% to below 90% | +1 |
| 30 to below 70 | Content | 90% to below 110% | 0 |
| 70 to 100 | Happy | 110% to 125% | −1 |

**Example.** Someone at 80 mood loses their room’s only trash can. If it is still missing at close, they drop to 0 even if the furnishings fill both categories. With the bin restored, a target of 100 and no other changes, their mood reaches 5 at the next close and 100 after 20 closes. See the [room comparisons](Changelogs/Skills.md#room-comparison).

## Stress

Stress runs 0 to 100. It rises from unmet office needs, overload and an Upset mood, and falls with a Happy mood and a staff room. At 100 stress, an employee burns out and takes mandatory paid leave.

**Staff room recovery (6A · B, testing).** A functional staff room reduces each working employee’s stress by **2 at weekly close**. The full model also adds **5 to the mood target**. Omit that positive mood bonus during the first-year test. Apply both effects once per office. Keep stress within 0–100. During burnout leave use only the recovery rule below.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Balance risk.** In the full model, with one unprotected shortage, a Content employee gains 1 stress per week (+3 − 2). A Happy employee gains 0 (+3 − 2 − 1) before other modifiers. Check whether the room offsets shortages too easily by comparing weekly stress and burnout frequency with and without it. Mood and relation penalties still apply.

**Editing team lead.** For the full game, take the [proposed missing-room stress](Teams.md#meeting-rooms) once at weekly close for the working lead only. A room change updates productivity immediately. No workplace penalty applies during burnout leave.

**Burnout recovery (playtesting value).** During leave, the employee loses 20 stress per week and returns when stress reaches 30 or less. Starting at 100, stress falls to 80, 60, 40 and then 20 over four weeks. Normal workplace stress modifiers are suspended during leave. The employee earns their usual salary, performs no work and gains no XP. The editor stays assigned and keeps the desk reservation. Block temporary reassignment, vacancy hiring and further leave requests during recovery. Pause each affected manga for the four recovery weeks. Resume when the employee returns and the workstation is usable. Preserve earned points and the original release deadline. Apply the [ordinary late-sales penalty](Sales.md#late-chapters) once at publication without an additional quality reduction.

## Relation

On hire, add the publisher ID to a short list of employers only if it is new. Allocate the list on first hire. Only a first hire with that publisher initializes the [shared score](Relationships.md#score-storage) to 50. Rehiring preserves any positive score and leaves a missing score at zero. Keep employer IDs through unemployment and save/load. No employee stores a copy of the score.

For editors, this score is the editor–publisher relation. Each month employed grants a base +1 through Relationships. Loyal increases gains. Unmet office needs and refused raises reduce the score. See [relation changes](Relationships.md#employeepublisher-relation).

The [rival staffing plan](Publishers.md#ai-publishers) covers editors only. Track skills, levels and agreed salaries. Assume 100% employee productivity and skip ordinary workplace checks for facilities, mood, stress and burnout. The editor’s level sets [recovery targets](Publishers.md#ai-editor-targets). Support skills affect how much of the week the mangaka needs for recovery. Apply quality and stress penalties only to affected editors during [temporary overload after relegation](Publishers.md#temporary-overload-after-relegation).

## Shared traits

Any employee type can roll these traits. See the individual roles for their other traits.

| Trait | Effect |
| --- | --- |
| Loyal | Employee–publisher relation gains increase by 25% |
| Workaholic | One extra assignment without the overload penalty. The usual overall-level raise rule applies. More frequent requests are a future balance idea. |
| Ambitious | Grants +20% departmental skill XP. A 10 XP award gives 12 skill XP and 1.2 overall XP. Genre XP stays separate. Multiply resignation chance by 1.5 after a refused raise. |
| Brings Lunch | Counts toward demand but avoids all penalties from a kitchen shortage |
| Eats at Desk | Counts toward demand but avoids all penalties from a dining hall shortage |
| Iron Bladder | Counts toward demand but avoids all penalties from a bathroom shortage |

## Related documents

[Editors](Editors.md), [Marketing](Marketing.md), [Research](Research.md), [Offices](Offices.md), [Relationships](Relationships.md)
