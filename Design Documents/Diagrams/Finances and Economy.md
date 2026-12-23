# Finances and Economy — System Diagrams

**Source document:** [Finances and Economy](../Finances%20and%20Economy.md)

## What this system does

Finances tracks every publisher's cash each week.

**Money in and out.**
- **In:** chapter sales, two one-time gifts (after the first one-shot and after paying off the starting loan), item resale and loans.
- **Out:** wages, mangaka installments, rent, marketing, research, construction, furniture, job postings and loan payments.
- **Monthly report:** each month closes after loan payments. Show **operating profit** and expenses only on **Total Change** hover in both monthly and yearly recaps. Calculate profit as sales − wages − mangaka installments − rent − marketing.

**Lifelines.** Only the player can use these.

- **Uncle's starting loan:**
  - 0% interest, paid back in 120 monthly payments.
  - Paying it off early or on time gives a one-time gift of $10,000 × the difficulty multiplier.
- **Bank loans:**
  - Each needs a free loan slot.
  - The maximum for a loan is a researched base + weekly expenses × the term in weeks + the resale value of items you own.
  - The bank locks the decade’s base rate plus a debt surcharge of up to 20 percentage points at signing. Research discounts that rate before temporary event changes.
  - Payments are monthly and you can repay early with no fee.
- **Family bailout, once per Campaign:**
  - Your uncle pays off all bank loans and gives you a 12-week cash reserve.
  - Both are added to a new interest-bearing family loan.

**Bankruptcy.** The first week cash goes negative, the game pauses and a four-week countdown starts. A zero or positive cash balance, a new bank loan or the bailout resets it. Four negative weeks in a row end the Campaign. Only prestige 1 rivals can go bankrupt.

---

## Simulation and performance

```mermaid
flowchart TB
  W["WeeklyProcessor"] --> C1["ContractBook.AdvanceWeek once per publisher"]
  C1 --> B["FinanceResolver posts installments and checks cash"]
  B -->|Every fourth week| M["MonthlyProcessor"]
  M --> L["Collect loans, then close ledger and report"]
  B -.-> C["Performance · batch time and counts"]
  L -.-> C
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** Read cached wages, rent and active installments. The [calendar processors](../Calendar%20and%20Simulation.md#period-processors) own the calls. Finances consumes the returned installments once per publisher. Forecast covered payments only when needed. Charge monthly loans before reports.

**[Performance check](../Performance.md#failure-rules).** Compare cached and recomputed totals. Verify one posting per due transaction, one contract advance per publisher and one payment per due loan. Test a pause and reload after the final payment. Check that the gift is credited once.

## Class diagram

### Ledger and reports

```mermaid
classDiagram
  direction TB
  class FinanceResolver {
    +PostWeek(Ledger ledger, PayrollBatch payroll, int week) void
    +CollectLoans(Ledger ledger, LoanBook loans, int month) void
    +CloseMonth(Ledger ledger, LoanBook loans, int month) MonthlyReport
    +OperatingProfit(List~LedgerEntry~ entries)$ decimal
  }

  class Ledger {
    +Guid PublisherId
    +decimal Cash
    +List~LedgerEntry~ Entries
    +decimal CachedWeeklyExpenses
    +Post(LedgerEntry entry) void
    +EntriesInMonth(int month) List~LedgerEntry~
    +RebuildWeeklyExpenses(decimal wages, decimal rent, decimal due) void
    +AdjustWeeklyExpenses(decimal difference) void
  }

  class LedgerEntry {
    +Guid Id
    +int Week
    +LedgerCategory Category
    +decimal Amount
    +Guid? SourceId
    +string Note
  }

  class MonthlyReport {
    +int Month
    +Dictionary~LedgerCategory, decimal~ ByCategory
    +decimal OperatingProfit
    +decimal Cash
    +decimal TotalDebt
  }

  class LedgerCategory {
    <<enumeration>>
    Sales
    Wages
    MangakaInstallments
    Rent
    LeaseFees
    Construction
    Furnishings
    Marketing
    Research
    RecruitmentFees
    LoanProceeds
    LoanPrincipal
    LoanInterest
    Gifts
    ItemResale
    CancellationFees
  }

  FinanceResolver ..> Ledger : posts
  FinanceResolver ..> MonthlyReport : creates
  Ledger *-- LedgerEntry
  LedgerEntry --> LedgerCategory
