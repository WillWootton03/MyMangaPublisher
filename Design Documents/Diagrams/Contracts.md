# Contracts — System Diagrams

**Source document:** [Contracts](../Contracts.md)

## What this system does

A contract is the agreement between a publisher and a mangaka. It sets three things: **pay**, **release schedule** and **how long it lasts**. Nothing is published without one.

**Five contract types.** You start with one-shots only; Research unlocks the rest.

| Type | What it covers | Pay |
| --- | --- | --- |
| One-shot | One chapter over four weeks | 2× the monthly chapter fee |
| Per chapter | A set number of chapters | A fee per chapter |
| Per arc | One story arc | 95% of the normal rate |
| Per time period | A salary for a set number of weeks | Continues even between series |
| Per completed manga | One whole title | 10% off the chapter rate |

Pay starts from the mangaka's average skill × $1,000 a year. Pay is fixed at signing or renewal and paid weekly. During a [postponement](../Contracts.md#weekly-installments), pause only unpaid production installments. Time-period salaries continue.

**Getting a signature** works one of two ways:

- **Direct negotiation.** Check existing salary coverage first. A covered pitch reuses that salary without another negotiation or payroll entry. Other eligible incoming pitches and the one-time serialization invitation allow up to three offers. The mangaka has a private request: an asking tier from their fans and last manga quality, a preferred contract type and a length. The editor's Negotiation skill gives you an estimate of it. Each offer is scored on pay, contract type, length and how many tries you've used.
  - 100 or more signs at once.
  - Scores strictly between 0 and 100 get one percentage roll on offers 1 and 2. Offer 3 must reach 100. Scores at or below zero fail.
  - −100 means the mangaka walks away.
- **Weekly bidding when you or rivals approach a free mangaka.** Everyone gets one offer a week for up to three weeks. Only the leader can win. Scores from 70 to below 100 get one roll. At 100 or higher the leader wins automatically. A contest ending without a winner triggers a four-week recruitment break.

**What happens at the end of a contract.** Contracts also handle:

- renewals
- rivals' advance offers near the end of a contract
- coverage for the Conclusion arc
- the one-shot catalog, which can turn a good one-shot into a series later
- early cancellation, with a 20% fee and relation penalties

---

## Simulation and performance

```mermaid
flowchart TB
  A["Active agreements and live bids"] --> B["Resolve due bids once, then process expiries and payroll"]
  B -.-> C["Performance · batch time and counts"]
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** The [WeeklyProcessor](../Calendar%20and%20Simulation.md#period-processors) calls `ContractBook.AdvanceWeek` once per publisher. Return due installments and the next-week subtotal to Finances in one batch. Refresh installments while visiting active agreements. Read cached costs for budget displays. Resolve only open weekly contests and due coverage decisions. Schedule one prompt per qualifying title. The [tutorial hold](../Contracts.md#tutorial-serialization-hold) waits for Mission 14 before scheduling. Check only waiting invitations on unlock and due invitations on expiry. Recheck pending advance agreements on actual contract expiry. Keep them out of active payroll.

**[Performance check](../Performance.md#failure-rules).** Count contracts visited, charges, reservations and bids. Compare the cache with a fresh sum in tests. Delay a chapter and verify unpaid production installments pause while salary continues. Reload before a prompt and during a pending agreement. Verify one invitation and no premature charge. A reserved editor counts even if no other slot is free. With no eligible replacement, release the mangaka immediately. Reload before the final round of a two-week contest. Verify one resolution, no third round and no duplicate break or activation.

## Serialization and future contracts

```mermaid
flowchart TB
  QUAL["Quality 60+ on release"] --> P["First qualification only"]
  SOLD["Monthly top 25% by copies<br/>Round position up · include all ties"] --> P
  P --> T{"Mission 10 during tutorial?"}
  T -->|No| Q["Week after qualification · prompt once"]
  T -->|Yes| H["Reserve original mangaka · no countdown"]
  H --> J["Prompt once the week after Mission 14 and qualification"]
  J -->|unlocked| UI
  J -->|locked| HOLD["Keep invitation while researching"]
  HOLD -->|Per chapter contracts complete| UI
  J -->|decline| B
  HOLD -->|decline| B
  Q -->|already unlocked| UI["Enable Negotiate now"]
  Q -->|locked| RP["Hold mangaka for two weeks of research"]
  RP -->|unlocked by final step| UI
  RP -->|deadline missed| FREE["Normal market immediately · no break"]
  FREE --> W
  UI -->|player clicks| D["Direct negotiation · up to 3 offers"]
  Q -->|decline| B["Block offers for 4 full weeks"]
  D -->|ends unsigned| B
  D -->|sign| S["Create linked series with original plan"]
  B --> W["Later catalog approach · check eligibility"]
  W --> C["Weekly bidding only"]
  C -->|player wins| S
  C -->|no winner| B
