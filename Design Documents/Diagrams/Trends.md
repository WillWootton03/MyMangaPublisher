# Trends — System Diagrams

**Source document:** [Trends](../Trends.md)

## What this system does

Each year, one **major** and one **minor** genre are trending.

- **Bigger audience:** the major genre's audience grows 25% and the minor's 10%. Other genres lose nothing.
- **More fans:** titles in either trending genre get +10% new fans in every demographic group.
- **No direct sales bonus:** trends only raise sales through the bigger audience.

**How the next pair is chosen.**
- **Ranking:** at year end, the genres are ranked by copies sold across all publishers that year. The outgoing major counts at 75% and the outgoing minor at 90% so their boost doesn't keep them on top.
- **Ties.** Compare new series fans gained that year, chapter-weighted mean quality, then chapter count. Resolve any remaining tie once and save the order.
- **Dynamic worlds:** the first year's pair is random and every later year comes from the ranking.
- **Historical worlds:** a preset pair is used in 1980 and at each decade start.

**Visibility.** Trends always affect the market, but the player can't see which genres are trending until they finish that year's **Research Market Trends** report.

Split the market at creation and again when the decade population changes. Each of the eight reader groups is divided across the six genres by its weights. That baseline is stored separately so trend boosts never compound.

---

## Simulation and performance

```mermaid
flowchart TB
  A["December week 4 settled · month closed"] --> B["Archive the outgoing pair once"]
  B --> C{"Next year playable?"}
  C -->|No| D["Finish December 2029"]
  C -->|Yes| E{"Historical decade reset?"}
  E -->|Yes| F["Read preset for incoming year"]
  E -->|No| G["Read Sales and Manga before annual reset"]
  G --> H["Rank six genres once"]
  H --> I["Save next pair · start hidden"]
  F --> I
  I --> J["Refresh decade baseline if due · apply pair once"]
```

