# Finances and Economy

Track publisher cash weekly. A bank loan or one-time family bailout can help the player avoid bankruptcy.

## Money in and out

| Flow | What | Rules live in |
| --- | --- | --- |
| In | Revenue from each new chapter | [Sales](Sales.md) |
| In | One-time $11,000 tutorial gift, recorded separately from sales and borrowing | [Mission 10](Game%20Modes%20and%20Tutorial.md#first-one-shot-gift) |
| In | One-time gift after full repayment of the starting loan | [Starting loan payoff gift](#starting-loan-payoff-gift) |
| Out | Salaries for editors, marketers and researchers, paid weekly | [Employees](Employees.md) |
| Out | Mangaka contracts | [Contracts](Contracts.md) |
| Out | Rent, lease fees, construction and furnishings | [Offices](Offices.md) |
| Out | Launch campaigns and ongoing promotion | [Marketing](Marketing.md) |
| Out | Research nodes (cash price each) | [Research](Research.md) |
| Out | Job postings, paid when the search starts | [Recruitment fees](Employees.md#job-postings) |
| In | Item resale proceeds and loans | [Offices](Offices.md) and this document |
| Out | Loan payments | This document |

## Ledger and starting cash

Use decimal amounts for the ledger, payments, balances and projections. Keep decimal precision through each calculation. Round for display and settle any residual amount on the last payment. Use one unit for rates internally (5% = 0.05 and +2 percentage points = +0.02).

Post cash flows weekly. Credit each chapter’s [full revenue](Sales.md#release-timing) at publication. Multiply settled copies by the [format price](Sales.md#publication-format) of $0.50 in a magazine or $1.00 when self-published. This is gross revenue before ordinary contract costs. The weekly cash check includes that entry once. Opening the next week or issuing a monthly report never pays it again. Close each [four-week month](Calendar%20and%20Simulation.md#the-simulation-clock) after collecting any monthly loan payments, then issue the report. Each full repayment year has 12 payments. See [difficulty](Game%20Modes%20and%20Tutorial.md#difficulty) for starting loan amounts and multipliers.

### Starting loan payoff gift

After the final scheduled payment or an early payoff reduces the starting loan balance to zero, credit **$10,000 × the payoff gift multiplier** once. Use ×1.25 on Easy, ×1 on Normal, ×0.75 on Hard or ×0.50–×2.00 on Custom. Apply the multiplier only once. The player must cover the final payment before receiving the gift.

Save the payoff and gift together. This gift requires no repayment and uses no loan slot. It is independent of the tutorial and the $11,000 first one-shot gift. Partial payments, bank loans, the bailout and later mission completion never trigger another gift.

### Monthly operating profit

**84 · Option A (prototype).** Sum actual ledger entries for the four weeks in the report. Using the final week alone would miss changes in staffing or contracts.

**Operating profit = manga sales revenue − employee wages − mangaka installments − rent − marketing costs.**

Count each charge once. Include [marketing advances](Marketing.md#campaigns) in the month paid, even if publication slips into another month. Exclude marketing from the [weekly expense cache](#weekly-operating-expenses) used for borrowing.

Only the listed transactions count. Research, construction, furnishings, recruitment fees, loan proceeds, principal and interest payments, and gifts affect cash but fall outside this calculation. Mission 16 requires a result above $0. Breaking even does not qualify.

For example, $20,000 in sales less $5,000 in wages, $6,000 in mangaka payments and $1,920 in rent leaves **$7,080** before any marketing charges. Spending $10,000 on research and borrowing $25,000 leave that profit unchanged.

**Office moves.** On a [confirmed move](Offices.md#moving-buildings), post the old building’s resale proceeds and the new lease fee once, outside operating profit. Replace the rent in the weekly expense cache and remove the sold assets from borrowing and interest calculations. Canceling the quote posts nothing.

**[Rival moves](Publishers.md#rival-office-moves).** Week 4 already charged the old rent. At month close, deduct the [lease fee](Offices.md#rival-offices) from cash once, outside operating profit. Update cached weekly expenses by new rent minus old rent. Record no resale proceeds. The next weekly payment charges the new rent as an operating expense. Keep the normal weekly bankruptcy check.

**Normal example.** A Tier 2 rival promoted to Tier 3 draws two months. It pays $900 per week for eight weeks. At February close it pays a $7,800 lease fee and weekly expenses rise by $1,050. March week 1 charges $1,950 rent.

### Weekly operating expenses

**Cached weekly total = weekly employee wages + weekly rent + mangaka installments due this week.** Use monthly rent ÷ 4 where needed. Keep other ledger items separate. Read this total directly whenever the budget is displayed.

- On signing, add the [agreement](Contracts.md#weekly-installments) to the publisher’s active list and add its first scheduled installment when due. On an early ending, remove the agreement and subtract any pending installment. A change in pay, schedule, wages or rent updates the total immediately by the difference.
- The calendar’s [WeeklyProcessor](Calendar%20and%20Simulation.md#period-processors) calls `ContractBook.AdvanceWeek` once per publisher. Contracts returns the due installments, removes expired agreements and supplies next week’s installment total in the same pass. Finances posts the charges once and updates the cache. Budget reads and bailout forecasts never advance agreements. Rebuild the cache after loading a save.
- For a [family bailout](#family-bailout), scan the active list once to forecast the covered installments. Multiplying the current total by 12 would count expired contracts.

## Lifelines

- **Bank loans.** Only the player can borrow. Each new loan needs a free [slot](#loan-slots) and has its own [borrowing limit](#bank-borrowing-limit). Existing balances affect the interest surcharge. Monthly payments stay equal between [rate changes](#bank-loan-payments-and-rate-changes).
- **Early repayment.** Pay down 5%, 10%, 50% or 100% of any remaining loan balance without a fee. **9A · A.** After a partial payment, reduce principal immediately and recalculate the monthly payment at the effective rate over the remaining months. Keep the payoff date. A $100,000 interest-free balance with 100 payments left drops from $1,000 to $500 per month after a 50% repayment. Full payoff stops payments and frees the slot immediately. Only the starting loan earns the [payoff gift](#starting-loan-payoff-gift).
- **Bank interest.** The table includes difficulty. Add the [surcharge](#bank-interest-surcharge) once. Use the adjusted assets below for the surcharge only. Exclude both family loans from bank debt.
- **Family loans.** At Campaign start, credit the starting loan to cash once and record an equal debt to the uncle. Only this loan has 0% interest for 10 years. Divide principal by 120 for the monthly payment. Keep full precision and settle any rounding remainder with the last payment. Track the bailout and bank loans separately.

| Decade | Easy base rate | Normal base rate | Hard base rate |
| --- | --- | --- | --- |
| 1980s | 2.5% | 5% | 7.5% |
| 1990s | 5% | 7.5% | 10% |
| 2000s | 7.5% | 10% | 12.5% |
| 2010s | 10% | 12.5% | 15% |
| 2020s | 12.5% | 15% | 17.5% |

**Prototype base rates.** At application, add [2.5 percentage points per decade](Settings.md#bank-base-rates-after-difficulty) since 1980 to the starting rate. Lock that base plus the debt surcharge when the bank issues the loan. A 1989 Normal loan with no surcharge keeps its 5% locked rate in 1990. An equivalent new 1990 loan starts at 7.5%. Both family loans retain their own terms.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Balance check.** Track borrowing, monthly debt service and bankruptcies by difficulty and decade. Compare the starting spread and decade increase separately. In the 2020s, Hard can reach 37.5% with the full surcharge before research and events.

### Family bailout

Once per Campaign, the uncle pays the bank directly to clear all outstanding bank loans. The player keeps the office and receives a separate cash reserve for operating expenses. Both amounts are repayable.

**Prototype C.** When the player accepts the bailout, calculate the next 12 game weeks of commitments once, starting with the next unpaid week. Use the current ledger and signed terms, including in the first month. Save the result. Later changes never resize the loan.

**Cash reserve = 12 × (current weekly employee wages + monthly rent ÷ 4) + projected mangaka payments**

Use all [employees](Employees.md#salary-and-raises) on payroll. If [rent](Offices.md) is already weekly, use it directly. Use the actual agreed rates, with discounts and difficulty applied only once. Keep salaried mangaka out of employee wages and include them in the following calculation.

For each [active agreement](Contracts.md#weekly-installments), count unpaid installments due within the window. Include known delays and respect expiry. Exclude prospective contracts, optional renewals and unannounced delays.

| Agreement | Amount to include |
| --- | --- |
| One-shot | Remaining installments due in the window, at most four |
| Per chapter | Weekly installments through the last covered chapter |
| Per arc | Weekly installments through the current arc’s end |
| Per time period | Weekly salary × covered weeks, up to 12, including paid time between titles |
| Per completed manga | Weekly installments through the forecast window or announced ending, whichever comes first. Keep the hidden target private. |

Exclude revenue, loan installments, construction, lease fees, furnishings, marketing, research and other spending. Settle each outstanding bank balance directly once under the fee-free early repayment rule. Exclude future interest and both family loans from the bank payoff.

**New family loan principal = cash reserve + bank payoff.** Credit only the reserve to company cash.

**Separate family loan.** Finance the entire bailout under the selected [difficulty’s bailout terms](Game%20Modes%20and%20Tutorial.md#difficulty). Calculate payments from the new principal. Keep any existing family loan’s balance, rate, payment and payoff date unchanged. Collect both independently.

### Bank borrowing limit

**79 · Option A.** Apply the limit separately to each new bank loan. Existing loans occupy slots without reducing the next loan’s maximum. The player may borrow less. Require an unlocked term, a free slot and a positive requested amount within the term-specific limit. Quote payments on that amount. Recheck the terms, limit, slot and debt surcharge at signing so an earlier quote cannot bypass a later loan. The family loans keep their own rules.

[Business research](Research.md#research-nodes) unlocks longer terms separately from the three Loan Size upgrades. Each Loan Size upgrade doubles only the [difficulty base](Game%20Modes%20and%20Tutorial.md#difficulty).

| Difficulty | Starting base | Loan Size I | Loan Size II | Loan Size III |
| --- | ---: | ---: | ---: | ---: |
| Easy | $31,250 | $62,500 | $125,000 | $250,000 |
| Normal | $25,000 | $50,000 | $100,000 | $200,000 |
| Hard | $18,750 | $37,500 | $75,000 | $150,000 |

| Term | Weeks of expenses | Monthly payments | Availability |
| --- | ---: | ---: | --- |
| 1 year | 48 | 12 | From the start |
| 2 years | 96 | 24 | Research at prestige 2 |
| 5 years | 240 | 60 | Research at prestige 4 |

**79B · Option D for prototype testing.** Use the following inputs at application time.

**Maximum principal = researched base limit + ([weekly operating expenses](#weekly-operating-expenses) × loan term in game weeks) + 100% of [owned item resale value](Offices.md#current-design).**

Use the [cached weekly total](#weekly-operating-expenses) for employee wages, rent and mangaka installments. Hold that weekly figure constant over the term. Add resale value once after applying Loan Size research to the base. Exclude cash. [Option C](#bank-interest-surcharge) governs interest separately. The [bailout](#family-bailout) still forecasts actual commitments over 12 weeks.

The table assumes Normal difficulty, an unlocked term and zero resale value. Add the publisher’s current item resale value to the applicable cell.

| Weekly expenses | Term | Starting base | Loan Size I | Loan Size II | Loan Size III |
| ---: | --- | ---: | ---: | ---: | ---: |
| $0 | 1 year | $25,000 | $50,000 | $100,000 | $200,000 |
| $0 | 2 years | $25,000 | $50,000 | $100,000 | $200,000 |
| $0 | 5 years | $25,000 | $50,000 | $100,000 | $200,000 |
| $480 | 1 year | $48,040 | $73,040 | $123,040 | $223,040 |
| $480 | 2 years | $71,080 | $96,080 | $146,080 | $246,080 |
| $480 | 5 years | $140,200 | $165,200 | $215,200 | $315,200 |
| $1,000 | 1 year | $73,000 | $98,000 | $148,000 | $248,000 |
| $1,000 | 2 years | $121,000 | $146,000 | $196,000 | $296,000 |
| $1,000 | 5 years | $265,000 | $290,000 | $340,000 | $440,000 |
| $3,000 | 1 year | $169,000 | $194,000 | $244,000 | $344,000 |
| $3,000 | 2 years | $313,000 | $338,000 | $388,000 | $488,000 |
| $3,000 | 5 years | $745,000 | $770,000 | $820,000 | $920,000 |
| $8,850 | 1 year | $449,800 | $474,800 | $524,800 | $624,800 |
| $8,850 | 2 years | $874,600 | $899,600 | $949,600 | $1,049,600 |
| $8,850 | 5 years | $2,149,000 | $2,174,000 | $2,224,000 | $2,324,000 |

With a $25,000 base, $1,000 in weekly expenses and $10,000 in resale value, the one-year limit is $25,000 + ($1,000 × 48) + $10,000 = **$83,000**.

At Loan Size III on Normal, $10,000 in weekly expenses and $200,000 in resale value give a five-year limit of $200,000 + ($10,000 × 240) + $200,000 = **$2,800,000 per loan**. Five free slots allow **$14,000,000** in total if these inputs stay constant. 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Flag repeated use of the same resale value and temporarily inflated expenses for balance testing.

### Loan slots

Difficulty sets the starting limit. Prestige unlocks [Business research](Research.md#research-nodes). Each completed Loan Slots upgrade permanently adds one slot, even if prestige later falls. Loan Size research changes the borrowing amount separately.

| Difficulty | Starting slots | After Loan Slots I (prestige 2) | After II (prestige 3) | After III (prestige 4) |
| --- | ---: | ---: | ---: | ---: |
| Easy | 3 | 4 | 5 | 6 |
| Normal | 2 | 3 | 4 | 5 |
| Hard | 1 | 2 | 3 | 4 |

The starting loan uses one slot. Easy starts with two free slots, Normal with one and Hard with none. On Hard, repay the family loan or complete Loan Slots I before ordinary borrowing.

Display active loans / normal limit. Count each loan with a positive remaining principal once. Derive slot usage from balances.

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

Use the [monthly payment formula](#bank-loan-payments-and-rate-changes) at the fixed bailout rate. Bank surcharges, bank research and temporary bank events do not apply. Hold principal constant below to compare difficulty terms. Calculate with full precision and round only for display.

| Difficulty | Annual rate | Months | Monthly payment | Total interest | Total repaid |
| --- | ---: | ---: | ---: | ---: | ---: |
| Easy | 3.75% | 84 | $1,984.31 | $20,282.02 | $166,682.02 |
| Normal | 5% | 60 | $2,762.75 | $19,364.92 | $165,764.92 |
| Hard | 6.25% | 36 | $4,470.37 | $14,533.46 | $160,933.46 |

**Overlap on Normal.** After 48 scheduled payments on the original $50,000 family loan, $30,000 in principal remains over 72 months. Total family debt immediately after the bailout is $176,400. Pay approximately $416.67 on the starting loan and $2,762.75 on the bailout each month for 60 months. Then pay only the starting loan for the remaining 12 months. If the original loan was already repaid, only the new payment applies. The 12-week reserve excludes these payments.

### Bank interest surcharge

**79C · Option C for prototype testing.** Immediately before issuing each bank loan, use the outstanding principal on existing bank loans. Exclude family loans. Calculate adjusted assets for this surcharge only. Leave company cash, the borrowing limit and the bailout calculation unchanged.

**Adjusted assets = [owned item resale value](Offices.md) + max(0, cash − outstanding bank principal)**

Add the surcharge once to the decade’s difficulty-adjusted base rate. Only the surcharge is capped at 20 percentage points. Check these conditions in order.

| Outstanding bank principal | Adjusted assets | Surcharge in percentage points |
| --- | --- | ---: |
| None | Any amount | 0 |
| Positive | Zero or negative | 20 |
| Positive | Positive | min(20, 10 × bank principal ÷ adjusted assets) |

At a 5% base rate, $10,000 of bank debt and $10,000 of adjusted assets give a 15% annual rate. At $5,000 of adjusted assets or less, the rate reaches 25% before other modifiers. Zero adjusted assets alone do not disqualify the player.

#### Potential exploit to test — borrowing in quick succession

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> The previous formula counted all cash. Players could lower later interest rates by retaining earlier loan proceeds until the last application. Option C offsets those proceeds with the matching bank principal. Verify that issuing a loan increases cash and bank debt together before the next quote.

**Regression test.** Start with zero cash, zero debt, $200,000 in resale value and five free slots. Use five hypothetical $2.8 million loans over 60 months at the 1980s Normal base rate of 5%. Hold resale value constant. Assume no interest research, events, fees or payments between applications.

| Scenario | Annual rates on loans 1–5 | Total repaid |
| --- | --- | ---: |
| Previous formula, keep the proceeds | 5%, 14.33%, 14.66%, 14.77%, 14.82% | $19,032,374 |
| Option C, keep the proceeds | 5%, 25%, 25%, 25%, 25% | $22,894,457 |
| Option C, spend each loan before the next application | 5%, 25%, 25%, 25%, 25% | $22,894,457 |

Use full precision for payments. Also test whether buying resellable items with borrowed cash makes further borrowing too cheap. This comparison holds item value fixed.

### Bank loan payments and rate changes

At signing, lock the decade’s difficulty-adjusted base rate plus the current debt surcharge. Later changes to assets, bank debt or decade leave that rate unchanged. **9B · A.** Each [Loan interest level](Research.md#research-nodes) discounts the original locked rate by 5% of that rate. Add the levels together, then add active event changes in percentage points. Apply this to existing and new bank loans only.

**Effective annual rate = locked rate × (1 − 0.05 × completed levels) + active event adjustment.**

A 5% locked rate with three levels becomes 4.25%. During a +2 point event it becomes 6.25%, returning to 4.25% at expiry. Five levels give a 25% discount on the locked rate.

- **Events.** Apply temporary interest changes to outstanding bank loans while the event is active. Remove the adjustment when it expires.
- **Research.** Completed loan interest research permanently reduces the rate on existing and future bank loans. Keep the research discount when an event expires.
- **Monthly payments.** At signing and whenever the effective rate changes, calculate the payment needed to repay the outstanding principal over the remaining months. Keep the original payoff date. Each payment covers that month's interest first, then reduces principal. Past payments stay unchanged.
- **Total repayment.** Store the cumulative principal and interest paid per loan, including early repayments. Add projected remaining payments to that total. Forecast on a copy of the balance using current research and known expiry dates from active [Events](Events.md). Recalculate at each expiry over the remaining term. Refresh after payments and rate changes. Exclude future unannounced events and research. Forecasting never posts cash or changes the live loan.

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

[Sales](Sales.md), [Calendar and Simulation](Calendar%20and%20Simulation.md), [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md), [Offices](Offices.md)
