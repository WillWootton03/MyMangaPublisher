# Game Modes and Tutorial — System Diagrams

**Source document:** [Game Modes and Tutorial](../Game%20Modes%20and%20Tutorial.md)

## What this system does

This system sets up a new game and guides the player through it.

- **New-game setup.**
  - **World:** Dynamic (all generated) or Historical (fictional counterparts at their real times).
  - **Economy:** Dynamic (random booms and recessions) or Historical (scheduled events). It is chosen separately from the world.
  - **Rivals:** 10–200.
  - **Company:** a name, a logo and two specialty genres, then three starting topics.
  - **Difficulty:** Easy, Normal, Hard or Custom.

  You start at prestige 1 in your uncle's office with one manual team and no staff, then pick one of three editors.
- **Difficulty** changes:
  - the uncle's starting loan and payoff gift
  - bank interest, loan slots and loan base
  - research output, work stress gained and skill XP
  - contract and rent costs
  - copies sold and new fans
  - the bailout's rate and term
- **The uncle's loan** is 0% for 10 years on every difficulty.
- **Tutorial.** 22 missions in three stages: learn the basics (1–15, one at a time), get on your feet (16–18) and grow the company (19–22).
  - It includes guided one-shot negotiations, an $11,000 gift after the first one-shot and a scripted Superhero pitch that teaches research.
  - The [qualifying Mission 10 one-shot](../Contracts.md#tutorial-serialization-hold) reserves its mangaka. Show the invitation the week after both Superhero research and qualification. For sales alone, wait for month close.
  - It ends when every mission is done, the player fails the research setup, or the 1990s begin.
- **Demo.** The tutorial is mandatory, on Normal with a Dynamic world and 10–200 rivals. Genres are locked to Shonen and Kodomo, and marketing is off.
- **Achievements.** Seven, tracked automatically. None blocks progress.

---

## Simulation and performance

[Calendar and Simulation](../Calendar%20and%20Simulation.md#period-processors) owns timing. Game Modes listens for completed actions and scheduled notifications.

| Trigger | Work and exclusions |
| --- | --- |
| Setup or load | Validate new choices through [Settings](../Settings.md#world-size-and-publisher-capacity). On load, restore choices, objective credit, reservations and pending jobs without rerolling or repaying. |
| Gameplay action | Notify only objectives and achievements affected by the change. Keep early credit where the [mission rules](../Game%20Modes%20and%20Tutorial.md#stage-progression) allow it. Ignore repeated completion events. |
| WeeklyProcessor | Deliver the scripted pitch and the later catalog invitation by title ID on their respective due weeks. Recheck eligibility once. Hold the scripted setup until research starts. The invitation itself does not pause research. |
| MonthlyProcessor | Use the closed [report](../Calendar%20and%20Simulation.md#reports) for operating profit and the market share streak. Mission 15 needs a separate report-open event. |
| YearEndProcessor | Apply December results first. End an unfinished tutorial at the 1990 boundary. Keep Campaign completion and tutorial completion separate. |

**[Performance and correctness](../Performance.md#period-dispatch-trace).** Count matching objectives checked, completion events, prompts, active reservations and duplicate events skipped. A quiet week should scan no mission catalog or character roster. Replay across December week 4, a reload during Mission 12 and another after Mission 14. Expect one gift, one reservation for a qualifying title and one next-week invitation. Reopening a report must leave the monthly streak unchanged.

## Class diagram

### New-game setup

```mermaid
classDiagram
  direction TB
  class NewGameSetup {
    +GameSettings Settings
    +string CompanyName
    +Guid LogoId
    +Genre MainGenre
    +Genre SecondaryGenre
    +List~Topic~ StartingTopics
    +bool TutorialEnabled
    +bool IsDemo
    +ValidateCompany() List~string~
    +SuggestTopics(Random rng) List~Topic~
  }
  class CampaignFactory {
    +CreateCampaign(NewGameSetup setup, Random rng) Campaign
    +CreateDemo(Random rng) Campaign
    -CreatePlayerPublisher(NewGameSetup setup) Guid
  }
  CampaignFactory ..> NewGameSetup : reads
  CampaignFactory ..> EditorFactory : requests starting trio
  NewGameSetup --> GameSettings
  GameSettings --> CampaignSetup
  GameSettings ..> SettingsValidator
```

| Responsibility | Source and behavior |
| --- | --- |
| World and difficulty | [Settings](../Settings.md#difficulty-presets) owns the saved setup, presets, overrides and validation. Read world, economy, rivals and dates through `GameSettings.Setup`. Read costs, rent, sales, fans, loan terms, research output, work stress and skill XP independently. |
| Starting knowledge | Enforce distinct specialties. [Research](../Research.md#starting-knowledge) defines the three topic choices and the neutral fallback. Reserve Superhero during the tutorial. Set knowledge before [starting fans](../Fans.md#starting-topic-distribution). |
| Starting staff | Call `EditorFactory.CreateStartingTrio()` once, using the [starting editor rules](../Editors.md#campaign-start). Protect all three while the rivals hire immediately. Employ the player’s choice and return the other two to the pool. Start with [one manual team](../Teams.md#tutorial-and-demo). |
| Demo | [Apply the demo locks](../Game%20Modes%20and%20Tutorial.md#tutorial-and-demo) before generation. Normal, Dynamic world, 10–200 rivals, Shonen and Kodomo, Fantasy, Mecha and Monster / Kaiju. Superhero is the only researchable topic. Per-chapter contracts require Business research. Marketing is disabled. |

### Campaign and setup choices

```mermaid
classDiagram
  direction TB
  class Campaign {
    +Guid Id
    +NewGameSetup Setup
    +Guid PlayerPublisherId
    +TutorialState Tutorial
    +AchievementTracker Achievements
    +bool IsOver
  }
  class Difficulty {
    <<enumeration>>
    Easy
    Normal
    Hard
    Custom
  }
  class WorldSetting {
    <<enumeration>>
    Dynamic
    Historical
  }
  class EconomySetting {
    <<enumeration>>
    Dynamic
    Historical
  }
  Campaign *-- TutorialState
  Campaign *-- AchievementTracker
  Campaign --> NewGameSetup
  NewGameSetup --> GameSettings
  GameSettings --> Difficulty
  GameSettings --> CampaignSetup
  CampaignSetup --> WorldSetting
  CampaignSetup --> EconomySetting
```

The three choice enums live here. [Settings](../Settings.md#campaign-and-calendar) stores the selections. The [tutorial](../Game%20Modes%20and%20Tutorial.md#tutorial-and-demo) defaults on until first completion, then off. The demo always enables it. Starting loan terms and payoff are defined by [Finances](../Finances%20and%20Economy.md#lifelines).

### Tutorial progression

```mermaid
classDiagram
  direction TB
  class MissionCatalog {
    +Get(int number) Mission
    +ForStage(int stage) List~Mission~
  }
  class Mission {
    +int Number
    +int Stage
    +string Description
    +List~MissionStep~ Steps
  }
  class MissionStep {
    +int StepId
    +string Description
  }
  class TutorialState {
    +HashSet~int~ CompletedMissions
    +Dictionary~int, StepSet~ CompletedSteps
    +Guid? FirstOneShotId
    +Guid? SuperheroOneShotId
    +TutorialStatus Status
    +CurrentStage() int
    +IsUnlocked(int mission) bool
    +CreditStep(int mission, int step) void
    +Complete(int mission) void
    +Fail() void
    +CheckEnd(int year) bool
  }
  class TutorialStatus {
    <<enumeration>>
    Inactive
    Active
    Completed
    Failed
    TimedOut
  }
  TutorialState ..> MissionCatalog : reads
  TutorialState --> TutorialStatus
  MissionCatalog o-- Mission
  Mission *-- MissionStep
```

Keep definitions read-only. Save each Campaign’s completed mission numbers and credited step IDs by mission (`StepSet`). Store title IDs only once assigned. [Stage 1](../Game%20Modes%20and%20Tutorial.md#stage-progression) is sequential. Stages 2 and 3 are gated checklists. Optional improvements never block progress.

- Credit the [starting office](../Offices.md#starting-layout) if functional. Check required room items with the [room checklist](../Offices.md#rooms). Require the kitchen before the dining hall.
- Mission 15 requires a fresh view of the latest report while active. Mission 16 needs [positive operating profit](../Finances%20and%20Economy.md#monthly-operating-profit). Mission 17 recognizes the original Superhero release even if already published. Mission 18 reads starting-loan repayment independently of the gift.
- Keep all [five Mission 21 steps](../Game%20Modes%20and%20Tutorial.md#mission-21--start-a-serialized-manga) eligible for early credit. Record actual overlap of two active titles, including the per-chapter series. An unrelated pair never qualifies.

### Scripted missions

```mermaid
classDiagram
  direction TB
  class TutorialDirector {
    +OnFirstOneShotPublished(Guid titleId) void
    +StartScriptedSuperheroPitch() void
    +HoldClockForSetup() void
    +OfferGuaranteedResearcher() void
    +OnSuperheroResearched(int week) void
    +CheckRoomObjective(RoomType room) List~MissionStep~
  }
  TutorialDirector --> TutorialState : credits
  TutorialDirector ..> DirectNegotiation : requests guidance
  TutorialDirector ..> OneShotCatalog : reserves and schedules
```

```mermaid
flowchart TB
  A["Mission 10 · first one-shot and $11,000 gift"] --> B{"Qualifies for serialization?"}
  B -->|Yes| C["Hold the original mangaka"]
  B -->|No| D["Next week · Mission 11 Superhero pitch"]
  C --> D
  D --> E["Pause for signing, room and Research 50 hire"]
  E --> F["Start research · resume clock with 2× progress"]
  F --> H["Mission 14 complete · start four-week production"]
  H -->|Reserved title only| I["Week after both conditions · invite once"]
  I --> J["Enable Negotiate now when Per chapter contracts unlocks"]
```

| Trigger | Action |
| --- | --- |
| Missions 9 and 11 | [Contracts](../Contracts.md#acceptance-score) owns `DirectNegotiation.GuidedOffer()`. Guide the third attempt or intervene earlier before a −100 walk-away. Lock a 100-point offer, disable Decline and await Accept. No fourth attempt. |
| Mission 10 | Commit [the gift and mission](../Game%20Modes%20and%20Tutorial.md#first-one-shot-gift) together once through the ledger. Reserve only a [qualifying original mangaka](../Contracts.md#tutorial-serialization-hold) with the catalog. |
| Missions 11–14 | [Pitch first](../Game%20Modes%20and%20Tutorial.md#scripted-superhero-pitch). Pause both clock and deadline through signing, room construction and researcher placement. Start the 100 RP project with two weeks remaining. Only this topic receives double progress. |
| Mission 14 completed | [Schedule the original invitation](../Game%20Modes%20and%20Tutorial.md#first-tutorial-serialization-invitation) for the week after both Mission 14 and qualification. Keep the invitation and hiring reservation through [per-chapter research](../Research.md#per-chapter-contract-research). No automatic signing. Contracts owns the reservation and its cleanup. |

### Achievements

```mermaid
classDiagram
  direction TB
  class AchievementTracker {
    +HashSet~AchievementType~ Earned
    +int MarketShareStreakMonths
    +OnMonthClosed(MonthlyReportView report) void
    +Earn(AchievementType achievement) void
  }
  class AchievementType {
    <<enumeration>>
    Dominate
    Wealth
    Prestige
    PrestigiousManga
    PrestigiousMangaka
    AwardWinner
    TutorialComplete
  }
  AchievementTracker --> AchievementType
  AchievementTracker ..> MonthlyReportView : reads once
```

[Achievement conditions](../Game%20Modes%20and%20Tutorial.md#achievements) are independent of story and tutorial progression. Use the [12-week sales share](../Sales.md#where-the-figures-go) at each monthly close. A lead advances the streak once. Reset it if there is no lead, including an empty 12-week market. Award Dominate after 12 consecutive qualifying months. Evaluate the other six achievements from their owning systems’ events, including roster and skill changes for the five signed mangaka at 80+.

## Relation diagram

How Game Modes and Tutorial connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Game Modes"]
    direction TB
    SET["<b>Settings</b><br/>difficulty presets, custom ranges"]
    FIN["<b>Finances</b><br/>monthly profit, loan repaid, bankruptcy"]
    OFF["<b>Offices</b><br/>rooms built, office moved"]
    MAN["<b>Manga</b><br/>one-shots published, finished series"]
    FAN["<b>Fans</b><br/>publisher fans"]
    PRE["<b>Prestige</b><br/>current tier"]
    SAL["<b>Sales</b><br/>market share"]
    AW["<b>Awards</b><br/>award wins"]
    CAL["<b>Calendar</b><br/>reports opened, 1990s start"]
  end

  G(["<b>Game Modes and Tutorial</b>"])

  subgraph OUT["Reads from Game Modes"]
    direction TB
    PUB["<b>Publishers</b><br/>rival count, world setting"]
    FANO["<b>Fans</b><br/>specialty genres, starting fans"]
    RES["<b>Research</b><br/>starting knowledge, Superhero project"]
    ED["<b>Editors</b><br/>starting trio, scripted pitch"]
    CON["<b>Contracts</b><br/>guided offers, cost multiplier"]
    FINO["<b>Finances</b><br/>starting loan, rates, slots, gift"]
    EVT["<b>Events</b><br/>economy setting"]
    TR["<b>Trends</b><br/>world setting"]
    OFFO["<b>Offices</b><br/>starting layout"]
    SALO["<b>Sales</b><br/>difficulty multiplier"]
  end

  HIRE["Employees · hires and placement"] --> G
  RESEARCHED["Research · topic and contract unlocks"] --> G
  SIGN["Contracts · signed terms and availability"] --> G
  G --> TEAM["Teams · manual starting team"]
  G --> MKT["Marketing · demo lock"]
  G --> STAFF["Employees · guaranteed researcher"]
  SET --> G
  FIN --> G
  OFF --> G
  MAN --> G
  FAN --> G
  PRE --> G
  SAL --> G
  AW --> G
  CAL --> G
  G --> PUB
  G --> FANO
  G --> RES
  G --> ED
  G --> CON
  G --> FINO
  G --> EVT
  G --> TR
  G --> OFFO
  SET --> SALO
  SET --> FANO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#64748b,stroke:#334155,color:#ffffff
  class SET,CAL setup
  class ED,HIRE,STAFF,TEAM people
  class MAN,CON,SIGN pub
  class FAN,SAL,FANO,TR,SALO,MKT aud
  class FIN,OFF,RES,FINO,OFFO,RESEARCHED co
  class PRE,AW,PUB,EVT comp
  class G core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| [Settings](../Settings.md#difficulty-presets) → Game Modes | Saved setup, validated presets and Custom settings |
| [Finances](../Finances%20and%20Economy.md), [Offices](../Offices.md), [Manga](../Manga.md) and [Fans](../Fans.md) → Game Modes | Profit, payoff, relocation, publication and audience changes. |
| [Prestige](../Prestige%20and%20Progression.md), [Sales](../Sales.md), [Awards](../Awards.md) and [Calendar](../Calendar%20and%20Simulation.md) → Game Modes | Confirmed year-end tier changes, market share, award wins, report views and tutorial cutoff. |
| Game Modes → [Publishers](../Publishers.md#ai-publishers) | Rival count and staffing focus. Demo uses each non-Shonen genre once. |
| Game Modes → [Fans](../Fans.md#publisher-fans) | Player main +10% sales, +15% gains, +10% genre XP for editor and mangaka. Secondary +5% sales and gains. Start at zero fans by default. |
| Game Modes → [Research](../Research.md#starting-knowledge) | Starting genres and topics; the double-speed Superhero project |
| Game Modes → [Editors](../Editors.md#campaign-start) | The choice of three starting editors; the scripted Superhero pitch |
| [Employees](../Employees.md#hiring-firing-and-poaching), [Research](../Research.md#researchers) and [Contracts](../Contracts.md#contract-types) → Game Modes | Hires, researcher placement, completed projects and signed contracts trigger the relevant objectives. |
| Game Modes → [Contracts](../Contracts.md#tutorial-serialization-hold) | Request guided offers for Missions 9 and 11 and reserve the original qualifying mangaka through the scripted sequence. |
| Game Modes → [Teams](../Teams.md#tutorial-and-demo), [Employees](../Employees.md) and [Marketing](../Marketing.md) | Manual team with no meeting requirement, guaranteed researcher in Mission 13 and marketing disabled in the demo. |
| Game Modes → [Finances](../Finances%20and%20Economy.md#ledger-and-starting-cash) | Starting loan, payoff gift, interest, slots, loan base, bailout terms; the $11,000 gift |
| Game Modes → [Events](../Events.md#world-events) / [Trends](../Trends.md) | Economy and world settings |
| Game Modes → [Offices](../Offices.md#starting-layout) | Furnished or empty starting office; rent multiplier |
| [Settings](../Settings.md#difficulty-presets) → Sales and Fans | Apply separate sales and fan multipliers once. |
