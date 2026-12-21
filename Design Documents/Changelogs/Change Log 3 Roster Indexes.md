# Change Log 3 — Editor and mangaka indexes

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Performance</strong></span> [Hiring and availability checks](../Performance.md#editor-and-mangaka-indexes)

## What changed

Previously, every rival staffing decision scanned all employees once for headcount and payroll, then again for candidates. Finding an artist's availability required checking rival assignments and walking player titles and recovery records. Bulk pitches repeated that work thousands of times.

The Unity prototype keeps each employee, mangaka and publisher in its original GUID dictionary. `RosterMarket` links existing records into five tiers × six genres for each profession. Each publisher has a staff list. Finding a list head takes constant time. Ranking candidates or unlinking someone can still visit every member of that group. A known ID goes directly to its dictionary, and full-directory queries keep their existing path.

- **Editors.** Check the publisher's staff first. Search same-tier specialists, specialists one tier down, then qualified same-tier substitutes. Preserve budgets, available slots, expertise cutoffs, salary and roster-order tie-breaks. The publishing menu gets player employees from the staff list.
- **Availability.** Protect the three opening choices. Choosing one returns the other two to the market. A completed title frees an editor slot. A departure via `ReleaseEditor` clears pay and returns the editor to the market while keeping employment history. Active or queued assignments block departure.
- **Mangaka.** Player and rival series remove the author from availability. Completion returns them once, after any mandatory recovery. Player selection also checks stress below 100. Rival selection keeps its existing stress rule. An incoming pitch still brings its own author.
- **Maintenance.** Use `ChangeSpecialty` for tier or genre changes and `RefreshEditor` after direct editor fixture edits. Rebuild links from the roster and titles during load. Neither the save format nor the normal world-size limits changed.

## Measured latency

Unity 6000.5.6f1, Windows x64, Mono, Release scripts. Means in milliseconds per batch. The isolated scale fixture used 200 rivals, 1,000 editors, 500 marketers, 500 researchers and 3,000 mangaka. World generation was outside the timing window.

| Earlier editor-only comparison, 250 matched seeds | Roster scan | Market only | Market and staff | Time saved vs scan |
| --- | ---: | ---: | ---: | ---: |
| Opening recruitment including setup | 23.471 | 13.186 | 6.222 | 17.249 |
| First 200 pitches with free slots | 22.760 | 8.751 | 1.519 | 21.241 |
| 200 pitches with full initial staff | 25.562 | 14.065 | 6.193 | 19.369 |
| Ten pitches per rival, 2,000 attempts | 248.820 | 123.302 | 40.664 | 208.156 |
| Produce one week without hiring | 1.177 | 1.205 | 1.194 | −0.017 |

The earlier hiring batch was 6.12× as fast, an 83.66% reduction in time. Setup averaged 0.096 ms for both editor indexes. Median extra managed heap was 8.25 KiB for the market alone and 10.09 KiB with staff lists. Those memory figures predate the integrated mangaka and membership arrays.

## Integration checks

A separate regression replay compared the original hiring scan and integrated search on 25 matched worlds. Both paths used the new lifecycle hooks. Seeds 19800101 through 19800125 reproduced the previous hiring counts. The ten-round workload accepted 32,770 of 50,000 pitches. The two paths agreed on editor and artist IDs, refusals, pay, chapter scores and final production random state.

| Replay workload | Scan (ms) | Integrated (ms) |
| --- | ---: | ---: |
| Opening hires after world creation | 26.156 | 7.064 |
| First 200 pitches | 26.153 | 2.275 |
| Full initial staff, 200 pitches | 30.025 | 7.994 |
| Ten pitches per rival | 282.250 | 51.651 |
| Production week without hiring | 1.231 | 1.431 |

The integrated hiring batch saved 230.60 ms on average, about 5.46× as fast. The weekly control rose by 0.20 ms in this short run. Track it separately before attributing a regression to indexing. Pitches are attempts to staff a series. Weekly release processing covers only accepted titles.

### Finding a person

The explicit `MarketLookupTiming` check used a normal 10-rival campaign with 1,000 editors, 500 marketers and 3,000 mangaka. Each cell is mean elapsed time per query. The last row deliberately put everyone in one group.

| Lookup | Editors (ms) | Mangaka (ms) |
| --- | ---: | ---: |
| Known GUID, 100,000 editor and 120,000 artist lookups | 0.0000548 | 0.0000534 |
| Last person in Tier 1 Shonen, 121 editors or 429 artists | 0.00509 | 0.02113 |
| Missing GUID by full scan, 1,500 employees or 3,000 artists | 0.05572 | 0.09206 |
| Missing GUID in one list of 1,000 editors or 3,000 artists | 0.04152 | 0.13846 |

A broad traversal can be slower through linked lists. The directory test completed 8,700 menu queries with a 0.364 ms peak and no warnings over 1 ms.

### Removal and return

Over 20 repeated cycles in the 200-rival fixture, direct employment of 1,000 editors averaged 1.999 ms and release averaged 0.347 ms. Unlisting 3,000 mangaka averaged 2.277 ms and returning all of them averaged 0.094 ms. These checks isolate roster changes and exclude candidate selection and chapter creation. Every cycle compared all 30 groups per profession with the original records.

These are Editor observations. Profile the player build separately, especially unusually large specialty groups, bulk recruitment, future turnover and weekly release spikes.
