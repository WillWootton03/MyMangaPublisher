# Prestige and Progression — System Diagrams

[Prestige design](../Prestige%20and%20Progression.md) · [Scoring](#scoring) · [Ranking](#ranking) · [Progression](#progression)

## What this system does

The player starts at Tier 1. Each publisher holds one current tier from 1 to 5. Releases change points throughout the year. The monthly ladder previews standings. Only the annual result changes tiers.

## Simulation and performance

| Trigger | Work selected | Checks |
| --- | --- | --- |
| Published chapter | Update the releasing publisher from the settled score and revenue. Include one-shots and rival releases. | One credit per release. Delays, report views and reloads add none. |
| MonthlyProcessor.CloseMonth | Build the provisional ladder from current publisher totals after closing the ledger. | Show rank out of all publishers, rounded points, monthly change and movement lines. Fan points pending. No rewards, random draw or tier changes. |
| YearEndProcessor.CloseYear | After December’s report, score net fans and collect settled rewards. Rank the full field once, then apply changes. | No chapter-history scan. Preserve final results and reset only for a new playable year. |

Use the [dispatch trace](../Performance.md#period-dispatch-trace) and [workload checks](../Performance.md#workloads). Record elapsed time per phase, scored releases, archived chapters visited, publisher count, reward credits, tier changes, fan adjustments and annual resets. Test December week 4, a save during settlement, a tie and the final December 2029 close. [Fail](../Performance.md#failure-rules) if results change on replay or any stage runs twice.

## Class diagram

### Scoring

```mermaid
classDiagram
  direction TB
  class Publisher {
    +Guid Id
    +int Prestige
  }
  class PublisherStanding {
    +decimal YearPoints
    +long ChapterScoreSum
    +int ChapterCount
    +int LastYearFans
    +BeginYear(int openingPoints) void
    +RecordRelease(Guid releaseId, int score, decimal revenue) void
    +CreditReward(Guid resultId, decimal points) void
    +ApplyAnnualFans(int currentFans) int
    +SaveClosingTotal(int fans) void
    +AverageQuality() decimal
  }
  class PrestigePoints {
    <<static>>
    +ChapterPoints(int score)$ int
    +SalesPoints(decimal revenue)$ decimal
    +FanPoints(int netChange)$ decimal
    +DisplayedPoints(decimal total)$ int
  }
  Publisher "1" *-- "1" PublisherStanding : annual record
  PublisherStanding ..> PrestigePoints : uses
```

- [Publisher](Publishers.md#class-diagram) owns the current tier. The annual record stores the running decimal total including starting points. Initialize `LastYearFans` from opening fans once. A new year resets chapter totals and points while preserving that baseline.
- `RecordRelease()` consumes each committed release once. Above 70 add the excess, below 40 subtract the shortfall. Add revenue ÷ 10,000 at full precision. Keep the score sum and count even for neutral chapters and ended titles. [SalesLedger](Sales.md#class-diagram) supplies annual revenue for ties.
- `ApplyAnnualFans()` reads [PublisherFanBase.Total()](Fans.md#class-diagram) before the ceremony. Return the signed change from `LastYearFans` for ranking and credit fans ÷ 1,000 for gains or ÷ 500 for losses. Keep this input in the current close until ranking finishes. The only historical fan counter is `LastYearFans`.
- `CreditReward()` receives already calculated points from [Awards](../Awards.md#awards) and [Mangaka](../Mangaka.md#publisher-decade-rewards). Use the [existing settlement identity](../Calendar%20and%20Simulation.md#boundaries-and-saves) for each release or reward. Distinct wins for the same publisher count separately. Replaying an identical result adds nothing.
- `DisplayedPoints()` rounds a copy of the total to the nearest whole point, with halves away from zero. See [precision examples](../Prestige%20and%20Progression.md#point-precision). Use the rounded number for the default label. On hover read the original decimal from the live total or the report row. Restore the rounded label on pointer exit without querying the simulation.

### Ranking

```mermaid
classDiagram
  direction TB
  class PrestigeLadder {
    +Preview(publishers) List~PrestigeRow~
    +RankAll(publishers, annualFanChanges, rng) List~Guid~
    +AllocateTargets(int publisherCount) int[]
    +TargetTier(int rank, int[] targets) int
    +PlanChanges(ranking, targets) List~TierChange~
  }
  class PrestigeRow {
    +Guid PublisherId
    +decimal Points
    +int TierAtClose
    +int Rank
  }
  class TierChange {
    +Guid PublisherId
    +int OldTier
    +int NewTier
    +int Rank
    +FanAdjustmentRate() decimal
  }
  MonthlyProcessor ..> PrestigeLadder : preview
  YearEndProcessor ..> PrestigeLadder : final
  PrestigeLadder ..> PrestigeRow : snapshots
  PrestigeLadder ..> TierChange : plans
```

| Operation | Rule |
| --- | --- |
| `Preview()` | Order by exact points and annual revenue so far. Show remaining ties as tied. Capture each row’s exact points, tier at close and provisional rank once per report. Show the current tier and provisional lines. Leave the simulation and random state unchanged. |
| `RankAll()` | Rank all publishers by exact points, then annual revenue, pre-ceremony net fan change and mean chapter quality. Resolve exact ties by a single saved draw. Preserve that ranking for news and reloads. |
| `AllocateTargets()` | For tiers 5 through 1 use 10 / 15 / 30 / 25 / 20%. Floor first and give empty bands one seat. Exclude bands already raised to one from the remainder pass. Break equal remainders in favor of the higher tier. Check the [5–11 publisher examples](../Prestige%20and%20Progression.md#allocating-target-positions). |
| `PlanChanges()` | Determine every target from the same final order before modifying publishers. Move at most two tiers either way. Record old and new tiers as a historical result. Actual tier counts may differ from target bands. |

[Prototype and alternatives](../Prestige%20and%20Progression.md#prestige-ladder) remain in the design. Start at 100 × tier. The 10 × tier test, other movement caps and the zero-start neighboring-tier ladder are inactive. A fallback run must use its own initialization and ranking rules.

### Progression

```mermaid
flowchart TB
  A["Week 48 releases settled"] --> B["Close December · provisional report"]
  B --> C["Calculate annual fan points"]
  C --> D["Credit award points once"]
  D --> E["Credit decade rewards when due"]
  E --> F["Rank all publishers and plan changes"]
  F --> G["Apply tiers and one fan adjustment per mover"]
  G --> H["Update capacity and save closing fans"]
  H --> I["Retain final reports and standings"]
  I --> J{"Another playable year?"}
  J -->|Yes| K["Begin year at 100 × new tier"]
  J -->|No| L["End Campaign · no 2030 reset"]
```

[YearEndProcessor](../Calendar%20and%20Simulation.md#period-processors) coordinates this sequence. Fans applies `TierChange.FanAdjustmentRate()` once, +2.5% for promotion or −2.5% for relegation, regardless of tiers moved. Skip unchanged publishers. Save every publisher’s closing fans after all adjustments. Keep year-end fan adjustments out of both years’ fan points. Send the settled changes to Calendar for news, even when the list of moves is empty.

[System owners](../Prestige%20and%20Progression.md#what-prestige-affects) read the publisher’s new tier and apply their own rules. Employees validates search limits. Editors checks declined pitches. Contracts checks eligibility, interest and acceptance. Publishers adjusts rival capacity immediately, dismissing only excess editors. Offices handles optional moves. Research preserves completed unlocks. Employee levels and mangaka skills progress independently.

## Relation diagram

[Settings](../Settings.md) supplies scoring and ladder values. The diagram below shows data and results exchanged with other systems.

```mermaid
flowchart LR
  subgraph IN["Feeds into Prestige"]
    direction TB
    MAN["<b>Manga</b><br/>published chapter score"]
    SAL["<b>Sales</b><br/>release and annual revenue"]
    FAN["<b>Fans</b><br/>current publisher fan count"]
    AW["<b>Awards</b><br/>award points"]
    MK["<b>Mangaka</b><br/>publisher decade points"]
    PUB["<b>Publishers</b><br/>publisher IDs and tiers"]
    CAL["<b>Calendar</b><br/>month and year close"]
  end

  P(["<b>Prestige and Progression</b>"])

  subgraph OUT["Reads from Prestige"]
    direction TB
    EMP["<b>Employees</b><br/>highest searchable tier"]
    MKO["<b>Mangaka</b><br/>candidate interest"]
    ED["<b>Editors</b><br/>declined pitch bar for rivals"]
    CON["<b>Contracts</b><br/>eligibility, interest and modifier"]
    PUBO["<b>Publishers</b><br/>rival staffing limits"]
    OFF["<b>Offices</b><br/>office tier unlocks"]
    RES["<b>Research</b><br/>prestige-gated nodes"]
    FANO["<b>Fans</b><br/>±2.5% on promotion or relegation"]
    CALO["<b>Calendar</b><br/>year-end news, monthly report"]
    GM["<b>Game Modes</b><br/>confirmed tier for achievement"]
  end

  MAN --> P
  SAL --> P
  FAN --> P
  AW --> P
  MK --> P
  PUB --> P
  CAL --> P
  P --> EMP
  P --> MKO
  P --> ED
  P --> CON
  P --> PUBO
  P --> OFF
  P --> RES
  P --> FANO
  P --> CALO
  P --> GM

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#be123c,stroke:#881337,color:#ffffff
  class CAL,CALO,GM setup
  class MK,EMP,MKO,ED people
  class MAN,CON pub
  class SAL,FAN,FANO aud
  class OFF,RES co
  class AW,PUB,PUBO comp
  class P core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Manga → Prestige | Count the saved score at publication once per release. |
| Sales → Prestige | Settled revenue per release and annual revenue for the first tiebreaker. |
| Fans → Prestige | Read the current total before awards for net growth and after all adjustments for the next baseline. |
| Awards → Prestige | Award points, applied before ranking |
| Mangaka → Prestige | Publishers of the decade's top three titles get direct prestige points |
| Publishers → Prestige | The player and every rival are ranked together |
| Calendar → Prestige | Monthly preview and annual settlement in that order. |
| Prestige → Employees / Mangaka | Cap employee searches by current tier. Influence mangaka recruitment while keeping [generation tiers](../Mangaka.md#generation-tiers) independent. |
| Prestige → Editors / Contracts | Rival quality thresholds for declined pitches. Eligibility, interest and acceptance follow [Contracts](../Contracts.md#weekly-bidding). |
| Prestige → Publishers | Update editor limits. Relegated rivals dismiss only excess editors and move offices later. |
| Prestige → Offices / Research | Office tier unlocks and prestige-gated research |
| Prestige → Fans | Promotion +2.5%, relegation −2.5% publisher fans |
| Prestige → Calendar | Provisional points, rank and movement lines at month end. Final standings and confirmed changes for annual news. |
| Prestige → Game Modes | Evaluate the [Tier 5 achievement](../Game%20Modes%20and%20Tutorial.md#achievements) after a confirmed tier change. |
