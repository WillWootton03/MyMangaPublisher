# Chapter Quality — System Diagrams

**Source document:** [Chapter Quality](../Chapter%20Quality.md)

## What this system does

Chapter Quality turns a mangaka's skills into a score from 0 to 100 for each chapter you publish. It works in four steps:

1. **Lock the arc's base.**
   - Weight the mangaka's six skills by the genre: two main skills count 40% each, two secondary skills 7.5%, two minor skills 2.5%.
   - Turn that effective skill into points per work step.
   - Take 10% off for each main skill below 15 or secondary skill below 10.
   - Multiply by the chapter's work steps and the arc fit from Story Arcs.
   - That base stays fixed for the whole arc.
2. **Add points each production week.** Each week adds its share of the base, changed by:
   - pace
   - stress and the three moods
   - the editor
   - genre level, traits and research
   - editor overload
   - a random swing

   An active week contributes at least zero points and counts toward the schedule. A paused week changes neither progress nor the count.
3. **Score at release.**
   - Cap the total at 130% of the locked base.
   - Apply diminishing returns above 80% and 90% of the schedule's maximum.
   - Turn the result into a whole score out of 100.
4. **Hand out results.**
   - The score goes to the Manga system.
   - Manga adds Art and Characters scores to its annual totals for Awards.
   - A skill XP pool is split across the mangaka's six skills.

Scores are expected to be low early on: 50 is average and 70 is good.

[Publishers](../Publishers.md#rival-series-simulation) supplies the final score for a rival release. Both paths use the same pre-XP specialist scores and publication processing.

---

## Simulation and performance

```mermaid
flowchart TB
  A["Player arc starts"] --> B["Lock the chapter base once"]
  B --> C["Active week · add at least zero points"]
  C --> D["Release · cap, apply diminishing returns and score"]
  D -.-> T["Optional debug trace · raw, capped and credited points"]
  R["Rival release · Publishers supplies one saved score"] --> F["Read pre-XP skills and calculate specialist scores"]
  D --> F
  F --> G["Manga records the release and annual totals"]
  G --> H["Apply publication XP once"]
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** Calculate the player base once per arc. Apply weekly modifiers only to active work. Score once at release before XP. Rival releases use the saved rival baseline. Paused weeks preserve progress.

**[Performance check](../Performance.md#failure-rules).** Count bases, active weeks and scores. Pause a monthly chapter for a week. Expect four active weeks, one final score and one XP split. With 60 points saved, a week worth −6 before the floor leaves 60 and advances one week. A pause leaves both values unchanged. Verify identical scores with tracing on and off.

## Class diagram

### Production and scoring

```mermaid
classDiagram
  direction TB
  class ChapterQualityCalculator {
    +EffectiveSkill(MangakaSkills skills, Genre genre) float
    +MinimumSkillPenalty(MangakaSkills skills, Genre genre) float
    +PointsPerStep(float effectiveSkill)$ float
    +LockedArcBase(MangakaSkills skills, Genre genre, PublicationSchedule schedule, float arcFit) float
    +WeeklyPoints(float base, PublicationSchedule schedule, float pace, ChapterModifiers mods)$ float
    +ApplyCap(float rawPoints, float lockedBase, CapRule rule)$ float
    +ApplyDiminishingReturns(float points, int maxPoints)$ float
    +FinalScore(float accumulatedPoints, float lockedBase, PublicationSchedule schedule) int
    +BuildReleaseResult(Manga manga, Mangaka mangaka, int finalScore) ScoredChapter
  }
  ChapterQualityCalculator ..> GenreSkillWeights
  ChapterQualityCalculator ..> ReleaseSchedule
  ChapterQualityCalculator ..> ChapterModifiers
  ChapterQualityCalculator ..> QualitySettings
```

Use `ReleaseSchedule` for production weeks and steps. `QualitySettings` supplies the point target. Add `WeeklyPoints()` to `ProductionState.AccumulatedPoints` through `AdvanceWeek()`. Save this unrounded value with `WeeksCompleted` and the locked base until the release resolves.

At release, `FinalScore()` uses the running total as raw points. The capped and credited values exist during this calculation. Only the optional [debug trace](../Performance.md#debug-view) retains all three for inspection. No trace fields belong on `ScoredChapter` or in the player’s chapter history.

### Weekly modifiers

```mermaid
classDiagram
  direction TB
  class ChapterModifierBuilder {
    +Build(Manga manga, Mangaka mangaka, Editor editor, PublisherResearch research, Random rng) ChapterModifiers
    +StressModifier(float stress)$ float
    +MoodModifier(float mood)$ float
    +EditorSkillModifier(float effectiveEditorSkill)$ float
    +RandomSwing(float range, Random rng)$ float
  }
  class ChapterModifiers {
    +float Stress
    +float Inspiration
    +float Motivation
    +float Creativity
    +float EditorSkill
    +float EditorOverload
    +float GenreExpertise
    +float Traits
    +float Research
    +float Events
    +float RandomSwing
    +Sum() float
  }
  ChapterModifierBuilder ..> Editor : reads effective skill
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

For player titles, pass `FinalScore()` to `BuildReleaseResult()`. For rivals, pass the saved score from `RivalSeriesSimulator.ChapterScore()` directly. The shared method captures Art and Characters before XP and prepares the XP split. Manga records the final score and adds specialist scores to `YearlyMangaStats`. Awards reads those totals after December closes.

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
    +float ProductionCap
    +CapRule ActiveCapRule
    +float StressPenaltyPerPoint
    +float MoodPercentPerFivePoints
    +float EditorModifierLimit
    +float RandomSwingRange
    +float DiminishingBandOne
    +float DiminishingBandTwo
    +float XpPerProductionWeek
    +float OneShotXp
    +float GenreWeightedXpShare
    +float EvenXpShare
    +MaxPointsFor(PublicationSchedule schedule) int
    +ResetToDefaults() void
  }
  class CapRule {
    <<enumeration>>
    AllBeforeCap
    TraitsAndResearchAfterCap
    ResearchAfterCap
  }
  class ScoreGuide {
    <<static>>
    +Describe(int score)$ string
  }
  QualitySettings --> CapRule
  ScoreGuide ..> ScoredChapter : describes final score
