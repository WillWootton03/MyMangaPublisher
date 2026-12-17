# Marketing — System Diagrams

[Marketing design](../Marketing.md) · [Campaigns](../Marketing.md#campaigns) · [Timing options](../Marketing.md#recalculation-timing)

## What this system does

Marketers are employees who run campaigns for your manga. Only the player has marketers; rivals don't run campaigns in the prototype. Each marketer has three skills:

- **Creativity** makes the boost bigger.
- **Budgeting** makes the campaign cheaper.
- **Targeting** decides how much of the boost reaches readers outside the title's target groups.

There are two campaign types, each in small, medium and big sizes. A manga can have one of each.

- **Launch campaign.** Pay once before chapter one. Hold one slot through delays. Apply starting popularity and grant XP at actual publication, then free the slot.
- **Running campaign.** Choose a [short, medium or long term](../Marketing.md#running-campaign-duration) of 2, 4 or 6 months independently of size. Prepay the first promoted release. Keep that advance through delays and suspension. Recalculate the effect on each promoted release and charge the current price on subsequent promoted releases only.

Campaigns can be canceled at any time, but nothing already paid is refunded. New channels unlock each decade (posters and TV ads in the 1980s through streaming and influencers in the 2020s), with bigger effects and higher prices. Older channels keep their original price and effect.

One marketer slot covers one campaign; excess work beyond the Workaholic allowance weakens all their campaigns. Their workstation needs a phone and the decade's fax equivalent. An office of only marketers gives +5% campaign effect, and a copier cuts campaign costs by 5%.

---

## Simulation and performance

```mermaid
flowchart TB
  A["Activation · validate, charge and assign"] --> B["Wait for actual release"]
  A -->|Running only| D["Schedule expiry after final week’s releases"]
  D -->|Term ends| E["Close and free slot even without a release"]
  B -->|Delay| B
  B -->|No marketer| H["Suspend · retain advance and free slot"]
  H -->|Reassign| B
  B -->|Publication| C["Read active campaigns for this title"]
  C --> L["Chapter one · launch popularity once"]
  C --> R["Running · consume advance or charge once"]
  L --> S["Sales, then Fans, then XP"]
  R --> T["Share one eight-group result"] --> S
  S --> F["Close launch and any ending campaigns"]
```

- [WeeklyProcessor](../Calendar%20and%20Simulation.md#period-processors) reaches Marketing through the publication step. Select only this title’s linked campaigns. Snapshot inputs before granting XP or freeing slots. At weekly staff close, apply stress once per affected marketer. After releases and before staff close, dispatch only due expiries through the SimulationScheduler. No monthly campaign scan is required.
- Assignment changes, equipment loss, departures and cancellation update only affected links. A cancellation or title ending also closes suspended campaigns. A suspended launch expires at chapter one. [Campaign lifecycle](../Marketing.md#campaign-lifecycle) defines the order.
- [Performance test](../Performance.md#marketing-targeting). Count due campaigns, suspensions, group results, charges, advances consumed and XP awards. Delay chapter one, suspend the marketer, reassign and reload before release. Expect one original payment per campaign and one application per eligible campaign. Test expiry with and without a final-week release and across overlapping pauses. Fail on a duplicate, a missed group, a stale expiry or an effect while suspended.

## Class diagram

### Campaign management

```mermaid
classDiagram
  direction TB
  class MarketingCampaign {
    +Guid Id
    +Guid MangaId
    +Guid? EmployeeId
    +Guid ChannelId
    +CampaignType Type
    +CampaignSize Size
    +CampaignStatus Status
    +bool AdvanceUnused
    +int StartWeek
    +int? FinalCoveredWeek
    +int? RemainingWeeksOnHold
    +ConsumeAdvance() bool
    +Suspend() void
    +Assign(Guid employeeId) void
    +Close(CampaignStatus outcome) bool
  }
  class CampaignStatus {
    <<enumeration>>
    Pending
    Active
    Suspended
    Finished
    Canceled
  }
  class CampaignType {
    <<enumeration>>
    Launch
    Running
  }
  CampaignService ..> MarketingCampaign : manages
  MarketingCampaign --> CampaignStatus
  MarketingCampaign --> CampaignType
```

```mermaid
classDiagram
  direction TB
  class CampaignService {
    +CanStart(CampaignRequest request) bool
    +StartLaunch(CampaignRequest request) MarketingCampaign
    +StartRunning(CampaignRequest request) MarketingCampaign
    +OnRelease(Guid mangaId, Guid releaseId) void
    +OnTermEnd(Guid campaignId, int week) void
    +SuspendFor(Guid employeeId) void
    +Reassign(Guid campaignId, Employee employee) bool
    +Cancel(Guid campaignId) void
    +CloseForTitle(Guid mangaId) void
  }
  class CampaignRequest {
    +Guid MangaId
    +Guid EmployeeId
    +Guid ChannelId
    +CampaignType Type
    +CampaignSize Size
    +int? DurationWeeks
  }
  CampaignService ..> CampaignRequest : validates
  CampaignService ..> ChannelCatalog : checks availability
  CampaignService ..> CampaignEffects : calculates
```

| Member | Rule |
| --- | --- |
| `CanStart()` | Validate [campaign eligibility](../Marketing.md#campaigns), including owner, demo, employee, station, channel era, size, publication status and one of each type. Require a configured duration for running campaigns only. A suspended campaign still holds its title’s campaign type. |
| `StartLaunch()` | Pay once, reserve a slot, then let [Manga](../Manga.md#popularity) apply the launch bonus at chapter one. Hold through delays. |
| `StartRunning()` | Charge the first promotion immediately. Set `AdvanceUnused` until the first eligible release consumes it. Schedule expiry for `StartWeek + DurationWeeks − 1`. |
| `OnRelease()` | Recalculate on actual release. Charge later promotions once. Use the campaign and release IDs for duplicate protection. Settle XP before closing the launch or ending title. |
| `OnTermEnd()` | After all releases, close only a still-active running campaign whose final covered week matches the due week. Ignore canceled or obsolete jobs. |
| `SuspendFor()`, `Reassign()` | Unassign unavailable staff and suspend without losing advances. Check the replacement’s role, employer, leave and equipment before resuming. |
| `Cancel()`, `Close()` | Service requests a terminal transition. The campaign rejects repeat closure. Only a successful transition removes the remaining links. No refunds. |

**Term state.** A running campaign stores either the absolute final covered week or the weeks left on hold. On the first postponement or suspension, cancel expiry and save the unspent weeks including the paused week. When both clear, schedule the remaining term from the resumption week. Ordinary gaps count. Closing cancels any outstanding job. Launch campaigns leave both fields empty.

Read the publisher through the title. [Finances](../Finances%20and%20Economy.md#monthly-operating-profit) owns actual payments and their dates. Derive paid totals from its ledger and promotion counts from settled releases when needed. Preserve the unused advance and [committed work](../Calendar%20and%20Simulation.md#boundaries-and-saves) across saves.

### Channels

```mermaid
classDiagram
  direction TB
  class ChannelCatalog {
    +List~MarketingChannel~ Channels
    +AvailableIn(int year) List~MarketingChannel~
    +Get(Guid id) MarketingChannel
  }
  class MarketingChannel {
    +Guid Id
    +string Name
    +Decade Era
    +ChannelLaunchEffect(CampaignSize size) float
    +ChannelRunningBoost(CampaignSize size) float
    +ChannelPrice(CampaignType type, CampaignSize size) decimal
  }
  class CampaignSize {
    <<enumeration>>
    Small
    Medium
    Big
  }
  class Decade {
    <<enumeration>>
    Eighties
    Nineties
    TwoThousands
    TwentyTens
    TwentyTwenties
  }
  ChannelCatalog o-- MarketingChannel
  MarketingChannel --> Decade
  MarketingChannel ..> CampaignSize
```

Use [channel prices and effects](../Marketing.md#channels-by-decade) for the selected channel’s era, type and size. Channels unlock automatically. Existing channels retain their era. Read the [Settings tables](../Settings.md#marketing) for configured values. Derive base effect on use.

### Calculations

```mermaid
classDiagram
  direction TB
  class CampaignEffects {
    <<static>>
    +CreativityMultiplier(float creativity)$ float
    +BudgetingMultiplier(float budgeting)$ decimal
    +CrossoverShare(float targeting)$ float
    +EffectMultiplier(staff, room, eventFactor, penalty)$ float
    +LaunchPopularity(float basePoints, float multiplier)$ float
    +RunningBoost(float baseRate, float multiplier)$ float
    +GroupBoosts(float boost, byte targets, float skill)$ float[]
    +FinalCost(decimal price, decimal budgeting, Room room)$ decimal
  }
  CampaignEffects ..> MarketingChannel : era values
  CampaignEffects ..> DemographicWeights : reads mask
  CampaignEffects ..> OverloadCalculator : reuses curve
```

| Source | What Marketing applies |
| --- | --- |
| [Price and effect](../Marketing.md#calculating-price-and-effect) | Creativity factor = 1 + 0.005 × (skill − 50). Budgeting factor = 1 − 0.002 × (skill − 50). Use the current employee’s mood-adjusted skills, room modifiers and one active marketing event. Keep paid amounts fixed. |
| [Overload](../Marketing.md#marketer-overload) | Reuse the shared penalty curve for all assignments. Reduce the boost after the 50% penalty cap and Workload Planning. No price penalty. |
| [Targets](../Fans.md#audience-by-target-group) | `DemographicWeights.TargetGroups()` supplies an eight-bit mask. Set every matching group to the full boost. Other groups receive the [crossover share](../Marketing.md#demographic-targeting) of 0.50 + 0.005 × (Targeting − 50). Gekiga has four matches. |
| [Sales](../Sales.md#sales-modifiers-and-pricing) and [Fans](../Fans.md#market-saturation) | Supply the same eight rates once. Preserve group identity, caps and final rounding. Never reapply launch popularity as a running modifier. |

### Employee integration

```mermaid
classDiagram
  direction TB
  MarketingCampaign --> Employee : assigned when active
  Employee ..> Workstation : uses
  CampaignService ..> Employee : skills, slots, XP
  CampaignEffects ..> MoodModel : productivity
  CampaignEffects ..> ActiveEventBook : current effect
  CampaignEffects ..> Room : office bonuses
```

| Owner | Interface |
| --- | --- |
| [Employees](../Employees.md#skills-and-levels) | Reference `Employee` by ID. Use `Skill()`, `WorkSlots()`, traits and leave state. Call `AddSkillXp()` for Creativity, Budgeting and Targeting with 5, 10 or 15 base XP according to campaign size. [Overall XP](../Employees.md#task-based-skill-xp) stays in Employees. |
| [Offices](../Offices.md#marketers-in-offices) | `Workstation.IsMarketerReady()` validates equipment. Read `Room.MarketingEffectMultiplier()` (+5% for an all-marketer room) and `Room.CampaignCostMultiplier()` (−5% with a copier). |
| [Events](../Events.md#replacing-active-effects) | Read the current four-week effect. A high or slump replaces the prior one. No local timer. |
| [Editors](../Editors.md#editor-overload) and [Research](../Research.md#research-nodes) | `OverloadCalculator.UnprotectedExtras()`, `ProductionPenalty()` and `WeeklyStress()` use campaign counts, employee capacity, Workaholic and completed Workload Planning levels. |

## Relation diagram

How Marketing connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Marketing"]
    direction TB
    EMP["<b>Employees</b><br/>marketer skills, slots, mood"]
    OFF["<b>Offices</b><br/>phones, fax, copier, marketing office"]
    MAN["<b>Manga</b><br/>launch and releases, genre"]
    FAN["<b>Fans</b><br/>target groups"]
    EVT["<b>Events</b><br/>marketing high and slump"]
    CAL["<b>Calendar</b><br/>releases, expiries and channel unlocks"]
    GM["<b>Game Modes</b><br/>marketing off in the demo"]
    RES["<b>Research</b><br/>Workload Planning"]
    SETTINGS["<b>Settings</b><br/>channel values"]
  end

  M(["<b>Marketing</b>"])

  subgraph OUT["Reads from Marketing"]
    direction TB
    MANO["<b>Manga</b><br/>launch popularity bonus"]
    SAL["<b>Sales</b><br/>running campaign boost"]
    FANO["<b>Fans</b><br/>new fan boost by group"]
    FIN["<b>Finances</b><br/>campaign costs"]
    EMPO["<b>Employees</b><br/>marketer XP and overload"]
  end

  EMP --> M
  OFF --> M
  MAN --> M
  FAN --> M
  EVT --> M
  CAL --> M
  GM --> M
  RES --> M
  SETTINGS --> M
  M --> MANO
  M --> SAL
  M --> FANO
  M --> FIN
  M --> EMPO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#15803d,stroke:#14532d,color:#ffffff
  class CAL,GM,SETTINGS setup
  class EMP,EMPO people
  class MAN,MANO pub
  class FAN,SAL,FANO aud
  class OFF,FIN,RES co
  class EVT comp
  class M core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| [Research](../Research.md#research-nodes) / [Settings](../Settings.md#marketing) → Marketing | Completed Workload Planning levels and channel tables |
| Employees → Marketing | Marketers' Creativity, Budgeting and Targeting; one active campaign per slot. Leave and departures trigger suspension |
| Offices → Marketing | Phone and fax at each marketer's desk; all-marketer office +5% effect; copier −5% cost |
| Manga → Marketing | A launch campaign is paid before chapter 1. Publication and ending events select the campaigns. Genre determines the target groups |
| Fans → Marketing | The eight demographic groups and each genre's target groups |
| Events → Marketing | Marketing high +2.5% and slump −5% productivity for four weeks |
| Calendar → Marketing | Dispatch due expiries after releases. New channels unlock automatically each decade. |
| Game Modes → Marketing | Marketing is disabled in the demo |
| Marketing → Manga | Launch bonus added once to starting popularity |
| Marketing → Sales / Fans | Running boost to sales and new fans, full for target groups, partial for crossover groups |
| Marketing → Finances | Launch fees, running advances and per-release charges; counted in monthly operating profit |
| Marketing → Employees | XP for each delivered promotion and weekly overload stress |
