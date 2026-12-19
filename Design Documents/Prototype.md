# Prototype

## Phase 1 reference run

**Project test seed — `19800101`** (January 1, 1980). Use this seed and the default **Publishing test** settings when comparing changes. Keep the same generator version, settings and name pools for a repeatable roster. Record a different test seed alongside the result whenever reproducing a bug.

| Check | Expected result |
| --- | --- |
| Scene | `Assets/Offices/Scenes/OfficeGrid.unity` |
| Starting company | First Issue, prestige tier 1, office tier 1, 830 fans |
| Difficulty | Normal, $50,000 borrowed from the uncle and $50,000 outstanding |
| Employees | 4 hired editors, starting with Oshima Natsumi, age 18, tier 1, level 1 |
| Mangaka | 12, starting with Endo Hatsu |
| Active relationships | 12 with sample history enabled, 4 with it disabled |
| First editor’s relationships | First Issue at 50 and Endo Hatsu at 2.11 with sample history enabled |

## Replaying a roster

1. Enter Play mode in the office scene. Click **Roster** at the top left or press **F2**. The directory pauses the game clock while open. Close with **Esc**, **F2** or the close button.
2. In the Editor and development builds, **F3** toggles **Debug Mode**. With it enabled, choose **Test seed** to restore the reference run. For a different run, enter a signed 32-bit integer and choose **Replay**. **New seed** generates a seed and displays it in the header. The seed shown in the header belongs to the loaded roster. Typing alone leaves that roster intact.
3. Choose **Employees**, **Mangaka** or **Publishers**. Search by name or role and select a row to open **Profile**. Choose **Relationships** to see the scores. Selecting a linked name opens that person’s or publisher’s profile.
4. To customize the initial roster, select **Main Camera** before Play mode and expand **Office Grid Preview → Prototype → Roster Settings**. Keep the chosen settings with the seed. Replaying replaces the current roster, including changes to its relationships. It leaves the office, date and clock speed intact.

## Directory filters

Select Employees, Mangaka or Publishers, then search by name or role. Employees also have a department dropdown. Choose a **Range** field and enter inclusive minimum and maximum values. Leave either end blank for an open range. The independent **Sort by** field controls the values shown alongside names. Choose highest or lowest first. Ties follow roster order. **Reset filters** clears the current tab’s search, range, role and ordering.

Employee options include all 12 skills, level, age, tier and genre expertise. Mangaka options include the six production skills, age, tier, preferred publisher prestige, fans and genre expertise. Publishers have prestige tier, prestige points and fans. See [directory search timings](Performance.md#directory-searches).

## Mangaka generation

Both roster modes use the [tier probabilities](Mangaka.md#generation-tiers) and [starting genre levels](Mangaka.md#starting-genre-expertise). Before Play, edit **Main Camera → Office Grid Preview → Prototype → Roster Settings → Mangaka Tier Percentages**. The five whole percentages must total 100. **Test seed** restores defaults. An existing snapshot keeps its saved levels.

With seed `19800101` and default settings, these counts verify replay. Other seeds will vary.

| Mode | Amateur | Semi-Pro | Professional | Veteran | Super Elite |
| --- | ---: | ---: | ---: | ---: | ---: |
| Publishing test (12) | 8 | 1 | 2 | 1 | 0 |
| World preview (500) | 256 | 153 | 63 | 19 | 9 |

To check Super Elite profiles, select **World preview → Mangaka**, set **Range** to **Tier** and enter **5** as the minimum. Compare the six genre levels with the preferred and disliked genres in each profile.

## Roster storage

`GameState` stores publishers, employees and mangaka in three separate dictionaries keyed by GUID. IDs must be unique across all three. The [relationship book](Relationships.md#score-storage) stores scores separately and uses each relation type to choose the partner’s dictionary. See [roster lookup performance](Performance.md#roster-lookups) for the fallback.

The directory and version 1 snapshots preserve creation order independently of dictionary iteration. Loading rebuilds that order from the saved arrays. Opening candidates and sample collaborations follow generation order.

## Test boundaries

- **Publishing test** uses one publisher and four ordinary editors. Sample history gives each editor prior work with one of the first four mangaka. This simulates one signing and one collaboration per pair solely for checking [Relationships](Relationships.md). There are no live contracts or titles. Scores follow normal trait and morale rules. The directory lists stored scores only. A score of zero removes the pair.
- **World preview** starts before hiring. The [default pools](Settings.md#world-size-and-publisher-capacity) contain the player, four rivals, 200 editors including the three opening candidates, 50 marketers, 50 researchers and 500 mangaka. After normal generation, the [three opening editors](Editors.md#campaign-start) receive tier 1, level 1, starting genre expertise and the special editing skill spread. The fourth editor keeps the original roll. Relationships start empty. Rival hiring, starting manga and payroll processing come later.
- **Test assumptions** include employee ages 18–35 and the [mangaka generation defaults](#mangaka-generation). Use the design documents for the [employee](Employees.md), [editor](Editors.md), [mangaka](Mangaka.md) and [publisher](Publishers.md) rules.
- **Reproducibility** uses separate random streams for companies, staff and mangaka. `GameSettings.TestSeed` supplies the default in code. `RosterTests.PinnedPublishingTest` checks the seed, player GUID, first names and editor stats. Review that test and this record together before intentionally changing the baseline.
- **Scope** covers roster generation and inspection. A serialized roster snapshot retains IDs, relationship scores and the random state for continuation tests. Full game saves, office layouts and calendar progression have separate lifecycles.
