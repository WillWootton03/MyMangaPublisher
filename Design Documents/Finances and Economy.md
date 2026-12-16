# Finances and Economy

Track publisher cash weekly. A bank loan or one-time family bailout can help the player avoid bankruptcy.

## Money in and out

| Flow | What | Rules live in |
| --- | --- | --- |
| In | Revenue from each new chapter | [Sales](Sales.md) |
| In | One-time $11,000 tutorial gift, recorded separately from sales and borrowing | [Mission 10](Game%20Modes%20and%20Tutorial.md#first-one-shot-gift) |
| Out | Salaries for editors, marketers and researchers, paid weekly | [Employees](Employees.md) |
| Out | Mangaka contracts | [Contracts](Contracts.md) |
| Out | Rent, lease fees, construction and furnishings | [Offices](Offices.md) |
| Out | Launch campaigns and ongoing promotion | [Marketing](Marketing.md) |
| Out | Research nodes (cash price each) | [Research](Research.md) |
| Out | Job postings, paid when the search starts | [Recruitment fees](Employees.md#job-postings) |
| In | Item resale proceeds and loans | [Offices](Offices.md) and this document |
| Out | Loan payments | This document |

## Ledger and starting cash

Money updates weekly. Close the books and issue the report every four [game weeks](Calendar%20and%20Reporting.md#the-simulation-clock). Collect 12 monthly loan payments per full year of repayment. Starting cash and the difficulty multipliers live in [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md).

### Weekly operating expenses

**Cached weekly total = employee wages + weekly rent + mangaka installments due this week.** Use monthly rent ÷ 4 where needed. Keep other ledger items separate. Read this total directly whenever the budget is displayed.

- On signing, add the [agreement](Contracts.md#weekly-installments) to the publisher’s active list and add its first scheduled installment when due. On an early ending, remove the agreement and subtract any pending installment. A change in pay, schedule, wages or rent updates the total immediately by the difference.
- Post the weekly charge once. In one pass, advance the contracts, remove expired agreements and prepare next week’s total. Rebuild the total from the current records after loading a save.
- For a [family bailout](#family-bailout), scan the active list once to forecast the covered installments. Multiplying the current total by 12 would count expired contracts.

## Lifelines

- **Bank loans.** Use [difficulty](Game%20Modes%20and%20Tutorial.md#difficulty) for the starting loan limit. [Business research](Research.md#research-nodes) can raise it. Only the player may borrow. Choose 1, 2 or 5 years with equal monthly payments between [rate changes](#bank-loan-payments-and-rate-changes).
- **Early repayment.** Pay down 5%, 10%, 50% or 100% of any remaining loan balance without a fee.
- **Bank interest.** The table includes difficulty. Add the [surcharge](#bank-interest-surcharge) once. Assets equal cash plus [item resale value](Offices.md). Exclude both family loans from bank debt.
- **Family loans.** Track the original loan and any bailout separately from bank loans.

| Decade | Easy base rate | Normal base rate | Hard base rate |
| --- | --- | --- | --- |
| 1980s | 2.25% | 3% | 3.75% |
| 1990s | 3% | 4% | 5% |
| 2000s | 3.75% | 5% | 6.25% |
| 2010s | 4.5% | 6% | 7.5% |
| 2020s | 5.25% | 7% | 8.75% |

### Family bailout

Once per Campaign, the uncle pays the bank directly to clear all outstanding bank loans. The player keeps the office and receives a separate cash reserve for operating expenses. Both amounts are repayable.

**Prototype C.** When the player accepts the bailout, calculate the next 12 game weeks of commitments once, starting with the next unpaid week. Use the current ledger and signed terms, including in the first month. Save the result. Later changes never resize the loan.

**Cash reserve = 12 × (current weekly employee wages + monthly rent ÷ 4) + projected mangaka payments**

Use all [employees](Employees.md#salary-and-raises) on payroll. If [rent](Offices.md) is already weekly, use it directly. Use the actual agreed rates, with discounts and difficulty applied only once. Keep salaried mangaka out of employee wages and include them in the following calculation.

For each [active agreement](Contracts.md#contract-types), count only unpaid obligations due within the window. Use the remaining weekly installments, including known delays. Respect remaining coverage and assume no new contracts, optional renewals or unannounced delays.

| Agreement | Amount to include |
| --- | --- |
| One-shot | Remaining installments due in the window, at most four |
| Per chapter | Weekly installments through the last covered chapter |
| Per arc | Weekly installments through the current arc’s end |
| Per time period | Weekly salary × covered weeks, up to 12, including paid time between titles |
| Per completed manga | Weekly installments through the forecast window or announced ending, whichever comes first. Keep the hidden target private. |

Exclude revenue, loan installments, construction, lease fees, furnishings, marketing, research and other spending. Settle each outstanding bank balance directly once under the fee-free early repayment rule. Exclude future interest and both family loans from the bank payoff.

**New family loan principal = cash reserve + bank payoff.** Credit only the reserve to company cash.

**Separate family loan.** Finance the entire bailout under the selected [difficulty’s family terms](Game%20Modes%20and%20Tutorial.md#difficulty). Calculate payments from the new principal. Keep any existing family loan’s balance, rate, payment and payoff date unchanged. Collect both independently.

### Loan slots

Difficulty sets the starting limit. Prestige unlocks [Business research](Research.md#research-nodes). Each completed Loan Slots upgrade permanently adds one slot, even if prestige later falls. Loan Size research changes the borrowing amount separately.

| Difficulty | Starting slots | After Loan Slots I (prestige 2) | After II (prestige 3) | After III (prestige 4) |
| --- | ---: | ---: | ---: | ---: |
| Easy | 3 | 4 | 5 | 6 |
| Normal | 2 | 3 | 4 | 5 |
| Hard | 1 | 2 | 3 | 4 |

The starting family loan occupies one slot. This leaves two free slots on Easy, one on Normal and none on Hard. On Hard, the player must repay the starting loan or complete a slot upgrade before taking a regular bank loan. The emergency bailout remains available.

Each active bank or family loan uses one slot. Show usage as active loans / normal limit. Ordinary borrowing requires a free slot. When a loan is paid off, release its slot.

The one-time bailout always goes through. Close the bank loans it pays off, then issue the new family loan even if all remaining slots are occupied. Allow temporary excess usage without raising the normal limit. For example, if the original family loan occupies the only slot, usage becomes **2/1**. When either family loan ends, usage returns to **1/1**. Ordinary borrowing becomes available again when usage falls below the limit.

### Bailout example

On Normal, the starting office costs $1,920 per month or $480 per week. Weekly employee wages are $2,520. Assume the publisher has enough bank capacity for the example balances.

| Next 12 weeks | Calculation | Reserve |
| --- | --- | ---: |
| Employees and rent | 12 × ($2,520 + $480) | $36,000 |
| One-shot | 4 weeks × $2,000 | $8,000 |
| Per chapter | 12 of 30 remaining weeks × $1,000 | $12,000 |
| Per arc | 8 weeks × $950 | $7,600 |
| Per time period | 8 remaining weeks × $1,000 | $8,000 |
| Per completed manga | 12 weeks × $900 | $10,800 |
| **Cash reserve** | $36,000 + $46,400 | **$82,400** |

A $64,000 bank payoff brings the separate family loan to **$146,400**. The bank receives $64,000 and company cash rises by $82,400. With no mangaka payments, the same example would give a $36,000 reserve and a $100,000 loan.

Use the [monthly payment formula](#bank-loan-payments-and-rate-changes) at the fixed family rate. Bank surcharges, bank research and temporary bank events do not apply. Hold principal constant below to compare difficulty terms. Calculate with full precision and round only for display.

| Difficulty | Annual rate | Months | Monthly payment | Total interest | Total repaid |
| --- | ---: | ---: | ---: | ---: | ---: |
| Easy | 3.75% | 84 | $1,984.31 | $20,282.02 | $166,682.02 |
| Normal | 5% | 60 | $2,762.75 | $19,364.92 | $165,764.92 |
| Hard | 6.25% | 36 | $4,470.37 | $14,533.46 | $160,933.46 |

**Overlap on Normal.** After 48 scheduled payments on the original $50,000 family loan, $11,021.95 in principal remains. Total family debt immediately after the bailout is $157,421.95. Pay $943.56 plus $2,762.75 per month for the next 12 months, then only $2,762.75 for the final 48 months. If the original loan was already repaid, only the new payment applies. The 12-week reserve excludes these payments.

### Bank interest surcharge

Add the debt surcharge to the base rate. The surcharge is capped at 20 percentage points for playtesting. Check these conditions in order so the calculation never divides by zero.

| Outstanding bank debt | Assets | Surcharge in percentage points |
| --- | --- | --- |
| None | Any amount | 0 |
| Positive | Zero or negative | 20 |
| Positive | Positive | min(20, 10 × bank debt ÷ assets) |

For example, at a 5% base rate with $10,000 of bank debt, $10,000 in assets gives a 15% rate. At $5,000 in assets or less, the rate reaches 25% before other modifiers. Zero or negative assets alone do not disqualify the player from borrowing.

### Bank loan payments and rate changes

At signing, lock the decade’s difficulty-adjusted base rate plus the current debt surcharge. Later changes to assets, bank debt or decade leave that rate unchanged. Apply research and event modifiers separately.

- **Events.** Apply temporary interest changes to outstanding bank loans while the event is active. Remove the adjustment when it expires.
- **Research.** Completed loan interest research permanently reduces the rate on existing and future bank loans. Keep the research discount when an event expires.
- **Monthly payments.** At signing and whenever the effective rate changes, calculate the payment needed to repay the outstanding principal over the remaining months. Keep the original payoff date. Each payment covers that month's interest first, then reduces principal. Past payments stay unchanged.
- **Total repayment.** Add payments already made to the remaining scheduled payments. Update this projection when the rate changes, accounting for known event end dates. Future unannounced events and research can change the total again.

For the prototype, use monthly amortization. With balance B, monthly rate r (applicable nominal annual rate expressed as a decimal divided by 12) and n remaining payments, the monthly payment is B × r ÷ (1 − (1 + r)^(−n)). At zero interest, use B ÷ n.

#### Example with a temporary two-point increase

A $20,000 bank loan starts at 5% for 24 months. A six-month event raises the rate by two percentage points after payment six. Assume no early repayments or research changes. Round only for display.

| Payment months | Annual rate | Monthly payment |
| --- | ---: | ---: |
| 1–6 | 5% | $877.43 |
| 7–12 | 7% | $891.16 |
| 13–24 | 5% | $881.69 |

After month 12, the remaining principal is $10,299.27 compared with $10,249.43 without the event. That explains why the payment stays slightly higher after the rate returns to 5%. Total repayment rises from $21,058.27 to $21,191.88, an extra $133.61. Both schedules end in month 24.

## Bankruptcy

Pause and warn the player the first week cash goes negative. Display a four-week countdown. A nonnegative cash balance breaks the streak. Taking a bank loan or accepting the bailout resets the countdown.

After four consecutive negative weeks without recovery, the company fails. A bailout requires a player decision. See [rival bankruptcy](Publishers.md#rival-bankruptcy) for AI eligibility and closure.

## Related documents

[Sales](Sales.md), [Calendar and Reporting](Calendar%20and%20Reporting.md), [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md), [Offices](Offices.md)