```

```mermaid
flowchart TB
  OPEN["Live advance contest"] --> ROUND["Resolve this week’s bids once before expiry"]
  ROUND --> WIN{"Winner?"}
  WIN -->|yes| B["Save terms and reserve editor capacity"]
  WIN -->|no| LAST{"Actual expiry, third round<br/>or no bidders left?"}
  LAST -->|no| NEXT["Wait until next week"]
  NEXT --> ROUND
  LAST -->|yes| BREAK["Release reservations and start four-week break"]
  B --> C["Current contract ends after any Conclusion extension"]
  C --> D{"Mangaka available, affordable and editor slot ready?"}
  D -->|yes| E["Activate once at agreed terms"]
  D -->|no| F["Release reservation and return eligible mangaka immediately"]
```

## Class diagram

### Signed terms

```mermaid
classDiagram
  direction TB
  class Contract {
    +Guid Id
    +Guid PublisherId
    +Guid MangakaId
    +Guid? MangaId
    +Guid? LinkedOneShotId
    +Guid HandlingEditorId
    +ContractType Type
    +ContractStatus Status
    +PublicationSchedule Schedule
    +decimal AgreedTotal
    +decimal RatePerChapter
    +decimal AnnualSalary
    +int ChapterCount
    +int ChaptersDelivered
    +ArcType? CoveredArc
    +int StartWeek
    +int? EndWeek
    +bool AutoExtendedForConclusion
    +InstallmentSchedule Installments
    +IsActive() bool
    +CoversChapter(int chapterNumber) bool
    +RemainingValue() decimal
    +CurrentArcRemainingValue() decimal
    +IsInFinalTenPercent(int currentWeek) bool
    +RecordDelivery() void
    +ExtendChapters(int extra) void
    +ExtendWeeks(int extraWeeks) void
    +RemoveUnusedChapters() void
    +SetStatus(ContractStatus status) void
  }
  class ContractType {
    <<enumeration>>
    OneShot
    PerChapter
    PerArc
    PerTimePeriod
    PerCompletedManga
  }
  class ContractStatus {
    <<enumeration>>
    Active
    Completed
    Expired
    Canceled
  }
  Contract *-- InstallmentSchedule
  Contract --> ContractType
  Contract --> ContractStatus
```

### Active payroll

```mermaid
classDiagram
  direction TB
  class ContractBook {
    +Guid PublisherId
    +List~Contract~ Active
    +Add(Contract contract) void
    +Remove(Guid contractId) void
    +Find(Guid contractId) Contract
    +SalaryCovering(Guid mangakaId, int week) Contract?
    +AdvanceWeek(int week) PayrollBatch
  }
  class InstallmentSchedule {
    +decimal PaidToDate
    +decimal CarriedRemainder
    +int PausedWeeks
    +bool IsPaused
    +NextInstallment(Contract contract, int week) decimal
    +Pay(decimal amount) void
    +Pause() void
    +Resume() void
    +RemainingUnpaid(Contract contract) decimal
  }
  class PayrollBatch {
    +List~Installment~ Due
    +decimal NextWeekTotal
  }
  class Installment {
    +Guid ContractId
    +int Week
    +decimal Amount
  }
  ContractBook o-- Contract
  ContractBook ..> PayrollBatch : returns
  PayrollBatch o-- Installment
  Contract *-- InstallmentSchedule
```

### Pricing and scope

```mermaid
classDiagram
  direction TB
  class ContractPricing {
    <<static>>
    +BaseAnnualValue(decimal averageSkill)$ decimal
    +ChapterRate(decimal annualValue, PublicationSchedule schedule)$ decimal
    +OneShotPrice(decimal annualValue)$ decimal
    +PerArcPrice(decimal chapterRate, int arcChapters)$ decimal
    +WholeMangaRate(decimal chapterRate)$ decimal
    +SalaryForWeeks(decimal annualValue, int weeks)$ decimal
    +NegotiationDiscount(int negotiation, bool smoothTalker)$ decimal
    +ApplyModifiers(decimal price, PriceContext context)$ decimal
  }
  class PriceContext {
    +decimal DifficultyMultiplier
    +bool IsLegend
    +int ContractCostResearchLevel
    +decimal EventMultiplier
    +decimal NegotiationDiscount
  }
  ContractPricing ..> PriceContext : reads