```

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `Manga` | Manga | Genre, schedule, locked arc base, accumulated weekly points |
| `Genre`, `PublicationSchedule` | Manga | Skill weights, cycle size |
| `Mangaka`, `MangakaSkills`, `ProductionSkill` | Mangaka | Skills, moods, stress, genre level, traits, pace |
| `Editor`, `OverloadCalculator` | [Editors](Editors.md#class-diagram) | Effective skill for the title’s genre and the separate overload penalty |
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
| `ReleaseSchedule` and `QualitySettings.MaxPointsFor()` | Weekly 1 week, 10 steps, 110 max; every two weeks 2 weeks, 20 steps, 210 max; monthly 4 weeks, 40 steps, 350 max. One-shots use the monthly cycle |
| `LockedArcBase()` | Points per step × (1 − shortfall penalty) × work steps × arc fit; locked for the whole arc |
| `WeeklyPoints()` | `max(0, (locked base ÷ scheduled weeks) × pace × (1 + sum of modifiers))`. Skip paused weeks. Never recompute past weeks. |
| `StressModifier()` | −0.2 percentage points per stress point (−20% at 100) |
| `MoodModifier()` | ±1 percentage point per 5 points away from 50, for each of the three moods |
| `Editor.EffectiveEditorSkill(genre)` | Read the assigned [editor’s fractional result](../Editors.md#skills) once for the title’s genre. Apply overload separately. |
| `EditorSkillModifier()` | `(effective editor skill − 50) × 0.3` percentage points, limited to ±15% |
| `RandomSwing()` | [Default ±10%](../Chapter%20Quality.md#chapter-modifier-values), adjustable from 0% to ±10%. Roll once per active title per working week before accumulating production points. |
| `ApplyCap()` | Prototype: all modifiers apply before the 130% limit. The two alternatives add traits and research, or research only, after the limit |
| `ApplyDiminishingReturns()` | Up to 80% of the maximum costs 1 raw point per point, 80–90% costs 2, 90–100% costs 3 |
| `FinalScore()` | Credited points ÷ cycle maximum × 100, clamped 0–100, rounded once |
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
    ED["<b>Editors</b><br/>effective skill and overload"]
    PUB["<b>Publishers</b><br/>saved rival chapter score"]
    ARC["<b>Story Arcs</b><br/>arc fit"]
    MAN["<b>Manga</b><br/>genre, schedule, pauses, weekly progress"]
    RES["<b>Research</b><br/>Assistants bonus"]
    EVT["<b>Events</b><br/>editor eureka and slump"]
    CAL["<b>Calendar</b><br/>10 work steps per week"]
    SET["<b>Settings</b><br/>random swing, cap rule, weights"]
  end

  Q(["<b>Chapter Quality</b>"])

  subgraph OUT["Results"]
    direction TB
    MANO["<b>Manga</b><br/>chapter score and<br/>annual totals"]
    MKO["<b>Mangaka</b><br/>skill XP shares"]
    AW["<b>Awards</b><br/>Art and Characters scores"]
    SAL["<b>Sales</b><br/>chapter score for casual buyers"]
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
| Mangaka → Chapter Quality | Skills set the effective skill; moods, stress, genre level and traits change weekly points; pace (normal or take it easy) scales them |
| Editors → Chapter Quality | The editor’s effective skill gives up to ±15%. Overload reduces production on all assigned titles. |
| Publishers → Chapter Quality | Use the saved rival score for the common release result. Skip the player production formula, cap and random swing. |
| Story Arcs → Chapter Quality | The arc's final fit multiplies the locked base |
| Manga → Chapter Quality | Genre and schedule; a paused week adds no points; the running total is saved on the title |
| Research → Chapter Quality | Assistants add +3% mangaka points per level |
| Events → Chapter Quality | Editor eureka adds +10% and editor slump −10% for four weeks |
| Calendar → Chapter Quality | Each week is 10 work steps |
| Settings → Chapter Quality | Random swing range, cap rule and all weights can be changed |
| Chapter Quality → Manga | The whole score out of 100 for the release |
| Chapter Quality → Mangaka | The release's XP pool split across the six skills |
| Chapter Quality → Manga → Awards | Manga accumulates Art and Characters scores using one shared chapter count. Awards reads the totals, including closed titles. |
| Chapter Quality → Sales / Fans | The chapter's own score is used for casual buyers and for publisher fan conversion |