```

### Loans and repayments

```mermaid
classDiagram
  direction TB
  class LoanBook {
    +Guid PublisherId
    +List~Loan~ Loans
    +int NormalSlots
    +bool BailoutUsed
    +bool PayoffGiftGiven
    +UsedSlots() int
    +HasFreeSlot() bool
    +OutstandingBankPrincipal() decimal
    +FamilyDebt() decimal
  }

  class Loan {
    +Guid Id
    +Guid PublisherId
    +LoanType Type
    +decimal Principal
    +decimal Balance
    +decimal LockedRate
    +decimal PaidToDate
    +int TermMonths
    +int PaymentsMade
    +int PayoffMonth
    +decimal MonthlyPayment
    +EffectiveRate(int levels, decimal eventPoints) decimal
    +RecalculatePayment(decimal annualRate) void
    +PayMonth(decimal annualRate) decimal
    +RepayEarly(decimal percent, decimal annualRate) decimal
    +TotalRepaymentProjection(ActiveEventBook events, int levels) decimal
  }

  class LoanMath {
    <<static>>
    +MonthlyPayment(decimal balance, decimal rate, int months)$ decimal
    +InterestForMonth(decimal balance, decimal annualRate)$ decimal
  }

  class LoanType {
    <<enumeration>>
    FamilyStarting
    FamilyBailout
    Bank
  }

  LoanBook o-- Loan
  Loan --> LoanType
  Loan ..> LoanMath : uses
```

### Bank borrowing

```mermaid
classDiagram
  direction TB
  class BankLoanService {
    +MaximumPrincipal(BorrowingInputs inputs, int termMonths) decimal
    +AdjustedAssets(BorrowingInputs inputs)$ decimal
    +Surcharge(decimal bankPrincipal, decimal adjustedAssets)$ decimal
    +BaseRate(int year, GameSettings settings)$ decimal
    +Quote(BorrowingInputs inputs, int termMonths, decimal amount) LoanQuote
    +Issue(BorrowingInputs inputs, LoanQuote quote) Loan
  }

  class BorrowingInputs {
    +GameSettings Settings
    +PublisherResearch Research
    +LoanBook Book
    +ActiveEventBook Events
    +decimal WeeklyExpenses
    +decimal ResaleValue
    +decimal Cash
    +int Year
  }

  class LoanQuote {
    +int TermMonths
    +decimal RequestedPrincipal
    +decimal MaximumPrincipal
    +decimal LockedRate
    +decimal AnnualRate
    +decimal MonthlyPayment
  }

  BankLoanService ..> BorrowingInputs : validates
  BankLoanService ..> LoanQuote : creates
  BankLoanService ..> Loan : issues
```

### Family assistance

```mermaid
classDiagram
  direction TB
  class FamilyLoanService {
    -GameSettings settings
    +CreateStartingLoan() Loan
    +PayoffGift() decimal
    +BailoutReserve(Ledger ledger, ContractBook contracts, int week) decimal
    +AcceptBailout(LoanBook book, Ledger ledger, decimal reserve) Loan
  }

  FamilyLoanService ..> Loan : issues
  FamilyLoanService ..> ContractBook : forecasts
  FamilyLoanService ..> Ledger : credits
```

### Bankruptcy

```mermaid
classDiagram
  direction TB
  class BankruptcyWatch {
    +int NegativeWeeks
    +Check(decimal cash) BankruptcyState
    +Reset() void
  }

  class BankruptcyState {
    <<enumeration>>
    Solvent
    Warning
    Countdown
    Bankrupt
  }

  BankruptcyWatch --> BankruptcyState
  BankruptcyWatch ..> NotificationCenter : warns
