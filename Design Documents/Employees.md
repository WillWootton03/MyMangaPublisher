# My Manga Publisher: Employees

Dec 15, 2026 · @Someone

Employees are the staff you hire into your office. Every employee type follows the rules in this doc and adds its own skills and work in its own doc. All numbers are placeholders until playtesting.

## Employee types

| Type | Their work | Their doc |
| --- | --- | --- |
| Editor | Brings pitches and guides manga | [Editors](https://claude.ai/artifact/3ktgYu3mHnVNQZiraxmTp8) |
| Marketer | Runs campaigns | [Marketing](https://claude.ai/artifact/BretLYe8ujokTCEn1bscS9) |

More types can be added later. A new type only needs its own skills, its own kind of work slot, and any type-only traits.

## What every employee has

| Part | Range | Notes |
| --- | --- | --- |
| Name |  | Random |
| Skills | 1 to 100 each | The skill list depends on the type |
| Overall level | 1 to 30 | Unlocks work slots |
| Traits | 1 to 3 | Rolled at creation; no new traits from levels for now |
| Salary |  | Set by skills and overall level |
| Relation with your publisher |  | Their loyalty |
| Mood | 0 to 100 | Sets productivity |
| Stress | 0 to 100 |  |

## Hiring, firing and poaching

- **Employee pools:** each employee type has one pool generated at game start, shared by the player and AI publishers. Job-posting candidates are drawn from its unhired members. Each month, anyone whose last hire (or creation) was a year ago or more and who is still unhired is removed and regenerated.
- **Hiring:** post a job (costs money, takes 1 to 2 weeks) and 3 to 5 candidates arrive from that type's pool. Higher company prestige brings better candidates. A rare star walk-in can appear, more often with a reception ([Offices](https://claude.ai/artifact/EkZqk232qyLHcBRYNqv59L)).
- **Firing** is free, at any time.
- **Poaching:** other publishers can poach employees. If your relation with the employee is over 50, you can counter the offer; otherwise they leave automatically.

## Skills and levels

- **Skill XP:** each skill runs 1 to 100, and the next point costs (current skill × 10) XP. Skills rise slowly through work.
- **Overall level:** runs 1 to 30, and the next level costs (current level × 10) XP, earned much more slowly than skill XP.

| Level | Unlock |
| --- | --- |
| 1 | 1 work slot |
| 5 | 2nd work slot |
| 15 | 3rd work slot |
| 25 | 4th work slot |
| 30 | Level cap |

A work slot is one manga for an editor or one campaign for a marketer.

- **Overload:** an employee with more work than slots is overloaded, and all of their work gets weaker. Type docs can add more effects.

## Salary and raises

Yearly salary = average skill × $500 + overall level × $500, paid weekly (placeholder). A starting editor (average skill about 17, level 1) costs about $9,000 a year. Employees ask for a raise when they level up and may quit if refused.

## Office needs

Every employee needs a desk, a kitchen, a dining hall and a bathroom ([Offices](https://claude.ai/artifact/EkZqk232qyLHcBRYNqv59L)). For each need the office doesn't cover for them, they gain 3 stress and lose 1 relation with your publisher each week (testing placeholder).

## Mood

Mood shows how happy an employee is with their environment and work. It runs 0 to 100 and sets their productivity, which scales the strength of everything their skills do.

| Mood | State | Productivity | Stress |
| --- | --- | --- | --- |
| 70 to 100 | Happy | Above 100% | -1 per week |
| 30 to 69 | Content | Near 100% | No change |
| 0 to 29 | Upset | Below 100% | +1 per week |

Productivity = 100% + 0.5% per mood point above or below 50, so mood 0 is 75% and mood 100 is 125%.

Each week, mood moves 5 points toward a target: 50 plus all of the employee's mood modifiers.

| Modifier | Mood |
| --- | --- |
| Each window in their room | +2, up to +10 |
| Office has a staff room | +5 |
| Each unmet office need | -10 |
| Overloaded | -10 |
| Raise refused in the last 8 weeks | -10 |
| Traits | Set by each trait |

## Stress

Stress runs 0 to 100. It rises from unmet office needs, overload and an Upset mood, and falls with a Happy mood and a staff room. At 100, any employee burns out and takes forced time off until their stress drops to 30, the same rule as mangaka.

## Relation

Relation with your publisher is the employee's loyalty. It grows faster with the Loyal trait and falls with unmet office needs and refused raises. Full detail comes in a separate relationship doc.

## AI publishers' staff

To keep the simulation cheap, AI publishers' employees have no mood, stress, office needs or burnout. They always work at 100% productivity. Their skills, overall level and salary still grow, so they stay worth poaching ([Publishers](https://claude.ai/artifact/FzBf2hWPuRPSDxnChAwJB7)).

## Shared traits

Any employee type can roll these traits. Type-only traits live in each type's doc.

| Trait | Effect |
| --- | --- |
| Loyal | Relation with your publisher grows faster |
| Workaholic | Can take one work slot over their limit without the overload penalty, but asks for raises more often |
| Ambitious | Earns XP faster, but quits sooner if passed over for raises |
| Brings Lunch | Doesn't need the office kitchen |
| Eats at Desk | Doesn't need the dining hall |
| Iron Bladder | Doesn't need a bathroom |

## Connects to

Editors, Marketing, Offices (desks, needs, windows), Finances (salary), Prestige (better candidates), Publishers (poaching).

## Questions to explore

None open right now.
