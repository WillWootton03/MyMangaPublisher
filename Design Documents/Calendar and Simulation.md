# Calendar and Simulation

## The simulation clock

Each month has four weeks, each quarter 12, each year 48 and each decade 480. January covers weeks 1–4 and December weeks 45–48. Close the month every fourth week.

Measure elapsed time in game weeks. A four-week term can cross a reporting boundary without changing length.

One office day represents one game week. At 1×, allow 8 seconds for arrival, 30 seconds for work and 8 seconds for departure. The sun and progress bar span all 46 seconds. At 2× the full day takes 23 seconds and at 3× it takes 15⅓ seconds. Scale all three periods together. Arrival and departure earn no production, research or event ticks. After departure, close the week, then any due month and year. Begin the next morning after any required pauses.

Preserve the office phase and progress through a commute or work step on pause and loading a save. A manual debug step skips travel time. Fast-forwarding through a week runs only its remaining work and closes it once.

The top-right controls use the current decade’s theme. Show the week of the month, month, year, a continuous weekly progress bar without tick marks, play/pause, three speed buttons and the game menu. Space or 0 toggles pause. The number row and numpad keys 1, 2 and 3 select speed and resume play. In build mode, Ctrl+1, Ctrl+2 and Ctrl+3 select desk, chair and room. Ignore these shortcuts while typing. The game menu and settings suspend time and preserve the player’s pause choice.

