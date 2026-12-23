# Prototype

## Roadmap

1. Seeded rosters and relationships
2. First publishing test with [mangaka moods and stress](#mangaka-moods-and-stress) and [weekly AI production](#rival-difficulty-test), including [AI recovery, maintenance and final quality](Changelogs/Change%20Log%202%20AI.md).
3. First playable year with hiring, contracts and finances
   - Playable in the office scene. Use the [first-year test](#phase-3-opening-test) below for recruitment, production, sales and the financial close.
4. Company growth and competition
5. Complete the 22-mission demo through December 1989
6. Full Campaign through December 2029

See the [system overview](00%20Overview.md) for dependencies.

## Phase 3 opening test

**Phase 3A–3C.** Check [four paid recovery weeks](Employees.md#stress), [monthly mangaka requests](Events.md#monthly-break-requests) and the [recap](Calendar%20and%20Simulation.md#reports). An editor at 100 stress stays assigned and recovers through 80, 60, 40 and 20. No substitutes or repeat requests. Four missed weekly releases leave the next chapter with 60% of its ordinary sales and no separate quality penalty. Verify pending decisions on reload, then compare the recap with Finance and Reports. The live 48-week playthrough is the next verification step.

**Skills and rooms in Unity.** See [Skills](Changelogs/Skills.md) for the seven Editing skills, exact contract requests, credited Research XP, manual walls and [room mood based on the occupied office tier](Offices.md#shared-room-mood). In **Build → Rooms**, mark an Office, Research room, Kitchen or Bathroom for free. Use **Tools → Wall** for a line or rectangle at $20 per new edge. Extend a matching room by a tile or Shift-click to fill. Try Delete, Ctrl-click or Y then click to clear the zone. Inspect the room’s needs and productivity in the upper left. See [Build controls](Offices.md#building).

Open **OfficeGrid** and enter Play mode. Choose **New Game → Tutorial**, name the company and set 10–200 rival publishers. Tutorial uses Normal difficulty, a dynamic roster, Shonen as the main genre and Kodomo as the secondary. **Continue** opens the most recently saved valid studio. **Load Game** lets you pick a manual save or a monthly autosave. Campaign and Sandbox remain unavailable.

Choose **Start Tutorial** and hire one of the three starting editors. The office opens paused in January 1980, week 1. The [12 × 12 test floor](Offices.md#starting-layout) has a free 6 × 6 office in the upper-right corner and a fixed street entrance. Press **Space** or click Play to start time.

| Office control | Opens |
| --- | --- |
| Roster (F2) | My staff, including the opening editor. Employees shows the entire market. |
| Hiring (F5) | Vacancy postings and applicants with weekly pay |
| Publish (F4) | Publishing inbox, or the current arc decision |
| Build (B) | Show the grid and drag a room in **Rooms**. Closing Build clears undo and redo. |
| Walls (H) | Wall visibility at the lower right |

| Rivals | Editors | Marketers | Researchers | Mangaka |
| ---: | ---: | ---: | ---: | ---: |
| 10 | 50 | 25 | 100 | 150 |
| 11 | 55 | 28 | 100 | 165 |
| 100 | 500 | 250 | 100 | 1,500 |
| 200 | 1,000 | 500 | 100 | 3,000 |

🔴 **High · Balancing** The [starting pools](Settings.md#world-size-and-publisher-capacity) include hired employees. Round half a marketer up. Tutorial guarantees one rival per non-Shonen focus and divides the remaining posts across those five according to the audience. Campaign uses all six. Three editors stay protected for the player while rivals hire and fill their opening title targets.

1. Pick a starting editor. Green highlights every tied highest editing skill. Yellow marks the remaining editing skills. Hiring, profiles, raise offers and payroll all use [weekly pay](Employees.md#salary-and-raises). Open **F4 → Inbox** and advance four weeks. A working editor with every slot free has a guaranteed monthly roll. A full editor has none. Eligible artists and topics still have to exist.
2. Accept a pitch, choose terms and submit up to three offers. Use **Titles** for production pace, editor changes, covers and arc choices. **Company** returns to management. **Contracts** shows the next installment and cancellation cost.
3. Use **Hiring** to post an opening and advance one or two weeks. Check **Staff** for assignments, pay requests and vacancies. Editors need a desk with an attached chair and computer in a reachable Office. Researchers need a separate Research room with the same equipment. Keep a clear path from the street entrance to each zone. Add a workstation before relying on another employee. Use **Research** for publishing unlocks.
4. Compare **Sales** with **Finance** and **Reports** at each four-week close. Check the first year after week 48. Use **Esc → Save** to name a save during arrival, work or departure. After changing the office, quit and reopen the game. Load the manual save and verify the office, desk assignments, offers, contracts and ledgers. The game opens paused at the saved point. Check that the monthly autosave resumes at the next week with the previous month's report already posted.
5. For the regression pass, run the Unity EditMode fixtures `FirstYearTests`, `FirstYearOfficeTests` and `StudioSaveTests`. They cover the slider, fixed researcher pool, reservations, interrupted releases, payroll, rivals, loan decisions and restore.

## Phase 1 reference run

**Project test seed — `19800101`** (January 1, 1980). Use this seed and the default **Publishing test** settings when comparing changes. Keep the same generator version, settings and name pools for a repeatable roster. Record a different test seed alongside the result whenever reproducing a bug.

| Check | Expected result |
| --- | --- |
| Scene | `Assets/Offices/Scenes/OfficeGrid.unity` |
| Starting company | First Issue, prestige tier 1, office tier 1, [0 starting fans](Fans.md#starting-fans-and-classification) in the new design. The current 830-fan Unity fixture predates this change. |
| Difficulty | Normal, $50,000 borrowed from the uncle and $50,000 outstanding |
| Employees | 4 hired editors, starting with Oshima Natsumi, age 18, tier 1, level 1 |
| Mangaka | 12, starting with Endo Hatsu |
| Active relationships | 12 with sample history enabled, 4 with it disabled |
| First editor’s relationships | First Issue at 50 and Endo Hatsu at 2.11 with sample history enabled |

## Replaying a roster

1. After the opening hire, click **Roster** at the top left or press **F2**. The directory pauses the game clock while open. Close with **Esc**, **F2** or the close button.
2. Close the directory. Open **Esc → Settings → Debug** and check **Enable debug tools**. Debug starts off. In the Editor and development builds, **F3** also toggles it. The Debug tab holds the current seed, **Test seed** for the reference run, **Randomize** for a draft seed and **Replay** for a signed 32-bit seed. Typing or randomizing leaves the current roster intact until a run starts. Tutorial setup and the directory always omit the seed. Debug also enables tick timings, period summaries, search warnings, manual tick stepping and publishing test controls.
3. Choose **My staff**, **Employees**, **Mangaka** or **Publishers**. Search by name or role and select a row to open **Profile**. Choose **Relationships** to see the scores. Selecting a linked name opens that person’s or publisher’s profile.
4. To customize the initial roster, select **Main Camera** before Play mode and expand **Office Grid Preview → Prototype → Roster Settings**. Keep the chosen settings with the seed. Replaying replaces the current roster, including relationships, active titles, saved covers and chapter history. The debug **Tutorial** button reopens setup. Restarting a tutorial keeps the office layout and resets the clock to week 1, paused. **Publishing test** and **World preview** keep the current date and speed.

## Directory filters

Select Employees, Mangaka or Publishers, then search by name or role. Employees also have a department dropdown. Choose a **Range** field and enter inclusive minimum and maximum values. Leave either end blank for an open range. The independent **Sort by** field controls the values shown alongside names. Choose highest or lowest first. Ties follow roster order. **Reset filters** clears the current tab’s search, range, role and ordering.

Employee options include all 11 skills, level, age, tier and genre expertise. Mangaka options include the six production skills, age, tier, preferred publisher prestige, fans and genre expertise. Publishers have prestige tier, prestige points and fans. See [directory search timings](Performance.md#directory-searches).

## Mangaka generation

All roster modes use the [tier probabilities](Mangaka.md#generation-tiers) and [starting genre levels](Mangaka.md#starting-genre-expertise). Before Play, edit **Main Camera → Office Grid Preview → Prototype → Roster Settings → Mangaka Tier Percentages**. The five whole percentages must total 100. **Test seed** restores defaults. An existing snapshot keeps its saved levels.

**Genre check.** Generate a fresh roster and compare each mangaka’s [passion tags](Mangaka.md#skills-and-passions) with the [weights](Chapter%20Quality.md#from-skills-to-points) for their preferred genre. Expect Burning Passion on a main skill and Passion on the other main (60%) or a secondary (40%). Saved profiles keep their existing tags. Replaying an older seed can change disliked genres, skill rolls and expertise.

**Shared skill check.** In Publishing test, replay seed `46` and select the seventh mangaka in roster order. This tier 3 mangaka prefers Shonen (level 17) and dislikes Seinen. [Preferred skills take priority](Mangaka.md#genre-preference-generation). Story 36 stays Neutral even though both genres heavily weight Story. Characters 60 has Burning Passion, Worldbuilding 50 has Passion and Art 34 is Neutral. Dialogue 0 gets Hate and Paneling 10 gets Dislike.

**World preview distribution check.** Use seeds 1–100 with 500 mangaka each. Count preferences before hiring, including all 30 ordered genre pairs. Compare the previous rule that derived the disliked genre from Hate with the current rule that chooses both genres before assigning skills.

| Genre | Preferred (both runs) | Disliked before | Disliked now |
| --- | ---: | ---: | ---: |
| Kodomo | 8,290 | 9,843 | 8,426 |
| Shonen | 8,303 | 22,155 | 8,285 |
| Shojo | 8,274 | 1,341 | 8,347 |
| Seinen | 8,382 | 4,210 | 8,371 |
| Josei | 8,449 | 4,118 | 8,211 |
| Gekiga | 8,302 | 8,333 | 8,360 |

All 50,000 had Burning Passion on a main skill. Both main skills received a positive tag in 29,978 cases (59.96%). No main or secondary skill received Hate or Dislike. All 1,696 Shonen–Seinen cases protected Story.

With seed `19800101` and default settings, these counts verify replay. Other seeds will vary.

| Mode | Amateur | Semi-Pro | Professional | Veteran | Super Elite |
| --- | ---: | ---: | ---: | ---: | ---: |
| Publishing test (12) | 8 | 1 | 2 | 1 | 0 |
| World preview (500) | 256 | 153 | 63 | 19 | 9 |

To check Super Elite profiles, select **World preview → Mangaka**, set **Range** to **Tier** and enter **5** as the minimum. Compare the six genre levels with the preferred and disliked genres in each profile.

## Roster storage

`GameState` stores publishers, employees and mangaka in three separate dictionaries keyed by GUID. IDs must be unique across all three. The [relationship book](Relationships.md#score-storage) stores scores separately and uses each relation type to choose the partner’s dictionary. See [roster lookup performance](Performance.md#roster-lookups) for the fallback.

The directory and version 3 snapshots preserve creation order independently of dictionary iteration. Loading rebuilds that order from the saved arrays. Opening candidates and sample collaborations follow generation order.

## Phase 2 publishing test

After hiring the first editor, open **Esc → Settings → Debug**, enable the tools and select **Publishing test**. Close the directory and build menu, then press **F4** or click **Publish**. The panel holds real time while open. **Esc** backs out of a picker or cover edit before closing the panel.

1. Choose an employed editor and an available mangaka. Until live contracts are integrated, the test roster supplies the eligible mangaka. One mangaka works on one title. Editor slots and [overload](Editors.md#editor-overload) apply across all active titles.
2. Select a genre and one or two distinct topics. The pickers start with [demo knowledge](Game%20Modes%20and%20Tutorial.md#tutorial-and-demo) and gray out unknown or incompatible choices. **Test all research** temporarily opens the full compatible set for this roster. **Use demo research** restores the initial choices. Both toggles affect drafts only. The second topic is available for testing before research is integrated.
3. Type a title or use the suggestion. **Edit cover** opens Backdrop Studio with the four existing layouts, six palettes and 97 original elements. Choose **My topics** or the full library. Randomize using the genre and selected topics, or drag, recolor, resize, flip and reorder individual layers. **Use cover** keeps the editable layout with the manga. **Cancel** drops the changes. Cover and title variations draw independently of the simulation.
4. Choose a schedule and Beginning length. **Start production** assigns the team directly. If a work tick has already finished, the first full production week starts next week. **+ 1 week** completes the current calendar week. **Next release** advances every title together until the first release week or calendar end. It processes every release due that week. Close the desk to use the ordinary clock.
5. Compare the last chapter, arc and title scores with the [quality rules](Chapter%20Quality.md). **Chapter history** retains each score. The most recent calculation is transient. **Test values** adjusts the [per-tick production swing](Chapter%20Quality.md#chapter-modifier-values) for all player titles (default ±10%) and the current mangaka’s stress, Motivation and Inspiration. Editor and pace changes affect future weeks. A break holds the work already done.
6. When an arc ends, choose one of three [base arc proposals](Story%20Arcs.md) and set its length. If several titles need decisions, resolve them all before advancing. The [Conclusion](Manga.md#hidden-story-length-and-ending-notice) starts automatically when due. Use Space to resume a paused live clock after leaving the panel.

**Genre skills.** In the mangaka picker, choose **Sort by → Genre skills** to rank available candidates for the selected manga genre. The score out of 200 is 70% of the two main skills’ sum plus 30% of the two secondary skills’ sum. Use the [chapter skill groups](Chapter%20Quality.md#from-skills-to-points) shown in green and yellow. For Shonen, use Story and Characters first, then Art and Worldbuilding. Ignore minor skills, genre preference and expertise. Sort highest first and break ties in roster order. This score only ranks candidates. Chapter production keeps its own weights.

**Reference checks.** Using the reference seed, start a weekly title with a five-chapter Beginning. Five uninterrupted releases should open the arc picker. A one-shot takes four active weeks, then frees its editor slot. Compare manual steps with real time from the same initial week. Changing or canceling artwork must leave the simulation random state unchanged.

### Mangaka moods and stress

**Unity test.** Choose any of the eight presets in Publishing test. The six research presets are available here for testing. **+ 1 tick** advances the entire world by one clock tick. Read the live activity and point total on Production. Use **Test values** to set editor level, swing and series event chance. Disable weekly editor events and set series chance and swing to 0 for controlled comparisons. **Next release** stops after 52 attempts if interruptions prevent publication. Only automatic production events and assigned editor effects run in this test. Month-end requests, fan penalties, research gates, signing weights and release feedback remain separate work. See [Chapter Quality](Chapter%20Quality.md), [weekly presets](Mangaka.md#pace-stress-and-moods), [editor budgets](Editors.md#skills) and [Events](Events.md#how-often-events-happen).

1. Run 12 clock ticks at each speed. Check two titles together. One should show Tick 1/8 through 8/8 and stop while the other continues to 10/10. Neither should gain points, change moods or stress, or roll series events after its limit. Check all editor levels, weekly preset rounding and saves within a week. Check series triggers until the third random event. Validate immediate interruptions and no replay on resume.
2. Show 0–100 Inspiration, Motivation and stress meters, the cause of each change and ways to recover. Keep test controls for these values. Hold Creativity at 50 with no gameplay effect. Verify work and stress are credited only once.
3. Test changes during production, recovery and breaks. If testing release feedback, score the chapter first and apply feedback once to future work. Check that paused titles and reloading cannot duplicate changes.
4. With a fixed seed, zero stress and swing disabled, compare both moods at 50 and 100. Vary each mood and stress separately, then repeat with ±5% and ±10% swing. Test ±20% editor expertise against the ±10% alternative. The controlled 50/50 fixture is independent of the future signing calculation. Compare full production with split schedules and verify recovery without manual edits.
5. Test weekly, biweekly, monthly and one-shot targets of 150, 270, 480 and 480. Check each curve B join and scores immediately below target. Reserve 100 for a full target. Verify popularity declines by tier, not prestige.

### Rival difficulty test

**Unity preview.** Open **Esc → Settings → Rival AI**. Game follows the campaign preset. Normal uses 100% difficulty, 150% points per tick and 40% skill influence. The preview starts with the [level 1 example](Publishers.md#ai-editor-targets). Expect 49.77% work, 20.94 points and 42% base quality. Forecasts consume no random draws. The three settings still affect future work in the live game. Roster snapshots keep overrides.

Enable **Settings → Debug** and open **Rival AI** to test an isolated weekly title. **+ 1 week** runs the same rival week close as the game, leaving the office clock, live roster and live random streams untouched. The preview shows the upcoming week. The result below shows the last chapter’s base quality, actual roll and saved score. The roll uses unrounded quality. Select **Lv 1**, **Lv 12** or **Lv 30** to restart at that level. **Depleted** starts the selected level at 0 / 0 / 100 with the support skills below and holds genre expertise at zero to match the calculator. Normal rival titles keep earning genre XP.

Use Unity Edit Mode `RivalProductionTests` for staffed titles. Use `StartupTests` for opening hires and same-tier experienced substitutes. A new Kodomo editor lacks the Shonen expertise for a fallback assignment. Player assignments can use any genre. See [what changed](Changelogs/Change%20Log%201%20Sales%20and%20AI%20Publishing.md#ai-publishing). For repeatable balance checks, open `AI Editor Comparison.html` beside `Chapter Quality Comparison.html` and `Sales and Fan Comparison.html`. Select Mangaka to see pass rates by tier.

The fixed-condition calculator uses seed 19800101 and a test-only expanded pool of 800 editors for 500 unique specialist assignments across six genre scenarios. The default game has 200 editors. The three starters are excluded from the test. At 150% / 40%, 96.2% of 23,169 weekly chapters reached their tier floor. This fixture excludes real hiring scarcity. Repeat over many seeds, with normal pool sizes, longer campaigns and outside playtesters before accepting the balance. See [High · Performance](Performance.md#rival-production-comparison).

**AI recovery checks.** Use `Balanced Week Comparison.html` to inspect [AI editor targets](Publishers.md#ai-editor-targets) without random variation. Treat earlier pass rates as baseline data.

- At level 1, start with 0 Motivation, 0 Inspiration and 100 Stress. Set Encouragement 52, Ideation 55, Scheduling 57 and mangaka genre level 0. Expect four weeks at the 25% production minimum, then 55.85% production and closing conditions of 30 / 30 / 70 in week five. Verify that maintenance preserves the targets with 60.83% production in week six.
- At level 30, verify both moods can reach 100 and stress can reach 0. Reload during recovery and after maintenance. Check that progress, conditions, intervention status and random outcomes survive.
- Across weekly, biweekly and monthly schedules, confirm one [±5% quality roll](Chapter%20Quality.md#rival-chapter-quality) per AI publication. Check 70% base quality with factors 0.95, 1 and 1.05 for saved scores 67%, 70% and 74%. Player production still draws ±10% per work tick by default.

## Test boundaries

- **Publishing test** uses one publisher and four ordinary editors. Sample history gives each editor prior work with one of the first four mangaka. This simulates one signing and one collaboration per pair solely for checking [Relationships](Relationships.md). The roster starts without titles. The test assumes contract coverage through completion and records signing and completion relations directly. Scores follow normal trait and morale rules. The directory lists stored scores only. A score of zero removes the pair.
- **World preview** starts before hiring. The [default pools](Settings.md#world-size-and-publisher-capacity) contain the player, four rivals, 200 editors including the three opening candidates, 50 marketers, 50 researchers and 500 mangaka. After normal generation, the [three opening editors](Editors.md#campaign-start) receive tier 1, level 1, starting genre expertise and the special editing skill spread. The fourth editor keeps the original roll. Relationships start empty. Rivals start without manga or payroll processing.
- **Test assumptions** include employee ages 18–35 and the [mangaka generation defaults](#mangaka-generation). Use the design documents for the [employee](Employees.md), [editor](Editors.md), [mangaka](Mangaka.md) and [publisher](Publishers.md) rules.
- **Reproducibility** uses separate random streams for companies, staff and mangaka. `GameSettings.TestSeed` supplies the default in code. `RosterTests.PinnedPublishingTest` checks the seed, player GUID, first names and editor stats. Review that test and this record together before intentionally changing the baseline.
- **Scope** covers the roster and the first publishing test. Continuation tests serialize team IDs, active production, pending arcs, covers, chapter scores, relationship scores and random state. The game clock, full saves and office layouts have separate lifecycles. General hiring, contract negotiations, sales settlement, fan conversion, actual research unlocks and awards remain later work.
