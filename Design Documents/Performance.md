# Performance

[Timing targets](#timing-targets) · [Debug view](#debug-view) · [Debug console](#debug-console) · [Failure rules](#failure-rules) · [Test plan](#test-plan) · [Workloads](#workloads) · [Results](#results) · [Monthly fan decline](#monthly-fan-decline)

**Design specification for the Unity prototype.** Keep the simulation responsive on a modest PC, including the final years of the Campaign. [Calendar and Simulation](Calendar%20and%20Simulation.md#simulation-components) owns execution order and work selection. This document owns measurement, test limits and follow-up. All limits are provisional. No full-game measurements exist yet. The testing rules below describe the planned behavior of the debug tools and test runner.

## Timing targets

Measure elapsed processing time in milliseconds. The target applies to the 95th percentile (p95). The maximum applies to every individual sample. Sort the samples and use position `ceil(0.95 × count)`, counting from 1. Never average percentiles across machines, builds, speeds or scenarios.

| Simulation boundary | Target p95 | Maximum | Include |
| --- | ---: | ---: | --- |
| Ordinary week | 2 ms | 10 ms | All twelve work ticks, releases, state updates, events and ledger |
| Month end | 5 ms | 20 ms | Entire closing week, monthly work and report data |
| Year end | 50 ms | 250 ms | Entire December close, awards, rankings and next-year setup when applicable |
| Decade end | 100 ms | 500 ms | Entire closing year-end boundary, decade rewards, review data and final standings when applicable |

**Use one overall limit per week.** Classify by the largest boundary reached. Week 48 of 1989 uses the decade limit. Its ordinary weekly work still has a separate 2/10 ms check. Time each smaller phase for diagnosis. Never add the same measured span twice or grant the sum of the four budgets. Include elapsed work from earlier frames of the same week, synchronous waits and garbage collection. Exclude deliberate clock pacing, player input waits and presentation time such as the awards ceremony. Track the longest uninterrupted frame separately so spreading work cannot hide a freeze.

### Additional proposed targets

These are starting points for testing. Revisit them when we have a measured baseline on the reference PC. A system passing its individual check must still fit the overall week.

| Measurement | Target p95 | Maximum | Test conditions |
| --- | ---: | ---: | --- |
| Staff and mangaka stress and mood | 0.25 ms | 1 ms | All affected people in the standard workload, measured together |
| Weekly payroll | 0.25 ms | 1 ms | 500 active agreements, including removals and next-week cache updates |
| [Monthly fan decline](#monthly-fan-decline) | 0.23 ms | 0.40 ms | Full pass with 5–11 publishers and 10 two-topic titles each. Includes coverage and source updates. |
| Monthly candidate scan | 0.5 ms | 2 ms | 500 staff. Time replacement generation separately within the month budget |
| Top 50 sort or chapter history | 50 ms | 150 ms | Request to usable list, one sort or one title at a time, with 10,000 archived titles |
| Gameplay frame | 16.67 ms | 33.33 ms | Player build at 1080p during ordinary play and automatic calendar transitions at 1×, 2× and 3× |
| Manual save | 1,000 ms | 3,000 ms | Late Campaign, request through successful file close |
| Load | 2,000 ms | 5,000 ms | Same save, request through playable state including rebuilt collections and schedules |

For a long close, split independent work across frames and publish the result only at a consistent boundary. Keep player input and rendering responsive. During explicit load screens measure load separately. A background save during normal play still counts toward the frame limit.

**Allocation and memory checks.** Aim for 0 bytes of recurring managed allocations in the warmed-up scheduler and active-list traversal. Flag any recurring allocation there for review. Report gameplay record creation, debug capture and UI allocations separately. Compare retained memory after identical load, play and unload cycles. Investigate growth over five cycles after warm-up. Fail on confirmed leaked records, duplicate subscriptions or accumulating expired jobs. Record actual RAM, save size and history payload separately. Set total RAM limits only after profiling.

## Debug view

**Debug Mode.** In the Unity Editor and development builds, use F3 or the Debug Mode checkbox on Main Camera → Office Grid Preview. It starts enabled for prototyping. Switching it off hides the seed and scenario controls, stops [roster search warnings](#directory-searches) and disconnects the timing listener without changing the roster or clock. Release builds always run with debug mode off.

**Clock timing popups.** While Debug Mode is on, Show Timing Popups displays the latest completed tick and its processing time at bottom right. At weekly close, the top center shows the closing date, the mean of the twelve tick durations, the weekly close alone and their combined weekly total (all twelve ticks plus weekly close). Show month and year close times separately only when they run. Measure synchronous processor work in milliseconds with a monotonic stopwatch, excluding pacing, player pauses and drawing the popups. These samples help diagnose processing costs. The overall boundary limits above still apply.

**Production regression.** Log active titles, clock ticks, allocated actions by type, event attempts, accepted events and elapsed time. Check all five editor budgets, a last-tick pause and a midweek reload after two events. Reject duplicate actions, repeated recovery, an extra random event, post-cap rolls and full roster scans. Compare normal speed, accelerated play and skip-to-release with the same seed. Include all 12 dispatches in the ordinary week budget. Use the [failure rules](#failure-rules) for timing or correctness failures.

Plan a toggleable **Performance** panel in development builds. Use one monotonic clock and matching Unity Profiler markers around each phase and resolver. Batch measurements by system. Enable per-record tracing only to investigate a slow batch.

- Show build, scenario, seed, speed, game date and boundary type. Display last time, p95, peak, sample count, limits and status for each system and for the boundary.
- Show records eligible, visited, updated, skipped and deferred, releases due and completed, queue depth, stale jobs discarded, allocations and longest blocked frame. Count records skipped from collection sizes where possible. Never scan the whole world just to fill the panel.
- Allow sorting by elapsed time and opening a slow sample by week. Keep a bounded recent history, initially 240 weeks. Preserve alerts separately until reviewed. Export CSV timings and a replay description with build, settings, seed, input sequence and checkpoint. Buffer exports outside timed work.
- Markers nest under the boundary. Report inclusive time and time excluding child markers. Use the outer timer for the verdict. Never sum inclusive parent and child timers. Mark capture mode in the exported results.
- The monitor observes only. Opening the panel, logging or acknowledging an alert must never pause play, consume gameplay randomness or change results.

**Active relationships.** Display the current count from [RelationBook.ActiveCount()](Diagrams/Relationships.md#class-diagram) whenever the panel refreshes, including while paused. Show the average and peak over the last 240 monitored weeks alongside it. Sample once per completed week in the existing debug history, including weeks advanced at speed. Use only available samples for the current campaign. Before the first sample, show the live count and leave the average and peak blank. Opening the panel or running a command adds no samples.

### Annual trends

For [ranked selection](Trends.md#annual-selection-and-tiebreakers), count six genre rows, participating titles, tie draws and chapter history reads. Expect a single pass over the participating titles and zero archive scans. Time selection separately from the market update within the year-end budget. Log population splits, current reader cells written and successful reveals.

- Include December week 4. Test equal adjusted copies, 300,000 versus 250,000 new series fans, a chapter-weighted quality of 76 and empty genres. Reload a complete tie and check for the same pair and order without another draw.
- Compare Standard and Historical reader markets at the 1989 close with each demographic split. Reallocate all eight groups across six genres with the new population. Preserve every group total before boosts. Repeat a major genre and verify that its increase applies once to baseline.
- Reveal the same pair through research without altering counts. Check the next year starts hidden. Verify that the December 2029 close archives the last pair without creating a 2030 selection, population update or research reminder.

### Editing teams

For [full-game delegation](Teams.md#delegation), count affected teams, routing calls, player pauses, vacancy notices, automatic hires and room checks. Measure the affected batch only. One staff transfer updates the old and new membership sets. A room change affects its assigned team only. No roster scans per work step. Rebuild the membership lookup once on load.

Test an absent lead with assigned titles and an active vacancy auto-hiring switch. Expect manual routing, one vacancy notice and no duplicate recruitment. Save and reload on leave. Test return with and without a replacement. Verify unchanged permissions, one settings pop-up per new appointment, no repeated decisions and one stress check per affected working lead at weekly close. Keep the tutorial and demo manual.

### Story arc decisions

Trace [arc decisions](Story%20Arcs.md#choosing-the-next-arc) at the release boundary. Count eligible titles, candidate fits, proposal draws, restored decisions and committed starts. For the standard player choice expect six to eight candidate fits and three distinct proposals. Record elapsed time and allocations for the batch. No proposal generation on ordinary chapters, one-shots, Conclusion notices or mid-arc renewals.

Save before selecting and reload. Check order, projected ranges and any randomized hint against the original. Test simultaneous contract expiry and a notice. Expect zero regular proposals and no production until continued and covered. Once started, verify one locked base through reload and reassignment. Check a rival’s stored length and baseline separately. Report rerolls and duplicate commits under the [failure rules](#failure-rules).

### Settings access

🟡 <span style="color:#FFEB3B;background-color:#161B22"><strong>Light · Performance</strong></span> **[Settings cache](Settings.md#settings-lookup-and-validation).** In debug mode, count reads by player and rival scope, cache misses, validation runs, keys refreshed and dependent previews updated. Measure elapsed time and managed allocations for each edit or load. Inspect the key, scope, source, original value and effective value on demand. Avoid logging every read.

| Test | Expected result |
| --- | --- |
| Create and reload a Hard game with a Custom sales override | Validate and rebuild the cache. Restore the same base, edits and table values. Rival sales stay at ×1.00. |
| Run an unchanged week through month and year close | Periodic reads trigger no settings validation or cache rebuild. |
| Change one field, then clear it | Refresh only affected entries and previews. Restore the underlying preset and preserve settled results. |
| Load a preset with a column multiplier and one explicit cell edit | A 100 RP cost at ×1.25 becomes 125 RP. The edited cell set to 110 RP remains 110 RP. Locked setup stays intact. |
| Reject an invalid edit | Keep the previous values, caches and campaign state intact. |

Use the [failure rules](#failure-rules) for stale reads, scope leaks or performance regressions. These are test expectations for the prototype.

### Directory searches

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Performance</strong></span> **1 ms maximum per directory search.** Time each [search](Prototype.md#directory-filters) from clearing the results through range validation, name and role matching, calculating sort values and ordering the matches. Exclude rendering, profile and relationship loading, and logging. Run only on a directory refresh or a change to the query. Paging reuses the results.

In Debug Mode, issue one Unity Console warning for **every** search strictly above 1 ms, including the population, active filters, ordering, match count and elapsed milliseconds. Use the unrounded measurement. Exactly 1 ms stays quiet. This diagnostic runs independently of Show Timing Popups. Keep warnings out of release builds.

Run the explicit Unity Edit Mode test `RosterSearchTests.SearchMaximum` with seed 19800101 in World Preview (300 employees, 500 mangaka, five publishers). After warm-up, sample every sort field in both directions and combined searches, 100 times each. A single breach fails the maximum check. Inspect warnings and repeat on the reference player before sign-off. Check the warning threshold separately with controlled values just below, equal to and above the limit.

**Prototype measurements on Unity 6000.5.6f1, seed 19800101.** The isolated Edit Mode run covered 87 queries × 100 samples. The median was 0.0174 ms, p99 was 0.0742 ms and the maximum was 0.1112 ms. In the full Editor suite, four of 8,700 warmed searches exceeded the previous 0.3 ms limit. The slowest was a descending sort on a retired editor skill for 300 employees at 0.5889 ms. The first directory open also logged 0.8154 ms for four employees in Publishing test. These measurements fall within the current 1 ms limit. Continue to monitor first use and warmed searches separately in development builds.

### Roster lookups

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Performance</strong></span> **Publisher, employee and mangaka lookups.** The [prototype](Prototype.md#roster-storage) keeps one GUID dictionary per population. Known types take one lookup. A caller with only a GUID could need up to three. Measure these cases separately from [finding all relationships for one profile](#relation-storage), which scans the score dictionary.

If untyped lookups become a bottleneck, retest the original design with one shared `Dictionary<Guid, Party>` for lookup and one list per population for iteration. Budget for higher memory overhead from the extra references and list capacity, plus keeping the lists and registry synchronized. This is a fallback to profile. Actual memory depends on collection capacity and workload.

Compare both designs in the Unity player with the same seed and population sizes. Record p95 lookup and full-population traversal times, allocations and retained bytes after loading and after hiring and retirement cycles. Check identical results and roster order before considering a switch.

### Editor and mangaka indexes

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Performance</strong></span> **Hiring and availability.** Keep the typed GUID dictionaries authoritative. Use the 30 tier and specialty groups per profession and the staff list per publisher for narrower searches. See [Change Log 3](Changelogs/Change%20Log%203%20Roster%20Indexes.md) for the switch, timing comparisons and lifecycle rules.

**Unity Editor checks.** At 200 rivals, 1,000 editors and 3,000 mangaka, 2,000 pitch attempts took 282.25 ms with roster scans and 51.65 ms with the integrated lists in a 25-seed replay. Every assignment, refusal, salary and chapter score matched. The batch can still stall a frame. Record p95, worst frame, allocations and retained memory in a player build before scheduling that work together. Keep hiring out of ordinary weekly production.

| Query or state change | What to verify |
| --- | --- |
| Known person or entire directory | Use the typed dictionary. Time a GUID hit, a miss and a complete traversal separately from sorted and filtered menu queries. |
| Market or company | Check empty, typical and single-genre pools. Include a last-member match, no match, unaffordable specialists, capped teams, exhausted slots and the exact substitute cutoffs. Measure bucket traversal as well as removal. Both scale with list length. |
| Hire, transfer, assignment and return | Compare every group with the original records. Fail on double booking, a missing or duplicate entry, a link cycle, a reserved editor offered early or an artist offered during burnout. Repeat after promotion, release, rehire and save/load. |
| Scale and fallback | Track the editor and mangaka arrays separately from the existing records. Repeat after churn and load. If a bucket approaches the full population, compare the direct scan. Keep the original hiring order, payroll, tier limits and deterministic tie-breaks in any fallback. |

Run `RosterMarketTests` and the explicit `MarketLookupTiming` and `SearchMaximum` EditMode tests. The earlier 10.09 KiB median measured only the experimental editor and staff lists. The integrated design also has mangaka links, membership arrays and non-serialized record slots. Recheck retained size on the target player.

#### Roster memory at capacity

Unity 6000.5.6f1 Editor, 64-bit Mono. The planned 200-rival configuration uses **50.25 KiB per world** for the combined indexes. The playable prototype allows up to 10 rivals. The larger test uses the separate 100,000-person validation limit.

| Configuration | Indexed population | Retained managed heap |
| --- | --- | ---: |
| Editor market and staff lists | 1,000 editors, 200 rivals and the player | 13.94 KiB |
| Mangaka market | 3,000 mangaka | 36.31 KiB |
| Both indexes, distributed across specialties | 1,000 editors and 3,000 mangaka | 50.25 KiB |
| Both indexes, everyone in one tier and genre | Same population | 50.22 KiB |
| Both indexes, all editors employed | Same population | 50.13 KiB |
| Population limit, 10 rivals | 25,000 editors and 75,000 mangaka | 1.15 MiB |

Each row is a separate measurement. Moving people between groups reuses allocated links. Small differences between equal-sized populations reflect heap measurement noise.

Measured with Profiler.GetMonoUsedSizeLong after forced collections before and after allocation. Each result is the median of 11 batches after two warmups, divided by 128 copies per batch or 12 at the population limit. Copies shared existing records. Figures exclude the original people, GUID dictionaries, temporary allocations and native memory. A separate layout check found no measurable allocation increase from the extra integer slot on this runtime. Recheck in the target player.

### Period dispatch trace

For each [period processor](Calendar%20and%20Simulation.md#period-processors), show the ordered task list under its absolute week and phase. Record the system, call order, eligible and processed counts, elapsed time, and outcome (completed, no eligible records, waiting on a decision or failed). Use existing batch counters. Keep a skipped empty batch distinguishable from a missing call. On resume, continue the pending entry.

Compare the trace with independently defined expectations for ordinary weeks, month ends and year ends. Flag local omissions, duplicates and out-of-order calls as [correctness failures](#failure-rules) even if timers pass. Identify the missing task and last successful call. Test a December close interrupted before loan collection. Verify one contract advance per publisher, one charge per due installment, one month close and one annual sequence. A report read must generate no calls.

**Chapter scoring trace.** In the Unity Editor or a development build, enable tracing for a selected title before release. Capture its ID, chapter number, unrounded tick contributions, accumulated points, target share, curve band and final score from the [existing calculation](Chapter%20Quality.md#modifiers-and-diminishing-returns). Keep the sample in the bounded debug history. Do not reroll modifiers, rescore past releases or write the trace into the save. With tracing off, skip the capture entirely.

Example warning with illustrative figures only

| Week | Boundary | Last | p95 | Peak | Main contributor | Status |
| --- | --- | ---: | ---: | ---: | --- | --- |
| 1992, week 17 | Ordinary | 3.4 ms | 2.6 ms | 4.1 ms | Releases, 112 titles | Review target miss |

## Debug console

Add a **Console** tab beside the read-only Performance panel in the Unity Editor and development builds. Search by system, class or method. Create an instance of any concrete game class or select an existing object by name or ID. Show the method’s parameters as editable fields, including object pickers. **Run** calls the selected method and displays its result, changed values or error. Support static methods without creating an instance. As each system is built, verify that every game class and method is accessible for testing.

| Quick action | Controls |
| --- | --- |
| Mangaka | Generate one or many. Select a mangaka and set, increase or decrease any skill. |
| Pitches | Create a pitch for a chosen mangaka or select an existing pitch. Send it directly to any player or rival publisher. |
| Manga | Create a one-shot or series with a chosen mangaka, publisher, editor, genre, topics and schedule. |
| Time | Advance one week or enter a number of weeks. Run each simulation step without real-time pacing and stop at required decisions. |
| Funds | Add or subtract an amount from any publisher’s cash balance. |
| Relationships → Active count | Run `RelationBook.ActiveCount()` at any time in a loaded campaign. Print a read-only message such as `Active relationships: 200,000` without advancing time. |

Use normal game rules by default. Offer an explicit **Test override** for forced setups, and flag those runs in the results. Record commands, parameters, target IDs and game week with the replay checkpoint and seed. Verify that replaying the sequence reproduces the same state. Keep console setup time separate from the simulation timings.

## Failure rules

| Result | In game and in the automated report | Required action |
| --- | --- | --- |
| Pass | All required samples present, p95 at or below target, peak at or below maximum, correct game state | Archive the result with the build |
| Target missed | Flag each over-target sample immediately. Show amber if the run misses p95 or a memory check needs review | Open a review for the owning system. Preserve the worst sample and explain the cause before sign-off |
| Maximum exceeded | Show red immediately, even for one sample. Mark the run failed and return a failing test result | Block performance sign-off and reproduce from the recorded checkpoint |
| Incorrect result | Red for skipped, duplicate or out-of-order work, divergence from the reference run, or a confirmed leak | Fail even when timings pass. Correct the rules or data flow before optimizing further |
| Incomplete | Missing markers, insufficient samples, unimplemented feature or missing reference hardware record | Show pending with the missing evidence. Never report a pass |

Group repeated notifications by build, workload and system. Keep the count, worst time and first failing week. A target miss requires review even if the maximum is safe. Acknowledging the message does not clear the test. For isolated over-target samples with a passing p95, retain the sample in the report without failing the run.

1. Save the first failing date, worst timing, profiler trace, expected and actual counts, build and reproduction steps. Assign the review to the system that owns the work.
2. Replay the same save and actions. Check for full-roster scans, repeated lookups, unnecessary allocations, duplicate work or UI refreshes. Compare with the last passing build under the same conditions.
3. Fix the cause, rerun the isolated case, its integrations and the original workload, then compare game state. Attach before and after numbers. Close only after a passing retest. Record any expressly approved change to a target here with its reason and date. Keep the original failure visible.

## Test plan

**Reference environment.** Record CPU, RAM, graphics hardware, OS, storage, Unity version, scripting backend, build type, resolution, speed and instrumentation flags. Select a modest reference PC before sign-off. Use an offline standalone player for acceptance and the Editor for diagnosis. Keep cold startup and warm play separate.

| When | Required evidence |
| --- | --- |
| Each system is built or changed | Isolated seeded tests for empty, typical, busy and interrupted cases. Assert exact outcomes and workload counts. Compare the optimized path with a simple reference implementation. |
| Two tested systems connect | Test both alone, then together. Cover pauses, simultaneous deadlines, cancellation, reassignment, save/load and retry. Confirm a single state change per eligible trigger. |
| Each integration build | Run a scripted year and saved boundary cases at 1× and 3×. Show the slowest system and all warnings in the test summary. |
| Before a demo, milestone or performance sign-off | Run all supported workloads at 1×, 2× and 3×. Compare three fixed seeds across builds. Repeat a 50-year run without pacing and exercise actual rendering separately. |
| After a warning or failure | Replay the recorded case and keep it as a regression test. Check that performance gains preserve the same outcomes. |

For each required scenario, capture one replay with monitoring enabled and one with detailed tracing disabled. Compare the final state and quantify timing overhead. For sign-off, warm up on a separate state, restore the starting checkpoint and collect at least 100 observations per timed workload, seed and applicable speed. For save and load tests, record storage and cache conditions instead of game speed. Use repeatable pre-boundary saves for rare month, year and decade closes. Exclude fixture restoration from boundary timing. Include it in dedicated load tests. Report smaller smoke tests as preliminary. Compare each seed separately. Verify identical outcomes at different speeds from the same starting state and inputs, including random choices, money, fans, stress, XP, deadlines and rankings.

## Workloads

| Scenario | Fixture and expected behavior |
| --- | --- |
| [First publishing test](00%20Overview.md#production) | Four editors and a small mangaka group. Score one release at a time. Add sales and awards only when those systems exist. |
| [Standard world](Settings.md) | Proposed 500 mangaka, 200 editors, 50 researchers and 50 marketers. Test 4 and 10 campaign rivals and the 5 tutorial rivals. Example player load of 25 working mangaka and 25 employees gives 50 detailed stress candidates if nobody else needs recovery. Count actual eligible records. |
| [Release load](Awards.md#computing-cost) | 84 weekly, 24 every two weeks and 12 monthly titles. Expect 4,752 annual releases, averaging 99 per week. Test staggered dates and all 120 due together. Include closed titles in annual award data. |
| [Candidate expiry](Ideas%20for%20Development.md#employee-pool-scaling) | Test 200, 300, 500, 1,000 and 10,000 employees. Compare no expirations with mass expiry. Keep the monthly scan. Review at 500 staff or five to six extra roles. A 300-person pool yields 180,000 checks over 600 months. |
| [Contracts](Finances%20and%20Economy.md#weekly-operating-expenses) | Test 5, 50, 200, 500, 1,000 and 10,000 active agreements. Compare cached expenses against a fresh sum. Check delays, salary, expiry, renewals, rounding and a 12-week bailout forecast. |
| [Editor reservations](Publishers.md#looking-up-a-reservation) | Test a pitch handoff, two publishers in one contest, a revised bid, a pending advance win, reassignment and reload. Count live records, reserved slots and lookup failures. Verify one slot per pursuit per publisher, matching editor counts and no orphan reservations after closure. |
| [Rival publishers](Publishers.md#ai-publishers) | Test 4 and 10 campaign rivals and the 5 tutorial rivals. Record generation time, staffed slots, target and actual starting series. Time due releases, pitch checks, bidding, relocations, closures and relegations in their scheduled phases. Count baseline draws, saved scores, overloaded editors, reservations and replacement IDs. Fail on duplicate rolls, unsupported bids, repeated stress, premature closure, or rent changing before relocation. Replay a save during relegation and during a four-week negative streak. |
| [Research](Research.md#immediate-completion) | Time staffed projects and count contributors, credits, completions, unlock notifications and charges. At 95/100 RP and 100 RP/week, require completion 5% into the week. Repeat at 1×, 2×, 3× and during a week skip. Pause and reload halfway to completion. Verify a final credit tied with a deadline wins. Fail on late or duplicate work, full-tree scans per frame or RP from an ineligible employee. |
| [Shared research](Research.md#final-contribution-and-xp) | With 6 RP remaining, test 8 and 4 RP from separate offices in both orders. Expect 4 and 2 credited, 0.4 and 0.2 base XP, one project charge and one completion. Remove a workstation mid-step and verify only its contribution stops. Retest on the annual report with no charge and verify year rollover. |
| [Relationships](Relationships.md#score-storage) | Time pair reads and updates, log positive entries, removals and duplicate triggers. Repeat the [storage comparison](#relation-storage) in a player build. Fail on full-table scans during scheduled updates, duplicate penalties, retained zero entries or a rehire resetting zero to 50. |
| [Rival office moves](Publishers.md#rival-office-moves) | Force delays of 1, 2 and 3 months. Verify 4, 8 and 12 old-rent payments. Replay across the move. Check one lease debit on upgrades, none on downgrades, the new weekly expense total and the next rent charge. Fail if a closed rival’s move reaches its replacement or an extra bankruptcy check runs. |
| [Prestige and progression](Prestige%20and%20Progression.md#annual-settlement) | Test 5–11 publishers. Time release scoring, the monthly preview and final ranking in their respective boundaries. Count scored releases, archived chapters visited (expect zero), publishers ranked, credited reward IDs, tier changes, fan adjustments and resets. Repeat a tied ranking across reloads. Fail on duplicate credits, a preview changing tiers or consuming a draw, a rounded score deciding rank, a hover showing a newer score than its report, a changed final draw, or a premature reset. |
| [Sales](Sales.md#sales-history) | Count committed releases, month rows, ledger posts, eligible titles and history scans. Expect one payment per chapter and zero chapter archive scans in recurring sales work. Check week 4, empty weeks, a 12-week window across January and a decade close. Reload before and after each boundary. Compare the Top 50, top ten for rival bids, monthly best-sellers, zero-sales shares and one-shot prompts against independent totals. |
| [Long archive](Manga.md#chapter-history) | Compare 100 and 10,000 titles with 100 scores each. Expect 10,000 and 1,000,000 bytes for packed scores alone. Verify the selected history after loading. Ordinary production must visit zero archived titles. |
| [Campaign](Calendar%20and%20Simulation.md#campaign-ending) | Use a solvent scenario spanning 1980–2029. Verify 2,400 weeks, 600 months, 50 year ends, five decade closes and no 2030 tick. Compare a save/reload just before a combined close. |
| Recovery and rescheduling | Burnout from 100 to 30 takes ten weeks at −7. A two-week illness or writer’s block removes 20 stress at −10 unless limited by zero or a higher-priority activity. Change a due date, reload, and confirm the old job cannot run. |

Mark artificially oversized tests as stress tests and report their timings separately from supported worlds. Keep correctness checks mandatory at every size. Apply the timing limits to supported scenarios and the explicitly sized checks above. For each new system diagram, document the trigger, eligible work, exclusions, counters and at least one failure case.

## Results

A previous isolated contract benchmark recorded these medians in milliseconds on standalone Unity Mono. These are comparison data only. They exclude the rest of the simulation, UI and disk I/O. Do not treat a median as a p95 or a full-game pass.

| Active contracts | Pay one week | Forecast 12 weeks |
| ---: | ---: | ---: |
| 5 | 0.0007 | 0.0006 |
| 50 | 0.0068 | 0.0057 |
| 200 | 0.0227 | 0.0215 |
| 500 | 0.0569 | 0.0526 |
| 1,000 | 0.1130 | 0.1055 |
| 10,000 | 1.1426 | 1.0519 |

Source for the historical sample is the separate payroll experiment, `MyMangaPublisher/Benchmarks/WeeklyContracts.md` and `Timings.csv`. Repeat it in the integrated build.

### Office floor switching

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Performance</strong></span> **Resident floor visuals.** Keep all [office floors](Offices.md#changing-floors) loaded for the prototype. Share the catalogue, floor patterns, camera and audio. Toggle the two affected visual roots. A switch should reuse existing furniture, wall batches and openings. Unity still processes the children of each root during activation. Watch both switch time and retained memory as offices grow.

| Proposed check | Target | Maximum |
| --- | ---: | ---: |
| Floor switch on the main thread | 5 ms p95 | 16.67 ms |
| Managed allocations per warmed switch | 0 B | 1 KB |
| Draw calls from inactive floors | 0 | 0 |

**Initial Editor measurement.** In an isolated Unity play-mode test, two 20 × 20 floors each had 60 bins, with three staircases and an additional bin downstairs and a furnished workstation upstairs. After warm-up, 100 consecutive calls to `ChangeFloor` took 1.19 ms at p95 and 2.24 ms at worst. The calling thread allocated 0 managed bytes per switch. This measures the switch method with the build menu closed. Frame rendering, retained memory and player builds still need profiling.

Profile the first switch separately. After warm-up, alternate floors 100 times in a player build. Repeat empty, furnished and while carrying a workstation. Include the frame containing the first render, managed allocations, live object counts and memory before and after repeated switches. Verify that interrupted drags leave no duplicate assets or missing attachments and that moving a stair restores the original floor finish. Compare two 20 × 20 floors with a furnished ten-floor office before adopting the [three-floor cache](Ideas%20for%20Development.md#office-floor-navigation). Use the shared alert and retest rules above.

### Office door clearance

**Current implementation.** Each [office floor](Offices.md#assets) keeps one `byte[,]` named `reservedAccess`. `TileGrid.SetDoor()` updates the tiles immediately in front of and behind a door. `Fill()` updates the standing tile at a water cooler’s taps. Stairs reserve one landing tile on each connected floor. Each tile counts how many fixtures need it, so removing one fixture preserves any other reservation. Placement reads one count per tile. Rugs can still cover walking space. Moves, removal and undo/redo use the same updates.

**Memory cost.** The extra array uses one byte per tile, plus the managed array overhead. A 20 × 20 floor adds 400 bytes. A 100 × 100 floor adds 10,000 bytes (about 10 KB). Larger floors scale with tile count. The door dictionary still owns the door records.

**Unity Editor comparison.** Tile reservations were about **56× faster** than the previous dictionary checks in the first test and **53× faster** when repeated with the array populated by `TileGrid`. These figures cover the door lookup alone. They exclude reservation updates, other placement checks and rendering.

On a 20 × 20 floor with 12 doors, all three methods blocked the same 36 of 380 horizontal 2 × 1 desk positions. After warm-up, each of nine samples checked every position 100 times. Times below are medians in milliseconds per 1,000 checks.

| Door clearance method | Initial test | Verification |
| --- | ---: | ---: |
| Previous · up to four door dictionary lookups per tile | 0.266079 | 0.263358 |
| Current · one reservation count per tile | 0.004700 | 0.004945 |
| Unity `Physics.OverlapBoxNonAlloc` against door colliders | 0.340600 | 0.335708 |

**Correctness check.** Compare each tile’s count to its bordering doors on a floor without coolers. The counts matched across all 400 tiles before and after each of four room deletions, their undo and their redo. Also test overlapping door and cooler reservations so removing one never clears the other.

**Rollback option.** If memory or keeping the counts in sync becomes a problem, remove the array and its updates from `SetDoor()` and `Fill()`. Restore the previous `BlocksAccess()` check. For each footprint tile, call `HasDoor()` on its four bordering edges, skipping the lookups when there are no doors. Check the four neighboring tiles for a cooler facing the tile and ignore the cooler being moved. Retest shared tiles, moves, room deletion and undo/redo before switching.

### Sales and fan settlement

Time a batch of published chapters through [purchases and revenue](Sales.md#base-purchases-per-release), [series gains and losses](Fans.md#market-saturation), publisher conversion and personal following. These are standalone C# measurements on Windows, .NET 11 Release with tiered compilation disabled. They measure calculation time only. Compare the [three designs](Changelogs/Change%20Log%201%20Sales%20and%20AI%20Publishing.md#comparison-cases) on identical opening data.

| Published chapters | Committed median (ms) | Interim median (ms) | New median (ms) | Extra vs committed (ms) | New p95 (ms) |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 100 | 0.003560 | 0.003738 | 0.012633 | +0.009073 | 0.017848 |
| 1,000 | 0.037075 | 0.036460 | 0.130960 | +0.093885 | 0.193295 |
| 10,000 | 0.386850 | 0.371700 | 1.360800 | +0.973950 | 2.146050 |

At 1,000 releases the new median was **3.53×** the committed cost and **3.59×** the interim cost. The new calculation separates three purchase sources, carries rounded counts across groups and accounts for overlap and two losses. The comparison measures their combined cost.

**Reproduction.** Seed 1980. Prebuild 10,000 one-topic Shonen chapters with eight demographic groups, two target groups, five rotating tier floors, varying opening counts, overlap, scores and prior means. Cycle weekly, biweekly and monthly schedules. Alternate formats and skip arc losses on every tenth chapter as an arc opener. Use quality as the personal conversion score in all three runs. Warm each calculation for 15 batches of 10,000. Rotate test order over 51 samples per size. Time 20,000 releases per sample and divide by the number of batches. Percentiles describe those batch averages.

**Unity follow-up.** Profile actual release weeks including record lookups, promotions, special modifiers, delays, arc completion, ledgers, reports and allocations. Those costs, world generation, launch setup and rendering are outside the timed loop. Compare against the weekly budget on target hardware. Verify that source purchases sum to copies, no source exceeds its readers, shared fans buy once and no sale converts an existing series fan again. Retest the [schedule example](Sales.md#release-example), zero followers, full groups and loss thresholds before optimizing.

### Sales storage and ranking comparison

**Standalone C# experiment.** Compare [approved retention](Sales.md#sales-history) with [optional histories](Ideas%20for%20Development.md#sales-history-and-all-time-rankings) and the [prototype rankings](Sales.md#all-time-manga-and-chapter-rankings). The following sizes are incremental managed allocations in bytes on .NET 11 x64 and Unity 6000.5.6f1’s standalone Mono 6.13 x86. Both use 300 titles × 120 chapters, or 36,000 releases. Warm up first, then verify repeat allocations. Pre-size collections to the stated count. Include the per-title list reference or central dictionary overhead. Exclude the rest of the manga objects, UI, serialization and temporary resize allocations.

| Optional archive layout | .NET x64 bytes | Mono x86 bytes |
| --- | ---: | ---: |
| Old full sales result objects and one list | 3,456,056 | 3,024,040 |
| Per manga, 32-bit new fans and 32-bit copies | 307,200 | 301,200 |
| Central dictionary, same two integers | 317,640 | 311,384 |
| Per manga, 32-bit new fans and 64-bit copies | 595,200 | 589,200 |
| Central dictionary, same values in lists | 605,640 | 599,384 |
| Central dictionary, closed titles in exact arrays, all 300 closed | 596,040 | 592,184 |
| Per manga, new fans and decimal revenue | 883,200 | 877,200 |
| Central dictionary, new fans and decimal revenue | 893,640 | 887,384 |
| One pair of 64-bit totals per manga in a dictionary, no chapter details | 15,664 | 15,616 |

The mixed integer tuple is 12 bytes of fields but occupies 16 in the measured arrays. At capacity 128 instead of 120, the x64 per-title lists grew to 633,600 bytes. The existing score history is separate at 36,000 packed bytes or 55,200 bytes in pre-sized x64 lists. One extra 64-bit total on each existing title would require 2,400 bytes of fields before object padding.

**Prototype components, .NET x64.** Model 20 publishers, 300 titles with copies in both comparison years, six genres and 300 titles in the current decade. Sizes cover these components only. Compare the same scope across designs. The annual arrays, for example, already belong to Manga.

| Structure | Contents | Bytes |
| --- | --- | ---: |
| Current-month release buffer | 1,200 rows at four weekly releases each, or 300 at monthly frequency | 38,456 or 9,656 |
| Publisher totals | 20 GUIDs, each with 12 weekly copy counts and decimal annual revenue | 4,160 |
| Two years of weekly title counts | 300 × 2 arrays of 48 long values with references | 249,600 |
| Annual genre totals | Six long values | 72 |
| Decade copies | 300 GUID-to-long entries | 12,840 |
| Current-year participants | 300 GUIDs in a set | 10,000 |

The modeled weekly-release case totals **315,128 bytes**. Clearing the month can reuse allocated space. These figures exclude other title fields, financial ledgers, saved reports and temporary working buffers.

**Lookup timings.** Seed 17, 12 warm-ups and 101 measured samples per workload. Median milliseconds on .NET 11 x64 with tiered compilation off. Use 10,000 random successful GUID queries for each lookup batch. Read chapter 120 through the title dictionary and its own list in 0.2059 ms or directly through the central history dictionary in 0.1957 ms. Read lifetime copies in 0.1370 ms versus 1.0732 ms to sum all 120 chapters each time.

**All-time query timings.** Each query ranks manga, not chapters. Six evenly populated genres mean the 300-title single-genre query returns only 50 rows. The revenue fixture sums actual decimal receipts with varying prices. Buffers are reused. Timings below exclude rendering and disk access. Fast operations are batched and divided by repetitions.

| 300 titles, median ms | Best from chapter data | Best from totals | Top 100 from chapter data | Top 100 from totals | Copy a ready list |
| --- | ---: | ---: | ---: | ---: | ---: |
| Copies | 0.0230 | 0.00495 | 0.0430 | 0.01936 | 0.000040 |
| Copies in one genre | 0.0060 | 0.00122 | 0.0105 | 0.00418 | 0.000031 |
| Lifetime fans gained | 0.0257 | 0.00502 | 0.0455 | 0.01802 | 0.000038 |
| Average chapter quality | 0.0347 | 0.01536 | 0.0583 | 0.03690 | 0.000058 |
| Total revenue | 0.2262 | 0.00146 | 0.2507 | 0.01703 | 0.000036 |

**Manga ranking cache.** Fixed 100-row arrays with GUID and decimal metric, count and stale flag. The two boards for copies and fan gains used 6,552 bytes. Eight boards used 26,136 bytes, nine 29,400 and ten 32,664 on x64. A clean first row was read in about 0.000003 ms averaged over repeated reads. At 10,000 titles the existing-row count cap still limits each board to 100. Only title aggregates grow with the catalog.

| .NET x64 median ms | 300 titles | 10,000 titles |
| --- | ---: | ---: |
| Build all nine lists from title totals | 0.1150 | 1.4140 |
| Apply 300 chapter results to the affected lists, deferred quality repair | 0.1051 | 0.0229 |
| Same updates and resolve the stale quality list | 0.1543 | 0.7513 |
| Rebuild just the quality list | 0.0386 | 0.7564 |
| Query top 100 copies from title totals | 0.0194 | 0.2776 |
| Query top 100 average quality from title totals | 0.0369 | 0.7268 |

The update fixture changes 300 distinct titles once each using precomputed old and new values. The large catalog rejects more entrants at the cutoff. Its cheaper update-only time excludes the quality repair. Both fixtures triggered a repair. Checked the results against a full sort, including forcing the 100th title below the cutoff. The lists are useful for repeated reads. Profile update costs and menu reads in the prototype. A leaderboard does not need a chapter sales archive.

#### Two-list cutoff test

For the same 300 manga, apply one synthetic release at a time to the original rankings. Title numbers identify the test records. Rank 101 comes from the independent full sort and is never stored in the cache.

| Lifetime ranking | Title entering | Before release | Chapter 121 | After release | Old cutoff | New cutoff |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Copies sold | 125 | 7,949,100 (101st) | +75,318 | 8,024,418 (100th) | 7,957,379 | 8,024,418 |
| Fans gained | 208 | 311,831 (101st) | +923 | 312,754 (98th) | 312,215 | 312,285 |

In a separate batch of 300 releases, one new title entered the sales list and four entered the fan list. Both top 100 lists matched a fresh sort. With old and new totals ready, updating both took 0.0457 ms median and 0.0888 ms at the 95th percentile on .NET x64. The batch ended with cutoffs of 8,038,835 copies and 315,483 fans. These synthetic totals test ranking behavior and do not predict game balance.

#### Chapter lists and rank three

🟡 <span style="color:#FFEB3B;background-color:#161B22"><strong>Light · Performance</strong></span> **Prototype rankings.** Retain nine manga lists and nine chapter lists. Standalone costs were low. In a Unity player build, compare the 300-title and 10,000-title cases. Record p95 update and first-read times separately, especially after a quality drop. Check managed allocations, saved chapter ranks and the first load after a long campaign. Use the [failure rules](#failure-rules) for regressions.

Each scope uses nine fixed arrays of 100 entries. Values below are managed allocations on .NET 11 x64, repeated three times. A manga row contains a GUID and decimal. A chapter row adds an integer chapter number and alignment padding. Per-board figures include the array and its owner. Group totals also include the outer array of references.

| Scope | Row | One board | Nine boards |
| --- | ---: | ---: | ---: |
| Manga | 32 B | 3,256 B | 29,400 B |
| Chapter | 40 B | 4,056 B | 36,600 B |
| Combined | | | 66,000 B |

The 18 lists use 64.45 KiB even when partially filled. Two extra revenue boards bring the allocation to 73,328 bytes. Excludes the existing ID index, title objects, optional archives, UI and save format. The lifetime copy counter adds 2,400 raw bytes across 300 titles. Two 32-bit fields for score sum and published count add another 2,400 raw bytes. Together with the lists this comes to 70,800 bytes before any title object padding.

| Controlled third-place insertion | Old third | New third | New 100th value | Median ms per operation |
| --- | --- | --- | ---: | ---: |
| Manga copies | 101 with 11,777,449 | 301 with 11,857,425 | 8,054,601 | 0.000223 |
| Manga fans | 99 with 348,458 | 301 with 349,359 | 312,285 | 0.000150 |
| Chapter copies | 178 chapter 20 with 148,467 | 1 chapter 121 with 148,485 | 141,344 | 0.000226 |

Each test reads the prior third record by GUID, inserts a deliberately chosen value and resolves the new third record. The previous third moves to fourth. The previous 100th drops out. Timings are medians of 101 batches of 1,024 independent full boards divided by 1,024. Setup is excluded.

From 36,000 synthetic releases, building the nine chapter lists took 3.2023 ms. Updating them for 300 new releases took 0.0244 ms. Updating both sets took 0.1314 ms with title quality repair deferred and 0.1841 ms including repair and test counter changes. Compare every row against a full sort. Check save and reload separately in Unity.

**Third-place shift check.** On a full 100-row board, copy 97 rows from zero-based index 2 to index 3 with overlapping `Array.Copy`, then write the incoming row at index 2. The old 100th entry is overwritten. No 101st slot is allocated. Check positions 1–2 unchanged, 3 replaced, old 3–99 at 4–100 and the old cutoff gone. All 103,424 cases per operation passed with zero managed bytes allocated in the timed region.

| List | Shift alone, median ms | Find position, shift and insert, median ms | 1,024 full insertions, median ms |
| --- | ---: | ---: | ---: |
| Manga | 0.000125 | 0.000159 | 0.1626 |
| Chapter | 0.000130 | 0.000225 | 0.2308 |

Each timing uses 101 batches of 1,024 independent full lists. These separate tests exclude data setup, catalog lookup and verification. In the chapter test the new cutoff became 141,344 copies, formerly rank 99.

### Relation storage

**Isolated C# comparison, 2026-12-17.** Seed 17, 1,000 employees acting as editors, 20 publishers and 2,000 mangaka. The 5,000 positive pairs include 1,000 employee–publisher, 2,000 mangaka–publisher and 2,000 editor–mangaka scores. The 50,000 case includes ten times as many distinct pairings across those same parties to represent a long history.

One shared dictionary uses an immutable type and two GUIDs as its key. Local dictionaries use the other party’s GUID. The one-sided version stores the score on the first party only. The mirrored version writes both sides. Local GUID routing assumes globally unique IDs and a common party directory. All dictionaries were pre-sized.

After a separate warm-up, rotate test order over 101 samples per workload. Each read batch uses the same 10,000 seeded requests with 80% hits and 20% misses. Each update batch increments 1,000 current employee scores, then restores them outside timing. Check totals after each run. Values are **median / p95 milliseconds**. Memory is incremental managed allocation during construction plus local map references in decimal KB. Exclude shared character data, the existing ID directory, employment history and test fixtures. Measure actual save sizes and integrated frame times separately.

| Runtime | Pairs | Storage and access | KB | 10,000 reads (ms) | 1,000 updates (ms) |
| --- | ---: | --- | ---: | ---: | ---: |
| .NET 11 x64 | 5,000 | Shared | 303.8 | 0.347 / 0.413 | 0.048 / 0.061 |
| .NET 11 x64 | 5,000 | Local, owner loaded | 720.2 | 0.140 / 0.191 | 0.025 / 0.036 |
| .NET 11 x64 | 5,000 | Local, find owner by GUID | 720.2 | 0.391 / 0.472 | 0.051 / 0.065 |
| .NET 11 x64 | 5,000 | Mirrored, owner loaded | 827.2 | 0.160 / 0.211 | 0.045 / 0.077 |
| .NET 11 x64 | 50,000 | Shared | 2722.9 | 1.032 / 1.920 | 0.054 / 0.108 |
| .NET 11 x64 | 50,000 | Local, owner loaded | 2320.2 | 0.293 / 0.642 | 0.031 / 0.068 |
| .NET 11 x64 | 50,000 | Local, find owner by GUID | 2320.2 | 0.582 / 0.945 | 0.055 / 0.123 |
| .NET 11 x64 | 50,000 | Mirrored, owner loaded | 4113.0 | 0.433 / 0.830 | 0.057 / 0.122 |
| Mono 6.13 x86 | 5,000 | Shared | 303.7 | 0.935 / 1.273 | 0.153 / 0.223 |
| Mono 6.13 x86 | 5,000 | Local, owner loaded | 564.1 | 0.330 / 0.553 | 0.059 / 0.090 |
| Mono 6.13 x86 | 5,000 | Local, find owner by GUID | 564.1 | 0.710 / 1.119 | 0.095 / 0.155 |
| Mono 6.13 x86 | 5,000 | Mirrored, owner loaded | 670.2 | 0.395 / 0.686 | 0.099 / 0.176 |
| Mono 6.13 x86 | 50,000 | Shared | 2722.9 | 1.238 / 2.332 | 0.160 / 0.187 |
| Mono 6.13 x86 | 50,000 | Local, owner loaded | 2164.1 | 0.481 / 1.180 | 0.069 / 0.074 |
| Mono 6.13 x86 | 50,000 | Local, find owner by GUID | 2164.1 | 0.886 / 1.477 | 0.106 / 0.115 |
| Mono 6.13 x86 | 50,000 | Mirrored, owner loaded | 3955.9 | 0.549 / 1.265 | 0.124 / 0.169 |

**Prototype decision.** Keep [one central dictionary](Relationships.md#score-storage) with positive scores only. Point reads use the key directly. Local dictionaries are faster with the owner already loaded. A shared book saved space at 5,000 pairs, while single-owner storage used less at 50,000. A list of all partners for one editor would require a scan in the shared design. On x64 at 50,000 entries this took a median 0.295 ms per editor. Keep such queries out of recurring work. Revisit indexing if roster browsing becomes frequent.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Performance</strong></span> **Open for Unity testing.** At 5,000 and 50,000 positive pairs, record p95 and peak times for direct reads, updates and listing one character’s partners separately. Grow from 5,000 to 50,000 pairs, then reduce the live count to 5,000. Compare retained memory and save size with the original 5,000-pair run. Include employer history. Removing a key frees a slot for reuse, but the dictionary can retain its allocated capacity. Record the results in the [review log](#review-log) under the [failure rules](#failure-rules).

The Mono run used the standalone runtime bundled with Unity 6000.5.6f1.

#### Active count and memory

**Standalone C# check.** With 200,000 distinct positive editor–mangaka pairs, both .NET 11 x64 and Unity’s bundled Mono 6.13 x86 gave the following rounded results. Each key held two GUIDs and a relation type. Each score was a float.

| Construction | Allocated slots | Approximate dictionary size |
| --- | ---: | ---: |
| Pre-sized for 200,000 pairs | 225,307 | 11.72 MB |
| Grown from empty | 324,449 | 16.87 MB |

The estimates use managed allocations for a fresh dictionary with the same final capacity, in decimal MB. They exclude discarded resize arrays, character data, employer history and other game state. Removing 195,000 scores reduced the count to 5,000 and left both capacities unchanged. Use a memory profiler for actual retained bytes. The count alone cannot determine memory usage. 200,000 is a test case, not a warning threshold.

**Debug acceptance check.** Start empty. Add one positive pair, change its score, reduce it to zero and apply another loss. The live counts must be 0, 1, 1, 0, 0. Compare after loading a save. Two weekly samples of 100 and 140 must show an average of 120 and a peak of 140. Repeated console checks while paused must leave the sample history unchanged.

### Marketing targeting

**17 December 2026 · isolated comparison.** The old diagram assumed two full-boost groups. Model that assumption with two index comparisons per demographic. Compare it to [Marketing](Marketing.md#demographic-targeting) reading a cached eight-bit mask derived from [Fans](Fans.md#audience-by-target-group). Both versions write eight boosts per promoted release into reused buffers. The old model uses adults as its two Gekiga targets solely for this test. No prior Unity implementation existed.

| Promoted releases | Group results | Two-index p95 (ms) | Fans mask p95 (ms) |
| ---: | ---: | ---: | ---: |
| 1 | 8 | 0.0000331 | 0.0000423 |
| 10 | 80 | 0.0001720 | 0.0001745 |
| 100 | 800 | 0.0016200 | 0.0019000 |
| 1,000 | 8,000 | 0.0240750 | 0.0360750 |

Standalone optimized C# on Unity 6000.5.6f1 Mono 6.13, Ryzen 7 3800X, single thread. Seeds 17, 41 and 83. Alternate timing order. After 40 warm-ups per seed, record 200 paired samples. Each sample averages enough repeated batches for 4,000 releases. Report the highest seed p95 of these per-batch averages. Exclude setup, mask construction, sales, fan conversion, billing and XP. These figures describe throughput only.

**Correctness.** All 48 genre and group checks passed. With a 20% boost at Targeting 50, Gekiga gives four adult and elderly groups 20% and four crossover groups 10%. The two-index model missed both elderly groups. In the integrated build measure eligible releases, campaign lookups, group results, charges, consumed advances and XP grants. Test delay, reassignment, title closure and reload. Verify the same eight rates reach both systems once. Apply the existing [boundary limits](#timing-targets).

### Monthly fan decline

**Confirmed design · Option A.** Use [Fans](Fans.md#monthly-inactivity) for the calculation. Check 24 genre and age pairs per publisher. The [attribution layout](Fans.md#tracking-publisher-fans-by-title) uses 8 counters per one-topic title or 16 per two-topic title. The 1,152-cell grid belongs to the publisher. Apply identical rules to the player and rivals.

**Isolated baseline, 16 December 2026.** Standalone optimized C# on Unity 6000.5.6f1 Mono 6.13, Ryzen 7 3800X, single thread. Each case used seeds 17, 41 and 83, with 40 warm-ups and 200 timed runs per seed. Every publisher had independent and archived fans across all 1,152 cells. Every active title had two topics. One-topic timing remains unmeasured.

Times are in milliseconds. Each timing column reports the highest corresponding value across the three seeds. The full pass includes coverage, the 1% deduction and updates to publisher and source balances. Exclude fixture restoration, release gains, rendering and other monthly work. A dash means coverage was timed only within the full pass.

| Publishers | Titles each | Checks | Coverage p95 | Full p95 | Full peak |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 10 | 24 | 0.0003 | 0.0127 | 0.1446 |
| 5 | 10 | 120 | 0.0013 | 0.0506 | 0.0722 |
| 10 | 10 | 240 | 0.0023 | 0.1847 | 0.3272 |
| 11 | 10 | 264 | 0.0029 | 0.1397 | 0.2760 |
| 25 | 10 | 600 | 0.0058 | 0.3163 | 0.4708 |
| 50 | 10 | 1,200 | 0.0121 | 0.6129 | 1.1139 |
| 75 | 10 | 1,800 | 0.0265 | 0.9066 | 1.1575 |
| 100 | 10 | 2,400 | 0.0248 | 1.5814 | 2.1503 |
| 100 | 0 | 2,400 | — | 1.6527 | 1.8992 |
| 100 | 200 | 2,400 | — | 3.4661 | 5.0530 |

**Regression limits for the prototype.** Allow roughly 20% above the highest measured p95 and peak in each workload, rounded up. The 100-publisher cases are stress tests. The standard world remains 5–11 publishers including the player.

| Full pass workload | Target p95 | Maximum |
| --- | ---: | ---: |
| 1–11 publishers, 10 titles each | 0.23 ms | 0.40 ms |
| 25–100 publishers, 10 titles each, or 100 with no active titles | 2.00 ms | 2.60 ms |
| 100 publishers, 200 titles each | 4.20 ms | 6.10 ms |

On each integration build, time the full pass at month end and capture coverage as a nested marker. Log publishers, checks, protected pairs, title counts by topic count and changed source cells. Compare each seed separately under the [failure rules](#failure-rules). Flag a p95 miss for review and fail any maximum breach, duplicate loss or mismatch between a publisher cell and its sources. Check protected groups remain unchanged. The full month-end budget stays at 5 ms p95 and 20 ms maximum. These isolated results do not establish a full-game pass.

### Alert verification

Before trusting the monitor, inject known samples into the test runner. Verify that the appropriate alert, export and exit status agree. Check the exact boundaries with an ordinary week.

| Test input | Expected result |
| --- | --- |
| 100 samples at 2 ms | Pass |
| 94 samples at 2 ms and six at 3 ms | Amber review, p95 is 3 ms |
| 99 samples at 2 ms and one at 10 ms | Flag the slow sample. The peak equals the limit and p95 passes. |
| 99 samples at 2 ms and one at 10.01 ms | Red failure even though p95 is 2 ms |
| Passing timers but one duplicated contract charge | Red correctness failure |
| No weekly timing records | Incomplete, never green |

### Review log

Keep one row per reviewed run or issue. Store raw samples with the test artifacts.

| Build and date | Scenario, seed and speed | System | p95 / peak | Result | Evidence and follow-up |
| --- | --- | --- | --- | --- | --- |
| Standalone Mono, 2026-12-16 | 1–100 publishers, seeds 17 / 41 / 83, unpaced | Monthly fan decline | [Results by workload](#monthly-fan-decline) | Isolated baseline | Repeat in the integrated player build. |
| Standalone Mono, 2026-12-17 | 1–1,000 promoted releases, seeds 17 / 41 / 83 | [Marketing targeting](#marketing-targeting) | Throughput samples above | Isolated comparison | Full release timing pending. |
| Standalone .NET 11 x64 and Mono 6.13 x86, 2026-12-17 | Seed 17, 5,000 and 50,000 pairs | [Relation storage](#relation-storage) | 101 samples per workload | Isolated comparison | Retest in the player with saved history and churn. |
| Standalone C#, .NET 11 and Mono | 300 titles × 120 chapters, plus 10,000-title .NET comparison | [Sales storage and rankings](#sales-storage-and-ranking-comparison) | Allocations and 101 timing samples per query | Isolated experiment | Check player-build costs and menu usage before expanding optional history or caches. |
| Design stage | Integrated simulation | All | Unmeasured | Pending | Add the first player-build capture when available. |

### Persistent save memory

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Performance</strong></span> **Memory and save size.** Accumulated manga and chapter history for player and rival publishers is the primary long-term memory risk to investigate. This flag covers retained simulation data, peak memory during save and load, and file growth. Elapsed time is outside its scope.

Across 10 matched seeds with 200 rivals, 1,600 employees and 3,000 mangaka, compressed saves for an empty 28×28 office grew by 408 KB on average over 48 weeks with 14,531–18,103 chapters recorded. Filling all 784 tiles added 23 KB on average at week 48. The largest layered office save reached 1,009,279 bytes. These measurements cover whole files on disk. They do not isolate chapter data or measure RAM.

At year and decade boundaries, hold the office layout fixed and record active and completed manga counts, chapter counts, compressed bytes, retained heap and peak memory during save and load. Compare against a test copy with historical chapter records excluded to isolate their contribution. Verify that the full save restores chapter history and the next weekly results.

### Weekly chapter production benchmark

Unity 6000.5.6f1 Edit Mode, seed 19800101. Compare the previous weekly calculation with all 12 clock ticks plus weekly close. Each title has its own editor and a weekly chapter due. Full Production, default swing, random events off. Average six four-week runs after one warm-up run. Exclude roster creation, rendering and unrelated simulation. These measurements include the new participant reference cache and release work, including XP. They measure the publishing system, not a whole frame.

| Titles | Usable ticks | Old week (ms) | New mean clock tick (ms) | New close (ms) | New week (ms) |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 100 | 8 | 0.257 | 0.0238 | 0.115 | 0.400 |
| 100 | 10 | 0.254 | 0.0274 | 0.109 | 0.437 |
| 100 | 12 | 0.259 | 0.0326 | 0.111 | 0.502 |
| 500 | 12 | 1.339 | 0.1718 | 0.593 | 2.654 |
| 1,000 | 12 | 2.716 | 0.3427 | 1.168 | 5.281 |

At 100 titles and 10 usable ticks, Balanced averaged 0.362 ms per week. Two experimental splits in the benchmark copy averaged 0.309 ms for 50% work, 20% stress relief and 15% each mood, and 0.234 ms for 20% work with equal recovery shares. The thread allocation counter also returned zero for known allocations, so these timings establish no allocation bound. Measure arc boundaries, UI, other systems and longer runs separately.

### Rival production comparison

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Performance</strong></span> **Specialist AI trial.** Track all of the following as high priority. Use the existing developer warnings and profiler capture rules when a budget is exceeded. Check the [production rules](Publishers.md#rival-series-simulation) and [settings](Settings.md#rival-production-difficulty) together.

| Check | Regression signal |
| --- | --- |
| Editor generation and specialty matching | Extra per-title arrays, a search across the whole roster during weekly production, or a substitute below the [eligibility threshold](Publishers.md#editor-slot-reservations). Test both exact cutoffs and one point below. Time generation and hiring separately. |
| 150% points and 40% support influence | More than one calculation per active title per week, processing rivals on player ticks, or applying a rate to already banked points. Compare identical teams and seeds. |
| [Percentage allocation](Publishers.md#ai-editor-targets) | Time Balanced, Recovery and Maintain separately. Count eligible titles, breaches, weeks at minimum production and completed releases. Check for a per-tick loop, temporary collections or repeat processing on reload. |
| [AI final quality](Chapter%20Quality.md#rival-chapter-quality) | Count one quality draw per release, zero between releases. Investigate any second draw, pre-curve chapter multiplier or discrepancy between the saved score and sales input. |
| Week close, releases and memory | Repeat the 100-title test below. Investigate new steady-state allocations, sustained mean regressions or worse tail delays. Also test full shifts in the player build, arc boundaries, history growth, saves and loaded games. |
| Long campaigns | Profile the default 200-editor pool with four and ten rivals, record unfilled specialist slots, weekly processing time, pass rates by mangaka tier, mood values, sales and fan retention. Repeat across seeds and external playtests. |

**Historical baseline for 100 specialist titles.** Both measurements predate percentage allocation and the final-quality roll. Re-run this comparison after Unity integration. Unity 6000.5.6f1, 64-bit Edit Mode, Mono, seed 19800101, four publishers, 100 level 12 editors, Normal. The same editor ratings, assignments, arc rates and mangaka went into each version. The previous plan spent seven actions on work and three on recovery. The trial used all ten with fixed conditions. Each row uses 3,000 warmups and 10,000 measured calls to `RivalSeriesSimulator.CloseWeek`, alternating order randomly. Times are milliseconds per 100-title week.

| Workload | Version | Fastest 10 mean | Overall mean | Slowest 10 mean |
| --- | --- | ---: | ---: | ---: |
| Monthly titles, no releases | Previous | 0.02929 | 0.03247 | 0.15745 |
| Monthly titles, no releases | Trial | 0.01549 | 0.01746 | 0.11870 |
| All weekly titles releasing | Previous | 0.04878 | 0.05092 | 0.10903 |
| All weekly titles releasing | Trial | 0.03433 | 0.03615 | 0.13622 |

Average elapsed time fell 46.2% for progress and 29.0% for releases. The slowest ten release samples averaged 0.02719 ms longer. Recheck that tail under load. Timing excludes setup, UI, sales, saves, hiatuses, arc transitions and growing history buffers. Mean contributions rose from 5.811 to 20.627 points because the formula and work count changed together.

**Memory.** Both rate structures measured 12 bytes. Over 10,000 warmed calls per version and workload, the Editor heap profiler showed zero net growth and zero collections. Its control allocation grew the heap by 933,888 bytes. The Editor thread counter failed that control and was discarded. A separate 32-bit Unity Mono run verified the counter with 1,040,000 allocated bytes and measured zero managed bytes during both steady-state loops. These checks do not bound retained histories or total game memory.

#### Historical Balanced comparison

The earlier trials below predate specialist-only assignments and fixed working conditions. Keep them for regression work. The former approximation and recovery cache are inactive.

A separate 40-week timing sample per configuration used one editor per weekly title. The four-week sequence was repeated ten times after warm-up, with rotated execution order. At 100 active titles and 10 usable ticks, median times were 0.2485 ms for the old weekly player code, 0.3239 ms for Balanced player ticks, 0.0492 ms for the weekly rival pass, 0.0475 ms with a recovery cache, 0.0592 ms scanning a catalog with nine completed titles per active title, and 0.1647 ms resolving participant GUIDs. The rival pass includes genre XP. The player path also handles relationships, editor progression and skill XP.

Keep the two participant references and active title list. On this 64-bit editor these cost 16 bytes of references per title and 8 bytes per reserved list slot before overhead. The optional recovery cache requires 8 bytes of fields per employee. Across four warmed Unity heap samples it added about 18 bytes per employee including allocation overhead. The gain was inconsistent across workloads. Leave this cache out for now.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Rival quality approximation.** Compare the saved chapter percentages using identical teams on Normal. The historical trial used no flat score correction. Across 18,000 comparisons, the largest absolute gap was **13 percentage points** (39% player versus 52% rival, or 48% versus 61% in the controlled sample). Only 30 comparisons reached a gap of at least 10 points. With random variation off, the largest gap was 5 points. Recheck this baseline separately from [difficulty adjustments](Settings.md#rival-production-difficulty). Across 12,000 generated comparisons the mean absolute gap was 0.67 percentage points with normal variation, with 89.21% within one point. Across 6,000 controlled comparisons at 25, 50, 75 and 100 skill and opening moods, the average absolute gap was 2.08 points. The 75 group averaged 60.29% for players and 62.36% for rivals, with a 3.03-point mean absolute gap. Check whether rating thresholds favor rivals before changing the weekly calculation.
