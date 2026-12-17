# Relationships — System Diagrams

**Source document:** [Relationships](../Relationships.md)

## What this system does

Relationships tracks three separate scores from 0 to 100, each between two parties:

| Relation | Starts at | What it does |
| --- | --- | --- |
| **Employee–publisher** (called editor–publisher for editors) | 50 | Above 50, you can counter when a rival tries to poach the employee |
| **Mangaka–publisher** | 0 until the first signing | Changes how likely a renewal is accepted; you can only approach a mangaka yourself if you signed them before and this is above 0; breaks ties between equal bids |
| **Editor–mangaka** | 0 | Every point adds 0.2% to the XP both earn from working together |

The prototype uses [one central dictionary](../Relationships.md#score-storage) per campaign. Store each positive score once. One action can change several pairs through distinct triggers. Apply Loyal only to employee or mangaka gains with their publisher, Fickle only to mangaka gains with their publisher and Morale only to editor–mangaka gains. Losses are unchanged.

---

## Simulation and performance

```mermaid
flowchart TB
  A["Decision, signing or publication"] --> K["Resolve one typed pair per trigger"]
  W["Weekly · due deadlines and staff checks"] --> K
  M["Monthly · current employees"] --> K
  Y["Year end · credited wins"] --> K
  K --> B["Read score or zero · apply change · clamp"]
  B --> P{"Above zero?"}
  P -->|Yes| S["Store score"]
  P -->|No| D["Remove key if present"]
```

**[Work selection](../Calendar%20and%20Simulation.md#period-processors).** The period processors dispatch [scheduled changes](../Relationships.md#processing). Resolve publications before checking missed slots. Use employment assignments for monthly gains so a score of zero can recover. Look up only affected pairs.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Performance</strong></span> **[Central dictionary checks](../Performance.md#relation-storage).** Use direct pair lookups in scheduled work. Profile full partner lists separately. Count reads, writes, removals and duplicate events. Verify that 6 − 10 removes the key, a later read returns zero and a monthly employee gain restores 1 before modifiers. A qualifying final chapter can earn several distinct gains. Replaying the same event adds none.

## Class diagram

```mermaid
classDiagram
  direction TB

  class RelationBook {
    -Dictionary~RelationKey, float~ scores
    +ActiveCount() int
    +TryGetValue(RelationKey key, out float score) bool
    +Apply(RelationKey key, float delta) float
  }
  class RelationKey {
    <<struct>>
    +RelationType Type
    +Guid FirstPartyId
    +Guid SecondPartyId
  }
  class RelationType {
    <<enumeration>>
    EmployeePublisher
    MangakaPublisher
    EditorMangaka
  }
  RelationBook ..> RelationKey : indexes by
  RelationKey --> RelationType
```

Use an immutable value key with equality and hashing over all three fields in [role order](../Relationships.md#score-storage). Store only positive floats. Use `TryGetValue` for a single lookup. A missing pair reads as zero. Only a first hire at that publisher initializes 50, without gain modifiers. A signing at zero earns the new-title gain.

### Updates and queries

```mermaid
classDiagram
  direction TB
  class RelationService {
    +Trigger(RelationKey key, RelationTrigger trigger) float
    +SignAboveAsk(RelationKey key, decimal offer, decimal adjustedAsk) float
    -BaseChange(RelationTrigger trigger) float
    -GainMultiplier(RelationKey key) float
  }
  class RelationLookup {
    +CanApproach(Guid publisherId, Guid mangakaId) bool
    +RenewalModifier(Guid publisherId, Guid mangakaId) float?
    +TieBreakScore(Guid publisherId, Guid mangakaId) float
    +CanCounterPoach(Guid publisherId, Guid employeeId) bool
    +XpMultiplier(Guid editorId, Guid mangakaId) float
  }
  RelationService --> RelationBook : applies changes
  RelationLookup --> RelationBook : reads only
```

`RelationService` validates the trigger against the pair type. Read the relevant traits or Morale only for gains. Return the clamped score from the update so a refused raise can use it immediately. Lookup methods construct keys in role order even when the caller supplies the publisher first.

### Trigger reference

**Employee–publisher**

`FirstHire`, `MonthEmployed`, `RaiseApproved`, `VoluntaryRaise`, `RaiseRefused`, `UnmetOfficeNeedWeek`, `OverloadedWeek`, `EmployeeBurnout`.

**Mangaka–publisher**

`NewMangaAtZero`, `NewMangaPositiveScore`, `PitchDeclined`, `ContractCompleted`, `ContractRenewed`, `SignedAboveAsk`, `BreakGranted`, `MangakaAwardWon`, `BreakRefused`, `NegotiationWalkAway`, `ContractBroken`, `CanceledBeforeConclusion`.

**Editor–mangaka**

`BeganMangaTogether`, `ChapterPublished`, `ChapterScored80`, `ArcCompleted`, `MangaCompleted`, `AwardWonTogether`, `DeadlineMissed`, `MangakaBurnout`, `MangaCanceled`.

### Types owned by other systems

The shared book stores IDs, relation type and positive scores. [Employees](Employees.md#class-diagram) owns staff and hire history, [Mangaka](Mangaka.md#class-diagram) owns mangaka and [Publishers](Publishers.md#class-diagram) owns publishing companies. Other systems read scores through `RelationLookup`.

All IDs are `Guid` (`System.Guid`).

### Key rules behind the members

| Member | Rule |
| --- | --- |
| First hire and signing | Initialize the employee pair to 50 only on first hire. Both other pair types start at zero. A pitch alone creates no score. |
| `RelationBook.Apply()` | Clamp to 0–100, keep fractions, remove zero and return the resulting score. |
| `RelationBook.ActiveCount()` | Return `scores.Count` in constant time for the [Performance panel](../Performance.md#debug-view) and [Console](../Performance.md#debug-console). No iteration, duplicate count or gameplay update. |
| `RelationBook.TryGetValue()` | Missing means zero. No entry on viewing, scouting, receiving or accepting a pitch for negotiation. |
| `GainMultiplier()` | Gains only: Loyal +25% (employee or mangaka with the publisher), Fickle −25% (mangaka–publisher), editor–mangaka +0.5% per Morale point |
| `BaseChange()` employee–publisher | +1 per month employed; raise approved +5, voluntary +3, refused −10; −1 per [unprotected shortage](../Employees.md#office-needs) per week; −1 per week of unprotected player overload; burnout −5 |
| `BaseChange()` mangaka–publisher | New title at zero +30, otherwise +10. Apply at signing or once when existing salary covers the accepted title. Pending agreements wait for activation. Declined pitch −10 (floor 0); completed contract +5; renewal +3; break granted +5, refused −10; mangaka award +10; −10 only at −100 acceptance. Breaking a contract costs 30, plus 20 only for a serialized cancellation before Conclusion. No cancellation penalty for expiry, discontinuation or rival bankruptcy |
| `SignAboveAsk()` | +1 per full 5% over the adjusted ask, capped at +10 before modifiers. Use the score before signing bonuses to choose the new-title gain. |
| `BaseChange()` editor–mangaka | New manga +2; each chapter +0.25 (+0.25 more at 80+); arc completed +3; manga completed +10 (one-shots skip the arc bonus); award together +5; [each missed scheduled slot](../Relationships.md#missed-publication-deadlines) −2 including approved delays; mangaka burnout −5; canceled manga −10 |
| `CanApproach()` | Prior signing and a positive score. Check on opening and submission. The current publisher may counter at any score |
| `RenewalModifier()` | [Renewal bands](../Relationships.md#renewal-acceptance) apply once per negotiated offer. Zero refuses immediately (null). Skip for initial signings, competing counterbids and automatic Conclusion adjustments. Only a signed renewal earns +3. |
| `TieBreakScore()` | The existing score with each tied bidder, read before any signing gains; no record is created just for a tie |
| `CanCounterPoach()` | Employee–publisher score above 50 |
| `XpMultiplier()` | Linear prototype: `1 + 0.002 × score` (relation 50 → +10%). Alternatives: `0.4 × score − 10` % or `0.005 × score²` % |

---

## Relation diagram

How Relationships connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Relationships"]
    direction TB
    EMP["<b>Employees</b><br/>months employed, raises, needs,<br/>overload, burnout"]
    CON["<b>Contracts</b><br/>signings, renewals, above-ask,<br/>walk-aways, cancellations"]
    MAN["<b>Manga</b><br/>chapters, deadlines, arcs, completion, cancellation"]
    ED["<b>Editors</b><br/>declined pitches, Morale"]
    EVT["<b>Events</b><br/>break requests"]
    AW["<b>Awards</b><br/>credited publisher and shared wins"]
    MK["<b>Mangaka</b><br/>Loyal, Fickle, burnout"]
    CAL["<b>Calendar</b><br/>weekly, monthly and annual dispatch"]
  end

  R(["<b>Relationships</b>"])

  subgraph OUT["Reads from Relationships"]
    direction TB
    CONO["<b>Contracts</b><br/>renewal modifier, approach check, tiebreaks"]
    EMPO["<b>Employees</b><br/>counteroffers, resignation, editor XP"]
    MKO["<b>Mangaka</b><br/>skill XP multiplier"]
    PUB["<b>Publishers</b><br/>approach eligibility"]
  end

  EMP --> R
  CON --> R
  MAN --> R
  ED --> R
  EVT --> R
  AW --> R
  MK --> R
  CAL --> R
  R --> CONO
  R --> EMPO
  R --> MKO
  R --> PUB

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#7c3aed,stroke:#4c1d95,color:#ffffff
  class CAL setup
  class EMP,ED,MK,EMPO,MKO people
  class CON,MAN,CONO,PUB pub
  class EVT,AW comp
  class R core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Calendar → Relationships | Dispatch scheduled triggers through existing processors. |
| Employees → Relationships | First hire, monthly employment, raise decisions, unmet office needs, overload and burnout |
| Contracts → Relationships | First and later signings, renewals, above-ask signings, walk-aways, completed and broken contracts |
| Manga → Relationships | Starting a series together, chapters, 80+ scores, missed slots, finished arcs and titles, cancellations |
| Editors → Relationships | Declining a previously signed mangaka's pitch; Morale raises editor–mangaka gains |
| Events → Relationships | Granted or refused break requests |
| Awards → Relationships | For Mangaka of the Year, apply the base +10 using [Awards](../Awards.md#mangaka-and-publisher-awards)’ saved `AwardResult.WinnerPublisherId`. A shared win separately grants +5 to the credited editor–mangaka pair. |
| Mangaka → Relationships | Loyal and Fickle scale gains; burnout lowers the editor–mangaka score |
| Relationships → Contracts | Renewal acceptance points, whether you may approach a mangaka, and bid tiebreaks |
| Relationships → Publishers | Profile approach eligibility. Contracts checks availability separately. |
| Relationships → Employees | A score above 50 allows a counteroffer. On a refused raise, return the score after −10 for the single [resignation roll](../Employees.md#refused-raises). |
| Relationships → Mangaka / Employees | The editor–mangaka score raises both people's XP from working together |
