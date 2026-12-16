# Game Modes and Tutorial

The prototype covers the Japan-only [Campaign](00%20Overview.md#the-campaign). The five-year story, tutorial and optional achievements have separate completion conditions. [Sandbox](Ideas%20for%20Development.md#deferred-game-modes-and-markets) is deferred.

## New-game setup

- **World setting.** Dynamic generates manga, mangaka and publishers. Historical introduces fictional counterparts of real titles, creators and publishers at their historical times.
- **Economy.** Choose Historical for scheduled economic events or Dynamic for random market booms and recessions. Either economy works with either world setting in Campaign. The two systems never run together ([Events](Events.md#world-events)).
- **AI publishers.** 4 to 10 rivals, for 5 to 11 publishers including the player ([Publishers](Publishers.md)).
- **Company.** Pick a name, preset logo, main genre and secondary genre. Apply the [genre bonuses](Fans.md#publisher-fans). Select [three starting topics](Research.md#starting-knowledge) before generating the [830 starting fans](Fans.md#starting-topic-distribution).
- **Start.** Begin at prestige 1 in the uncle’s office. The founder acts as senior editor. Start without signed mangaka or hired staff and choose one of [three starting editors](Editors.md#campaign-start) for the first hire.
- **Prestige bands.** Use the default split for the ranking test. An alternative setup control is under consideration ([Prestige](Prestige%20and%20Progression.md)).
- **Difficulty.** Select Easy, Normal or Hard for the starting loan and modifiers below.

## Difficulty

At $800 per week, a full year costs $38,400. On Normal, that leaves $11,600 of starting cash before furnishing, research and loan payments.

| Setting | Easy | Normal | Hard |
| --- | --- | --- | --- |
| Starting cash | $62,500 | $50,000 | $37,500 |
| Bank interest multiplier | ×0.75 | ×1 | ×1.25 |
| Starting [loan slots](Finances%20and%20Economy.md#loan-slots), including the family loan | 3 | 2 | 1 |
| Loan slots after all three research upgrades | 6 | 5 | 4 |
| Initial bank limit | $31,250 | $25,000 | $18,750 |
| Contract and rental costs | ×0.75 | ×1 | ×1.25 |
| Sales and new fans | ×1.25 | ×1 | ×0.75 |
| Uncle's loan interest (Campaign) | 3.75% a year | 5% a year | 6.25% a year |
| Uncle's loan length (Campaign) | 7 years | 5 years | 3 years |
| Uncle's loan monthly payment (Campaign) | $847 | $944 | $1,145 |

## The uncle's loan

The starting cash is a loan from your uncle. Interest compounds monthly. The table shows monthly payments rounded to the nearest dollar. The [family bailout](Finances%20and%20Economy.md#family-bailout) creates a separate loan.

## Tutorial and demo

Your uncle’s 22 missions double as the demo. The tutorial defaults to on until you complete it, then defaults to off. You can change that setting before a new Campaign. The missions end on completion or at the 1990 decade change, whichever comes first. Complete all 22 for an achievement.

**Demo limits.** Use Normal difficulty, a Dynamic world and four AI publishers. Lock the main genre to Shonen and the secondary to Kodomo. Start with Fantasy, Mecha and Monster / Kaiju. Superhero is the only researchable topic. The demo also includes Per chapter contracts in the Business branch. Disable marketing.

### Stage progression

Complete every required mission in a stage to unlock the next. Optional room improvements never block progress.

- **Learn the basics (1–15).** Start at Mission 1 and unlock one mission at a time.
- **Get on your feet (16–18).** Complete all three in any order.
- **Grow the company (19–22).** Complete all four in any order to finish the tutorial.

| # | Required mission | Stage |
| --- | --- | --- |
| 1 | Choose a company name and logo | 1 |
| 2 | Build an office and place a desk, chair and computer | 1 |
| 3 | Hire your first editor. Explain the [meeting room requirement](Offices.md#rooms). | 1 |
| 4 | Build a staff room and place a couch and one Enrichment item | 1 |
| 5 | Build a kitchen and place a fridge and microwave | 1 |
| 6 | Build a dining hall and place a dining table with its included chairs | 1 |
| 7 | Build a bathroom and place a toilet, shower and sink | 1 |
| 8 | Accept the first pitch using a known genre and topic | 1 |
| 9 | Sign a one-shot contract with the mangaka ([Contracts](Contracts.md)) | 1 |
| 10 | Publish the first one-shot ([Manga](Manga.md)) | 1 |
| 11 | The week after the first release, accept the Superhero pitch and sign the one-shot contract | 1 |
| 12 | Build a research room and place a desk, chair and computer | 1 |
| 13 | Hire the required researcher with 50 Research skill and place them in the research room | 1 |
| 14 | Start [Superhero research](Research.md) immediately and complete it within two weeks | 1 |
| 15 | Open the latest monthly report while this mission is active | 1 |
| 16 | Make the company profitable in a monthly report | 2 |
| 17 | Publish the Superhero one-shot signed in Mission 11 | 2 |
| 18 | Pay back your uncle's loan | 2 |
| 19 | Reach 10,000 publisher fans (playtesting target) | 3 |
| 20 | Reach prestige 2 | 3 |
| 21 | Start a serialized manga and run two titles at once | 3 |
| 22 | Move out of the uncle's office into one of your own | 3 |

### Scripted Superhero pitch

1. **Pitch first.** The week after the first one-shot is published, pause the game and present a guaranteed Superhero one-shot in a known genre. Reserve the next pitch for this event so no ordinary pitch intervenes. Keep Superhero unresearched until this lesson. The player must accept the pitch and sign the contract. Show the two-week deadline on acceptance.
2. **Build while paused.** Immediately open Mission 12 after signing. Keep the simulation and deadline paused while the player constructs and equips the research room. All required items must be in place. Optional upgrades never delay hiring.
3. **Hire and place the researcher.** As soon as Mission 12 is complete, automatically open the hiring window with one guaranteed researcher at Research skill 50. The player must hire this candidate and place them in the equipped room. Skip the usual hiring wait.
4. **Start research immediately.** Once the researcher is in place, open the Superhero project and require the player to start it. Resume the simulation only after research begins. The full two-week deadline remains available. Production begins when research finishes.
5. **Half-time tutorial project.** Double research progress for this project only. At baseline, 50 Research × 0.1 × 2 gives 10 points per work step. The 100-point topic takes 10 steps (one week) instead of 20 (two weeks). Other projects use normal speed.

- **Publication.** Mission 17 tracks the same one-shot. Do not generate another scripted pitch. Credit the release when Stage 2 opens if the player already published it.
- **Other demo pitches.** Use only known genres and topics. The scripted Superhero pitch is the sole exception for an unresearched topic. Pitches requiring research unavailable in the demo never appear.

**Mission 15.** Open the latest [monthly report](Calendar%20and%20Reporting.md#reports) while the mission is active. Reopen it even if already viewed or on screen. If none exists, wait for the first report.

### Mission 21 — Start a serialized manga

Credit any of these five steps completed before Stage 3 opened. All five are required. The other Stage 3 missions remain available.

- [ ] **Research a contract type.** Publishing the first one-shot makes [Per chapter contracts](Research.md#research-nodes) available under Business. Complete the 200-point research project to unlock the contract.
- [ ] **Sign a new contract.** Choose a new pitch or an eligible one-shot from the [catalog](Contracts.md#one-shot-catalog-and-serialization). Negotiate a fee per chapter, schedule and chapter count, then sign a per-chapter contract.
- [ ] **Publish the first chapter** under that contract.
- [ ] **Hire a second editor.** Prepare a second complete workstation. This step can be done earlier.
- [ ] **Run two manga at once.** Have two titles in active production at the same time, including a series under a per-chapter contract. The titles can release on different schedules.

### Room objectives

Build Food Facilities groups two required missions. Complete the kitchen (5) before the dining hall (6).

Use the [room table](Offices.md#rooms) for all building missions, including future library, reception and meeting room objectives. Credit work already done when the mission opens.

1. Check enclosure, door, room type and minimum size.
2. Show one checkbox per required placement. A bundled dining set counts once. The room becomes functional and the mission completes as soon as all requirements are met.
3. List optional upgrades separately with their benefits. Neither upgrading nor assigning an editor is required for room completion.

## Achievements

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

## Open questions

**56A.** If the player reaches −100 acceptance or exhausts all three offers in Mission 9 or 11, how can they still sign the required one-shot?

**56B.** What happens if the player cannot afford the research room, researcher or $10,000 Superhero project while the game is paused in Missions 12–14?
