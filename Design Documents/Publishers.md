# Publishers

The player and 10–200 rivals compete in Japan. All publishers share a reader market, staff pools, annual awards and prestige rankings. See the [Publishers diagrams](Diagrams/Publishers.md).

## Shared rules

- Track company identity, office tier, staff, signed mangaka, active series, catalog, [weekly finances](Finances%20and%20Economy.md) and [fans](Fans.md).
- Each publisher references one active contract list in Contracts and one [financial ledger](Finances%20and%20Economy.md#weekly-operating-expenses) for cash and cached weekly expenses. The starting budget initializes cash once. Check affordability against current funds. Weekly processing visits every agreement. Search the list by contract ID for occasional individual lookups.
- Compare [market share](Sales.md#where-the-figures-go) over 12 weeks. Use the same [awards](Awards.md) and [annual prestige ladder](Prestige%20and%20Progression.md) for all publishers.
- Rivals receive pitches, can take eligible declined pitches and can [bid for available mangaka](Contracts.md#weekly-bidding). Player recruitment follows the restrictions below.

## Top 50 and recruitment

Open the compact **Top 50** dropdown from the menu. Default to calendar-year copies sold. Each of the [six sorts](Sales.md#top-50-rankings) updates the ranking and metric column. Link the title and mangaka separately.

**Profiles on demand.** The Top 50 ranks manga titles. Build only the selected profile when opened, using the row’s manga ID or mangaka ID to read the current records. Keep the title’s publisher separate from the mangaka’s current employer. Recheck relevant data if it changes while the profile is open. Closing the profile discards its display data. Never save a second copy of contracts, skills, sales or chapter history for this menu.

| Rank | Cover | Manga title | Mangaka | Copies sold, year to date | Latest chapter | Latest chapter score |
| ---: | --- | --- | --- | ---: | ---: | ---: |
| 1 | Small cover thumbnail | Sample title | Mangaka name | 825,000 | 104 | 87/100 |

- **Select the title** to open the manga profile. Show the cover, publisher, genre, topics, publication status, release schedule, sales compared with the same period last year and [chapter history](Manga.md#chapter-history). Keep the latest published chapter and its saved score visible during delays.
- **Select the mangaka** to open their profile. Show their current publisher, contract type, remaining commitment and agreed compensation with its payment unit. Show remaining weeks or chapters for fixed terms. For one-arc or one-title deals, show the contractual endpoint without revealing hidden story length. If unsigned, clear the previous contract details. During a [recruitment stress break](Mangaka.md#getting-mangaka), show the return date and disable offers for all publishers. Otherwise show “Available” when eligible.
- **Current skills.** During prototype testing, show all six current skill ratings exactly. Keep potential caps hidden.
- **Full game.** Require an editor’s [scouting report](Editors.md#scouting-forecasts) to show estimated skill ranges. Without a report the profile shows no skill ratings.

Keep profiles visible while a mangaka is signed elsewhere. Disable offers throughout the term, including its final 10% and any renewal.

For unsigned mangaka, use the [player approach rule](Contracts.md#player-initiated-recruitment). Contracts checks availability and Relationships checks for a prior signing and a current relation above zero. Explain any restriction on the profile. Check again before opening negotiations and before submitting an offer.

Approaching an eligible free mangaka for new work opens [weekly bidding](Contracts.md#weekly-bidding). Existing titles remain with their publisher and follow the [series ending rules](Manga.md#from-pitch-to-ending). Rehiring a mangaka never revives or transfers an old series. Editors still handle new pitches.

## The player's publisher

Follow [new-game setup](Game%20Modes%20and%20Tutorial.md#new-game-setup). The first editor joins when hired. Only the player builds rooms, directs research, takes bank loans and can request a family bailout.

## AI publishers

Use the player flag to distinguish the player from rivals. Only rivals have a publisher style. In a historical world use fictional counterparts of real publishers. Otherwise generate rivals at random. Starting prestige determines budget, office tier, roster, catalog and fan base. Save the [audience-weighted focus](Settings.md#genre-demographics-and-roster-generation) separately from personality. For Tutorial, cover all five non-Shonen genres once, allocate the remaining rivals using those five staffing weights, then shuffle. Rival focus steers recruitment without player specialty bonuses.

| Prestige | Starting chance | Budget |
| --- | --- | --- |
| 1 | 20% | $100,000 |
| 2 | 25% | $250,000 |
| 3 | 30% | $600,000 |
| 4 | 15% | $1,500,000 |
| 5 | 10% | $4,000,000 |

- **Staff.** Rivals can lose employees to poaching. Track skills, levels and salaries. Assume 100% employee productivity and skip ordinary employee mood, stress, facilities and burnout checks. The [mangaka’s working conditions](#rival-series-simulation) still affect production. Apply [temporary overload](#temporary-overload-after-relegation) during relegation.
- **[Opening hires](Prototype.md#roadmap).** Once the people pools exist, protect the three player choices and give each rival one immediate hiring attempt in its focus genre. Use generation order. Take only existing, available editors from the [shared pool](Employees.md#hiring-firing-and-poaching). Reserve 30% of opening funds for the first year of staff pay. Divide this limit by 48, rounding down to whole cents, and subtract existing weekly commitments before comparing weekly salary offers. Pay only at the weekly close. Respect current cash and the headcount limit. Leave an unfillable post vacant. Later pitches can trigger more hires.
- **Pitches.** Rival editors roll for [original pitches](Editors.md#pitches) monthly, even if the player never declines one. Full editors cannot roll. Use the [monthly quality projection](Editors.md#weighted-pitch-selection) for selection. Editors applies its [prestige thresholds](Editors.md#declined-pitches) only to pitches the player declined. Contracts checks [target eligibility and rival interest](Contracts.md#rival-bid-chances) once per opportunity before bidding. Recheck eligibility as required for revised offers without rerolling interest.
- **Production.** Assign one [qualified editor](#editor-slot-reservations) per running title. Use the manga’s actual genre expertise. Skip new work if no eligible editor has a slot.
- **Other departments.** Rivals hire no marketers or researchers in the prototype. Unemployed candidates still follow the [12-month replacement rule](Employees.md#tracking-unemployment).
- **Resizing.** Apply the editor limit immediately when prestige changes. Schedule the [office move](#rival-office-moves) separately.
- **New titles.** Most rival titles should come from editor pitches, including eligible pitches declined elsewhere. Review the share of new titles from pitches versus targeted recruitment during testing. All rival styles follow the [selective bidding rules](Contracts.md#rival-bid-chances). The current publisher can respond to an advance offer for its own mangaka.
- **Styles.** Safe publishers favor proven genres and rarely poach. Trend chasers react quickly to market shifts. Talent hunters bid more aggressively for eligible mangaka. See [weekly bid increases by style](Contracts.md#rival-spending-by-personality-option-c). Niche publishers specialize in one or two genres and retain staff.
- **Bankruptcy.** Only prestige 1 rivals can fail. Replace them as described below.
- **Automatic unlocks.** AI publishers instantly unlock every research node for their prestige level when they reach it, and every decade node when the decade changes ([Research](Research.md)).

### Rival personality selection

**14C · A, prototype.** Give every enabled rival personality an equal chance. The four defaults are Safe, Niche, Trend Chaser and Talent Hunter at **25% each**. Keep these selection odds separate from [how each style bids](Contracts.md#rival-spending-by-personality-option-c).

At [campaign setup](Settings.md#world-size-and-publisher-capacity), build the list from distinct enabled styles in a stable order. For each rival, independently draw one uniform index from 0 through the list length minus one. Repeats are allowed. Four rivals can share a style. The player never enters this draw.

| Enabled styles | Chance per enabled style |
| ---: | ---: |
| 1 | 100% |
| 2 | 50% |
| 3 | 1/3 (about 33.33%) |
| 4 | 25% |
| 5 (future example) | 20% |

Show **100% ÷ enabled count** as a preview. The draw uses the list directly so rounded percentages never skew the odds. Disabled styles have zero chance. Require at least one enabled style before generation.

Save the enabled style IDs with the campaign and the chosen style on each rival. A replacement draws once from that campaign’s list. Loading, changing prestige or moving offices never rerolls a style. When a new style has defined behavior and bidding rules, include it among the new-game choices without altering existing campaigns.

### Rival office moves

**14D · C, prototype.** When a rival changes prestige tier at year end, draw **1, 2 or 3 months** with equal probability for that rival. Schedule one move to the new tier at the corresponding January, February or March close. Keep paying the [occupied office’s rent](Offices.md#rival-offices) until then.

Save the publisher ID, destination tier and due week (year-end week + 4 × months drawn). Restore the same date on load. At [month close](Calendar%20and%20Simulation.md#period-processors), process only due moves for open rivals. Skip canceled or completed moves. A replacement publisher never inherits a closed rival’s move.

Change the occupied tier and [settle the move](Finances%20and%20Economy.md#monthly-operating-profit) together, before closing the ledger. The first weekly payment after the move uses the new rent. Skip player listings and furniture sales.

### Starting rival fans

**14B · C, prototype.** Set the rival’s opening publisher audience once at generation. Use the rival’s starting prestige and the [shared fan distribution](Fans.md#starting-fans-and-classification). Apply the same rule to a replacement rival at Tier 1. The former publisher’s followers never transfer.

| Starting prestige | Publisher fans |
| --- | ---: |
| 1 | 830 |
| 2 | 5,000 |
| 3 | 25,000 |
| 4 | 100,000 |
| 5 | 500,000 |

Use the opening total for [LastYearFans](Prestige%20and%20Progression.md#annual-fan-points). These fans count once as publisher followers. They earn no opening prestige or award points. Each new title starts at zero. Use [common sales and format rules](Sales.md#base-purchases-per-release) and [buyer conversion](Fans.md#market-saturation) from the first release. Existing titles retain their followers. Later tier changes never reset the audience.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Balance risk.** Test whether the Tier 4–5 starting advantage compounds too quickly. Compare first-year sales, net fan change and promotions by starting tier with [14A occupancy](#starting-rival-manga) held constant. Check how often a smaller rival can catch up and how quickly inactive audiences decline.

### Starting rival manga

**14A · C, prototype.** After hiring the opening roster, total the normal manga slots provided by the editors actually hired. Multiply by the starting prestige rate below. For testing, round to the nearest whole title with halves up. Use this target only when generating a rival. Later prestige changes never add or remove titles to match a percentage.

| Starting prestige | Share of staffed slots | Target with 10 slots | Target with 24 slots |
| --- | ---: | ---: | ---: |
| 1 | 40% | 4 | 10 |
| 2 | 50% | 5 | 12 |
| 3 | 60% | 6 | 14 |
| 4 | 70% | 7 | 17 |
| 5 | 80% | 8 | 19 |

The target counts active titles only. Respect available mangaka, affordability, staffed capacity and any enabled [title ceiling](Settings.md#how-to-limit-rival-manga). Assign each title to a real editor who passes the [staffing check](#editor-slot-reservations). Leave a shortfall if the target cannot be met. For example, a Tier 3 rival with 24 slots targets 14 series. If only 12 are affordable, start with 12 and leave 12 slots open. A replacement rival uses its own roster and Tier 1 target.

### Rival editor limits

Use the rival’s current prestige × 10. The player’s staffing capacity remains tied to [workstations](Offices.md#rooms).

| Current prestige | Editor limit | Titles with full staff at level 1 | Titles with full staff at level 25+ |
| --- | ---: | ---: | ---: |
| 1 | 10 | 10 | 40 |
| 2 | 20 | 20 | 80 |
| 3 | 30 | 30 | 120 |
| 4 | 40 | 40 | 160 |
| 5 | 50 | 50 | 200 |

On relegation, dismiss only editors above the new headcount limit. **Dismissals = max(0, current editor count − 10 × new prestige tier).** For example, a drop to tier 3 dismisses seven editors from a roster of 37 and none from a roster of 28.

Rank editors by the mean of their [seven Editing skills](Employees.md#salary-and-raises) and dismiss the lowest averages first until the roster meets the limit. Exclude genre expertise, overall level and skills from other departments. Return dismissed editors to the shared pool and start their unemployment clock that month. Reassign active titles to qualified slots before pending bids.

### Temporary overload after relegation

**Prototype rule.** Fill matching specialist slots first. Distribute remaining series among eligible retained editors. Hold unsupported series until a qualified editor is available. Use the [editor overload calculation](Editors.md#editor-overload), including Workaholic and Workload Planning. Apply the production penalty once to each affected weekly contribution. Apply stress once per affected editor at weekly close, even in a week without releases. Stop the penalties as the excess clears. Skip ordinary rival workplace checks.

Block new titles while anyone is overloaded. Withdraw unsupported bids and use newly available slots to relieve overload first. Resume new signings when everyone is within capacity and a slot is free.

For example, 80 active series and 70 normal slots leave 10 temporary assignments above capacity. At 70 series the overload ends. With unchanged capacity and no reservations, the publisher can pursue a new title at 69 series.

### Editor slot reservations

**Staffing order.** The pitch identifies the mangaka and genre. Secure an editor before committing to a new title. Pass over busy, reserved and unaffordable candidates. Never generate an extra applicant to fill a vacancy.

1. Use an open specialist already employed by the rival, checking its own tier first and then one tier below.
2. Try to hire an available specialist from those tiers in the same order. A specialist qualifies regardless of the numeric rating.
3. If neither search succeeds, consider same-tier editors only, including affordable hires. Use their expertise in the proposed genre. Require at least **10 / 25 / 40 / 50 / 60** for tiers 1–5. Rank highest expertise first, then prefer an existing employee on equal expertise. Break remaining ties by lower salary and then original roster order. Use expertise, salary and roster order within each specialist step as well.
4. Without an eligible editor, pass on the pitch. Never hire above the rival’s tier or more than one tier below. For example, a tier 3 specialist qualifies with 30 in Shonen, while a tier 3 Kodomo editor needs 40 in Shonen. New tier 3 candidates have 15 outside their specialty, so substitution generally requires experience.

Use the same eligibility rules at opening, when considering declined pitches and when reserving future work.

Use the same level-based manga slots for every publisher. Prestige caps the rival’s editor headcount. An individual editor’s overall level determines their title capacity.

**Free slots per editor = max(0, normal manga slots − assigned titles − pending reservations).** Sum free slots across editors for headcount planning. For a particular manga count only eligible editors with space. For example, levels 4, 9 and 17 provide 1 + 2 + 3 = 6 slots. With five running series and one pending bid, the publisher has zero free slots.

1. Before considering an incoming pitch, a declined pitch or an outbound bid for new work, run the staffing check above. If it fails, skip this title or bid. The mangaka remains available for another eligible publisher. Use free slots after reservations for monthly pitch odds.
2. Reserve one slot on an eligible editor when pursuing a new title. Count the reservation once across all three offers or weeks. The best scout may advise the bid even if a different editor holds the slot.
3. Recheck eligibility and capacity before submitting and signing. If an editor leaves, reassign active titles first, then move outstanding reservations to matching free slots. Withdraw an unsupported bid before it can win. Never double-book a slot.
4. For a winning advance bid, keep the slot reserved until the current contract actually ends, including Conclusion extensions. At that boundary, [confirm the agreement](Contracts.md#pending-advance-agreements) using the reservation or another eligible editor. If the publisher cannot proceed, release the slot and return the eligible mangaka to the pool immediately. Convert the reservation into an assignment when the new work starts. Keep it between weekly rounds. Release it on final refusal, withdrawal, loss or expiry. Renewing the same active title uses its existing slot. An approach for new work cannot rely on a projected vacancy.

#### Looking up a reservation

**One opportunity per pursuit.** The campaign keeps one `Dictionary<Guid, Opportunity>` called `OpportunitiesById`. The key is stable for the lifetime of the pursuit. A lookup returns the current details and all editor reservations. There is no second search through pitches, contests or agreements.

| Current stage | Details returned by the same lookup | Owner of stage rules |
| --- | --- | --- |
| Pitch | Editor, publisher, selected idea and pitch status | [Editors](Editors.md#pitches) |
| Direct negotiation | Negotiating parties, request, submitted offers and outcome | [Contracts](Contracts.md#negotiation) |
| Bidding contest | Mangaka, week, bids, attempts and lockouts | [Contracts](Contracts.md#weekly-bidding) |
| Pending agreement | Winning bid and current contract ID | [Contracts](Contracts.md#pending-advance-agreements) |

Store one current set of details per opportunity. Its type identifies the stage. Each reservation pairs a publisher ID with one editor’s employee ID. The short list holds at most one pair per participating publisher. The editor advising a bid can differ from the one holding its slot.

- **Pitch.** A pitch can become a direct negotiation under the same ID. Preserve the accepted pitch information needed to create the manga. If an active salary already covers the work, skip negotiation. A renewal for an existing title needs no new slot.
- **Competition.** A weekly contest starts with its own ID. Revised offers use the same ID and existing reservation. An advance win changes the stage to pending. Remove losing reservations and keep the winner’s pair until activation. A later, independent attempt gets a new ID.
- **Example.** Looking up C42 returns the contest and two reservations, publisher A with editor E7 and publisher B with editor E3. If A wins an advance deal, looking up C42 now returns the agreed terms and only A’s E7 reservation. Reassignment changes the editor on that pair without changing the ID.
- **Close.** Convert a held slot to an assignment when work starts, or release it if the pursuit ends without a signing. Retire the live entry after required handoffs. Keep signed agreements in the existing contract list and retain required title history and deadlines.

Save each live entry once with its ID, current stage, details and reservation pairs. Rebuild the lookup and each editor’s reserved IDs on load. Validate IDs, editor ownership and one pair per publisher. Report missing or duplicate links and use the existing reassignment or withdrawal rules for lost capacity. Only affected opportunities need updating. Never scan the full dictionary to calculate free slots.

### Rival bankruptcy

At weekly close, use [Finances](Finances%20and%20Economy.md#bankruptcy) to check settled cash once. Only a Tier 1 rival can close, after four consecutive negative weeks. Zero or positive cash breaks the streak. Keep the player warning and bailout decisions separate. Resolve the following once before generating a replacement with a new publisher ID.

| Record | Outcome |
| --- | --- |
| Editors | Return to the unemployed pool. Record the closure as their last employment date. |
| Mangaka | Release all contracts without fees or mangaka–publisher relation penalties. Retain personal fans. |
| Ongoing series | Mark Discontinued and archive under the former publisher. |
| Finished titles, awards and achievements | Preserve historical records, including chapter scores. |
| Publisher fans | Remove the closed company’s active following. No fans transfer to its successor. |
| Outstanding debts | Write them off. |
| Replacement | Generate a new prestige 1 publisher with its own staff, budget and catalog. It inherits no contracts or titles. |

## Rival series simulation

**Implemented in Unity.** At title creation and weekly close, check the assigned editor’s employment and [genre qualification](#editor-slot-reservations). A valid substitute uses actual expertise in the title’s genre and keeps the original specialty. Preserve history and progress on invalid assignments without adding points or releasing. Weekly close never searches the hiring pool. Players can assign across genres.

**Implemented in the Unity prototype.** [Change Log 2 AI](Changelogs/Change%20Log%202%20AI.md) describes the change from fixed conditions and a chapter points roll. Resolve each eligible rival title once at weekly close. Read [AI production controls](Settings.md#rival-production-difficulty) once per batch.

1. **Arc length.** [Choose and save the chapter count](#rival-arc-length) once at arc start. Apply the usual length penalty to fit before calculating the baseline.
2. **Arc baseline.** At arc start, save **adjusted points per tick × arc fit × arc factor**. Enter fit as a fraction and draw the arc factor once from 0.90 to 1.10 for arc variation. Keep the per-tick result unrounded.
3. **Weekly production.** Skip inactive or paused titles. Finish any existing legacy hiatus under its original rule. Use the [editor’s weekly allocation](#ai-editor-targets) to split capacity between production and recovery. The AI makes no per-tick calls, rolls no work events and starts no new burnout breaks.
   - Score the work against **opening** Motivation, Inspiration and Stress. With influence `k = 0.40`, each mood factor is `1 − 0.0075 × k × (100 − mood)`. Stress subtracts `0.002 × k × stress` from the additive modifier. At the extremes each mood retains 70% and Stress deducts 8 percentage points.
   - Keep [genre expertise, traits and overload](Chapter%20Quality.md#chapter-modifier-values) at full strength. Use `rate = max(0, lockedRate × motivationFactor × inspirationFactor × (1 + sumOfSignedModifiers))`. Include the stress deduction once. Add `B × p × rate × 1.50 × difficulty` to progress, using the configured output in place of 1.50 on Custom. Apply the week’s condition changes once. Keep fractional progress and conditions.
   - **Publication.** Bank progress until due. Apply [curve B and one ±5% final-quality roll](Chapter%20Quality.md#rival-chapter-quality). Use a separate saved rival random stream. Save the result before updating history or rewards.
4. **Quality averages.** Update the arc and series totals and counts at publication. Use the unrounded mean of published chapter scores for each arc or series, including the closing chapter. The baseline serves only to generate scores.
5. **Genre XP.** Each simulated publication grants the mangaka [genre XP](Mangaka.md#genres) once in the published genre. Generating the arc baseline grants none.
6. **Everything else.** Popularity, fans, sales, awards and legends follow the same rules as your manga, so the two can be compared directly.

### AI editor targets

The assigned editor’s **overall level** sets weekly capacity `B` and target `T`. Levels 1, 6, 12, 18 and 24 unlock 8, 9, 10, 11 and 12 units of capacity respectively. Use `T = 30 + 70 × (level − 1) / 29` from level 1 to 30. Keep the full precision. Motivation and Inspiration should each reach at least T. Stress should stay at or below 100 − T. A title can start on either side of these limits.

| Level | Capacity | Minimum Motivation and Inspiration | Maximum Stress | Balanced production |
| ---: | ---: | ---: | ---: | ---: |
| 1 | 8 | 30 | 70 | 62.5% |
| 12 | 10 | 56.55 | 43.45 | 70% |
| 30 | 12 | 100 | 0 | 75% |

**Weekly decision.** Use four continuous shares of one week. Production `p`, Motivation `m`, Inspiration `i` and stress relief `s` sum to 1. Round only for display.

1. **Balanced.** Start with `p = (B − 3) / B` and `m = i = s = 1 / B`. Stay on Balanced until the week opens with either mood below target or stress above its ceiling. Equality alone never triggers the first intervention.
2. **Recovery.** On a breach set `HasIntervened` on the active series. Fund the deficits and this week’s work costs using the calculation below.
3. **Maintain.** After intervention, if the week opens within bounds but Balanced would cross a limit, fund just enough recovery to stay within bounds. Otherwise use Balanced. Carry actual conditions and the intervention flag across weeks, chapters, arcs and saves. An editor replacement changes future targets and rates while preserving prior work and conditions.

**Weekly allocation.** Let `M, I, S` be the opening values and `e = B − 8`. Each row gives the signed gap, cost of production and benefit of recovery per unit of capacity. A negative gap represents spare room.

| Condition | Gap d | Work cost c | Recovery R |
| --- | --- | --- | --- |
| Motivation | T − M | 1 | 2 + 0.05 × Encouragement + e |
| Inspiration | T − I | 1 | 2 + 0.05 × Ideation + e |
| Stress | S − (100 − T) | (1 − scheduling reduction) × (1 − 0.0015 × mangaka genre level) | 4.5 + e |

Scheduling reduction equals `(Scheduling − 50) × 0.002` below 50 and `(Scheduling − 50) × 0.004` at or above 50. For each row the required share is `need(p) = max(0, d + B × p × c) / (B × R)`.

- Choose the largest production share for which `p + sum(need(p)) ≤ 1`. Assign each recovery share its need. A stronger editor can free time for production even when both moods finish exactly at target.
- If 25% production leaves too little time, set `p = 0.25` and divide the remaining 75% in proportion to the three needs at that share. Carry any shortfall into next week. Never grant points just to hit a target.
- Close once with `M + B × (m × R_M − p)`, `I + B × (i × R_I − p)` and `S + B × (p × c_S − s × R_S)`. Clamp each to 0–100. This calculation uses fractions of capacity throughout.

**Normal example.** A level 1 editor with Encouragement 50, Ideation 46 and Scheduling 50 starts at 28 Motivation, 31 Inspiration and 75 Stress. With mangaka genre level 0, allocate about 49.769% to production, 16.615% to Motivation, 8.667% to Inspiration and 24.949% to stress relief. Using unrounded shares gives exactly 30, 30 and 70. With a locked rate of 6 and all other modifiers neutral, the title earns 20.9415 points. On a 150-point weekly chapter, a neutral final roll gives **42%**.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **AI recovery and maintenance.** Test the level 1–30 targets, Balanced split, recovery scaling and 25% production minimum over long arcs. Watch for prolonged low output and a permanent advantage at level 30.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **AI final quality.** Test ±5% against ±2%, ±10% and ±15% on the same chapters and seeds. Compare tier pass rates and fan losses near the cutoffs.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Performance</strong></span> **Rival production trial.** Check specialist assignment, weekly processing, allocation and release spikes against the [performance baseline](Performance.md#rival-production-comparison). Keep the active list and participant references. No per-tick scan or per-week lookup across the whole candidate pool.

### Rival arc length

**14E · B, testing.** Use the assigned editor’s [editor genre expertise](Editors.md#skills) for the series genre, keeping fractional values. For arcs with a length penalty, use the [schedule-adjusted range and no-penalty band](Story%20Arcs.md#length-and-selection).

**Chance of landing inside the band = 20% + 70% × (editor genre expertise ÷ 100).** Skill 0 gives 20%, skill 50 gives 55% and skill 100 gives 90%.

Roll once. On success, choose uniformly among whole chapter counts inside the band. On failure, choose uniformly among all valid counts outside it. If every valid count is inside, select directly from that range. Keep the chosen length through editor changes and reloads. One-shots and Conclusion arcs retain their fixed lengths.

**Weekly Tournament example.** At skill 50, the rival has a 55% chance of choosing 55–63 chapters and a 45% chance of choosing 48–54 or 64–69. A length of 69 reduces fit by 6%.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Balance flag.** Compare actual success rates, average fit penalties and resulting chapter quality by editor skill, arc type and release schedule. Watch for long arcs penalizing weaker editors too heavily or strong editors consistently avoiding meaningful penalties. Tune the [20% floor and 90% ceiling](Settings.md) together.

## Related documents

[Editors](Editors.md), [Contracts](Contracts.md), [Chapter Quality](Chapter%20Quality.md), [Prestige and Progression](Prestige%20and%20Progression.md), [Finances and Economy](Finances%20and%20Economy.md)
