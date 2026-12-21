# Editors — System Diagrams

**Source document:** [Editors](../Editors.md)

## What this system does

Editors are the employees who find new manga and look after each series. Production requires one assigned editor per manga. The general employee rules (hiring, pay, levels, mood, stress) live in Employees; this system covers what is special about editors.

- **Pitches.** Once a month, each editor rolls for a pitch. The chance is free slots ÷ total slots, so busy editors bring fewer.
  - Roll for a known genre (80%) and known primary topic (70%). After the secondary topic unlock, 30% of pitches include a second topic. When present, it has an independent 70% chance of being known.
  - Player search filters steer the choice. Rivals use their main genre and skip the pitch when that genre is ineligible.
  - After a successful roll, a salaried mangaka between series with stress below 20 has priority.
  - Talent Network can compare two eligible mangaka for the same idea and keep the stronger one for its genre.
  - The editor compares up to 7 ideas, depending on **Effective Scouting** (70% Scouting + 30% genre expertise), and shows you only the best one.
- **Accepting or declining.**
  - At acceptance, all unknown topics are due in two weeks and any unknown genre in four. The clocks run together.
  - A rival needs an available [qualified editor](../Publishers.md#editor-slot-reservations) and a pitch that meets its quality threshold.
- **Eight skills plus genre expertise.**
  - The skills are Scouting, Ideation, Encouragement, Scheduling, Mentoring, Morale, Negotiation and Management.
  - Each genre also has an expertise rating from 1 to 100.
- **Scouting forecasts.** Effective Scouting decides how wide the shown ranges are for hidden mangaka caps and arc fit.
- **Workload.** An editor has 1–4 manga slots based on level. After the Workaholic allowance, excess assignments reduce production on all assigned titles and add weekly stress.
- **Vacancies.** Only manga left without an editor pause production. Immediate reassignment keeps a title running.
  - Manual assignment pauses the game for one notice covering all affected titles. Closing it restarts the clock even if some manga still need editors.
  - Delegated assignment keeps the game running. The lead fills open slots first, then uses the team’s auto-hiring setting for any remaining vacancies.

---

## Simulation and performance

```mermaid
flowchart TB
  A["Assignment, work week or month end"] --> B["Affected editors and open slots"]
  B -.-> C["Performance · batch time and counts"]
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** Refresh capacity when assignments or reservations change. Credit support once per actively supported mangaka per week. Run monthly pitches only for editors with capacity. Schedule only outstanding deadlines. Check all missing topics together at week two and any missing genre at week four.

**[Performance check](../Performance.md#failure-rules).** Count support credits, monthly rolls and ideas evaluated. Full editors produce zero pitches. A four-week active chapter gives four support credits, with no fifth credit at publication. With three slots, one title and one pending reservation, expect a 1/3 pitch chance. Count Talent Network comparisons separately from scored ideas. Check [selection frequency and quality by pool size](../Editors.md#talent-network-balance-checks). Count one Scouting credit even when the editor compares seven ideas. Track [secondary-topic frequency and missed deadlines](../Editors.md#pitches) separately for eligible, unfiltered pitches.

## Class diagram

### Editor role and workload

[Candidate generation](../Editors.md#starting-genre-expertise) saves one [weighted main genre](../Settings.md#genre-demographics-and-roster-generation) and rolls its starting rating. The other five ratings start at the fixed tier value. `Editor.MainGenre` represents Unity’s `Employee.mainGenre`. [Rival production](Publishers.md#rival-production) accepts this specialty or a qualified same-tier fallback. Players may assign across genres.

```mermaid
classDiagram
  direction TB
  class Editor {
    +Guid EmployeeId
    +Genre MainGenre
    +List~GenreExpertiseTrack~ ExpertiseTracks
    +List~EditorTrait~ Traits
    +List~Guid~ AssignedMangaIds
    +HashSet~Guid~ ReservedOpportunityIds «derived»
    +Guid? TeamId
    +bool IsSeniorEditor «derived»
    +ScoutingPreferences Preferences
    +EffectiveScouting(Genre genre) float
    +UsableTicks() int
    +GenreExpertise(Genre genre) int
    +WorkStressMultiplier() float
    +UnprotectedExtraTitles() int
    +IsOverloaded() bool
    +PitchChance(int freeSlots, int totalSlots)$ float
    +Assign(Guid mangaId) void
    +Unassign(Guid mangaId) void
  }

  class GenreExpertiseTrack {
    +Genre Genre
    +int Rating
    +float Xp
    +NextPointCost(float costMultiplier) float
    +AddXp(float xp, float costMultiplier) int
  }

  class OverloadCalculator {
    <<static>>
    +UnprotectedExtras(int assigned, int slots, bool workaholic)$ int
    +ProductionPenalty(int extras, int workloadLevel)$ float
    +WeeklyStress(int extras, int workloadLevel)$ float
    +MoodTargetPenalty(int extras)$ int
    +WeeklyRelationLoss(int extras)$ float
  }

  Editor *-- GenreExpertiseTrack
  Editor ..> OverloadCalculator : applies
```

### Editor creation and preferences

```mermaid
classDiagram
  direction TB
  class EditorFactory {
    +CreateStartingTrio(Random rng) List~Editor~
    +RollGenreExpertise(Employee employee, Random rng) List~GenreExpertiseTrack~
  }

  class EditorTrait {
    <<enumeration>>
    TalentScout
    ToughLove
    Nurturer
    Perfectionist
    SmoothTalker
    LoneWolf
  }

  class ScoutingPreferences {
    +Genre? Genre
    +Topic? Topic
    +ProductionSkill? MinimumSkillType
    +int? MinimumSkill
    +ProductionSkill? WantedPassion
    +Matches(Mangaka mangaka, Genre genre, Topic topic) bool
    +Clear() void
  }

  EditorFactory ..> Editor : creates
  Editor *-- ScoutingPreferences
  Editor --> EditorTrait
```

### Pitch selection

`Pitch` is a stage of the [shared opportunity](Publishers.md#opportunity-lookup). Use its enclosing ID for lookups. A research deadline’s `PitchId` identifies the originating opportunity. The deadline keeps its required inputs after the live entry closes. The slot book maintains each editor’s `ReservedOpportunityIds` for capacity checks and reassignment. Rebuild this set from the saved reservations.

```mermaid
classDiagram
  direction TB
  class PitchService {
    +MonthlyRoll(float pitchChance, Random rng) bool
    +GeneratePitch(Editor, PublisherResearch, Random) Pitch
    +IdeasEvaluated(float effectiveScouting, bool talentScout)$ int
    +ProjectFirstChapter(Idea idea) float
    +Accept(Pitch pitch, PublisherKnowledge known, Random rng) ResearchDeadline?
    +Decline(Pitch pitch) void
    -RollKnownGenre(PublisherKnowledge known, Random rng) bool
    -RollKnownTopic(PublisherKnowledge known, Random rng) bool
    -RollSecondaryTopic(PublisherKnowledge known, Random rng) bool
    -CandidateIdeas(Editor editor, Genre genre, bool primaryKnown, bool? secondaryKnown, int level, Random rng) List~Idea~
    -SelectMangaka(Genre genre, List~Guid~ eligible, int level, Random rng) Guid
  }

  class Idea {
    +Guid MangakaId
    +Genre Genre
    +Topic PrimaryTopic
    +Topic? SecondaryTopic
    +float ProjectedQuality
  }

  class Pitch {
    +Guid PublisherId
    +Guid EditorId
    +Idea SelectedIdea
    +bool IsScripted
    +bool IsReturningMangaka
    +PitchStatus Status
    +int CreatedWeek
  }

  class PitchStatus {
    <<enumeration>>
    Pending
    Accepted
    Declined
  }

  PitchService ..> Editor : rolls for
  PitchService ..> Idea : scores
  PitchService ..> Pitch : presents
  Pitch *-- Idea : selected
  Pitch --> PitchStatus
```

### Pitch outcomes

```mermaid
classDiagram
  direction TB
  class ResearchDeadline {
    +Guid PitchId
    +List~Topic~ UnknownTopics
    +Genre? UnknownGenre
    +int? TopicDeadlineWeek
    +int? GenreDeadlineWeek
    +IsSatisfied(PublisherKnowledge known) bool
    +IsMissed(int currentWeek, PublisherKnowledge known) bool
  }

  class DeclinedPitchMarket {
    +RivalThreshold(int rivalPrestige)$ float
    +EligibleRivals(Pitch pitch, List~Guid~ rivalIds) List~Guid~
    +OfferToRivals(Pitch pitch, Random rng) Guid?
  }

  PitchService ..> ResearchDeadline : when needed
  PitchService ..> DeclinedPitchMarket : on decline
```

### Scouting forecasts

```mermaid
classDiagram
  direction TB
  class ScoutingForecast {
    +MaxError(float effectiveScouting)$ int
    +Estimate(int trueValue, float effectiveScouting, int minValid, Random rng)$ RangeEstimate
  }

  class RangeEstimate {
    +int Min
    +int Max
    +IsExact() bool
    +Display() string
  }

  ScoutingForecast ..> RangeEstimate : returns
```

### Editor vacancies

For each [unavailable editor](../Editors.md#editor-unavailable), check only their assigned titles. Refresh capacity after each reassignment. If an editor leaves three manga and two get immediate replacements, only the third pauses. Preserve its Ongoing status, chapter points and arc progress. A substitute or returning editor restores coverage. Resume once all pause causes clear and shift the release by the time missed. The [paused manga indicator](../Manga.md#paused-manga-indicator) applies after more than one paused game week, including during hiring.

```mermaid
classDiagram
  direction TB
  class EditorVacancyService {
    +OnEditorUnavailable(Editor editor, UnavailableReason reason) void
    +BuildNotice(Editor editor, UnavailableReason reason) VacancyNotice
    +ReassignManually(Guid mangaId, Guid editorId) void
    +ReassignDelegated(Guid teamId, List~Guid~ mangaIds) List~Guid~
    +AutoHire(Guid teamId) void
  }

  class VacancyNotice {
    +Guid EditorId
    +UnavailableReason Reason
    +List~Guid~ AffectedMangaIds
    +bool PausesGame
    +string Message
  }

  class UnavailableReason {
    <<enumeration>>
    Retired
    Resigned
    Dismissed
    Poached
    BurnoutLeave
  }

  EditorVacancyService ..> VacancyNotice : creates
  VacancyNotice --> UnavailableReason
```

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `Employee` (via `EmployeeId`), `CandidateGenerator` | [Employees](Employees.md) | Candidate tier, departmental skills, level, work slots, pay, mood, stress, shared traits and activity XP |
| `EditorSlotBook` | [Publishers](Publishers.md) | Single owner of rival reservations and available slot counts |
| `Mangaka`, `ProductionSkill` | Mangaka | Pitch candidates, search filters |
| `Genre`, `Topic` | Manga | Pitch genre and topics, expertise |
| `DepartmentSkill` | Employees | The eight Editing skills: Scouting, Ideation, Encouragement, Scheduling, Mentoring, Morale, Negotiation, Management |
| `PublisherResearch`, `PublisherKnowledge` | [Research](Research.md) | Talent Network level, known genres and topics, known-only filters |
| `EditingTeam` | [Teams](Teams.md) | Optional lead ID and delegation settings |

All IDs are `Guid` (`System.Guid`). An `Editor` is the editor role of an `Employee`, linked by `EmployeeId`.

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `IsSeniorEditor` | Read-only Boolean. Resolve the team by `TeamId` and compare `team?.SeniorEditorId == EmployeeId`. No team or no appointment returns false. [Teams](../Teams.md#team-leadership) stores the single lead ID. Never save a second flag. |
| `PitchChance()` | Divide `EditorSlotBook.FreeSlots(editor)` by `Employee.WorkSlots()`. The slot book subtracts assignments and pending reservations once. Follow the [reservation lifecycle](../Publishers.md#editor-slot-reservations) across offers and weeks. Skip the monthly roll at zero free slots. Workaholic only affects overload. |
| `EffectiveScouting()` | `0.70 × Scouting + 0.30 × expertise in the genre` |
| `UsableTicks()` | Editor levels 1, 6, 12, 18 and 24 start budgets of 8, 9, 10, 11 and 12 per title. Players use whole actions. [Rivals](../Publishers.md#ai-editor-targets) split the same capacity by percentage and derive targets from level. Slots remain separate. |
| `MainGenre` | Saved specialty for rival assignments and pitches. It stays the same as expertise ratings grow. |
| `GenreExpertise()` | The actual series genre supplies ±20% in Chapter Quality, half of joint arc expertise, 30% of Effective Scouting and the skill for rival length selection. |
| `WorkStressMultiplier()` | Scheduling at 0, 50, 100 gives ×1.10, ×1 and ×0.80. Interpolate each side separately. |
| `IdeasEvaluated()` | Below 20 gives 1. At 20, 40, 60 and 80 the count rises to 2, 3, 4 and 5 respectively. Talent Scout adds 2 |
| `GeneratePitch()` | Apply the [pitch pool rules](../Editors.md#pitches) once per successful search. Restrict rivals to `MainGenre`. Check `PublisherKnowledge.SecondaryTopicAllowed` before rolling for a second topic. Keep the genre and each topic pool fixed across all ideas. A null secondary pool means one topic. Respect known-only filters, distinct topics and empty-pool fallback. |
| `SelectMangaka()` | Read the [Talent Network](../Editors.md#talent-network) level once per search via `PublisherResearch.LevelOf()`. For each idea, test a comparison chance of 10 percentage points per level, capped at 50%. Compare the two eligible mangaka by effective genre skill. Keep the first on ties. Skip scripted or priority returns and single-candidate pools. No extra scored idea, XP or quality modifier. |
| `Pitch.SelectedIdea` | Save the winning mangaka, genre, topic or topics and projected quality together. Discard the other candidates. Opening the pitch or evaluating a declined offer uses that same selection. |
| `ProjectFirstChapter()` | Resolve the mangaka by ID. Use [Beginning fit](../Story%20Arcs.md#calculating-fit) for the idea’s genre and all its topics. Apply [monthly first-chapter scoring](../Chapter%20Quality.md#production-schedules) at zero stress (4 weeks, 32–48 usable ticks, 480 target, curve B). |
| `Accept()` | Call `MangaLifecycleService.AcceptPitch()` once to roll the hidden story length. Check current publisher knowledge against the selected idea. Return no deadline if everything is known. Otherwise set a shared two-week deadline for any missing topics and a four-week deadline for a missing genre, both from acceptance. |
| `ResearchDeadline.IsMissed()` | Apply simultaneous research credits first. Check each due requirement against current knowledge. On the first miss, route the pitch to [Contracts](../Contracts.md#missed-pitch-research-deadlines) once. Clear outstanding deadlines and free the editor slot. Preserve any salary that already covered the pitch at acceptance. |
| `Decline()` | A previously signed mangaka loses 10 relation once; the pitch leaves the inbox |
| `DeclinedPitchMarket.RivalThreshold()` | Rival prestige 1–5: projected quality of at least 10 / 20 / 35 / 50 / 65 |
| `ScoutingForecast.MaxError()` | 90+: 0, 80–90: 5, 70–80: 10 … under 10: 45 points per endpoint |
| `Estimate()` | Lower end drawn from max(min, T − E) to T, upper end from T to min(100, T + E); the true value is always inside |
| [`Employee.WorkSlots()`](../Editors.md#workload) | Level 1–4: 1 slot, 5–14: 2, 15–24: 3, 25–30: 4 |
| `UnprotectedExtras()` | `max(0, assigned − slots − Workaholic allowance)`, where Workaholic protects one extra |
| `ProductionPenalty()` | `min(50, 2.5 × n × (n + 1))` percentage points on every title, × (1 − 0.10 × Workload Planning level) |
| `WeeklyStress()` | `n × (n + 3) ÷ 2` per editor per week, × (1 − 0.10 × Workload Planning level) |
| `MoodTargetPenalty()` / `WeeklyRelationLoss()` | Any unprotected overload: mood target −10 and −1 editor–publisher relation per week |
| `OnEditorUnavailable()` | Follow [team permissions](../Teams.md#delegation). Manual assignment pauses for one notice with reassignment and hiring actions. Tutorial and demo use manual assignment. Delegated assignment never pauses the clock. |
| `ReassignDelegated()` | Return only the IDs of manga still needing editors after filling open slots. An empty result requires no action. Otherwise recruit if enabled or send a nonblocking notice. |
| `AutoHire()` | Recheck the team’s vacancies before recruiting to avoid duplicate hires. Assign new hires to uncovered titles. On failure send the same nonblocking notice with reassignment and hiring actions. |
| `CreateStartingTrio()` | Three editors, each with five Editing skills at 10 and three at 30; all eight skills covered, one skill at 30 on two editors |
| `RollGenreExpertise()` | Use `CandidateGenerator.RollTier()` once. Roll only the main rating within the [inclusive tier ranges](../Editors.md#starting-genre-expertise), from tier 1 (40%, main 10–15, others 5) to tier 5 (3%, main 70–90, others 25). Keep the genre, tier and earned expertise on rehiring. The three World Preview starters use 10 and 5. |
| Traits | Talent Scout +2 ideas; Tough Love faster mangaka growth, more stress; Nurturer faster stress drop; Perfectionist higher quality, more late chapters; Smooth Talker +5% negotiation discount; Lone Wolf better alone, worse in a team |

---

## Relation diagram

How Editors connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Editors"]
    direction TB
    EMP["<b>Employees</b><br/>hiring, level, skills, mood, stress"]
    TEAM["<b>Teams</b><br/>senior editor, delegation switches"]
    MK["<b>Mangaka</b><br/>talent pool, rested salaried mangaka"]
    RES["<b>Research</b><br/>known genres and topics, filters,<br/>Talent network, Workload planning"]
    MAN["<b>Manga</b><br/>assigned titles, releases"]
    PUB["<b>Publishers</b><br/>rival prestige, slot reservations"]
    GM["<b>Game Modes</b><br/>starting trio, scripted Superhero pitch"]
    CAL["<b>Calendar</b><br/>monthly pitch roll"]
  end

  E(["<b>Editors</b>"])

  subgraph OUT["Reads from Editors"]
    direction TB
    EMPO["<b>Employees</b><br/>completed work for skill XP"]
    CON["<b>Contracts</b><br/>accepted pitch, Negotiation"]
    CQ["<b>Chapter Quality</b><br/>level, expertise and overload"]
    MANO["<b>Manga</b><br/>editor assignment, vacancy pauses"]
    ARC["<b>Story Arcs</b><br/>fit estimates"]
    MKO["<b>Mangaka</b><br/>Mentoring XP, Morale"]
    REL["<b>Relationships</b><br/>rejection penalty"]
    PUBO["<b>Publishers</b><br/>declined pitches, scouting reports"]
    RESO["<b>Research</b><br/>unlock deadlines"]
  end

  EMP --> E
  TEAM --> E
  MK --> E
  RES --> E
  MAN --> E
  PUB --> E
  GM --> E
  CAL --> E
  E --> EMPO
  E --> CON
  E --> CQ
  E --> MANO
  E --> ARC
  E --> MKO
  E --> REL
  E --> PUBO
  E --> RESO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#7c3aed,stroke:#4c1d95,color:#ffffff
  class GM,CAL setup
  class EMP,EMPO,TEAM,MK,MKO,REL people
  class MAN,CON,CQ,MANO,ARC pub
  class RES,RESO co
  class PUB,PUBO comp
  class E core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Employees → Editors | An editor is an employee; level sets slots; mood scales effectiveness; burnout leave makes the editor unavailable |
| Editors → Employees | Report [work performed](../Employees.md#task-based-skill-xp) once per presented pitch (even if declined), negotiation, completed chapter and active support week per mangaka. Employees applies departmental XP. Skip extra ideas, individual offer rounds and fully paused weeks. Keep [genre XP](../Employees.md#genre-expertise-xp) separate on publication. |
| Teams → Editors | The team’s lead ID determines senior editor status. Delegated assignment and auto-hiring are separate settings. |
| Mangaka → Editors | Available mangaka become ideas; a salaried mangaka between series with stress below 20 goes first |
| Research → Editors | Research supplies known pools, the secondary topic unlock and known-only filters. Talent Network can improve the candidate pool. Workload planning cuts overload penalties |
| Manga → Editors | Assigned titles fill slots; each release gives the editor genre XP |
| Publishers → Editors | Rival reservations count as filled slots; rival prestige sets the bar for declined pitches |
| Game Modes → Editors | The starting choice of three editors; the scripted Superhero pitch bypasses the monthly roll, topic filters and comparison once |
| Calendar → Editors | Pitch rolls happen once a month |
| Editors → Contracts | Reuse active salary coverage for an accepted pitch. Otherwise open negotiation if eligible. Negotiation lowers price and narrows estimates. Smooth Talker affects price only. |
| Editors → Chapter Quality | Level sets usable ticks. Matching genre expertise adds 0.4 percentage points per level from neutral 50, bounded to ±20%. Subtract overload once. |
| Editors → Mangaka | Ideation and Encouragement add 0.05 per skill level to their respective recovery ticks. Scheduling scales new work stress. |
| Editors → Manga | Editor assignment; a vacancy pauses uncovered titles and the paused-manga alert applies |
| Editors → Story Arcs | Effective Scouting sets how precise the fit estimates are |
| Editors → Mangaka | Mentoring raises skill XP; Morale speeds relation gains |
| Editors → Relationships | Declining a previously signed mangaka's pitch costs 10 relation |
| Editors → Publishers | Declined pitches can go to rivals; scouting reports show skill ranges in the full game |
| Editors → Research | Unknown genres and topics in an accepted pitch start research deadlines |
