# Weekly mangaka payments

**Prototype result.** In the five-contract example, weekly installments reduce the largest expense from **$18,500 to $8,850**. Both schedules cost **$82,400** over 12 weeks. The tradeoff is earlier spending. The publisher has $3,850 less cash after week 1 and the same cash after week 4.

Open **Tools → My Manga Publisher → Weekly Contract Budget** in Unity. The sample starts with $100,000, no sales and five contracts. Try **Pay week** four times, then **Reset sample**. To try a different salary, open **Add a signed contract**, select **Salary**, choose **Monthly** or **Annual**, and enter the amount and paid weeks. Changes are temporary.

## What each publisher stores

Use one [PublisherBudget](../Assets/Contracts/Runtime/PublisherBudget.cs) per publisher. Its active list stores contract IDs, signed terms, paid weeks, delay weeks and the next installment. The publisher keeps a running total of installments alongside staff wages and rent. The dictionary exists only in the benchmark for comparison.

| Event | Effect on the publisher |
|---|---|
| Sign | Add the contract and its first installment. Cash changes when the week is paid. |
| Delay or resume | Adjust the total by the difference between the old and new installments. |
| End | Subtract the next installment and remove the contract. Payments already made stay paid. |
| Pay a week | Deduct wages, rent and installments once. Advance terms, drop expired contracts and calculate the next total in the same pass. |
| Request a bailout preview | Calculate the remaining payments due within 12 weeks. Leave cash and signed contracts unchanged. |

Reading the weekly total takes constant time. Finding, signing and ending a contract can each require a linear search by ID. Paying a week and forecasting 12 weeks each take one pass over the active contracts. The forecast uses the number of covered weeks per contract, so it does not run 12 separate simulations.

## Where the money goes

One game month contains four weeks. One game year contains 48. A $48,000 annual salary costs $1,000 per week. A $10,000 monthly salary costs $2,500 per week. Enter the agreed amount after any discounts or difficulty adjustments. [PaymentPlan](../Assets/Contracts/Runtime/PaymentPlan.cs) stores cents and carries rounding differences forward so a completed cycle pays the exact signed amount.

| Sample contract | Terms | Weekly cost | Paid in 12 weeks |
|---|---|---:|---:|
| One-shot | $8,000 over four weeks | $2,000 | $8,000 |
| Per chapter | $1,000 weekly for 30 chapters | $1,000 | $12,000 |
| Per arc | $7,600 for four chapters, one every two weeks | $950 | $7,600 |
| Time period | $48,000 annual rate, eight weeks left | $1,000 | $8,000 |
| Whole manga | $3,600 per monthly chapter, active throughout | $900 | $10,800 |
| **All mangaka** | | **$5,850 in week 1** | **$46,400** |

Staff wages of $2,520 and rent of $480 add $3,000 every week. The one-shot ends after week 4. The arc and salary end after week 8.

| Weeks | Weekly expenses | Highest expense under delivery payments | Cash at period end under either schedule |
|---|---:|---:|---:|
| 1–4 | $8,850 | $18,500 | $64,600 |
| 5–8 | $6,850 | $10,500 | $37,200 |
| 9–12 | $4,900 | $7,600 | $17,600 |

The [week-by-week comparison](WeeklyExample.csv) uses the same five agreements for both schedules. The delivery comparison pays the one-shot on release, pays serial work per delivered chapter and keeps salary weekly. The weekly version pays no second fee on release. This example starts on the first week of every agreement and completes full payment cycles. Mid-cycle forecasts, delays and early endings can produce different totals.

### Bailout preview

The reserve covers $46,400 of mangaka installments plus $36,000 of wages and rent. Multiplying week 1 by 12 would give $106,200, **$23,800 too much**. The preview adds the $64,000 bank payoff to the $82,400 reserve for a **$146,400 family loan**. Only the reserve would go into company cash. The preview issues no loan and changes no bank terms.

### Assumptions to playtest

- A delay pauses future production installments and extends the paid schedule. Salary continues. A whole-manga deal remains active until a known end date or an explicit end, without consulting the hidden chapter target.
- Ending a contract stops future payments. Cancellation fees, relations, negotiation, renewals and save data are outside this experiment. The delivery schedule is retained for comparison.

## List or dictionary?

**Decision: use a list with a cached weekly expense total.** Regular weekly updates visit every agreement. Individual searches are occasional.

### Original benchmark before switching to the list

The original prototype used a dictionary for weekly payments and forecasts. At 200 active contracts, a list was faster to sum, while a dictionary found an individual contract about 13.5 times faster. Both can keep a running total. Reading it avoids either scan.

| Operation at 200 contracts | List, µs | Dictionary, µs |
|---|---:|---:|
| Find a random contract by ID | 0.293 | 0.022 |
| End and replace one contract | 0.518 | 0.166 |
| Sum every next installment | 0.747 | 1.104 |

The stored total read measured about 0.006 µs, including benchmark overhead. Treat that tiny figure as approximate. The more useful measurements are the full operations below.

| Active contracts | Pay one week, ms | Forecast 12 weeks, ms |
|---:|---:|---:|
| 5 | 0.0007 | 0.0006 |
| 50 | 0.0068 | 0.0057 |
| 200 | 0.0227 | 0.0215 |
| 500 | 0.0569 | 0.0526 |
| 1,000 | 0.1130 | 0.1055 |
| 10,000 | 1.1426 | 1.0519 |

These are local medians from seven timed batches after warm-up on Unity 6000.5.6f1's standalone Mono runtime. The lookup tests use the same seeded IDs. The list preserves order on removal. The forecast uses equal numbers of all five contract types. Weekly payments use ongoing titles with one-, two- and four-week cycles to keep the roster size constant. Timings exclude the Editor UI, file access and the rest of the game. [Raw timings](Timings.csv) include the minimum, maximum and iteration count.

## Repeat the checks

In Unity, run **Window → General → Test Runner → EditMode → MyMangaPublisher.Contracts.Tests**. The [tests](../Assets/Contracts/Tests/PublisherBudgetTests.cs) cover the sample, both salary periods, duplicate charges, delays, rounding, early endings and a 500-contract forecast checked against 12 actual payments.

From the project folder, the first command regenerates the cash comparison. The second benchmarks the current list implementation against a dictionary and saves a separate timing CSV.

```powershell
.\Benchmarks\Run.ps1 -ExampleOnly
.\Benchmarks\Run.ps1 -Output .\Benchmarks\ListTimings.csv
```
