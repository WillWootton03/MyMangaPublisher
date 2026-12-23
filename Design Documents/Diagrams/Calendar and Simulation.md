# Calendar and Simulation

[Design rules](../Calendar%20and%20Simulation.md) · [Performance](../Performance.md) · [Architecture](ARCHITECTURE.md#simulation-dispatch)

## Dispatch

```mermaid
flowchart TB
  CLOCK["Calendar and Simulation<br/>week, step and phase"] --> M["SimulationManager"]
  S["SimulationScheduler<br/>work due now"] --> M
  A["ActiveCollections<br/>eligible records"] --> M
  M --> W1["WeeklyProcessor"]
  M --> M1["MonthlyProcessor"]
  M --> Y1["YearEndProcessor"]
  W1 --> R["System resolvers<br/>one batch per task"]
  M1 --> R
  Y1 --> R
  R --> C["Commit results and update membership"]
  C --> Q["Reports at the relevant close"]
  M -.-> P["Performance<br/>timings, counters and alerts"]
  R -.-> P
```

## Class diagram

### Clock and dated work

`SimulationManager` owns the only clock. It advances work steps, requests due jobs from `SimulationScheduler` and dispatches each phase once. The scheduler indexes jobs by absolute week and phase. It never starts a weekly, monthly or annual pass.

```mermaid
classDiagram
  direction TB
  class SimulationManager {
    +int AbsoluteWeek
    +int WorkStep
    +double ElapsedStepFraction
    +SimulationPhase Phase
    +GameSpeed Speed
    +float SecondsPerWeek
    +SetSpeed(GameSpeed speed) void
    +Pause(ClockPauseReason reason) void
    +Resume() void
    +Tick(float deltaSeconds) void
    +AdvanceStep() void
    +ResumeDecision(Guid decisionId) void
    +Restore(SaveState state) void
    +IsCampaignOver() bool
  }
  class SimulationScheduler {
    +ScheduleOrReplace(ScheduledWork job) void
    +Cancel(WorkKey key) void
    +TakeDue(int week, SimulationPhase phase) WorkBatch
  }
  SimulationManager --> SimulationScheduler : requests due work
```

`Tick` converts elapsed time into steps. At 1× each week starts with 8 seconds of arrival, runs twelve work ticks over 30 seconds and ends with 8 seconds of departure. Only work dispatches ticks. Close the week after departure. Scale all three periods with game speed. `GameSpeed` supports Normal (1×), Double (2×) and Triple (3×). Pausing preserves the selected speed. `ClockPauseReason` distinguishes Player, Decision, Ceremony, Report and Warning from a title’s production pause. [Teams](../Teams.md#delegation) routes delegated decisions without stopping the clock. Tutorial prompts and other required choices hold the current phase until resolved.

`SimulationManager.MonthSettled` fires after the calendar advances, including the December close. `OfficeGridPreview` combines a `RosterSnapshot`, clock position, arrivals and `TileGrid.Layout` for each visited office in a `StudioSnapshot`. `StudioSaves` writes named manual slots and one rolling monthly slot per studio under `Application.persistentDataPath/Saves`. Check the file digest, calendar and layout before replacing the active studio. Restore office layout and paid prices with empty Build history. On save, preserve the week, office phase, step, fraction of the current commute or step, pending decisions, committed work, random state and due dates that cannot be derived. On restore, rebuild active groups, dated jobs and caches. Resume at the unfinished action without replaying earlier steps or draws.

### Period processors

```mermaid
classDiagram
  direction TB
  class WeeklyProcessor {
    +AdvanceWeek(int absoluteWeek) void
  }
  class MonthlyProcessor {
    +CloseMonth(int absoluteWeek) void
  }
  class YearEndProcessor {
    +CloseYear(int absoluteWeek) void
  }
  SimulationManager --> WeeklyProcessor : every week
  SimulationManager --> MonthlyProcessor : after week four
  SimulationManager --> YearEndProcessor : after December
  WeeklyProcessor ..> ResearchService : elapsed work time
  WeeklyProcessor ..> ContractBook : advances once
  WeeklyProcessor ..> FinanceResolver : posts batch
  MonthlyProcessor ..> FinanceResolver : collects then closes
  YearEndProcessor ..> ReportService : finalizes reports
```

Follow the [ordered calls](../Calendar%20and%20Simulation.md#period-processors) from the [dispatch trace](../Performance.md#period-dispatch-trace). A paused call resumes at its unfinished action. A missing call and an empty batch have different outcomes. The manager retains the clock and phase across all three helpers.

### Calendar and release calculations

```mermaid
classDiagram
  direction TB
  class CalendarDate {
    <<static>>
    +Year(int week)$ int
    +MonthOfYear(int week)$ int
    +WeekOfYear(int week)$ int
    +WeekOfMonth(int week)$ int
    +IsMonthEnd(int week)$ bool
    +IsYearEnd(int week)$ bool
    +IsDecadeStart(int week)$ bool
  }
  class ReleaseSchedule {
    <<static>>
    +WeeksPerChapter(PublicationSchedule schedule)$ int
    +StepsPerChapter(PublicationSchedule schedule)$ int
    +ReleasesPerYear(PublicationSchedule schedule)$ int
    +NextReleaseWeek(int actualReleaseWeek, PublicationSchedule schedule)$ int
  }
  SimulationManager ..> CalendarDate
  ReleaseSchedule ..> PublicationSchedule : derives weeks and steps
```

All date helpers take an absolute game week. Four weeks make a month, 12 a quarter, 48 a year and 480 a decade. January spans weeks 1–4 and December spans 45–48. An agreement or production cycle continues across a month or year boundary.

Derive [release timing](../Calendar%20and%20Simulation.md#release-schedules) from [Manga’s publication schedule](Manga.md#production-and-pauses). [Chapter Quality](Chapter%20Quality.md#class-diagram) reads these weeks and steps. Weekly, every two weeks and monthly use 12, 24 and 48 clock ticks per chapter, giving 48, 24 and 12 uninterrupted releases per year. A one-shot uses the monthly cycle. Reschedule a delayed publication job and cancel the old job. Preserve [Manga’s original due week](../Manga.md#from-pitch-to-ending) for Sales. After publication, add one signed interval to the actual release week if another chapter follows. There are no automatic rest weeks.

### Recurring work

```mermaid
classDiagram
  direction TB
  class ActiveCollections {
    +SetMembership(WorkKey key, bool eligible) void
    +Eligible(TaskKind task) WorkBatch
  }
  SimulationManager --> ActiveCollections
```

`WorkKey` distinguishes the owner, task and occurrence. A batch references existing records. Merge recurring and due work by key, recheck eligibility and process each occurrence once in stable order. Update group membership between phases. Dispatch [mangaka birthday checks](../Mangaka.md#retirement-and-replacement) before new signings or renewals. Handle a pending retirement on actual contract closure. Keep the intentional monthly candidate scan. System resolvers own the calculations. The optional [debug view](../Performance.md#debug-view) observes the same batches and never advances the clock.

## Weekly work

```mermaid
flowchart TB
  W["12 clock ticks · research and active player titles<br/>Series rolls and actions only through each title’s limit"] --> RP["Finish research within each step before tied deadlines"]
  RP --> AI["Close player production<br/>RivalSeriesSimulator.CloseWeek once"]
  AI --> R["Use saved scores for due releases<br/>then check missed slots"]
  R --> EXP["Close due running campaigns, even without releases"]
  EXP --> NEED["Check room essentials and shared scores<br/>Resolve office needs once"]
  NEED --> H["Settle staff and mangaka state, support XP and recovery"]
  H --> E["Weekly triggers use remaining event slots"]
  E --> BIDS["Resolve due advance bids once before expiry"]
  BIDS --> K["ContractBook.AdvanceWeek once per publisher"]
  K --> F["Finances posts the batch and remaining entries, then checks cash"]
  F --> M{"End of month?"}
  M -->|No| N["Advance once decisions are settled"]
  M -->|Yes| SALES["Rank releases and queue sales-only invitations"]
  SALES --> B["Monthly break check once per eligible mangaka"]
  B --> C["Employment gains, candidates, pitches, due moves, fan drift and loans"]
  C --> D["Close month and issue report"]
  D --> Y{"December close?"}
  Y -->|No| N
  Y -->|Yes| A["Run annual sequence before advancing"]
```

The weekly processor calls [ResearchService.AdvanceResearch()](Research.md#active-projects) with elapsed game time, including fractions of a step. At 95/100 RP and 100 RP per week, notify the waiting system at 5% of the week. If a decision pauses play, resume the unconsumed fraction only. No second research pass at weekly close.

The weekly processor dispatches deadline checks, bids and active contracts in their required phases under the manager. Process successful series events immediately on their ticks. Weekly triggers use the remaining shared allowance of three. [Break requests](../Events.md#monthly-break-requests) run separately at month end. Use one mandatory notice for burnout at 100 stress. Register burnout during production and finish the current week before the hiatus starts. Keep each completed week’s production points when work resumes. Reuse saved step progress after a midweek pause.

Each due [release](Manga.md#release-and-popularity) preserves the prior arc mean, then resolves quality and popularity. Read each buyer group once. Credit [full revenue](../Sales.md#release-timing) and then [fan gains and losses](../Fans.md#launches-gains-and-losses) once in the release week. Resolve progression and any arc completion before closing that week. The next week reads the saved results. For [rival titles](Publishers.md#rival-production), allocate production and recovery by percentage once per working week. On release, consume the score saved after curve B and the ±5% quality roll.

## Combined close

**End of week → end of month → end of year.** Resolve all week 48 publications, close December and issue the monthly report before annual scoring. A monthly title whose final arc chapter releases in December week 4 enters [Best Arc](Awards.md#key-rules-behind-the-members) that year. A one-week postponement puts it in January of the next playable year. Use the actual release week.

Retain annual results, including those of closed titles, through awards, rankings, reporting and any next-year calculations that need them. Reset annual counters only after the last reader finishes. Schedule no 2030 work.

```mermaid
flowchart TB
  A["December report complete"] --> FP["Calculate annual fan points"]
  FP --> B["Score awards and apply rewards"]
  B --> C{"End of decade?"}
  C -->|Yes| D["Legends and publisher rewards once"]
  C -->|No| E["Rank publishers, update tiers and save closing totals"]
  D --> E
  E --> F{"December 2029?"}
  F -->|Yes| G["Final standings and decade review<br/>Stop the Campaign"]
  F -->|No| H["Choose trends and events<br/>Prepare next year and news"]
  H --> I["Show decade review when due<br/>Resume play"]
```

## Reports and Campaign ending

```mermaid
classDiagram
  direction TB
  class ReportService {
    +BuildMonthlyReport(Guid publisherId, int week) MonthlyReportView
    +BuildYearEndNews(int year) YearEndNews
    +BuildDecadeReview(int decadeStartYear) DecadeReview
  }
  class MonthlyReportView {
    +MonthlyReport Finances
    +Dictionary~Guid, decimal~ MarketShare
    +List~PrestigeRow~ PrestigeLadder
    +List~Guid~ TopFiveTitles
  }
  class YearEndNews {
    +int Year
    +List~PrestigeRow~ FinalStandings
    +List~TierChange~ Changes
    +bool TrendResearchReminder
  }
  SimulationManager --> ReportService : read settled results
  ReportService ..> MonthlyReportView
  ReportService ..> YearEndNews
```

- **Monthly report.** Reuse the closed [finance report](Finances%20and%20Economy.md#class-diagram) for month, income and costs by category, operating profit, cash and debt. Show opening and closing cash, their difference, debt, publisher fans and fan change first. Keep profit and expenses inside the Total Change hover panel only. Show series fan change on Fan Change hover. Sales supplies four-week market share (zero if empty), copies and revenue by title. Highlight the best chapter and best completed arc. Replace the share chart with the top earner in the annual view. Retain the 12-week competitive window separately. Discard monthly release rows after saving rankings, invitations and report results. Prestige supplies the [provisional ladder](Prestige%20and%20Progression.md#ranking), rank and movement lines. Each `PrestigeRow` holds the exact points and provisional rank at close. Show the player’s rank out of all publishers and current tier. Derive the [monthly change](../Prestige%20and%20Progression.md#monthly-standings) from exact report values, using opening points in January. Show whole points and changes by default, exact decimals on hover and fan points as pending. Read the settled preview without drawing ties or changing tiers.
- **Year-end news.** Read final points, rank and confirmed tier from the annual standings captured before reset. Preserve the December preview separately. Show promotions and relegations from [tier changes](Prestige%20and%20Progression.md#class-diagram), even if nobody moved. For a new playable year, remind the player to research trends without revealing them.

```mermaid
classDiagram
  direction TB
  class DecadeReview {
    +int StartYear
    +int EndYear
    +long Sales
    +int Fans
    +decimal Prestige
    +Guid BestMangaId
    +Guid BestMangakaId
    +List~AwardRecord~ Awards
    +List~Guid~ OpeningRanking
    +List~Guid~ ClosingRanking
    +List~DecadeReward~ PublisherRewards
  }
  class CampaignEnd {
    +bool ByBankruptcy
    +FinalStandings() List~Guid~
  }
  ReportService ..> DecadeReview : reads credited rewards
  SimulationManager ..> CampaignEnd : ends once
```

- **Decade review.** Read [award records](Awards.md#class-diagram) and [publisher rewards](../Mangaka.md#publisher-decade-rewards) already credited. Each `DecadeReward` is a report entry for a publisher’s placements, fan bonus and prestige points. Show whole prestige points by default and the exact total on hover using the [display rule](../Prestige%20and%20Progression.md#point-precision). Show the previous decade at the start of 1990, 2000, 2010 and 2020. Update presentation, market assumptions, marketing channels and office equipment for the new decade.
- **Campaign end.** January 1980 through December 2029 covers 2,400 weeks. Show final standings and the 2020–2029 review before stopping. [Bankruptcy](../Finances%20and%20Economy.md#bankruptcy) can end play earlier. Opening a report never advances time, credits a reward or rerolls a result.

## System connections

```mermaid
flowchart LR
  GAME["Game Modes and Tutorial<br/>Teams · pauses and delegation"] --> SIM["SimulationManager"]
  SIM --> WP["WeeklyProcessor"]
  WP --> W["Work steps and releases<br/>Chapter Quality and Research<br/>Manga and Publishers"]
  WP --> P["Weekly work<br/>Employees, Mangaka, Editors<br/>Contracts, Events and Finances"]
  SIM --> MP["MonthlyProcessor"]
  MP --> M["Month close<br/>Events, Employees, Editors, Fans and Finances"]
  SIM --> YP["YearEndProcessor"]
  YP --> Y["Annual and decade work<br/>Awards, Mangaka, Prestige<br/>Publishers, Trends and Events"]
  M --> REP["ReportService"]
  Y --> REP
  DATA["Sales and finances<br/>Rankings and awards"] --> REP
```

See [work by system](../Calendar%20and%20Simulation.md#work-by-system) for action triggers, scheduled batches and work that can be skipped.

## Performance checks

| Trigger | Eligible work | Verify |
| --- | --- | --- |
| Work step | Active player titles and staffed projects | No inactive jobs or historical chapter scans. Each player title runs on ticks 1 through its budget (8–12). Skip later actions and series rolls. Save action, event count and title cursor. |
| Weekly dispatch | Recurring groups and jobs due in this phase | Compare eligible and visited counts. Record replaced and discarded jobs. Test a postponed release spanning December. |
| [Weekly office check](../Employees.md#office-needs) | Room essentials and shared scores, then facility presence in year one or full capacity later | Twelve work ticks and repeated edits produce one check at weekly close. A repaired shortage costs nothing. A persistent shortage applies once, even in December week 4 or after reload. |
| Player decision or reload | Unfinished phase and pending decision only | No duplicate payment, award, random roll or recovery tick. Delegated choices proceed without a manual pause. |
| December week 4 | Monthly title completing an arc | Verify one release, one monthly close and one Best Arc entry before annual reset. Reload at the ceremony and confirm identical results. Repeat with a January delay and check the new year only. |
| Closing week | Applicable monthly, annual and decade work | Time the combined close and each phase. Use the [largest boundary’s limit](../Performance.md#timing-targets) once. Verify the [reports](../Calendar%20and%20Simulation.md#reports). |