```

### Requests and estimates

```mermaid
classDiagram
  direction TB
  class MangakaRequest {
    +Guid MangakaId
    +int AskingTier
    +ContractType PrimaryType
    +ContractType SecondaryType
    +decimal TotalAsk
    +int RequestedLength
    +AskingTierFor(int personalFans, float? lastQuality)$ int
    +RollPreference(int tier, Random rng)$ ContractType[]
    +RollLength(int projected, Vector2 range, Random rng)$ int
    +AdjustedAsk(int offeredLength) decimal
  }
  class OfferEstimate {
    +decimal CompensationMin
    +decimal CompensationMax
    +int LengthMin
    +int LengthMax
    +decimal PrefillCompensation
    +int PrefillLength
    +Generate(MangakaRequest request, int skill, Random rng)$ OfferEstimate
    +MaxError(int negotiation)$ float
  }
  OfferEstimate ..> MangakaRequest : estimates
```

### Scoring offers

```mermaid
classDiagram
  direction TB
  class OfferScorer {
    +PayPoints(decimal offered, decimal adjustedAsk)$ float
    +TypePenalty(ContractType offered, MangakaRequest request)$ float
    +DurationPenalty(int requested, int offered)$ float
    +TurnPenalty(int previousSubmissions)$ float
    +PrestigeModifier(int publisherPrestige, int preferredPrestige)$ float
    +Score(ContractOffer offer, MangakaRequest request, float? renewalModifier) float
  }
  class ContractOffer {
    +Guid PublisherId
    +ContractType Type
    +PublicationSchedule Schedule
    +decimal Compensation
    +int Length
    +int SubmissionNumber
  }
  OfferScorer ..> ContractOffer
  OfferScorer ..> MangakaRequest
```

### Direct negotiation

`DirectNegotiation`, `BiddingContest` and `PendingAgreement` are alternative stages of the [shared opportunity](Publishers.md#opportunity-lookup). Look up the enclosing record by its stable GUID. Preserve the accepted idea if needed for manga creation. `DirectNegotiation.EditorId` identifies the negotiating editor. Look up the reserved editor on the opportunity using the offer’s publisher ID.

```mermaid
classDiagram
  direction TB
  class DirectNegotiation {
    +Guid MangakaId
    +Guid PublisherId
    +Guid EditorId
    +MangakaRequest Request
    +OfferEstimate Estimate
    +List~ContractOffer~ Offers
    +AttemptsLeft() int
    +bool IsRenewal
    +bool IsGuidedTutorial
    +NegotiationOutcome Outcome
    +SubmitOffer(ContractOffer offer, Random rng) NegotiationOutcome
    +Feedback(ContractOffer offer) List~string~
    +GuaranteedPrice() decimal
    +GuidedOffer() ContractOffer
  }
  class NegotiationOutcome {
    <<enumeration>>
    Open
    Signed
    Rejected
    WalkedAway
    Closed
  }
  DirectNegotiation *-- MangakaRequest
  DirectNegotiation *-- OfferEstimate
  DirectNegotiation o-- ContractOffer
  DirectNegotiation --> NegotiationOutcome
  DirectNegotiation ..> OfferScorer
```

### Weekly bids

```mermaid
classDiagram
  direction TB
  class BiddingContest {
    +Guid MangakaId
    +bool IsAdvanceOffer
    +int Week
    +List~Bid~ Bids
    +Dictionary~Guid, int~ AttemptsByPublisher
    +HashSet~Guid~ LockedOut
    +SubmitBid(Bid bid) void
    +RankBids(RelationLookup relations, Random rng) List~Bid~
    +AcceptanceChance(float score)$ float
    +ResolveWeek(RelationLookup relations, Random rng) Bid?
    +Close() void
  }
  class Bid {
    +ContractOffer Offer
    +float Score
    +bool Eliminated
  }
  class RivalBidPolicy {
    +IsEligibleTarget(Mangaka mangaka, int currentWeek) bool
    +InterestChance(int askingTier, int rivalPrestige)$ float
    +RollInterest(int askingTier, int rivalPrestige, Random rng) bool
    +OpeningTarget(int bestScouting, Random rng)$ float
    +WeeklyIncrease(PublisherStyle style, int week)$ float
  }
  BiddingContest o-- Bid
  Bid *-- ContractOffer
  BiddingContest ..> OfferScorer
  RivalBidPolicy ..> Bid : creates
