# Sales — System Diagrams

**Source document:** [Sales](../Sales.md)

## What this system does

All schedules and one-shots use [one payout at publication](../Sales.md#release-timing) for player and rival titles. Older chapters earn nothing more.

1. Read the [eight pre-sale fan groups](../Fans.md#audience-by-target-group). Include initial followers on chapter one. Use the updated popularity and the released chapter’s quality.
2. Apply the [purchase rules](../Sales.md#base-purchases-per-release) and each group’s campaign rate. Sum all eight results without rounding.
3. Apply economy, difficulty, Legend status and signed schedule. Round once, then multiply by the price for the release year.
4. Commit the result and post revenue once. [New fans](../Fans.md#launches-gains-and-losses) follow sales. One-shots and delayed releases use their actual publication date.

## Simulation and performance

```mermaid
flowchart TB
  A["Published chapter · player or rival"] --> B["Read pre-sale groups and calculate once"]
  B --> C["Commit copies and revenue"]
  C --> D["Credit fan changes once"]
  C --> E["Update monthly rows and running totals"]
  E --> F["Month close · ranks and report"]
  E --> G["Annual and decade totals for settlement"]
```

**[Dispatch](../Calendar%20and%20Simulation.md#period-processors).** WeeklyProcessor rotates the twelve-week publisher window once per week, including empty weeks. Manga resolves only due releases. MonthlyProcessor settles the current month after week 4 and before annual settlement. YearEndProcessor reads completed annual and decade totals before reset. A menu read never advances these processors.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Performance</strong></span> **[Performance checks](../Performance.md#sales-storage-and-ranking-comparison).** Track paid releases, month rows, participating titles and rows read per sort. Test a $10,000 release with 2,000 new fans. The next week, reload, December close and report reads must never credit it twice. Log the [uncapped fan purchase component](../Sales.md#release-schedule-multipliers) separately from casual purchases in debug mode only.

## Class diagram

[Release](#release-calculation) · [History](#sales-history) · [Share](#market-share) · [Rankings](#rankings) · [Connections](#relation-diagram)

### Release calculation

```mermaid
classDiagram
  direction TB
  class SalesCalculator {
    +ResolveRelease(Manga title, int chapter, int week, int score) SalesResult
    +FanPurchases(long groupFans)$ decimal
    +RemainingAudience(GroupGains audience, long fans)$ decimal
    +CasualBuyers(remaining, p, q, mode)$ decimal
    +LegendMultiplier(bool legend, int score)$ decimal
    +CopiesSold(decimal subtotal, SalesMultipliers factors)$ long
  }
  class SalesBonuses {
    +decimal Specialty
    +float[] CampaignByGroup
    +decimal TitleAward
    +Sum(DemographicGroup group) decimal
  }
  class SalesMultipliers {
    +decimal ScheduleMultiplier
    +decimal Economy
    +decimal Difficulty
    +decimal Legend
  }
  class PriceTable {
    +PricePerCopy(int year)$ decimal
  }
  SalesCalculator ..> SalesBonuses : per group
  SalesCalculator ..> SalesMultipliers : once per release
  SalesCalculator ..> PriceTable : actual year
```

`SalesBonuses.Sum(group)` owns the grouped addition. Read Marketing’s shared eight rates and combine both topic slots in each fan group. Use the [single remaining audience and allocation](../Sales.md#sales-modifiers-and-pricing). Do not subtract all fans from every group. The chapter’s popularity already includes launch hype.

Use `CasualFormula` (PopularityAndQuality, PopularityOnly, PopularityTimesQuality) and `StackingRule` (Grouped, Additive, Multiplicative) as independent test settings. Apply economy once in the selected formula. Neither alternative changes the final rounding order.

### Sales history

```mermaid
classDiagram
  direction TB
  class SalesResult {
    <<struct>>
    +Guid MangaId
    +Guid PublisherId
    +int Chapter
    +int AbsoluteWeek
    +long CopiesSold
    +decimal Revenue
  }
  class SalesLedger {
    +List~MonthRelease~ CurrentMonth
    +Dictionary~Guid, PublisherSales~ Publishers
    +long[] GenreCopiesThisYear
    +Dictionary~Guid, long~ DecadeCopiesByTitle
    +HashSet~Guid~ ParticipantsThisYear
    +BeginWeek(int absoluteWeek) void
    +Record(SalesResult sale, Genre genre) void
    +PublisherRevenueThisYear(Guid publisherId) decimal
    +CloseMonth(int absoluteWeek) void
    +CloseYear(int year) void
  }
  class MonthRelease {
    <<struct>>
    +Guid MangaId
    +int Chapter
    +long CopiesSold
  }
  class PublisherSales {
    +long[] CopiesByWeek
    +decimal RevenueThisYear
  }
  SalesLedger ..> SalesResult : consumes once
  SalesLedger *-- MonthRelease : four weeks
  SalesLedger *-- PublisherSales : by publisher ID
```

The `SalesResult` exists for the release handoff only. [Manga](Manga.md#annual-totals) updates its two weekly histories, quality, revenue and chapter count. [Finances](Finances%20and%20Economy.md#class-diagram) posts money. Keep [Sales history](../Sales.md#sales-history) bounded. Preserve open-month rows through save/load. At year end, let awards, prestige, trends and any due Legend selection consume the closing figures before clearing their respective periods. Preserve the 12-week window across January.

### Market share

```mermaid
classDiagram
  direction TB
  class MarketShare {
    +AllShares(SalesLedger ledger) Dictionary~Guid, decimal~
  }
  MarketShare ..> PublisherSales : sum twelve slots
  MonthlyReportView ..> MarketShare : snapshot
  AchievementTracker ..> MonthlyReportView : Dominate
```

Rotate the expired slot using the absolute week. Sum the window once per publisher and compute the market denominator once. At zero return 0% for all and reset the [Dominate streak](../Game%20Modes%20and%20Tutorial.md#achievements) once on month close. A report read returns the saved result.

### Rankings

```mermaid
classDiagram
  direction TB
  class TopFiftyRanking {
    +Build(TopFiftySort sort, int week) List~TopFiftyEntry~
    +MetricFor(Manga title, TopFiftySort sort, int week) decimal?
    +TopTenByCopies(int week) List~Guid~
  }
  class TopFiftyEntry {
    <<struct>>
    +int Rank
    +Guid MangaId
    +Guid MangakaId
    +decimal? Metric
  }
  class TopFiftySort {
    <<enumeration>>
    TotalCopies
    AverageSalesPerChapter
    TotalRevenue
    AverageChapterQuality
    LifetimeFans
    YearOverYearGrowth
  }
  class MonthlyRanking {
    +TopQuarterReleases(List~MonthRelease~ rows) List~MonthRelease~
    +BestFiveTitles(Guid publisherId) List~Guid~
  }
  TopFiftyRanking ..> YearlyMangaStats : reads matching weeks
  TopFiftyRanking ..> TopFiftyEntry : temporary rows
  TopFiftyRanking ..> TopFiftySort
  MonthlyRanking ..> MonthRelease : closing month
```

#### All-time lists

```mermaid
classDiagram
  direction TB
  class AllTimeRankings {
    +MangaBoard[] MangaLists
    +ChapterBoard[] ChapterLists
    +OnPublished(SalesResult sale, int newFans, int score) void
  }
  class MangaBoard {
    +Row[] Rows
    +int Count
    +bool Dirty
    +Update(Row previous, Row next) void
  }
  class Row {
    <<struct>>
    +Guid Id
    +decimal Metric
  }
  class ChapterBoard {
    +ChapterRow[] Rows
    +int Count
    +Insert(ChapterRow entry) void
  }
  class ChapterRow {
    <<struct>>
    +Guid MangaId
    +int Chapter
    +decimal Metric
  }
  AllTimeRankings *-- MangaBoard : nine
  AllTimeRankings *-- ChapterBoard : nine
  MangaBoard *-- Row : up to 100
  ChapterBoard *-- ChapterRow : up to 100
```

Read the cutoff from the last occupied row of a full list. [Sales](../Sales.md#all-time-manga-and-chapter-rankings) defines updates and persistence. Rebuild stale title quality before display. The annual menu uses its own rows.

#### Annual rankings

- [Publishers](Publishers.md#class-diagram) owns the selected menu sort. Build temporary entries from participating title IDs only. Bind the title, cover, publisher, latest chapter and saved score from the existing records. Read the current week from the calendar. [Rival eligibility](../Contracts.md#rival-bid-chances) always ranks by year-to-date copies, independently of the display sort.
- At month close, run [`MonthlyRanking.TopQuarterReleases()`](../Sales.md#monthly-one-shot-sales-cutoff) before monthly break checks. Return an empty list for zero releases. Otherwise sort all release rows by copies descending and read the cutoff at zero-based index `ceil(count × 0.25) − 1`. Return every row at or above that copy count, including ties. [Contracts](../Contracts.md#one-shot-catalog-and-serialization) checks one-shot eligibility.
- Group by title for the player’s five monthly best-sellers. Commit both results before releasing the month’s rows. No all-time list is required by the current menu.

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `Manga`, `Genre` | Manga | Popularity, chapter score, yearly stats |
| `GroupGains`, `SeriesFanBase`, `DemographicGroup` | [Fans](Fans.md#class-diagram) | Target readership and pre-sale fans across eight groups |
| `YearlyMangaStats` | [Manga](Manga.md#annual-totals) | Weekly copies and annual title statistics |
| `TopFiftyMenu` | [Publishers](Publishers.md#class-diagram) | Selected sort and profile links |
| `MonthlyReportView`, `AchievementTracker` | Calendar and Simulation, Game Modes | Closed report and achievement evaluation |

All IDs are `Guid` (`System.Guid`).

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `FanPurchases()` | 70% of existing series fans, counted before this release's new fans |
| `RemainingAudience()` | `max(0, genre audience − existing series fans)`; the 130% ceiling is only for fan gains |
| `CasualBuyers()` | Prototype: `remaining × (0.70 × P + 0.30 × Q) × 0.02`. Alternatives: `remaining × P × 0.02` or `remaining × P × Q × 0.02` (P, Q as 0–1) |
| `SalesBonuses.Sum()` | Add specialty, the group’s [running boost](../Marketing.md#demographic-targeting) and title award bonus once. The publisher award bonus affects new publisher fans only. |
| `LegendMultiplier()` | Standard 1; Legend 5 at chapter quality 70+, 0.5 below |
| `CopiesSold()` | Round the summed group subtotals × economy × difficulty × Legend × schedule once. Use ×1 weekly, ×1.5 every two weeks and ×3 monthly or one-shot. |
| `PriceTable.PricePerCopy()` | 1980 $1.50, 1990 $1.75, 2000 $2.00, 2010 $2.25, 2020 $2.50 |
| `SalesResult.Revenue` | Rounded copies × actual release price, posted once to the weekly ledger. |
| `MarketShare.AllShares()` | Publisher copies ÷ market copies in the last 12 weeks. Return zero on an empty market. |
| `TopFiftyRanking.Build()` | Titles with at least one release this calendar year; resets each January; compares the same elapsed weeks |
| `MetricFor()` | Total copies (default); average copies per chapter; total revenue; average chapter quality; lifetime fans (archived titles included); year-over-year growth (N/A for missing or zero prior totals, listed last) |
| Stacking alternatives | Additive: `1 + all bonuses + economy change`. Multiplicative: each factor multiplied in turn |

---

## Relation diagram

How Sales connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Sales"]
    direction TB
    MAN["<b>Manga</b><br/>popularity, chapter score, release"]
    FAN["<b>Fans</b><br/>existing series fans, genre audience,<br/>specialty"]
    MKT["<b>Marketing</b><br/>running campaign boost"]
    AW["<b>Awards</b><br/>4-week series bonus"]
    EVT["<b>Events</b><br/>economy factor"]
    MK["<b>Mangaka</b><br/>Legend status"]
    GM["<b>Settings</b><br/>purchase rates, prices and difficulty"]
    TR["<b>Trends</b><br/>bigger genre audience"]
    CAL["<b>Calendar</b><br/>decade price, January reset"]
  end

  S(["<b>Sales</b>"])

  subgraph OUT["Reads from Sales"]
    direction TB
    FIN["<b>Finances</b><br/>release revenue"]
    PRE["<b>Prestige</b><br/>revenue points"]
    TRO["<b>Trends</b><br/>copies by genre"]
    AWO["<b>Awards</b><br/>sales this year"]
    PUB["<b>Publishers</b><br/>Top 50, market share"]
    CON["<b>Contracts</b><br/>top-10 titles, one-shot sales rank"]
    MKO["<b>Mangaka</b><br/>decade copies for Legends"]
    MANO["<b>Manga</b><br/>yearly copies and revenue"]
    CALO["<b>Calendar</b><br/>monthly report"]
    ACH["<b>Game Modes</b><br/>Dominate streak"]
  end

  MAN --> S
  FAN --> S
  MKT --> S
  AW --> S
  EVT --> S
  MK --> S
  GM --> S
  TR --> S
  CAL --> S
  S --> FIN
  S --> PRE
  S --> TRO
  S --> AWO
  S --> PUB
  S --> CON
  S --> MKO
  S --> MANO
  S --> CALO
  CALO --> ACH

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#15803d,stroke:#14532d,color:#ffffff
  class GM,CAL,CALO,ACH setup
  class MK,MKO people
  class MAN,CON,MANO pub
  class FAN,MKT,TR,TRO aud
  class FIN co
  class AW,EVT,PRE,AWO,PUB comp
  class S core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Manga → Sales | The release, its schedule, popularity and chapter score |
| Fans → Sales | Existing series fans (70% buy); the genre audience for casual buyers; specialty +15% / +5% |
| Marketing → Sales | Running campaign boost, full for target groups and partial for crossover groups |
| Awards → Sales | For four weeks, +10% for the first series win and +5 percentage points per extra win, capped at +30% per title |
| Events → Sales | The economy factor, such as 0.90 in a 10% recession |
| Mangaka → Sales | A Legend's chapters sell ×5 at quality 70+ and ×0.5 below |
| Settings → Sales | Purchase rates, formula options, prices and the difficulty sales multiplier. |
| Trends → Sales | Read target audiences after trend adjustments through Fans. Never add a direct trend multiplier. |
| Calendar → Sales | The decade sets the price per copy; the Top 50 resets in January |
| Sales → Finances | Each release's revenue is posted to the weekly ledger |
| Sales → Prestige | +1 prestige point per $10,000 of revenue |
| Sales → Trends | Copies by genre across all publishers rank next year's trends |
| Sales → Awards | Sales this year, one of the three award measures |
| Sales → Publishers | Top 50 rankings and the 12-week market share for every publisher |
| Sales → Contracts | Current-year top ten by copies for rival bids. Monthly top quarter by individual release for sales-only one-shot eligibility. |
| Sales → Mangaka | Copies sold in the decade pick the Legends |
| Sales → Manga | Pass the committed result to the title’s annual statistics once. |
| Sales → Calendar | Income, trailing market share and the player’s top five best-selling titles this month. |
| Calendar → Game Modes | Use the closed share once for Dominate. Empty markets grant no progress. |
