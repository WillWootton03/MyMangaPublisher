# Research — System Diagrams

**Source document:** [Research](../Research.md)

## What this system does

Researchers are employees who produce **research points (RP)**. Each research room holds one team and one project. Teams in different rooms can pool their RP on the same project.

- **Output.** At skill 70, the flat rate is 70 RP per game week before modifiers. Work can finish between step boundaries. [Offices](../Offices.md#research-rooms) provides up to +15% per room.
- **Cost and completion:** a project charges its cash once when it starts and finishes when its RP total is reached. There is no fixed duration.
- **Prestige gates:** some nodes need a prestige level to start. A finished node stays unlocked even if prestige drops.

The [research tree](../Research.md#research-nodes) has six branches.

| Branch | Unlocks |
| --- | --- |
| Genres and topics | New genres and topics; the second-topic option |
| Story arcs | Two unlocks per genre and separate Analysis I–III tracks for the 18 base and genre arcs. Beginning and Conclusion have no Analysis nodes. |
| Office | Upgrade one equipment category at a time, including building fixtures. |
| Business | Market Trend Analysis, loan slots, sizes and terms, interest and contract cost discounts, the four extra contract types and self-publishing |
| Staff | Known-only filters, editor training, Talent Network comparisons, Workload Planning, staff comfort, stress care and recruitment |
| Production | Assistants, Mangaka Health and Creative Support |

Once Market Trend Analysis is unlocked, a room can take on the yearly **Research Market Trends** report: 800 RP that reveals that year's trends. Progress resets each January.

Rivals get every node for their prestige and decade automatically. Marketing channels unlock by decade outside the tree.

---

## Simulation and performance

```mermaid
flowchart TB
  T["WeeklyProcessor · advance within the current step"] --> A["Eligible teams · group by project ID"]
  A --> P["Apply modifiers and pool simultaneous contributions"]
  P --> C["Credit up to remaining RP · split XP basis proportionally"]
  C --> D{"Requirement reached?"}
  D -->|No| W["Keep progress and continue if time remains"]
  W --> X["Check any deadlines due at the same instant"]
  D -->|Yes| F["Complete now · release teams · notify once"]
  F --> X
```

**[Clock and dispatch](../Calendar%20and%20Simulation.md#period-processors).** Cache the rates and next completion of staffed projects. Update the affected batch at a completion, a change to an input or a step boundary. Every eligible researcher contributes at their flat rate for the time worked. Settle the elapsed fraction before changing rates. If a grant arrives directly, check it at once. No full-tree or per-frame staff scans. On load, restore progress, assignments and the clock position, then rebuild rates and completion times.

**[Completion test](../Research.md#immediate-completion).** At 95/100 RP with 100 RP per week, finish 5% into the week. A new assignment starts from that instant. If the last credit lands exactly on the deadline, send the completion first. [Performance checks](../Performance.md#workloads) cover duplicate charges and XP, simultaneous offices, speed changes, pauses and reloads.

## Class diagram

[Tree](#research-tree) · [Knowledge](#publisher-knowledge) · [Projects](#active-projects) · [Annual report](#annual-trend-report) · [System connections](#relation-diagram)

### Research tree

```mermaid
classDiagram
  direction TB
  class ResearchTree {
    +Dictionary~string, ResearchNode~ Nodes
    +Get(string nodeId) ResearchNode
    +Branch(ResearchBranch branch) List~ResearchNode~
    +Available(PublisherResearch state, int prestige, int year) List~ResearchNode~
    +StandardCost(int tier)$ ResearchCost
    +LoadFromData(string json)$ ResearchTree
  }
  class ResearchNode {
    +string Id
    +string DisplayName
    +ResearchBranch Branch
    +int RequiredPrestige
    +Decade? RequiredDecade
    +List~string~ Prerequisites
    +ResearchCost Cost
    +NodeEffect Effect
    +string TrackId
    +int Level
  }
  class ResearchCost {
    +int Rp
    +decimal Cash
  }
  class NodeEffect {
    +EffectType Type
    +float Value
    +string Target
  }
  class ResearchBranch {
    <<enumeration>>
    GenresAndTopics
    StoryArcs
    Office
    Business
    Staff
    Production
  }
  ResearchTree o-- ResearchNode
  ResearchNode --> ResearchBranch
  ResearchNode *-- ResearchCost
  ResearchNode *-- NodeEffect
```

Resolve costs from [node data](../Research.md#cost-and-speed) and campaign settings once. Use the tier default only when there is no explicit cost. Each track level is a distinct node. The track ID groups its levels. Target identifies the relevant genre, topic, arc, equipment category or contract type.

| Branch | EffectType values |
| --- | --- |
| Genres and topics | `UnlockGenre`, `UnlockTopic`, `UnlockSecondaryTopic` |
| Story arcs | `UnlockGenreArc`, `ArcAnalysis` |
| Office | `DecadeEquipment` |
| Business | `UnlockTrendReport`, `LoanSlot`, `LoanTerm`, `LoanSize`, `LoanInterestDiscount`, `ContractCostDiscount`, `UnlockContractType`, `UnlockSelfPublishing` |
| Staff | `KnownGenresOnly`, `KnownTopicsOnly`, `EditorTrainingXp`, `TalentNetworkComparisonChance`, `WorkloadPlanning`, `StaffComfortMood`, `StressCareReduction`, `RecruitmentLimit`, `MinimumSkillFilter`, `TraitFilter` |
| Production | `AssistantsPoints`, `MangakaHealthStress`, `CreativeSupportInspiration`, `UnlockWeeklyPreset` |

### Publisher knowledge

```mermaid
classDiagram
  direction TB
  class PublisherResearch {
    +Guid PublisherId
    +HashSet~string~ Completed
    +Dictionary~Guid, ResearchProject~ Active
    +PublisherKnowledge Knowledge
    +IsCompleted(string nodeId) bool
    +LevelOf(string trackId) int
    +CanStart(ResearchNode node, int prestige, int year) bool
    +Complete(ResearchNode node) void
    +UnlockAllFor(int prestige, int year, ResearchTree tree) void
  }
  class PublisherKnowledge {
    +IsKnown(Genre genre) bool
    +IsKnown(Topic topic) bool
    +KnownGenresOnly() bool
    +KnownTopicsOnly() bool
    +SecondaryTopicAllowed() bool
    +SetStartingKnowledge(Genre main, Genre secondary, List~Topic~ topics) void
  }
  PublisherResearch *-- PublisherKnowledge : view of completed IDs
```

Use one completed-ID set for starting knowledge, permanent research and rival unlocks. `PublisherKnowledge` reads that set through stable node IDs. `SetStartingKnowledge()` seeds it once before [Fans](../Fans.md#starting-topic-distribution) generates groups. No parallel lists or saved unlock flags. Read levels through `PublisherResearch.LevelOf()`.

### Active projects

```mermaid
classDiagram
  direction TB
  class ResearchService {
    +StartProject(ResearchNode node, List~Guid~ roomIds) UnlockProject
    +Assign(ResearchTeam team, Guid? projectId) void
    +WeeklyRate(Employee researcher, Room room) double
    +AdvanceResearch(PublisherResearch state, double elapsedWeeks) void
    +CreditBatch(ResearchProject project, List~Contribution~ batch) void
  }
  class ResearchTeam {
    +Guid RoomId
    +EligibleResearchers() List~Guid~
    +Guid? ProjectId
  }
  class ResearchProject {
    <<abstract>>
    +Guid Id
    +double AccumulatedRp
    +Requirement() double
    +AddRp(double amount) bool
    +EstimateWeeks(double weeklyRp) double?
  }
  class UnlockProject {
    +string NodeId
  }
  class Contribution {
    <<struct>>
    +Guid EmployeeId
    +double OfferedRp
  }
  ResearchService ..> ResearchTeam : eligible staff
  ResearchService ..> ResearchProject : one batch per project
  ResearchService ..> Contribution : transient
  ResearchProject <|-- UnlockProject
```

- **Ownership.** Each publisher owns its active projects. Only the team stores the project assignment. Group teams by their current project GUID when assignments change. Derive team membership from the [assigned employees and workstations](../Offices.md#workstation-assignments). Rebuild groupings on load. Skip idle, unstaffed or ineligible inputs.
- **Progress.** `UnlockProject.Requirement()` reads `ResearchTree.Get(NodeId).Cost.Rp`. At a positive rate, estimate remaining time from remaining RP and assumed weekly output. With zero output there is no estimate. No stored duration, duplicate requirement or separate project timer.
- **Credit.** For [16A](../Research.md#final-contribution-and-xp), use one shared factor for simultaneous offers. With 6 RP remaining, 8 and 4 offered RP earn 4 and 2 credited RP. Pass those amounts to Employees for 0.4 and 0.2 base XP. Reuse the contribution buffer. Apply the project total once. `AddRp()` caps progress and reports completion immediately.
- **Handoff.** Commit the result once, clear assignments and notify each waiting opportunity by unlock ID. [Editors](Editors.md#class-diagram) checks pitch deadlines. [Contracts](../Contracts.md#serialization-research-window) enables **Negotiate now** immediately when eligible. A tutorial completion triggers [the scripted sequence](../Game%20Modes%20and%20Tutorial.md#scripted-superhero-pitch). Multiple invitations can depend on the same node.

### Annual trend report

```mermaid
classDiagram
  direction TB
  class ResearchService {
    +StartTrendReport(int year, List~Guid~ roomIds) TrendReport
    +ResetForYear(int year) void
  }
  class TrendReport {
    +int Year
    +Requirement() double
  }
  ResearchProject <|-- TrendReport
  ResearchService ..> TrendReport : starts or joins
  ResearchService ..> Trends : reveals existing pair
```

The [annual room action](../Research.md#annual-market-trend-research) uses the same active project collection, team slot, contribution rules and completion checks as an unlock. Its requirement comes from the annual report setting. Keep the report year with its progress. Check [Trends](../Trends.md#current-design) for visibility before starting another. Clear unfinished work and its assignments at rollover. Trends resets visibility. The permanent Business unlock remains.

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `Genre`, `Topic` | Manga | Known genres and topics |
| `Decade` | Marketing | Decade equipment and tier timing |
| `Employee` | [Employees](Employees.md#class-diagram) | Research rating, mood productivity and XP from credited contributions |
| `Room` | [Offices](Offices.md#class-diagram) | Workstations, team location and room multiplier |

Publisher, team room, employee and active project references use GUIDs. Research node and track IDs are stable strings, such as `TournamentAnalysisII` and `TournamentAnalysis`. Use the same node IDs in equipment requirements.

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `WeeklyRate()` | Base output is Research skill × 1 RP per game week. Factor in employee productivity and the room multiplier. Apply [shared modifiers](../Research.md#immediate-completion) once and scale to elapsed game time. |
| `Room.ResearchMultiplier()` | [Offices](Offices.md#class-diagram) supplies 1.00–1.15 before pooling. Each of the first two reference bookshelves adds 5% and the second complete workstation adds 5%, even if vacant. |
| `StandardCost()` | Tier 1: 200 RP, $10,000; 2: 500, $25,000; 3: 900, $50,000; 4: 1,400, $100,000; 5: 2,000, $200,000. A topic is 100 RP, a genre 200 RP; explicit node costs override |
| `StartProject()` | Validate room slots and gates, then charge once for the new project across all participating rooms. A paused project keeps its progress. |
| `ResearchProject.AddRp()` | Check against the current requirement immediately after every pooled credit. Reaching the threshold completes the project once. |
| Scripted progress | Derive 2× for the active Superhero lesson from tutorial state. Use 1× otherwise, including the contract project. |
| `CanStart()` | Check prestige, decade, prerequisites and special availability such as the first published one-shot. Reject completed nodes and join an existing project without charging again. A prestige drop leaves running and completed research intact. |
| Story arc nodes | First genre arc: 150 RP + $7,500; second: 300 RP + $15,000. Analysis I / II / III: 200 / 400 / 800 RP at prestige 1 / 2 / 3. 18 tracks, 54 nodes |
| Business nodes | Market Trend Analysis 200 RP + $25,000; Loan Slots I–III; two- and five-year loans; Loan Size I–III; interest and contract cost I–V (−5% of the locked bank rate before events, −2% contract cost each); per-chapter 200 RP + $10,000 after the first one-shot; per-arc 500 RP + $25,000; salary 900 RP; whole manga 1,400 RP |
| Staff I–V | Editor training +5% XP. [Talent Network](../Editors.md#talent-network) adds 10 percentage points per level for a second mangaka comparison (50% cap, testing). Workload Planning reduces editor and marketer output and stress penalties by 10% per level. Staff comfort +2 mood and Stress care −5% stress gain per level. |
| Production I–V | Assistants +3% mangaka points, Mangaka health −5% mangaka stress gain and Creative support +2 inspiration per level. |
| Production presets | Unlock each split separately. Full Production and Break are available from the start. |
| Recruitment | Recruitment I / II / III raise postings to 20 / 30 / 50 candidates (in order); minimum skill filter at prestige 2, trait filter at prestige 3 |
| `TrendReport` | Needs Market Trend Analysis; 800 RP per publisher per year from normal team output, no cash; reveals both trends; progress expires at the year boundary |
| `SetStartingKnowledge()` | [Two genres and three distinct topics](../Research.md#starting-knowledge), with the neutral fallback or demo’s fixed topics. Keep Superhero locked for the tutorial. |
| `UnlockAllFor()` | Rivals instantly unlock every node for their prestige and every decade node when the decade changes |

---

## Relation diagram

### Inputs and project timing

```mermaid
flowchart LR
  C["Calendar · elapsed time, year and decade"] --> R(["Research"])
  E["Employees · skill, availability and mood"] --> R
  O["Offices · room readiness and RP multiplier"] --> R
  S["Settings · difficulty and costs"] --> R
  V["Events · project and world effects"] --> R
  F["Finances · charge once"] <--> R
  P["Prestige · access to new nodes"] --> R
  G["Game Modes · starting choices and tutorial"] --> R
  M["Manga · first one-shot published"] --> R
  R --> X["Employees · credited RP for XP"]
  R <--> D["Editors and Contracts · deadlines and unlocks"]
  R --> T["Trends · reveal annual report"]
  R --> A["Tutorial · project completed"]
```

### Knowledge and upgrades

```mermaid
flowchart LR
  R(["Research"]) --> F["Fans · starting topics"]
  R --> P["Publishers · automatic rival unlocks"]
  R --> E["Editors · known content, Talent Network and workload"]
  R --> M["Marketing · Workload Planning"]
  R --> C["Contracts · types and discounts"]
  R --> PUBFORMAT["Manga · self-publishing"]
  R --> O["Offices · equipment by category"]
  R --> A["Story Arcs · genre arcs and analysis"]
  R --> L["Finances · loan upgrades"]
  R --> S["Employees · recruitment, comfort, stress and training"]
  R --> K["Mangaka · health and creative support"]
  R --> Q["Chapter Quality · Assistants"]
  R --> B["Manga · secondary topic"]
```

| Connection | What passes between them |
| --- | --- |
| Employees → Research | Each researcher's Research skill and mood-scaled productivity |
| Offices → Research | One team per functional research room; bookshelves and extra workstations add up to +15% RP |
| Prestige → Research | Prestige-gated nodes; drops never remove finished research |
| Finances ↔ Research | Reserve a valid room slot and charge once when a permanent project starts. Annual reports cost no cash. |
| Editors ↔ Research | Editors tracks each pitch deadline. Check current knowledge for all required topics (2 weeks) and the genre (4 weeks) after due credits. |
| Events → Research | Apply the active project modifier (+15% inspiration or −15% dead zone for four weeks). [A new project effect replaces the old one](../Events.md#replacing-active-effects). Apply an eligible world RP modifier separately. |
| Game Modes → Research | Starting genres and topics; the tutorial's Superhero topic gets double progress |
| Calendar → Research | Elapsed game time within ten production steps per week, year reset and decade eligibility. Resolve a credit before a simultaneous expiry. |
| Settings → Research | [Difficulty](../Settings.md#difficulty-presets) changes output once. Cash and RP costs use campaign settings. |
| Manga → Research | The first published one-shot makes the per-chapter project available. |
| Research → Game Modes | Notify the tutorial of Superhero completion immediately. Its [first invitation](../Game%20Modes%20and%20Tutorial.md#first-tutorial-serialization-invitation) follows the week after both research and title qualification. |
| Research → Fans | Seed [starting groups](../Fans.md#starting-topic-distribution) after setting starting knowledge. Later research leaves those groups intact. |
| Research → Publishers | [Rivals](../Publishers.md#ai-publishers) get eligible automatic unlocks without researchers or room simulation. |
| Research → Marketing | [Workload Planning](../Marketing.md#marketer-overload) reduces output and stress penalties. Marketing channels still unlock by decade. |
| Research → Editors | Known genres and topics, known-only filters, secondary-topic permission, Talent Network and Workload Planning. |
| Research → Contracts | Per-chapter, per-arc, salary and whole-manga unlocks and Contract costs discounts. Notify Contracts of the per-chapter unlock before [serialization expiry](../Contracts.md#serialization-research-window). |
| Research → Manga | [Self-publishing](../Sales.md#publication-format) becomes available after the prestige 2 Business project. Magazine is available at the start. |
| Research → Story Arcs | Genre arc unlocks and Analysis I–III length hints |
| Research → Trends | The completed report reveals the year's two trends |
| Research → Finances | Loan slots, sizes, terms and interest discounts |
| Research → Offices | Unlock equipment by decade and category, including fixtures. Match the asset’s string node ID. |
| Research → Employees | Recruitment, Staff comfort, Stress care, Editor training and [credited RP](../Employees.md#task-based-skill-xp) for skill XP. |
| Research → Mangaka / Chapter Quality | Mangaka health, Creative support and Assistants |
| Research → Manga | The secondary-topic unlock |
