# My Manga Publisher: Events

Dec 14, 2026 · @Will

Events are pop-ups that put a decision in front of the player: the game auto-pauses, shows 2 or 3 choices with trade-offs, and resumes once the player picks. My Manga Publisher is a real-time manga publishing tycoon in Unity, starting in rural Japan in 1980. [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU).

## How events work

- An event auto-pauses the game and offers 2 or 3 choices, each with a clear trade-off.
- Events are how the systems push on each other: a choice changes values that other systems own, such as mangaka moods and stress, fans, cash and relations.
- All numbers in this doc are placeholders until playtesting.

## How often events happen

The more the player has going on, the more events happen. There is no fixed rate.

- Each active thing rolls a small chance for a random event each week:
  - each manga being serialized: 2%
  - each research project: 2%
  - each editor and each marketer: 0.5% (a big company can have around 80 staff, so this stays low)
- At most 3 random events can fire in one week.
- World events (market and history) are rolled once a year instead, at year end (see World events).

## What this doc owns

This doc owns random and scripted events: what can happen, how often, and what each choice does. Rules that other systems already run reach the player through the same pop-up, but their rules live in their own docs.

| Pop-up | Rules live in |
| --- | --- |
| Burnout hiatus (stress hits 100) | [Mangaka](https://claude.ai/artifact/Sf2YWEiFSFLBFMjUjYELJh) |
| Raise requests | [Mangaka](https://claude.ai/artifact/Sf2YWEiFSFLBFMjUjYELJh), [Editors](https://claude.ai/artifact/3ktgYu3mHnVNQZiraxmTp8) |
| Poaching offers and counter-offers | [Editors](https://claude.ai/artifact/3ktgYu3mHnVNQZiraxmTp8) |
| AI publisher bids near contract end | [Contracts](https://claude.ai/artifact/SH2FTbtnZnMaJKEqDSDKxw) |
| One-shot to series prompt | [Contracts](https://claude.ai/artifact/SH2FTbtnZnMaJKEqDSDKxw) |
| Parody mangaka arrival (Real-life world) | [Mangaka](https://claude.ai/artifact/Sf2YWEiFSFLBFMjUjYELJh) |
| Yearly trend change and year-end news report | [Trends](https://claude.ai/artifact/H46Uea9is9VQrXXQ6Cuyg9) |
| Bankruptcy warning, loans, uncle bailout | [Finances](https://claude.ai/artifact/Djidb4KSFD8WUgM8iDVeLR) |

## Starting events

A small starting set. More events come later.

| Event | Rolled by | What happens (placeholder values) |
| --- | --- | --- |
| Break request | A manga whose mangaka is highly stressed | The mangaka asks to skip this week. Postpone: the release moves back 1 week (no income from that chapter this week), the manga loses 2% of its fans, stress drops a lot, and relation with the mangaka rises. Refuse: stress +5 and relation -10. |
| Writer's block | A manga being serialized | The mangaka makes half points for 2 weeks, unless the player gives them a week off (handled like a postponed week). |
| Illness | A manga being serialized | The mangaka is out and the release is delayed: 1 week (common), 2 weeks (less common) or 4 weeks (rare). That manga loses 2%, 4% or 8% of its fans to match. |
| Editor eureka | An editor | +10% quality on one of their manga for 1 month. |
| Editor slump | An editor | -10% quality on one of their manga for 1 month. |
| Research inspiration | A research project | Research points +15% for 1 month. |
| Research dead zone | A research project | Research points -15% for 1 month. |
| Marketing high | A marketer | Marketing productivity +2.5% for 1 month. |
| Marketing slump | A marketer | Marketing productivity -5% for 1 month. |

**Event chain:** refusing a break request doubles that manga's illness chance for the next 4 weeks. More chains can come later.

## World events

World events hit every publisher. They are checked once a year, at year end. AI publishers only get world events; they have no events of their own.

| Event | Chance at each year end (placeholder) | What happens (placeholder values) |
| --- | --- | --- |
| Market boom | 5% | All sales +10% for 6 months. |
| Recession | 5% | All sales -10% for 6 months. |
| History moment | Real-life world: its real year. Dynamic world: 2.5% each. | A real-era moment, such as the rise of anime adaptations, home internet or smartphones. Effects in History moments below. |

- **Real-life world:** history moments fire at year end of their real year.
- **Dynamic world:** the pool holds the real history moments plus a few made-up world events. Dates are not used: each event has a 2.5% chance (placeholder) to fire at every year end.

### History moments

Each moment fires at most once per game. Its effects stack with any boom or recession running at the same time. All values are placeholders.

| Year (Real-life world) | Moment | Effect | Lasts |
| --- | --- | --- | --- |
| 1991 | Japan's bubble economy bursts | All sales -15%. Mangaka asking prices -10% (talent is cheaper). | 1 year |
| 1995 | Weekly magazine golden age (top magazine hits record circulation) | All sales +10%. Teen boys gain +10% more new fans. | 1 year |
| 1997 | Asian financial crisis | All sales -5%. Loan interest +2 points. | 6 months |
| 1999 | Mobile internet arrives in Japan | Research points +10% (new tech to study). | 1 year |
| 2008 | Global financial crisis | All sales -10%. Loan interest +2 points. | 1 year |
| 2012 | Smartphones and digital manga take off | Adults gain +10% more new fans. | 1 year |
| 2020 | Pandemic lockdowns and a manga sales record | All sales +15%. Illness chance doubled for the first 6 months. | 1 year |

## Decade-in-review

Every 10 years (1990, 2000, 2010, 2020) the player gets a breakdown of how the last 10 years went. The UI, art and music changes each decade are in the [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU). The decade-in-review shows:

- the player's sales, fans and prestige over the 10 years
- their best manga and best mangaka of the decade
- awards won
- the publisher ladder at the start and end of the decade

## Connects to

Mangaka, Editors, Contracts, Fans, Marketing, Trends, Publishers, Finances.

## Questions to explore

No open questions for now.
