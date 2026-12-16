# Events

Pause for player decisions, show the consequences of two or three choices and resume after the response. Announce automatic effects without a choice. Apply each effect once in the system that owns the affected value.

## How often events happen

For the player, roll independently each week per active series (2%), active research project (2%), editor (0.5%) and marketer (0.5%). The staffing rate assumes about 80 employees.

Resolve up to three random events per week. If more trigger, select three uniformly without replacement. Exclude scripted events, mandatory notices and year-end world events from the limit.

## Which rules trigger notifications

These notifications use the event window. Their triggering rules belong to the linked systems.

| Pop-up | Rules live in |
| --- | --- |
| Burnout hiatus (stress hits 100) | [Mangaka](Mangaka.md), [Employees](Employees.md) |
| Assigned editor leaves or starts mandatory leave. Pause only for manual assignments. Delegated teams handle vacancies automatically. | [Editors](Editors.md#editor-unavailable) |
| Raise requests | [Contracts](Contracts.md#costs-and-raises), [Employees](Employees.md#salary-and-raises) |
| Poaching offers and counter-offers | [Employees](Employees.md) |
| Advance offers at the start of the Conclusion for whole-title deals or the final 10% of fixed terms, rebids and weekly recruitment offers | [Contracts](Contracts.md#renewals-rival-bids-and-cancellation) |
| One-shot to series prompt | [Contracts](Contracts.md) |
| Parody mangaka arrival (Historical world) | [Mangaka](Mangaka.md) |
| Annual trend selection and research reminder | [Trends](Trends.md) |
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

### Series event selection

**Prototype A.** Keep the weekly trigger at 2% per active series. For each triggered series, choose one eligible outcome using the weights below. These percentages describe the split when all outcomes qualify.

| Series event | Selection weight |
| --- | ---: |
| Break request | 25% |
| Writer’s block | 20% |
| Illness lasting 1 week | 15% |
| Illness lasting 2 weeks | 7% |
| Illness lasting 4 weeks | 3% |
| Editor eureka | 15% |
| Editor slump | 15% |
| Total | 100% |

Remove ineligible outcomes before drawing. Divide each remaining weight by the sum of eligible weights. If only the break request is unavailable, the total weight is 75. Illness then accounts for 25/75 of triggered events. Choosing an illness row also selects its duration. Use the triggering series for an editor outcome drawn here.

**Alternative C for later testing.** If needed, increase the relative weights of negative outcomes as stress rises. Keep the base weights above for prototype testing.

### Increased illness risk

**Option A.** Keep the weekly series event trigger at 2%. Apply the same illness rule when either condition is active.

- Refusing a break request increases risk for that manga for the next four weeks.
- The [2020 historical event](#historical-timeline) triggers at year end. The increased illness risk lasts through January–June 2021, the first six months after the trigger.

For testing, overlapping effects count once at 2×. Each timer runs independently. Return to normal when both expire.

After removing ineligible outcomes, find the normal share of triggered events that would be illnesses. Double that share, up to 100%. Split the illness share among eligible durations in their original proportions (15:7:3 when all qualify). Divide the remaining probability among eligible non-illness outcomes in proportion to their original weights. Keep full precision until the draw.

| Eligible outcomes | Normal illness share | Increased illness share | Remaining share for other events |
| --- | ---: | ---: | ---: |
| All | 25% | 50% | 50% |
| All except break requests | 25/75 = ⅓ | ⅔ | ⅓ |

With all outcomes eligible, the 50% illness share gives 30% for one week, 14% for two weeks and 6% for four weeks. The weekly chance of triggering an illness before the three-event limit rises from 0.5% to 1%. Other world events leave this calculation unchanged.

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

In a Dynamic economy, make one additional shared year-end check. [Trends](Trends.md) handles genre changes separately.

1. **Occurrence.** Roll 1–100 once for the whole pool. On 1–15 choose an event. On 16–100 stop. The 15% chance stays fixed as the pool grows.
2. **Selection.** Choose uniformly among eligible boosts and problems. Use the 1–30 table when all qualify. Skip the draw if none qualify.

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

Use the target plus Boost or Problem as the placeholder name. Each selected event lasts six months (24 game weeks) from January through June following the roll. These are prototype values.

| Roll | Target | Boost | Problem |
| --- | --- | ---: | ---: |
| 1–2 | Research points generated | +10% | −10% |
| 3–14 | New fans in one age group or one gender | +10% | −10% |
| 15–30 | New fans in one age and gender combination | +15% | −15% |

For example, roll 7 boosts new fans among all adults by 10%. Roll 25 boosts only adult women by 15%. Roll 30 reduces gains among elderly women by 15%. Apply the selected event once to matching [fan gains](Fans.md#trend-and-readership-modifiers). Existing fans and sales are unaffected. The annual trend bonus runs separately and adds no outcomes to this pool.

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
