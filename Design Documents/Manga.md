# Manga

Use [Story Arcs](Story%20Arcs.md) for arc selection and fit, [Chapter Quality](Chapter%20Quality.md) for chapter scoring, and [Sales](Sales.md) for release income.

## Series data

| Property | Rule |
| --- | --- |
| ID | A GUID assigned at creation that never changes. Saves, archives, contracts and other systems refer to the title by it |
| Title | Auto-generated from genre and topic, with a randomize button. You can also type your own. Parody manga use slightly altered real titles |
| Genre | One of six reader categories. Decides which arc types are available |
| Topics | Choose a primary topic. [Secondary topic research](Research.md#research-nodes) allows a second on new titles. Lock both at creation. Their order sets the [fan split](Fans.md#allocating-new-series-fans). |
| Overall quality | Mean of all published chapter scores. Used for [mangaka fan conversion](Fans.md#mangaka-fans). [Sales](Sales.md#base-purchases-per-release) uses the current chapter’s score. |
| Publication format | Default to Magazine. Save the selected [format](Sales.md#publication-format) per title and record its price on each release. |
| Popularity | 0 to 100. Arc quality determines the change each release. Gains slow sharply above 90. |
| Fan base | Active series retain demographic counts. Finished titles retain one lifetime fan count. |
| Publication cycle | Weekly, every two weeks or monthly, set by contract |
| Next release | Save `nextReleaseWeek` as the absolute week the pending chapter was originally due. Display its week, month and year using the game calendar. Clear it when no chapter remains. |
| Staff | One mangaka and one assigned editor per series. [Overload](Editors.md#editor-overload) affects every title that editor manages. Save the weekly preset, ordered allocation, cursor and fractional points across pauses. |
| Status | Ongoing, Completed, Canceled or Discontinued |

**Genres.** These six editorial categories each have a target audience and an annual award. Use the [full age and gender groups](Fans.md#audience-by-target-group) for targeting. [Monthly inactivity](Fans.md#monthly-inactivity) uses genre and age only. Any reader may follow any genre.

| Genre | Target audience | Examples |
| --- | --- | --- |
| Kodomo | Male and female children | Pokémon, Beyblade |
| Shonen | Male children and male teens | Naruto, One Piece, My Hero Academia |
| Shojo | Female children and female teens | Sailor Moon, Fruits Basket, Blue Spring Ride |
| Seinen | Male teens and male adults | Berserk, Monster, Goodnight Punpun |
| Josei | Female teens and female adults | Nana, Paradise Kiss |
| Gekiga | Male and female adults and elderly readers | Tomorrow’s Joe, Golgo 13 |

**Topics.** The game has 24 topics.

Detective, Drama, Ecchi / Erotic, Fantasy (includes Isekai), Harem, Historical (includes historical fiction and alternative histories), Horror, Magical / Magical Girl, Martial Arts, Mecha (machines and robots), Monster / Kaiju, Psychological, Romance, Romantic Comedy, School, Science Fiction (includes Cyberpunk), Shōjo-ai / Yuri (girls' love), Shōnen-ai / Yaoi (boys' love), Slice of Life, Sports, Spy, Superhero, Supernatural, Thriller.

Only Seinen, Josei and Gekiga allow the Ecchi / Erotic topic.

## From pitch to ending

1. On first pitch acceptance, set the [hidden target](#hidden-story-length-and-ending-notice) before checking [salary coverage](Contracts.md#contract-types). Use an existing salary agreement that covers the new title. Otherwise open [negotiations](Contracts.md#negotiation).
2. At release, preserve the prior arc mean and chapter count before recording quality. On chapter one initialize [popularity](#popularity) once with any [launch bonus](Marketing.md#campaigns). Update popularity (Hype) for every release. Settle [distinct buyers and revenue](Sales.md#base-purchases-per-release), then [fan gains and losses](Fans.md#launches-gains-and-losses). Chapter one starts with zero series fans. Record XP and prestige once.
3. Resolve [chapter conversion and the arc bonus](Fans.md#publisher-fan-conversion) before checking for an ending or renewal. A serialized arc’s final chapter earns both conversions. A one-shot earns only chapter conversion.

**Pending arc choice.** After a Beginning or regular arc closes and the ending check permits another regular arc, save the [three proposals](Story%20Arcs.md#choosing-the-next-arc) on this title’s pending decision. Store each type and its scouting endpoints in order. Retain a rolled length hint only if randomized. Derive deterministic ranges from the schedule and Research. Never reroll on reload, reassignment or reopening. Clear the list on selection or closure. Preserve the selected type and length if negotiations are pending. Start only with coverage. Keep the locked per-tick rate and length through a mid-arc renewal.

Follow the [release schedule](Calendar%20and%20Simulation.md#release-schedules). Breaks, illness, writer's block and burnout pause production but leave a title Ongoing. Players may approve breaks or adjust pace, but cannot pause production at will.

**Next release.** For chapter one, set `nextReleaseWeek = firstProductionWeek + intervalWeeks − 1`, counting the starting week. Preserve this due week through pauses, rescheduling, editor changes and reloads. A postponement moves only the actual publication job. At publication, [Sales](Sales.md#late-chapters) measures the delay against the saved date before it changes. If another chapter follows, set `nextReleaseWeek = actualReleaseWeek + intervalWeeks` using its signed schedule. Clear the date on closure, including after a one-shot.

**Publication deadlines.** The scheduler tracks the next relationship check separately from the chapter’s original due week. At weekly close, resolve publications first. For each due slot without a release, send [one missed deadline](Relationships.md#missed-publication-deadlines) to Relationships. Advance only the relationship check by the scheduled interval after each miss. After an actual release, align the check with the next chapter’s new due week. End checks when the title closes. A one-shot has one check four weeks after its planned start, even if production pauses. Save pending checks with the scheduler. They never publish chapters.

| Permanent status | Trigger |
| --- | --- |
| Completed | Publish the one-shot or the final chapter of the Conclusion arc. |
| Canceled | The publisher terminates the active contract early. Apply the [contract and pre-Conclusion penalties](Relationships.md#mangakapublisher-relation) as applicable. Poor sales alone never end a series. |
| Discontinued | Coverage expires before completion without renewal. |

Apply [contract consequences](Contracts.md#renewals-rival-bids-and-cancellation) and [archive fan data](Fans.md#archiving-a-title) once. Closed titles cannot resume.

### Hidden story length and ending notice

**Pitch decision.** Declining a pitch makes no roll. Signing, renewal and loading a save preserve the target set at acceptance.

**One-shots.** Publish one chapter after [four full production weeks](Contracts.md#one-shot-timing), plus any postponements. Keep the private target for a possible [linked serialization](Contracts.md#one-shot-catalog-and-serialization).

**Playtesting distribution.** Draw a uniformly random integer from 1 to 1,000, then draw a uniformly random whole chapter count within the selected range. All endpoints are inclusive. Expected counts are long-run averages.

| Roll | Desired chapters | Chance | Expected per 1,000 accepted pitches |
| --- | --- | ---: | ---: |
| 1–150 | 10–24 | 15% | 150 |
| 151–400 | 25–49 | 25% | 250 |
| 401–650 | 50–99 | 25% | 250 |
| 651–800 | 100–149 | 15% | 150 |
| 801–900 | 150–199 | 10% | 100 |
| 901–960 | 200–299 | 6% | 60 |
| 961–990 | 300–499 | 3% | 30 |
| 991–999 | 500–999 | 0.9% | 9 |
| 1000 | 1000–1500 | 0.1% | 1 |
| Total | | 100% | 1,000 |

**Visibility.** Always hide the target, roll, bracket and threshold. Show the announced Conclusion length and applicable terms. Never use the target to limit earlier offers.

**Ending notice.** Check after resolving the final release of the Beginning arc and each regular arc. The first qualifying notice replaces the three proposals. Follow [contract coverage](Contracts.md#conclusion-arc-coverage). If coverage ends on that chapter, require Continue or Discontinue before proceeding. Canceling a title never triggers a Conclusion.

| Decision | Rule |
| --- | --- |
| Earliest qualifying chapter | 90% of the hidden target, rounded up to a whole chapter |
| Trigger | First arc ending at or beyond that chapter, even past the target |
| Conclusion length | Prototype A uses a fixed 10% of the original hidden target. Add these chapters after the qualifying arc ends |
| Rounding for testing | Round down to whole chapters, with a minimum of one |
| Outcome | If coverage is secured, begin the Conclusion. Otherwise discontinue at expiry. Mark the series Completed on its final release. |

**Design example with a hidden target of 150.** Each row is a separate scenario. The earliest eligible chapter is 135. The Conclusion lasts 15 chapters even if the preceding arc ran past 150.

| Arc ends at chapter | Next step | Final chapter if continued |
| ---: | --- | ---: |
| 120 | Choose a regular arc | — |
| 130 | Choose a regular arc | — |
| 134 | Choose a regular arc | — |
| 135 | Announce a 15-chapter Conclusion | 150 |
| 145 | Announce a 15-chapter Conclusion | 160 |
| 150 | Announce a 15-chapter Conclusion | 165 |
| 190 | Announce a 15-chapter Conclusion | 205 |

An arc running from chapter 131 through 190 crosses both 135 and 150 without interruption. Announce the ending at 190. Never run this check again for the Conclusion.

**Alternative C for later testing.** If fixed endings feel predictable, draw a whole chapter count once at the notice between 5% of the hidden target rounded up and 10% rounded down, inclusive. Keep the result. A target of 150 gives 8–15 chapters.

## Arc quality

Arc quality is the sum of published chapter scores in this arc divided by their count. Reset both at each new arc. The arc has no score until its first release.

| Chapter in this arc | Chapter quality | Running arc quality |
| --- | ---: | ---: |
| 1 | 80 | 80 |
| 2 | 70 | 75 |
| 3 | 90 | 80 |
| 4 | 60 | 75 |
| 5 | 85 | 77 |

If chapter 5 closes the arc, 77 becomes its final score. Use 77 for the [arc completion bonus](Fans.md#publisher-fan-conversion) and 85 for the chapter conversion. Overall manga quality still averages all published chapters across the series.

## Popularity

Before the first release, read the mangaka’s [personal fan count](Fans.md#mangaka-fans) once. Use the fan thresholds from [Contracts](Contracts.md#what-the-mangaka-requests) without averaging in the previous manga’s quality.

| Personal fans | Base popularity |
| --- | ---: |
| 0–999 | 0 |
| 1,000–9,999 | 5 |
| 10,000–49,999 | 10 |
| 50,000–199,999 | 15 |
| 200,000+ | 20 |

Add 15 for Legend status, 10 for the [Crowd Pleaser trait](Mangaka.md#traits) and the applicable [launch marketing bonus](Marketing.md). Apply each once and clamp the sum to 0–100. A Legend with 60,000 personal fans and Crowd Pleaser starts at 40 before marketing.

Changes to personal fans never reset a title’s popularity. Each release updates popularity on the 0–100 scale before [sales](Sales.md#base-purchases-per-release) and [buyer conversion](Fans.md#market-saturation). Gains slow above 90. Age has no direct effect. [Awards](Awards.md#popularity-at-the-ceremony) can raise popularity immediately.

### Base popularity curve for playtesting

Use the current arc's unrounded running average Q after each published chapter. The first arc uses the same rule. Keep fractional popularity between releases.

| Mangaka tier | Decline at or below | Growth starts at |
| --- | ---: | ---: |
| Amateur | Exempt | 60 |
| Semi-pro | 10 | 60 |
| Professional | 15 | 60 |
| Veteran | 20 | 60 |
| Super Elite | 25 | 60 |

Use the mangaka's tier and the current arc’s unrounded average Q. Let D be the decline cutoff. Skip the loss calculation entirely for amateurs. Otherwise preserve the quadratic shape within the new band.

| Arc quality | Base change per release |
| --- | --- |
| Eligible for decline and Q ≤ D | −(0.12 + 2.88 × ((D − Q) ÷ D)²) |
| Q ≥ 60 | +0.12 + 2.88 × ((Q − 60) ÷ 40)² |
| All other values | 0 |

Apply the reader expectation adjustment, then prevent a negative quality-driven result for amateurs and for Q above D. This protection leaves unrelated events, inactivity, awards and [prestige scoring](Prestige%20and%20Progression.md#release-scoring) unchanged. [Series fan losses](Fans.md#series-fan-losses) use their own tier and arc thresholds.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Popularity thresholds.** Test each boundary and the same unrounded average just above it. Compare amateur retention and growth by release schedule. Check a weak chapter after a strong arc as well as the first arc.

For a veteran, D = 20. Before expectation and schedule adjustments, Q = 0 gives −3, Q = 10 gives −0.84 and Q = 20 gives −0.12. An amateur at the same scores loses no popularity from quality. Quality below 10 can still cost an amateur series fans.

| Current arc quality (Veteran) | Popularity change per release |
| ---: | ---: |
| 0 | −3.00 |
| 10 | −0.84 |
| 20 | −0.12 |
| 30 | 0 |
| 40 | 0.00 |
| 50 | 0.00 |
| 60 | +0.12 |
| 70 | +0.30 |
| 80 | +0.84 |
| 90 | +1.74 |
| 100 | +3.00 |

### Reader expectations

For each chapter, compare the current arc's running quality with a weighted average of the three most recent completed arcs. Keep this benchmark fixed throughout the current arc. Include the closing chapter before moving the finished arc into the history for the next arc.

| Completed arc | Weight |
| --- | ---: |
| Most recent | 50% |
| Second most recent | 30% |
| Third most recent | 20% |

For the first arc, skip the reader expectation adjustment and apply the schedule multiplier directly to the base change. With one completed arc, use its score. With two, divide the weighted sum by 0.80 so the available weights still total 100%.

1. Subtract the benchmark from current arc quality. Differences from −5 through +5 inclusive give no adjustment.
2. For each point beyond that tolerance, add 5% for improvement or subtract 5% for decline. Cap the modifier at +150% or −150%.
3. Multiply the signed modifier by the absolute size of the base popularity change. When the base change is zero, use 0.5 as the reference value. Add the result to the signed base change.
4. If the result is negative and the title is protected under the [tier rules](#base-popularity-curve-for-playtesting), set it to zero. Multiply the adjusted gain or loss by the [publication frequency multiplier](#publication-frequency), then limit the result to −5 through +5 popularity points per chapter. Apply the slowdown above 90 to gains only. Keep the final popularity score between 0 and 100. Ceremony awards are separate from the chapter limit.

For weekly releases, completed arcs scoring 70, 60 and 60 from newest to oldest set a benchmark of 65. At current quality 80, the improvement is 15 points. Ten points exceed the tolerance, giving a +50% modifier. The base gain of 0.84 becomes 1.26 before any slowdown.

| Benchmark | Current quality | Base change | Modifier | Adjusted change before slowdown |
| ---: | ---: | ---: | ---: | ---: |
| 45 | 30 | −0.30 | −50% | −0.45 |
| 60 | 57 | 0 | 0% | 0 |
| 35 | 50 | 0 | +50% | +0.25 |
| 65 | 80 | +0.84 | +50% | +1.26 |
| 20 | 100 | +3.00 | +150% | +5.00 |
| 80 | 0 | −3.00 | −150% | −5.00 |

### Publication frequency

Apply these test multipliers to gains and losses in every arc, including the first. The ±5 cap applies afterward.

| Schedule | Multiplier | Gain starting at +2 | Loss starting at −2 |
| --- | ---: | ---: | ---: |
| Weekly | ×1 | +2 | −2 |
| Every two weeks | ×1.5 | +3 | −3 |
| Monthly | ×3 | +5 | −5 |

For a monthly manga at 95 popularity, a gain of +2 becomes +6, caps at +5 and then slows to +2.5. A loss of −2 becomes −6 and caps at −5. The schedule multiplier applies only to chapter releases. Award bonuses bypass it.

### Diminishing popularity gains

Use popularity immediately before the release. At 90 or below, apply the full positive chapter gain. Above 90, multiply the positive gain by **(100 − current popularity) ÷ 10** after applying the chapter limit. At 100, chapters cannot add more popularity.

After a gain, set the score to 100 if it reaches at least 99.95. Otherwise retain fractional points. Apply losses in full down to zero, even when a loss leaves popularity above 99.95. Award bonuses bypass both the chapter limit and the slowdown. The same rounding threshold and maximum of 100 apply to award gains.

| Starting popularity | Change before slowdown | Final popularity |
| ---: | --- | ---: |
| 95 | +2 from a chapter | 96 |
| 99.90 | +2 from a chapter | 99.92 |
| 99.90 | +5 from a chapter | 100 (99.95 rounded up) |
| 100 | −0.02 from a chapter | 99.98 |
| 92 | +15 from an award | 100 |

## World setting

Dynamic worlds generate all titles. Historical worlds introduce about 100–200 fictional counterparts of real manga alongside generated titles. Follow [historical mangaka recruitment](Mangaka.md#getting-mangaka) for their debuts.

## Player interface and saves

Show pitches in the inbox and series in the catalog with 2D ink covers. Display [estimated arc fit](Editors.md#scouting-forecasts), such as “Tournament 54–68%.” After [fan archival](Fans.md#archiving-a-title), retain identity, status and award records. Store title components in spreadsheets or JSON.

**Active rival titles.** Save `HasIntervened` on the active title, initially false. Keep it after the first [editor intervention](Publishers.md#ai-editor-targets) so a reload or new arc preserves maintenance. Keep conditions on the mangaka. Retain the locked arc rate, banked chapter points, saved rival random state and each published [final quality](Chapter%20Quality.md#rival-chapter-quality). Reuse that score for all release consequences.

### Paused manga indicator

For every player title, track uninterrupted time with production paused, whatever the cause or delegation setting. As soon as any title has been paused for **more than one game week**, show a blinking red dot beside **Paused manga** with the number of overdue titles. The indicator never pauses the game.

Select the indicator to see the titles, time paused, reasons and available actions, including [editor reassignment](Editors.md#editor-unavailable). Keep the warning visible after viewing it. Remove a title when production resumes or it closes. Hide the indicator when no overdue titles remain. Count elapsed simulation time only. An ordinary gap between scheduled releases does not count.

### Sales comparisons

Keep lifetime copies (64-bit), chapter score sum and published chapter count (32-bit each) on the title for [all-time lists](Sales.md#all-time-manga-and-chapter-rankings). Increment them once per committed release. Keep these after closure so ranking does not load archived chapter lists. Use the score sum divided by published count for the lifetime average. Exclude unreleased titles.

For [Sales](Sales.md#sales-history), keep this year’s and last year’s copies by week on each participating title. Use 64-bit totals, with zero for silent weeks. Compare matching weeks even after the title ends. Keep annual revenue as a decimal. Roll the current year into the previous one after all year-end calculations finish. A title with no releases this year must not reuse a stale previous-year total. The chapter score archive below remains separate.

Keep each participating title’s annual new series fans, summed chapter scores and published chapter count available to [Trends](Trends.md#annual-selection-and-tiebreakers) as well as Awards. Retain these values through the closing year even if the title ends. Reset them after the last annual reader finishes.

### Chapter history

Keep the ordered chapter numbers and overall scores of every player and rival title available in the catalog after any ending.

For the prototype, append one byte per published chapter (0–100) to an ordered list per title. Derive the chapter number from its position. Use the existing arc boundaries and running totals for summaries. Load the selected title’s history on demand. Reopening a title never recalculates its scores.

At 100 chapters per title, 100 titles need 10,000 bytes and 10,000 titles need 1,000,000 bytes (1 MB) for scores alone in packed binary form. Profile save size, load time and memory with a long campaign before revisiting retention. Metadata, collection overhead and serialization can increase these totals.

## Related documents

[Class diagram](Diagrams/Manga.md#class-diagram) · [System relationships](Diagrams/Manga.md#relation-diagram)

[Contracts](Contracts.md), [Mangaka](Mangaka.md), [Story Arcs](Story%20Arcs.md), [Chapter Quality](Chapter%20Quality.md), [Sales](Sales.md)
