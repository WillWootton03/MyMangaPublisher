# Chapter Quality — System Diagrams

**Source document:** [Chapter Quality](../Chapter%20Quality.md)

## What this system does

Lock one fitted tick rate per arc. On [clock ticks](../Calendar%20and%20Simulation.md#period-processors) 1 through the title’s weekly limit, check eligible series events first. Spend at most one scheduled action per title. A recovery action changes one value. A production action earns points with pre-action moods and stress, then spends 1 of each mood and applies work stress. At publication use [curve B](../Chapter%20Quality.md#modifiers-and-diminishing-returns) once before [specialist scores and XP](#publication-results).

The release schedule sets the target. Editor level determines available ticks, and matching expertise changes each production tick by up to ±20%. The weekly [preset](../Mangaka.md#pace-stress-and-moods) determines how many ticks go to each activity. Break holds the chapter. Never add another weekly production amount.
---

## Simulation and performance

```mermaid
flowchart TB
  A["Arc start · lock fitted tick rate"] --> B["Ticks 1 through editor limit · check eligible events"]
  B --> C{"Allocated action?"}
  C -->|Production| P["Earn points then apply mood costs and stress"]
  C -->|Recovery| X["Recover one value"]
  C -->|None| N["No contribution"]
  P --> D["At release · normalize and score once"]
  D -.-> T["Debug only · tick inputs and unrounded share"]
  W["Rivals · credit weekly production share"] --> Q["At release · curve B on banked points"]
  Q --> R["Apply ±5% to unrounded quality<br/>Round and save once"]
  R --> F["Read pre-XP skills and calculate specialist scores"]
  D --> F
  F --> G["Manga records the release and annual totals"]
  G --> H["Apply publication XP once"]
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** Iterate running player titles only. Skip the entire title after its last usable tick. Preserve suspended progress. For rivals, [Publishers](Publishers.md#rival-production) uses opening conditions and exact weekly shares with the locked arc rate. Read the saved score at release. The calendar owns dispatch and event limits.

**[Performance check](../Performance.md#failure-rules).** Count active titles, event attempts, actions, scores and XP splits. Test four active weeks with a midweek pause and reload. Expect one publication and one XP award. Verify no repeated swing or recovery and no loss of earned points. Compare tracing on and off.

## Class diagram

### Production and scoring

```mermaid
classDiagram
  direction TB
  class ChapterQualityCalculator {
    +EffectiveSkill(MangakaSkills skills, Genre genre) float
    +MinimumSkillPenalty(MangakaSkills skills, Genre genre) float
    +PointsPerStep(float effectiveSkill)$ float
    +LockedArcBase(MangakaSkills skills, Genre genre, float arcFit) float
    +TickPoints(float lockedRate, ChapterModifiers mods)$ float
    +ApplyDiminishingReturns(float targetShare)$ float
    +FinalScore(float accumulatedPoints, PublicationSchedule schedule, float qualityFactor) int
    +BuildReleaseResult(Manga manga, Mangaka mangaka, int finalScore) ScoredChapter
  }
  ChapterQualityCalculator ..> GenreSkillWeights
  ChapterQualityCalculator ..> ReleaseSchedule
  ChapterQualityCalculator ..> ChapterModifiers
  ChapterQualityCalculator ..> QualitySettings
```

`ProductionState` retains the unrounded total, active weeks and plan cursor. Use `AddTick()` to credit the computed contribution. `FinalScore()` uses the target from `QualitySettings`. Pass 1 for the player. Pass one seeded rival multiplier at publication. Multiply only after `ApplyDiminishingReturns()`. Only the optional [debug trace](../Performance.md#debug-view) stores intermediate calculations.

### Tick modifiers

```mermaid
classDiagram
  direction TB
  class ChapterModifierBuilder {
    +Build(Manga manga, Mangaka artist, Editor editor, float swing) ChapterModifiers
    +MoodFactor(float mood)$ float
    +EditorGenreModifier(float expertise)$ float
  }
  class ChapterModifiers {
    +float InspirationFactor
    +float MotivationFactor
    +float StressPenalty
    +float EditorGenre
    +float MangakaGenre
    +float Overload
    +float Traits
    +float Research
    +float Events
    +float RandomSwing
    +SignedSum() float
  }
  ChapterModifierBuilder ..> Editor : matching expertise
  ChapterModifierBuilder ..> OverloadCalculator : reads penalty
  ChapterModifierBuilder ..> ChapterModifiers : builds
  ChapterModifierBuilder ..> QualitySettings
```

### Publication results

```mermaid
classDiagram
  direction LR
  class ScoredChapter {
    +Guid MangaId
    +int ChapterNumber
    +int Score
    +float ArtScore
    +float CharactersScore
    +Dictionary~ProductionSkill, float~ SkillXpShares
  }
  class SpecialistScores {
    +ArtScore(int artSkill, int chapterQuality)$ float
    +CharactersScore(int charactersSkill, int chapterQuality)$ float
  }
  ChapterQualityCalculator ..> SpecialistScores
  ChapterQualityCalculator ..> SkillXpDistributor
  ChapterQualityCalculator ..> ScoredChapter : returns
```

For player titles, pass `FinalScore()` to `BuildReleaseResult()`. For rivals, pass the chapter score saved during `RivalSeriesSimulator.CloseWeek()`. The [rival weekly formula](../Publishers.md#rival-series-simulation) accumulates points. Apply the [quality factor](../Chapter%20Quality.md#rival-chapter-quality) only when scoring. The shared method captures Art and Characters before XP and prepares the XP split. Manga records the final score and adds specialist scores to `YearlyMangaStats`. Awards reads those totals after December closes.

### Genre weights and XP

```mermaid
classDiagram
  direction TB
  class GenreSkillWeights {
    -Dictionary~Genre, Dictionary~ProductionSkill, SkillRole~~ roles
    +Role(Genre genre, ProductionSkill skill) SkillRole
    +Weight(Genre genre, ProductionSkill skill) float
    +MainSkills(Genre genre) List~ProductionSkill~
    +SecondarySkills(Genre genre) List~ProductionSkill~
    +MinorSkills(Genre genre) List~ProductionSkill~
    +LoadFromData(string json)$ GenreSkillWeights
  }
  class SkillRole {
    <<enumeration>>
    Main
    Secondary
    Minor
  }
  class SkillXpDistributor {
    +XpPoolForRelease(PublicationSchedule schedule, bool isOneShot)$ float
    +BaseShare(Genre genre, ProductionSkill skill) float
    +SplitPool(float pool, Genre genre) Dictionary~ProductionSkill, float~
  }
  SkillXpDistributor ..> ReleaseSchedule
  SkillXpDistributor ..> QualitySettings
  SkillXpDistributor ..> GenreSkillWeights
  GenreSkillWeights --> SkillRole
  GenreSkillWeights ..> QualitySettings
```

### Settings and score descriptions

```mermaid
classDiagram
  direction TB
  class QualitySettings {
    +float MainSkillWeight
    +float SecondarySkillWeight
    +float MinorSkillWeight
    +int MainSkillMinimum
    +int SecondarySkillMinimum
    +float ShortfallPenalty
    +float MoodFloor
    +float StressPenaltyPerPoint
    +float EditorNeutral
    +float EditorModifierLimit
    +float RandomSwingRange
    +float RivalQualitySwingRange
    +float[] TargetShares
    +float[] QualityKnots
    +float XpPerProductionWeek
    +float OneShotXp
    +float GenreWeightedXpShare
    +float EvenXpShare
    +MaxPointsFor(PublicationSchedule schedule) int
    +ResetToDefaults() void
  }

  class ScoreGuide {
    <<static>>
    +Describe(int score)$ string
  }

  ScoreGuide ..> ScoredChapter : describes final score
```

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `Manga` | Manga | Genre, schedule, locked tick rate and accumulated points |
| `Genre`, `PublicationSchedule` | Manga | Skill weights, cycle size |
| `Mangaka`, `MangakaSkills`, `ProductionSkill` | Mangaka | Skills, moods, stress, genre level, traits, pace |
| `Editor`, `OverloadCalculator` | [Editors](Editors.md#class-diagram) | Matching genre expertise for the title’s genre and the separate overload penalty |
| `ReleaseSchedule` | [Calendar and Simulation](Calendar%20and%20Simulation.md#calendar-and-release-calculations) | Derive production weeks and work steps from the current schedule |
| `RivalSeriesSimulator` | [Publishers](Publishers.md#class-diagram) | Supplies a rival’s final chapter score once per release |
| `ProductionState`, `YearlyMangaStats` | [Manga](Manga.md#class-diagram) | Unfinished progress and annual award totals |
| `PublisherResearch` | Research | Assistants bonus to mangaka points |

All IDs are `Guid` (`System.Guid`).

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `GenreSkillWeights.Weight()` | Main 40%, secondary 7.5%, minor 2.5% (Seinen: Story and Dialogue main; Art and Characters secondary; Paneling and Worldbuilding minor) |
| `EffectiveSkill()` | Sum of each skill × its genre weight, kept unrounded |
| `MinimumSkillPenalty()` | −10% of base points for each main skill below 15 and each secondary skill below 10, combined into one penalty |
| `PointsPerStep()` | Effective skill 0–10: `0.5 + 0.05 × S`; 10–100: `S ÷ 10` |
| `ReleaseSchedule` and `QualitySettings.MaxPointsFor()` | 1 week → 150, 2 weeks → 270, 4 weeks including one-shots → 480. |
| `LockedArcBase()` | Rate × (1 − shortfall penalty) × final fit. Exclude tick count and live modifiers. |
| `MoodFactor()` | 0.25 + 0.0075 × current value, independently for Inspiration and Motivation. |
| `EditorGenreModifier()` | 0.004 × (matching expertise − 50), limited to ±20%. |
| `SignedSum()` | For player work, combine both genre terms, −0.002 × stress, overload, event, trait, research and one ±10% production swing. Exclude the two mood factors. |
| `TickPoints()` | max(0, locked rate × both mood factors × (1 + signed sum)). Never subtract old points. |
| `ApplyDiminishingReturns()` | Interpolate target shares 0, 20, 40, 60, 75, 100% to quality 0, 60, 80, 90, 95, 100%. |
| `FinalScore()` | Apply curve B, multiply the unrounded quality by the supplied factor, clamp to 0–100 and round once, halves up. Cap at 99 below target. A negative roll can lower a full-target score. |
| `SpecialistScores` | Art: `0.70 × Art skill + 0.30 × chapter quality`; Characters the same with the Characters skill. Skills read before this chapter's XP |
| `XpPoolForRelease()` | One-shot uses `OneShotXp` (600) once. Otherwise multiply `ReleaseSchedule.WeeksPerChapter()` by `XpPerProductionWeek` (100) for 100, 200 or 400. Delays add no XP. |
| `BaseShare()` | `0.70 × genre weight + 0.05`; the six shares total 100% |
| `ScoreGuide.Describe()` | 50 average, 60 better than average, 70 good, 80 very good, 90 exceptional, 100 masterpiece |

---

## Relation diagram

How Chapter Quality connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Inputs"]
    direction TB
    MK["<b>Mangaka</b><br/>skills, moods, stress,<br/>genre level, traits, pace"]
    ED["<b>Editors</b><br/>level, genre expertise and overload"]
    PUB["<b>Publishers</b><br/>saved rival chapter score"]
    ARC["<b>Story Arcs</b><br/>arc fit"]
    MAN["<b>Manga</b><br/>genre, schedule, pauses, tick progress"]
    RES["<b>Research</b><br/>Assistants bonus"]
    EVT["<b>Events</b><br/>editor eureka and slump"]
    CAL["<b>Calendar</b><br/>12 ticks per week"]
    SET["<b>Settings</b><br/>random swing, curve B, weights"]
  end

  Q(["<b>Chapter Quality</b>"])

  subgraph OUT["Results"]
    direction TB
    MANO["<b>Manga</b><br/>chapter score and<br/>annual totals"]
    MKO["<b>Mangaka</b><br/>skill XP shares"]
    AW["<b>Awards</b><br/>Art and Characters scores"]
    SAL["<b>Sales</b><br/>quality for publisher-only and outside demand"]
    FAN["<b>Fans</b><br/>chapter score for publisher conversion"]
  end

  MK --> Q
  ED --> Q
  PUB --> Q
  ARC --> Q
  MAN --> Q
  RES --> Q
  EVT --> Q
  CAL --> Q
  SET --> Q
  Q --> MANO
  Q --> MKO
  MANO --> AW
  Q --> SAL
  Q --> FAN

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#2563eb,stroke:#1e3a8a,color:#ffffff
  class CAL,SET setup
  class MK,ED,MKO people
  class ARC,MAN,MANO,PUB pub
  class SAL,FAN aud
  class RES co
  class EVT,AW comp
  class Q core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Mangaka → Chapter Quality | Skills set the effective skill; moods, stress, genre level and traits change production ticks under the chosen preset |
| Editors → Chapter Quality | The editor’s matching expertise gives up to ±20%. Overload reduces production on all assigned titles. |
| Publishers → Chapter Quality | Use one saved rival score after the ±5% final-quality roll. Skip player production ticks and their swing. |
| Story Arcs → Chapter Quality | The arc's final fit multiplies the locked rate |
| Manga → Chapter Quality | Genre and schedule; a paused week adds no points; the running total is saved on the title |
| Research → Chapter Quality | Assistants add +3% mangaka points per level |
| Events → Chapter Quality | Editor eureka adds +10% and editor slump −10% for four weeks |
| Calendar → Chapter Quality | 12 ticks per week, 8–12 usable |
| Settings → Chapter Quality | Separate player work and AI final-quality swing ranges, curve B and weights |
| Chapter Quality → Manga | The whole score out of 100 for the release |
| Chapter Quality → Mangaka | The release's XP pool split across the six skills |
| Chapter Quality → Manga → Awards | Manga accumulates Art and Characters scores using one shared chapter count. Awards reads the totals, including closed titles. |
| Chapter Quality → Sales / Fans | Score drives publisher-only and outside purchases, series conversion and losses, and chapter publisher conversion. Use the prior mean only for the arc loss check. |