```

### Advance offers and renewals

```mermaid
classDiagram
  direction TB
  class PendingAgreement {
    +Guid CurrentContractId
    +Bid WinningBid
  }
  class RenewalService {
    +CheckAdvanceOffers(Contract contract, int currentWeek) BiddingContest
    +OpenRenewal(Contract contract) DirectNegotiation
    +ActivatePending(PendingAgreement pending, int week) Contract?
    +OnExpiry(Contract contract) ExpiryResult
    +OnSalaryExpiryMidChapter(Contract contract) ExpiryResult
  }
  class ExpiryResult {
    <<enumeration>>
    Renewed
    Discontinued
    MangakaReleased
    ExtendedForConclusion
  }
  RenewalService ..> BiddingContest : opens
  RenewalService ..> DirectNegotiation : renews
  RenewalService --> ExpiryResult
  BiddingContest ..> PendingAgreement : advance winner
  PendingAgreement --> Bid : accepted terms
  RenewalService ..> PendingAgreement : checks on expiry
```

### Endings and cancellation

```mermaid
classDiagram
  direction TB
  class ConclusionCoverage {
    +OnEndingNotice(Contract contract, int conclusionLength) CoverageDecision
    +Continue(Contract contract, int conclusionLength) void
    +Discontinue(Contract contract) void
    +AutoExtendDuringConclusion(Contract contract, int chaptersLeft) void
    +AdjustPerChapter(Contract contract, int conclusionLength) void
  }
  class CoverageDecision {
    <<enumeration>>
    AlreadyCovered
    AwaitContinueOrDiscontinue
    NegotiateFinalArc
  }
  class CancellationService {
    +EarlyTerminationFee(Contract contract)$ decimal
    +Cancel(Contract contract, bool beforeConclusion) decimal
  }
  ConclusionCoverage --> CoverageDecision
  ConclusionCoverage ..> Contract : extends
  CancellationService ..> Contract : ends
```

### One-shot catalog and recruitment

```mermaid
classDiagram
  direction TB
  class OneShotCatalog {
    +List~OneShotEntry~ Entries
    +Qualifies(Manga oneShot, bool inClosedMonthTopQuarter)$ bool
    +Add(Manga oneShot) void
    +IsBlocked(OneShotEntry entry) bool
    +ReserveForTutorial(OneShotEntry entry) void
    +SchedulePrompt(OneShotEntry entry, int dueWeek) void
    +OnTutorialEnded(OneShotEntry entry) void
    +OnResearchUnlocked(OneShotEntry entry) void
    +OnResearchDeadline(OneShotEntry entry) void
    +OfferSerialization(OneShotEntry entry) DirectNegotiation
    +RetrySerialization(OneShotEntry entry) BiddingContest
  }
  class OneShotEntry {
    +Guid MangaId
    +Guid MangakaId
    +Guid PublisherId
    +int Quality
    +int ListedWeek
    +SerializationState Invitation
  }
  class SerializationState {
    <<enumeration>>
    HeldForSuperhero
    Scheduled
    TutorialResearchPending
    WaitingForResearch
    ReadyToNegotiate
    Negotiating
    Closed
  }
  OneShotEntry --> SerializationState
  class RecruitmentRules {
    +IsAvailable(Mangaka mangaka, ContractBook contracts, int week)$ bool
    +AvailableContractTypes(PublisherResearch research)$ List~ContractType~
  }
  OneShotCatalog o-- OneShotEntry
  OneShotCatalog ..> DirectNegotiation : first invitation
  OneShotCatalog ..> BiddingContest : later approach
  OneShotCatalog ..> RecruitmentRules
  RecruitmentRules ..> RelationLookup : checks relation
  RecruitmentRules ..> BiddingContest : gates entry
