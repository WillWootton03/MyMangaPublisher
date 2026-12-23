# Employees — System Diagrams

**Source document:** [Employees](../Employees.md)

## What this system does

Employees covers every office worker in the game, in three roles: **editors**, **marketers** and **researchers**. Mangaka are not employees; they work under contracts. Role-specific rules live in Editors, Marketing and Research; this system holds what all staff share.

- **Eleven skills in three departments.**
  - Editing has seven skills.
  - Marketing has three: Creativity, Budgeting and Targeting.
  - Research has one: Research.
  - Staff grow the skills they use, and can switch roles without losing anything.
- **Overall level, 1 to 30.** Every 10 departmental skill XP gives 1 overall XP. Exclude genre expertise XP. Level unlocks work slots (1, 2, 3, 4 at levels 1, 5, 15, 25).
- **Hiring.** Publishers share a candidate pool for each role. At [game creation](../Publishers.md#editor-slot-reservations), rivals recruit editors only. The three player choices are protected. The first-year pool includes marketers and 100 researchers.
  - You post a job with a role, a number of candidates and a tier range. Your highest tier can't be above your prestige.
  - You pay a fee, and matches arrive after 1–2 weeks.
  - Anyone unemployed for 12 months is replaced in the pool.
- **Pay.** The weekly rate is `$500 × (highest department average + level) ÷ 48`. Store and pay the agreed weekly amount in cents. Only an overall level increase triggers a raise check. If calculated pay exceeds agreed pay, the employee requests the calculated amount and may quit if refused.
- **Mood and stress.**
  - Start at zero mood. Missing workroom essentials force mood to zero at weekly close. Otherwise move up to 5 points toward the [shared room score](../Offices.md#shared-room-mood) for the occupied building plus individual adjustments.
  - In year one a functional kitchen or bathroom prevents that need’s penalty for all staff. Defer dining hall checks until that room is available. In the full model compare capacity against headcount. A functional staff room removes 2 stress weekly and adds 5 target mood only in the full model.
  - Mood sets productivity from 75% to 125%.
  - At 100 stress the employee takes paid burnout leave until stress is 30 or lower.
- **Aging.** From 55, skills can lose points each year. Retirement is checked six months before each birthday from 55 to 70.

---

## Simulation and performance

```mermaid
flowchart TB
  A["End of week"] --> B["Check final room state and staff needs"]
  B --> C{"Workroom essentials present?"}
  C -->|No| Z["Set actual and target mood to zero"]
  C -->|Yes| M["Room score and personal modifiers<br/>Move up to 5 toward target"]
  Z --> D["Settle stress and relations once"]
  M --> D
  A --> E["Burnout leave · recovery only"]
  D -.-> F["Performance · time and counts"]
  E -.-> F
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** Changes to rooms and staffing refresh counts. At weekly close, read [shortages](../Employees.md#office-needs) once per office. Process working player staff and paid leave in separate groups. Dispatch due notices and posting results by date. Keep the intentional monthly unemployment scan separate.

**[Rival editors](../Publishers.md#ai-publishers).** Track skills, levels and pay. Assume 100% employee productivity and skip ordinary workplace facilities, mood, stress and burnout checks. Editor level determines [weekly targets](Publishers.md#rival-production). Support skills affect recovery and work stress. During [temporary overload after relegation](../Publishers.md#temporary-overload-after-relegation), apply overload quality and stress penalties only to affected editors. Stop when the excess assignments clear.

**[Performance check](../Performance.md#failure-rules).** Count staff visited, postings returned and replacements. Time the pool scan apart from generation at 500 staff. Rehiring must invalidate the old expiry. Count office checks and penalties by facility. Test twelve clock ticks, repeated room edits and a reload at December week 4. Expect zero penalties for a resolved shortage and one per unprotected employee for a shortage still present at close.

## Class diagram

### Employee record

```mermaid
classDiagram
  direction TB
  class Employee {
    +Guid Id
    +string Name
    +Guid PortraitId
    +int BirthYear
    +int BirthWeek
    +EmployeeRole Role
    +int CandidateTier
    +List~EmployeeSkillTrack~ Skills
    +int OverallLevel
    +float OverallXp
    +float DepartmentXpRemainder
    +List~EmployeeTrait~ Traits
    +decimal AgreedWeeklySalary
    +float Mood
    +float Stress
    +bool OnBurnoutLeave
    +Guid? PublisherId
    +Guid? WorkstationId
    +int? UnemployedSinceMonth
    +List~Guid~ EmployerIds
    +int? RetirementWeek
    +int? LastRaiseRefusedWeek
    +Age(int currentYear, int currentWeekOfYear) int
    +Skill(DepartmentSkill skill) int
    +PrimaryDepartment() Department
    +WorkSlots() int
    +AddSkillXp(DepartmentSkill skill, float xp) void
    +UnprotectedNeeds(List~NeedType~ shortages) int
    +UpdateMood(MoodContext context) void
    +UpdateStress(StressContext context) void
    +StartBurnoutLeave() void
    +CheckReturnFromLeave() bool
    +ApplyAging(Random rng) void
    +CheckRetirement(int currentWeek, Random rng) bool
    +ChangeRole(EmployeeRole role) void
    +Hire(Guid publisherId, Guid? stationId, decimal weeklyPay) void
    +Leave(LeaveReason reason, int currentMonth) void
  }

  class EmployeeRole {
    <<enumeration>>
    Editor
    Marketer
    Researcher
  }

  class EmployeeTrait {
    <<enumeration>>
    Loyal
    Workaholic
    Ambitious
    BringsLunch
    EatsAtDesk
    IronBladder
  }

  class LeaveReason {
    <<enumeration>>
    Dismissed
    Resigned
    Poached
    Retired
  }

  Employee --> EmployeeRole
  Employee --> EmployeeTrait
  Employee ..> LeaveReason
```

### Skills and progression

```mermaid
classDiagram
  direction TB
  class EmployeeSkillTrack {
    +DepartmentSkill Skill
    +int Value
    +float Xp
    +NextPointCost() int
    +AddXp(float xp) int
    +LosePoints(int points) void
  }

  class DepartmentSkill {
    <<enumeration>>
    Scouting
    Ideation
    Encouragement
    Scheduling
    Mentoring
    Morale
    Management
    Creativity
    Budgeting
    Targeting
    Research
  }

  class LevelingRules {
    <<static>>
    +OverallXpFrom(float departmentXp)$ float
    +NextLevelCost(int level)$ float
    +SlotsForLevel(int level)$ int
    +XpFor(WorkType work)$ float
  }

  class WorkType {
    <<enumeration>>
    PresentPitch
    CompleteChapter
    SupportMangaka
    ManageEmployees
    ContributeResearch
    PromoteChapter
  }

  Employee *-- EmployeeSkillTrack
  Employee ..> LevelingRules : uses
  EmployeeSkillTrack --> DepartmentSkill
  LevelingRules ..> WorkType
```

### Candidate pools

```mermaid
classDiagram
  direction TB
  class CandidatePool {
    +List~Employee~ Candidates
    +ByRole(EmployeeRole role) List~Employee~
    +Search(JobPosting posting, Random rng) List~Employee~
    +Add(Employee employee) void
    +Remove(Guid employeeId) void
    +MonthlyReplacement(int currentMonth, Random rng) int
  }

  class CandidateGenerator {
    +Generate(EmployeeRole role, int tier, int month, Random rng) Employee
    +RollTier(Random rng)$ int
    -RollPrimarySkills(EmployeeRole role, int tier, Random rng) void
    -RollOtherSkills(Random rng) void
    -RollStartingLevel(int tier, Random rng)$ int
    -RollTraits(Random rng) List~EmployeeTrait~
  }

  CandidatePool o-- Employee
  CandidateGenerator ..> Employee : creates
  CandidatePool ..> CandidateGenerator : replaces with
```

### Recruitment

```mermaid
classDiagram
  direction TB
  class HiringService {
    +Submit(JobPosting posting) bool
    +ResolvePostings(int currentWeek, Random rng) List~JobPosting~
    +Hire(Employee employee, Guid publisherId, Guid? stationId) void
    +Dismiss(Employee employee, int currentMonth) void
    +WalkInChance(bool hasReception)$ float
  }

  class JobPosting {
    +Guid Id
    +Guid PublisherId
    +EmployeeRole Role
    +int CandidateCount
    +int MinTier
    +int MaxTier
    +DepartmentSkill? MinimumSkillType
    +int? MinimumSkill
    +string? RequiredTrait
    +decimal Fee
    +int SubmittedWeek
    +int ReturnWeek
    +List~Guid~ Results
    +FeeFor(int count, int maxTier)$ decimal
    +MaxCandidates(int recruitmentLevel)$ int
    +IsValid(int currentPrestige, PublisherResearch research) bool
  }

  HiringService ..> JobPosting : resolves
  HiringService ..> CandidatePool : searches
  JobPosting ..> PublisherResearch : checks unlocks
```

### Poaching

```mermaid
classDiagram
  direction TB
  class PoachingService {
    +ReceiveOffer(Employee employee, Guid rivalId, decimal salary) PoachOffer
    +Counter(PoachOffer offer, decimal salary) bool
    +Resolve(PoachOffer offer) void
  }

  class PoachOffer {
    +Guid EmployeeId
    +Guid FromPublisherId
    +Guid ToPublisherId
    +decimal OfferedSalary
    +bool Countered
  }

  PoachingService ..> PoachOffer : creates
  PoachingService ..> RelationLookup : checks counteroffer
```

### Salary and raises

```mermaid
classDiagram
  direction TB
  class SalaryCalculator {
    <<static>>
    +DepartmentAverage(Employee employee, Department department)$ decimal
    +HighestDepartmentAverage(Employee employee)$ decimal
    +CalculatedWeeklySalary(Employee employee)$ decimal
    +WeeklyPay(Employee employee)$ decimal
  }

  class Department {
    <<enumeration>>
    Editing
    Marketing
    Research
  }

  class RaiseService {
    +OnOverallLevelUp(Employee employee) RaiseRequest?
    +Approve(RaiseRequest request) void
    +Refuse(RaiseRequest request, Random rng) bool
    +ResignationChance(float relationAfterRefusal, bool ambitious)$ float
    +GiveVoluntaryRaise(Employee employee, decimal salary) void
  }

  class RaiseRequest {
    +Guid EmployeeId
    +decimal CurrentSalary
    +decimal RequestedSalary
    +int RequestWeek
  }

  Employee ..> SalaryCalculator : uses
  SalaryCalculator ..> Department
  RaiseService ..> SalaryCalculator : prices request
  RaiseService ..> RaiseRequest : creates
```

### Weekly workplace effects

```mermaid
classDiagram
  direction TB
  class MoodModel {
    <<static>>
    +Productivity(float mood)$ float
    +State(float mood)$ MoodState
    +Target(MoodContext context)$ float
    +Step(float mood, MoodContext context)$ float
  }

  class MoodState {
    <<enumeration>>
    Upset
    Content
    Happy
  }

  class MoodContext {
    +bool RoomEssentialsPresent
    +float SharedRoomMood
    +bool PresenceOnly
    +int RoomWindowCount
    +bool OfficeHasStaffRoom
    +int UnmetNeeds
    +bool Overloaded
    +bool RaiseRefusedRecently
    +float TraitModifier
    +float ResearchModifier
  }

  class StressContext {
    +int UnmetNeeds
    +float OverloadStress
    +MoodState Mood
    +bool OfficeHasStaffRoom
    +float StressCareReduction
  }

  Employee ..> MoodModel : uses
  Employee ..> MoodContext
  Employee ..> StressContext
  MoodModel --> MoodState
```

### Aging and retirement

```mermaid
classDiagram
  direction TB
  class AgingRules {
    <<static>>
    +AnnualSkillLoss(int age, Random rng)$ int
    +RetirementChance(int ageOnBirthday)$ float
  }

  Employee ..> AgingRules : uses
```

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `WorkstationId`, `NeedType` | [Offices](Offices.md) | The desk GUID identifies the assigned station. Offices also supplies office-wide shortage types. Rival editors skip facility checks. |
| `PublisherResearch` | [Research](Research.md) | Recruitment level and two independent filter unlocks |
| `RelationLookup` | [Relationships](Relationships.md) | Counteroffer eligibility, post-refusal score and collaboration XP |
| `EditorVacancyService` | [Editors](Editors.md) | Reassign work after a permanent departure only |

All IDs are `Guid` (`System.Guid`). Role data (`Editor`, marketer and researcher work) links back to the `Employee` by `Id`. Editors' trait list lives in Editors; the six traits here are the shared ones.

### Key rules behind the members

#### Recruitment and progression

| Member | Rule |
| --- | --- |
| `CandidateGenerator.Generate()` | Primary department skills by tier: 1: 10–25, 2: 25–40, 3: 40–60, 4: 60–80, 5: 80–100. Starting level by tier: 1–5, 1–10, 5–15, 10–25, 15–30. Every other skill 1–20. 1–3 traits. Preserve [special starting ratings](../Employees.md#starting-skills-and-transfers) for the three editors and tutorial researcher |
| `EmployeeSkillTrack.NextPointCost()` | `current skill × 10` XP, skills 1–100 |
| `LevelingRules.OverallXpFrom()` | 1 overall XP per 10 departmental XP; remainders carry, also across roles |
| `NextLevelCost()` | `current level × 10` overall XP, levels 1–30 |
| `SlotsForLevel()` | Level 1: 1 slot, 5: 2, 15: 3, 25: 4 |
| `XpFor()` | Pitch presented: 10 Scouting. Chapter as editor: 5 each Ideation, Encouragement, Scheduling. Active production week: 5 each Mentoring and Morale per mangaka. Managing: 2 Management per employee per week. Research earns 1 base XP per 10 [credited RP](../Research.md#final-contribution-and-xp), including fractions. Apply the rate to the individual share after the project cap. Promotion: 5 each Creativity, Budgeting, Targeting × campaign size |
| `RelationLookup.XpMultiplier()` | Use `1 + 0.002 × editor–mangaka relation` once for each partner’s work with the other. Preserve fractions. Genre XP stays separate from overall XP. Apply ×1.10 to player main-genre expertise XP only. |
| `JobPosting.FeeFor()` | `$250 + $50 × candidates + tier surcharge` ($100 / $300 / $500 / $1,000 / $5,000 for max tier 1–5). Paid at submission, no refund for a shortage |
| `MaxCandidates()` | 10, or 20 / 30 / 50 after Recruitment I / II / III |
| `JobPosting.IsValid()` | Before charging, recheck current prestige, tier range and count against completed Recruitment upgrades, including saved postings. Require `1 ≤ min tier ≤ max tier ≤ current prestige`. Check minimum skill and trait [filter unlocks](../Research.md#staff-recruitment) independently through `PublisherResearch.IsCompleted()`. Reject locked filters without charging. Tier selection is available from the start. |
| `ResolvePostings()` | Returns up to the requested number of matches after 1–2 weeks |
| `Employee.Hire()` | Add the employer ID to [employment history](../Employees.md#relation). Initialize the relation at 50 only if the ID was new. Rehiring at zero leaves the score absent. |
| `CandidatePool.MonthlyReplacement()` | Replace anyone unemployed 12 months in a row with a new candidate in the same role |
| `RelationLookup.CanCounterPoach()` | Employee–publisher relation above 50 permits a counteroffer. Otherwise the employee leaves automatically on accepting a rival offer. |
| `Dismiss()` | Free, at any time |
| `Leave()` / `StartBurnoutLeave()` | Notify [Teams](../Teams.md#senior-editor-availability) of a lead’s absence or exit first, even with no assigned titles. For a permanent departure, call `EditorVacancyService.OnEditorUnavailable()` once. Send affected titles for [manual or delegated reassignment](../Editors.md#editor-unavailable). Paid leave keeps employment, pay and title assignments. Pause work for four weeks without hiring a substitute. Permanent exits remove wages. |

#### Pay and workplace effects

| Member | Rule |
| --- | --- |
| `SalaryCalculator.CalculatedWeeklySalary()` | `$500 × (highest of the three department averages + overall level) ÷ 48`. Exclude genre expertise. Round only the weekly result, with half cents rounded up. |
| `WeeklyPay()` | Pay `AgreedWeeklySalary`, including leave. Apply the change in weekly wages once to the [expense cache](../Finances%20and%20Economy.md#weekly-operating-expenses) on hire, an agreed pay change or departure. |
| `RaiseService.OnOverallLevelUp()` | Call only after an employed worker gains an overall level. Skill gains alone never call this method. Use the [updated salary benchmark](../Employees.md#salary-and-raises). Return no request if it is at or below agreed salary. Otherwise set RequestedSalary to the benchmark. Keep agreed salary unchanged pending a decision or after refusal if the employee stays. |
| `RaiseService.Refuse()` | Apply the −10 relation change through Relationships once. Use the updated score for one immediate [resignation roll](../Employees.md#refused-raises). On resignation, follow the departure path. Otherwise record LastRaiseRefusedWeek and reduce target mood by 10 for eight weeks. Never reroll during weekly updates or on reload. |
| `ResignationChance()` | Return `(100 − relationAfterRefusal) × 0.005` as a probability. Multiply by 1.5 for Ambitious. Track refusals and resignations by relation band and trait during balance tests. |
| `MoodModel.Productivity()` | 75% + 0.5 percentage points per point of actual mood. Start at 0 mood. |
| `State()` | Below 30 Upset (+1 weekly stress), 30 to below 70 Content (0), 70 and above Happy (−1). Keep fractional mood. |
| `Target()` | Require `RoomEssentialsPresent`. Use `SharedRoomMood` from Offices once. Add up to three windows at +2 each, traits and Staff comfort. Add 5 for a staff room in the full model only. Subtract 10 per unprotected need, 10 for overload and 10 for a recently refused raise. Clamp to 0–100. |
| `Step()` | Missing essentials force actual and target mood directly to 0. Otherwise move up to 5 toward target once per week, including after repairs. |
| `UnprotectedNeeds()` | At weekly close, filter the office shortage types by the employee’s traits once. In year one, apply −10 target mood per missing facility after exemptions. In the full model, reuse the count for stress (+3), relation (−1) and mood target (−10) per remaining facility. A larger deficit in the same facility adds no extra penalties. |
| `UpdateStress()` | Include proposed meeting room stress once at weekly close for an affected working lead only. A functional staff room gives −2 weekly stress once with +5 target mood only in the full model. Apply Stress Care to gains only. Clamp stress to 0–100. [Check balance](../Employees.md#stress) with one outstanding shortage. |
| `StartBurnoutLeave()` | At 100 stress, suspend workplace effects, work and XP. Pay normal wages. Recover 20 stress weekly with no additional staff room recovery. Return at 30 or lower. |
| `AgingRules.AnnualSkillLoss()` | Under 55: none; 55–59: 0–1; 60–64: 0–2; 65+: 1–3 points per skill per year, never below 1. Genre expertise is exempt |
| `RetirementChance()` | Checked six months before each birthday: 55–59 5%, 60–64 15%, 65–69 30%, 70 100%; the employee keeps working during the notice |
| Shared traits | Loyal: +25% relation gains. Workaholic allows one extra assignment without overload penalty. The same overall-level raise rule applies. Ambitious multiplies departmental XP by 1.2 before overall XP conversion, leaves genre XP unchanged and multiplies resignation chance by 1.5 after a refused raise. Brings Lunch, Eats at Desk and Iron Bladder prevent kitchen, dining hall and bathroom penalties respectively. All holders count toward demand |

---

## Relation diagram

How Employees connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Employees"]
    direction TB
    OFF["<b>Offices</b><br/>workstations, office needs, windows,<br/>staff room, reception"]
    RES["<b>Research</b><br/>recruitment limits and filters,<br/>Staff comfort, Stress care, Editor training"]
    PRE["<b>Prestige</b><br/>highest searchable tier"]
    RELI["<b>Relationships</b><br/>counteroffers and collaboration XP"]
    PUB["<b>Publishers</b><br/>rival hiring and poaching"]
    WORK["<b>Editors</b>, <b>Marketing</b>, <b>Research</b><br/>work performed for XP"]
    EVT["<b>Events</b><br/>title and marketing effects"]
    CAL["<b>Calendar</b><br/>weekly mood and stress, monthly pool,<br/>birthdays and yearly aging"]
  end

  EM(["<b>Employees</b>"])

  subgraph OUT["Reads from Employees"]
    direction TB
    ED["<b>Editors</b><br/>editor skills, slots and vacancies"]
    MKT["<b>Marketing</b><br/>marketer skills and slots"]
    RESO["<b>Research</b><br/>researcher skill and productivity"]
    FIN["<b>Finances</b><br/>agreed wages, payroll changes and fees"]
    REL["<b>Relationships</b><br/>employment, raises, shortages,<br/>overload and burnout"]
    TEAM["<b>Teams</b><br/>staff list, leave, return and exit"]
    PUBO["<b>Publishers</b><br/>shared candidate pool"]
  end

  OFF --> EM
  RES --> EM
  PRE --> EM
  RELI --> EM
  PUB --> EM
  WORK --> EM
  EVT --> EM
  CAL --> EM
  EM --> ED
  EM --> MKT
  EM --> RESO
  EM --> FIN
  EM --> REL
  EM --> TEAM
  EM --> PUBO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#7c3aed,stroke:#4c1d95,color:#ffffff
  class CAL setup
  class RELI,WORK,ED,REL,TEAM people
  class MKT aud
  class OFF,RES,RESO,FIN co
  class PRE,PUB,EVT,PUBO comp
  class EM core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Offices → Employees | Stations for player staff, room essentials and shared room mood scores for the occupied office tier, [capped room window count](../Offices.md#door-and-window-counts), functional staff room, reception and final shortage types. All staff count toward demand. Filter [penalties](../Employees.md#office-needs) by trait at weekly close. |
| Research → Employees | Recruitment I–III raise posting limits; skill and trait filters unlock separately; Staff comfort adds mood, Stress care cuts stress gain, Editor training adds XP |
| Prestige → Employees | Current prestige caps the highest tier you can search for |
| Relationships → Employees | Counteroffers above 50 employee–publisher relation. Apply the editor–mangaka XP multiplier only to work with that partner. |
| Publishers → Employees | Rivals recruit editors only and use simplified staffing. Relegation can trigger temporary overload. |
| Editors / Marketing / Research → Employees | Work done in each role earns XP in that role's skills |
| Events → Employees | Four-week editor events affect one assigned title. Marketer events affect marketing productivity. |
| Calendar → Employees | Weekly mood and stress, monthly pool replacement, retirement notices before birthdays, yearly skill loss |
| Employees → Editors / Marketing / Research | Skills, level, slots, mood-scaled productivity and availability for each role. Route lost editor coverage to Editors once. |
| Employees → Finances | Posting fees, weekly wages and immediate payroll changes on hire, departure or agreed salary change |
| Employees → Relationships | Base +1 per month employed. Approved (+5), voluntary (+3) and refused (−10) raises. −1 per unprotected shortage and per overloaded week. −5 on entering burnout. Relationships applies gain modifiers. |
| Employees → Teams | Staff, departures, leave and return. Resume delegation only for the currently appointed lead. Management XP remains with Employees. |
| Employees → Publishers | The shared candidate pool all publishers hire from |
