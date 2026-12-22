# Game Modes and Tutorial

The prototype covers the Japan-only [Campaign](00%20Overview.md#the-campaign). The five-year story, tutorial and optional achievements have separate completion conditions. [Sandbox](Ideas%20for%20Development.md#deferred-game-modes-and-markets) is deferred.

## New-game setup

Use [Settings](Settings.md#world-size-and-publisher-capacity) for the saved world configuration and [difficulty presets and overrides](Settings.md#difficulty-presets). Game Modes validates tutorial and demo choices against those settings. The company name, logo and specialties come from the player. Confirm the [starting knowledge](Research.md#starting-knowledge) before creating the fan base. [Editors](Editors.md#campaign-start) supplies the three candidates once. Protect the three choices while rivals recruit immediately from the remaining shared pool. Save the choices and hires so loading cannot reroll them.

- **World setting.** Dynamic generates manga, mangaka and publishers. Historical introduces fictional counterparts of real titles, mangaka and publishers at their historical times.
- **Economy.** Choose Historical for scheduled economic events or Dynamic for random market booms and recessions. Either economy works with either world setting in Campaign. The two systems never run together ([Events](Events.md#world-events)).
- **AI publishers.** 10 to 200 rivals, for 11 to 201 publishers including the player ([Publishers](Publishers.md)).
- **Company.** Choose a name, logo and two distinct genres for the [specialty bonuses](Fans.md#publisher-fans). Set [starting topics](Research.md#starting-knowledge) before [audience setup](Fans.md#starting-fans-and-classification). The default player starts with zero fans. Choose opening fans, market size and demographic weights in [Settings](Settings.md#fans-and-reader-markets).
- **Start.** Begin at prestige 1 in the uncle’s [Tier 1 building](Offices.md#starting-layout) with one manually managed [team](Teams.md#tutorial-and-demo), no employees and no signed mangaka. Choose one of [three editors](Editors.md#campaign-start) for the first hire.
- **Prestige bands.** Use the default split for the ranking test. An alternative setup control is under consideration ([Prestige](Prestige%20and%20Progression.md)).
- **Difficulty.** Select [Easy, Normal, Hard or Custom](Settings.md#difficulty-presets). World generation is independent of difficulty.

## Difficulty

On Normal, [starting office rent](Offices.md#starting-layout) is $480 per week or $23,040 per 48-week year. Rent alone leaves $26,960 of the $50,000 starting loan before wages, furnishing, research and loan payments.

| Setting | Easy | Normal | Hard |
| --- | --- | --- | --- |
| Starting loan from your uncle | $62,500 | $50,000 | $37,500 |
| Starting loan payoff gift | ×1.25 ($12,500) | ×1 ($10,000) | ×0.75 ($7,500) |
| Starting annual bank base rate (1980s) | 2.5% | 5% | 7.5% |
| Increase per decade for new bank loans | +2.5 points | +2.5 points | +2.5 points |
| Starting [loan slots](Finances%20and%20Economy.md#loan-slots), including the family loan | 3 | 2 | 1 |
| Loan slots after all three research upgrades | 6 | 5 | 4 |
| Starting [base per bank loan](Finances%20and%20Economy.md#bank-borrowing-limit) | $31,250 | $25,000 | $18,750 |
| Contract and rental costs | ×0.75 | ×1 | ×1.25 |
| Copies sold and new fans | ×1.25 | ×1 | ×0.75 |
| Bailout loan annual interest | 3.75% a year | 5% a year | 6.25% a year |
| Bailout loan term | 7 years | 5 years | 3 years |
| Starting loan terms | 0% for 10 years | 0% for 10 years | 0% for 10 years |

See [difficulty presets](Settings.md#difficulty-presets) for research output, work stress, skill XP and Custom slider ranges.

## The uncle's loan

Your uncle lends the entire opening balance once. Repay the full amount in 120 monthly installments over 10 years at 0% interest on every difficulty, including Custom. Only the starting loan gets these terms. The [family bailout](Finances%20and%20Economy.md#family-bailout) creates a separate, interest-bearing loan.

Repaying the starting loan triggers the one-time [payoff gift](Finances%20and%20Economy.md#starting-loan-payoff-gift), even before Mission 18 unlocks. Custom allows ×0.50 to ×2.00 on the $10,000 base. This gift is separate from the first one-shot gift.

## Tutorial and demo

**Campaign.** Players can toggle the tutorial before starting a new Campaign. It defaults to on until first completion, then defaults to off.

The tutorial ends when all missions are complete, the player fails the mandatory research setup or the 1990s begin, whichever comes first. Complete all 22 for an achievement.

**[Game Demo](Game%20Demo.md).** The tutorial is mandatory and is the only playable mode. Use Normal difficulty, a Dynamic world and 10–200 AI publishers covering all five non-Shonen genres. Lock the main genre to Shonen and the secondary to Kodomo. Start with Fantasy, Mecha and Monster / Kaiju. Superhero is the only researchable topic. The demo also includes per-chapter contracts in the Business branch. Disable marketing.

### Stage progression

Keep the mission definitions separate from each Campaign’s saved progress. Save completed objectives, early credits, the two one-shot identities and the pending scripted action. Derive the current stage from the first incomplete stage. Recheck only objectives affected by the current event, including newly unlocked objectives. Read a completed starting-loan payoff even if it happened before Mission 18. Mission 15 still requires a new report-open event while active.

Complete every required mission in a stage to unlock the next. Optional room improvements never block progress.

- **Learn the basics (1–15).** Start at Mission 1 and unlock one mission at a time.
- **Get on your feet (16–18).** Complete all three in any order.
- **Grow the company (19–22).** Complete all four in any order to finish the tutorial.

| # | Required mission | Stage |
| --- | --- | --- |
| 1 | Choose a company name and logo | 1 |
| 2 | Have a functional office with a desk, a computer on it and a chair. Credit the starting office automatically. | 1 |
| 3 | Hire your first regular editor. | 1 |
| 4 | Build a staff room and place a couch and one Enrichment item | 1 |
| 5 | Build a kitchen and place a fridge and microwave | 1 |
| 6 | Build a dining hall, place a dining table and attach dining chairs | 1 |
| 7 | Build a bathroom and place a toilet, shower and sink | 1 |
| 8 | Accept the first pitch using a known genre and topic | 1 |
| 9 | Sign a one-shot contract with the mangaka ([Contracts](Contracts.md)) | 1 |
| 10 | Publish the first [one-shot](Manga.md) and receive the [uncle’s gift](#first-one-shot-gift) | 1 |
| 11 | The week after the first release, accept the Superhero pitch and sign the one-shot contract | 1 |
| 12 | Build a research room and place a desk, chair and computer | 1 |
| 13 | Hire the required researcher with 50 Research skill and place them in the research room | 1 |
| 14 | Start [Superhero research](Research.md) immediately and complete it within two weeks | 1 |
| 15 | Open the latest monthly report while this mission is active | 1 |
| 16 | Show [monthly operating profit](Finances%20and%20Economy.md#monthly-operating-profit) above $0 in a monthly report | 2 |
| 17 | Publish the Superhero one-shot signed in Mission 11 | 2 |
| 18 | Repay your uncle's starting loan in full | 2 |
| 19 | Reach 10,000 publisher fans (playtesting target) | 3 |
| 20 | Reach prestige 2 or higher at year end. A promotion from tier 1 to tier 3 counts. | 3 |
| 21 | Start a serialized manga and run two titles at once | 3 |
| 22 | Complete a [move](Offices.md#moving-buildings) out of the uncle's office into one of your own. Canceling the sale leaves this mission open. | 3 |

### Guided one-shot negotiations

Only Missions 9 and 11 guarantee a signing. Use [normal scoring](Contracts.md#acceptance-score) and at most three offers.

1. Let the player negotiate normally on the first two offers. If either succeeds, complete the signing step immediately.
2. After two failed offers, guide the third offer before submission. If an earlier submission would trigger the −100 walk-away rule, intervene before resolving it and guide that offer instead. Never add a fourth attempt.
3. Lock the sliders at terms worth 100 points after all penalties. Explain the changes, show **100% acceptance**, disable **Decline** and wait for **Accept**. The guided offer uses the current attempt and prevents a walk-away penalty.

After Mission 9, begin the [four-week one-shot production cycle](Contracts.md#one-shot-timing). For Mission 11, follow the [scripted Superhero sequence](#scripted-superhero-pitch).

### First one-shot gift

On the first one-shot’s release, complete Mission 10 and credit **$11,000** once, regardless of cash on hand. Show the uncle’s message before next week’s Superhero pitch.

> Congratulations on publishing your first one-shot! Here’s a little gift from me to you. I hope it helps with your next project.

Save the gift and Mission 10 completion together to prevent repeat payments. The gift is unrestricted, requires no repayment, uses no loan slot and leaves the family bailout available.

Superhero research and one workstation cost $10,880, leaving $120 of the gift before construction and hiring expenses. If the player cannot afford a required step during the paused setup in Missions 12–14, the tutorial fails. Do not repeat the gift or grant a tutorial completion achievement. Tutorial failure alone does not trigger [bankruptcy](Finances%20and%20Economy.md#bankruptcy).

*For later tests, see [the deadline pause and shortfall loan](Ideas%20for%20Development.md#tutorial-funding-alternatives).*

### Scripted Superhero pitch

1. **Pitch first.** The week after the first one-shot is published, pause the game and present a guaranteed Superhero one-shot in a known genre. Reserve the next pitch for this event so no ordinary pitch intervenes. Keep Superhero unresearched until this lesson. The player must accept the pitch and sign the contract. Show the two-week deadline on acceptance.
2. **Build while paused.** Immediately open Mission 12 after signing. Keep the simulation and deadline paused while the player constructs and equips the research room. All required items must be in place. Optional upgrades never delay hiring.
3. **Hire and place the researcher.** As soon as Mission 12 is complete, automatically open the hiring window with one guaranteed researcher at Research skill 50. The player must hire this candidate and place them in the equipped room. Skip the usual hiring wait.
4. **Start research immediately.** Once the researcher is in place, open the Superhero project and require the player to start it. Resume the simulation only after research begins. The full two-week deadline remains available. The [four-week one-shot production cycle](Contracts.md#one-shot-timing) begins when research finishes. The tutorial speed bonus applies only to research.
5. **Half-time tutorial project.** Double research progress for this project only. At baseline, 50 Research × 2 gives 100 RP per week. The 100-point topic takes one uninterrupted week (12 ticks) instead of two (24). Complete immediately when enough RP arrives. Other projects use normal speed.

- **Publication.** Mission 17 tracks the same one-shot. Do not generate another scripted pitch. Credit the release when Stage 2 opens if the player already published it.
- **Other demo pitches.** Use only known genres and topics. The scripted Superhero pitch is the sole exception for an unresearched topic. Pitches requiring research unavailable in the demo never appear.

**Mission 15.** Open the latest [monthly report](Calendar%20and%20Simulation.md#reports) while the mission is active. Reopen it even if already viewed or on screen. If none exists, wait for the first report.

### First tutorial serialization invitation

**10A · Option A.** In Campaign with the tutorial enabled and in the demo, apply this exception only to the Mission 10 one-shot if it meets [catalog eligibility](Contracts.md#one-shot-catalog-and-serialization). A later title never inherits the exception.

1. On qualification, reserve the original mangaka through [Contracts](Contracts.md#tutorial-serialization-hold). Keep the catalog entry. Block ordinary recruitment, rival bids and new pitches from this mangaka. Pause the invitation and its timer. The one-shot stays finished and no new payroll starts.
2. The week after publication still belongs to the [scripted Superhero pitch](#scripted-superhero-pitch). Use a different available mangaka. Finish Missions 11–13 and start Mission 14 under the existing pause rules.
3. Schedule one serialization prompt for the **first playable week after both Mission 14 and qualification**. Quality 60+ qualifies on release. A sales-only result must wait for [month close](Contracts.md#one-shot-catalog-and-serialization). This trigger is independent of the Superhero one-shot’s publication or the current tutorial stage. Preserve the reservation across the week boundary.
4. Show the first opportunity even if [Per chapter contracts](Research.md#per-chapter-contract-research) is still locked. Under Option A, keep this invitation and the mangaka reserved until research unlocks negotiation or the player declines. Enable **Negotiate now** immediately if already unlocked. Otherwise display the remaining RP and enable the button on completion. The player can continue playing and researching. Use normal direct negotiation without a guaranteed signing.

**Example.** Publish a one-shot scoring 60 or higher in week 1. In week 2, handle the Superhero pitch, build and hire while paused, then complete Superhero research at baseline speed with its tutorial bonus. Show the serialization invitation at the start of week 3. At 50 Research with no other modifiers, the separate 200 RP contract project takes 48 clock ticks, or four weeks. Its progress never delays the invitation itself.

### Mission 21 — Start a serialized manga

Credit any of these five steps completed before Stage 3 opened. All five are required. The other Stage 3 missions remain available.

- [ ] **Research a contract type.** Publishing the first one-shot makes [Per chapter contracts](Research.md#research-nodes) available under Business. Pay $10,000 to start the project and complete 200 RP of research to unlock the contract.
- [ ] **Sign a new contract.** Choose a new pitch or an eligible one-shot from the [catalog](Contracts.md#one-shot-catalog-and-serialization). Negotiate a fee per chapter, schedule and chapter count, then sign a per-chapter contract.
- [ ] **Publish the first chapter** under that contract.
- [ ] **Hire a second editor.** Prepare a second complete workstation. This step can be done earlier.
- [ ] **Run two manga at once.** Have two titles in active production at the same time, including a series under a per-chapter contract. The titles can release on different schedules.

### Room objectives

Build Food Facilities groups two required missions. Complete the kitchen (5) before the dining hall (6).

Use the [room checklist](Offices.md#rooms) for all building missions, including future library and reception objectives. Credit existing work immediately. Mission 2 checks the supplied office and asks only for missing requirements if the player dismantled it.

1. Check room type, minimum size and a walkable route from the entrance to the marked area.
2. Show one checkbox per required placement. Track the dining table and attached chairs separately. Loose chairs do not count toward the table. The room becomes functional and the mission completes as soon as all requirements are met.
3. List optional upgrades separately with their benefits. Neither upgrading nor assigning an editor is required for room completion.

## Achievements

Check achievements when their underlying values change. Use the [monthly market share](Sales.md#where-the-figures-go) once per closed month for Dominate. Advance or reset the streak once and ignore report views. An empty 12-week market gives every publisher 0% and resets the streak. Check Wealth on asset changes, Prestige on confirmed year-end tier changes, finished series on completion, signed mangaka on roster or skill changes, awards on results and tutorial completion on the last required mission. Count scores and averages of exactly 80. Keep earned achievements and the streak across reloads.

Track all seven achievements automatically. Players can earn them without selecting a goal at setup. None gates Campaign progress or ends play.

| Achievement | Target |
| --- | --- |
| Dominate | Biggest market share for 12 months in a row |
| Wealth | Reach $10M in total assets, including cash, at least once |
| Prestige | Reach prestige 5 |
| Prestigious manga | 5 finished series with overall quality 80+ |
| Prestigious mangaka | 5 signed mangaka at once with average skill 80+ |
| Award winner | Win any award ([Awards](Awards.md)) |
| Tutorial complete | Finish all 22 required tutorial missions |

## Related documents

[00 Overview](00%20Overview.md), [Editors](Editors.md), [Offices](Offices.md), [Research](Research.md), [Finances and Economy](Finances%20and%20Economy.md)