Pause automatically for decisions the player must make. [Delegated decisions](Teams.md#delegation) leave the clock running. Fire one work step at each boundary k/12 of the working period for k = 1…12. At 1× the first tick completes at 10.5 seconds and the last at 38 seconds. Intervals are 2.5, 1.25 and 5/6 seconds respectively. Keep partial progress through speed changes and pauses. Production advances in full steps. Research uses the same clock and can [complete within a step](Research.md#immediate-completion).

| Interval | Scheduled work |
| --- | --- |
| Release | Preserve the prior arc mean and count. Record [chapter quality](Chapter%20Quality.md) and popularity, then credit [full sales revenue](Sales.md#release-timing), [fan changes](Fans.md) and publication XP once in the actual release week, before monthly or annual close. At arc completion, also resolve the [arc and ending rules](Manga.md#from-pitch-to-ending). |
| Weekly | On allocated work ticks accumulate [production points](Chapter%20Quality.md#modifiers-and-diminishing-returns) for each active player chapter before resolving its release. Read final room essentials, shared mood scores for the occupied office tier and office needs for one [weekly staff update](Employees.md#office-needs). An incomplete workroom forces mood to zero. In year one, check for each required service room. The full model checks capacity and includes direct stress and relation penalties. Update mangaka state, award [editor support XP](Employees.md#task-based-skill-xp) for active production, check events, post remaining income and costs, and check cash. Resolve any completed release before a [mangaka burnout hiatus](Mangaka.md#pace-stress-and-moods) starts next week. |
| Monthly | After week four, rank monthly releases and queue sales-only invitations, then check [break requests](Events.md#monthly-break-requests) once per eligible player mangaka. Apply monthly employment gains, check [candidate expiry](Employees.md#tracking-unemployment), roll [pitches](Editors.md#pitches), settle due rival moves and apply fan drift. Collect [loan payments](Finances%20and%20Economy.md#ledger-and-starting-cash) before closing the month and issuing the report. |
| Yearly | Close December, calculate [fan points](Prestige%20and%20Progression.md#annual-fan-points), hold [awards](Awards.md) and apply any decade rewards. Rank publishers, update prestige and save closing fan totals. Archive the closing trends. Choose [trends](Trends.md) and [world events](Events.md#world-events) only if another playable year follows. |
| Every ten years | Review performance and update presentation, market assumptions and available equipment. |

## Simulation components

[Calendar diagram](Diagrams/Calendar%20and%20Simulation.md) · [Performance targets and alerts](Performance.md)

The calendar drives one simulation for the entire world. A system owns its gameplay rules. The calendar decides when that system receives work. Reports read completed results.

| Component | Responsibility | Example |
| --- | --- | --- |
| `SimulationManager` | Advance the shared clock, coordinate the twelve work ticks, dispatch due work by phase, await required decisions and finalize each boundary once. | A weekly release finishes before a burnout hiatus starts next week. |
| Period processors | Run the [ordered calls](#period-processors) for the current boundary under the manager. | The weekly processor advances contract payroll once before Finances posts it. |
| `SimulationScheduler` | Group dated work by absolute game week and phase. Replace or cancel entries when conditions change. | Only the new date can publish a postponed chapter. Its separate deadline check keeps the original slot. |
| `ActiveCollections` | Maintain reusable groups of IDs for recurring work. Membership changes when the owning system changes state. | An editor entering leave moves out of production support and into recovery. |
| System resolvers | Process one eligible batch using the owning document’s rules. Return changes, new due dates and any required decisions. | Employee and mangaka stress use different rules under the same weekly dispatch. |

### Period processors

`SimulationManager` owns the only clock. It calls the following helpers in order, waiting for each applicable phase to finish. Each helper keeps one ordered list of named system calls. Every recurring system enters through that list. The scheduler supplies due jobs and active collections supply eligible records. A system resolver owns the calculation. Reports and UI actions never run a period processor.

| Entry point | Order of calls |
| --- | --- |
| `WeeklyProcessor.AdvanceWeek` | Dispatch the twelve work ticks as time advances. Inside each step, process due research credits before any simultaneous deadlines. Resume the remaining fraction after a required decision. Handle dated jobs in their phase, including deadlines, direct recruitment bids and vacancies. Dispatch [mangaka retirement checks](Mangaka.md#retirement-and-replacement) only for birthdays due, before new signings or renewals. Resolve deferred retirements on contract closure. Close player production and run [rival production](Publishers.md#rival-series-simulation) once, including titles between releases. Use the saved scores for due releases, check [missed publication slots](Relationships.md#missed-publication-deadlines), then process [running campaign expiries](Marketing.md#running-campaign-duration) even in weeks without releases. Call [OfficeNeeds.Shortages](Offices.md#rooms) once per player office before settling staff. Skip rival facilities. Resolve mangaka, support XP, recovery and weekly events. Resolve each [due advance bidding round](Contracts.md#weekly-acceptance-check) once before processing contract expiries. Call `ContractBook.AdvanceWeek` once per publisher. Pass returned installments to Finances, post remaining charges, update the expense cache and check cash once. |
| `MonthlyProcessor.CloseMonth` | After every fourth completed week, settle [monthly release rankings](Sales.md#sales-history) and queue any [sales-only invitations](Contracts.md#one-shot-catalog-and-serialization). Run break checks, [employment relation gains](Relationships.md#processing), candidate expiry, pitch rolls, [due rival moves](Publishers.md#rival-office-moves), fan drift and loan collection. Close the ledger, then issue the monthly report with [provisional standings](Prestige%20and%20Progression.md#monthly-standings). Fan points remain pending and tiers stay unchanged. |
| `YearEndProcessor.CloseYear` | After the December report, calculate fan points, score awards, apply due decade rewards, rank publishers at full precision, apply tier changes and their fan adjustments once, update capacity and save closing totals. Complete reports and prepare the next playable year before clearing annual data. End in December 2029 without scheduling 2030. |

**Finding a missed call.** Start at the [dispatch trace](Performance.md#period-dispatch-trace) for the absolute week, processor and task. Each call has a stable identity. Preserve the next unfinished call, committed results and pending decision across a pause or reload. Resume there without repeating earlier work. A system may handle its own substeps but may never start another period pass. Add new recurring work to the appropriate list and its expected-call test together.

### Selecting work

Use the [period processors](#period-processors) for all recurring dispatch. The following rules select records for each call.

1. **Recurring work.** Update membership on signing, assignment, pause, recovery, resumption, closure, leave or retirement. Iterate only the relevant groups. Keep the publisher’s existing active contract list as its source. Do not duplicate the roster or rebuild all groups every week.
2. **Dated work.** Use an absolute week across year boundaries. Give each job a stable identity, owner, phase and due date. Replace obsolete jobs and recheck eligibility before execution. Use separate identities for simultaneous causes such as two research deadlines. A delayed or canceled job cannot fire on its original date.
3. **Immediate changes.** Apply a relation change, capacity check or cache correction through the affected records on the triggering action. A monthly, annual or decade pass runs only at its boundary. Room edits and staffing changes update capacity counts only. Resolve [office shortages](Employees.md#office-needs) once at weekly close. The [monthly candidate scan](Employees.md#tracking-unemployment) is intentional.
4. **Run once.** If a scheduled notification and active collection refer to the same work, the notification makes it eligible and one resolver applies it. Distinct effects on the same person still count. Process in stable order, including tie breaks. Stage membership changes safely between phases. Preserve random draws across pauses and reloads.

### Work by system

| Trigger | Systems and eligible work |
| --- | --- |
| Setup or player action | [Settings](Settings.md#settings-lookup-and-validation) validates setup, loads and configuration changes. Period processors read cached values without revalidating them. Use the current absolute week for prospective edits. Game Modes and Tutorial listens for relevant mission events. Offices and Teams update affected capacity, room effects and delegation when assignments or layouts change. [Teams](Teams.md#senior-editor-availability) routes new decisions to the player during a lead’s absence. Employees applies any proposed lead-only room stress once at weekly close. |
| Work steps | Skip player titles past their weekly tick budget. For each running title still within budget, run the [series event check](Events.md#how-often-events-happen) while under the shared limit. Respect any immediate pause. Dispatch its allocated work or recovery once. Research credits staffed projects up to the next completion, output change or step boundary. Process equal-time contributions together. Check each credit immediately. Reuse locked arc values. Story Arcs evaluates proposals only at a selection or decision. |
| Publication | Manga resolves a due release. Apply marketing at its defined steps, settle sales once, then pass buyers by source to Fans for conversions and losses. Trigger relationships and employee and mangaka progression. [Prestige](Prestige%20and%20Progression.md#release-scoring) records the final chapter score and revenue once. For rivals, use the saved chapter score from weekly close. Never score the same release twice. |
| Serialized arc boundary | After the final release and its rewards, Manga checks the ending notice first. Only a continuing title needing a regular choice generates [one proposal set](Story%20Arcs.md#choosing-the-next-arc). Resume a pending choice without rerolling. Do no proposal work on ordinary chapters or one-shots. |
| During the week | Employees and Mangaka update eligible staff, work and recovery. Editors handle uncovered titles and due pitch deadlines. Teams route decisions. Events checks the eligible player groups. The contracts system resolves open bids and active agreements. Finances and Economy posts each charge once. At weekly close, include [overloaded rival editors](Publishers.md#temporary-overload-after-relegation) in the stress update and check [rival bankruptcy](Publishers.md#rival-bankruptcy) from the same weekly cash result. |
| Month end | One break check per eligible player mangaka, employee candidate scan, editor pitch rolls with capacity (including rivals), due rival office moves, monthly employment gains, eligible fan drift, loan payments and reporting. Use the settled month’s four weeks for recap market share and top five titles, keep the separate 12-week competitive ranking, then release the individual sales rows. |
| Year end | Awards and prestige calculations use saved results. Publishers apply the new rival editor limit immediately after tier changes and schedule each rival move through `SimulationScheduler` for a playable month close. Before annual counters reset, [Trends](Trends.md#annual-selection-and-tiebreakers) archives the closing pair and uses Sales and Manga for ranked selections. Trends and Events prepare effects only for a playable year. On a decade change, update population and baseline readers before applying the new pair. |
| Decade end | Within the year-end sequence, award Legends and publisher rewards before ranking. Prepare the era review from saved results. |
| On demand | Retrieve the requested report, profile, Top 50 sort or chapter history. A read never advances the simulation or repeats a random choice. |

### Stress example

Use the editor’s [8–12 tick budget](Editors.md#skills) for each player manga independently. A title with budget N acts on ticks 1 through N in order. The calendar continues through tick 12 for other titles and research. Save the ordered allocation, spent ticks and remaining work before any decision. Only production ticks earn points and incur work stress. Recovery ticks restore the assigned value. Never replay a missed or spent tick after a reassignment. Stop work for a paused title. At close, batch affected mangaka through `MangakaRoster.WeeklyUpdate` for downtime, support and burnout checks only. Resolve employee stress once under [Employees](Employees.md#stress). Skip idle candidates and retired staff. Exclude rivals from the player tick loop. The [rival weekly calculation](Publishers.md#rival-series-simulation) splits capacity by percentage, credits work using opening values and applies the net condition changes once per eligible title. Only a due publication draws the rival final-quality factor. Keep any due payment, deadline or notification work.

A [mangaka](Mangaka.md#pace-stress-and-moods) at 100 stress enters burnout the following week. Ten recovery weeks at −7 reach 30. For the prototype, keep recovery in the active batch. For a fixed rate, a future optimization can calculate stress from the start week and schedule a return. If the rate changes, settle elapsed weeks first and replace the due date. Never apply both paths. Illness and writer’s block recover −10 stress per week. Burnout takes priority.

### Boundaries and saves

**Persistent studio saves.** Save from the game menu or Reports. A studio may have multiple named manual saves. Replacing one requires confirmation. Each new playthrough has its own identity, even with an identical seed and company name. One separate autosave per studio rolls forward after month close, any year close and the calendar change. The recap shows whether the write succeeded.

**Continue** opens the newest valid save across all studios. **Load Game** selects a specific file. Loading during a game requires confirmation. Restore the selected speed and pause at the recorded position. Rebuild the office, room types, doors, windows, finishes, attachments, paid prices and workstation IDs. Restore employee arrivals in progress. Keep Build undo and redo empty. Do not charge for reconstruction.

Keep the clock order above even when distributing independent calculations across frames. Record one release per due title, with [sales before new fans](Manga.md#from-pitch-to-ending). Respect the [shared three-event limit](Events.md#how-often-events-happen) across tick and week-end triggers. Charge each publisher once. **Close in order: week → month → year.** Finish every week 48 release, including monthly chapters due in December week 4, before closing December and issuing its report. Then calculate annual fan points and run [awards](Awards.md#ceremony). A final chapter released that week puts its arc in the current year’s Best Arc pool. A chapter postponed to January counts in the new year. Keep annual results available throughout the monthly rollover. Apply decade rewards within that annual sequence before ranking. Retain closing totals until all reports and next-year calculations have read them.

Pause at the current decision when manual input is needed. Resume from that point. Save the absolute week, work step, elapsed fraction of that step, phase, current title and action cursor, events already triggered this week, pending decisions, committed progress, random state and due dates that cannot be reconstructed. On load rebuild derived groups, scheduled work and caches from the authoritative records. Verify no missed or duplicate work across the boundary. After the final 2029 review, schedule no 2030 work.

## Release schedules

For a full year of uninterrupted production, all three schedules use 576 clock ticks and 384–576 usable ticks per title. Delays and breaks can reduce actual output.

| Schedule | Weeks per chapter | Clock ticks per chapter | Releases per month | Releases per year |
| --- | ---: | ---: | ---: | ---: |
| Weekly | 1 | 12 | 4 | 48 |
| Every two weeks | 2 | 24 | 2 | 24 |
| Monthly | 4 | 48 | 1 | 12 |

A monthly chapter uses four consecutive production weeks. There are no automatic rest weeks or fifth-week production bonuses.

## Reports

**First-year recap in Unity.** After any pending [break decisions](Events.md#monthly-break-requests), review starting and ending cash, signed total change, debt, publisher fans and their change. Green means a gain and red means a loss. Keep operating profit and expenses only in the [Total Change pop-out](Game%20UI%20Design.md#month-recap-and-year-in-review). Hover Fan Change for series and publisher gains or losses. Keep all inbox notices and scroll only beyond two. Show copies and revenue for the five bestsellers, the highest-quality chapter and the best arc completed in the period. Use the month’s four weeks for market share and replace it with the top revenue title on annual recaps. The final month opens the year summary with a December toggle. Sum flows across the year, use December balances, and combine sales by title before ranking. Reports can reopen the summaries without advancing time. Standings and awards belong to Phase 4.

| Report | When | Contents |
| --- | --- | --- |
| Monthly | After each fourth week | Cash balances and Total Change with income, costs and [operating profit](Finances%20and%20Economy.md#monthly-operating-profit) on hover only, debt, fan totals and changes, four-week market share, [prestige standings](Prestige%20and%20Progression.md#monthly-standings) with rank out of all publishers, current tier, points and monthly change, plus the player’s five best-selling manga |
| Year-end news | After annual results | Final prestige points, rank and confirmed tier, promotions, relegations and, only for a playable next year, a reminder to [research the new trends](Research.md#annual-market-trend-research) without revealing them |
| Decade review | Start of 1990, 2000, 2010 and 2020, then end of 2029 | Previous decade’s sales, fans, prestige, best manga and mangaka, awards, opening and closing publisher rankings |

The decade review reports [publisher rewards](Mangaka.md#publisher-decade-rewards) already credited at year end. Never award them twice.

## Campaign ending

January 1980 through December 2029 gives 50 years, 600 months, 2,400 playable weeks and 28,800 clock ticks per continuous production slot. All five decades are playable unless bankruptcy ends the Campaign.

Complete the normal 2029 year-end sequence through the final standings. Show the 2020–2029 review and end the Campaign before 2030.

## Related documents

[Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md), [Events](Events.md), [Finances and Economy](Finances%20and%20Economy.md), [Awards](Awards.md), [Prestige and Progression](Prestige%20and%20Progression.md)
