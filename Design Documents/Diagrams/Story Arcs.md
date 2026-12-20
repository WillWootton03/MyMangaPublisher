# Story Arcs — System Diagrams

**Source document:** [Story Arcs](../Story%20Arcs.md)

## What this system does

A serialized manga is told as a chain of story arcs. The Story Arcs system decides which arcs a title can run next, how long each one should be, and how well each one fits the title. That fit becomes a percentage the Chapter Quality system multiplies into every chapter of the arc.

There are four groups of arcs:

- **Beginning:** every series opens with one (5–10 chapters on a weekly schedule).
- **Base arcs:** six arcs open to every genre from the start (Confession, Training, Rescue, Mystery / Case, Tournament, War).
- **Genre arcs:** two per genre, unlocked by research in order, and exclusive to that genre.
- **Conclusion:** only offered by the Manga system's ending notice; its length is 10% of the hidden story target.

Fit comes from three pair ratings, each Good (+1), neutral (0) or Poor (−1):

1. Arc with topic
2. Genre with topic
3. Genre with arc

The total maps to a fit from 60% to 100%. For regular arcs, multiply fit by the following factors in order. Keep full precision.

- **A length far from the arc's ideal:** multiply by 1 − 0.01 × chapters outside the band.
- **Repeating a recent arc:** −30% back to back for base arcs (−50% for genre arcs), and −15% (−25%) with one different arc in between.

When a continuing series needs a regular arc, the editor brings **three distinct proposals** weighted by mean editor and mangaka genre expertise. The player picks one using the editor's fit estimates and locks its length. One-shots, the Beginning and the Conclusion use the simpler genre-and-topic fit and skip both penalties.

---

## Simulation and performance

```mermaid
flowchart TB
  A["Manga settles the final chapter and rewards"] --> B{"Completed Beginning or regular arc?"}
  B -->|No| C["No next-arc draw"]
  B -->|Yes| D{"Ending notice due?"}
  D -->|Yes| E["Only Conclusion · Contracts checks coverage"]
  D -->|No| F["Continuing series · offer or restore three choices"]
  F --> G["Select type and length · check coverage"]
  G --> H{"Covered to start?"}
  E --> H
  H -->|Yes| I["Resolve fit and production base once"]
  I --> J["Manga.StartArc"]
  H -->|No| K["Await decision or discontinue at expiry"]
```