```

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `ContractBook` | Contracts | Active agreements for the weekly total and bailout forecast |
| `PayrollBatch` | [Contracts](Contracts.md#active-payroll) | Due installments and the next weekly subtotal |
| `GameSettings` | [Settings](../Settings.md#difficulty-presets) | Starting rates, decade step, loan sizes, slots, gift and bailout terms |
| `PublisherResearch` | Research | Completed term, size, slot and interest upgrades |
| `ActiveEventBook`, `NotificationCenter` | Events | Current interest adjustments and their expiry dates, bankruptcy warnings |

All IDs are `Guid` (`System.Guid`). Use absolute game weeks and months. Money and rates use decimal precision. Represent +2 percentage points as +0.02. Display rounded amounts and settle any remainder at payoff.

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `CachedWeeklyExpenses` | Weekly wages + weekly rent + mangaka installments due this week. Updated by the difference on any change; rebuilt from records after loading. Marketing is excluded |
| `FinanceResolver.PostWeek()` | Post the returned batch once, update the next-week expense cache and check cash. The calendar’s weekly processor already advanced the agreements. |
| `CollectLoans()` | The monthly processor requests one payment per due loan, splitting interest and principal. Settle any starting-loan gift with the final payment. |
| `CloseMonth()` | Read the four closed weeks after loan collection. Issue one report. Viewing it again posts nothing. |
| `OperatingProfit()` | Sales − wages − mangaka installments − rent − marketing, summed over the month's four weeks. Research, construction, furnishings, fees, loans and gifts don't count |
| `CreateStartingLoan()` | Credit the starting loan to cash once; 0% for 10 years; principal ÷ 120 per month, last payment settles rounding |
| `PayoffGift()` | $10,000 × 1.25 Easy / 1 Normal / 0.75 Hard (Custom 0.5–2.0), once, after the final payment |
| `MaximumPrincipal()` | Base (Normal $25,000; doubled by each Loan Size I–III) + weekly expenses × term weeks (48 / 96 / 240) + 100% of owned item resale value |
| `BaseRate()` | 1980s Easy 2.5%, Normal 5%, Hard 7.5%. Add 2.5 percentage points per elapsed decade for new bank loans only. See [preset rates](../Settings.md#bank-base-rates-after-difficulty). |
| `Quote()` | Check research, term, available slot and requested principal against the term limit. Calculate payments on the requested amount. Revalidate before issuing. |
| `AdjustedAssets()` | Resale value + `max(0, cash − outstanding bank principal)` |
| `Surcharge()` | No bank debt: 0. Debt with no adjusted assets: 20. Otherwise `min(20, 10 × bank principal ÷ adjusted assets)` |
| `Loan.LockedRate` | Base rate + surcharge, locked at signing |
| `EffectiveRate()` | [9B · A](../Finances%20and%20Economy.md#bank-loan-payments-and-rate-changes). Bank rate = locked rate × (1 − 0.05 × completed levels) + event adjustment. Both family rates stay fixed. |
| `TotalRepaymentProjection()` | Add `PaidToDate` (principal, interest and early payments) to simulated future installments. Reprice on known active event expiries without changing live balances. |
| `RecalculatePayment()` | At signing, rate changes and partial repayment, use `B × r ÷ (1 − (1 + r)^−n)` with the monthly rate and remaining months. Use B ÷ n at 0%. Keep the payoff date. |
| `RepayEarly()` | 9A · A. Repay 5%, 10%, 50% or 100% fee-free. Reduce future payments after a partial payment. At zero balance release the slot and check starting-loan gift eligibility. |
| `LoanBook.NormalSlots` | Easy 3, Normal 2, Hard 1, +1 per Loan Slots I–III. The starting loan uses one |
| `HasFreeSlot()` | Count loans with positive balances. Require usage below the normal limit; the bailout may temporarily go over it |
| Loan terms | One year from the start; two years after research at prestige 2; five years at prestige 4 |
| `BailoutReserve()` | `12 × (weekly wages + monthly rent ÷ 4)` + unpaid mangaka installments due in the next 12 weeks, calculated once |
| `AcceptBailout()` | Pays off every bank loan; new family loan = reserve + bank payoff; only the reserve reaches cash. Normal: 5% over 60 months |
| `BankruptcyWatch.Check()` | First negative week: pause and warn. Four negative weeks in a row: bankrupt. A non-negative week, a bank loan or the bailout resets the count |

---

## Relation diagram

How Finances connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Finances"]
    direction TB
    SAL["<b>Sales</b><br/>chapter revenue"]
    EMP["<b>Employees</b><br/>wages, posting fees"]
    CON["<b>Contracts</b><br/>installments, cancellation fees"]
    OFF["<b>Offices</b><br/>rent, lease, construction,<br/>furniture, resale value"]
    MKT["<b>Marketing</b><br/>campaign costs"]
    RES["<b>Research</b><br/>project costs, loan upgrades"]
    EVT["<b>Events</b><br/>interest rate changes"]
    GM["<b>Game Modes</b><br/>difficulty, tutorial gift"]
    CAL["<b>Calendar</b><br/>weekly posting, monthly close"]
  end

  F(["<b>Finances and Economy</b>"])

  subgraph OUT["Reads from Finances"]
    direction TB
    CALO["<b>Calendar</b><br/>monthly report"]
    NOTICE["<b>Events</b><br/>bankruptcy warnings"]
    GMO["<b>Game Modes</b><br/>bankruptcy ends the Campaign,<br/>Missions 16 and 18"]
    PUB["<b>Publishers</b><br/>rival budgets and bankruptcy"]
    OFFO["<b>Offices</b><br/>bailout keeps the office"]
    RESO["<b>Research</b><br/>cash for projects"]
  end

  SAL --> F
  EMP --> F
  CON --> F
  OFF --> F
  MKT --> F
  RES --> F
  EVT --> F
  GM --> F
  CAL --> F
  F --> CALO
  F --> NOTICE
  F --> GMO
  F --> PUB
  F --> OFFO
  F --> RESO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#c2410c,stroke:#7c2d12,color:#ffffff
  class GM,CAL,CALO,GMO setup
  class EMP people
  class CON pub
  class SAL,MKT aud
  class OFF,RES,OFFO,RESO co
  class EVT,NOTICE,PUB comp
  class F core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Sales → Finances | Whole copies × [format price](../Sales.md#publication-format) at publication, credited once as operating income |
| Employees → Finances | Agreed weekly wages in cents and job posting fees |
| Contracts → Finances | Weekly installments join the cached expense total; early termination fees |
| Offices → Finances | Weekly rent, lease fees on a move, construction and furniture; resale value raises borrowing limits and adjusted assets |
| Marketing → Finances | Launch fees, running advances and per-release charges |
| Research → Finances | Project cash costs; Loan Slots, Loan Size, term and interest research |
| Events → Finances | Temporary interest rate changes on bank loans |
| Game Modes → Finances | Difficulty sets starting loan, rates, slots, loan base, gift and bailout terms; the $11,000 first one-shot gift |
| Calendar → Finances | Weekly posting and cash check; month close every fourth week |
| Finances → Events | Send the first negative-week warning to the shared notification window. Re-arm after a reset. |
| Finances → Calendar | Income and costs, operating profit, cash and debt in the monthly report |
| Finances → Game Modes | Bankruptcy ends the Campaign; Mission 16 needs a monthly profit above $0, Mission 18 repays the uncle |
| Finances → Publishers | Rivals track weekly finances; only prestige 1 rivals can go bankrupt |
| Finances → Offices / Research | Spending depends on available cash; the bailout lets you keep the current office |
