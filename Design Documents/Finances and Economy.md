# Finances and Economy

Track publisher cash weekly. A bank loan or one-time family bailout can help the player avoid bankruptcy.

## Money in and out

| Flow | What | Rules live in |
| --- | --- | --- |
| In | Revenue from each new chapter | [Sales](Sales.md) |
| Out | Salaries for editors, marketers and researchers, paid weekly | [Employees](Employees.md) |
| Out | Mangaka contracts | [Contracts](Contracts.md) |
| Out | Rent, lease fees, construction and furnishings | [Offices](Offices.md) |
| Out | Launch campaigns and ongoing promotion | [Marketing](Marketing.md) |
| Out | Research nodes (cash price each) | [Research](Research.md) |
| Out | Job postings | [Employees](Employees.md) |
| In | Item resale proceeds and loans | [Offices](Offices.md) and this document |
| Out | Loan payments | This document |

## Ledger and starting cash

Money updates weekly. Close the books and issue the report every four [game weeks](Calendar%20and%20Reporting.md#the-simulation-clock). Collect 12 monthly loan payments per full year of repayment. Starting cash and the difficulty multipliers live in [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md).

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

1. Divide operating expenses in the last completed monthly report by four to get weekly operating expenses. Use expenses before revenue. Exclude loan repayments to avoid counting debt service twice.
2. Multiply that weekly average by **12 weeks** (playtesting value) to calculate the cash reserve.
3. Add the bank payoff and the cash reserve to get the bailout amount. Only the reserve enters company cash.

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

Last month covered four weeks and cost $12,000 to operate. The weekly average of $3,000 gives a 12-week cash reserve of $36,000. With a $64,000 bank payoff, the new family loan is $100,000. Only $36,000 enters company cash.

| Original loan before bailout | Original loan after bailout | Separate bailout loan | Total family debt |
| --- | ---: | ---: | ---: |
| Repaid | $0 | $100,000 | $100,000 |
| $15,000 due over 12 months | $15,000 due over the same 12 months | $100,000 | $115,000 |

On Normal, the new $100,000 loan runs for five years at 5%. In the second case, the player makes both payments for the first 12 months and only the bailout payment for the remaining 48 months.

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

For the prototype, use monthly amortization. With balance B, monthly rate r (effective annual loan rate expressed as a decimal divided by 12) and n remaining payments, the monthly payment is B × r ÷ (1 − (1 + r)^(−n)). At zero interest, use B ÷ n.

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

## Open questions

**70.** If the player requests the bailout before the first monthly report, which expenses determine the 12-week reserve?
