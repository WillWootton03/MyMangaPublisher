# Events

Pause for decisions, show the consequences of two or three choices and resume after the response. Announce automatic effects without a choice. Apply each effect once in the system that owns the affected value.

## How often events happen

Roll independently each week for every active series (2%), active research project (2%) and editor or marketer (0.5% each). The staffing rate assumes a company of about 80 employees.

Run up to three random events. If more trigger, select three uniformly without replacement and discard the rest. Scripted events, mandatory notices and year-end world events are separate.

## Which rules trigger notifications

These notifications use the event window. Their triggering rules belong to the linked systems.

| Pop-up | Rules live in |
| --- | --- |
| Burnout hiatus (stress hits 100) | [Mangaka](Mangaka.md), [Employees](Employees.md) |
| Raise requests | [Contracts](Contracts.md#costs-and-raises), [Employees](Employees.md#salary-and-raises) |
| Poaching offers and counter-offers | [Employees](Employees.md) |
| AI publisher bids near contract end | [Contracts](Contracts.md) |
| One-shot to series prompt | [Contracts](Contracts.md) |
| Parody mangaka arrival (Historical world) | [Mangaka](Mangaka.md) |
| Yearly trend change and year-end news report | [Trends](Trends.md) |
| Bankruptcy warning, loans, uncle bailout | [Finances](Finances%20and%20Economy.md) |

## Individual events

| Event | Rolled by | What happens (placeholder values) |
| --- | --- | --- |
| Break request | A highly stressed mangaka | Approve a week off to delay the release and income by one week. The title loses 2% of fans. Use [break recovery](Mangaka.md#pace-stress-and-moods) and add 5 publisher relation points before traits. Refusal adds 5 stress and costs 10 relation points. |
| Writer's block | A manga being serialized | The mangaka makes half points for 2 weeks, unless the player gives them a week off (handled like a postponed week). |
| Illness | A serialized manga | Delay the release 1, 2 or 4 weeks (common, less common or rare). The title loses 2%, 4% or 8% of fans respectively. [The contract continues](Contracts.md#renewals-rival-bids-and-cancellation). |
| Editor eureka | An editor | +10% quality on one assigned title for four weeks. |
| Editor slump | An editor | −10% quality on one assigned title for four weeks. |
| Research inspiration | A research project | +15% RP for four weeks. |
| Research dead zone | A research project | −15% RP for four weeks. |
| Marketing high | A marketer | +2.5% marketing productivity for four weeks. |
| Marketing slump | A marketer | −5% marketing productivity for four weeks. |

**Event chain.** Refusing a break request doubles that manga's illness chance for the next 4 weeks. More chains can come later.

## World events

World events affect all publishers. Rivals skip individual events.

The [economy setting](Game%20Modes%20and%20Tutorial.md#new-game-setup) is independent of the world roster. Apply one economy throughout the Campaign. Historical and random market effects never stack.

| Economy | Year-end check |
| --- | --- |
| Historical | Apply the events scheduled for that year. Skip the random market roll. |
| Dynamic | Make one market roll. Exclude historical economic events, including random versions of those events. |

A historical 1991 year-end triggers the scheduled 15% sales reduction. A dynamic 1991 year-end uses only the market roll for sales.

### Dynamic economy only

Roll one whole number from 1 to 100 at year end for all publishers. Both endpoints count.

| Roll | Market outcome | Chance | Effect |
| --- | --- | --- | --- |
| 1–5 | Market boom | 5% | All sales rise by 10% for 6 months. |
| 6–10 | Recession | 5% | All sales fall by 10% for 6 months. |
| 11–100 | Neither | 90% | No change from the market roll. |

### Dynamic research and readership events

Make one additional shared year-end check in a Dynamic economy. [Trends](Trends.md) handles genre changes separately.

1. **Check whether an event occurs.** Use a 15% annual chance for the entire pool (playtesting value). Roll one whole number from 1 through 100. On 1–15, choose one event. On 16–100, stop without an event. Adding outcomes never increases this chance.
2. **Choose one outcome.** Give every eligible Boost and Problem equal probability. With all 30 outcomes eligible, roll a whole number from 1 through 30 using the table below. If fewer are eligible, choose uniformly from those remaining. Skip the draw if none qualify.

| Target | Boost roll | Problem roll |
| --- | ---: | ---: |
| Research | 1 | 2 |
| Children | 3 | 4 |
| Teens | 5 | 6 |
| Adults | 7 | 8 |
| Elderly readers | 9 | 10 |
| Male readers | 11 | 12 |
| Female readers | 13 | 14 |
| Boys (children) | 15 | 16 |
| Girls (children) | 17 | 18 |
| Teen boys | 19 | 20 |
| Teen girls | 21 | 22 |
| Adult men | 23 | 24 |
| Adult women | 25 | 26 |
| Elderly men | 27 | 28 |
| Elderly women | 29 | 30 |

Use the target plus Boost or Problem as the placeholder name. Research Boost adds 10% RP. Research Problem reduces RP. Audience effects change new series and publisher fan gains for [matching readers](Fans.md#reader-market). Existing fans and sales are unaffected.

For example, roll 7 boosts new fans among all adults. Roll 25 boosts only adult women. A 10% boost turns 100 matching new fans into 110. Apply the selected effect once, even when a reader belongs to several groups.

### Historical timeline

In a Historical economy, each event triggers once at the end of its listed year. Dates and effects are provisional.

| Year | Moment | Effect | Lasts |
| --- | --- | --- | --- |
| 1991 | Japan's bubble economy bursts | All sales -15%. Mangaka asking prices -10% (talent is cheaper). | 1 year |
| 1995 | Weekly magazine golden age (top magazine hits record circulation) | All sales +10%. Teen boys gain +10% more new fans. | 1 year |
| 1997 | Asian financial crisis | All sales -5%. Loan interest +2 points. | 6 months |
| 1999 | Mobile internet arrives in Japan | Research points +10% (new tech to study). | 1 year |
| 2008 | Global financial crisis | All sales -10%. Loan interest +2 points. | 1 year |
| 2012 | Smartphones and digital manga take off | Adults gain +10% more new fans. | 1 year |
| 2020 | Pandemic disruption and increased manga demand | All sales +15%. Illness chance doubled for the first 6 months. | 1 year |

## Related documents

[Employees](Employees.md), [Mangaka](Mangaka.md), [Trends](Trends.md), [Calendar and Reporting](Calendar%20and%20Reporting.md)

## Open questions

**69A.** What size and duration should the Research Problem and audience Boosts and Problems use? How long should the +10% Research Boost last?

**69B.** How should a triggered series event be split among eligible outcomes, including the 1-, 2- and 4-week illness lengths? How should doubled illness odds affect that selection?
