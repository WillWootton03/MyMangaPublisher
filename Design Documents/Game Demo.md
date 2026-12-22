# Game Demo

The player borrows $50,000 from their uncle to start a publishing company in rural Japan. To finish the demo, they must publish two one-shots, turn the business profitable, repay the loan, run a serialized manga alongside another title and move out of the uncle’s office.

**The demo is the 22-mission tutorial.** It starts in January 1980 and ends on completion, failure or the close of December 1989. There is no free play afterward. The first prototype milestone is a smaller, developer-only publishing test.

[Starting setup](#starting-setup) · [Included features](#included-features) · [Blocked features](#blocked-features) · [All 22 missions](#tutorial-missions) · [Serialization](#serialization-and-mission-21) · [End conditions](#end-conditions) · [Prototype checks](#prototype-checks)

## Starting setup

Apply the [demo locks](Game%20Modes%20and%20Tutorial.md#tutorial-and-demo) before generating the world. Keep them when loading a save. The player chooses the company name, logo and first hire.

| Setting | Demo start |
| --- | --- |
| Platform and setting | Offline, single-player PC. The founder is 25, manages the company off-map and uses no workstation. Use the 1980s office, interface and equipment. |
| Mode and difficulty | Tutorial always on. [Normal](Settings.md#difficulty-presets) with standard player multipliers. |
| World | Dynamic roster. Set 10–200 rivals in Japan. The player has Shonen. Assign at least one rival each to Kodomo, Shojo, Seinen, Josei and Gekiga. Divide the rest by their normalized staffing weights. The [economy](Events.md) is a separate setting. Apply only one economy at a time. |
| Time | [Four weeks per month](Calendar%20and%20Simulation.md#the-simulation-clock), 48 per year, 480 maximum. Pause, 1×, 2× and 3×. Pause for required player decisions. |
| Specialties | Shonen main, Kodomo secondary. Both are known. Apply the [player bonuses](Fans.md#publisher-fans). |
| Topics | Fantasy, Mecha and Monster / Kaiju. Mark these known before audience setup. Reserve Superhero for Mission 11. |
| Audience | [Zero player fans](Fans.md#starting-fans-and-classification). The standard 1980 market has 10 million readers. |
| Company | Prestige 1, one manual editing team, no staff, no signed mangaka. Generate [three starting editors](Editors.md#campaign-start) once. Protect all three while [rivals recruit](Publishers.md#editor-slot-reservations) at generation. Hire only the chosen candidate for the player and release the other two. |
| Office | [Uncle’s Tier 1 building](Offices.md#starting-layout), one 12 × 12 floor for Phase 3. A furnished 6 × 6 office in the upper-right corner connects to the street entrance. Its room, door and workstation are free and have zero resale and collateral value. No meeting room. No initial lease fee. Rent is $480 per week. |
| Financing | $50,000 cash and an equal starting debt. The uncle’s loan uses one of two loan slots. Repay at 0% over 120 monthly installments of about $416.67. Retain precision until final settlement. |
| Publishing | Start with magazine one-shots. [Self-publishing](Sales.md#publication-format) requires separate Business research at prestige 2. The first publication opens the Business research project for per-chapter contracts. |

## Included features

The demo uses the rules in the linked design documents. The table distinguishes features needed for the tutorial from systems that continue to run in the background. A system can be active without a dedicated mission.

| System | What the player can do or observe |
| --- | --- |
| [Offices](Offices.md) | Build and furnish rooms, improve capacity, add workstations, sell equipment and move buildings. Check facility shortages once at weekly close. |
| [Employees](Employees.md) and [Editors](Editors.md) | Hire, assign and develop staff. Manage mood, stress, pay, vacancies and editor workloads. A missing editor pauses the affected production and prompts manual reassignment or hiring. |
| [Mangaka](Mangaka.md) and [Relationships](Relationships.md) | Review pitches, work with returning mangaka, build relations and manage breaks, delays, skills and genre XP. Apply normal aging and retirement rules. |
| [Contracts](Contracts.md) | Negotiate pitches, revisit qualifying one-shots, sign and renew series, and handle cancellation or discontinuation. The guided offer is specific to Missions 9 and 11. |
| [Manga](Manga.md), [Story Arcs](Story%20Arcs.md) and [Chapter Quality](Chapter%20Quality.md) | Choose arcs for series, manage weekly, biweekly or monthly schedules and review chapter scores, popularity, fan totals and title history. One-shots have a fixed four-week production cycle. |
| [Sales](Sales.md) and [Fans](Fans.md) | Settle every published chapter once, including later chapters. Credit sales and fan changes in the release week. Apply the schedule multiplier once to buyers outside both followings. Use the same conversion rules from chapter one. Ordinary gaps generate no repeat release income. |
| [Research](Research.md) | Equip research rooms, assign researchers and spend cash and RP on unlocks. Superhero and Per chapter contracts are the two required projects. Other eligible research follows its usual prerequisites and the demo restrictions below. |
| [Publishers](Publishers.md) | Compete with rivals for sales, fans, staff and mangaka. Browse Japan’s Top 50 manga and inspect profiles. Later player approaches require availability, a prior signing and a positive relation. Use weekly bidding for those approaches. |
| [Events](Events.md) and [Trends](Trends.md) | Resolve eligible events, stress breaks, economic effects and yearly trends. Active trends affect sales and fans even before the player researches the market report. |
| [Finances](Finances%20and%20Economy.md) | Monitor weekly cash, monthly results, bank loans and early repayment. The one-time family bailout is a separate repayable loan. Neither tutorial gift consumes it. |
| [Awards](Awards.md) and [Prestige](Prestige%20and%20Progression.md) | Read monthly standings, compete in December awards and change prestige tiers only at year end. Include the final December releases before scoring. |
| [Reports and saves](Calendar%20and%20Simulation.md) | Review reports, monitor objectives and save progress from the first playable build. Track [achievements](Game%20Modes%20and%20Tutorial.md#achievements) in the background. Only the 22 required missions determine tutorial completion. |

## Blocked features

| Restriction | What stays unavailable |
| --- | --- |
| Mode and world | Turning off or skipping the tutorial, continuing into 1990, the full Campaign, Sandbox, play outside Japan, Historical rosters and changing the rival count after world generation. |
| Difficulty | Easy, Hard, Custom and any imported override that bypasses a demo lock. |
| Genres and topics | Changing the two specialties or starting topics. Of the 24 topics, three start known and only Superhero can be researched. Gray out the other 20. Do not offer ordinary pitches with an unknown genre or any unknown topic. The scripted Superhero pitch is the only exception. |
| [Marketing](Marketing.md) | No launch or running campaigns, promotions, campaign charges or bonuses. |
| [Editing teams](Teams.md#tutorial-and-demo) | No additional editing teams, senior promotions, delegation or automatic vacancy hiring. No meeting-room requirement or penalty. Research room teams still operate. |
| Time and progression | No later-decade equipment or 1990 events. Normal prerequisites still gate contract types, roles and projects. The demo never grants a free serialization contract. |
| Development tools and future ideas | Keep the [debug console](Performance.md#debug-console) in the Unity Editor and development builds. Exclude [deferred proposals](Ideas%20for%20Development.md), including furniture storage after moving. |

**Scope boundary.** The demo locks the specialty pair and restricts topic research. The design does not limit all research to two nodes or lock the economy to the roster setting. Use [starting knowledge](Research.md#starting-knowledge) and ordinary research gates wherever the demo has no override.

## Tutorial missions

Follow the [mission definitions](Game%20Modes%20and%20Tutorial.md#stage-progression). Finish every required mission in a stage before unlocking the next. Optional upgrades never block progress.

### Stage 1 — Learn the basics

Complete Missions 1–15 in order. For every [room objective](Offices.md#rooms), check access from the entrance, room type, minimum 3 × 3 size and required placements. Credit existing work. List optional improvements separately. Assigning an editor is never a room requirement.

| # | Mission | Completion check |
| ---: | --- | --- |
| 1 | Found the company | Choose a name and logo. |
| 2 | Prepare the office | Credit the furnished starting office automatically. If altered, show only what is missing. |
| 3 | Hire the first editor | Choose one regular editor from the three saved candidates. |
| 4 | Build a staff room | Place a couch plus one Enrichment item, such as a TV. A vending machine does not qualify. |
| 5 | Build a kitchen | Place a fridge and microwave. This starts Build Food Facilities. |
| 6 | Build a dining hall | Place a dining table and attach dining chairs. This finishes Build Food Facilities. |
| 7 | Build a bathroom | Place a toilet, shower and sink. |
| 8 | Accept the first pitch | Use a known genre and known topics. |
| 9 | Sign the first one-shot | Complete the guided negotiation. Begin four production weeks. |
| 10 | Publish the first one-shot | Record the release and credit the uncle’s $11,000 gift once. Open per-chapter research. |
| 11 | Accept the Superhero pitch | At the start of the following week, pause, present a different mangaka’s pitch in a known genre and sign the second guided one-shot. |
| 12 | Build a research room | Place a desk, chair and computer. Keep the clock and research deadline paused. |
| 13 | Hire the researcher | Immediately open hiring with one guaranteed Research 50 candidate. Skip the hiring wait. Hire and place the researcher in the room. |
| 14 | Research Superhero | Start immediately, then resume time. Complete 100 RP within two weeks. Only this project receives double output. Begin the second one-shot’s four production weeks on completion. |
| 15 | Read the monthly report | Open the latest report while this mission is active. Reopen an earlier view. If no report exists, wait for the next close. |

**[Guided signings](Game%20Modes%20and%20Tutorial.md#guided-one-shot-negotiations).** Use normal scoring for the first two attempts and stop on success. After two failed offers, lock the third offer at 100 acceptance points after penalties. If an earlier offer would trigger a −100 walk-away, guide that attempt before resolving it. Explain the terms, disable Decline and wait for Accept. Never add a fourth offer.

**[Superhero lesson](Game%20Modes%20and%20Tutorial.md#scripted-superhero-pitch).** Reserve the next pitch so no ordinary pitch intervenes. Show the two-week deadline on acceptance. No time elapses through the signing, room construction, hiring or project setup. The first gift is unrestricted. At current prices, $10,000 for the topic plus $880 for the desk, chair and computer leaves $120 of the gift before construction and hiring.

| Required research | Available after | Cash | Required RP | Example at Research 50, no other modifiers |
| --- | --- | ---: | ---: | --- |
| Superhero | Scripted pitch and setup | $10,000 | 100 | 50 RP/week × 2 = 100 RP/week. Finishes in one week. |
| Per chapter contracts | First one-shot published | $10,000 | 200 | 50 RP/week. Finishes in four weeks. |

Duration follows [actual researcher output](Research.md#immediate-completion). Check completion on every RP credit, even within a work step. A credit at the exact deadline counts first. One research room works on one project at a time.

### Stage 2 — Get on your feet

Complete all three in any order.

| # | Mission | Completion check |
| ---: | --- | --- |
| 16 | Make a monthly operating profit | A closed month shows more than $0 after employee wages, mangaka installments and rent. With marketing off, campaign costs are zero. Gifts, loans, repayments, research and construction do not count toward this result. |
| 17 | Publish the Superhero one-shot | Match the title signed in Mission 11. Credit an earlier release when Stage 2 opens. |
| 18 | Repay the starting loan | Reduce the uncle’s original balance to zero. Count an early payoff and award the separate $10,000 payoff gift once, after the final payment clears. |

**Timing matters.** The 120th scheduled payment falls in December 1989. Show the [fee-free early repayment options](Finances%20and%20Economy.md) so the player can open Stage 3 with time left. The payoff gift cannot fund the final payment.

### Stage 3 — Grow the company

Complete all four in any order. Mission 21 has five required steps.

| # | Mission | Completion check |
| ---: | --- | --- |
| 19 | Reach 10,000 publisher fans | Use the publisher’s following. 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Test the 10,000 target from a zero-fan start with the new conversion rates. |
| 20 | Reach prestige 2 | Use the confirmed annual tier. A promotion straight from tier 1 to tier 3 passes the threshold. Monthly standings are provisional. |
| 21 | Start a serialized manga | Complete all five [serialization steps](#serialization-and-mission-21) below. |
| 22 | Move out of the uncle’s office | Confirm and complete a move to another building. Sell the old contents at 60% of purchase price and apply the destination lease fee once. A canceled quote earns no credit. |

## Serialization and Mission 21

**The first one-shot is an optional route.** The player can complete Mission 21 with a different eligible title if the first one-shot misses qualification or the negotiation fails.

1. **Qualify.** Quality 60+ qualifies on publication. Otherwise compare all individual releases at month close by copies sold. [Round the top 25% up and include all cutoff ties](Sales.md#monthly-one-shot-sales-cutoff). Create one catalog entry even if both checks pass.
2. **Reserve.** Only the qualifying Mission 10 title gets the [tutorial hold](Contracts.md#tutorial-serialization-hold). Reserve its mangaka against other recruitment and pitches. Keep the one-shot closed with no new payroll. Mission 11 still comes first.
3. **Invite.** Show one direct invitation in the first playable week after both qualification and Mission 14. A sales-only qualifier waits for month close. There is no need to wait for Mission 17 or Stage 3.
4. **Negotiate.** Keep the invitation open during the tutorial while per-chapter research is unfinished. Show remaining RP. Enable **Negotiate now** immediately on unlock. Use up to three normal offers. Declining or finishing unsigned starts a four-week recruitment break. Later attempts use weekly bidding.
5. **Other one-shots.** Follow the [ordinary two-week research window](Contracts.md#serialization-research-window) when the contract type is locked. Missing that window releases the mangaka immediately without a break. Retain the catalog entry.

**Mission 21 checklist.** Save each completed step, including work done before Stage 3. Follow the [full mission rules](Game%20Modes%20and%20Tutorial.md#mission-21--start-a-serialized-manga).

- [ ] Complete Per chapter contracts in Business.
- [ ] Use a new pitch or eligible catalog title to sign a per-chapter contract. Agree on fee, schedule and chapter count.
- [ ] Publish the first chapter under that contract.
- [ ] Prepare a second complete workstation and hire another editor.
- [ ] Have that series and another manga in active production simultaneously. Different release dates are fine. Two unrelated titles do not count.

**Example timeline.** A qualifying first one-shot publishes in January week 1. The Superhero lesson begins in week 2 and finishes its research that week at baseline output. The original title’s invitation appears in week 3. With no delay, the Superhero one-shot runs from January week 3 through February week 2. A researcher who starts the contract project in January week 3 can finish it over those same four weeks.

## End conditions

| Outcome | When it happens |
| --- | --- |
| Complete | All 22 required missions are credited. Grant Tutorial complete once and end the demo. |
| Tutorial failed | The player cannot afford a required paused setup step in Missions 12–14. End without another gift or completion achievement. This failure alone is separate from bankruptcy. |
| Bankruptcy | Apply the [normal warning and recovery rules](Finances%20and%20Economy.md#bankruptcy). Four consecutive negative weeks without recovery end the run. |
| Timed out | Settle December 1989 week 4, then the month, then the year. Credit qualifying results before checking completion. If missions remain, end without the completion achievement. Do not open a playable 1990 week. |

On interruption, follow [Contracts](Contracts.md#tutorial-serialization-hold) for outstanding reservations. Save completed steps, both one-shot IDs, paused decisions, deadlines, awards and gift transactions together with their progress. Reopening a report or loading a save cannot replay a payment, release or invitation.

## Prototype checks

Build and test systems individually, then test their handoffs. The [four-editor publishing test](00%20Overview.md#production) is a development fixture. A player starts with zero employees.

| Test | Expected result |
| --- | --- |
| New game and reload | Six publishers with distinct main genres, zero player fans by default, one furnished office, three consistent candidates, $50,000 cash and matching debt. No meeting-room shortage. |
| First publication | Delay a release by one week. Sales, fans, gift and the next-week pitch follow actual publication. Reopen the save before and after the gift. |
| Guided research | Pause through setup. Try the baseline, a final credit exactly at the deadline and insufficient setup funds. Check progress, charges and failure separately. |
| Serialization fallback | Test a quality qualifier, a sales-only tie at the cutoff and a nonqualifier. The first two receive one prompt each. Complete Mission 21 via a fresh pitch in the third case. |
| Stage gates | Reopen a report for Mission 15. Pay the loan early. Verify early credit for Missions 17, 18 and 21. Cancel a relocation, then confirm it. |
| Final week | Test completion on the last week and a separate timeout. Include December publications in awards and apply tier movement before ending. |
| Performance | Use the [timing targets and failure rules](Performance.md#timing-targets) at 1×, 2× and 3×. Measure ordinary weeks, month closes, year closes and the final decade boundary separately. |

**Placement test.** Mission 6 uses separate [dining tables and chairs](Offices.md#dining-tables-and-chairs). Test a $200 table and $60 per chair. Use the $300 TV for the Enrichment test. See [Settings](Settings.md) for other provisional values.
