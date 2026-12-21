# Manga — System Diagrams

**Design rules** · [Manga](../Manga.md)

[Overview](#what-this-system-does) · [Execution](#simulation-and-performance) · [Classes](#class-diagram) · [Data ownership](#data-ownership) · [Implementation rules](#implementation-rules) · [Relationships](#relation-diagram)

## What this system does

The Manga system tracks player and rival titles. Accepting a pitch rolls and saves its hidden story plan before negotiations. Create an **Ongoing** title once a signed contract covers the work. A failed negotiation creates no active title. A closed title stays **Completed**, **Canceled** or **Discontinued**.

While it runs, the manga keeps track of:

- **What it is:** title, genre, topics and release schedule.
- **How it is doing:** popularity from 0 to 100, every chapter score, and the quality of each story arc.
- **Where the story is going:** After the Beginning or a regular arc ends at or beyond 90% of the hidden target, announce the Conclusion once.
- **Whether it is paused:** illness, breaks, writer's block, burnout or a missing editor pause production. A player title paused for more than one week shows the red paused-manga alert.

Each release resolves in a fixed order:

1. Save the prior arc mean and count for this settlement, then score the chapter. Record it once in chapter history and update the series and arc averages. Capture Art and Characters scores using pre-XP skills.
2. On chapter one, initialize popularity with any eligible launch bonus once. Then update popularity on every release using the current arc average, including this chapter.
3. Read the three buyer groups from [opening audiences](../Sales.md#base-purchases-per-release). Start new titles at zero series fans.
4. Calculate copies using quality, updated popularity (Hype), schedule and the saved due week. Only outside purchases scale by schedule. Reset the next due week from actual publication if the series continues.
5. Post format revenue and settle [fan gains and losses](../Fans.md#launches-gains-and-losses) once, including for one-shots. Keep eligible gains for publisher conversion and gross gains for annual totals.
6. Award publication XP, relation gains and prestige. Editor support XP is earned separately each active production week.
7. For a completed serialized arc, apply the arc bonus on eligible gains through this chapter, then check for an ending or renewal. A one-shot completes without an arc bonus.

The Manga system owns the order, popularity and endings. The other systems own their own math.

Rival titles use the same `Manga` class. [Publishers](Publishers.md#rival-production) checks the editor’s main genre and adds progress once per working week. At release, use the saved chapter score for the common publication steps. Save `ActiveTitle.HasIntervened` after the first [target breach](../Publishers.md#ai-editor-targets). Carry conditions on the mangaka and derive the weekly percentages when needed.

---

## Simulation and performance

```mermaid
flowchart TB
  A["Active production or a due release"] --> B["Advance work or resolve one chapter"]
  B -.-> C["Performance · batch time and counts"]
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** Use active player titles for work and a separate list of due releases for all publishers. Keep paused titles eligible for recovery and alerts. Remove closed titles from production, preserving annual results.

**[Performance check](../Performance.md#failure-rules).** Count active, paused and released titles. Delay chapter one across a month boundary. The old date must yield zero releases and the new date exactly one. Keep the [deadline check](../Relationships.md#missed-publication-deadlines) separate. Test one loss per missed slot even with overlapping pauses and no replay after loading.

## Class diagram

[Manga](#manga) · [Active title](#active-title) · [Production and pauses](#production-and-pauses) · [Arc history](#arc-history) · [Catalog and chapter history](#catalog-and-chapter-history) · [Annual totals](#annual-totals) · [Release and popularity](#release-and-popularity) · [Contracts and story plan](#contracts-and-story-plan) · [Title generation](#title-generation)

### Manga

```mermaid
classDiagram
  direction TB
  class Manga {
    +Guid Id
    +string Title
    +Guid CoverArtId
    +Guid PublisherId
    +Guid MangakaId
    +Guid? LinkedOneShotId
    +MangaType Type
    +Genre Genre
    +Topic PrimaryTopic
    +Topic? SecondaryTopic
    +MangaStatus Status
    +int? LaunchWeek
    +int? LastReleaseWeek
    +int? ClosedWeek
    +HiddenStoryPlan StoryPlan
    +ArcHistory Arcs
    +YearlyMangaStats YearStats
    +List~AwardRecord~ Awards
    +ActiveTitle? Active
    +long LifetimeCopies
    +int LifetimeScoreSum
    +int LifetimeChapters
    +int? ArchivedLifetimeFans
    +AssignEditor(Guid? editorId, int week) void
    +StartArc(ArcType type, int length, float lockedBase) void
    +RecordChapterScore(ScoredChapter chapter, int week) void
    +ApplyPopularityChange(float change) void
    +RecordFanGains(int actualFans) void
    +FinishArc() void
    +Close(MangaStatus outcome, int week) void
  }

  class MangaType {
    <<enumeration>>
    OneShot
    Serialized
  }

  class MangaStatus {
    <<enumeration>>
    Ongoing
    Completed
    Canceled
    Discontinued
  }

  Manga --> MangaType
  Manga --> MangaStatus
```

Related classes · [ActiveTitle](#active-title) · [ArcHistory](#arc-history) · [YearlyMangaStats](#annual-totals) · [HiddenStoryPlan](#contracts-and-story-plan)

### Active title

```mermaid
classDiagram
  direction TB
  class ActiveTitle {
    +Guid? EditorId
    +Guid ContractId
    +float Popularity
    +PublicationFormat Format
    +ArcProgress? CurrentArc
    +ProductionState Production
    +bool HasIntervened
    +SeriesFanBase Fans
    +PendingArcDecision? PendingDecision
  }

  class PublicationFormat {
    <<enumeration>>
    Magazine
    SelfPublished
  }
  ActiveTitle --> PublicationFormat

  class ArcProgress {
    +ArcType Type
    +int LockedLength
    +float LockedBase
    +int ChaptersPublished
    +int ScoreSum
    +RunningQuality() float?
  }

  class PendingArcDecision {
    +ArcDecision State
    +List~ArcProposal~ Proposals
    +ArcType? SelectedType
    +int? SelectedLength
  }
  class ArcDecision {
    <<enumeration>>
    ChooseNextArc
    AnnounceConclusion
    AwaitRenewal
    AwaitContinueOrDiscontinue
  }

  Manga *-- "0..1" ActiveTitle
  ActiveTitle *-- "0..1" ArcProgress
  ActiveTitle *-- "0..1" PendingArcDecision
  PendingArcDecision --> ArcDecision
  PendingArcDecision *-- ArcProposal
```

Related classes · [Manga](#manga) · [ProductionState](#production-and-pauses)

### Production and pauses

```mermaid
classDiagram
  direction TB
  class ProductionState {
    +int? NextReleaseWeek
    +int WeeksCompleted
    +float AccumulatedPoints
    +WeeklyPreset Preset
    +TickAction[] Allocation
    +int NextAction
    +HashSet~PauseReason~ ActivePauses
    +int? PausedSinceWeek
    +SetPause(PauseReason reason, bool active, int week) void
    +AddTick(float points) void
    +FinishActiveWeek(PublicationSchedule schedule) bool
    +PausedWeeks(int week) int
  }

  class PublicationSchedule {
    <<enumeration>>
    Weekly
    EveryTwoWeeks
    Monthly
  }

  class PauseReason {
    <<enumeration>>
    Illness
    ApprovedBreak
    BurnoutHiatus
    WritersBlock
    NoEditor
  }

  ActiveTitle *-- ProductionState
  ProductionState --> PublicationSchedule
  ProductionState --> PauseReason
```

Related classes · [ActiveTitle](#active-title)

### Arc history

```mermaid
classDiagram
  direction TB
  class ArcHistory {
    +List~CompletedArc~ Completed
    +ReaderBenchmark() float?
    +RecentArcTypes(int count) List~ArcType~
  }

  class CompletedArc {
    +ArcType Type
    +int Length
    +int CompletedWeek
    +float FinalQuality
  }

  Manga *-- ArcHistory
  ArcHistory *-- CompletedArc
```

Related classes · [Manga](#manga)

### Catalog and chapter history

```mermaid
classDiagram
  direction TB
  class MangaCatalog {
    +Dictionary~Guid, Manga~ Titles
    +ActiveFor(Guid publisherId) List~Manga~
    +LatestClosedTitle(Guid mangakaId) Manga?
    +WithReleasesThisYear() List~Manga~
    +OverduePauses(Guid publisherId, int week) List~Manga~
    +LoadHistory(Guid id) ChapterHistory
  }

  class ChapterHistory {
    -List~byte~ scores
    +Append(int score) void
    +ScoreAt(int chapterNumber) int
    +OverallQuality() float?
  }

  MangaCatalog o-- Manga
  MangaCatalog ..> ChapterHistory : loads by ID
```

Related classes · [Manga](#manga)

### Annual totals

```mermaid
classDiagram
  direction TB
  class YearlyMangaStats {
    +long[] ThisYearCopiesByWeek
    +long[] LastYearCopiesByWeek
    +decimal RevenueThisYear
    +int ChaptersThisYear
    +int QualitySumThisYear
    +int SeriesFansGainedThisYear
    +float ArtScoreTotal
    +float CharacterScoreTotal
    +RecordRelease(int week, SalesResult sale, int fans, ScoredChapter score) void
    +CopiesThrough(int week, bool previousYear) long
    +ResetForNewYear() void
  }

  Manga *-- YearlyMangaStats
```

Related classes · [Manga](#manga)

### Release and popularity

```mermaid
classDiagram
  direction TB
  class ReleaseResolver {
    +ResolveRelease(Manga manga, int week) void
  }

  class PopularityCalculator {
    <<static>>
    +StartingPopularity(Mangaka author, float boost)$ float
    +ChapterChange(Manga title, int mangakaTier, PublicationSchedule cycle)$ float
    +ApplySlowdown(float gain, float current)$ float
    +AwardGain(int wins)$ float
    +ClampAndRound(float previous, float change)$ float
  }

  ReleaseResolver ..> Manga : resolves
  Manga ..> PopularityCalculator
  ReleaseResolver ..> MangaLifecycleService
```

Related classes · [Manga](#manga) · [PublicationSchedule](#production-and-pauses) · [MangaLifecycleService](#contracts-and-story-plan)

### Contracts and story plan

```mermaid
classDiagram
  direction TB
  class MangaLifecycleService {
    +AcceptPitch(Pitch pitch, Random rng) void
    +CreateFromPitch(Pitch accepted, Contract coverage) Manga
    +CreateLinkedSeries(Manga oneShot, Contract coverage) Manga
    +OnArcCompleted(Manga manga) void
    +OnCoverageExpiry(Manga manga) void
    +ResolveConclusionChoice(Manga manga, bool continueTitle) void
  }

  class HiddenStoryPlan {
    -int targetChapters
    +Roll(Random rng)$ HiddenStoryPlan
    +IsEndingDue(int arcEndChapter) bool
    +ConclusionLength() int
  }

  Manga *-- HiddenStoryPlan
  MangaLifecycleService ..> Manga : creates and closes
  MangaLifecycleService ..> HiddenStoryPlan : rolls on acceptance
```

Related classes · [Manga](#manga)

### Title generation

```mermaid
classDiagram
  direction TB
  class MangaTitleGenerator {
    +GenerateTitle(Genre genre, Topic topic, Random rng) string
    +ParodyTitle(string realTitle, Random rng) string
  }

  MangaLifecycleService ..> MangaTitleGenerator
```

Related classes · [MangaLifecycleService](#contracts-and-story-plan)

### Data ownership

`Manga` owns changes to a title. Its public fields represent readable values. Only the title’s methods can change its status, assignment, current arc or release history. `ActiveTitle` groups data released when the title closes. `ReleaseResolver` coordinates the release sequence, and `MangaLifecycleService` coordinates contract decisions.

[Series data](../Manga.md#series-data) defines the six genres, 24 topics and topic restrictions. Use those values for `Genre` and `Topic`. [Story Arcs](../Story%20Arcs.md#length-and-selection) supplies `ArcType`, length and fit. [Chapter Quality](../Chapter%20Quality.md#modifiers-and-diminishing-returns) supplies the locked rate, tick points and the [ScoredChapter result](Chapter%20Quality.md#class-diagram) with quality, specialist scores and XP shares.

| Owner | What the implementation reads or keeps |
| --- | --- |
| Manga catalog | One permanent title ID. Keep the title, cover, publisher, mangaka, linked one-shot, topics, genre, status, dates, awards and arc summaries when a title closes. Keep active data only while Ongoing. Use the publisher to select player or [rival scoring](../Publishers.md#rival-series-simulation). |
| [Editors](../Editors.md#pitches) and [Contracts](../Contracts.md#contract-types) | The accepted pitch holds the private plan until coverage starts. Look up the schedule through the current contract. Editor and contract references can change. Check research unlocks before publication. Derive research and decision holds from pending unlocks and choices. Include any time they actually pause production in the alert. |
| [Marketing](../Marketing.md) and [Awards](../Awards.md#series-awards) | Look up campaigns and award records by title ID. Apply launch effects once. Derive wins and the four-week bonus window from the ceremony records, including across January. |
| [Fans](../Fans.md#archiving-a-title) | While active, use the series fan base. [Fans](../Fans.md#publisher-fan-conversion) owns the arc breakdown and derives its total. Manga supplies the genre, topics, prior arc mean and chapter count. Settle conversions and penalties once on closure, keep one lifetime fan count and release the active data. Annual award totals stay separate. |
| [Sales](../Sales.md#top-50-rankings) | Use release copies and revenue from `SalesResult`. Calculate year-over-year growth from the two weekly histories. A missing or zero prior total gives N/A. |

### Implementation rules

| Member | Rule |
| --- | --- |
| `Manga.AssignEditor()` | Change the assignment and the missing-editor pause together. Filling the vacancy leaves other pause reasons intact. |
| `Manga.StartArc() / FinishArc()` | Require an ongoing series and coverage before starting. Keep the locked base and length until the arc finishes. After the closing chapter’s conversions, move the arc to history once. Copy the final chapter’s absolute `LastReleaseWeek` into `CompletedArc.CompletedWeek` for [Best Arc](Awards.md#key-rules-behind-the-members). |
| `Manga.ApplyPopularityChange()` | Accept a calculated chapter or award change. Apply the shared clamp and rounding once. Closed titles cannot gain popularity. |
| `AcceptPitch() / CreateFromPitch()` | Save the target on acceptance. Reuse it on signing, loading or existing salary coverage. A linked series uses its one-shot’s target and starts fresh arc history. |
| `HiddenStoryPlan` | [Draw once](../Manga.md#hidden-story-length-and-ending-notice) from the 1–1,000 table and retain only the private target (10–1,500). Check at the end of Beginning or a regular arc at or after 90% rounded up. Conclusion length is 10% rounded down, minimum one. |
| `PendingDecision` | Persist the [ordered proposals](Story%20Arcs.md#proposal-selection) with their estimates and any randomized length hints. Clear them after selection or closure. Keep the selected type and length through pending negotiations. Clear the decision when resolved. At the qualifying boundary replace proposals with the ending notice. At simultaneous expiry require Continue or Discontinue. Only an unfinished Conclusion already underway gets [automatic coverage](../Contracts.md#conclusion-arc-coverage). |
| `ProductionState` | Keep preset, action order, cursor, unrounded work and active weeks across pauses. Save `NextReleaseWeek` as the original absolute due week until [Sales](../Sales.md#late-chapters) settles the chapter. Pauses change the forecast and release job only. Reset from the actual week or clear on closure. Resume after every cause clears. Derive required weeks from schedule. Follow [postponement payments](../Contracts.md#weekly-installments). |
| `OverduePauses()` | Count uninterrupted weeks from the first pause until all causes clear. Show the [alert](../Manga.md#paused-manga-indicator) for player titles over one week. Derive the count, reasons and available actions from the results. |
| `RecordChapterScore() / RecordFanGains()` | Reject a duplicate chapter or a closed title. Record the actual release week, history and arc score before popularity. Retain the prior arc mean and original due week through settlement. Record actual gains after sales for annual reporting. Read the arc’s fan total from Fans. Include the last chapter in both the arc quality and fan conversion before closing the arc. |
| `ChapterHistory` | [One byte per score](../Manga.md#chapter-history), loaded by title ID even after closure. Position gives chapter number. Count and mean use published scores only. No score before the first release. |
| `ArcProgress / ArcHistory` | Use the locked player base or saved rival baseline. Divide arc score sum by published count after the first chapter. Use the last three completed arcs at 50/30/20%, renormalized for fewer. Use a null benchmark and skip the expectation modifier on the first arc. Keep the benchmark fixed until the arc ends. Append the completed arc only after its final popularity calculation. Keep types for repetition checks. |
| `PopularityCalculator` | Apply the [curve and expectation modifier](../Manga.md#popularity), guard losses by mangaka tier (exempt, 10, 15, 20, 25), then apply frequency and ±5 cap. Growth starts at 60. Then slow gains above 90. [Award gains](../Awards.md#popularity-at-the-ceremony) bypass those limits. Clamp to 0–100 and round only positive gains reaching 99.95. |
| `YearlyMangaStats` | Record each release once. Use one chapter count for quality, Art and Characters. Sum 64-bit weekly copies for matching weeks 1–48. Keep at most two 48-slot arrays per participating title. Include closed titles in rankings, awards and trend tiebreakers. Roll sales history and clear annual totals after the last year-end reader finishes. Retain the closing year for comparisons. |
| `Close()` | Apply the [ending rules](../Manga.md#from-pitch-to-ending) exactly once. Reject repeat closure. Keep the same catalog entry, record the outcome and closing week, retain lifetime fans and discard active production data. A one-shot retains its hidden plan for linked serialization. Closed titles never resume. |

---

## Relation diagram

[Inputs](#inputs) · [Outputs](#outputs) · [Connection details](#connection-details)

### Inputs

```mermaid
%%{init: {"flowchart": {"nodeSpacing": 18, "rankSpacing": 100, "wrappingWidth": 360, "padding": 10, "subGraphTitleMargin": {"top": 6, "bottom": 18}}}}%%
flowchart LR
  subgraph IN["Feeds into Manga"]
    direction TB
    ED["<b>Editors</b><br/>accepted pitch and editor assignment"]
    CON["<b>Contracts</b><br/>signed coverage and schedule<br/>automatic extension during Conclusion"]
    MK["<b>Mangaka</b><br/>personal fans, Legend, Crowd Pleaser"]
    MKT["<b>Marketing</b><br/>launch popularity bonus"]
    RES["<b>Research</b><br/>unlock deadlines, second topic"]
    ARC["<b>Story Arcs</b><br/>proposals, arc type, length and fit"]
    CQ["<b>Chapter Quality</b><br/>tick points, chapter score"]
    EVT["<b>Events</b><br/>illness, breaks, writer's block"]
    AWI["<b>Awards</b><br/>popularity from wins"]
    CAL["<b>Calendar</b><br/>game week and release timing"]
  end

  M(["<b>Manga</b>"])

  ED --> M
  CON --> M
  MK --> M
  MKT --> M
  RES --> M
  ARC --> M
  CQ --> M
  EVT --> M
  AWI --> M
  CAL --> M

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#2563eb,stroke:#1e3a8a,color:#ffffff
  class CAL setup
  class ED,MK people
  class CON,ARC,CQ pub
  class MKT aud
  class RES co
  class EVT,AWI comp
  class M core
  style IN fill:#fafaf8,stroke:#d6d6d0
```

### Outputs

```mermaid
%%{init: {"flowchart": {"nodeSpacing": 18, "rankSpacing": 100, "wrappingWidth": 360, "padding": 10, "subGraphTitleMargin": {"top": 6, "bottom": 18}}}}%%
flowchart LR

  M(["<b>Manga</b>"])

  subgraph OUT["Reads from Manga"]
    direction TB
    SAL["<b>Sales</b><br/>quality, Hype, format and dates"]
    FAN["<b>Fans</b><br/>quality, prior mean, genre and topics"]
    AWO["<b>Awards</b><br/>yearly totals and specialist scores<br/>including archived titles"]
    PRE["<b>Prestige</b><br/>saved chapter scores"]
    MKO["<b>Mangaka</b><br/>production skill and genre XP on release"]
    EMP["<b>Employees</b><br/>editor skill and genre XP on release<br/>support XP each active week"]
    REL["<b>Relationships</b><br/>On cancellation, editor–mangaka −10<br/>Mangaka–publisher −30 (one-shots too)<br/>Extra −20 for pre-Conclusion serials"]
    CONO["<b>Contracts</b><br/>ending notice and final status<br/>longer salary terms continue"]
    ARCO["<b>Story Arcs</b><br/>recent arc types for repetition penalties"]
    PUB["<b>Publishers</b><br/>catalog, profiles, chapter history"]
  end

  M --> SAL
  M --> FAN
  M --> AWO
  M --> TREND["<b>Trends</b><br/>annual series gains, score sum and chapter count"]
  M --> PRE
  M --> MKO
  M --> EMP
  M --> REL
  M --> CONO
  M --> ARCO
  M --> PUB

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#2563eb,stroke:#1e3a8a,color:#ffffff
  class MKO,EMP,REL people
  class ARCO,CONO pub
  class SAL,FAN,TREND aud
  class AWO,PRE,PUB comp
  class M core
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

### Connection details

| Connection | What passes between them |
| --- | --- |
| Editors → Manga | Accepting the pitch rolls the plan once. The assigned editor supports production. A vacancy pauses the title. |
| Contracts → Manga | Signed coverage sets the schedule. Renew the Beginning or a regular arc at expiry or discontinue. If coverage expires at the ending notice, offer Continue or Discontinue. Only an unfinished Conclusion already underway extends automatically at the existing rate. |
| Mangaka → Manga | Personal fans, Legend status and Crowd Pleaser contribute to starting popularity. At burnout, finish the week and resolve any completed release before pausing next week. |
| Marketing → Manga | A launch campaign adds to starting popularity once |
| Research → Manga | Unknown genres or topics must be researched before publication. The secondary-topic unlock allows a second topic |
| Story Arcs ↔ Manga | Story Arcs supplies type, locked length and fit. Manga returns recent arc types for repetition penalties. |
| Chapter Quality → Manga | Per-tick contributions and the final chapter score |
| Events → Manga | Illness, approved breaks and writer's block pause production and delay releases; the title stays Ongoing |
| Awards ↔ Manga | Wins add popularity at the ceremony; Manga supplies genre, yearly sales, fans, quality and specialist scores |
| Manga → Sales | Score and Hype drive purchases. Use the release format for price, the signed schedule for outside demand and the due week for delay. Yearly stats feed the Top 50. |
| Manga → Fans | Compare quality against the prior arc mean. Keep the buyer group and allocate gains by topic. The final status sets losses on archive. |
| Manga → Trends | [Annual tiebreakers](../Trends.md#annual-selection-and-tiebreakers) use each participating title’s genre, new series fans, quality sum and chapter count. |
| Manga → Prestige | Each saved chapter score counts once (+ above 70, − below 40) |
| Manga → Mangaka | Publication grants production skill XP and genre XP. |
| Manga → Employees | Publication grants editor XP in Ideation, Encouragement, Scheduling and the title’s genre. Each active week grants 5 base XP each in Mentoring and Morale per supported mangaka. Fully paused weeks grant none. |
| Manga → Relationships | Send one missed slot per due deadline without publication. Apply chapter, arc and title gains separately. Cancellation costs 10 editor–mangaka relation points and 30 mangaka–publisher points. Only a serialized title canceled before its Conclusion incurs another 20 on the publisher side. One-shots stay at 30. Discontinuation incurs neither penalty. |
| Manga → Contracts | Send the ending notice and final status. Completion releases unused per-chapter coverage. A longer salary contract continues between titles. An eligible one-shot can lead to a separate linked series with the original plan. |
| Manga → Publishers | Catalog, Top 50 profiles and chapter history for every publisher |
