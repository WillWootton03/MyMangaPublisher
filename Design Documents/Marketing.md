# Marketing

Marketers promote titles before launch and can boost sales and new fans on any promoted release, including chapter one. See the [Marketing diagrams](Diagrams/Marketing.md).

## Marketers

Use the [employee rules](Employees.md) for pay, hiring, workload and progression. Apply [office and copier bonuses](Offices.md#marketers-in-offices) in the marketer’s room.

| Skill | What it does | Per point over 50 | At 10 | At 100 |
| --- | --- | --- | --- | --- |
| Creativity | Boost size | +0.5% boost | -20% | +25% |
| Budgeting | Campaign cost | -0.2% cost | +8% | -10% |
| Targeting | Share of the boost for crossover demographics | +0.5 percentage points | 30% | 75% |

- **XP.** Per promoted chapter, each of the three skills earns [5 base XP](Employees.md#task-based-skill-xp) for small campaigns, 10 for medium (2×) or 15 for big (3×). Apply the [overall XP conversion](Employees.md#skills-and-levels).
- **Slots.** One slot covers one campaign. Overload weakens all of the marketer’s campaigns.

### Marketer overload

**11A · Option A, prototype.** Read [work slots and Workaholic](Employees.md#skills-and-levels) from the assigned employee. Count active campaigns, including launches waiting for chapter one. Recount when assignments, role, leave or capacity change. Use the [editor overload curve](Editors.md#editor-overload) with campaigns in place of titles.

- Unprotected extras **n = max(0, active campaigns − work slots − Workaholic allowance)**. The allowance is one with the trait, otherwise zero.
- Reduce every active campaign’s effect by **min(50, 2.5 × n × (n + 1))%** of its boost. Leave prices unchanged by overload. Before research, a 20% boost with one unprotected extra campaign becomes 19%.
- Add **n × (n + 3) ÷ 2** stress once per working marketer at weekly close. After the effect cap, multiply both penalties by **1 − 0.10 × completed Workload Planning levels** (0–5). Preserve fractions.
- When n is positive, apply the existing −10 mood target and −1 weekly employee–publisher relation once through [Employees](Employees.md#mood) and [Relationships](Relationships.md). These flat penalties are unchanged by research.

| Unprotected extras | Effect reduction before research | Weekly stress before research |
| ---: | ---: | ---: |
| 0 | 0% | 0 |
| 1 | 5% | 2 |
| 2 | 15% | 5 |
| 3 | 30% | 9 |
| 4 | 50% | 14 |
| 5 | 50% | 20 |

### Calculating price and effect

Read the selected [channel’s era and size](#channels-by-decade). Apply [mood productivity](Employees.md#mood) once to the employee’s current skills. For testing, keep fractional effective skill values within the 0–100 skill scale. Use the skill table above for the resulting Creativity and Budgeting factors. Read equipment and room bonuses from [Offices](Offices.md#marketers-in-offices).

- **Price** = channel price × Budgeting factor × copier factor (0.95 with a copier, otherwise 1). Use decimal money. Once paid, the charge is final.
- **Effect** = channel effect × Creativity factor × marketing office factor (1.05 or 1) × current event factor × (1 − overload reduction). Apply the reduction as a fraction. For testing, a [marketing high or slump](Events.md#individual-events) affects output once (×1.025 or ×0.95), leaving the price unchanged. Use only the [current effect](Events.md#replacing-active-effects).
- Use the same pre-release employee and room state for all effects on that release. Award XP afterwards. Apply Targeting to running campaigns only.

### Demographic targeting

**Prototype A.** Running campaigns give the full boost to the [target age and gender groups](Fans.md#audience-by-target-group). Treat other groups as crossover readers, including existing fans. Keep all eight groups separate.

**Crossover share = 0.50 + 0.005 × (Targeting − 50)**

Multiply the full campaign boost by this share for crossover groups only. At Targeting 10, 50 and 100, a 20% boost gives crossover readers 6%, 10% and 15% respectively.

| Shonen campaign at Targeting 50 | Male | Female |
| --- | ---: | ---: |
| Children | +20% | +10% |
| Teens | +20% | +10% |
| Adults | +10% | +10% |
| Elderly | +10% | +10% |

Apply each group’s rate once to its eligible base sales and new fan gains. Preserve existing demographic counts. When new fans have no recorded source group, use the [genre distribution](Fans.md#audience-distribution-by-genre) before applying the boost. Sum unrounded results. Keep the original casual audience and fan ceiling. A group with no base activity gets no extra sales or fans.

Read the [Fans target table](Fans.md#audience-by-target-group) once per configuration. Cache one eight-bit membership mask per genre and rebuild it if the table changes. A running campaign produces one eight-group result for [Sales](Sales.md#sales-modifiers-and-pricing) and [Fans](Fans.md#market-saturation) to share. Use age **and** gender. Gekiga gives the full boost to male and female adults and elderly readers. With the same example it gives those four groups +20% and the four child and teen groups +10%. See the [isolated targeting benchmark](Performance.md#marketing-targeting).

## Campaigns

**Eligibility.** Only the player runs campaigns. [Rivals](Publishers.md#ai-publishers) and the [demo](Game%20Modes%20and%20Tutorial.md#tutorial-and-demo) have no marketing. Verify an eligible title owned by this publisher, an employed working marketer, a [complete equipped workstation](Offices.md#marketers-in-offices), an unlocked channel, a valid size and an available campaign type before charging. Reject closed titles and launches after chapter one. Allow overload and apply its penalties.

There are two campaign types, each in small, medium and big sizes.

- **Launch (11D · B).** Pay once at activation before chapter one. Reserve one slot until actual publication, including postponements. Immediately before first sales, apply the bonus once to [starting popularity](Manga.md#popularity) after personal fans, Legend status and Crowd Pleaser, then clamp to 0–100. Credit launch XP at publication and release the slot. The launch never creates a second sales or fan multiplier.
- **Running boost (11B · B).** Pay for the first promoted chapter at activation. On the first actual promoted release, calculate the current effect and consume the advance without charging again or settling a difference. For each later promoted release, recalculate both price and effect immediately before sales. Pay once and grant the boost once. Carry the advance through delays. No release means no new charge, benefit or XP.
- **Cancellation.** Stop future boosts and payments immediately. All prior charges, including an unused advance, are nonrefundable.
- **Limits.** Allow one launch and one running boost per manga. Campaigns cannot backfire.

### Running campaign duration

Choose a term independently of size. Size sets the price per promotion, boost and XP. Duration sets how long the campaign can promote releases. Launch campaigns end at chapter one regardless of size.

| Term | Game months | Game weeks | Weekly releases | Biweekly releases | Monthly releases |
| --- | ---: | ---: | ---: | ---: | ---: |
| Short | 2 | 8 | 8 | 4 | 2 |
| Medium | 4 | 16 | 16 | 8 | 4 |
| Long | 6 | 24 | 24 | 12 | 6 |

Release counts assume an uninterrupted [schedule](Calendar%20and%20Simulation.md#release-schedules). Count the activation week as week one. Include releases in the last covered week, then close the campaign and free its slot even if nothing published that week. No automatic renewal or expiry fee.

**Prototype timing.** Normal gaps between chapters count toward the term. Pause the term during explicit postponements or marketer suspension. Count overlapping pauses only once. Resume when both conditions clear, keeping any unused advance. For example, a short campaign starting in January week 3 covers releases through March week 2, or March week 3 after one paused week.

### Campaign lifecycle

- **Delayed launch.** Book a medium 1980s launch in week 1 with neutral modifiers. Pay $10,000 and occupy one slot. Chapter one slips from week 2 to week 4. Keep the slot in weeks 2 and 3. In week 4, add 10 popularity, award 10 base XP to each marketing skill and free the slot. No second fee. A separately booked running campaign uses its own slot and payment.
- **Unavailable marketer (11C · B).** On departure, role change, loss of a [suitable workstation](Offices.md#workstation-assignments) or required equipment, or burnout leave, suspend affected campaigns and release the former employee’s assignments. Retain any unused advance. Show a reassignment action. Resume on assignment to an eligible marketer, including the returning employee. Do not bill, boost or grant XP during suspension. A missed release is never replayed. If chapter one publishes during suspension, close the unused launch without a refund. A suspended running advance remains available for the next promoted release.
- **Cancellation and ending.** CampaignService checks the request and coordinates unlinking and slot release. The campaign accepts a terminal transition once. Canceling or closing a suspended campaign never restores its advance. A normal final release receives any eligible promotion before all remaining campaigns close. An ending without publication closes them immediately. Never charge for cleanup.
- **Posting and recovery.** [Finances](Finances%20and%20Economy.md#monthly-operating-profit) records each charge in the month paid. Save campaign status, assignment, selected channel and size, final covered week or remaining paused term, unused advance and committed release work together. A reload cannot duplicate a charge, boost, XP or slot release.

### Recalculation timing

**Prototype B uses the actual promoted release.** These other schedules are comparisons for testing. Repricing never moves the billing trigger or changes the selected channel’s era. A four-week quote period would refresh an ongoing campaign automatically.

| Review schedule | First refresh for activation in January week 3, first promotion in week 4 |
| --- | --- |
| Each promoted release (active) | January week 4 for effect. Price starts changing on the second promoted release. |
| Every four weeks from activation | February week 3, then every four weeks |
| Four weeks after a promoted release | February week 4. Keep the earliest pending date so frequent releases cannot keep pushing it back. The next promotion after refresh starts the next interval. |
| Start of the next calendar month | February week 1, then the first week of each month |
| Weekly | Start of January week 4, then every week |

**Comparison.** Assume weekly releases and a medium 1980s running campaign. The first release in January week 4 uses its $5,000 advance. Reassign the campaign from an employee with Creativity and Budgeting 50 to one with 80 in both skills after February week 1 starts but before publication. Hold other factors neutral. A refresh changes the price from $5,000 to $4,700 and the full boost from +20% to +23%. Assume scheduled refreshes happen at the start of a week.

| Timing | First release with the new terms | February charges for four releases |
| --- | --- | ---: |
| Per promoted release | February week 1 | $18,800 |
| Weekly | February week 2 | $19,100 |
| Four weeks from activation | February week 3 | $19,400 |
| Four weeks from first promotion | February week 4 | $19,700 |
| Calendar month | March week 1 | $20,000 |

For an alternative using a saved quote, only the price and effect would be held between reviews. Always check eligibility, suspension, cancellation and release dates immediately. The testing default needs no recurring quote refresh.

### Launch Targeting alternative for later testing

**Option B (inactive).** If Targeting should also affect launch campaigns, multiply the popularity bonus after Creativity by **1 + 0.002 × Targeting**. Apply this once to the launch bonus alone. Keep Budgeting and running campaigns unchanged.

| Targeting | Prototype A | Option B |
| ---: | ---: | ---: |
| 1 | +10.00 | +10.02 |
| 25 | +10.00 | +10.50 |
| 50 | +10.00 | +11.00 |
| 75 | +10.00 | +11.50 |
| 100 | +10.00 | +12.00 |

Both columns assume a launch bonus of 10 popularity after Creativity.

## Channels by decade

New channels unlock automatically each decade. Each generation adds 25% of the original 1980s price and improves the effect. Older channels keep their original prices and effects.

| Channel era | New channels |
| --- | --- |
| 1980s | Posters, magazine ads, TV ads |
| 1990s | Anime tie-ins, merchandise, conventions |
| 2000s | Websites, mobile ads |
| 2010s | Social media, themed cafés |
| 2020s | Streaming, influencers |

**Launch campaigns.** Pay once for starting popularity. Each decade adds 1, 2 or 3 points by size.

| Channel era | Small | Medium | Big |
| --- | --- | --- | --- |
| 1980s | +5, $4,000 | +10, $10,000 | +15, $20,000 |
| 1990s | +6, $5,000 | +12, $12,500 | +18, $25,000 |
| 2000s | +7, $6,000 | +14, $15,000 | +21, $30,000 |
| 2010s | +8, $7,000 | +16, $17,500 | +24, $35,000 |
| 2020s | +9, $8,000 | +18, $20,000 | +27, $40,000 |

**Running campaigns.** Pay per promoted release. Each decade adds 1, 3 or 5 percentage points to sales and new fan gains by size.

| Channel era | Small | Medium | Big |
| --- | --- | --- | --- |
| 1980s | +10%, $2,000 | +20%, $5,000 | +30%, $10,000 |
| 1990s | +11%, $2,500 | +23%, $6,250 | +35%, $12,500 |
| 2000s | +12%, $3,000 | +26%, $7,500 | +40%, $15,000 |
| 2010s | +13%, $3,500 | +29%, $8,750 | +45%, $17,500 |
| 2020s | +14%, $4,000 | +32%, $10,000 | +50%, $20,000 |

## Related documents

[Employees](Employees.md), [Offices](Offices.md), [Sales](Sales.md), [Fans](Fans.md)
