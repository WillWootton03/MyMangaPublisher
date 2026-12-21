# Mangaka — System Diagrams

**Design rules** · [Mangaka](../Mangaka.md)

[Overview](#what-this-system-does) · [Execution](#simulation-and-performance) · [Classes](#class-diagram) · [Data ownership](#data-ownership) · [Implementation rules](#implementation-rules) · [Relationships](#relation-diagram)

## What this system does

The Mangaka system holds every manga artist in the game: the pool of available talent and the people already working for you or a rival. A mangaka works on **one title at a time** and keeps their skills, genre experience and personal fans when they change publishers.

Each mangaka has:

- **Six skills** (Story, Art, Characters, Dialogue, Paneling, Worldbuilding), each from 0 to 100 with a hidden cap.
- **A passion tag on each skill** (Burning Passion, Passion, Neutral ×2, Dislike, Hate). The tag changes how fast that skill grows and how high its cap can be.
- **A level in each of the six genres**, raised only by publishing in that genre.
- **One preferred and one disliked genre**, plus 1–3 traits.
- **Inspiration, Motivation and stress.** Update each allocated action on player titles. [Rivals](../Publishers.md#ai-editor-targets) carry all three values forward. Score with opening values, then apply the week’s net changes once.
- **Personal fans** that follow them from series to series and help determine the asking tier. Average skill sets base pay.

A mangaka goes through these stages over a career:

1. Created at random, or introduced as a [historical counterpart](../Mangaka.md#getting-mangaka) in a fixed debut year. A pitch requires an editor slot. If the player declines or never receives it that year, the mangaka joins a rival.
2. Becomes available.
3. Pitches through an editor or receives a direct offer. The player can approach a free mangaka only after a prior signing with that publisher and while their relation is positive.
4. Signs a contract.
5. Works on one title at a time.
6. Rests between series if the salary contract continues. When coverage ends, check availability again.
7. Faces annual skill decline from 55. Check [retirement](../Mangaka.md#retirement-and-replacement) annually from 55. Honor existing coverage, then retire and generate one replacement immediately.

If a title is in the decade's top three by sales, its mangaka becomes a **Legend**.

Pay is set only when a contract is signed or renewed. A mangaka never asks for a raise.

---

## Simulation and performance

```mermaid
flowchart TB
  T["Production or recovery tick"] --> S["StressModel and mood changes"] --> C
  A["Downtime and burnout at close"] --> B["MangakaRoster.WeeklyUpdate"]
  B -.-> C["Performance · batch time and counts"]
  D["Due birthday from 55"] --> E{"Retirement confirmed?"}
  E -->|no| F["Check next birthday"]
  E -->|yes| G{"Contract active?"}
  G -->|yes| H["Save decision and wait for actual end"]
  G -->|no| I["Retire and generate one replacement"]
  H -->|coverage ends| I
  I -.-> C
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** Skip idle people. Resolve only scheduled actions, then use the weekly batch for downtime and pending burnout. Track actions and ensure no repeated costs. Rivals skip player work and recovery actions. [Publishers](Publishers.md#rival-production) processes their weekly production and recovery shares and any remaining break from an older save.

**[Performance check](../Performance.md#failure-rules).** Count unique people and recovery weeks. A 100-stress burnout takes ten weeks at −7. Two weeks of writer’s block or illness use −10 per week, once. Count birthday checks, deferred retirements, actual retirements and replacements separately. Reload during a deferred retirement and after closure. Expect zero replacements before closure and exactly one afterward.

## Class diagram

[Mangaka](#mangaka) · [Production skills](#production-skills) · [Growth and genres](#growth-and-genres) · [Stress and traits](#stress-and-traits) · [Generation](#generation) · [Roster](#roster) · [Legends](#legends)

### Mangaka

```mermaid
classDiagram
  direction TB
  class Mangaka {
    +Guid Id
    +string Name
    +Guid PortraitId
    +int BirthYear
    +int BirthWeek
    +int? HistoricalDebutYear
    +int GenerationTier
    +CareerStatus Career
    +int? StressBreakEndsWeek
    +int? LegendDecade
    +MangakaSkills Skills
    +Dictionary~Genre, GenreTrack~ Genres
    +Genre PreferredGenre
    +Genre DislikedGenre
    +List~MangakaTrait~ Traits
    +float Inspiration
    +float Motivation

    +float Stress
    +WorkActivity Activity
    +int PersonalFans
    +int PersonalFansGainedThisYear
    +Age(int year, int weekOfYear) int
    +AddPersonalFans(int actualGain) void
    +ResetAnnualFanGains() void
    +ApplyActivity(WorkActivity action, Editor editor) void
    +ApplyReleaseFeedback(Manga manga) void
  }

  class WorkActivity {
    <<enumeration>>
    Production
    Inspiration
    Motivation
    StressRecovery
    Break
    BetweenSeries
    BurnoutHiatus
  }

  Mangaka --> WorkActivity
```

Related classes · [MangakaSkills](#production-skills) · [GenreTrack](#growth-and-genres)

### Production skills

```mermaid
classDiagram
  direction TB
  class MangakaSkills {
    +Dictionary~ProductionSkill, SkillTrack~ Tracks
    +AverageSkill() decimal
    +PreferredPublisherPrestige() int
    +ApplyAging(int age, Random rng) void
  }

  class SkillTrack {
    +int Value
    +int HiddenCap
    +float XpProgress
    +PassionTag Passion
    +AddXp(float xp) void
  }

  class PassionTag {
    <<enumeration>>
    BurningPassion
    Passion
    Neutral
    Dislike
    Hate
  }

  Mangaka *-- MangakaSkills
  MangakaSkills *-- "6" SkillTrack
  SkillTrack --> PassionTag
```

Related classes · [Mangaka](#mangaka)

### Growth and genres

```mermaid
classDiagram
  direction TB
  class GrowthCalculator {
    <<static>>
    +AwardReleaseXp(Mangaka mangaka, Manga title, ScoredChapter chapter)$ void
    -GenreXpForRelease(PublicationSchedule schedule, bool oneShot)$ float
  }

  class GenreTrack {
    +int Level
    +float XpProgress
    +AddXp(float xp) void
  }

  GrowthCalculator ..> Mangaka : awards XP
  GrowthCalculator ..> TraitRules
  Mangaka *-- "6" GenreTrack
```

Related classes · [Mangaka](#mangaka) · [TraitRules](#stress-and-traits)

### Stress and traits

```mermaid
classDiagram
  direction TB
  class StressModel {
    <<static>>
    +ApplyTick(Mangaka artist, Editor editor, WorkActivity action, int budget) void
    +ResolveDowntime(Mangaka artist, WorkActivity activity) void
    -StressGain(float weeklyBase, int budget, int genreLevel, float modifier) float
  }

  class TraitRules {
    <<static>>
    +CanCombine(List~MangakaTrait~ traits, MangakaTrait next)$ bool
    +DisplayName(List~MangakaTrait~ traits)$ string
    +DurationRange(List~MangakaTrait~ traits)$ Vector2
    +XpMultiplier(List~MangakaTrait~ traits)$ float
    +StressGainMultiplier(List~MangakaTrait~ traits)$ float
    +RelationGainMultiplier(List~MangakaTrait~ traits)$ float
  }

  StressModel ..> TraitRules
  StressModel ..> Mangaka : updates stress
```

Related classes · [Mangaka](#mangaka) · [WorkActivity](#mangaka)

### Generation

```mermaid
classDiagram
  direction TB
  class MangakaGenerator {
    +Generate(int year, Random rng) Mangaka
    -RollTier(Random rng) int
    +CreateHistorical(HistoricalMangakaData data) Mangaka
    -ChooseGenrePreferences(Mangaka mangaka, Random rng) void
    -AssignPassions(Mangaka mangaka, Random rng) void
    -RollSkillsAndCaps(Mangaka mangaka, Random rng) void
    -RollStartingExpertise(Mangaka mangaka, Random rng) void
    -RollTraits(Random rng) List~MangakaTrait~
  }

  MangakaGenerator ..> Mangaka : creates
  MangakaGenerator ..> TraitRules
```

Related classes · [Mangaka](#mangaka) · [TraitRules](#stress-and-traits)

### Roster

```mermaid
classDiagram
  direction TB
  class MangakaRoster {
    +Dictionary~Guid, Mangaka~ All
    +Available(int week) List~Mangaka~
    +BetweenSeriesWithPriority(Guid publisherId) List~Mangaka~
    +DebutsThisYear(int year) List~Mangaka~
    +WeeklyUpdate(int week) void
    +RetirementCheck(Mangaka person, int week, Random rng) void
    +RetireAndReplace(Mangaka person, int week, Random rng) void
  }

  class CareerStatus {
    <<enumeration>>
    Active
    RetirementPending
    Retired
  }
  MangakaRoster o-- Mangaka
  Mangaka --> CareerStatus
  MangakaRoster ..> AgingRules : retirement chance
  MangakaRoster ..> MangakaGenerator : one replacement
```

Related classes · [Mangaka](#mangaka)

### Legends

```mermaid
classDiagram
  direction TB
  class LegendSelector {
    +AwardDecade(int decade, List~Manga~ rankedTitles) void
  }

  LegendSelector ..> Mangaka : awards status
```

Related classes · [Mangaka](#mangaka)

### Data ownership

[Mangaka](../Mangaka.md) defines the six production skills, passion tags, genre preferences, trait list and growth values. Use the [Manga](../Manga.md#series-data) genre and schedule types. Each skill or genre is keyed once. The track holds its progress.

| Owner | What the implementation reads or keeps |
| --- | --- |
| Mangaka | A permanent ID, birth date, progression, traits, mood values, activity, stress and personal fans. A fixed historical debut year identifies [historical data](../Mangaka.md#getting-mangaka). A recorded Legend decade identifies a Legend. |
| [Contracts](../Contracts.md#player-initiated-recruitment) | Read the active agreement and publisher from Contracts. Before opening and submitting a direct player offer, require availability, a prior signing and a positive relation with that publisher. Incoming pitches and counters by the current publisher use their own rules. |
| [Manga catalog](Manga.md#data-ownership) | Find the current and previous titles by mangaka ID. Read the previous title’s mean from its chapter history for the asking tier. A continuing salary keeps the mangaka under contract between titles. |
| [Relationships](../Relationships.md#editormangaka-relation-and-xp) | Read the editor–mangaka XP multiplier and the separate mangaka–publisher relation. Apply the burnout penalty once on entry. Read Mentoring from the assigned editor. |
| [Chapter Quality](../Chapter%20Quality.md#chapter-modifier-values) | Apply stress, moods, traits and genre modifiers once to player production. [Rivals](../Publishers.md#rival-series-simulation) combine a locked arc rate with opening conditions and the production share and save one score per release. Preserve relegation overload. |

### Implementation rules

| Member | Rule |
| --- | --- |
| `MangakaGenerator` | Generate ages 18–35. Draw the [tier](../Mangaka.md#generation-tiers), then take the [weighted preference](../Mangaka.md#genre-preference-generation) and draw the disliked genre uniformly from the other five. [Assign passions](../Mangaka.md#skills-and-passions) from the preferred genre first. The disliked genre ranks only the two minor skills for Hate and Dislike. Break ties evenly. Roll skills, caps, [traits](../Mangaka.md#traits) and starting expertise. Historical debuts use authored values. |
| `AverageSkill() / PreferredPublisherPrestige()` | Mean of six skills × $1,000 sets base annual pay. [Best current skill](../Mangaka.md#preferred-publisher-prestige) sets preferred prestige. Personal fans and last quality determine [asking tier](../Contracts.md#what-the-mangaka-requests). |
| `GrowthCalculator` | On publication use the six base shares from [Chapter Quality](Chapter%20Quality.md#class-diagram) in the [skill XP formula](../Mangaka.md#growth). Add passion, preference and Mentoring to the base rate, multiply by relation, then apply the learning trait once. Track [genre XP](../Mangaka.md#genres) separately on player and rival releases. Only the player’s main genre grants ×1.10 genre XP. |
| `SkillTrack / GenreTrack` | Keep fractional progress. Skill cost is max(10, value × 10) up to the hidden cap. Use the [tier and preference table](../Mangaka.md#starting-genre-expertise) for initial levels. Roll each neutral genre separately. Start each track with 0 XP. Spend the current level in XP repeatedly up to 100. Use the pre-release level for production. |
| `TraitRules.DurationRange()` | Return the [duration range](../Mangaka.md#contract-duration-ranges) as a pair. Average matching minima and maxima separately. Use 70–130% only when no trait matches. |
| `StressModel.ApplyTick()` | Apply work multipliers including Scheduling to +1 stress per production tick. Stress recovery removes 2 per dedicated tick. No second charge at close. |
| `ResolveDowntime()` | Between series −5 weekly, voluntary Break −2 per usable tick, illness and writer’s block −10 weekly, forced hiatus −7 with priority. Apply exactly one recovery path. |
| `WorkActivity` | At 100 stress finish the week and resolve any completed chapter. Preserve unfinished work. Begin the forced hiatus next week and continue until stress is at most 30. Save the hiatus state across weeks. |
| `ApplyActivity()` | After earning points spend 1 of both moods. A dedicated tick restores 2 + 0.05 × Ideation for Inspiration or 2 + 0.05 × Encouragement for Motivation. Bound each to 0–100. |
| `ApplyReleaseFeedback()` | Apply once after scoring. Keep [Creative support](../Research.md#research-nodes) +2 Inspiration per tier and Mangaka of the Year +10 Motivation on their own triggers. |
| `MangakaRoster` | After an unsigned bidding contest, block offers for four full weeks. Recheck availability afterward. A salaried mangaka between titles with stress below 20 has priority on the next successful pitch. |
| `ApplyAging()` | From 55, roll [decline](../Mangaka.md#age-related-skill-decline) separately for each positive skill, with a floor of 1. Zero stays zero until XP raises it. |
| `RetirementCheck()` | For due birthdays only, read [`AgingRules.RetirementChance(age)`](Employees.md#aging-and-retirement) from 55 through 70. On success, retire immediately if free. Otherwise save `RetirementPending`, block new contracts and renewals, and skip future rolls. |
| `RetireAndReplace()` | At [actual retirement](../Mangaka.md#retirement-and-replacement), including after salary or required Conclusion coverage ends, mark the original ID `Retired` and add one newly generated mangaka aged 18–35 to the available pool in the same operation. Preserve the original history. Ignore repeated calls for a retired ID. |
| `AddPersonalFans() / ResetAnnualFanGains()` | Add each actual gain once to lifetime and annual totals. Keep both across titles, publishers and saves. Reset only annual gains after [December scoring](../Awards.md#annual-fan-gains). |
| `LegendSelector.AwardDecade()` | Use the three best-selling titles of the decade. Award status once per distinct mangaka. Group titles by publisher for [decade rewards](../Mangaka.md#publisher-decade-rewards), best placement in full and each additional placement at half. Apply the combined fan bonus once and credit prestige before ranking. |

---

## Relation diagram

[Inputs](#inputs) · [Outputs](#outputs) · [Connection details](#connection-details)

### Inputs

```mermaid
%%{init: {"flowchart": {"nodeSpacing": 18, "rankSpacing": 100, "wrappingWidth": 360, "padding": 10, "subGraphTitleMargin": {"top": 6, "bottom": 18}}}}%%
flowchart LR
  subgraph IN["Feeds into Mangaka"]
    direction TB
    ED["<b>Editors</b><br/>Mentoring, Morale, Tough Love, Nurturer"]
    CON["<b>Contracts</b><br/>signing, continuing salary, expiry,<br/>break after unsuccessful bidding<br/>or declined or failed serialization"]
    MAN["<b>Manga</b><br/>current title, genre XP per release"]
    CQ["<b>Chapter Quality</b><br/>skill XP pool per release"]
    ARC["<b>Story Arcs</b><br/>fit and repeated arc types"]
    REL["<b>Relationships</b><br/>editor–mangaka XP multiplier,<br/>prior signing and publisher relation"]
    FAN["<b>Fans</b><br/>new personal fans"]
    EVT["<b>Events</b><br/>break requests, illness, writer's block"]
    RES["<b>Research</b><br/>Mangaka health, Creative support"]
    TR["<b>Trends</b><br/>Trend Chaser and Contrarian"]
    AWI["<b>Awards</b><br/>Mangaka of the Year motivation"]
    SAL["<b>Sales</b><br/>decade copies for Legends"]
    EMP["<b>Employees</b><br/>aging table"]
    CAL["<b>Calendar</b><br/>tick costs, weekly downtime, annual aging, decade end"]
  end

  M(["<b>Mangaka</b>"])

  ED --> M
  CON --> M
  MAN --> M
  CQ --> M
  ARC --> M
  REL --> M
  FAN --> M
  EVT --> M
  RES --> M
  TR --> M
  AWI --> M
  SAL --> M
  EMP --> M
  CAL --> M

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#7c3aed,stroke:#4c1d95,color:#ffffff
  class CAL setup
  class ED,REL,EMP people
  class CON,MAN,CQ,ARC,ARCO pub
  class FAN,TR,SAL aud
  class RES co
  class EVT,AWI comp
  class M core
  style IN fill:#fafaf8,stroke:#d6d6d0
```

### Outputs

```mermaid
%%{init: {"flowchart": {"nodeSpacing": 18, "rankSpacing": 100, "wrappingWidth": 360, "padding": 10, "subGraphTitleMargin": {"top": 6, "bottom": 18}}}}%%
flowchart LR

  M(["<b>Mangaka</b>"])

  subgraph OUT["Reads from Mangaka"]
    direction TB
    ARCO["<b>Story Arcs</b><br/>matching expertise for proposals"]
    CQO["<b>Chapter Quality</b><br/>skills, genre level and traits,<br/>moods and stress on player titles"]
    CONO["<b>Contracts</b><br/>mean skill, asking tier inputs, prestige,<br/>duration traits, Legend pay, eligibility"]
    SALO["<b>Sales</b><br/>Legend sales multiplier"]
    FANO["<b>Fans</b><br/>Legend fan penalty, publisher decade bonus"]
    MANO["<b>Manga</b><br/>launch popularity, burnout pauses"]
    EDO["<b>Editors</b><br/>pitch candidates and priority"]
    PUB["<b>Publishers</b><br/>Top 50 profiles, rival recruitment"]
    AWO["<b>Awards</b><br/>annual personal fan gains for scoring"]
    PRE["<b>Prestige</b><br/>publisher decade prestige points"]
    RELO["<b>Relationships</b><br/>Loyal and Fickle gains, burnout penalty"]
  end

  M --> ARCO
  M --> CQO
  M --> CONO
  M --> SALO
  M --> FANO
  M --> MANO
  M --> EDO
  M --> PUB
  M --> AWO
  M --> PRE
  M --> RELO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#7c3aed,stroke:#4c1d95,color:#ffffff
  class EDO,RELO people
  class CQO,CONO,MANO pub
  class SALO,FANO aud
  class AWO,PRE,PUB comp
  class M core
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

### Connection details

| Connection | What passes between them |
| --- | --- |
| Editors → Mangaka | The editor's Mentoring raises skill XP (+3% per 10 above 50). Morale speeds relation gains. Tough Love and Nurturer change growth and stress |
| Contracts → Mangaka | Signing sets the publisher and contract. A continuing salary covers rest between titles. At contract end, settle a pending retirement before checking availability. Start the four-week break on a contest with no winner or a declined or failed first serialization invitation. A winning advance offer that fails its final checks leaves the eligible mangaka immediately available. |
| Manga → Mangaka | Each release gives genre XP in the title's genre. Read prior quality from the latest closed title in the catalog. |
| Chapter Quality → Mangaka | Each release's XP pool, split 70% by genre weights and 30% evenly across the six skills |
| Story Arcs ↔ Mangaka | Mean matching expertise of both collaborators weights the three proposals. Arc fit can affect later Inspiration. |
| Relationships → Mangaka | Editor–mangaka relation multiplies skill XP. Direct approaches also check prior signing and a positive mangaka–publisher relation. |
| Fans → Mangaka | A share of new series fans also follow the mangaka, based on series quality |
| Events → Mangaka | [Monthly break requests](../Events.md#monthly-break-requests) read settled stress once. Approved breaks, illness and writer’s block use −10 stress per paused week. Mandatory burnout takes priority at −7. Never stack recovery. |
| Research → Mangaka | Mangaka health lowers stress gain; Creative support raises inspiration; Assistants raise points (applied in Chapter Quality) |
| Trends → Mangaka | Trend Chaser and Contrarian change inspiration in the trending genre |
| Awards → Mangaka | Mangaka of the Year adds 10 motivation |
| Sales → Mangaka | Decade sales rank the top three titles. Their distinct mangaka earn Legend status. |
| Mangaka → Chapter Quality | Skills set the arc baseline. Moods, stress, genre level and traits affect player production. Rivals apply opening moods and stress to one weekly contribution. |
| Mangaka → Contracts | The six-skill mean sets base pay. Personal fans and last quality set the asking tier. Best skill sets preferred prestige. Traits affect duration. Legends cost 10×. Check direct approaches before negotiating. |
| Mangaka → Sales | [Legend multiplier](../Sales.md#sales-modifiers-and-pricing) is ×5 at chapter quality 70 or above and ×0.5 below 70. |
| Mangaka → Fans | Below 70, apply the [Legend reversal](../Fans.md#legend-fan-penalty) to projected series and publisher chapter gains. No personal fans accrue from reversed gains. Apply each publisher’s combined [decade fan bonus](../Mangaka.md#publisher-decade-rewards) once. |
| Mangaka → Manga | Personal fans, Legend status and Crowd Pleaser set starting popularity; a burnout hiatus pauses production |
| Mangaka → Editors | Exclude [reserved tutorial mangaka](../Contracts.md#tutorial-serialization-hold) from pitches and recruitment. Available mangaka become pitch ideas; rested salaried mangaka get pitch priority |
| Mangaka → Publishers | Top 50 profiles; rivals recruit from the same pool |
| Mangaka → Awards | Use personal fans gained this year across all titles and publishers for Mangaka of the Year. |
| Mangaka → Prestige | Credit publisher decade points once before the final annual ranking of the decade. |
| Mangaka → Relationships | Loyal and Fickle change positive mangaka–publisher gains by +25% and −25% respectively. Entering burnout costs 5 [editor–mangaka relation points](../Relationships.md#editormangaka-relation) once. |