[YearEndProcessor.CloseYear](../Calendar%20and%20Simulation.md#period-processors) owns dispatch after weekly and monthly settlement. At game creation select the first pair directly. Ordinary weeks, menu reads and research reveals never select trends. A terminal close schedules no 2030 work.

[Performance checks](../Performance.md#annual-trends) count participating titles, six temporary rows, tie draws, baseline allocations and reveals. Verify zero chapter history scans, identical results on reload and no compounding when a genre repeats.

## Class diagram

[Trend selection](#trend-selection) · [Market allocation](#market-allocation) · [Discovery and history](#discovery-and-history) · [Connections](#relation-diagram)

### Trend selection

```mermaid
classDiagram
  direction TB
  class TrendSelector {
    +SelectFirstYear(WorldSetting world, Random rng) TrendYear
    +SelectNextYear(TrendYear current, WorldSetting world, Random rng) TrendYear
    -Aggregate(MangaCatalog catalog) GenreYearTotals[]
    -AdjustedCopies(Genre genre, TrendYear current) decimal
    -Rank(GenreYearTotals[] rows, Random rng) Genre[]
  }
  class GenreYearTotals {
    <<struct>>
    +Genre Genre
    +long NewSeriesFans
    +long QualitySum
    +long ChapterCount
    +MeanQuality() decimal?
  }
  class HistoricalTrendPreset {
    <<struct>>
    +int Year
    +Genre MajorGenre
    +Genre MinorGenre
  }
  TrendSelector ..> SalesLedger : raw copies
  TrendSelector ..> GenreYearTotals : six temporary rows
  TrendSelector ..> HistoricalTrendPreset : reset years
  TrendSelector ..> GameSettings : factors and presets
```

| Step | Rule |
| --- | --- |
| Opening | Dynamic draws two distinct genres once. Historical uses the 1980 preset. Use world selection independently of the economy. |
| Later years | Dynamic ranks every playable year. Historical reads the [incoming decade preset](../Settings.md#historical-trend-resets) at each reset and ranks otherwise. Keep source notes in [Trends](../Trends.md#historical-presets-for-playtesting). |
| Copies | Read each genre’s `SalesLedger.GenreCopiesThisYear` once. Multiply its 64-bit count by the outgoing factor in decimal arithmetic. Major ×0.75, minor ×0.90, others ×1. No ledger mutation or rounding. |
| Tiebreakers | Iterate [MangaCatalog.WithReleasesThisYear()](Manga.md#catalog-and-chapter-history) once. Sum `SeriesFansGainedThisYear`, `QualitySumThisYear` and `ChaptersThisYear` by genre. Include archived titles. Divide each summed quality by chapter count only when positive. |
| Ranking | Sort descending by adjusted copies, annual new series fans, mean quality and chapter count. Use the [empty-genre and tied-order rules](../Trends.md#annual-selection-and-tiebreakers). Save a final tie result with annual results before taking the first two genres. Never draw inside a sort comparison. |

### Market allocation

```mermaid
classDiagram
  direction TB
  class MarketAllocator {
    +RebuildBaseline(ReaderMarket market, DemographicWeights weights) void
    -SplitGroup(int readers, float[] weights) int[]
    +ApplyTrend(ReaderMarket market, TrendYear trend) void
  }
  MarketAllocator ..> ReaderMarket : baseline and current counts
  MarketAllocator ..> DemographicWeights : reads rows
  MarketAllocator ..> TrendYear : active genres
  MarketAllocator ..> GameSettings : audience boosts
```

1. On creation or a decade population change, [Fans](Fans.md#reader-market) provides the new group populations. Split each of eight demographic rows across six genres. Normalize weights, floor exact shares and assign remaining readers by largest fractional remainder, breaking ties in table order. Store each baseline once.
2. At the start of every playable year, read `ReaderMarket.BaselineReaders()` and write all 48 current counts through `StoreCurrent()`. Use +25% for major, +10% for minor and the unchanged baseline elsewhere. Never boost last year’s current counts.
3. Sales reads the resulting audience through Fans. [Fans](../Fans.md#trend-and-readership-modifiers) applies +10% new series fans once per release to every demographic for either trend, including crossover readers. Add applicable readership events once. Visibility never changes the bonus.

### Discovery and history

```mermaid
classDiagram
  direction TB
  class TrendYear {
    <<struct>>
    +int Year
    +Genre MajorGenre
    +Genre MinorGenre
    +TrendSource Source
    +IsTrending(Genre genre) bool
  }
  class TrendSource {
    <<enumeration>>
    Random
    Ranked
    HistoricalPreset
  }
  class TrendState {
    +TrendYear Current
    +AudienceBoost(Genre genre) float
    +NewFanBonus(Genre genre) float
    -HashSet~Guid~ RevealedTo
    +IsRevealed(Guid publisherId) bool
    +Reveal(Guid publisherId, int reportYear) void
  }
  class TrendHistory {
    -List~TrendYear~ Years
    +Add(TrendYear result) void
    +ForYear(int year) TrendYear
  }
  TrendState *-- TrendYear : active
  TrendHistory o-- TrendYear : completed years
  TrendYear --> TrendSource
```

[Research](Research.md#annual-trend-report) owns the annual room project. Accept a reveal only for a completed current-year report. Reveal both genres together to that publisher. Duplicate requests have no effect. Keep reader and sales statistics visible throughout. Never reveal the next pair in year-end news.

Save current discovery separately from the [four-field annual record](../Trends.md#discovery-and-saved-history). Archive the outgoing record once by year. On rollover clear only the expired visibility and report progress. Keep the permanent unlock. On reload restore the active pair and discovery without selecting, revealing or boosting again.

### Types owned by other systems

| Type | Owner | Input |
| --- | --- | --- |
| `Genre`, `MangaCatalog`, `YearlyMangaStats` | Manga | Six genres and annual per-title totals |
| `SalesLedger` | Sales | Existing raw genre counts |
| `ReaderMarket`, `DemographicWeights` | Fans | Population, readership and weights |
| `WorldSetting` | Game Modes and Tutorial | Dynamic or Historical selection |
| `GameSettings` | Settings | Saved world choice, effective rates and presets |

### Key rules behind the members

[Settings](../Settings.md#trends-and-events) supplies the market and ranking factors. `AudienceBoost()` and `NewFanBonus()` read the active genres and those settings without testing discovery. Discovery applies only to the current year. The annual result preserves the genre pair and its source separately from the order used to break ties.

---

## Relation diagram

How Trends connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Trends"]
    direction TB
    SAL["<b>Sales</b><br/>copies sold by genre this year"]
    FAN["<b>Fans</b><br/>population, weights and baseline"]
    MAN["<b>Manga</b><br/>new series fans, quality sum,<br/>chapters published"]
    GM["<b>Game Modes</b><br/>Dynamic or Historical world"]
    SET["<b>Settings</b><br/>boosts, factors and presets"]
    RES["<b>Research</b><br/>Market Trends report completed"]
    CAL["<b>Calendar</b><br/>creation and annual close"]
  end

  T(["<b>Trends</b>"])

  subgraph OUT["Reads from Trends"]
    direction TB
    FANO["<b>Fans</b><br/>bigger audiences, +10% new fans"]
    SALO["<b>Sales</b><br/>audience through Fans"]
    MK["<b>Mangaka</b><br/>Trend Chaser and Contrarian inspiration"]
    PUB["<b>Publishers</b><br/>trend chaser rivals"]
    CALO["<b>Calendar</b><br/>year-end news reminder"]
  end

  SAL --> T
  FAN --> T
  MAN --> T
  GM --> T
  SET --> T
  RES --> T
  CAL --> T
  T --> FANO
  FANO --> SALO
  T --> MK
  T --> PUB
  T --> CALO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#15803d,stroke:#14532d,color:#ffffff
  class GM,CAL,CALO,SET setup
  class MK people
  class MAN pub
  class SAL,FAN,FANO,SALO aud
  class RES co
  class PUB comp
  class T core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Sales → Trends | Each genre's copies sold across all publishers that year rank the next pair |
| Fans → Trends | Population, weights and baseline counts for readership allocation. |
| Manga → Trends | Annual new series fans, summed chapter quality and release counts for each participating title. |
| Game Modes → Trends | The world setting picks random, ranked or preset selection |
| Research → Trends | Completing the year's Market Trends report reveals the pair to that publisher |
| Calendar → Trends | Initialize at creation. Close the current year once and prepare a pair only for the next playable year. |
| Settings → Trends | Effective audience and fan bonuses, ranking factors and historical pairs. |
| Trends → Fans → Sales | Fans stores adjusted audiences for sales. The direct +10% applies only to new fans. |
| Trends → Mangaka | Trend Chaser gains inspiration faster in the trending genre; Contrarian slower |
| Trends → Publishers | Trend chaser rivals react quickly to market shifts |
| Trends → Calendar | For a playable next year, remind the player about trend research without disclosing the pair. |