[Calendar](../Calendar%20and%20Simulation.md#work-by-system) dispatches due releases. Manga checks the notice after the closing chapter and rewards. Skip ordinary chapters, closed titles and one-shots. [Performance](../Performance.md#story-arc-decisions) measures only affected decisions, candidate fits, draws, restorations and starts. Reuse a locked base through pausing, a mid-arc renewal or reloading.

## Class diagram

[Definitions](#arc-definitions) · [Lengths](#length-calculations) · [Fit](#compatibility-calculations) · [Proposals](#proposal-selection) · [Connections](#relation-diagram)

### Arc definitions

```mermaid
classDiagram
  direction TB
  class ArcCatalog {
    +Dictionary~ArcType, ArcDefinition~ Definitions
    +Get(ArcType type) ArcDefinition
    +RegularArcsFor(Genre genre, PublisherResearch research) List~ArcType~
    +LoadFromData(string json)$ ArcCatalog
  }
  class ArcDefinition {
    +ArcType Type
    +string DisplayName
    +string Description
    +ArcGroup Group
    +Genre? ExclusiveGenre
    +IsRegular() bool
  }
  ArcCatalog o-- ArcDefinition
  ArcDefinition --> ArcType
  ArcDefinition --> ArcGroup
  class ArcType {
    <<enumeration>>
    Beginning
    Conclusion
    Confession
    Training
    Rescue
    MysteryCase
    Tournament
    War
    LessonStory
    TreasureHunt
    PowerAwakening
    RivalShowdown
    SchoolFestival
    LoveTriangle
    CareerClimb
    Conspiracy
    FreshStart
    WorkAndFamily
    FallFromGrace
    Revenge
  }

  class ArcGroup {
    <<enumeration>>
    Beginning
    Base
    Genre
    Conclusion
  }

```

Only Base and Genre are regular groups. Derive penalty eligibility from that distinction. Include all six base arcs and the matching genre’s researched arcs. Read [Research](Research.md#publisher-knowledge) through `PublisherResearch.IsCompleted()` and `LevelOf()`. The research tree enforces the genre prerequisite and unlock order. No separate unlock or Analysis records live here.

### Length calculations

```mermaid
classDiagram
  direction TB
  class ArcLengthRange {
    +int Min
    +int Max
    +ForSchedule(ArcType arc, PublicationSchedule cycle)$ ArcLengthRange
    +Contains(int chapters) bool
    +Ideal() int
    +NoPenaltyBand() ChapterRange
    +LengthMultiplier(int chapters) float
    +Hint(int analysisLevel) LengthHint
  }
  class LengthHint {
    +int ShownMin
    +int ShownMax
  }
  ArcLengthRange ..> GameSettings : weekly endpoints
  ArcLengthRange ..> LengthHint : guidance
  RivalSeriesSimulator ..> ArcLengthRange : draws once
```

| Member | Rule |
| --- | --- |
| `ForSchedule()` | Use [Settings](../Settings.md#story-arcs) for Beginning and regular endpoints. Multiply by 1, 0.75 or 0.50, rounding halves up. Validate the chosen length. One-shots have one chapter. Use Manga’s announced Conclusion count on every schedule. |
| `Ideal() / NoPenaltyBand()` | Round the midpoint. Extend each side by the rounded 20% of the scaled spread. Calculate once for the decision. |
| `LengthMultiplier()` | Regular arcs only. A weekly Tournament at 69 is six beyond 63, giving ×0.94. Every legal Beginning length, one-shot and Conclusion uses ×1. |
| `Hint()` | Read [Analysis](../Research.md#story-arc-research) for this arc. No hint before I, approximate at I, narrower at II and exact band at III. Use the level to determine precision. No Analysis on Beginning or Conclusion. |
| Rival length | [Publishers](Publishers.md#class-diagram) owns `RivalSeriesSimulator.GenerateArcLength()`. Supply the range and band. Use editor genre expertise and preserve the result on reassignment or reload. |

### Compatibility calculations

```mermaid
classDiagram
  direction TB
  class FitCalculator {
    +CombineTopics(FitRating first, FitRating second)$ FitRating
    +TotalToFit(int total)$ int
    +BaseFit(Manga title, ArcType type) int
    +RepetitionMultiplier(ArcType type, ArcHistory history) float
    +FinalFit(Manga title, ArcType type, int length) float
  }
  class FitTables {
    +GenreTopic(Genre genre, Topic topic) FitRating
    +GenreArc(Genre genre, ArcType arc) FitRating
    +ArcTopic(ArcType arc, Topic topic) FitRating
  }
  class FitRating {
    <<enumeration>>
    Poor = -1
    Neutral = 0
    Good = 1
  }
  FitCalculator ..> FitTables : reads
  FitCalculator ..> ArcLengthRange : length factor
  FitTables ..> SettingTable : effective cells
  FitTables --> FitRating
```

| Member | Rule |
| --- | --- |
| `FitTables` | Read the [effective compatibility tables](Settings.md#setting-definitions). Settings owns edits and resets. Check [topic restrictions](../Manga.md#series-data) before scoring. N/A excludes a pairing. A dash is neutral. |
| `CombineTopics()` | One topic uses its own rating. For two, combine each topic-based pairing separately. +2 gives Good, −2 gives Poor, otherwise neutral. |
| `BaseFit()` | Score arc–topic, genre–topic and genre–arc. An exclusive arc always earns +1 for its genre and uses its own topic row. Beginning, Conclusion and one-shots use genre–topic alone, giving 86%, 80% or 73%. |
| `TotalToFit()` | Read the [fit scale](../Settings.md#combined-score-to-fit). Totals from +3 through −3 yield 100, 93, 86, 80, 73, 66 and 60 percent. |
| `RepetitionMultiplier()` | Read the previous run from [ArcHistory](Manga.md#arc-history). For each immediately consecutive match use ×0.70 for base or ×0.50 for genre. One intervening arc uses ×0.85 or ×0.75 once. Two or more use ×1. |
| `FinalFit()` | Convert the base percent to a fraction once. Apply [length then repetition](../Story%20Arcs.md#applying-penalties). Example 0.80 × 0.94 × 0.70 = 0.5264. Never penalize the production base again. |

### Proposal selection

```mermaid
classDiagram
  direction TB
  class ArcProposalGenerator {
    +GenerateProposals(Manga title, Random rng) List~ArcProposal~
    -Weight(int baseFit, float jointExpertise) float
    -DrawWithoutReplacement(int count, Random rng) List~ArcType~
  }
  class ArcProposal {
    +ArcType Type
    +RangeEstimate Estimate
    +LengthHint? RolledHint
  }
  ArcProposalGenerator ..> ArcCatalog : eligible types
  ArcProposalGenerator ..> FitCalculator : base fit
  ArcProposalGenerator ..> ScoutingForecast : estimate
  ArcProposalGenerator ..> Editor : matching expertise
  ArcProposalGenerator ..> Mangaka : matching expertise
  ArcProposalGenerator ..> ArcProposal : creates
  PendingArcDecision o-- ArcProposal : preserves
```

1. Read both matching expertise levels and take their unrounded mean once. Score eligible arcs before penalties, look up [19A weights](../Settings.md#arc-proposal-weights) and interpolate between columns. Draw three distinct types, normalizing the remaining weights each time. Previously played types remain eligible.
2. Use `Editor.EffectiveScouting(genre)` and [ScoutingForecast.Estimate()](Editors.md#scouting-forecasts) once per offered type. Only the estimate is visible. Scouting 90+ returns the exact unmodified fit. Save the ordered choices under [Manga’s pending decision](Manga.md#active-title). Store a length hint only if its generation uses randomness. Reuse the set on reload or reopening.
3. The player or [delegated team](../Teams.md#delegation) picks a proposal and a legal length. Do not shorten it for remaining coverage or the hidden target. Preserve the selection if negotiations are pending. A new per-arc contract covers one locked arc.
4. [Manga](../Manga.md#hidden-story-length-and-ending-notice) alone issues an ending notice at the first completed eligible boundary. Use `ceil(0.90 × target)` as the threshold and `max(1, floor(0.10 × target))` for the Conclusion. Keep the target hidden. [Contracts](../Contracts.md#conclusion-arc-coverage) checks active coverage. At simultaneous expiry wait for Continue or Discontinue. Only a Conclusion already underway gets automatic extension.
5. With coverage, send final fit to [Chapter Quality](Chapter%20Quality.md#class-diagram) for `LockedArcBase()` or to the rival simulator for `ArcBaseline()`. [Manga.StartArc()](Manga.md#active-title) commits the type, length and resulting base. The title owns progress and completion. A one-shot uses Beginning fit without creating a completed arc or arc reward. Linked serialization starts a fresh Beginning and history.

### Types owned by other systems

| Type | Owner | Purpose |
| --- | --- | --- |
| `Manga`, `Genre`, `Topic`, `PublicationSchedule`, `ArcHistory`, `PendingArcDecision` | Manga | Inputs, repetition history and pending selection |
| `PublisherResearch` | Research | Unlock and Analysis queries |
| `RangeEstimate` | Editors | Saved lower and upper estimates |
| `GameSettings`, `SettingTable` | Settings | Effective lengths, weights and compatibility cells |

### Key rules behind the members

`ArcType` is defined here and shared with Manga and Contracts. Proposals belong to one title through the pending decision. They carry no duplicate title ID, raw fit, full range or research level. The title retains the committed base rather than recalculating it each week.

---

## Relation diagram

How Story Arcs connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Story Arcs"]
    direction TB
    MAN["<b>Manga</b><br/>genre, topics, schedule, recent arcs,<br/>arc end and ending notice"]
    RES["<b>Research</b><br/>genre arc unlocks, Analysis I–III"]
    ED["<b>Editors</b><br/>fit estimates from scouting"]
    MK["<b>Mangaka</b><br/>genre expertise at selection"]
    TEAM["<b>Teams</b><br/>delegated choice when enabled"]
    PUBI["<b>Publishers</b><br/>chosen rival length"]
    CON["<b>Contracts</b><br/>coverage for the locked length"]
    SET["<b>Settings</b><br/>editable fit tables and lengths"]
  end

  A(["<b>Story Arcs</b>"])

  subgraph OUT["Reads from Story Arcs"]
    direction TB
    CQ["<b>Chapter Quality</b><br/>arc fit for the locked arc base"]
    MANO["<b>Manga</b><br/>arc type and locked length"]
    MKO["<b>Mangaka</b><br/>inspiration from good fit"]
    PUB["<b>Publishers</b><br/>rival arc lengths and fit"]
    CONO["<b>Contracts</b><br/>renewal for arcs longer than coverage"]
  end

  MAN --> A
  RES --> A
  ED --> A
  MK --> A
  TEAM --> A
  PUBI --> A
  CON --> A
  SET --> A
  A --> CQ
  A --> MANO
  A --> MKO
  A --> PUB
  A --> CONO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#2563eb,stroke:#1e3a8a,color:#ffffff
  class SET setup
  class ED,MK,MKO,TEAM people
  class MAN,CON,CQ,MANO,CONO pub
  class RES co
  class PUB,PUBI comp
  class A core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Manga → Story Arcs | The title's genre, topics and schedule set fit and lengths. Its recent arcs drive repetition penalties. An arc ending with no ending notice asks for proposals |
| Research → Story Arcs | Genre arcs unlock in order; Analysis I–III reveal each arc's best length |
| Editors → Story Arcs | Effective Scouting sets how precise the shown fit range is; 90 or higher shows exact fit |
| Mangaka → Story Arcs | Mean matching expertise of the editor and mangaka weights the three draws. The fit calculation itself stays unchanged. |
| Teams → Story Arcs | Delegate arc selection only when enabled. The tutorial and demo remain manual. |
| Contracts → Story Arcs | Partial coverage never shortens an arc |
| Settings → Story Arcs | Effective fit tables, schedule rules, penalty rates and joint expertise weights. Preserve excluded combinations |
| Story Arcs → Chapter Quality | The final fit is multiplied into the arc's locked base points |
| Story Arcs → Manga | Provide proposals, type and length. Manga commits the covered arc with its calculated base |
| Story Arcs → Mangaka | Good-fit arcs can raise Inspiration. Repetition affects fit |
| Story Arcs ↔ Publishers | Provide the schedule range. Publishers returns the chosen rival length for final fit, then locks the rival baseline. |
| Story Arcs → Contracts | Supply the chosen length. Beginning and regular arcs need renewal at mid-arc expiry. Use Conclusion coverage rules only for the announced ending. |