```

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `Manga`, `PublicationSchedule` | Manga | Covered title, schedule, one-shot results |
| `ArcType` | Story Arcs | The arc a per-arc contract covers |
| `Mangaka` | Mangaka | Skills, fans, traits, preferred prestige, Legend status |
| `RelationLookup` | Relationships | Renewal modifier, approach check, tiebreaks |
| `PublisherResearch` | Research | Unlocked contract types, Contract costs level |
| `PublisherStyle` | Publishers | Rival bid increases |
| `Vector2` | Unity | Duration range from Mangaka traits |

All IDs are `Guid` (`System.Guid`).

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `BaseAnnualValue()` | Mean of the six skills × $1,000 |
| `ChapterRate()` | Annual value ÷ releases per year (48, 24 or 12) |
| `OneShotPrice()` | 2× the monthly chapter fee |
| `PerArcPrice()` | Chapter rate × 0.95 × locked arc chapters |
| `WholeMangaRate()` | Chapter rate × 0.90, paid each cycle |
| `SalaryForWeeks()` | Annual value × contracted weeks ÷ 48 |
| `NegotiationDiscount()` | 0.2% per Negotiation point; Smooth Talker adds 5 percentage points |
| `ApplyModifiers()` | Difficulty multiplier once, Legend × 10, −2% per Contract costs research level, events such as the 1991 −10% |
| `InstallmentSchedule.NextInstallment()` | One-shot over four weeks; chapter fee over its 1, 2 or 4 weeks; arc total over the arc's weeks; salary ÷ 48 weekly. Rounding carried so a cycle pays exactly. Paused production stops production installments; salary continues |
| `AskingTierFor()` | Average of the fan tier and last-quality tier, rounded down; debut = tier 1 |
| `RollPreference()` | Tier 1: 70% one-shot / 30% per chapter … tier 5: 70% whole manga / 30% per arc. Rolled once per negotiation |
| `RollLength()` | Projected remaining chapters or weeks × a roll within the trait range (default 70–130%), rounded up. Hidden from the player |
| `AdjustedAsk()` | Derive the unrounded unit rate from `TotalAsk ÷ RequestedLength` and multiply by the offered length for chapter and salary deals. Fixed scopes retain the original ask. |
| `DirectNegotiation.AttemptsLeft()` | While open, subtract submitted offers from the three-offer limit. An edited draft consumes no turn. A closed negotiation has no attempts. |
| `Bid.Offer.PublisherId` | Use the offer’s publisher for ranking, prior submissions, reservations and lockouts. |
| `PayPoints()` | `200 × offered ÷ adjusted ask − 100` |
| `TypePenalty()` | Primary 0, secondary 25, other eligible type 65 |
| `DurationPenalty()` | `25 × abs(offered − requested) ÷ requested` |
| `TurnPenalty()` | −15 per previous submission |
| `PrestigeModifier()` | Below the preferred tier −20 (player only), equal 0, above +20 |
| `Score()` | Pay − penalties + renewal modifier; floored at −100, no upper limit |
| `DirectNegotiation.SubmitOffer()` | −100 ends the negotiation (−10 relation). Above −100 through 0 fails. Only offers 1–2 roll at scores strictly between 0 and 100. Offer 3 declines below 100. At 100+ sign. |
| `GuaranteedPrice()` | Each failed round raises the signing price by 7.5% of the adjusted ask |
| `OfferEstimate.MaxError()` | `(100 − Negotiation) ÷ 2` percent; endpoints drawn between the limit and the true request |
| `BiddingContest.ResolveWeek()` | Compare unrounded scores. Resolve ties by relation, then a saved random draw. Only the leader gets a chance. Below 70 skips the roll. `70 ≤ score < 80` gives 30%, `80 ≤ score < 90` gives 40%, `90 ≤ score < 100` gives 50%. At 100+ the leader wins without rolling. Lock out after three failed submissions or immediately at −100. |
| `Close()` | Close after three rounds, elimination of all bidders or [actual contract expiry for advance bids](../Contracts.md#weekly-acceptance-check), whichever comes first. Without a winner, release reservations and start the four-week break once. A check with no bids causes no break. Preserve a winning advance reservation. |
| `RivalBidPolicy.IsEligibleTarget()` | Asking tier 4–5, a top-10 title by calendar-year sales, or a December award (January–June only) |
| `InterestChance()` | `10% × asking tier + 5% × rival prestige` |
| `OpeningTarget()` | Uniform from 0.75 × the rival's best Scouting to 100 |
| `WeeklyIncrease()` | Safe +5 / +10%, Niche +10 / +20%, Trend Chaser +15 / +30%, Talent Hunter +20 / +40% in weeks 2 / 3 |
| `RenewalService.CheckAdvanceOffers()` | Once when a whole-title deal enters the Conclusion or a fixed term enters its last 10% |
| `OnExpiry()` | Mid-arc: renew or Discontinued. An ordinary renewal opens no weekly contest by itself |
| `OnSalaryExpiryMidChapter()` | Outside an unfinished Conclusion: stop at once, pay covered weeks, discard the unfinished chapter, Discontinued |
| `ConclusionCoverage.OnEndingNotice()` | Whole-title deals already cover it. If coverage ends exactly at the notice, choose Continue or Discontinue. Confirm chapter or salary coverage at the existing rate. Negotiate a new per-arc deal for the Conclusion. A failed negotiation discontinues the title |
| `AutoExtendDuringConclusion()` | Once the Conclusion is underway, coverage extends at the existing rate for the remaining work only |
| `AdjustPerChapter()` | Remove unused chapters at completion. Extend only when active coverage runs out during the Conclusion, at the existing rate |
| `EarlyTerminationFee()` | 20% of unpaid value (whole-manga deals: current arc only). Relation −30, another −20 only for a serialized title canceled before the Conclusion starts. A one-shot incurs −30 only |
| `RelationLookup.CanApproach()` | Relationships owns the prior signing and positive relation check. For a player approach, check before opening and submitting. An incumbent may counter an advance offer at any relation. |
| `RecruitmentRules.IsAvailable()` | Exclude retired mangaka and block new signings or renewals after [retirement confirmation](../Mangaka.md#retirement-and-replacement). Check current contracts, recruitment breaks and [catalog reservations](../Contracts.md#tutorial-serialization-hold). Only the reserved invitation bypasses its own hold. Also verify contract unlocks before offering terms. |
| `ContractBook.SalaryCovering()` | On pitch acceptance, check current salary coverage with this publisher for the mangaka. Reuse covered terms and apply one new-title gain. Otherwise negotiate if eligible. On a [missed pitch deadline](../Contracts.md#missed-pitch-research-deadlines), check which path the pitch took. For pre-existing coverage, drop the proposal and resume paid rest without calling `Cancel()`. For a new agreement, call `Cancel()` once. |
| `PendingAgreement` | Keep the enclosing contest ID through the stage change and reload. The current contract identifies the mangaka. The winning offer identifies the publisher. Only the winning reservation remains on the opportunity. |
| `RenewalService.ActivatePending()` | Settle any pending retirement first. At actual expiry, recheck availability, budget and the reserved or replacement editor. For a rival, verify the [main genre match](../Publishers.md#editor-slot-reservations) again. [Activate once or release immediately](../Contracts.md#pending-advance-agreements) with no break on failed activation. |
| `SchedulePrompt() / OfferSerialization()` | Quality 60+ prompts the week after publication. Sales-only qualifiers prompt in week 1 after month close. The [tutorial exception](../Game%20Modes%20and%20Tutorial.md#first-tutorial-serialization-invitation) waits until the week after both qualification and Mission 14. Save the decision and any open negotiation. Never prompt a second time on reload or a later sales ranking. Decline or terminal failure starts the four-week break once. |
| `HeldForSuperhero` | Block other approaches and pitches for the original mangaka. Schedule once for the week after both Mission 14 and first qualification. Keep the hold through delivery. |
| `TutorialResearchPending` | Show remaining RP without expiry and enable negotiation on unlock. A decline follows normal rules. Apply [interrupted tutorial cleanup](../Contracts.md#tutorial-serialization-hold) on failure or timeout. |
| `WaitingForResearch` | If locked, reserve the mangaka and schedule [expiry](../Contracts.md#serialization-research-window) after the final research step of the second week. Save the invitation state and due job across reloads. An existing unlock goes directly to `ReadyToNegotiate`. |
| `OnResearchUnlocked()` | While waiting, cancel expiry and enable **Negotiate now**. Clicking it starts direct negotiation. Ignore unlocks for closed invitations. |
| `OnResearchDeadline()` | Expire only an ordinary waiting invitation with a due job. Ignore held tutorial entries. Remove the hold immediately, retain the catalog entry and skip the stress break. |
| `RetrySerialization()` | After expiry or the applicable break, recheck eligibility and open weekly bidding. A successful deal reuses the original hidden plan. |
| `OneShotCatalog.Qualifies()` | Quality 60+ on publication or the [monthly top 25%](../Sales.md#monthly-one-shot-sales-cutoff) from Sales, including week 4 and every tie at the rounded-up cutoff. |

---

## Relation diagram

How Contracts connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Contracts"]
    direction TB
    ED["<b>Editors</b><br/>pitches, Negotiation, Smooth Talker"]
    MK["<b>Mangaka</b><br/>skills, fans, traits, preferred prestige, Legend"]
    REL["<b>Relationships</b><br/>renewal modifier, approach check, tiebreaks"]
    MAN["<b>Manga</b><br/>hidden length, ending notice, one-shot results"]
    ARC["<b>Story Arcs</b><br/>locked arc length"]
    RES["<b>Research</b><br/>contract type unlocks, Contract costs"]
    PUB["<b>Publishers</b><br/>rival bids, prestige, budgets, slots"]
    SAL["<b>Sales</b><br/>top 10 titles, one-shot sales rank"]
    AW["<b>Awards</b><br/>December winners"]
    EVT["<b>Events</b><br/>asking price changes"]
    GM["<b>Game Modes</b><br/>difficulty, guided tutorial offers"]
  end

  C(["<b>Contracts</b>"])

  subgraph OUT["Reads from Contracts"]
    direction TB
    FIN["<b>Finances</b><br/>weekly installments, cancellation fees"]
    MANO["<b>Manga</b><br/>coverage, schedule, final status"]
    MKO["<b>Mangaka</b><br/>signing, contract end, stress break"]
    RELO["<b>Relationships</b><br/>signing, renewal, completion and cancel changes"]
    EDO["<b>Editors</b><br/>editor slot assignment"]
    PUBO["<b>Publishers</b><br/>reservations, signed roster, Top 50 profiles"]
  end

  ED --> C
  MK --> C
  REL --> C
  MAN --> C
  ARC --> C
  RES --> C
  PUB --> C
  SAL --> C
  AW --> C
  EVT --> C
  GM --> C
  C --> FIN
  C --> MANO
  C --> MKO
  C --> RELO
  C --> EDO
  C --> PUBO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#2563eb,stroke:#1e3a8a,color:#ffffff
  class GM setup
  class ED,MK,REL,MKO,RELO,EDO people
  class MAN,ARC,MANO pub
  class SAL aud
  class RES,FIN co
  class PUB,AW,EVT,PUBO comp
  class C core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Editors → Contracts | Check salary coverage before opening direct negotiation for an accepted pitch. The editor's Negotiation lowers the price and narrows the estimate; Smooth Talker adds 5 points of discount |
| Mangaka → Contracts | Skills set the base price; fans and last quality set the asking tier; traits set the requested length; best skill sets preferred prestige; Legends cost 10× |
| Relationships → Contracts | Renewals at relation 0 are refused; other relations add or remove acceptance points; approaching needs a relation above 0; ties go to the higher relation |
| Manga → Contracts | The hidden story length sets the requested length; the ending notice asks for Conclusion coverage; good one-shots join the catalog |
| Story Arcs → Contracts | A per-arc contract covers the arc's locked length |
| Research → Contracts | Unlocks per-chapter, per-arc, salary and whole-manga contracts. The per-chapter unlock enables **Negotiate now** on waiting invitations. Contract costs I–V take 2% each. |
| Publishers → Contracts | Rivals bid within their prestige and budget and must reserve a slot on a matching specialist |
| Sales / Awards → Contracts | A top-10 title or a December award makes a mangaka a rival target |
| Events → Contracts | World events can change asking prices |
| Game Modes → Contracts | Difficulty's contract cost multiplier; [Missions 9 and 11](../Game%20Modes%20and%20Tutorial.md#guided-one-shot-negotiations) request guidance before a walk-away or on the third offer. Mission 14 schedules the reserved invitation |
| Contracts → Finances | Installments join the weekly expense total; cancellation fees are charged once |
| Contracts → Manga | Coverage and schedule; expiry without renewal ends the title as Discontinued |
| Contracts → Mangaka | Signing sets the publisher. A declined or failed serialization invitation or a contest with no winner starts the break. Failed activation of a winning advance bid skips it. |
| Contracts → Relationships | New-title, completion, renewal and above-ask gains; walk-away and cancellation penalties |
| Contracts → Editors | A signed title takes one of the handling editor's slots |
| Contracts → Publishers | Each publisher's list of active contracts and Top 50 profile details |
