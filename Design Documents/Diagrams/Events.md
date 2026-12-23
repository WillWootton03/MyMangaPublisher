# Events — System Diagrams

**Source document:** [Events](../Events.md)

## What this system does

The simulation checks series events each tick, staff and research weekly, monthly break requests and year-end world effects. Other systems share the same notification window.

- **Individual events (player only).**
  - Each running player manga rolls 2% per usable tick until its editor limit or the shared weekly cap. Draw its type only on success and apply immediately. Each active research project rolls 2% weekly if capacity remains.
  - Editors and marketers each roll 0.5% weekly until the same cap.
  - At most three random events happen per week. Each character has one active staff effect. Each research project has its own limit of one. A new effect always replaces the old one for four fresh weeks.

  A series event is one of these:
  - writer's block (production pauses 2 weeks)
  - illness (pauses 1, 2 or 4 weeks)
  - an editor eureka or slump

  Each independent editor, research project or marketer event has equal odds of a positive or negative outcome. Projects get research inspiration or a dead zone, and marketers get a high or slump. Approved breaks, illness and writer’s block recover 10 stress per paused week unless mandatory burnout takes priority at 7.
- **[Break requests](../Events.md#monthly-break-requests) (player only, month end).** Check each eligible mangaka once using settled stress. Skip optional requests during editor leave and paused weeks. Persist pending title IDs across reloads. This check is separate from weekly event selection.
- **World events (all publishers, year end).** These follow the **economy setting**:
  - **Historical** applies scheduled moments, such as the 1991 bubble burst or the 2020 pandemic.
  - **Dynamic** rolls for a boom or recession, plus a 15% chance of a readership or research event for January–June.
- **Notifications.** Other systems use the same pop-up window: burnout, editor vacancies, employee raises, poaching, bids, the one-shot-to-series prompt, historical mangaka debuts, trends and bankruptcy warnings.

Choices pause the game and show the consequences of two or three options. Automatic effects are only announced. Each effect is applied once, by the system that owns the value it changes.

---

## Simulation and performance

```mermaid
flowchart TB
  T["12 clock ticks"] --> S["Ticks 1 through title limit · apply on success"] --> W["End of week"] --> E["Staff and projects · remaining slots only"]
  E --> M{"Fourth week?"}
  M -->|Yes| R["Break check per eligible mangaka"]
  R --> C["Finish monthly close"]
  C --> Y{"December?"}
  Y -->|Yes| A["Resolve annual results"]
  A --> P{"Another playable year?"}
  P -->|Yes| N["Schedule next year's world effects once"]
  P -->|No| S["End Campaign"]
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** Keep independent rolls for active series, projects, editors and marketers. Count successful events immediately. Save order, trigger and cursor at a decision. Stop at three until the next week. Mandatory notices, scripted events, monthly break checks and year-end effects remain separate. Use the active player group for monthly checks and the calendar’s saved phase to prevent repeats.

**[Performance check](../Performance.md#failure-rules).** Count eligible rolls, triggers and selected events. Track the positive and negative split by source. Check the [marketing balance risk and alternative odds](../Events.md#independent-staff-and-project-outcomes). Force four triggers and a required notice. Verify three random events and the notice. Separately count eligible mangaka, random draws, guaranteed outcomes and prompts. Reload during a December decision and verify no repeat roll. Test [recovery priority](../Events.md#individual-events) and illness frequency when balancing.

## Class diagram

### Weekly and monthly scheduling

```mermaid
classDiagram
  direction TB
  class EventScheduler {
    +RollSeriesTick(Manga title, Random rng) GameEvent?
    +RollWeekly(Guid publisherId, int week, Random rng) List~GameEvent~
    +TriggerChance(EventSource source)$ float
    +RollPositive(float positiveChance, Random rng)$ bool
    +MonthlyBreakCheck(Mangaka mangaka, int week, Random rng) GameEvent?
    +BreakChance(float stress)$ float
    +int EventsUsedThisWeek
    +HasRoom() bool
  }

  class EventSource {
    <<enumeration>>
    Series
    ResearchProject
    MonthlyBreakRequest
    Editor
    Marketer
    World
    Notification
  }

  EventScheduler ..> EventSource : checks
  EventScheduler ..> GameEvent : creates
  EventScheduler ..> SeriesEventSelector : series tick
```

**Monthly storage.** Use the existing stress value on [Mangaka](Mangaka.md) and the [configured thresholds](../Settings.md#monthly-break-requests). Read the highest matching band. A new per-person chance, threshold flag or weekly timer is unnecessary. The [calendar](Calendar%20and%20Simulation.md#combined-close) already records completed work, random state and pending decisions. Keep the chosen title and decision ID when waiting for the player.

**At month end.** Pass each eligible mangaka once after the weekly release and stress updates. At 86.5 stress, roll once at 30%. Resolve an approved break or refusal once. At 100, use the mandatory burnout notice and skip a second prompt. Burnout can still begin in any week.

### Series outcomes

```mermaid
classDiagram
  direction TB
  class SeriesEventSelector {
    +Select(Manga manga, bool increasedRisk, Random rng) SeriesEventType
    +EligibleOutcomes(Manga manga) List~SeriesEventType~
    +Weight(SeriesEventType type)$ float
    +ApplyIllnessRisk(Dictionary~SeriesEventType, float~ weights)$ void
  }

  class SeriesEventType {
    <<enumeration>>
    WritersBlock
    IllnessOneWeek
    IllnessTwoWeeks
    IllnessFourWeeks
    EditorEureka
    EditorSlump
  }

  SeriesEventSelector --> SeriesEventType
  SeriesEventSelector ..> ActiveEventBook : checks risk
```

### Decisions and automatic events

```mermaid
classDiagram
  direction TB
  class GameEvent {
    +Guid Id
    +EventSource Source
    +Guid TargetId
    +string Title
    +string Description
    +List~EventChoice~ Choices
    +List~EventEffect~ AutomaticEffects
    +bool PausesGame
    +int TriggeredWeek
  }

  class EventChoice {
    +string Label
    +string Consequences
    +List~EventEffect~ Effects
  }

  class NotificationCenter {
    +Show(GameEvent gameEvent) void
    +Resolve(Guid eventId, int choiceIndex) void
    +Announce(string title, string message) void
    +PendingDecisions() List~GameEvent~
  }

  NotificationCenter ..> GameEvent : presents
  GameEvent *-- EventChoice
  EventChoice *-- EventEffect : selected only
  GameEvent *-- EventEffect : automatic
```

### Effect targets

```mermaid
classDiagram
  direction TB
  class EventEffect {
    +EffectTarget Target
    +Guid? TargetId
    +AgeGroup? Age
    +Gender? Gender
    +float Amount
    +int DurationWeeks
    +Matches(DemographicGroup group) bool
  }

  class EffectTarget {
    <<enumeration>>
    ChapterQuality
    ResearchPoints
    MarketingProductivity
    AllSales
    NewFans
    AskingPrice
    LoanInterest
    IllnessShare
    Stress
    Relation
    SeriesFans
    ProductionPause
  }

  EventEffect --> EffectTarget
```

### Timed effects

```mermaid
classDiagram
  direction TB
  class ActiveEvent {
    +Guid Id
    +Guid? OwnerId
    +EventEffect Effect
    +int StartWeek
    +IsActive(int week) bool
  }

  class ActiveEventBook {
    +List~ActiveEvent~ Active
    +AddOrReplace(ActiveEvent incoming) void
    +ExpireBefore(int week) void
    +Matching(EffectTarget target, Guid? id, int week) List~ActiveEvent~
    +HasIncreasedRisk(Guid mangaId, int week) bool
  }

  ActiveEventBook o-- ActiveEvent
  ActiveEvent --> EventEffect : uses
```

**[Replacement rule](../Events.md#replacing-active-effects).** For staff and project events, `OwnerId` identifies the employee or research project. `Effect.TargetId` identifies what receives the modifier. For both sources of editor events, use the editor’s employee ID as the owner and the affected manga ID as the target. Capture this pairing when the effect starts.

On replacement, remove the prior modifier from its original target, invalidate its expiry and register the new event ID with a fresh start week. Use the calendar’s `WorkKey` to identify the owner, expiry task and event occurrence. Ignore stale expirations and replayed event IDs. Preserve the current event and resolution order across saves. Test a change of title, both directions of a sign change and identical repeats.

**Other timers.** Leave `OwnerId` empty for effects outside this limit. Store one active entry per timed effect. A refusal in week W targets the manga from W+1 through W+4. The pandemic has one global entry for the first 24 weeks of 2021. Query both scopes with a logical OR. Their independent expirations prevent one timer from clearing the other. Use due expirations and reuse the global result within the weekly batch.

### World events

```mermaid
classDiagram
  direction TB
  class WorldEventService {
    +YearEnd(int year, EconomySetting economy, Random rng) List~ActiveEvent~
    +MarketRoll(int roll)$ MarketOutcome
    +ReadershipRoll(Random rng) EventEffect?
    +HistoricalFor(int year) List~HistoricalEvent~
  }

  class HistoricalEvent {
    +int Year
    +string Moment
    +List~EventEffect~ Effects
  }

  class MarketOutcome {
    <<enumeration>>
    Boom
    Recession
    Neither
  }

  WorldEventService ..> ActiveEvent : schedules
  WorldEventService ..> HistoricalEvent : reads
  WorldEventService --> MarketOutcome
  HistoricalEvent *-- EventEffect
```

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `Manga` | Manga | Which outcomes a series can roll |
| `Mangaka` | [Mangaka](Mangaka.md) | Current stress and mandatory hiatus state |
| `AgeGroup`, `Gender`, `DemographicGroup` | [Fans](Fans.md) | Match all affected groups without storing separate copies of a readership effect |
| `EconomySetting` | Game Modes | Historical timeline or Dynamic market roll |

All IDs are `Guid` (`System.Guid`).

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `TriggerChance()` | Running player title 2% per usable tick. Weekly research project 2%, editor and marketer 0.5% each. |
| `RollPositive()` | After a successful weekly roll, roll once per independent editor, research project or marketer event. [7B](../Events.md#independent-staff-and-project-outcomes) uses 1–50 positive and 51–100 negative. Skip this draw for series outcomes, including eureka and slump. Preserve the result across reloads. |
| `HasRoom()` | Stop at three successes shared across tick and weekly calls. Commit immediately, save the counter and skip duplicate prompts. Exclude scripted, mandatory, monthly and year-end triggers. |
| `MonthlyBreakCheck()` | One check per eligible player mangaka at month end. A request targets their active series. Never include it in the weekly limit. |
| `BreakChance()` | Below 70 → 0%, 70 to below 80 → 15%, 80 to below 90 → 30%, 90 to below 100 → 50%, 100 → 100%. Use one band and skip random draws for 0% and 100%. |
| `Weight()` | Series outcome weights total 75. Writer’s block 20, illness for 1, 2 or 4 weeks 15 / 7 / 3, editor eureka 15 and slump 15. |
| `EligibleOutcomes()` | Remove ineligible outcomes and renormalize the rest |
| `ApplyIllnessRisk()` | Double only the eligible illness share up to 100%. Preserve the relative weights within each group. All six series outcomes give ⅓ normally and ⅔ when increased. The 2% trigger stays fixed. |
| `HasIncreasedRisk()` | True if a targeted refusal or the global pandemic effect is active. Overlaps count once at 2×. |
| `EventEffect.Matches()` | Apply every specified filter. Age alone matches two groups, gender alone four, both together one. Fans adds the effect once to the matching groups’ new fans. |
| `ActiveEventBook.AddOrReplace()` | A new staff or project event replaces the current entry for that owner, regardless of sign or target. Restart the full duration. Never restore the discarded effect. Other timers remain independent. |
| `ActiveEvent.IsActive()` | StartWeek ≤ week < StartWeek + Effect.DurationWeeks. Read the target, audience and amount from the shared effect. |
| Break request | Approve: release and income slip a week, −2% series fans, break recovery, +5 relation. Refuse: +5 stress, −10 relation |
| Writer's block | Production pauses 2 weeks at −10 stress per week; release slips; title stays Ongoing; postponement payment rules apply |
| Illness | Pauses 1 / 2 / 4 weeks at −10 stress per week; −2 / 4 / 8% series fans; the contract continues |
| Staff and project events | Editor eureka +10%, slump −10% quality on one title; research inspiration +15%, dead zone −15% RP; marketing high +2.5%, slump −5% productivity; all for four weeks |
| `MarketRoll()` | Dynamic only, 1–100 at year end: 1–5 boom (+10% sales, 6 months), 6–10 recession (−10%, 6 months), else nothing |
| `ReadershipRoll()` | Dynamic only. On 1–15 out of 100 select one eligible event uniformly (30 when all qualify). Skip the draw if none qualify. Research ±10%, age or gender ±10% new fans, age and gender ±15%. Apply January–June. |
| `HistoricalFor()` | 1991 −15% sales, −10% asking prices; 1995 +10% sales, teen boys +10% fans; 1997 −5% sales, +2 interest; 1999 +10% RP; 2008 −10% sales, +2 interest; 2012 adults +10% fans; 2020 +15% sales, illness doubled for six months |
| `YearEnd()` | After annual calculations, schedule next January’s effects only when another playable year exists. Skip December 2029. Historical and Dynamic economies never stack. Each [historical effect](../Events.md#historical-timeline) has its own duration. Pandemic sales last 48 weeks and illness risk lasts 24. |
| `NotificationCenter.Show()` | For a decision, pause and show the choices. Apply only the selected effects on resolution. For an automatic event, dispatch AutomaticEffects once to their owners and announce the result without creating a choice. Plain notices carry no effects. |

---

## Relation diagram

How Events connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Events"]
    direction TB
    MAN["<b>Manga</b><br/>active series"]
    MK["<b>Mangaka</b><br/>monthly stress and burnout"]
    EMP["<b>Employees</b><br/>editors and marketers"]
    RES["<b>Research</b><br/>active projects"]
    GM["<b>Game Modes</b><br/>economy setting"]
    CAL["<b>Calendar</b><br/>tick and weekly rolls, monthly checks,<br/>year-end effects"]
    NOTE["<b>Contracts</b>, <b>Finances</b>, <b>Trends</b><br/>notifications to show"]
  end

  E(["<b>Events</b>"])

  subgraph OUT["Reads from Events"]
    direction TB
    MANO["<b>Manga</b><br/>production pauses"]
    MKO["<b>Mangaka</b><br/>break recovery stress"]
    CQ["<b>Chapter Quality</b><br/>editor eureka and slump"]
    FAN["<b>Fans</b><br/>readership events, fan losses"]
    SAL["<b>Sales</b><br/>economy factor"]
    RESO["<b>Research</b><br/>RP changes"]
    MKT["<b>Marketing</b><br/>productivity changes"]
    FIN["<b>Finances</b><br/>loan interest changes"]
    CON["<b>Contracts</b><br/>asking prices, postponements"]
    REL["<b>Relationships</b><br/>break granted or refused"]
  end

  MAN --> E
  MK --> E
  EMP --> E
  RES --> E
  GM --> E
  CAL --> E
  NOTE --> E
  E --> MANO
  E --> MKO
  E --> CQ
  E --> FAN
  E --> SAL
  E --> RESO
  E --> MKT
  E --> FIN
  E --> CON
  E --> REL

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#be123c,stroke:#881337,color:#ffffff
  class GM,CAL setup
  class MK,EMP,MKO,REL people
  class MAN,NOTE,MANO,CQ,CON pub
  class FAN,SAL,MKT aud
  class RES,RESO,FIN co
  class E core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Manga / Employees / Research → Events | Series roll each tick. Staff and research roll at week end while slots remain. |
| Mangaka → Events | At month end use the current stress of each eligible mangaka and respect mandatory burnout |
| Game Modes → Events | Historical or Dynamic economy for the whole Campaign |
| Calendar → Events | Series ticks, weekly staff and project rolls, monthly break checks and annual scheduling for the next playable year |
| Contracts / Finances / Trends → Events | Bids, bankruptcy warnings and trend reminders use the event window |
| Events → Manga | Writer's block, illness and approved breaks pause production; the title stays Ongoing |
| Events → Mangaka | One weekly rate. Mandatory burnout −7 takes priority over −10 from an approved break, illness or writer’s block. A refused break adds 5 stress once. |
| Events → Chapter Quality | Editor eureka and slump change one title's quality by ±10% for four weeks |
| Events → Fans | Readership boosts and problems; break and illness fan losses |
| Events → Sales | Booms, recessions and historical sales changes |
| Events → Research / Marketing | RP and marketing productivity changes for four weeks or the event's length |
| Events → Finances | Temporary loan interest changes |
| Events → Contracts | Asking price changes; paused weeks follow the postponement payment rules |
| Events → Relationships | Granting a break adds 5, refusing costs 10 |
