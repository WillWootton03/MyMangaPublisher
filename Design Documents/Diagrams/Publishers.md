# Publishers — System Diagrams

[Publishers design](../Publishers.md) · [Starting roster](../Publishers.md#starting-rival-manga) · [Rival production](../Publishers.md#rival-series-simulation)

## What this system does

Publishers covers every company in the game: the player and **4–10 AI rivals**. All of them share the reader market, the staff and mangaka pools, the yearly awards and the prestige ladder. Each publisher tracks:

- its office tier
- its staff and signed mangaka
- its active series and catalog
- its weekly finances and fans

**How rivals differ.** Rivals are simpler than the player:

- **Starting point:** a historical world uses fictional counterparts of real publishers; otherwise rivals are random. Starting prestige sets budget, office tier, roster, catalog and fans.
- **Staff:** they hire **editors only**, up to 10 per prestige tier. They normally work at 100% productivity and skip mood, stress, facilities and burnout. Apply quality and stress penalties during [temporary overload after relegation](../Publishers.md#temporary-overload-after-relegation). Research unlocks automatically at the required prestige or decade.
- **Chapter scores:** they don't use the detailed production model. Each arc gets a baseline and each chapter a ±10% random score. Everything after that (popularity, fans, sales, awards) uses the same rules as yours.
- **New titles:** they get them from their own monthly pitches, from pitches you declined that meet their quality bar, and from bids. Before pursuing new work they must **reserve an editor slot**.
- **Styles.** Draw independently from the campaign’s [enabled personalities](../Publishers.md#rival-personality-selection). Each of the four defaults has a 25% chance.

**Relegation and bankruptcy.**
- A relegated rival dismisses only excess editors. Reassign titles to free slots before using temporary overload.
- Only a Tier 1 rival can go bankrupt, after four consecutive weeks of negative cash. A replacement receives its own identity.

The **Top 50** menu lets the player browse the best-selling titles and open manga and mangaka profiles. It also shows who can be approached.

---

## Simulation and performance

[Calendar and Simulation](../Calendar%20and%20Simulation.md#period-processors) owns the clock. Dispatch each task once from its normal phase.

| Trigger | Selected work | Skip |
| --- | --- | --- |
| Setup or replacement | Hire the opening editors, count staffed slots and generate affordable starting titles. | Unfilled posts and unavailable mangaka. |
| Arc start and publication | Lock length, apply fit penalties and save one baseline per arc. For each due chapter, read that baseline and the editor’s current penalty. Send one saved score to Chapter Quality. | Player production loops, archived chapters and unreleased chapters. |
| WeeklyProcessor | Resolve live contests through Contracts. At staff close apply overload stress once per affected editor. Use Finances’ weekly cash result for closure. | Ordinary rival workplace simulation and duplicate payroll or cash checks. |
| MonthlyProcessor | Editors checks pitch odds for eligible rival editors. Process only scheduled office relocations. | Full or overloaded editors and offices with no move due. |
| YearEndProcessor | After final prestige changes, update editor limits and unlocks. Schedule any office moves. | Provisional ranks and unchanged tiers. |

[Performance checks](../Performance.md#workloads) cover 4 and 10 rivals. Count one length choice per variable-length arc and zero rerolls on release or reload. Trace each phase, staffed slots, actual starting titles, releases, reservation changes, overloaded editors and closures. Recheck a drop with pending bids and a save after three negative weeks. Count one replacement only after a fourth negative close. A recovery to zero clears the streak. Use the [shared failure rules](../Performance.md#failure-rules).

## Class diagram

### Publisher records

```mermaid
classDiagram
  direction TB
  class Publisher {
    +Guid Id
    +string Name
    +Guid LogoId
    +bool IsPlayer
    +bool IsHistoricalCounterpart
    +PublisherStyle? Style
    +int Prestige
    +int OfficeTier
    +Guid? OfficeId
    +List~Guid~ EmployeeIds
    +List~Guid~ SignedMangakaIds
    +List~Guid~ ActiveMangaIds
    +List~Guid~ CatalogIds
    +bool IsClosed
    +EditorLimit() int
  }
  class PublisherRegistry {
    +Dictionary~Guid, Publisher~ All
    +Player() Publisher
    +Rivals() List~Publisher~
    +Get(Guid id) Publisher
    +Add(Publisher publisher) void
    +Replace(Guid closedId, Publisher replacement) void
  }
  class PublisherStyle {
    <<enumeration>>
    Safe
    Niche
    TrendChaser
    TalentHunter
  }
  PublisherRegistry o-- Publisher
  Publisher --> PublisherStyle : rivals only
  Publisher --> Ledger : finances
  Publisher --> ContractBook : agreements
```

Use `IsPlayer` as the only player flag. Rivals have a style and a fixed office tier without a player building layout. Read [Ledger.Cash and CachedWeeklyExpenses](Finances%20and%20Economy.md#class-diagram) and [ContractBook.Active](Contracts.md#class-diagram) by publisher ID. The opening budget seeds cash once. Historical publisher IDs remain resolvable after closure.

### Rival generation and decisions

```mermaid
classDiagram
  direction TB
  class RivalGenerator {
    +GenerateRivals(CampaignSetup setup, Random rng) List~Publisher~
    +GenerateReplacement(CampaignSetup setup, Random rng) Publisher
    +RollStyle(List~PublisherStyle~ enabled, Random rng) PublisherStyle
    +RollStartingPrestige(Random rng)$ int
    +StartingBudget(int prestige)$ decimal
    +StartingTitleTarget(int prestige, int staffedSlots) int
    +HireStartingEditors(Publisher rival, CandidatePool pool) void
  }
  RivalGenerator ..> Publisher : creates
  RivalGenerator ..> CampaignSetup : enabled styles
```

```mermaid
classDiagram
  direction TB
  class RivalController {
    +MonthlyPitches(Publisher rival, Random rng) void
    +ApplyPrestigeChange(Publisher rival, int newPrestige, int week, Random rng) void
    +MoveOfficeTier(Publisher rival, int targetTier, int dueWeek) void
  }
  RivalController ..> DeclinedPitchMarket : Editors
  RivalController ..> RivalBidPolicy : Contracts
  RivalController ..> EditorSlotBook : capacity
```

[Editors](Editors.md#class-diagram) owns original pitches and the declined-pitch market. [Contracts](Contracts.md#class-diagram) owns rival target eligibility, interest and bid increases. Supply the rival’s current prestige, style, available editor capacity and funds. Check interest once per eligible rival per opportunity. Carry the contest forward without rerolling interest.

### Opportunity lookup

```mermaid
classDiagram
  direction TB
  class OpportunityRegistry {
    +Dictionary~Guid, Opportunity~ OpportunitiesById
  }
  class Opportunity {
    +Guid Id
    +IOpportunityStage Details
    +List~EditorReservation~ Reservations
    +ChangeStage(IOpportunityStage next) void
  }
  class EditorReservation {
    +Guid PublisherId
    +Guid EditorId
  }
  OpportunityRegistry o-- Opportunity
  Opportunity *-- EditorReservation
  Opportunity --> IOpportunityStage : one current stage
```

```mermaid
classDiagram
  direction TB
  class IOpportunityStage {
    <<interface>>
  }
  IOpportunityStage <|.. Pitch
  IOpportunityStage <|.. DirectNegotiation
  IOpportunityStage <|.. BiddingContest
  IOpportunityStage <|.. PendingAgreement
```

Use [one live lookup](../Publishers.md#looking-up-a-reservation) per campaign. `OpportunitiesById[id]` returns the current typed details and a short list of publisher/editor pairs. The four stage types own their fields and behavior. Only the active type needs to be loaded. Save a type tag with its data to restore the correct stage. No extra dictionary per stage.

- [Editors](Editors.md#pitch-selection) creates a pitch. [Contracts](Contracts.md#direct-negotiation) can continue it with a direct negotiation. An independent weekly contest begins separately. The winning advance uses the contest’s original ID while pending.
- `EditorSlotBook` updates the pairs on the shared record. Use the publisher ID to find its pair and `Editor.EmployeeId` to identify the reserved editor. Refresh the affected editors’ derived ID sets on reserve, release, reassignment and conversion. Rebuild the sets on load. Dispatch scheduled work by ID, without polling every opportunity.

### Editor capacity and relegation

```mermaid
classDiagram
  direction TB
  class EditorSlotBook {
    +Guid PublisherId
    +FreeSlots(Editor editor) int
    +TotalFreeSlots(List~Editor~ editors) int
    +Reserve(Guid opportunityId) Guid?
    +Release(Guid opportunityId) void
    +ConvertToAssignment(Guid opportunityId, Guid mangaId) void
    +Reassign(Guid leavingEditorId) void
  }
  class RelegationHandler {
    +Dismissals(int editorCount, int newPrestige)$ int
    +DismissWeakest(Publisher rival, int count) List~Guid~
    +DistributeOverload(Publisher rival) void
    +IsOverloaded(Publisher rival) bool
    +CanTakeNewTitles(Publisher rival) bool
  }
  EditorSlotBook ..> OpportunityRegistry : looks up by ID
  RelegationHandler ..> EditorSlotBook : reassigns titles first
  RelegationHandler ..> OverloadCalculator : editor penalties
```

### Rival production

```mermaid
classDiagram
  direction TB
  class RivalSeriesSimulator {
    +GenerateArcLength(ArcLengthRange range, float skill, Random rng) int
    +ArcBaseline(Mangaka mangaka, Manga manga, float arcFit, Random rng) float
    +ChapterScore(float baseline, float overloadPenalty, Random rng)$ int
  }
  RivalSeriesSimulator ..> Editor : skill for genre
  RivalSeriesSimulator ..> ArcLengthRange : valid lengths
  RivalSeriesSimulator ..> OverloadCalculator : production penalty
```

At arc start, pass [Editor.EffectiveEditorSkill(genre)](Editors.md#class-diagram) and the schedule-adjusted range to [GenerateArcLength](../Publishers.md#rival-arc-length). Save the result in `ArcProgress.LockedLength`. [Story Arcs](../Story%20Arcs.md#length-and-selection) applies the length penalty once before `ArcBaseline()`. Skip the draw for one-shots and Conclusion arcs.

Use [ArcProgress.LockedBase](Manga.md#class-diagram) for the saved rival baseline. At publication read [OverloadCalculator.ProductionPenalty()](Editors.md#class-diagram) as a fraction. The weekly staff update calls `WeeklyStress()` separately. Use the same Workaholic allowance and Workload Planning rules as [Editors](../Editors.md#editor-overload). Send the result to [Chapter Quality](Chapter%20Quality.md#class-diagram) for shared pre-XP scoring and publication.

### Bankruptcy

```mermaid
classDiagram
  direction TB
  class RivalBankruptcyHandler {
    +IsEligible(Publisher rival, BankruptcyState state)$ bool
    +Close(Publisher rival) void
    -ReleaseEditors(Publisher rival) void
    -ReleaseMangaka(Publisher rival) void
    -DiscontinueSeries(Publisher rival) void
    -RemoveFans(Publisher rival) void
    -WriteOffDebts(Publisher rival) void
  }
  RivalBankruptcyHandler ..> BankruptcyState : reads
  RivalBankruptcyHandler ..> PublisherRegistry : replaces
  RivalBankruptcyHandler ..> RivalGenerator : new identity
```

### Top 50 and profiles

```mermaid
classDiagram
  direction TB
  class TopFiftyMenu {
    +TopFiftySort Sort
    +Entries() List~TopFiftyEntry~
    +OpenMangaProfile(Guid mangaId) void
    +OpenMangakaProfile(Guid mangakaId) void
  }
  TopFiftyMenu ..> TopFiftyRanking : reads rows
  TopFiftyMenu ..> RecruitmentRules : checks availability
  TopFiftyMenu ..> RelationLookup : checks prior signing and relation
```

[Sales](../Sales.md#top-50-rankings) ranks manga titles. Open only the selected [profile](../Publishers.md#top-50-and-recruitment). Read current records by ID and discard the display data on close. Keep profiles out of saves and period processors.

| Selection | Read on demand |
| --- | --- |
| Manga ID | Manga supplies cover, title, publisher, genre, topics, status, schedule and saved chapter history. Sales supplies the same-period comparison. A delay leaves the last published chapter and score visible. |
| Mangaka ID | Mangaka supplies current skills. Contracts supplies current publisher, type, remaining commitment, compensation and payment unit. Show the endpoint for an arc or title without revealing hidden length. Clear contract details when unsigned. |
| Offer action | Read [Contracts](Contracts.md#class-diagram) for availability and [Relationships](Relationships.md#class-diagram) for the prior signing and positive relation. Explain blocked offers and show the return week during a recruitment break. Recheck before negotiation and submission. |

**Check.** Open an older title after the mangaka changes publishers. The manga keeps its original publisher while the mangaka profile shows the current agreement. Reopen after expiry and verify the old terms are gone. Browsing never reserves an editor slot or starts a negotiation.

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `Manga`, `ChapterHistory`, `Genre`, `Topic`, `MangaStatus`, `PublicationSchedule` | Manga | Series, profiles |
| `Mangaka`, `ProductionSkill` | Mangaka | Bids, profiles |
| `Editor`, `Pitch`, `RangeEstimate` | Editors | Slots, pitches, scouting reports |
| `CandidatePool` | Employees | Rival hiring |
| `Ledger`, `BankruptcyState` | Finances and Economy | Cash, weekly expense cache and settled bankruptcy result |
| `ContractBook`, `RivalBidPolicy` | Contracts | Active agreements and AI bidding |
| `DeclinedPitchMarket`, `OverloadCalculator` | Editors | Declined pitch thresholds and temporary rival penalties |
| `Bid`, `ContractType` | Contracts | Rival bids, profile contract details |
| `ArcLengthRange` | Story Arcs | Rival arc lengths |
| `TopFiftySort`, `TopFiftyEntry`, `TopFiftyRanking` | Sales | Top 50 menu |
| `RecruitmentRules`, `RelationLookup` | Contracts and Relationships | Availability and player approach eligibility |
| `CampaignSetup` | [Settings](Settings.md#class-diagram) | Saved world mode, rival count and distinct enabled styles |

All IDs are `Guid` (`System.Guid`).

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `RollStyle()` | 14C · A. Draw a uniform index once per new or replacement rival. Save the result. Skip disabled styles. Loading an existing rival consumes no draw. |
| `RollStartingPrestige()` | Prestige 1–5 at 20 / 25 / 30 / 15 / 10% |
| `StartingBudget()` | $100,000 / $250,000 / $600,000 / $1,500,000 / $4,000,000 by prestige |
| `HireStartingEditors()` | After the player picks a starting editor: 30% of funds reserved for first-year salaries; best affordable editors within budget and the editor limit |
| [Starting fans](../Publishers.md#starting-rival-fans) | 14B · C. Pass the configured total for the starting tier to Fans once. Use the result as the opening prestige baseline. Flag high-tier audience growth for balance testing. |
| `StartingTitleTarget()` | [14A · C](../Publishers.md#starting-rival-manga). Apply 40 / 50 / 60 / 70 / 80% by tier to actual staffed slots once at generation. Round halves up for testing. Respect funding, available mangaka and any enabled ceiling. |
| `EditorLimit()` | Rivals: current prestige × 10. The player is limited by workstations instead |
| `MonthlyPitches()` | Each rival editor rolls for pitches every month, picks by the monthly quality projection; full editors cannot roll |
| `DeclinedPitchMarket.EligibleRivals()` | Apply the rival’s prestige threshold only to declined pitches. Verify a free editor slot. |
| `EditorSlotBook.FreeSlots()` | Subtract assigned titles and the count of the editor’s derived reserved IDs from normal slots. Floor at zero. |
| `Reserve()` | Reuse an existing publisher/editor pair for this opportunity. Otherwise check capacity before adding one. Recheck before submitting and signing. |
| `Release()` | On final refusal, withdrawal, loss or expiry. Hold the winning reservation until the current contract ends. At expiry, check the reserved slot or another eligible editor. If activation fails, release the reservation and eligible mangaka immediately. |
| `Dismissals()` | `max(0, editors − 10 × new prestige)`; lowest average of the eight Editing skills go first |
| `DistributeOverload()` | Fill free slots first, then spread remaining series over retained editors with normal overload penalties |
| `CanTakeNewTitles()` | Blocked while anyone is overloaded; resume once everyone is within capacity and a slot is free |
| `ApplyPrestigeChange()` | Change the editor limit immediately. On a tier change, [draw 1–3 months once](../Publishers.md#rival-office-moves) and give `SimulationScheduler` the rival ID, destination tier and due week. |
| `MoveOfficeTier()` | At the scheduled month close, check the pending move and open rival ID. Change the occupied tier and settle the [lease and rent](../Finances%20and%20Economy.md#monthly-operating-profit) once before ledger close. No furniture sale. |
| `RivalSeriesSimulator.ArcBaseline()` | Save 100 × adjusted points per step × scheduled steps × arc fit ÷ cycle maximum × one arc factor from 0.90 to 1.10. Keep full precision. |
| `ChapterScore()` | Baseline × independent 0.90–1.10 factor × (1 − overload penalty). Clamp to 0–100, round once and save. Never reroll on load. Grant genre XP at publication only. |
| `GenerateArcLength()` | Roll once for the no-penalty band. Draw uniformly from the selected set of valid chapter counts. Preserve the result on reassignment and reload. |
| `RivalBankruptcyHandler.IsEligible()` | Open Tier 1 rival with a confirmed bankruptcy result from [Finances](../Finances%20and%20Economy.md#bankruptcy) after four consecutive negative weeks. |
| `Close()` | Editors return to the pool; mangaka are released with no fees or penalties and keep their fans; ongoing series become Discontinued; history is kept; fans are removed; debts are written off; a new prestige 1 rival takes the slot |
| `TopFiftyMenu.Entries()` | Read [TopFiftyRanking.Build()](Sales.md#class-diagram) with the selected sort. Default to calendar-year copies. Use the two IDs on each entry to open the corresponding profile. |
| `OpenMangakaProfile()` | Show six exact skills during prototype testing and hide potential caps. In the full game display ranges only from an editor’s scouting report. |
| Styles | Safe: proven genres, rarely poaches. Niche: one or two genres, keeps staff. Trend Chaser: reacts fast to trends. Talent Hunter: bids aggressively |

---

## Relation diagram

How Publishers connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Publishers"]
    direction TB
    GM["<b>Game Modes</b><br/>rival count, world and enabled styles"]
    CAL["<b>Calendar and Simulation</b><br/>period processors"]
    RULES["<b>Contracts</b><br/>agreements and rival bid policy"]
    REL["<b>Relationships</b><br/>player approach eligibility"]
    RENT["<b>Offices</b><br/>occupied tier and rent"]
    PRE["<b>Prestige</b><br/>ranking, promotion, relegation"]
    FIN["<b>Finances</b><br/>budgets, cash, bankruptcy"]
    EMP["<b>Employees</b><br/>shared candidate pool"]
    ED["<b>Editors</b><br/>pitches, slots, effective skill"]
    ARCS["<b>Story Arcs</b><br/>length ranges and fit"]
    SAL["<b>Sales</b><br/>Top 50 and market share"]
    RES["<b>Research</b><br/>automatic unlocks"]
    TR["<b>Trends</b><br/>market shifts for trend chasers"]
  end

  P(["<b>Publishers</b>"])

  subgraph OUT["Reads from Publishers"]
    direction TB
    CON["<b>Contracts</b><br/>rival bids, styles, budgets"]
    MAN["<b>Manga</b><br/>rival titles and profile data"]
    CQ["<b>Chapter Quality</b><br/>saved rival score"]
    MK["<b>Mangaka</b><br/>profiles, releases and genre XP"]
    EMPO["<b>Employees</b><br/>dismissed editors back to pool"]
    FAN["<b>Fans</b><br/>rival fan bases"]
    AW["<b>Awards</b><br/>every publisher's titles"]
    PREO["<b>Prestige</b><br/>publishers to rank"]
    OFF["<b>Offices</b><br/>rival office tiers"]
  end

  GM --> P
  CAL --> P
  RULES --> P
  REL --> P
  RENT --> P
  P --> CQ
  PRE --> P
  FIN <--> P
  EMP --> P
  ED --> P
  ARCS --> P
  SAL --> P
  RES --> P
  TR --> P
  P --> CON
  P <--> MAN
  P <--> MK
  P --> EMPO
  P --> FAN
  P --> AW
  P --> PREO
  P --> OFF

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#be123c,stroke:#881337,color:#ffffff
  class GM,CAL setup
  class EMP,ED,MK,EMPO,REL people
  class CON,MAN,RULES,CQ,ARCS pub
  class SAL,TR,FAN aud
  class FIN,RES,OFF,RENT co
  class PRE,AW,PREO comp
  class P core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Game Modes → Publishers | Campaign setup supplies 4–10 rivals, world mode and allowed styles |
| Prestige → Publishers | Apply new editor caps immediately. Dismiss excess staff only. Use overload only if titles still exceed capacity. Schedule relocation separately. |
| Calendar and Simulation → Publishers | Dispatch due work through weekly, monthly and year-end processors. |
| Finances → Publishers | Read ledger cash, cached expenses and the weekly bankruptcy result. |
| Publishers → Finances | At relocation, post any lease fee once and replace the [occupied office rent](../Offices.md#rival-offices) in weekly expenses. |
| Contracts → Publishers | Contract book, current profile terms, availability and bidding rules. |
| Relationships → Publishers | Prior signing and current positive relation for player-initiated recruitment. |
| Manga and Mangaka → Publishers | Title and person records for the selected profile only. |
| Offices → Publishers | Fixed area and rent for the occupied tier until relocation. |
| Publishers → Chapter Quality | One saved score per rival release for the common release result. |
| Employees → Publishers | Everyone hires from the same pool |
| Editors → Publishers | Rival editors' monthly pitches, the player's declined pitches, slot reservations and effective editor skill for the series genre. |
| Story Arcs → Publishers | Schedule-adjusted length range, no-penalty band and final fit for the chosen chapter count. |
| Sales → Publishers | Top 50 rankings and 12-week market share |
| Research → Publishers | Rivals unlock every node for their prestige and decade automatically |
| Trends → Publishers | Trend chaser rivals react quickly to market shifts |
| Publishers → Contracts | Rival bids with reserved slots, raised each week by style, within budget |
| Publishers → Manga | Simplified saved chapter scores for rival titles |
| Publishers → Mangaka | Bankrupt rivals release mangaka; rival releases give genre XP |
| Publishers → Employees | Dismissed editors return to the pool with their unemployment clock started |
| Publishers → Fans / Awards / Prestige | Supply the starting audience to Fans at generation. Apply the same ongoing fan rules, award scoring and prestige ranking to all publishers. |
| Publishers → Offices | Rivals use a fixed base office size for their tier |
