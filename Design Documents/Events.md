# Events

See the [Events diagrams](Diagrams/Events.md) for the implementation flow. Pause for player decisions, show the consequences of two or three choices and resume after the response. Announce automatic effects without a choice. Apply each effect once in the system that owns the affected value.

## How often events happen

Roll independently before each usable tick for running player manga, including one-shots. Default 2% per title per tick, adjustable in debug. Include recovery actions in mixed plans. Skip full breaks, suspended and finished titles, and all ticks beyond the editor’s weekly budget. Only draw the eligible [event type](#series-event-selection) after success. Apply it immediately and honor any pause before continuing. Do not roll for the series again at week end.

**Shared limit.** Accept the first three successful random events per player week. Increment the counter before opening a prompt. Stop random rolls at three. At weekly close use remaining slots for active research projects (2% each), editors and marketers (0.5% each). Store the counter, roll outcome, traversal cursor and random state to resume exactly once. Reset at the next week. Exclude monthly break requests, scripted events, mandatory notices and year-end world events.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Event frequency and ordering.** At 2% per usable tick, the chance of at least one trigger before the shared cap is 14.92% over 8 ticks, 18.29% over 10 and 21.53% over 12. Compare illness, interruption rates and the share of weeks with no slots left for staff events. Verify stable order across saves and fast-forward.

### Monthly break requests

**7A · testing.** At the [monthly close](Calendar%20and%20Simulation.md#work-by-system), after week four settles, use the current stress of each player mangaka working on an active series. Check each person once. Skip optional requests for one-shots, paused series, weeks without work and editors starting or serving paid leave. Keep mandatory burnout automatic. Save pending decisions with the monthly autosave and resolve each before returning to the recap. Use only the highest threshold reached, including for fractional stress. Crossing a threshold during a work step or earlier week generates no prompt.

| Stress at month end | Chance of a break request |
| --- | ---: |
| Below 70 | 0% |
| 70 to below 80 | 15% |
| 80 to below 90 | 30% |
| 90 to below 100 | 50% |
| 100 | 100% (mandatory burnout takes priority) |

Draw one integer from 1 to 100. A roll at or below the selected percentage succeeds. Skip the draw for a guaranteed or impossible outcome. For example, at 86.5 stress a roll of 30 succeeds and 31 fails. The next check occurs at the next month end, even if stress remains in the same band. Do not repeat a check when a decision closes, a save loads or December rolls into the annual phase.

A successful check below 100 opens the [break decision](#individual-events). Apply the chosen consequences once. A refusal increases [illness risk](#increased-illness-risk) for the next four weeks. If refusal raises stress to 100, apply the normal burnout rule.

**At 100 stress**, the need for leave is certain. [Mandatory burnout](Mangaka.md#pace-stress-and-moods) still triggers during any week. If the weekly check has already scheduled the hiatus, use that single mandatory notice. Skip the optional decision and its fan, relation and refusal effects. Never delay burnout until month end.

## Which rules trigger notifications

These notifications use the event window. Their triggering rules belong to the linked systems.

| Pop-up | Rules live in |
| --- | --- |
| Burnout hiatus (stress hits 100) | [Mangaka](Mangaka.md), [Employees](Employees.md) |
| Assigned editor leaves or starts mandatory leave. Pause only for manual assignments. Delegated teams handle vacancies automatically. | [Editors](Editors.md#editor-unavailable) |
| Employee raise requests | [Employees](Employees.md#salary-and-raises) |
| Poaching offers and counter-offers | [Employees](Employees.md) |
| Advance offers at the start of the Conclusion for whole-title deals or the final 10% of fixed terms, rebids and weekly recruitment offers | [Contracts](Contracts.md#renewals-rival-bids-and-cancellation) |
| One-shot to series prompt | [Contracts](Contracts.md) |
| [Historical mangaka debut](Mangaka.md#getting-mangaka) | Mangaka |
| Annual trend selection and research reminder | [Trends](Trends.md) |
| Bankruptcy warning, loans, uncle bailout | [Finances](Finances%20and%20Economy.md) |

## Individual events

| Event | Rolled by | What happens (placeholder values) |
| --- | --- | --- |
| Break request | One month-end check per eligible player mangaka | Approve a week off to delay the release and income by one week. The title loses 2% of fans. Use [break recovery](Mangaka.md#pace-stress-and-moods) and add 5 publisher relation points before traits. Refusal adds 5 stress and costs 10 relation points. |
| Writer's block | A manga being serialized | Production pauses for 2 weeks. Apply [interruption recovery](Mangaka.md#pace-stress-and-moods) each paused week (−10 stress). The release slips by the paused time and the title stays Ongoing. [Postponement payment rules](Contracts.md#weekly-installments) apply. |
| Illness | A serialized manga | Delay the release 1, 2 or 4 weeks (common, less common or rare). Apply [interruption recovery](Mangaka.md#pace-stress-and-moods) each paused week (−10 stress). The title loses 2%, 4% or 8% of fans respectively. [The contract continues](Contracts.md#renewals-rival-bids-and-cancellation). |
| Editor eureka | An editor | +10% production on one assigned title for four weeks. |
| Editor slump | An editor | −10% production on one assigned title for four weeks. |
| Research inspiration | A research project | +15% RP for four weeks. |
| Research dead zone | A research project | −15% RP for four weeks. |
| Marketing high | A marketer | +2.5% marketing productivity for four weeks. |
| Marketing slump | A marketer | −5% marketing productivity for four weeks. |

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Recovery priority · balance check.** Mangaka applies one recovery rate per week. Mandatory burnout (−7) takes priority over an approved break, illness or writer’s block (−10). Never combine the rates. Test overlapping pauses for unexpectedly long downtime, missed releases and duplicate recovery. From 100 stress, two weeks of burnout overlapping illness should leave 86 stress.

### Independent staff and project outcomes

**7B · Option A for testing.** Keep the [weekly trigger rates and three-event limit](#how-often-events-happen). For each independent editor, research project or marketer event selected for resolution, roll 1–100 once. Use the following split. An editor outcome already selected through the [series table](#series-event-selection) keeps its result and triggering title.

| Source | Weekly trigger | 1–50 (positive) | 51–100 (negative) |
| --- | ---: | --- | --- |
| Editor | 0.5% | Eureka | Slump |
| Active research project | 2% | Inspiration | Dead zone |
| Marketer | 0.5% | Marketing high | Marketing slump |

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Balance check.** Track outcomes and their impact by source. Equal odds give symmetric editor and research modifiers. Marketing averages −1.25 percentage points per triggered event before overlap because a high adds 2.5% and a slump subtracts 5%. Check whether marketing feels too punitive, and track how often editor effects from the two sources replace one another.

**Alternatives for later testing.** B uses 60% positive (1–60) and 40% negative (61–100). [C (future test)](Ideas%20for%20Development.md#mood-based-event-probabilities) weights the result by the employee’s mood, using the mean mood of contributing researchers for a project. The mood formula is open for later testing. Use one model at a time.

### Replacing active effects

**7C · Option A (prototype).** Each character can have one active staff event effect at a time. This covers editors and marketers. Research uses the same rule per project. Every new effect replaces the previous one in full and starts a fresh four-week duration. This applies to every combination of positive and negative effects, including identical repeats. Discard the old effect and its remaining time. It never resumes.

Both independent editor events and editor outcomes from the series table use the same editor limit. The editor owns the effect and one assigned manga receives the quality change. If the new effect targets a different manga, the previous title immediately loses the old modifier. Other staff and projects keep their own effects. Resolve simultaneous events in [saved simulation order](Calendar%20and%20Simulation.md#selecting-work). The last one applied wins.

**Example.** Eureka starts on title A in week 1. In week 3 the same editor gets Slump on title B. Title A loses its +10% immediately. Title B gets −10% for weeks 3–6. A second Slump in week 5 keeps the penalty at −10% through week 8. The original expiry cannot clear the replacement.

World effects, illness risk timers and production pauses follow their own rules. Mandatory burnout still takes priority for recovery.

### Series event selection

**Prototype A.** Each triggered series draws one eligible outcome. Moving the former 25% break request to month end leaves 75 relative weight points. Keep the 2% tick trigger. 🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> Check illness frequency during balancing because its share rises from 25% to one-third when all six outcomes qualify. Use exact weights for the draw and round only for display.

| Series event on a successful tick | Relative weight | Share if all six qualify |
| --- | ---: | ---: |
| Writer’s block | 20 | 26.67% |
| Illness lasting 1 week | 15 | 20.00% |
| Illness lasting 2 weeks | 7 | 9.33% |
| Illness lasting 4 weeks | 3 | 4.00% |
| Editor eureka | 15 | 20.00% |
| Editor slump | 15 | 20.00% |
| Total | 75 | 100% |

Remove ineligible outcomes before drawing and divide each remaining weight by the eligible total. Choosing an illness row also selects its duration. Use the triggering series for an editor outcome drawn here.

**Alternative C for later testing.** If needed, increase the relative weights of negative outcomes as stress rises. Keep the base weights above for prototype testing.

### Increased illness risk

**Option A.** Change the share of illnesses within the event pool. The per-tick trigger stays at 2% under either condition.

- Refusing a break request increases risk for that manga for the next four weeks.
- The [2020 historical event](#historical-timeline) triggers at year end. The increased illness risk lasts through January–June 2021, the first six months after the trigger.

Keep the refusal timer on the affected series and the pandemic effect once for the world. Overlap counts once at 2×. Each timer runs independently. Return to normal when both expire.

After removing ineligible outcomes, find the normal share of triggered events that would be illnesses. Double that share, up to 100%. Split the illness share among eligible durations in their original proportions (15:7:3 when all qualify). Divide the remaining probability among eligible non-illness outcomes in proportion to their original weights. Keep full precision until the draw.

| Eligible outcomes | Normal illness share | Increased illness share | Remaining share for other events |
| --- | ---: | ---: | ---: |
| All six series outcomes | 25/75 = ⅓ | ⅔ | ⅓ |
| Neither editor outcome available | 25/45 = 5/9 | 100% (capped) | 0% |

With all six eligible, increased risk gives illness shares of 40% for one week, 18.67% for two weeks and 8% for four weeks. Before the three-event limit, the per-tick illness probability rises from about 0.67% to 1.33%. Other world events leave this calculation unchanged.

## World events

World events affect all publishers. Rivals skip individual events. After December closes and [annual results](Calendar%20and%20Simulation.md#boundaries-and-saves) are settled, select effects once for the next playable year. Start them in January. Skip the draw and scheduling at the end of 2029.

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

For example, roll 7 boosts new fans among all adults by 10%. Roll 25 boosts only adult women by 15%. Roll 30 reduces gains among elderly women by 15%. Match both genders for an age group, all four ages for a gender, or just one age and gender pair. Apply the selected event once to matching [fan gains](Fans.md#trend-and-readership-modifiers). Existing fans and sales are unaffected. The annual trend bonus runs separately and adds no outcomes to this pool.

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

[Employees](Employees.md), [Mangaka](Mangaka.md), [Trends](Trends.md), [Calendar and Simulation](Calendar%20and%20Simulation.md)
