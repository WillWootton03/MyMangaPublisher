# Settings

Use **Normal** to reproduce the current prototype. Choose a [difficulty preset](#difficulty-presets) and adjust individual values to create a **Custom** game. For a larger publishing market, start with [world size](#world-size-and-publisher-capacity). For individual tests, edit a single system and keep the others at Normal.

This document describes configurable game rules. The linked design documents retain their original values and examples. The prototype settings menu includes Sound, Rival AI and Debug. The full set of configurable rules remains planned.

**Debug tools** start off for each session. After hiring the opening editor, use **Esc → Settings → Debug → Enable debug tools**. Only this settings tab exposes the seed and [roster replay controls](Prototype.md#replaying-a-roster). Switching debug on or off keeps the current world. Disabling it clears timing overlays and stops collecting tick and period timings. In the Unity Editor and development builds, F3 toggles the same setting during play.

## How to use these settings

- **Campaign setup** covers the world, population, preset and starting conditions. Save these choices when creating the world. Regenerating an existing roster or history requires a new game.
- **Advanced settings** expose the numeric inputs, toggles, weights and lookup tables below. Allow per-system resets, saved custom presets and independent overrides. Apply changes prospectively. Keep signed terms, earned progress, published results and completed research intact.
- **Proposed** marks additions without an approved default. **Unset** means the source supplies no number. **Alternative** and **deferred** choices start inactive. Keep tutorial scripts, hidden information and data integrity rules separate from balance controls.
- **Calculated values** such as total capacity, annual release counts, monthly payments, example outcomes and cumulative XP are previews. Derive them from their inputs. Do not offer a second independent slider for the same effect.

- **[New Game customization](#new-game-customization)** brings all independent settings into the planned starting menu. See [Ideas](Ideas%20for%20Development.md#new-game-settings-and-market-growth) for future market growth options.
- Apply each preset modifier once. A custom override replaces that field. Display a percentage-point adjustment separately from a multiplier. Store precision until the owning system calls for rounding.

### Custom game controls

| What the player wants to change | Control | Default |
| --- | --- | --- |
| Which rival personalities can appear | [Rival personalities](Publishers.md#rival-personality-selection) at campaign setup | All four enabled, 25% each |
| Number of companies | [Rival count](#world-size-and-publisher-capacity) plus the player | 10–200 rivals |
| Size of the available talent pool | [Starting rosters](#world-size-and-publisher-capacity) by role, including people already hired | 15 mangaka, 5 editors and 2.5 marketers per rival, plus 100 researchers overall |
| Number of manga rival publishers can run | [Headcount, staffed slots and optional ceiling](#how-to-limit-rival-manga) | 10 editors per tier at most, 1–4 slots each, ceiling off |
| How quickly people improve | [Employee XP](#employees-and-recruitment), [editor genre XP](#editor-genre-expertise) and [mangaka XP](#mangaka) | Independent costs and rewards |
| Which combinations perform well | [Genre, topic and arc tables](#story-arcs) | Edit individual cells or reset a whole table |
| How expensive or rewarding a campaign feels | [Difficulty presets](#difficulty-presets) with individual overrides | Normal for testing |

**Large tables.** Allow one multiplier per numeric column or cost group, initialized to ×1, plus individual cell edits. For example, a research cost multiplier of ×1.25 turns 100 RP into 125 RP while keeping the cash price unchanged. An explicit 110 RP override replaces 125 RP. Show the original and effective values side by side. Use direct cell edits for probabilities, category names and compatibility grades.

### Values and saved presets

[Settings diagrams](Diagrams/Settings.md#class-diagram) · [Difficulty presets](#difficulty-presets) · [Rival capacity](#how-to-limit-rival-manga)

Use a stable key for each setting. Its definition records the owning system, type, unit, permitted range or choices, status and whether difficulty affects it. An unset value is distinct from zero. Keep previews read-only.

| Input | Representation |
| --- | --- |
| People, slots, titles and whole periods | `int` |
| Currency and rates requiring exact decimal arithmetic | `decimal` |
| General multipliers, probabilities and relative weights | `float` unless the owning formula requires decimal precision |
| On or off | `bool` |
| Fixed choices, including compatibility grades | The owning enum |
| Editable names and labels | Text |
| Tables | Typed cells with explicit cell edits and eligible column or cost-group multipliers |

Keep Easy, Normal or Hard as the base preset. Show **Custom** while any difficulty field has an explicit override. Clearing the last such override restores the base label. Changing a shared world rule never changes that label. A reset removes the selected overrides and table edits, then restores the base values and shared defaults. Resetting one system leaves other systems alone.

A reusable preset saves the base, individual overrides, cell edits, column and group multipliers, and all configurable setup choices. Include world, economy, dates, rival count, enabled personalities, talent pools, tier occupancy and optional ceilings. Preserve blank ceilings separately from zero. Validate against demo and tutorial locks. During a campaign, apply only permitted live changes and identify setup changes that require a new game. Never import another campaign’s generated roster, progress or application dates.

A campaign save also preserves its locked setup and the effective week of each live change. Load it without rerolling the world or reapplying rewards. Rebuild the effective values from those inputs. For example, start on Hard, change only sales to ×1.10 and save. Reloading keeps Hard rent at ×1.25. Clearing the sales override returns sales to ×0.75.

### Settings lookup and validation

- Index definitions and overrides by `SettingKey`. Cache resolved values by key for the player and rivals. Share common inputs. For a player difficulty field, use the explicit override, then the base preset, then the definition default. Rivals use Normal for player fields. Resolve the three [rival production rates](#rival-production-difficulty) separately. Keep both scopes separate even when reading the same key.
- Validate at creation, on load and before applying an edit, reset or preset. Resolve only the changed keys and dependent table cells and previews for a live change. Reject invalid changes without partially updating the active configuration. Preserve signed terms, progress and settled results.
- [Simulation](Calendar%20and%20Simulation.md#work-by-system) reads cached values during play. No recurring weekly, monthly or annual validation is required.

🟡 <span style="color:#FFEB3B;background-color:#161B22"><strong>Light · Performance</strong></span> **Settings lookups.** In a Unity player build, [trace cache reads and refreshes](Performance.md#settings-access). Test repeated reads, a single edit and a preset change. Watch for stale values, repeated recalculation and player modifiers leaking into rival calculations.

## Find a system

- **Setup**  [New Game customization](#new-game-customization) · [World size and publisher capacity](#world-size-and-publisher-capacity) · [Campaign and calendar](#campaign-and-calendar) · [Tutorial and goals](#tutorial-and-goals)
- **People**  [Employees and recruitment](#employees-and-recruitment) · [Editors and pitches](#editors-and-pitches) · [Teams and delegation](#teams-and-delegation) · [Mangaka](#mangaka) · [Relationships](#relationships)
- **Publishing**  [Contracts and bidding](#contracts-and-bidding) · [Manga and popularity](#manga-and-popularity) · [Story arcs](#story-arcs) · [Chapter quality and XP](#chapter-quality-and-xp)
- **Market**  [Fans and reader markets](#fans-and-reader-markets) · [Trends and events](#trends-and-events) · [Sales and rankings](#sales-and-rankings) · [Marketing](#marketing)
- **Company**  [Research](#research) · [Offices and furniture](#offices-and-furniture) · [Finance and loans](#finance-and-loans) · [Awards and prestige](#awards-and-prestige)
- **Presets and alternatives**  [Deferred options](#deferred-options) · [Difficulty presets](#difficulty-presets)

## New Game customization

**Planned for the starting menu.** Open **New Game → Customize** before generating the world. Group all independent player-adjustable settings by system. Include the full set of balance sliders, percentage splits, switches and editable tables, even when the player starts from a preset. Keep the [tutorial and demo restrictions](#tutorial-and-goals) visible with a reason for each locked control.

### Editing splits and sliders

- Pair each slider with a numeric field. Show the unit, allowed range, preset value and current value. Support resets for a field, table, system or the entire setup. Allow the player to save and reuse a [custom preset](#values-and-saved-presets).
- Give each independent split its own controls. For two complementary shares, editing either one updates the other to total 100%. For multi-way percentages, show the running total and explain what needs fixing before starting. Normalize relative weights separately and reject an all-zero set.
- Include [market size and demographics](#fans-and-reader-markets), starting fans, [roster sizes](#world-size-and-publisher-capacity), tier distributions, [work and recovery](#recovery-and-working-pace), [sales, pricing and fan changes](#sales-and-rankings) and the other systems listed [above](#find-a-system). For example, changing the staffing split below leaves the topic split and the two purchase formulas at their own settings.

### Genre demographics and roster generation

Show the eight reader groups in a table with editable weights and calculated reader counts. Offer historical, even, seeded random and custom distributions. **Even demographics** divides readers among eight groups. **Even genres** gives each of six genres a one-sixth share of each roster.

For audience-based generation, show the table below with an age group and gender selector for each target. Allow the player to edit each row’s primary and secondary percentages, reset a row or randomize the target groups. Keep two distinct groups per row. Randomizing the groups preserves the chosen percentages.

| Genre | Primary group | Primary share | Secondary group | Secondary share |
| --- | --- | ---: | --- | ---: |
| Kodomo | Male children | 70% | Female children | 30% |
| Shonen | Male teens | 70% | Male adults | 30% |
| Shojo | Female teens | 70% | Female children | 30% |
| Seinen | Male adults | 70% | Male teens | 30% |
| Josei | Female adults | 70% | Female teens | 30% |
| Gekiga | Male elderly | 70% | Female elderly | 30% |

Use these **70/30 staffing weights** for campaign rival focus, editor specialty and mangaka preference. In the demo only the rival assignments change. Give each non-Shonen genre one rival first. Allocate remaining rivals across those five genres by their normalized staffing weights. Keep these weights for both people pools. The [release audience](#genre-target-audiences) and [sales rules](#sales-and-rankings) have their own settings. Keep the player’s chosen publisher specialties.

1. Multiply each target group’s starting reader count by its share and add the two results. Divide by the sum of the six weighted audiences. Show the generation shares and projected counts for all three rosters. A group may contribute to several genres.
2. For example, with the standard 1980 pool, Shonen receives 70% of 2.9 million male teens plus 30% of 1.9 million male adults. Its 2.6 million weighted readers give it 2.6 ÷ 8.81 = **29.51%** of each roster.
3. Allocate whole counts separately for each roster by largest fractional remainder, breaking ties in table order. Shuffle the assignments with the world seed. Keep every roster’s requested size. Show previews only when the underlying tables are visible.

### Compatibility tables

Let the player edit any eligible cell directly or randomize each table independently. Offer **Good**, **Neutral** and **Bad**. Bad uses the existing Poor rating (−1), Neutral uses the dash (0) and Good gives +1. Keep N/A cells unavailable and preserve genre-exclusive arcs, their automatic Good genre fit and research order.

| Editable table | Example change |
| --- | --- |
| [Genre by topic](#genre-by-topic) | Set Fantasy × Shojo from Neutral to Good without changing any other genre. |
| [Genre by base arc](#genre-by-base-arc) | Change the fit between Tournament and Josei. |
| [Base arc by topic](#base-arc-by-topic) | Edit the topic ratings for Training independently of its genre ratings. |
| [Genre arcs for Kodomo, Shonen and Shojo](#genre-arcs-by-topic-for-kodomo-shonen-and-shojo) and [for Seinen, Josei and Gekiga](#genre-arcs-by-topic-for-seinen-josei-and-gekiga) | Change eligible topic ratings for an exclusive arc while keeping its owning genre. |

### Hidden random results

**Randomize** draws a new result for the selected table and immediately hides it. Apply this to demographic groups, genre targets and compatibility tables. Show **Randomized · Hidden** with **Reveal**, **Randomize again** and **Reset**. The player can start the game without revealing anything. Suppress previews, summaries and tooltips that would give away hidden values.

**Reveal** shows the existing result for that table alone so the player can inspect or edit it. Let them hide it again. Opening a tab, changing an unrelated slider or loading a save must never reroll a result. Use the world seed and a separate reroll count per table. Save the resolved tables, overrides and visibility state with the campaign. Preserve the [existing validation and save rules](#settings-lookup-and-validation).

## World size and publisher capacity

Use **19800101** for the [Phase 1 publishing test](Prototype.md). The prototype notes record the exact settings, expected roster and replay steps.

Rules in [00 Overview](00%20Overview.md) · [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Publishers](Publishers.md) · [Employees](Employees.md) · [Editors](Editors.md) · [Mangaka](Mangaka.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| World roster | Dynamic or Historical | Generate original rosters or include scheduled fictional counterparts. Choose independently of economy. |
| Economy | Dynamic or Historical | Choose one. Historical and random economic effects are mutually exclusive. |
| Country and campaign | Japan, January 1980 through December 2029 | Keep Japan fixed for this build. Date changes require matching decade tables. |
| Rival publishers | 10–200, plus the player | One integer slider applies to Tutorial and Campaign. Difficulty does not change the population. |
| Initial mangaka pool | 15 × rival count | Count contracted and available mangaka once. Offer a number field and a warning if starting titles exceed available people. |
| Initial employee pools | 5 editors and 2.5 marketers per rival, plus **100 researchers total** | Round half a marketer up. Protect three player choices within the editor count. Rivals hire only editors. World preview retains the older fixed test pool. |
| Staff pool replacement | 12 months continuously unemployed | Check monthly. |
| [Mangaka replacement](Mangaka.md#retirement-and-replacement) | 1 new mangaka aged 18–35 per retirement | Generate immediately when retirement takes effect. Keep historical debuts separate. |
| [Starting rival manga](Publishers.md#starting-rival-manga) | 14A · C. Tiers 1–5 target 40% / 50% / 60% / 70% / 80% of staffed slots | At generation only. Round to nearest title, halves up for testing. Limit by available mangaka, affordability, editor slots and any enabled ceiling. |
| Rival editor limit | 10 × current prestige tier | Adjust the multiplier or override each tier. Dismiss only the excess, lowest average of seven Editing skills first. |
| Rival active manga limit | Sum of actual editor slots | Proposed optional per-tier ceiling, off by default. Use the lower of this ceiling and staffed capacity for new work. |
| Rival title availability | Assigned titles and pending reservations consume slots | Reserve once per pursuit. Withdraw unsupported bids. Existing series take priority if capacity falls. |
| Player capacity | One staff member per fitted workstation | No prestige headcount cap. Player overload rules are separate. |
| Starting assignments | One editor and one mangaka per title | A mangaka works on one active title. Count one-shots while in production. |
| First publishing test | 4 editors and a small group of mangaka | Separate test roster. Publish one chapter at a time. No sales or awards required. |
| Historical titles | About 100–200 scheduled counterparts | Edit debut years, initial skills, tags, caps and preferences in historical content. |

### How to limit rival manga

Set editor headcount by prestige and [slots per editor](#work-slot-unlocks) by level. For direct control over rival series counts, enable the proposed ceiling and enter a whole number for each tier. A blank ceiling uses staffed capacity. A ceiling of zero blocks all new series.

| Check | How it works |
| --- | --- |
| Normal free slots | Sum max(0, slots − assignments − reservations) over individual editors. An unfilled job contributes zero. |
| Optional ceiling | Limit new pursuits to the smaller of normal free slots and max(0, ceiling − active titles − reservations). Check before bidding and again before signing. |
| Pending bids | Reserve once per title across all rounds. Hold winning advance reservations until the work starts. Renewals keep their existing slot. |
| Capacity falls | Keep running series. Reassign them before pending bids. Withdraw unsupported bids. While any rival editor is overloaded, pause new signings and use openings to relieve overload. |

**Capacity check.** A tier 3 rival may hire up to 30 editors. If it hires 12 with two slots each, it can run 24 titles. With 19 titles and two reservations it has three free slots. A custom ceiling of 20 would leave no room for new bids. Keep all 19 series and one reservation. Withdraw the unsupported bid. The next bid must wait for a vacancy.

🔴 **High · Balancing** Test both slider limits and competition for specialists. The researcher pool stays at 100 across the entire slider. Ten tier 5 rivals could theoretically employ 500 editors and cover 2,000 titles. A smaller shared pool intentionally creates competition for staff and mangaka. Show available and assigned counts at setup.

### Rival prestige distribution and starting budgets

| Prestige | Starting chance | Budget |
| --- | --- | --- |
| 1 | 20% | $100,000 |
| 2 | 25% | $250,000 |
| 3 | 30% | $600,000 |
| 4 | 15% | $1,500,000 |
| 5 | 10% | $4,000,000 |

### Rival capacity at full staffing

| Current prestige | Editor limit | Titles with full staff at level 1 | Titles with full staff at level 25+ |
| --- | ---: | ---: | ---: |
| 1 | 10 | 10 | 40 |
| 2 | 20 | 20 | 80 |
| 3 | 30 | 30 | 120 |
| 4 | 40 | 40 | 160 |
| 5 | 50 | 50 | 200 |

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Starting rival funds for editor salaries | 30% of starting budget | Set the first-year staffing share. One [opening attempt](Publishers.md#editor-slot-reservations) per rival at generation. Exclude the three player options. |
| AI hiring and research | Editors only, automatic unlocks by prestige and decade | Independent switches for later testing. No rival marketing department or bank loans in this prototype. |
| AI simulation | 100% staff productivity | Skip ordinary mood, stress, facilities and burnout. Apply temporary overload after relegation. |
| [Rival relocation](Publishers.md#rival-office-moves) | 14D · C. Random delay of 1–3 months, equally likely | Set minimum and maximum whole months. Change editor limits immediately. Apply lease and rent changes at the move. |
| Rival closure | Prestige 1 only after 4 consecutive negative weeks. Replacement starts at 1 | Return staff and mangaka to pools, discontinue titles, archive records and clear debts. No inherited fans. |
| [Rival personalities](Publishers.md#rival-personality-selection) | 14C · A. Safe, Niche, Trend Chaser and Talent Hunter enabled at 25% each | One checkbox per supported style. Require at least one. Preview 100% ÷ enabled count. Save the selection for replacement rivals. Independent of difficulty. |
| [Rival production](Publishers.md#rival-series-simulation) | 150% points, 40% influence, ±10% locked arc rate, ±5% final quality | Prefer specialists. Allow [qualified substitutes](Publishers.md#editor-slot-reservations). Split weekly capacity by percentage at close. Score once at publication. |
| [Rival arc length](Publishers.md#rival-arc-length) | 14E · B, testing. 20% at skill 0, 90% at skill 100 | Interpolate linearly using editor genre expertise. Roll once at arc start. 🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> Balance flag — compare fit penalties by skill, arc type and schedule. |
| Rival editor search | Same tier then one lower for specialists, retained staff before new hires | [Fallback](Publishers.md#editor-slot-reservations) requires same tier and expertise of at least 10 / 25 / 40 / 50 / 60 by publisher tier. Specialists qualify at any expertise. |
| Rival pitch minimums | See editor threshold table | Only applies to pitches declined by the player. Regular rival pitches use the shared monthly roll. |

## Campaign and calendar

Rules in [00 Overview](00%20Overview.md) · [Calendar and Simulation](Calendar%20and%20Simulation.md) · [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Manga](Manga.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Founder | Age 25, off-map, remains in charge | Starting age and presentation. Story spans 5 years. Campaign continues afterward. |
| Company setup | Name, logo, 1 main genre and 1 secondary genre | Choose distinct genres. Start at prestige 1 with one manual team and no signed mangaka or hired staff. |
| Campaign length | 50 years, 600 months, 2,400 weeks | Derived from the date range. No playable 2030. |
| Clock | 4 weeks per month, 12 months per year, 12 work ticks per week | Linked simulation constants. Changing them requires recalculating pay, loan periods, deadlines, reports and annual totals. |
| Playback | Pause, 1×, 2×, 3×. At 1× use 8 seconds for arrival, 30 for work and 8 for departure. Only work advances ticks. Scale the full day to 46, 23 or 15⅓ seconds respectively. | Allow speed selection. Pause on decisions retained by the player. |
| Reports | Monthly, annual and decade reviews | Five best-selling player titles per month. Close December before year-end rewards. No duplicate decade payouts. |
| Presentation | Decade changes in 1990, 2000, 2010 and 2020 | Office art, equipment, audio and interface follow the era. Preserve historical records. |
| History and saves | One saved overall score per chapter, 0–100 | Keep chapter order and closed titles. Keep fractional working values until the specified rounding step. Never reroll on load. |

### Publication cycle inputs and calculated output

| Schedule | Weeks per chapter | Clock ticks per chapter | Releases per month | Releases per year |
| --- | ---: | ---: | ---: | ---: |
| Weekly | 1 | 12 | 4 | 48 |
| Every two weeks | 2 | 24 | 2 | 24 |
| Monthly | 4 | 48 | 1 | 12 |

## Tutorial and goals

Rules in [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Research](Research.md) · [Offices](Offices.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Tutorial switch | On until first completion, then off by default | Player may override in Campaign. Demo always on and locked to Normal. |
| Demo roster | Dynamic world, 10–200 rivals, Shonen primary and Kodomo secondary | Fantasy, Mecha and Monster / Kaiju. Only Superhero is researchable as a topic. Per-chapter research enabled. Marketing disabled. |
| Starting building | Phase 3 uses one 12 × 12 floor. Campaign plans two 20 × 20 floors. | Tutorial starts with a free 6 × 6 corner office, door and workstation. Ordinary start has no rooms. No starting meeting room. |
| Stage gates | 1–15 linear, 16–18 checklist, 19–22 checklist | Require all mandatory objectives in a stage. Bind objectives by mission number. Optional furniture never blocks progression. |
| End conditions | Finish 22 missions, fail mandatory setup or reach 1990 | Unlock achievement only for completion. Bankruptcy is separate. |
| First two signings | Missions 9 and 11, up to 3 attempts | Guide the last attempt to 100 points. Intervene before a −100 walk-away. Require manual acceptance. |
| First publication gift | $11,000 once after Mission 10 | Unrestricted and separate from loans. Protect against reload duplication. |
| Superhero pitch | Next week, forced known genre and unknown topic | Pause for research room, equipped workstation and guaranteed Research 50 hire. Skip hiring delay. |
| Superhero project | 100 RP, $10,000, 2× RP generation | Deadline 2 weeks. Only this project receives the bonus. Start the four production weeks after unlocking the topic. |
| [First tutorial serialization](Game%20Modes%20and%20Tutorial.md#first-tutorial-serialization-invitation) | Mission 10 title only. Show the week after both Mission 14 and qualification. | Reserve the mangaka on qualification. Keep the opportunity through contract research during the tutorial. No repeat on reload. |
| Report objective | Reopen the latest report during Mission 15 | Earlier views do not count. Preserve early publication credit for Mission 17. |
| Company goals | 10,000 publisher fans, prestige 2, repay the starting loan, profitable month and relocation | Keep requirements reachable when overriding starts or progression. |
| Mission 16 | [monthly operating profit](Finances%20and%20Economy.md#monthly-operating-profit) above $0 | Use four weeks of manga sales less wages, mangaka installments, rent and marketing. Exclude financing, gifts and expansion costs. |
| Concurrent production | 2 editors and 2 active titles, at least one per-chapter series | Mission 21 includes research, signing and first publication. Credit tasks already completed. |

### Optional achievement thresholds

| Achievement | Target |
| --- | --- |
| Dominate | Biggest market share for 12 months in a row |
| Wealth | Reach $10M in total assets, including cash, at least once |
| Prestige | Reach prestige 5 |
| Prestigious manga | 5 finished series with overall quality 80+ |
| Prestigious mangaka | 5 signed mangaka at once with average skill 80+ |
| Award winner | Win any award ([Awards](Awards.md)) |
| Tutorial complete | Finish all 22 required tutorial missions |

## Employees and recruitment

Rules in [Employees](Employees.md) · [Editors](Editors.md) · [Marketing](Marketing.md) · [Research](Research.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Employee roles | Editing 7 skills, Marketing 3, Research 1 | All staff have all 11 ratings, each 1–100. One to three traits. Transfers preserve ratings and XP. |
| Ordinary candidates | Independent primary skill rolls by candidate tier | Outside the original department roll each skill from 1 to 20. Keep tier fixed on rehire. |
| Special hires | Three initial editor candidates, one tutorial researcher | Use scripted starting rules instead of ordinary rolls for these ratings. |
| Posting fee | $250 + $50 × requested count + highest selected tier surcharge | Pay once at submission. Zero matches possible. No refund or extra candidates. |
| Search range | 1 through current publisher prestige, inclusive | Allow exact tier. Recheck after relegation. Minimum skill and trait filters each require research. |
| Search delay | 1–2 game weeks | No delay for the guaranteed tutorial hire. |
| Candidate expiry | 12 consecutive months out of work | Start at creation for never-employed staff. Refresh that month, reset on rehire. Review performance at 500 employees. |
| Employee salary benchmark | $500 × (highest departmental average + overall level) ÷ 48 | Compare all three departments. Only an overall level increase triggers a raise check. Request the calculated amount only if higher than agreed pay. Round to cents once and pay the [agreed weekly salary](Employees.md#salary-and-raises), including paid leave. |
| [Refused raise](Employees.md#refused-raises) | 0.5% resignation chance per point below 100 relation, ×1.5 for Ambitious | Apply −10 relation first. Roll once per refusal. Employees who stay keep their pay and lose 10 target mood for eight weeks. 🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> Flag both high and low resignation rates for balancing. |
| Dismissal and counteroffer | Free dismissal. Counteroffers require employee relation above 50. | Poaching can trigger departure. Preserve employment dates. |
| Level limits | Overall level 1–30, skills 1–100 | Next skill and overall level each cost 10 × current value in their own XP. |
| Overall XP conversion | 10 departmental XP → 1 overall XP | Retain skill XP and remainders. Exclude genre expertise XP. |
| Age and retirement | Annual decline from 55. Retirement check 6 months before birthday. | Notice through age 70. Floor 1. Genre expertise exempt. Continue earning XP. |

### Ordinary hire ranges by tier

| Candidate tier | Each primary department skill | Starting overall level |
| ---: | ---: | ---: |
| 1 | 10–25 | 1–5 |
| 2 | 25–40 | 1–10 |
| 3 | 40–60 | 5–15 |
| 4 | 60–80 | 10–25 |
| 5 | 80–100 | 15–30 |

### Posting surcharges and example totals

| Maximum tier selected | Surcharge per posting | Total for 10 requested | Total for 50 requested |
| --- | ---: | ---: | ---: |
| 1 | $100 | $850 | $2,850 |
| 2 | $300 | $1,050 | $3,050 |
| 3 | $500 | $1,250 | $3,250 |
| 4 | $1,000 | $1,750 | $3,750 |
| 5 | $5,000 | $5,750 | $7,750 |

### Search limits

| Staff research completed | Maximum candidates per posting |
| --- | --- |
| None | 10 |
| Recruitment I | 20 |
| Recruitment II | 30 |
| Recruitment III | 50 |

### Salary averages

| Department | Skills included | Calculation |
| --- | --- | --- |
| [Editing](Editors.md#skills) | Scouting, Ideation, Encouragement, Scheduling, Mentoring, Morale and Management | Sum ÷ 7 |
| [Marketing](Marketing.md#marketers) | Creativity, Budgeting and Targeting | Sum ÷ 3 |
| [Research](Research.md#researchers) | Research | Research rating |

### Work slot unlocks

| Level | Unlock |
| --- | --- |
| 1 | 1 work slot |
| 5 | 2nd work slot |
| 15 | 3rd work slot |
| 25 | 4th work slot |
| 30 | Level cap |

### XP by task

| Work performed | Departmental skill | Base XP for testing |
| --- | --- | ---: |
| Present a pitch, even if declined | Scouting | 10 per pitch presented |
| Complete a chapter as its editor | Ideation, Encouragement and Scheduling | 5 each |
| Support an assigned mangaka during active production | Mentoring and Morale | 5 each per mangaka per active production week |
| Manage employees | Management | 2 per employee managed per week |
| Contribute research points to a project | Research | 1 base XP per 10 [credited RP](Research.md#final-contribution-and-xp), including fractions |
| Promote a chapter | Creativity, Budgeting and Targeting | 5 each × [campaign size multiplier](Marketing.md#marketers) |

### Yearly loss per skill

| Employee age | Annual loss per skill (playtesting values) |
| --- | --- |
| Under 55 | None |
| 55–59 | 0–1 point |
| 60–64 | 0–2 points |
| 65 and older | 1–3 points |

### Retirement chances

| Age on upcoming birthday | Annual retirement chance |
| --- | --- |
| Under 55 | 0% |
| 55–59 | 5% |
| 60–64 | 15% |
| 65–69 | 30% |
| 70 | 100% |

### Shared employee traits

| Trait | Effect |
| --- | --- |
| Loyal | Employee–publisher relation gains increase by 25% |
| Workaholic | One extra assignment without the overload penalty. The usual overall-level raise rule applies. More frequent requests are a future balance idea. |
| Ambitious | Grants +20% departmental skill XP, including its contribution to overall level. Genre XP stays separate. Multiply resignation chance by 1.5 after a refused raise. |
| Brings Lunch | Counts toward demand but avoids all penalties from a kitchen shortage |
| Eats at Desk | Counts toward demand but avoids all penalties from a dining hall shortage |
| Iron Bladder | Counts toward demand but avoids all penalties from a bathroom shortage |

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Productivity | 75% + 0.5 percentage points × actual mood | Player employees start at 0. Range 0–100. Move up to 5 points per weekly close except when essentials are missing. |
| First-year facilities | −10 target mood per missing kitchen or bathroom after trait exemptions | A functional room covers all employees. Defer dining hall checks until that room is available. |
| Full facility model | +3 stress, −1 relation and −10 target per unprotected shortage per week | Use final capacity once at weekly close. Matching traits prevent all three penalties. |
| Burnout | 100 stress triggers paid leave | Recover 20 weekly and return at 30 or below. Four paid weeks from 100 to 20. No work, XP, temporary assignment or repeated leave prompt. Preserve points and apply ordinary late sales. |
| Staff room stress relief | −2 stress per working employee at week end (6A · B, testing) | Require a functional room. Apply once per office with +5 target mood only in the full model. Clamp stress to 0–100. Suspend during burnout leave. 🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> [Check balance against shortages](Employees.md#stress). |

### Mood and productivity bands

| Mood | State | Productivity | Stress |
| --- | --- | --- | --- |
| 70 to 100 | Happy | 110–125% | −1 per week |
| 30 to below 70 | Content | 90% to below 110% | No change |
| Below 30 | Upset | 75% to below 90% | +1 per week |

### Weekly mood target adjustments

| Modifier | Mood |
| --- | --- |
| [Room essentials](Offices.md#shared-room-mood) | Incomplete room, missing water cooler or missing trash can forces actual and target mood to 0. A workroom requires a complete workstation. No offset or gradual decline. |
| [Occupied office tier](Offices.md#shared-room-mood) | Use the current building tier T, from 1 to 5. Recalculate on moving. Prestige changes alone have no effect. 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Check downsizing with retained equipment. |
| Shared room score | Start at 0. Points alone fill two independent categories. Each worker gets the same score before individual adjustments. Keep fractions. |
| Complete workstations | W = sum of 5 × the lowest level of each connected desk, computer and chair set. Include vacant sets. Partial sets give 0. Contribution = min(60, 60 × W ÷ (15 × T)). |
| Supplemental items | S = sum of 5 × each eligible item’s level, including desk accessories, plants, bookshelves, sofas, printers and water coolers. Count each once. Bins give 0. Contribution = min(40, 40 × S ÷ (10 × T)). |
| Item levels and targets | Levels 1–5 give 5, 10, 15, 20 or 25 points. Assume level 1 for unrated models in testing. Tier 1–5 workstation targets are 15, 30, 45, 60 and 75. Supplemental targets are 10, 20, 30, 40 and 50. No fixed counts beyond essentials. |
| First 3 windows in their room | +2 each, up to +6 |
| Office has a staff room | 0 in the first-year test, +5 in the full model |
| Each unmet office need after trait protection | -10 |
| Overloaded | -10 |
| Raise refused in the last 8 weeks | -10 |
| Traits | Set by each trait |

## Editors and pitches

Rules in [Editors](Editors.md) · [Employees](Employees.md) · [Publishers](Publishers.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Starting choices | 3 editors, each with four Editing skills at 10 and three at 30 | Cover all seven skills at 30. Two different skills each appear on two candidates. |
| Genre specialization | One [weighted specialty](#genre-demographics-and-roster-generation) and five other genres | Save the main genre for [rival assignment checks](Publishers.md#rival-series-simulation). Only its starting rating varies within a tier. The other five use the fixed tier value. See [Editors](Editors.md#starting-genre-expertise) for opening hires. |
| Pitch frequency | Once per editor each month, chance = free slots ÷ total slots | Clamp free slots to zero. Subtract each pending rival reservation once when finding free slots. No extra roll for a returning mangaka. |
| Returning salaried mangaka | Between series with stress below 20 | Priority over drawing from the available pool. |
| Pitch filters | Genre, topic, minimum skill and passion | Known-only research may force genre or topic independently. Fall back to the other eligible pool when empty. |
| Known genre and primary topic | 80% genre, 70% primary topic, independent | Keep the same rolls for every candidate idea. The first tutorial pitch and ordinary demo pitches require a known genre and all topics known. |
| [Secondary topic in pitches](Editors.md#pitches) | 30% chance after unlocking Secondary topic | Roll once per successful regular pitch. Keep the count fixed across ideas. Exclude the primary topic. |
| Known secondary topic | 70% when present | Independent of the primary topic. Keep the selected pool across ideas. The “Known topics only” filter overrides both topic rolls. |
| Deadlines | Each unknown topic 2 weeks, unknown genre 4 weeks | All start on acceptance. Both topics share the same deadline. Parallel research allowed. A [missed deadline](Contracts.md#missed-pitch-research-deadlines) drops the title under an existing salary or cancels a new agreement. |
| Effective Scouting | 70% Scouting + 30% matching expertise | Use unrounded score. Compare projected first-chapter quality. Present one best idea. |
| Pitch projection schedule | Monthly for all pitches (32–48 usable ticks, 480-point target) | Use for editor selection and rival checks on declined pitches. 🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> [Watch for overestimates](Editors.md#weighted-pitch-selection) on faster signed schedules. |
| Stress in pitch projections | Assume zero stress (A, testing) | Applies to [editor selection and rival evaluations](Editors.md#weighted-pitch-selection). Actual stress still affects eligibility and production. |
| Scouting uncertainty | Draw lower and upper endpoints independently | Always contain the true rating. Clamp to valid 0 or 1 minimum and 100 maximum. Prototype Top 50 displays exact current skills. |
| Editor loss | Manual pause or delegated reassignment | Preserve paused chapter progress. After more than one game week show a warning. No unsupported title produces work. |

### Candidate tiers and initial expertise

| Roll | Candidate tier | Chance | Main genre | Each other genre |
| --- | ---: | ---: | ---: | ---: |
| 1–40 | 1 | 40% | 10–15 | 5 |
| 41–70 | 2 | 30% | 15–30 | 10 |
| 71–88 | 3 | 18% | 30–50 | 15 |
| 89–97 | 4 | 9% | 50–70 | 20 |
| 98–100 | 5 | 3% | 70–90 | 25 |

### Ideas compared per successful pitch

| Effective Scouting | Ideas evaluated | With Talent Scout |
| --- | ---: | ---: |
| Below 20 | 1 | 3 |
| 20 to below 40 | 2 | 4 |
| 40 to below 60 | 3 | 5 |
| 60 to below 80 | 4 | 6 |
| 80–100 | 5 | 7 |

### Minimum quality for declined pitches

| Minimum projected first-chapter quality | Prestige 1 | Prestige 2 | Prestige 3 | Prestige 4 | Prestige 5 |
| --- | ---: | ---: | ---: | ---: | ---: |
| **A. Prototype** | 10 | 20 | 35 | 50 | 65 |
| C. Alternative for later testing | 20 | 35 | 50 | 65 | 80 |

### Scouting error per endpoint

| Effective Scouting | Maximum error per endpoint | Widest range for a true rating of 60 |
| --- | --- | --- |
| 90 or more | 0 | 60 |
| 80 to under 90 | 5 | 55–65 |
| 70 to under 80 | 10 | 50–70 |
| 60 to under 70 | 15 | 45–75 |
| 50 to under 60 | 20 | 40–80 |
| 40 to under 50 | 25 | 35–85 |
| 30 to under 40 | 30 | 30–90 |
| 20 to under 30 | 35 | 25–95 |
| 10 to under 20 | 40 | 20–100 |
| Under 10 | 45 | 15–100 |

### Editing skill effects

| Skill | What it does |
| --- | --- |
| Scouting | Supplies 70% of Effective Scouting for pitch selection and forecasts. Genre expertise supplies 30%. |
| Ideation | Each Inspiration tick restores 2 plus 0.05 per skill level. |
| Encouragement | Each Motivation tick restores 2 plus 0.05 per skill level. |
| Scheduling | At 50, normal work stress. Each level below adds 0.2 percentage points, each level above subtracts 0.4. The stress multiplier ranges from 1.10 at 0 to 0.80 at 100. |
| Mentoring | Increases [mangaka production skill XP](Mangaka.md#growth). The editor earns [support XP](Employees.md#task-based-skill-xp) each active week. |
| Morale | Reduces burnout and increases positive editor–mangaka relation gains by 0.5% per Morale point |
| Management | Develops through work with editors and mangaka. A [future delegation option](Ideas%20for%20Development.md#senior-editor-delegation) would use this skill to unlock more demanding responsibilities. |

### Editor traits

| Trait | Effect |
| --- | --- |
| Talent Scout | Evaluate two extra ideas for each successful regular pitch search. |
| Tough Love | Mangaka grow faster but get more stressed |
| Nurturer | Mangaka stress drops faster |
| Perfectionist | Higher quality, but chapters run late more often |
| Lone Wolf | Works better on one manga, worse when sharing a team |

### Editor genre expertise

| Setting | Prototype value | Other values to test |
| --- | ---: | --- |
| Editor genre XP cost multiplier | ×5 | ×1, ×2, ×10 |

Each publication awards **5 base editor genre XP** in its genre. Multiply player main-genre XP by 1.10 once (5 becomes 5.5 before other factors). The [cost multiplier](Employees.md#genre-expertise-xp) changes only the cost of the next expertise point. Higher values slow progress. XP per release, overall level, departmental skills and mangaka progression stay unchanged.

#### One year of weekly releases

One title in the same genre produces 48 releases × 5 base XP = 240 XP. Assume zero starting XP toward the next point, no interruptions and no XP modifiers.

| Starting expertise | ×1 | ×2 | ×5 (prototype) | ×10 |
| ---: | ---: | ---: | ---: | ---: |
| 10 | 24 | 18 | 14 | 12 |
| 40 | 45 | 42 | 41 | 40 |
| 70 | 73 | 71 | 70 | 70 |

### Editor overload

**Option C · progressive penalties for testing.** Use the [editor’s unprotected extra titles](Editors.md#editor-overload) as n.

| Setting | Prototype calculation |
| --- | --- |
| Production penalty per assigned title | min(50, 2.5 × n × (n + 1)) percentage points |
| Weekly stress added to the editor | n × (n + 3) ÷ 2 |
| Workload Planning reduction | Multiply both amounts by 1 − 0.10 × completed levels (0–5). Apply after the 50% overload penalty cap. |

Workaholic protects one extra player assignment. Beyond four unprotected titles, the production penalty stays capped while stress keeps rising. Apply stress once per editor per week, keeping fractions up to 100.

For the player’s editors, unprotected overload lowers the mood target by 10 and costs 1 employee–publisher relation point per week. Neither penalty scales with the number of extra titles or changes with Workload Planning.

### Overload outcomes before research

| Extra titles after allowance | Chapter production modifier on every assigned title | Added editor stress per week |
| ---: | ---: | ---: |
| 0 | 0% | 0 |
| 1 | −5% | +2 |
| 2 | −15% | +5 |
| 3 | −30% | +9 |
| 4 | −50% | +14 |
| 5 | −50% | +20 |

## Teams and delegation

Rules in [Teams](Teams.md) · [Editors](Editors.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Initial team | 1 manual team, founder off-map | No leadership or delegation in the tutorial prototype or demo. |
| Team creation | Manual grouping allowed in full game | Team count limit unset. Appointing a lead enables delegation. |
| Meeting rooms | 1 functional room per led editing team | Proposed, unconfirmed. Only the working lead loses 10% productivity while short and gains 2 stress once at weekly close if still short. |
| Delegation | 11 responsibilities and one separate vacancy auto-hiring switch per team | Keep selections on the team. [Open them on appointment](Teams.md#membership-and-appointments). Assignment and vacancy auto-hiring remain independent. |
| [Lead availability](Teams.md#senior-editor-availability) | 20A · A. Manual control while the lead is unavailable | Resume saved choices on return. On permanent departure keep the room and settings for a replacement. |
| Vacancy handling | With delegated assignment, reassign to open slots, then auto-hire if enabled | Otherwise notify the player without pausing. Suppress duplicate hiring. Show remaining vacancies. Manual assignment uses the paused menu. |

### Delegation switches for the full game

| Area | Responsibilities |
| --- | --- |
| Scouting | Set scouting preferences. Accept or reject pitches. |
| Contracts | Negotiate and sign contracts. Renew contracts. |
| Series | Select story arcs. Handle manga-related events. Cancel ongoing manga. |
| Staffing | Assign editors to manga. Manage workloads. Hire editors. Fire editors. |

## Mangaka

Rules in [Mangaka](Mangaka.md) · [Chapter Quality](Chapter%20Quality.md) · [Relationships](Relationships.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Generation age | 18–35 | Use the same generation rules for replacements. Annual skill decline follows employee age bands. |
| [Mangaka tier percentages](Mangaka.md#generation-tiers) | 1A · B. Amateur 50%, Semi-Pro 30%, Professional 14%, Veteran 5%, Super Elite 1% | Five nonnegative whole percentages totaling 100. Roll once per random mangaka, independent of difficulty and publisher prestige. See the linked Medium balancing flag for options A and C. |
| Six skills | Story, Art, Characters, Dialogue, Paneling, Worldbuilding | Range 0–100. Choose both genres and assign tags before rolling skill values by tier. |
| [Passion tags](Mangaka.md#skills-and-passions) | One Burning Passion, one Passion, two Neutral, one Dislike, one Hate | Skill XP adjustments +25%, +15%, 0%, −15%, −25% respectively. Reserve Dislike and Hate for the preferred genre’s two minor skills. See [preference rules](#eligible-preference-genres). |
| Preferred genre alignment | Burning Passion on either main skill (50/50). Passion on the other main skill (60%) or a secondary skill (40%). | Split the secondary chance equally. Leave the other two main or secondary skills neutral. |
| Potential caps | 100, 90, 80, 70, 60 by tag in the same order | Draw a hidden cap from the starting skill up to the applicable maximum. Existing caps constrain growth. |
| Preferred prestige | Highest current skill, bands below | Alternative C uses the mean of the top three. Keep separate from contract asking tier. |
| Trait count | 1 / 2 / 3 traits at 50% / 35% / 15% | Exclude opposites. Only one learning trait. Apply its multiplier last, once. |
| Skill XP cost | max(10, 10 × current skill) | 0→1 and 1→2 each cost 10. Preserve fractional XP. Age decline stops at 1, initial zeros remain possible. |
| Mentoring | +3% per 10 points above 50 | Apply to individual production skill XP with passion, preference and collaboration. |
| [Starting genre expertise](Mangaka.md#starting-genre-expertise) | 1B · A. [Levels by tier and preference](#mangaka-starting-genre-levels) | Use inclusive integer ranges for all six genres. Roll four neutral genres independently. See the linked Medium balancing flag for early production and stress. |
| Genre progression | Zero XP toward the next level in each genre. Maximum level 100. | Next level costs current level ×1. Keep ×2 and ×10 as slower options. Carry surplus XP. Apply to player and rival releases. |
| Genre production | +0.15 percentage points per level | Use expertise before the chapter’s XP. Adjust stress generated by ×(1 − 0.0015 × level). Recovery unchanged. |
| [Preferred and disliked genres](Mangaka.md#genre-preference-generation) | 1 preferred, 1 disliked, 4 neutral | Assign [weighted preferences](#genre-demographics-and-roster-generation), then draw the disliked genre uniformly from the remaining five. Preference affects production skill XP and Inspiration. Genre XP stays unchanged. |
| Moods | Inspiration and Motivation 0–100. Creativity fixed at 50, inactive. | Signing uses stress and recent results. 50 each is a test fixture. No automatic reset per title. |
| Stress | 0–100. At 100, finish the week and resolve any completed release. Pause from next week until stress is 30 or less. | Resolve work per tick or downtime once per week. Preserve fractional stress. Salary continues between series. Resume pitch priority below 20. |
| Career | Temporary illness retains the agreement | Use the employee aging table on each skill. |
| [Mangaka retirement](Mangaka.md#retirement-and-replacement) | [Shared chances](#retirement-chances) by age, 55–59 at 5%, 60–64 at 15%, 65–69 at 30%, 70 at 100% | Check once on each birthday from 55. Once confirmed, block new agreements and renewals. Wait for actual contract end before retirement and replacement. |
| Legend selection | Top 3 titles by copies each decade | One status per distinct mangaka. No replacement for duplicate winners. +15 launch popularity and ×10 pay. |

### Starting skill ranges

| Generation tier | Burning Passion | Passion | Neutral (each) | Dislike | Hate |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 20 | 15 | 10 | 5 | 0 |
| 2 | 30–40 | 20–30 | 10–20 | 5 | 0 |
| 3 | 50–60 | 40–50 | 30–40 | 10–20 | 0–10 |
| 4 | 70–80 | 60–70 | 40–50 | 30–40 | 20–30 |
| 5 | 80–90 | 70–80 | 60–70 | 50–60 | 40–50 |

### Mangaka starting genre levels

| Generation tier | Preferred | Neutral (each) | Disliked |
| --- | ---: | ---: | ---: |
| 1 · Amateur | 1 | 1 | 1 |
| 2 · Semi-Pro | 5–10 | 1–3 | 1 |
| 3 · Professional | 15–25 | 3–8 | 1–3 |
| 4 · Veteran | 30–45 | 8–15 | 3–5 |
| 5 · Super Elite | 50–70 | 15–25 | 5–10 |

### Preferred publisher prestige

| Best current skill | Preferred prestige |
| --- | ---: |
| 0–20 | 1 |
| 21–40 | 2 |
| 41–60 | 3 |
| 61–80 | 4 |
| 81–100 | 5 |

### Eligible preference genres

| Choice | Prototype rule |
| --- | --- |
| Preferred genre | [Audience-weighted allocation](#genre-demographics-and-roster-generation) by default. One in six in the original test fixtures. |
| Disliked genre | 1 in 5 for each remaining genre, 0 for the preferred genre |
| Protected skills | Both main and both secondary skills of the preferred genre, including skills shared with the disliked genre |
| Hate and Dislike | Of the two minor skills, give Hate to the higher-weight skill in the disliked genre. Give Dislike to the other. Break ties 50/50. |

### Skill XP by preference

| Genre preference | Production skill XP |
| --- | ---: |
| Preferred | +15% |
| Neutral | 0% |
| Disliked | −15% |

### Mangaka genre XP on publication

Multiply these base awards by 1.10 for the player’s main genre only. Keep fractional progress and apply the other XP factors once.

| Release | Base genre XP | Chapters per uninterrupted year |
| --- | ---: | ---: |
| Weekly | 5 | 48 |
| Every two weeks | 10 | 24 |
| Monthly | 20 | 12 |
| One-shot | 30 once on publication | — |

### Genre production options

| Level | A — active, 0.15 × L | B — 0.2 × (L − 50) | C — 0.3 × (L − 50) |
| ---: | ---: | ---: | ---: |
| 1 | +0.15% | −9.8% | −14.7% |
| 25 | +3.75% | −5% | −7.5% |
| 50 | +7.5% | 0% | 0% |
| 75 | +11.25% | +5% | +7.5% |
| 100 | +15% | +10% | +15% |

### Mangaka traits and mutually exclusive effects

| Trait | Effect | Opposite | Effect |
| --- | --- | --- | --- |
| Gifted | 1.25× all XP gains | Slow Learner | 0.75× all XP gains |
| Prodigy | 2× all XP gains | Slow Learner | 0.75× all XP gains |
| Iron Will | −25% stress gain | Volatile | +25% stress gain |
| Perfectionist | +10% chapter points, +25% stress gain | Slapdash | −10% chapter points, −25% stress gain |
| Trend Chaser | Inspiration rises faster in the trending genre | Contrarian | Inspiration rises slower in the trending genre |
| Loyal | Mangaka–publisher relation gains increase by 25%. Requests 90–110% of projected duration | Fickle | Mangaka–publisher relation gains decrease by 25%. Requests 30–100% of projected duration |
| Diva | More motivation from pay | Humble | Less motivation from pay |
| Crowd Pleaser | +10 [starting popularity](Manga.md#popularity) for each new manga | — | — |
| Versatile | Disliked-genre penalty halved | Picky | Disliked-genre penalty doubled |
| Ambitious | Prefers shorter contracts to renegotiate sooner | — | — |

### Stress during production

| Activity | Points | Motivation | Inspiration | Stress |
| --- | ---: | ---: | ---: | ---: |
| Production | Current tick | −1 | −1 | +1 before modifiers |
| Motivation | 0 | +2 + 0.05 × Encouragement | 0 | 0 |
| Inspiration | 0 | 0 | +2 + 0.05 × Ideation | 0 |
| Stress relief | 0 | 0 | 0 | −2 |

### Recovery and working pace

| Editor level | Usable ticks per week |
| --- | ---: |
| 1–5 | 8 |
| 6–11 | 9 |
| 12–17 | 10 |
| 18–23 | 11 |
| 24–30 | 12 |

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> Compare sustained chapter quality, stress and mood recovery at each editor threshold with the same seed and mangaka. Check that split schedules offer meaningful choices and that a weak start is recoverable. See the [prototype test plan](Prototype.md#mangaka-moods-and-stress).

| Preset | Production | Motivation | Inspiration | Stress recovery | Access |
| --- | ---: | ---: | ---: | ---: | --- |
| Full Production | 100% | 0% | 0% | 0% | Starting |
| Encouragement | 80% | 20% | 0% | 0% | Research |
| Ideation | 80% | 0% | 20% | 0% | Research |
| Balanced | 70% | 10% | 10% | 10% | Research |
| Take It Easy | 80% | 0% | 0% | 20% | Research |
| Creative Recovery | 60% | 20% | 20% | 0% | Research |
| Relaxed Production | 60% | 0% | 0% | 40% | Research |
| Break | 0% | 0% | 0% | 100% | Starting |

**1C · Option A — weekly rounding.** Multiply each share by the usable ticks, round down, then give the remaining ticks to the largest fractional remainders. Start fresh every week, including after a preset change. Carry no fractions or activity debt between weeks. For example, Balanced at eight ticks yields five production ticks and one of each recovery type. Use table order for the comparison when tied.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> Check rounding at every budget from 8 to 12. At eight ticks Creative Recovery gives 4.8, 1.6 and 1.6 before rounding. Check for persistent bias when Motivation and Inspiration tie for the last tick.

**Work and recovery.** After scoring each production tick, spend 1 Inspiration and 1 Motivation and add 1 base stress. An Inspiration tick adds `2 + 0.05 × Ideation`. A Motivation tick adds `2 + 0.05 × Encouragement`. A stress recovery tick removes 2 stress. Each recovery tick affects only its own value and adds no points. Retain fractional changes, clamping each value to 0–100 after the tick.

Apply Scheduling, mangaka genre expertise, traits, health research and difficulty only to work stress. Each week locks the editor budget and preset on the first clock tick. Spend the budget on consecutive ticks starting at tick 1. A title with 8 usable ticks finishes at tick 8 and skips ticks 9–12. Spend production first, then Motivation, Inspiration and stress relief. A new preset or editor takes effect next week. The same sequence runs during fast-forward.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Work costs and recovery.** Test 8–12 ticks for every schedule. At 10 ticks, Balanced spends seven on work and one per recovery type. With both support skills at 60 and neutral stress modifiers, the net change is −2 to each mood and +5 stress before clamping. Check whether frequent burnout or mood depletion makes sustained production impractical, especially for monthly titles. Compare against the previous weekly base stress of 3, 1 or 0.25 by schedule and 5 base mood recovery.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Timing alternative.** Keep live per-tick effects for testing. Compare with a single week-end update using opening values if depletion is too punitive. Skipping time still processes every remaining tick under the current rule.

| Recovery activity | Chapter production | Weekly stress change (test values) |
| --- | ---: | ---: |
| Between series | 0% | −5 |
| Voluntary Break | 0% | −2 per usable tick (−16 to −24) |
| Illness or writer’s block | 0% | −10 once per paused week |
| Forced burnout hiatus | 0% | −7 |

### Decade rewards by placement

| Ranks held by one publisher | Publisher fans | Direct prestige points |
| --- | ---: | ---: |
| 1 | +15% | +250 |
| 2 | +10% | +150 |
| 3 | +5% | +100 |
| 1, 2 | +20% | +325 |
| 1, 3 | +17.5% | +300 |
| 2, 3 | +12.5% | +200 |
| 1, 2, 3 | +22.5% | +375 |

Group winning titles by publisher. Apply the largest reward in full and 50% of each additional placement. Add the percentages before applying the fan gain. Grant prestige once.

## Relationships

Rules in [Relationships](Relationships.md) · [Employees](Employees.md) · [Contracts](Contracts.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Relation limits | 0–100, retain fractions | Initialize once. Preserve on renewal. Clamp each change and [store only positive scores](Relationships.md#score-storage). Modifiers affect gains only. |
| First signing | A pitch alone establishes no relation | At zero, signing new work gives +30. A positive score gives +10. Apply once even under an existing salary. |
| Staff counteroffers | Strictly above 50 | At 50 or below, an accepted poaching offer cannot be countered. |
| Collaboration XP | Both partners ×(1 + 0.002 × relation) | Only work together qualifies. B changes XP by (0.4 × relation − 10)%. C changes it by (0.005 × relation²)%. |
| Renewals | Apply the current band once per offer | Skip for first signing and automatic Conclusion adjustment. A competitive counterbid is separate. |

### Starting relation scores

| Relation | Minimum | Starting score | Maximum |
| --- | ---: | ---: | ---: |
| Employee–publisher relation | 0 | 50 | 100 |
| Mangaka–publisher relation | 0 | 0 before the first signing | 100 |
| Editor–mangaka relation | 0 | 0 | 100 |

### Employee and publisher changes

| Trigger | Change |
| --- | ---: |
| Each month employed | +1 |
| Approve a requested raise | +5 |
| Give a voluntary raise | +3 |
| Refuse a requested raise | −10 |
| Each unmet office need per week after trait protection | −1 |
| Each week overloaded | −1 |
| Employee enters burnout | −5 |

### Mangaka and publisher changes

| Trigger | Change |
| --- | ---: |
| Commit to a new manga with no prior signing or a current score of 0 | +30 |
| Commit to a new manga with a positive score | +10 |
| Decline a pitch from a mangaka previously signed by this publisher | −10, minimum 0 |
| Successfully complete a contract | +5 |
| Renew a contract | +3 |
| Sign above the asking price | +1 per full 5% above the ask, up to +10 before modifiers |
| Grant a requested break | +5 |
| Win a mangaka award | +10 |
| Refuse a requested break | −10 |
| Negotiation reaches −100 acceptance | −10 |
| Publisher breaks an active contract | −30 |
| Publisher cancels a serialized manga before its Conclusion arc starts | Additional −20 |
| Allow the contract to expire normally | 0 |

### Editor and mangaka changes

| Trigger | Change |
| --- | ---: |
| Begin a new manga together | +2 |
| Publish a chapter together | +0.25 |
| That chapter scores at least 80 | Additional +0.25 |
| Successfully complete a story arc | +3 |
| Successfully complete a manga | +10 |
| Win an award together | +5 |
| [Miss a scheduled publication](Relationships.md#missed-publication-deadlines), including approved delays | −2 per missed slot |
| Mangaka enters burnout | −5 |
| Publisher cancels the manga | −10 |

### Positive relation modifiers

| Trait or skill | Applies to | Effect |
| --- | --- | --- |
| Loyal | Employee–publisher or mangaka–publisher relation | +25% to gains |
| Fickle | Mangaka–publisher relation | −25% to gains |
| Editor Morale | Editor–mangaka relation | +0.5% to gains per Morale point |

### Renewal acceptance points

| Relation | Acceptance change |
| --- | ---: |
| 0 | Automatic refusal |
| Above 0 to under 10 | −40 |
| 10 to under 20 | −25 |
| 20 to under 30 | −10 |
| 30 to under 50 | 0 |
| 50 to under 70 | +5 |
| 70 to under 90 | +10 |
| 90 to 100 | +15 |

## Contracts and bidding

Rules in [Contracts](Contracts.md) · [Editors](Editors.md) · [Manga](Manga.md) · [Mangaka](Mangaka.md) · [Relationships](Relationships.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Annual base compensation | Mean of six mangaka skills × $1,000 | Price a chapter by annual releases. Apply discounts and difficulty once. Legend rate ×10. |
| Contract access | One-shot initially | Research unlocks chapter, salary, arc and whole-title deals. One arc or one title per agreement. |
| Payment timing | Weekly installments | One-shot over 4 production weeks. Chapter rate over 1, 2 or 4 weeks. Arc total over production weeks. Salary divided by 48 annually or 4 monthly. Carry rounding differences. |
| Postponement | Pause unpaid production installments | Salary continues. No duplicate delivery payment. Keep the contract active through illness. |
| One-shot catalog | Quality ≥60 or [top 25% by copies sold](Sales.md#monthly-one-shot-sales-cutoff) across all releases in the publication month | Round the cutoff position up and include all ties. Keep qualifying entries permanently, even before contract research. Check availability, positive relation, prior signing and unlocked terms when making a player approach. |
| [Serialization invitation](Contracts.md#one-shot-catalog-and-serialization) | 17A · A. Quality 60+ prompts the week after publication. Sales-only qualifiers prompt the week after month close. See the [tutorial hold](Contracts.md#tutorial-serialization-hold) | Up to 3 direct offers. Decline or terminal failure triggers 4 full weeks off, then weekly bidding only. |
| [Serialization research window](Contracts.md#serialization-research-window) | 2 game weeks from an ordinary invitation if Per chapter contracts is locked | Include the last research step. Completion enables **Negotiate now** immediately. Expiry returns the mangaka to the market without a break. |
| Asking tier | Floor the mean of personal fan tier and last title quality tier | Debut tier 1. Draw primary once. Other listed preference becomes secondary. Keep choices through revisions. |
| Requested duration | Uniform 70–130% of remaining projected chapters or weeks | Replace bounds with matching traits. Average multiple lower and upper bounds separately. Round up, minimum 1. Hidden target never caps offers. |
| Contract price | Standard price and applicable studio and contract modifiers | The editor has no effect on pay or terms. |
| Opening offer | Show the exact requested type, pay and applicable duration | Prefill the request. Keep the editable counteroffer separate. Preserve hidden story length and the private duration roll. |
| Adjusted ask | Original total ask × offered length ÷ requested length | For chapters and salary. Fixed scope retains its ask. |
| Duration penalty | 25 × absolute length difference ÷ requested length | Equivalent to 0.25 points per 1% deviation. Symmetric. Fixed scope exempt. |
| Pay points | 200 × offer ÷ adjusted ask − 100 | Subtract type, length and attempt penalties. Add applicable renewal or competitive adjustments. Minimum −100. No upper score cap. |
| Direct negotiation | 3 offers, −15 per previous submission | Recompute every attempt. Third offer requires 100. Tutorial exceptions apply. Preserve unrounded scores. |
| Early cancellation | Publisher only. 20% of unpaid contract value. | Whole-title liability limited to the current arc. −30 relation and another −20 before a serialized Conclusion. No fee at normal expiry. |
| Salary and chapter expiry | Discontinue immediately if not renewed | Discard incomplete chapter. At a Conclusion boundary choose to continue or discontinue. Extend automatically only inside an unfinished Conclusion. |
| Raises | None | Mangaka pay is set only at signing or renewal and stays fixed for the contract. |
| Direct recruitment | Prior signing and relation above 0 with an available mangaka | Top 50 and catalog included. Incoming pitches exempt. No contract with another publisher. |
| [Advance offers](Contracts.md#weekly-acceptance-check) | Final 10% of fixed terms or start of a whole-title Conclusion | Reserve future work only. Current publisher may counter regardless of relation. Resolve the final available round before expiry. Recheck the winner at actual expiry. Failed activation releases the reservation and eligible mangaka immediately. 🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> Compare signing and break rates for 1–3 available rounds. |
| Weekly bidding | Up to 3 weeks, one submission per bidder each week | Only the highest score rolls. Threshold 70. Ties use highest relation then a saved uniform draw. Never sum the offers. |
| Unsuccessful bidding | 4-week recruitment break after a contest with no winner | An empty interest check causes no break. Return reserved slots on loss. |
| Rival interest | 10% × asking tier + 5% × publisher prestige | One check per eligible rival. Requires prestige, budget and free editor slot. No extra roll for multiple qualifications. |
| Rival opening target | Uniform from 0.75 × best Scouting through 100 | Use the exact ask for pricing. Score actual terms. Weekly raises use the initial bid as the base. |

### Contract pricing and scope

| Type | Agreed at signing | Pay | Ends |
| --- | --- | --- | --- |
| One-shot | One chapter on a fixed [one-month schedule](Contracts.md#one-shot-timing) | 2× the monthly per-chapter fee | On publication, including any postponement |
| Per chapter | Fee and chapter count | Annual value ÷ scheduled releases per year | At the agreed count, subject to the Conclusion adjustment |
| Per arc | One story arc with a locked chapter count | [95% of the standard rate](Contracts.md#per-arc-compensation), spread over the arc | At the arc boundary. Negotiate again for each new arc. |
| Per time period | A salary and a term based on the release schedule | Yearly value × contracted weeks ÷ 48 | At the agreed end date, with automatic coverage for an unfinished Conclusion already underway |
| Per completed manga | One title only | 10% off the per-chapter fee, spread over each chapter cycle | When that title ends. A second title requires a separate agreement. |

### Asking tiers and preference weights

| Asking tier | Mangaka fans | Last manga quality | Primary preference roll |
| --- | --- | --- | --- |
| 1 | Under 1,000 | Under 30 | 70% one-shot, 30% per chapter |
| 2 | 1,000–9,999 | 30 to 49 | 70% per chapter, 30% per time period |
| 3 | 10,000–49,999 | 50 to 64 | 70% per time period, 30% per chapter |
| 4 | 50,000–199,999 | 65 to 79 | 70% per arc, 30% per time period |
| 5 | 200,000+ | 80 or higher | 70% per completed manga, 30% per arc |

### Trait overrides for requested length

| Trait | Minimum | Maximum | Requested duration |
| --- | ---: | ---: | ---: |
| No matching trait | 0.70 | 1.30 | 70–130% |
| Loyal | 0.90 | 1.10 | 90–110% |
| Fickle | 0.30 | 1.00 | 30–100% |
| Ambitious | 0.10 | 0.70 | 10–70% |

### Type penalties

| Offered type | Penalty | Score at the asking price | Pay needed for 100 |
| --- | ---: | ---: | ---: |
| Primary | 0 | 100 | 100% of ask |
| Secondary | 25 | 75 | 112.5% of ask |
| Other eligible type | 65 | 35 | 132.5% of ask |

### Direct offer outcomes

| Direct negotiation score | Offers 1 and 2 | Offer 3 |
| --- | --- | --- |
| −100 | End negotiations immediately and reduce the mangaka–publisher relation by 10 | Same |
| Above −100 through 0 | Reject this offer. Allow another offer. | Decline and close negotiations |
| Above 0 and below 100 | Roll once using the score as the percentage chance of acceptance. On failure, allow another offer. | Decline and close negotiations without a roll |
| 100 or higher | Sign immediately | Sign immediately |

### Competitive prestige adjustment

| Publisher compared with preferred tier | AI can enter | Points |
| --- | --- | ---: |
| Below | No | −20 for an eligible player |
| Equal | Yes | 0 |
| Above by any amount | Yes | +20 |

### Rival spending by style

| Publisher style | Week 2 | Week 3 | Example with a $20,000 opening bid |
| --- | ---: | ---: | --- |
| Safe | +5% | +10% | $20,000 → $21,000 → $22,000 |
| Niche | +10% | +20% | $20,000 → $22,000 → $24,000 |
| Trend Chaser | +15% | +30% | $20,000 → $23,000 → $26,000 |
| Talent Hunter | +20% | +40% | $20,000 → $24,000 → $28,000 |

### Weekly acceptance bands

| Leading score | Chance to sign |
| --- | ---: |
| Below 70 | Ineligible |
| 70 to under 80 | 30% |
| 80 to under 90 | 40% |
| 90 to under 100 | 50% |
| 100 or higher | 100%. The highest-scoring bid signs without a roll. |

### Rival recruitment eligibility

| Qualification | Test |
| --- | --- |
| Established mangaka | The mangaka’s [asking tier](Contracts.md#what-the-mangaka-requests) is 4 or 5. |
| Bestselling title | At least one of their titles ranks 1–10 in Japan by [calendar-year copies sold to date](Sales.md#top-50-rankings), regardless of the player’s selected sort. |
| Recent award | The mangaka or their work won a [qualifying December award](Awards.md#recruitment-eligibility). This qualifies the mangaka from January through June of the following year only. |

## Manga and popularity

Rules in [Manga](Manga.md) · [Contracts](Contracts.md) · [Awards](Awards.md) · [Marketing](Marketing.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Title setup | 1 genre, 1 primary topic, optional secondary after research | Lock tags at creation. Ecchi / Erotic only in Seinen, Josei and Gekiga. Use the topic grids under Story arcs. |
| Story length | Roll once on first pitch acceptance | Uniform 1–1,000 bracket roll then uniform integer in the selected band. Keep the result private across renewals, saves and linked serialization. |
| Ending notice | First completed Beginning or regular arc at or beyond ceil(90% × target) | Finish the current arc even if it exceeds the target. Replace the next proposals with the notice. |
| Conclusion | Fixed floor(10% × original target), minimum 1 chapter | No frequency scaling. Alternative C rolls once from ceil(5%) to floor(10%). Never offer on cancellation. |
| Status | Ongoing, Completed, Canceled or Discontinued | Only Ongoing can resume. A pause is temporary. Mark one-shots complete at release. |
| Paused manga warning | More than 1 uninterrupted game week | Blinking red indicator and count. Include delegated titles. Clear on resume or closure. |
| Quality histories | Running arithmetic means per arc and title | Weight each published chapter equally. Save each final overall score even after closure. |
| Launch popularity | Personal fan bands below, Legend +15, Crowd Pleaser +10, launch campaign once | Clamp 0–100. Preserve fractional changes. Never rebase when personal fans change. |
| Expectation benchmark | Last 3 completed arcs at 50% / 30% / 20% | Normalize missing weights. Skip on first arc. Compare the current arc’s running quality. |
| Tolerance and adjustment | ±5 quality points, 5% per point beyond, capped at ±150% | Multiply by absolute base change, using 0.5 if zero. Add to signed base. |
| Per-release limit | ±5 after schedule adjustment | Above 90, scale gains by (100 − popularity) ÷ 10. Losses unaffected. Round gains at 99.95 up to 100. Award gains bypass cap and slowdown. |

### Genre target audiences

These are the targets for published titles. See [roster generation](#genre-demographics-and-roster-generation) for the separate staffing trial.

| Genre | Target audience |
| --- | --- |
| Kodomo | Male and female children |
| Shonen | Male children and male teens |
| Shojo | Female children and female teens |
| Seinen | Male teens and male adults |
| Josei | Female teens and female adults |
| Gekiga | Male and female adults and elderly readers |

### Hidden length distribution

| Roll | Desired chapters | Chance |
| --- | --- | ---: |
| 1–150 | 10–24 | 15% |
| 151–400 | 25–49 | 25% |
| 401–650 | 50–99 | 25% |
| 651–800 | 100–149 | 15% |
| 801–900 | 150–199 | 10% |
| 901–960 | 200–299 | 6% |
| 961–990 | 300–499 | 3% |
| 991–999 | 500–999 | 0.9% |
| 1000 | 1000–1500 | 0.1% |
| Total | | 100% |

### Initial popularity

| Personal fans | Base popularity |
| --- | ---: |
| 0–999 | 0 |
| 1,000–9,999 | 5 |
| 10,000–49,999 | 10 |
| 50,000–199,999 | 15 |
| 200,000+ | 20 |

### Base popularity curve by running arc quality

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

Apply the reader expectation adjustment, then prevent a negative quality-driven result for amateurs and for Q above D. This protection leaves unrelated events, inactivity, awards and [prestige scoring](Prestige%20and%20Progression.md#release-scoring) unchanged. This applies to popularity only. [Series losses](Fans.md#series-fan-losses) have different floors, including one for amateurs.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Popularity thresholds.** Test each boundary and the same unrounded average just above it. Compare amateur retention and growth by release schedule. Check a weak chapter after a strong arc as well as the first arc.

### Frequency multiplier for gains and losses

| Schedule | Multiplier |
| --- | ---: |
| Weekly | ×1 |
| Every two weeks | ×1.5 |
| Monthly | ×3 |

## Story arcs

Rules in [Story Arcs](Story%20Arcs.md) · [Manga](Manga.md) · [Research](Research.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Opening and regular arcs | Beginning 5–10 weekly chapters. Offer 3 distinct regular proposals using [joint genre expertise weights](#arc-proposal-weights). | Six base arcs, two unlockable genre arcs per genre. A short contract never shortens a planned arc. |
| Length scaling | Weekly 100%, every two weeks 75%, monthly 50% | Scale endpoints then round halves up. Conclusion length comes from its notice. |
| Ideal length | Rounded midpoint ± rounded 20% of endpoint spread | 19B · A. Multiply fit by 1 − 0.01 × chapters outside the band before repetition. Recalculate the band after scaling. 🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> [Check combined penalties](Story%20Arcs.md#applying-penalties) on long and repeated arcs. |
| Fit ingredients | Genre–topic, arc–topic and genre–arc | Good +1, neutral 0, Poor −1. Genre arcs always score +1 for genre–arc. N/A excludes a combination. |
| Two topics | Sum the two ratings for each topic comparison | Only +2 scores Good and −2 scores Poor. Others neutral. |
| Beginning, one-shot and Conclusion | Both arc ratings zero. Topic fit 86%, 80% or 73%. | 19C · A. All three skip length and repetition penalties. No one-shot arc reward. |
| Repetition | Count intervening arcs, compound consecutive repeats | Apply to new arc fit before locking production. One intervening arc gives a flat penalty. |

### Arc proposal weights

[19A · Joint genre expertise](Story%20Arcs.md#choosing-the-next-arc). Use the unrounded mean of the mangaka’s and assigned editor’s expertise in this manga’s genre. A mangaka at 90 and an editor at 60 give 75. Recalculate only when creating a new proposal set. Use unmodified fit. Interpolate between adjacent columns and normalize the remaining weights after each draw. Draw without replacement within one offer. Retain repeated types from earlier arcs. Require enough positive weights for three distinct choices. Scouting affects the display only.

| Unmodified fit | Joint expertise 0 | Joint expertise 50 | Joint expertise 100 |
| --- | ---: | ---: | ---: |
| 100% | ×1 | ×1.5 | ×2 |
| 93% | ×1 | ×1.375 | ×1.75 |
| 86% | ×1 | ×1.25 | ×1.5 |
| 80% | ×1 | ×1 | ×1 |
| 73% | ×1 | ×0.875 | ×0.75 |
| 66% | ×1 | ×0.75 | ×0.5 |
| 60% | ×1 | ×0.625 | ×0.25 |

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Arc variety.** At joint expertise 75, a 93% fit has weight 1.5625. Compare suggestion diversity at 0, 50 and 100 and verify no reroll when replacing the editor after a draw.

### Weekly base arc lengths

| Base arc | Chapters (placeholder) | Best length | No penalty |
| --- | --- | --- | --- |
| Confession | 5 to 10 | 8 | 7 to 9 |
| Training | 11 to 21 | 16 | 14 to 18 |
| Rescue | 22 to 32 | 27 | 25 to 29 |
| Mystery / Case | 33 to 47 | 40 | 37 to 43 |
| Tournament | 48 to 69 | 59 | 55 to 63 |
| War | 70 to 100 | 85 | 79 to 91 |

### Genre arc lengths and order

| Genre | Arc | What happens | Chapters | Best | No penalty |
| --- | --- | --- | --- | --- | --- |
| Kodomo | Lesson Story | A small mistake teaches the hero something | 5 to 11 | 8 | 7 to 9 |
| Kodomo | Treasure Hunt | Friends follow clues to a prize | 11 to 21 | 16 | 14 to 18 |
| Shonen | Power Awakening | The hero unlocks a new ability | 5 to 11 | 8 | 7 to 9 |
| Shonen | Rival Showdown | A long rivalry comes to a head | 11 to 21 | 16 | 14 to 18 |
| Shojo | School Festival | An event throws the cast together | 5 to 11 | 8 | 7 to 9 |
| Shojo | Love Triangle | A second suitor forces a choice | 16 to 30 | 23 | 20 to 26 |
| Seinen | Career Climb | The hero fights to rise at work | 20 to 40 | 30 | 26 to 34 |
| Seinen | Conspiracy | A cover-up unravels layer by layer | 30 to 50 | 40 | 36 to 44 |
| Josei | Fresh Start | Life is rebuilt after a breakup or move | 10 to 20 | 15 | 13 to 17 |
| Josei | Work and Family | Duties at home and work collide | 16 to 30 | 23 | 20 to 26 |
| Gekiga | Fall from Grace | A bad choice costs the hero everything | 16 to 30 | 23 | 20 to 26 |
| Gekiga | Revenge | A wrong is repaid at great cost | 30 to 50 | 40 | 36 to 44 |

### Repetition penalties

| Different arcs in between | Base arc penalty | Genre arc penalty |
| --- | --- | --- |
| None (back to back) | 30%, compounding with each further repeat | 50%, compounding with each further repeat |
| One | 15% | 25% |
| Two or more | None | None |

### Combined score to fit

| Total | Arc fit |
| --- | --- |
| +3 | 100% |
| +2 | 93% |
| +1 | 86% |
| 0 | 80% |
| -1 | 73% |
| -2 | 66% |
| -3 | 60% |

The five compatibility tables are advanced data settings. The planned [New Game controls](#compatibility-tables) support manual edits and [hidden random results](#hidden-random-results). A dash means neutral. Keep N/A combinations unavailable. Changing a rating affects future fit calculations. Preserve the fit already locked for a running arc.

### Genre by topic

| Topic | Kodomo | Shonen | Shojo | Seinen | Josei | Gekiga |
| --- | --- | --- | --- | --- | --- | --- |
| Detective | - | Poor | Poor | Good | - | Good |
| Drama | Poor | Poor | - | - | Good | Good |
| Ecchi / Erotic | N/A | N/A | N/A | Good | - | Poor |
| Fantasy | Good | Good | - | - | Poor | Poor |
| Harem | Poor | Good | Good | - | - | Poor |
| Historical | Poor | Poor | - | Good | - | Good |
| Horror | Poor | - | Poor | Good | - | Good |
| Magical / Magical Girl | Good | - | Good | Poor | - | Poor |
| Martial Arts | - | Good | Poor | - | Poor | Good |
| Mecha | Good | Good | Poor | - | Poor | - |
| Monster / Kaiju | Good | Good | Poor | - | Poor | - |
| Psychological | Poor | Poor | - | Good | Good | - |
| Romance | Poor | Poor | Good | - | Good | - |
| Romantic Comedy | - | - | Good | Poor | Good | Poor |
| School | - | Good | Good | Poor | - | Poor |
| Science Fiction | Good | - | Poor | Good | Poor | - |
| Shōjo-ai / Yuri | - | Poor | Good | - | Good | Poor |
| Shōnen-ai / Yaoi | - | - | Good | Poor | Good | Poor |
| Slice of Life | Good | Poor | - | Poor | Good | - |
| Sports | - | Good | - | Poor | Poor | Good |
| Spy | Poor | - | Poor | Good | - | Good |
| Superhero | Good | Good | Poor | - | Poor | - |
| Supernatural | Good | - | Good | Poor | Poor | - |
| Thriller | Poor | Poor | - | Good | - | Good |

### Genre by base arc

| Arc | Kodomo | Shonen | Shojo | Seinen | Josei | Gekiga |
| --- | --- | --- | --- | --- | --- | --- |
| Tournament | - | Good | Poor | - | Poor | Good |
| Training | Good | Good | - | Poor | - | Poor |
| Rescue | Good | - | Good | - | Poor | Poor |
| Mystery / Case | - | Poor | Poor | Good | Good | - |
| Confession | Poor | - | Good | Poor | Good | - |
| War | Poor | Poor | - | Good | - | Good |

### Base arc by topic

| Topic | Tournament | Training | Rescue | Mystery / Case | Confession | War |
| --- | --- | --- | --- | --- | --- | --- |
| Detective | Poor | - | Good | Good | - | Poor |
| Drama | Poor | Poor | - | - | Good | Good |
| Ecchi / Erotic | Good | Good | - | Poor | - | Poor |
| Fantasy | Good | - | - | Poor | Poor | Good |
| Harem | Poor | Good | - | Poor | Good | - |
| Historical | - | Poor | Poor | Good | - | Good |
| Horror | Poor | Poor | Good | Good | - | - |
| Magical / Magical Girl | Good | - | Good | Poor | Poor | - |
| Martial Arts | Good | Good | Poor | - | Poor | - |
| Mecha | - | Good | Poor | Poor | - | Good |
| Monster / Kaiju | - | Poor | Good | - | Poor | Good |
| Psychological | Poor | Poor | - | Good | Good | - |
| Romance | Poor | - | Good | - | Good | Poor |
| Romantic Comedy | Good | Good | Poor | - | - | Poor |
| School | Good | - | Poor | - | Good | Poor |
| Science Fiction | Poor | - | Poor | Good | - | Good |
| Shōjo-ai / Yuri | - | Good | - | Poor | Good | Poor |
| Shōnen-ai / Yaoi | - | Poor | Good | - | Good | Poor |
| Slice of Life | Poor | Good | Poor | - | Good | - |
| Sports | Good | Good | Poor | Poor | - | - |
| Spy | - | Poor | Good | Good | Poor | - |
| Superhero | - | - | Good | Poor | Poor | Good |
| Supernatural | Good | - | - | Good | Poor | Poor |
| Thriller | - | Poor | - | Good | Poor | Good |

### Genre arcs by topic for Kodomo, Shonen and Shojo

| Topic | Lesson Story | Treasure Hunt | Power Awakening | Rival Showdown | School Festival | Love Triangle |
| --- | --- | --- | --- | --- | --- | --- |
| Detective | Poor | Good | - | Poor | - | Poor |
| Drama | Good | Poor | Poor | - | Poor | Good |
| Ecchi / Erotic | N/A | N/A | N/A | N/A | N/A | N/A |
| Fantasy | Good | Good | Good | Poor | - | - |
| Harem | Poor | - | - | Poor | Good | Good |
| Historical | Poor | Good | Poor | - | Poor | - |
| Horror | - | Good | - | Poor | Poor | - |
| Magical / Magical Girl | Good | Good | Good | Poor | - | Poor |
| Martial Arts | Poor | - | Good | Good | Poor | - |
| Mecha | Poor | - | Good | Good | - | Poor |
| Monster / Kaiju | Good | Good | Good | Poor | - | Poor |
| Psychological | - | Poor | - | - | - | Poor |
| Romance | - | Poor | Poor | - | Poor | Good |
| Romantic Comedy | Good | Poor | Poor | - | Good | Good |
| School | Good | - | Poor | Good | Good | Good |
| Science Fiction | Poor | Good | Poor | Good | - | Poor |
| Shōjo-ai / Yuri | Good | - | Poor | - | Good | Good |
| Shōnen-ai / Yaoi | - | Poor | - | Poor | Good | Good |
| Slice of Life | Good | Poor | Poor | - | Good | - |
| Sports | - | Poor | - | Good | - | Poor |
| Spy | Poor | - | Poor | Good | Poor | - |
| Superhero | Good | - | Good | Good | - | Poor |
| Supernatural | - | - | Good | Poor | Good | Poor |
| Thriller | Poor | - | Good | - | Poor | - |

### Genre arcs by topic for Seinen, Josei and Gekiga

| Topic | Career Climb | Conspiracy | Fresh Start | Work and Family | Fall from Grace | Revenge |
| --- | --- | --- | --- | --- | --- | --- |
| Detective | Good | Good | Good | Poor | - | - |
| Drama | Good | - | - | Good | - | Poor |
| Ecchi / Erotic | - | Poor | Good | - | Good | Poor |
| Fantasy | Poor | - | - | Poor | Good | Poor |
| Harem | - | Poor | Good | - | Good | Poor |
| Historical | Good | - | - | Poor | Good | Good |
| Horror | Poor | Good | - | Poor | Good | Good |
| Magical / Magical Girl | - | Poor | - | Good | - | Poor |
| Martial Arts | Good | - | Poor | - | Poor | Good |
| Mecha | - | Poor | Poor | - | Good | Good |
| Monster / Kaiju | Poor | - | Poor | - | - | Good |
| Psychological | Poor | Good | Poor | Good | Good | Good |
| Romance | - | Good | Good | Good | Poor | - |
| Romantic Comedy | - | Poor | - | Good | Poor | - |
| School | - | Poor | Poor | - | Poor | - |
| Science Fiction | Poor | Good | - | - | Good | - |
| Shōjo-ai / Yuri | - | Poor | Good | Poor | Poor | - |
| Shōnen-ai / Yaoi | Poor | Good | - | Good | Poor | - |
| Slice of Life | Good | Poor | Good | - | - | Poor |
| Sports | Good | Poor | Good | Good | - | Poor |
| Spy | Good | Good | Poor | - | - | Good |
| Superhero | Poor | Good | - | Poor | Poor | - |
| Supernatural | Poor | - | Good | Poor | - | Good |
| Thriller | Poor | Good | Poor | - | Good | Good |

## Chapter quality and XP

Rules in [Chapter Quality](Chapter%20Quality.md) · [Mangaka](Mangaka.md) · [Editors](Editors.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Effective skill | Two main skills at 40% each, two secondary at 7.5% each, two minor at 2.5% each | Weights total 100%. Keep effective skill unrounded. |
| Points per step | At skill S ≤10 use 0.5 + 0.05 × S. Above 10 use S ÷ 10. | Apply before threshold penalties. A break produces zero. |
| Low skill penalty | −10% per main skill below 15 or secondary below 10 | Apply once with arc fit to lock a per-tick rate. |
| [Player chapter production](Chapter%20Quality.md#modifiers-and-diminishing-returns) | Full precision, minimum zero per production tick | Rate × both mood factors × (1 + signed modifiers). Add once, retain progress on pause. |
| Scoring | 2C and 2D, B for both | No production sizes or raw cap. Apply curve B once at publication. For rivals multiply unrounded quality by 0.95–1.05. Clamp to 0–100, round halves up and cap at 99 below target. |
| Specialist scores | 70% current Art or Characters skill + 30% overall score | Use pre-XP ratings. Save annual fractional sums and chapter count for awards. |
| Base production skill XP | 100 per scheduled week at publication, 600 per one-shot | Delays add no XP. Split 70% using genre weights, 30% equally among all six skills. |
| Growth order | A · Base skill share × (1 + passion + genre preference + Mentoring) × relation multiplier × learning trait multiplier | Use signed decimal bonuses. Apply each factor once, preserve fractions and respect [skill caps](Mangaka.md#growth). |

### Skill assignments by genre

| Genre | Main (40% each) | Secondary (7.5% each) | Minor (2.5% each) |
| --- | --- | --- | --- |
| Kodomo | Art, Characters | Story, Paneling | Dialogue, Worldbuilding |
| Shonen | Story, Characters | Worldbuilding, Art | Paneling, Dialogue |
| Shojo | Characters, Art | Story, Dialogue | Paneling, Worldbuilding |
| Seinen | Story, Dialogue | Art, Characters | Paneling, Worldbuilding |
| Josei | Dialogue, Story | Characters, Art | Paneling, Worldbuilding |
| Gekiga | Story, Art | Dialogue, Paneling | Characters, Worldbuilding |

### Cycle scoring targets

| Release schedule | Active weeks | Clock ticks | Usable ticks at full production | Target for 100% |
| --- | ---: | ---: | ---: | ---: |
| Weekly | 1 | 12 | 8–12 | 150 |
| Every two weeks | 2 | 24 | 16–24 | 270 |
| Monthly | 4 | 48 | 32–48 | 480 |
| One-shot | 4 | 48 | 32–48 | 480 |

### Chapter modifiers

| Input | Test value |
| --- | --- |
| Inspiration | Multiply by `0.25 + 0.0075 × Inspiration` for available potential. |
| Motivation | Multiply available potential by `0.25 + 0.0075 × Motivation` for realized output. |
| Stress | Subtract 0.002 per point from the additive factor. Stress 50 gives −10%. |
| Editor genre expertise E | Add `0.004 × (E − 50)`, bounded to ±20%. Use the manga’s genre. |
| Mangaka genre expertise | Add 0.0015 per level in the published genre. |
| Player swing | Unity already draws one seeded modifier per production tick, default ±10% and adjustable from 0 to 10%. Recovery and publication draw nothing for the player. |
| Other effects | Add applicable trait, research and event rates once. Subtract the [editor overload penalty](Editors.md#editor-overload) once. |

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Editor genre expertise.** Each level adds 0.4 percentage points to the production modifier. Compare 0, 25, 50, 75 and 100 (−20%, −10%, 0%, +10%, +20%) against the ±10% alternative. Hold level, title and moods fixed. Check whether a mismatched editor still lets an elite mangaka reach 100 too easily.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Compounding moods.** Both moods at 50 yield 39.0625% of potential before other modifiers. Test sustained publishing and recovery from low values over a full arc, including an eight-tick editor. Track any spiral of low scores and falling moods.

🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> **Production swing.** Replay identical seeds at 0%, ±5% and ±10%. Compare score variance across week lengths and verify that saves never reroll completed ticks.

### Diminishing return bands

| Share of target reached | Chapter quality | Weight within this band |
| --- | --- | ---: |
| 0–20% | 0–60% | 3 |
| 20–40% | 60–80% | 1 |
| 40–60% | 80–90% | 1/2 |
| 60–75% | 90–95% | 1/3 |
| 75–100% | 95–100% | 1/5 |

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Point targets and scoring curve.** Compare the 150, 270 and 480 targets across all five tiers, editor budgets and schedules. Watch for excessive scores above 95, particularly on monthly titles. Verify that early weekly chapters earn useful quality without flattening the difference between veterans and elites.

### Score descriptions

| Score | Meaning |
| --- | --- |
| 50 | Average |
| 60 | Better than average |
| 70 | Good |
| 80 | Very good |
| 90 | Exceptional |
| 100 | Masterpiece |

### Base XP per release and annual equivalents

| Schedule | Base XP per release | Releases per uninterrupted 48-week year | Annual base XP |
| --- | ---: | ---: | ---: |
| Weekly | 100 | 48 | 4,800 |
| Every two weeks | 200 | 24 | 4,800 |
| Monthly | 400 | 12 | 4,800 |

### Skill shares and example awards

| Skill role | Shonen example | Genre weight per skill | Share of XP per skill | XP per skill from 100 |
| --- | --- | ---: | ---: | ---: |
| Main | Story, Characters | 40% | 33% | 33 |
| Secondary | Worldbuilding, Art | 7.5% | 10.25% | 10.25 |
| Minor | Paneling, Dialogue | 2.5% | 6.75% | 6.75 |

## Fans and reader markets

Rules in [Fans](Fans.md) · [Trends](Trends.md) · [Manga](Manga.md) · [Marketing](Marketing.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Publisher specialties | Player main genre +10% sales, +10% genre expertise XP for both contributors and +15% new fans. Secondary +5% sales and +5% new fans | Apply once in the matching genre. Cap copies at distinct readers. Rival focus affects staffing only. |
| [Starting rival fans](Publishers.md#starting-rival-fans) | 14B · C. Tiers 1–5 start with 830 / 5,000 / 25,000 / 100,000 / 500,000 | Generation only. Use the shared genre weights, topic and demographic splits. 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Balance test high-tier audience growth against sales, inactivity and promotions. |
| Initial player publisher fans | 0, customizable at new game | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Nonnegative whole number. Set last-year fans to this actual opening count. For nonzero totals use relative weights 500 main, 250 secondary, 20 for each remaining genre. Keep the same allocation for rivals with their own tier totals. |
| Starting topics | 3 known topics, each with 20% in every genre | Divide 40% across the other 21. Generate after topic selection. Preserve totals when rounding. |
| Demographics | Children 0–12, teens 13–20, adults 21–64, elderly 65+ | Male and female for each. Keep all eight groups. A fan belongs to one genre/topic cell per following. |
| Topic split | 100% primary alone, or 70% primary and 30% secondary | Keep the original total after rounding. Maintain publisher attribution separately. |
| First release | Zero initial series fans, no automatic draw | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Same purchase and conversion rules for every chapter, including one-shots. |
| Target audience | Genre-specific readers within eligible age and gender groups | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Use each adjusted count once. Retain existing crossover followers in their original group. See [audience alternatives](Fans.md#alternatives-for-balance-testing). |
| Fan ceiling | Available genre readers per group | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Never gain more fans than eligible buyers or remaining places. Preserve stored followers when the market shrinks. Track [overlap and source credit](Fans.md#tracking-publisher-fans-by-title) separately. |
| Acquisition | [2% base × chapter quality ÷ 80](Fans.md#market-saturation) | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> 0–20% in 0.1-point increments. Flat 2% is a comparison option. Convert only publisher-only and outside purchases. Magazine ×1.15 once before rounding. |
| Quality losses | [Mangaka tier and prior arc mean](#sales-and-fan-balancing) | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Deduct from opening series fans. Track gross gains, losses and net change separately in the release result. |
| [Inactivity](Fans.md#monthly-inactivity) | 8A · B. Lose 1% monthly per unprotected genre and age group | Active series protect their target age groups for both genders and all topics within the same genre. Update publisher fans and their source counts together. |
| Legend reversal | Below 70 reverse min(100%, 5% × (70 − quality)) of projected gains | Reverse series and publisher chapter gains. Limit losses to existing counts. Keep separate arc rewards. |
| Conversion timing | Mangaka use running series quality. Publisher uses chapter quality and final arc quality. | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Exclude existing publisher members and prior conversions from publisher gains. Last chapters may earn both conversions. One-shots earn chapter conversion only. Preserve source attribution. |
| Closure | Completed 0%, Canceled 70%, Discontinued 30% loss | Apply to remaining publisher fans attributed to that title. Archive one lifetime series fan count. |
| Market evolution | Standard 10M readers in 1980, +10M per decade. Historical starts use the historical totals. | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Independent demographic split. Historical weights by default, Even or seeded Randomized for comparison. Save the split. Do not multiply by population weights again. |

### Genre and demographic weights

| Demographic | Kodomo | Shonen | Shojo | Seinen | Josei | Gekiga |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Male children | 40% | 10% | 2% | 1% | 1% | 1% |
| Female children | 40% | 2% | 10% | 1% | 1% | 1% |
| Male teens | 5% | 55% | 8% | 12% | 3% | 4% |
| Female teens | 5% | 10% | 55% | 3% | 12% | 4% |
| Male adults | 4% | 15% | 5% | 60% | 10% | 15% |
| Female adults | 4% | 5% | 15% | 10% | 60% | 15% |
| Male elderly | 1% | 2% | 2% | 10% | 3% | 30% |
| Female elderly | 1% | 1% | 3% | 3% | 10% | 30% |
| Total | 100% | 100% | 100% | 100% | 100% | 100% |

### Groups included in the target audience

| Genre | Male target groups | Female target groups | Age groups protected from monthly loss (both genders) |
| --- | --- | --- | --- |
| Kodomo | Children | Children | Children |
| Shonen | Children, teens | — | Children, teens |
| Shojo | — | Children, teens | Children, teens |
| Seinen | Teens, adults | — | Teens, adults |
| Josei | — | Teens, adults | Teens, adults |
| Gekiga | Adults, elderly | Adults, elderly | Adults, elderly |

### Series to mangaka conversion

| Series quality | Share of new series fans who also follow the mangaka |
| --- | ---: |
| Below 40 | 5% |
| 40 to below 50 | 10% |
| 50 to below 60 | 15% |
| 60 to below 70 | 20% |
| 70 to below 80 | 25% |
| 80 to below 90 | 30% |
| 90 and above | 35% |

### Series to publisher conversion

| Quality | Chapter conversion, using chapter quality | Completion bonus, using arc quality |
| --- | ---: | ---: |
| Below 40 | 1% | 0% |
| 40 to below 50 | 2% | 0% |
| 50 to below 60 | 3% | 0% |
| 60 to below 70 | 5% | 5% |
| 70 to below 80 | 7.5% | 7.5% |
| 80 to below 90 | 10% | 10% |
| 90 to below 100 | 12.5% | 12.5% |
| 100 | 15% | 15% |

### Population shares by decade

| Demographic | 1980 | 1990 | 2000 | 2010 | 2020 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Male children | 10% | 8% | 6% | 5% | 4% |
| Female children | 10% | 7% | 5% | 5% | 3% |
| Male teens | 29% | 21% | 16% | 15% | 10% |
| Female teens | 17% | 12% | 9% | 8% | 5% |
| Male adults | 19% | 28% | 33% | 33% | 36% |
| Female adults | 13% | 20% | 24% | 25% | 28% |
| Male elderly | 1% | 2% | 4% | 5% | 8% |
| Female elderly | 1% | 2% | 3% | 4% | 6% |
| Total | 100% | 100% | 100% | 100% | 100% |

### Reader market totals

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Market size.** Test the opening and every decade boundary against [Fans](Fans.md#reader-market). Yearly sales-driven growth stays in Ideas.

| Year | Standard | Historical | Historical change |
| --- | ---: | ---: | ---: |
| 1980 | 10M | ~30M | Start |
| 1990 | 20M | ~38M | about +27% |
| 2000 | 30M | ~35M | about −8% |
| 2010 | 40M | ~30M | about −14% |
| 2020 | 50M | ~38M | about +27% |

Read a genre column to allocate unclassified starting followers. Preserve existing buyer groups at conversion. Normalize each demographic row to distribute a fixed reader population among genres. Allocate rounding remainders by largest fraction, then table order. Do not count the same following twice when filtering.

## Trends and events

Rules in [Trends](Trends.md) · [Events](Events.md) · [Fans](Fans.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Trend count and life | 1 major and 1 different minor genre for 1 year | Major audience +25%, minor +10%. No subtraction from other genres. Rebuild baseline when the decade population changes. Apply each year’s pair once from baseline. |
| Trend fan bonus | +10% in either trending genre | All eight groups, even before discovery. Add the applicable readership event once. Separate from audience size. |
| [Trend scoring](Trends.md#annual-selection-and-tiebreakers) | Outgoing major ×0.75, minor ×0.90, others ×1 | Compare decimal copies without rounding. 21A · A. Break ties by new series fans gained that year, weighted mean chapter score, chapter count, then saved random order. |
| Opening year | Dynamic draws two distinct genres. Historical uses decade presets. | Repeat simulated annual selection after the first year except on historical decade boundaries. |
| Visibility | Hidden until annual trend research | Clear at year end. Trend effects apply throughout the year. |
| [Independent staff and project outcomes](Events.md#independent-staff-and-project-outcomes) | A · 50% positive, 50% negative per selected event | Applies to independent editor, research project and marketer events. Check marketing impact. Alternatives for later testing are B (60% positive, 40% negative) and [C (future mood-based probabilities)](Ideas%20for%20Development.md#mood-based-event-probabilities). |
| [Staff and project effect limit](Events.md#replacing-active-effects) | 7C · One active staff effect per character or one per research project. Four weeks per effect. | Always replace the prior effect and restart the duration, even for identical repeats or a new manga assigned to the same editor. No stacking or resuming old effects. |
| [Random events](Events.md#how-often-events-happen) | Player manga 2% per usable tick (debug adjustable). Projects 2% weekly, editors and marketers 0.5% weekly. | Immediate resolution until three per player week across all sources. Skip later rolls. Mandatory, monthly, scripted and world events are separate. |
| [Monthly break requests](Events.md#monthly-break-requests) | One check per working player series after week four. Skip optional rolls during editor leave, breaks and interruptions | Use the highest applicable stress band. Separate from the weekly event limit. At 100 use one mandatory burnout notice. |
| [Recovery priority](Events.md#individual-events) | Burnout −7 stress per week takes priority over voluntary Break (−2 per usable tick) and illness or writer’s block (−10 weekly) | Use one rate. Check downtime and release delays when pauses overlap. |
| Series event weights | 75 relative weight points with all six eligible | Remove ineligible events, then normalize. Illness durations have relative weights 15, 7 and 3. |
| Tick event test | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Event frequency and ordering.** At 2% per usable tick, the chance of at least one trigger before the shared cap is 14.92% over 8 ticks, 18.29% over 10 and 21.53% over 12. Compare illness, interruption rates and the share of weeks with no slots left for staff events. Verify stable order across saves and fast-forward. | Compare 0%, 2% and 100% in debug. |
| Illness risk | 2× illness share after a refused break for 4 weeks or during the historical pandemic effect for 6 months | Cap at 100%. Overlaps count once. Do not double the 2% trigger. |
| Dynamic economy | Shared annual roll 1–100 | 5% boom, 5% recession, 90% neither. Effect lasts 24 weeks. Historical economy skips this roll. |
| Additional dynamic world event | 15% once at year end for the whole pool | On success select one eligible outcome uniformly, currently 30. Lasts January–June, 24 weeks. No genre events. |
| Historical events | Trigger once at the end of the listed year | Apply to all publishers. Pandemic illness risk lasts January–June 2021 under the year-end trigger rule. |

### Historical trend resets

| Year | Major audience (+25%) | Minor audience (+10%) |
| --- | --- | --- |
| 1980 | Shonen | Shojo |
| 1990 | Shonen | Shojo |
| 2000 | Shonen | Kodomo |
| 2010 | Shonen | Kodomo |
| 2020 | Shonen | Seinen |

### Monthly break requests

| Stress at month end | Chance of a break request |
| --- | ---: |
| Below 70 | 0% |
| 70 to below 80 | 15% |
| 80 to below 90 | 30% |
| 90 to below 100 | 50% |
| 100 | 100% (mandatory burnout takes priority) |

### Effects of individual events

| Event | Rolled by | What happens (placeholder values) |
| --- | --- | --- |
| Break request | One month-end check per eligible player mangaka | Approve a week off to delay the release and income by one week. The title loses 2% of fans. Use [break recovery](Mangaka.md#pace-stress-and-moods) and add 5 publisher relation points before traits. Refusal adds 5 stress and costs 10 relation points. |
| Writer's block | A manga being serialized | Production pauses for 2 weeks. Apply [interruption recovery](Mangaka.md#pace-stress-and-moods) each paused week (−10 stress). The release slips by the paused time and the title stays Ongoing. [Postponement payment rules](Contracts.md#weekly-installments) apply. |
| Illness | A serialized manga | Delay the release 1, 2 or 4 weeks (common, less common or rare). Apply [interruption recovery](Mangaka.md#pace-stress-and-moods) each paused week (−10 stress). The title loses 2%, 4% or 8% of fans respectively. [The contract continues](Contracts.md#renewals-rival-bids-and-cancellation). |
| Editor eureka | An editor | +10% production on one assigned title for four weeks. |
| Editor slump | An editor | −10% production on one assigned title for four weeks. |
| Research inspiration | A research project | +15% RP for four weeks. |
| Research dead zone | A research project | −15% RP for four weeks. |
| Marketing high | A marketer | +2.5% marketing productivity for four weeks. |
| Marketing slump | A marketer | −5% marketing productivity for four weeks. |

### Series event weights

Use [series outcome weights](Events.md#series-event-selection) at full precision. The former 25% break request is now a separate monthly check.

| Series event on a successful tick | Relative weight | Share if all six qualify |
| --- | ---: | ---: |
| Writer’s block | 20 | 26.67% |
| Illness lasting 1 week | 15 | 20.00% |
| Illness lasting 2 weeks | 7 | 9.33% |
| Illness lasting 4 weeks | 3 | 4.00% |
| Editor eureka | 15 | 20.00% |
| Editor slump | 15 | 20.00% |
| Total | 75 | 100% |

### Market roll intervals

| Roll | Market outcome | Chance | Effect |
| --- | --- | --- | --- |
| 1–5 | Market boom | 5% | All sales rise by 10% for 6 months. |
| 6–10 | Recession | 5% | All sales fall by 10% for 6 months. |
| 11–100 | Neither | 90% | No change from the market roll. |

### Research and readership outcome selection

| Target | Boost roll | Problem roll |
| --- | ---: | ---: |
| Research | 1 | 2 |
| Children | 3 | 4 |
| Teens | 5 | 6 |
| Adults | 7 | 8 |
| Elderly readers | 9 | 10 |
| Male readers | 11 | 12 |
| Female readers | 13 | 14 |
| Boys (children) | 15 | 16 |
| Girls (children) | 17 | 18 |
| Teen boys | 19 | 20 |
| Teen girls | 21 | 22 |
| Adult men | 23 | 24 |
| Adult women | 25 | 26 |
| Elderly men | 27 | 28 |
| Elderly women | 29 | 30 |

### World event strengths

| Roll | Target | Boost | Problem |
| --- | --- | ---: | ---: |
| 1–2 | Research points generated | +10% | −10% |
| 3–14 | New fans in one age group or one gender | +10% | −10% |
| 15–30 | New fans in one age and gender combination | +15% | −15% |

### Historical triggers and effects

| Year | Moment | Effect | Lasts |
| --- | --- | --- | --- |
| 1991 | Japan's bubble economy bursts | All sales -15%. Mangaka asking prices -10% (talent is cheaper). | 1 year |
| 1995 | Weekly magazine golden age (top magazine hits record circulation) | All sales +10%. Teen boys gain +10% more new fans. | 1 year |
| 1997 | Asian financial crisis | All sales -5%. Loan interest +2 points. | 6 months |
| 1999 | Mobile internet arrives in Japan | Research points +10% (new tech to study). | 1 year |
| 2008 | Global financial crisis | All sales -10%. Loan interest +2 points. | 1 year |
| 2012 | Smartphones and digital manga take off | Adults gain +10% more new fans. | 1 year |
| 2020 | Pandemic disruption and increased manga demand | All sales +15%. Illness chance doubled for the first 6 months. | 1 year |

## Sales and rankings

Rules in [Sales](Sales.md) · [Fans](Fans.md) · [Awards](Awards.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Series purchases | 100% of opening series followers | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Include shared followers here only. Settle once at [publication](Sales.md#release-timing). |
| Publisher-only purchases | 70% chapter quality + 30% Hype | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Subtract overlap first. Both scores use 0–100. Adjust the quality weight, derive the complement. |
| Outside reach | 5% of genre readers remaining after series fans, limited to readers following neither | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Calculator range 5–50%. Use [distinct pools](Sales.md#base-purchases-per-release). |
| Outside purchase rate | 70% Hype + 30% chapter quality | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Set the Hype weight independently of publisher purchases. Derive its complement. Hype is updated popularity. |
| Outside sales multiplier | Weekly ×1, every two weeks ×1.5, monthly ×3, one-shot ×3 | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Outside buyers only. Test [source caps](Sales.md#release-schedule-multipliers) with marketing, difficulty and delays. Never repeat on gains. |
| [Late chapters](Sales.md#late-chapters) | −10% of sales per started interval late, capped at −80% | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Weekly 1 week, biweekly 2, monthly and one-shot 4. Apply once before rounding. Reset from the actual publication week. |
| Bonus order | Group secondary specialty, running promotion and title award bonuses | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Apply economy, difficulty and Legend once. Multiply outside demand only by schedule. Apply the player main multiplier of 1.10 once to the bounded total, cap to distinct readers, then apply delay and final rounding. Keep additive and multiplicative alternatives. |
| Legend sales | ×5 for score ≥70, ×0.5 below | Standard mangaka ×1. Apply separate fan rules. |
| Pricing | [Format price](#price-per-copy) at actual release | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Round copies once, then multiply by price. Track copies, revenue and eligible buyers separately. |
| [Market share](Sales.md#where-the-figures-go) | 12 trailing weeks | Publisher copies ÷ market copies. At zero market copies, show 0% for all publishers. 🟡 <span style="color:#FFEB3B;background-color:#161B22"><strong>Light · Balancing</strong></span> Check Dominate streak resets. |
| Top list | 50 titles, default calendar-year copies | Require a release this year. Compare matching elapsed periods. Missing or zero prior sales show N/A after measured growth. |
| [All-time rankings](Sales.md#all-time-manga-and-chapter-rankings) | 100 entries per list, nine lists each for manga and chapters | Separate from the annual Top 50. 🟡 <span style="color:#FFEB3B;background-color:#161B22"><strong>Light · Performance</strong></span> [Check update and quality rebuild costs in Unity](Performance.md#chapter-lists-and-rank-three). |
| Recruitment view | Exact current skills in prototype | Always hide potential caps. Full-game alternative requires scouting. Do not let display sorting change top-ten bidding eligibility. |

### Sales and fan balancing

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Series loss controls.** Use [Fans](Fans.md#series-fan-losses) for the piecewise curves. Test first chapters, consistent releases, falling quality and near-saturated groups. Compare 1,000, 10,000 and 100,000 opening followers. All rows below are high-priority balancing settings.

| Setting | Default | Test controls |
| --- | --- | --- |
| Mangaka floors from Tier 1 to 5 | 10, 20, **35**, 50, 65 | A score exactly on its floor incurs no tier loss. Keep separate from popularity and publisher prestige. |
| Curve | Reversed | Standard for comparison. Both start at 1% or the lower configured cap. |
| Maximum mangaka tier penalty | 9% | 0–50%, step 0.1. Zero disables this component. |
| Maximum arc quality penalty | 6% | 0–50%, step 0.1. Zero disables this component. |
| Arc activation | 10 quality points below the prior average, inclusive | 0–100 points. Zero means any actual decline. Skip the arc opener. |
| Maximum shortfall | 30 quality points for both curves | 1–100 points. Stretch each curve from its activation to this gap. If the gap is already reached at activation, charge the full component immediately. |
| Combined maximum | 15% | Sum the two independent caps. No separate multiplier. |
| Mutually exclusive | Off | Normally post both gains and losses. When enabled, either positive penalty prevents conversion even if rounded losses equal zero. |

### Price per copy

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Format economics.** Change [format](Sales.md#publication-format) between releases. Test both prices and the bonus together. Keep tier 3 and +25% as alternatives only.

| Release method | Price per copy | Series fan bonus | Access |
| --- | ---: | ---: | --- |
| Magazine | $0.50 | +15% | Starting format |
| Self-published | $1.00 | 0% | Business research at prestige 2, 500 RP and $25,000 |

### Ranking options

| Sort | Calculation |
| --- | --- |
| Total copies sold (default) | Sum copies sold this calendar year to date. |
| Average sales per chapter | Divide year-to-date copies by chapters released this year. |
| Total revenue | Sum release revenue earned this year. |
| Average chapter quality | Average the saved scores of chapters released this year. |
| Total fans | Use lifetime fans generated for the title, including for archived series. Label this column Lifetime fans. |
| Year-over-year growth | Divide the change in copies sold by the previous comparable total and multiply by 100. Show N/A for missing or zero previous totals and place these entries after measured growth rates. |

## Marketing

Rules in [Marketing](Marketing.md) · [Employees](Employees.md) · [Offices](Offices.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Access | Player only, disabled in demo | One slot per campaign. One launch and one running boost per manga. No backfires. |
| Campaign sizes | Small, medium and big | Per promoted chapter grant 5, 10 or 15 XP to each marketing skill. |
| [Running campaign duration](Marketing.md#running-campaign-duration) | Short 2 months (8 weeks), Medium 4 months (16 weeks), Long 6 months (24 weeks) | Choose independently of size. Pause for postponement or suspension. Normal gaps count. |
| Launch | Pay once before chapter one | Apply starting popularity once. Creativity adjusts bonus, Budgeting adjusts price. Alternative Targeting factor 1 + 0.002 × Targeting. |
| Running boost | Prepay first promoted release, then pay per promoted chapter | Carry the advance through delays. Cancel future charges immediately. Prior payments nonrefundable. |
| Crossover boost share | 0.50 + 0.005 × (Targeting − 50) | Matching groups receive 100% of the boost. Apply to eligible purchases and fan gains by demographic. |
| Office modifiers | Marketing-only room +5% effect, copier −5% cost | Require a complete workstation, phone and current fax equivalent. |
| Channel progression | Add 25% of the 1980s base price per decade | Old channels keep their prices. Launch adds 1, 2 or 3 points by size. Running adds 1, 3 or 5 percentage points. |
| [Marketer overload](Marketing.md#marketer-overload) | 11A · A. Same progressive curve as editor overload | Count excess campaigns after slots and one Workaholic allowance. Effect reduction 0 / 5 / 15 / 30 / 50 / 50% and weekly stress 0 / 2 / 5 / 9 / 14 / 20 for 0–5 extras. Stress keeps rising. Apply Workload Planning after the effect cap. |
| [Recalculation](Marketing.md#recalculation-timing) | 11B · B. Refresh at promoted release | Preserve prepaid amounts. Use current skills, mood, equipment, event and overload. Compare weekly, calendar month, activation +4 weeks and release +4 weeks. |
| [Unavailable marketer](Marketing.md#campaign-lifecycle) | 11C · B. Suspend until reassigned | Keep unused advance. No new charges, boosts or XP while suspended. End any remaining campaigns when the title closes. |
| [Launch slot](Marketing.md#campaigns) | 11D · B. Hold through actual chapter one | Pay once at activation. Award XP on delivery and free the slot. Delay retains the slot. Suspended launches expire at first publication. |

### Marketing skill rates

| Skill | What it does | Per point over 50 | At 10 | At 100 |
| --- | --- | --- | --- | --- |
| Creativity | Boost size | +0.5% boost | -20% | +25% |
| Budgeting | Campaign cost | -0.2% cost | +8% | -10% |
| Targeting | Share of the boost for crossover demographics | +0.5 percentage points | 30% | 75% |

### Channels unlocked per decade

| Channel era | New channels |
| --- | --- |
| 1980s | Posters, magazine ads, TV ads |
| 1990s | Anime tie-ins, merchandise, conventions |
| 2000s | Websites, mobile ads |
| 2010s | Social media, themed cafés |
| 2020s | Streaming, influencers |

### Launch popularity and one-time fees

| Channel era | Small | Medium | Big |
| --- | --- | --- | --- |
| 1980s | +5, $4,000 | +10, $10,000 | +15, $20,000 |
| 1990s | +6, $5,000 | +12, $12,500 | +18, $25,000 |
| 2000s | +7, $6,000 | +14, $15,000 | +21, $30,000 |
| 2010s | +8, $7,000 | +16, $17,500 | +24, $35,000 |
| 2020s | +9, $8,000 | +18, $20,000 | +27, $40,000 |

### Running boosts and per-release fees

| Channel era | Small | Medium | Big |
| --- | --- | --- | --- |
| 1980s | +10%, $2,000 | +20%, $5,000 | +30%, $10,000 |
| 1990s | +11%, $2,500 | +23%, $6,250 | +35%, $12,500 |
| 2000s | +12%, $3,000 | +26%, $7,500 | +40%, $15,000 |
| 2010s | +13%, $3,500 | +29%, $8,750 | +45%, $17,500 |
| 2020s | +14%, $4,000 | +32%, $10,000 | +50%, $20,000 |

## Research

Rules in [Research](Research.md) · [Offices](Offices.md) · [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Progress | Required RP and accumulated RP | No fixed duration. Cash charged once when starting. Any time estimate must state assumed output. |
| Researcher output | Research skill 1–100 × 1 RP per week | Prorate the flat weekly rate by elapsed game time. [Check every credit immediately](Research.md#immediate-completion), including within a step. Apply room bonuses once before pooling. One team and one project slot per room. |
| Shared projects | Multiple teams may pool output | Allow concurrent projects in separate rooms. Charge once per project and count each contributor once. |
| [Final RP credit](Research.md#final-contribution-and-xp) | 16A · A. Split remaining RP proportionally | Scale all simultaneous contributions by min(1, remaining RP ÷ total offered RP) when output is positive. Discard excess and award XP only on credited RP. |
| Access | Prestige or decade gates per project | Existing projects finish after a prestige loss. Completed research stays unlocked. AI automatically receives eligible unlocks. |
| Initial knowledge | 2 genres and 3 distinct topics | One suited to each genre, third neutral to both or to the main genre. Reserve Superhero in tutorial. Select before generating fans. |
| Story arc analysis | 18 tracks × 3 levels = 54 nodes | Six base arcs and twelve genre arcs. Exclude Beginning and Conclusion. Separate analysis by arc, across titles and schedules. |
| Trend discovery | Permanent unlock 200 RP and $25,000 | Annual room action costs 800 RP with no additional cash fee. Reset report progress at year end. Reveal both trends together. |
| Cost precedence | Node-specific values override the matching standard tier | When only RP is shown use the applicable tier’s cash cost. Keep the separate annual action out of the unlock tree. |

### Standard RP and cash costs

| Node or tier | Opens | Required RP | Cash |
| --- | --- | --- | --- |
| Topic | From the start | 100 | $10,000 |
| Genre | From the start | 200 | $30,000 |
| Tier 1 | 1980s or prestige 1 | 200 | $10,000 |
| Tier 2 | 1990s or prestige 2 | 500 | $25,000 |
| Tier 3 | 2000s or prestige 3 | 900 | $50,000 |
| Tier 4 | 2010s or prestige 4 | 1,400 | $100,000 |
| Tier 5 | 2020s or prestige 5 | 2,000 | $200,000 |

### Individual projects and upgrade effects

| Node | Branch | Opens | What it does | Cost (RP unless shown) |
| --- | --- | --- | --- | --- |
| Topic (shown as ?) | Genres and topics | From the start | Unlocks one topic | 100 |
| Genre | Genres and topics | From the start | Unlocks one genre | 200 |
| Secondary topic | Genres and topics | Prestige 2 | Allow one optional second topic when creating a new manga | 500 |
| First genre arc | Story arcs | Know the genre | Unlock the first arc for this genre | 150 RP + $7,500 |
| Second genre arc | Story arcs | Unlock the first arc in this genre | Unlock the second arc for this genre | 300 RP + $15,000 |
| [Name] Arc Analysis I | Story arcs | Prestige 1 and access to this arc | Show its approximate preferred length | 200 |
| [Name] Arc Analysis II | Story arcs | Prestige 2 and this arc’s Analysis I | Narrow the estimated range | 400 |
| [Name] Arc Analysis III | Story arcs | Prestige 3 and this arc’s Analysis II | Show the exact range with no length penalty | 800 |
| Decade equipment | Office | 1990s through 2020s | Upgrade one category per project. Categories include offices, meeting rooms, staff rooms, libraries, reception, kitchens, dining halls, bathrooms and building fixtures (doors, windows and elevators). | By decade, tiers 2–5 |
| Market Trend Analysis | Business | Prestige 1 | Permanently unlock the Research Market Trends room action | 200 RP + $25,000 |
| Loan Slots I | Business | Prestige 2 | Permanently add one [loan slot](Finances%20and%20Economy.md#loan-slots) | 500 |
| Loan Slots II | Business | Prestige 3 | Permanently add one loan slot | 900 |
| Loan Slots III | Business | Prestige 4 | Permanently add one loan slot | 1,400 |
| Two-year bank loans | Business | Prestige 2 | Unlock [two-year bank loans](Finances%20and%20Economy.md#bank-borrowing-limit) | 500 |
| Five-year bank loans | Business | Prestige 4 | Unlock [five-year bank loans](Finances%20and%20Economy.md#bank-borrowing-limit) | 1,400 |
| Loan Size I | Business | Prestige 2 (proposed) | Double the [base per loan](Finances%20and%20Economy.md#bank-borrowing-limit) to 2× | 500 |
| Loan Size II | Business | Prestige 3 (proposed) and Loan Size I | Double the base to 4× the starting amount | 900 |
| Loan Size III | Business | Prestige 4 (proposed) and Loan Size II | Double the base to 8× the starting amount | 1,400 |
| Loan interest I to V | Business | One per decade | Each level subtracts 5% of the [locked bank rate](Finances%20and%20Economy.md#bank-loan-payments-and-rate-changes) before event changes. Five levels total 25%. | By tier |
| Contract costs I to V | Business | One per decade | -2% contract costs each | By tier |
| Per chapter contracts | Business | After your first one-shot release | Unlock per-chapter contracts | 200 RP + $10,000 |
| [Self-publishing](Sales.md#publication-format) | Business | Prestige 2 | Unlock standalone chapters alongside magazines. 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Test prestige 3 if magazines become obsolete. | 500 RP + $25,000 |
| Per-arc contracts | Business | Prestige 2 | Unlock [one-arc agreements](Contracts.md#contract-types) | 500 RP + $25,000 |
| Per time period contracts | Business | Prestige 3 | Unlocks the Per time period contract | 900 |
| Per completed manga contracts | Business | Prestige 4 | Unlocks the Per completed manga contract | 1,400 |
| Known genres only | Staff | Prestige 1 | Editors only pitch manga in genres you know | 200 |
| Known topics only | Staff | Prestige 1 | Editors only pitch manga with topics you know | 200 |
| Editor training I to V | Staff | One per prestige level | +5% editor skill XP each | By tier |
| Talent Network I to V | Staff | One per prestige level | [Compare a second eligible mangaka](Editors.md#talent-network) for the same idea. Test +10 percentage points per level, capped at 50%. 🟠 <span style="color:#FF9800;background-color:#161B22"><strong>Medium · Balancing</strong></span> [Balance checks](Editors.md#talent-network-balance-checks). | By tier |
| Workload planning I to V | Staff | One per prestige level | −10% per level to [editor](Editors.md#editor-overload) and [marketer](Marketing.md#marketer-overload) overload penalties for output and weekly stress | By tier |
| Staff comfort I to V | Staff | One per prestige level | +2 mood for all staff each | By tier |
| Stress care I to V | Staff | One per prestige level | -5% staff stress gain each | By tier |
| Assistants I to V | Production | One per prestige level | +3% mangaka points each | By tier |
| Mangaka health I to V | Production | One per prestige level | -5% mangaka stress gain each | By tier |
| Creative support I to V | Production | One per prestige level | +2 mangaka inspiration each | By tier |
| Weekly presets | Production | One unlock per split preset | Encouragement, Ideation, Balanced, Take It Easy, Creative Recovery, Relaxed Production. See [weekly pacing](Mangaka.md#pace-stress-and-moods). | RP and cash costs pending |

### Recruitment unlocks

| Project | Branch | Requires | Effect | RP | Cash |
| --- | --- | --- | --- | ---: | ---: |
| Recruitment I | Staff | Prestige 2 | Raise the [posting limit](Employees.md#job-postings) from 10 to 20 candidates | 500 | $25,000 |
| Recruitment II | Staff | Prestige 3 and Recruitment I | Raise the limit to 30 candidates | 900 | $50,000 |
| Recruitment III | Staff | Prestige 4 and Recruitment II | Raise the limit to 50 candidates | 1,400 | $100,000 |
| Minimum skill filter | Staff | Prestige 2 | Require a minimum rating in a selected skill | 500 | $25,000 |
| Trait filter | Staff | Prestige 3 | Require a specific trait | 900 | $50,000 |

## Offices and furniture

Rules in [Offices](Offices.md) · [Employees](Employees.md) · [Teams](Teams.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Listings | 3 buildings per tier, 5 tiers | Prestige unlocks the matching tier. Rivals use fixed base sizes. Moving is optional. |
| Tier 1 | Phase 3 uses a 12 × 12 floor. Full design uses two 20 × 20 floors. | Keep $480 weekly rent on Normal during the size test. See [starting layout](Offices.md#starting-layout). |
| Building generation | Floor count up to 10, shape ratio 1.0–2.0 | Roll area in tier range. Use feasible whole floor counts. Round dimensions and reroll invalid totals. |
| Rent | $0.60 per tile per week | Apply difficulty once. Lease fee uses destination weekly rent. 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Flag rent at all tiers for balance testing. |
| [Rival offices](Offices.md#rival-offices) | 12B · A. Tier 1–5 areas of 800 / 1,500 / 3,250 / 8,000 / 44,500 tiles | Midpoints of the tier ranges. Base weekly rent $480 / $900 / $1,950 / $4,800 / $26,700. Change at actual relocation. |
| Lease and resale | 0 weeks for initial or downward move, 2 same tier, 4 upward | Sell at 60% of price paid. Free assets contribute $0. Undo reverses the original amount until Build closes. Confirm [automatic sale of all items](Offices.md#moving-buildings) before moving. Use current resale value for bank rules. |
| Room validity | Start at 3 × 3 tiles. Expand by one or more tiles. | Require a path from the entrance to the zone and the listed furnishings. Walls and room doors are optional. |
| [Stored counts per room](Offices.md#door-and-window-counts) | All doors, up to 3 windows | Only the stored window count is capped. Keep all physical openings. Windows add +2 each to target mood, up to +6. Doors add none. |
| Workstation | Desk, chair and computer, $880 at base prices | Editors and marketers use offices. Marketers also need phone and fax. Researchers use research rooms. Founder off-map. Mangaka work from home. |
| [Workstation loss](Offices.md#workstation-assignments) | 12A · A. Idle with pay | Pause affected production or research contributions. Unassign the marketer and suspend campaigns. |
| Facility demand | For the full model, count all office employees for kitchen, dining hall and bathroom separately | Check final functional capacity at week end. Brings Lunch, Eats at Desk and Iron Bladder protect against matching [shortage penalties](Employees.md#office-needs) only. |
| Enrichment | Couch plus one TV, arcade or tagged game | Vending machine excluded. |
| Research bonuses | First 2 shelves +5% each, second complete workstation +5% once | Maximum +15% per room, independent of occupancy. No whiteboard bonus in prototype. |
| Open asset values | Whiteboard, reading chair and arcade machine | For TBD entries, use the [current playtest values](Offices.md#footprints-and-prices). Do not substitute zero. |
| Kitchen placement | 1 slot per floor cabinet or counter, 2 per two-tile island or coffee bar | Edit the Counter and Kitchen Island offsets in BuildCatalogue. Use the [overhead clearance rules](Offices.md#kitchen-placement). |
| Dining placement | 4 chairs, 1 per side | A chair reserves 2 adjacent tiles when attached. The DiningTable surface holds one centered accessory, independent of seating. |

### Building size ranges

| Tier | Total area (tiles) | Area per floor (tiles) | Example |
| --- | --- | --- | --- |
| 1 | 800 | 400 | Fixed at 20 × 20 on each of two floors |
| 2 | 1,200 to 1,800 | 400 to 900 | 20 × 40, 2 floors = 1,600 |
| 3 | 2,500 to 4,000 | 600 to 1,600 | 30 × 40, 3 floors = 3,600 |
| 4 | 6,000 to 10,000 | 1,200 to 3,600 | 50 × 60, 3 floors = 9,000 |
| 5 | 25,000 to 64,000 | 2,500 to 10,000 | 80 × 80, 10 floors = 64,000 or 100 × 100, 3 floors = 30,000 |

### Starting layouts

| Start | Rooms and furnishings |
| --- | --- |
| Campaign with tutorial on | One enclosed office with a door, one desk, a computer on the desk and one chair. |
| Demo | Same furnished office as the tutorial. The tutorial is always on. |
| Campaign with tutorial off | Both floors start empty, without rooms or furniture. The player builds the first office. |

### Room requirements and optional objectives

| Room | Minimum furnishings | Optional objectives | Purpose |
| --- | --- | --- | --- |
| Office | 1 desk, 1 chair and 1 computer | Add a second workstation for another employee or a window for mood | Editors and marketers work here. Marketers also need a phone and fax machine at their station. |
| Research room | 1 desk, 1 chair and 1 computer | Add a second complete workstation, reference bookshelves or a whiteboard | Houses one [research team](Offices.md#research-rooms). |
| Meeting room | 1 meeting table with six included chairs | Add a presentation board | One per [editing team with a senior editor](Teams.md#meeting-rooms). Manually managed teams without a lead are exempt. |
| Staff room | 1 couch and 1 item tagged Enrichment | Add a coffee machine, a vending machine or another game | [Staff recovery](Employees.md#stress) once per office. −2 stress per week. The full model also grants +5 target mood. |
| Kitchen | 1 fridge and 1 microwave | Add an oven for more capacity | Provides food for staff. |
| Dining hall | 1 dining table with attached dining chairs | Attach more chairs or add a furnished table | Provides space for staff to eat. Extra tables increase capacity. |
| Bathroom | 1 toilet, 1 shower and 1 sink | Add another toilet or shower for more capacity | Covers staff bathroom needs. |
| Library | 1 bookshelf and 1 reading chair | Add a reading table or lamp | Improves editor skill XP. |
| Reception | 1 reception desk | Add a phone, waiting chairs or a company logo sign | Increases the chance of a rare walk-in candidate. |

### Asset prices, footprints, service capacity and effects

| Room | Asset | Size (tiles) | Serves | Base cost | Notes |
| --- | --- | --- | --- | --- | --- |
| Office | Desk | 1 × 2 | | $300 | Buy the desk empty. Changing the desk’s style or decade preserves any computer already installed. Research governs future computer upgrades. |
| Office | Office chair | 1 × 1 | | $80 | |
| Office | Computer | On a desk | | $500 | Workstation equipment progresses from typewriter to word processor, CRT PC, flat-screen PC and laptop |
| Office | Phone | On a desk | | $100 | Marketers use the era’s phone, from desk phone to smartphone |
| Office | Fax machine | On a desk | | $300 | Marketers use a fax machine or its modern equivalent |
| Office | Copier | 1 × 2 | | $600 | −5% campaign cost in this office. Later versions include the plotter and large-format printer |
| Research room | Desk | 1 × 2 | | $300 | One per researcher |
| Research room | Computer | On a desk | | $500 | One per researcher. By decade |
| Research room | Chair | 1 × 1 | | $80 | One per researcher |
| Research room | Whiteboard | Wall | | TBD | Optional. No RP bonus in this test. |
| Research room | Reference bookshelf | 1 × 2 | | $300 | +5% team RP each, up to two per room |
| Meeting room | Meeting table with six chairs | 3 × 4 | 6 | $600 | One item. The tabletop is 3 tiles long and 2 wide. Three chairs along each long side add two rows to the width. Move, rotate, change and sell the entire set together. |
| Meeting room | Presentation board | 1 × 2, on a wall | | $300 | Optional. Progresses from blackboard to whiteboard, overhead projector, digital projector and large screen |
| Kitchen | Oven | 1 × 1 | 4 | $800 | |
| Kitchen | Fridge | 1 × 1 | 2 | $400 | Two units tall. Keep the space above it clear. |
| Kitchen | Mini fridge | 1 × 1 | | $200 | Separate compact model. Prototype price. |
| Kitchen | Dishwasher | 1 × 1 | | $300 | Fits alongside counters. Prototype price. |
| Kitchen | Microwave | 1 × 1 | 2 | $300 | Uses one clear counter slot. |
| Kitchen | Counter, base cabinet | 1 × 1 each | | $100 each | One centered slot. Slab variants include the counter base. |
| Kitchen | Kitchen island | 2 × 1 | | $200 | Two slots, one per tile. |
| Kitchen | Sink | 1 × 1 | | $100 | Decorative |
| Kitchen | Wall cupboard | 1 wall tile | | $100 | Blocks the entire worktop below. |
| Kitchen | Range hood | 1 wall tile | | $100 | Only above an oven. |
| Kitchen | Toaster | 1 × 1 | | $100 | Uses one clear counter slot. |
| Dining hall | Dining table | 2 × 2 | 2 | $200 | Buy empty. Up to four attached dining chairs, one per side. Service capacity remains a separate testing value. |
| Dining hall | Dining chair | 1 × 1 loose | | $60 | Buy separately. Attaching reserves both tiles along the chosen side. |
| Bathroom | Shower stall | 1 × 1 | 4 | $800 | One tile for every style. |
| Bathroom | Toilet | 1 × 1 | 2 | $400 | Leave the tile in front clear when freestanding. |
| Bathroom | Sink | 1 × 1 | 1 | $200 | |
| Bathroom | Toilet stall | 2 × 2 | | $200 | Prototype. Holds one separately purchased toilet. |
| Bathroom | Toilet roll | 1 wall tile | | $60 | Prototype. Mount independently on a free wall. Beside a toilet, use the left or right side only. |
| Bathroom | Bench | 2 × 1 | | $100 | Prototype. |
| Bathroom | Locker, cleaning cart | 1 × 1 | | $100 | Prototype price per item. |
| Bathroom | Urinal | 1 wall tile | | $200 | Prototype. |
| Bathroom | Hand dryer | 1 wall tile | | $100 | Prototype. |
| Bathroom | Privacy divider, soap dispenser, paper towels, towel rack | 1 wall tile | | $60 | Prototype price per item. |
| Library | Bookshelf | 1 × 2 | | $200 | Required |
| Library | Reading chair | 1 × 1 | | TBD | Required |
| Library | Reading table | 1 × 2 | | $150 | |
| Library | Reading lamp | 1 × 1 | | $50 | |
| Staff room | Couch (sofa) | 1 × 3 | | $400 | Required |
| Staff room | Coffee table | 1 × 2 | | $100 | |
| Staff room | TV | 1 × 2 | | $300 | Enrichment. By decade |
| Staff room | Arcade machine | TBD | | TBD | Enrichment |
| Staff room, kitchen, dining hall | Coffee bar | 2 × 1 | | $200 | Two counter slots. Prototype price. |
| Staff room, kitchen, dining hall | Coffee maker | 1 × 1 | | $200 | Uses one clear counter slot. |
| Staff room, kitchen, dining hall | Coffee supplies | 1 × 1 | | $40 | Small surface item. Prototype price. |
| Staff room, kitchen, dining hall | Vending machine | 1 × 1 | | $500 | Optional. Does not count as Enrichment |
| Reception | Reception desk | 3 × 2 | | $800 | Starts empty. A phone can be placed and removed separately. Computers and chairs cannot attach to this counter. |
| Reception | Waiting chair | 1 × 1 | | $60 | Optional visitor seating |
| Reception | Company logo sign | On a wall | | $300 | Shows your chosen logo |
| Any room | Plant, water cooler | 1 × 1 each | | $40 / $100 | Both give 5 supplemental points per item level. A cooler is required for mood. |
| Any room | Trash can | 1 × 1 | | Existing catalog price | Required for mood. A recycling bin qualifies. Bins give 0 points. |
| Any room | Rug | 2 × 3 standard, 1 × 2, 2 × 2, 3 × 3 or 1 × 9 | | $80 | Rotatable. Furniture can stand on a rug. |
| Any room | Wall art | 1 or 2 adjacent wall tiles | | $60 | Center at window height. |
| Various | Wall clocks, shelves, noticeboards and mirrors | 1 or 2 adjacent wall tiles | | $60 | Prototype price per item. Use the wall art placement rules. |
| Building | Room designation | At least 3 × 3 tiles | | Free | Mark or clear any size of room. No resale or collateral value. |
| Building | Interior wall | One tile edge | | $20 per edge | Pay once for each new edge, even when two rooms share it. Exterior walls come with the building. |
| Building | Door | One tile edge | | $100 | Count every door. No mood bonus. |
| Building | Window | One outer tile edge | | $150 | +2 target mood for each of the first 3 windows, up to +6 per room |
| Building | Stairs | 2 × 4 | | $2,000 | |
| Building | Elevator | 2 × 2 | | $10,000 | |

## Finance and loans

Rules in [Finances and Economy](Finances%20and%20Economy.md) · [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Research](Research.md) · [Offices](Offices.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Weekly operating cost | Staff wages + weekly rent + active mangaka installments | Cache per publisher. Use a list of active contracts. Exclude debt payments, one-off spending and marketing. Marketing counts toward [monthly operating profit](Finances%20and%20Economy.md#monthly-operating-profit). |
| Starting loan | Your uncle lends the full opening balance | One slot. Only this loan has 0% interest for 10 years. Repay the full principal over 120 months. |
| Starting loan payoff gift | $10,000 × [payoff gift multiplier](#difficulty-presets) | Pay once on full repayment, including early payoff. Independent of tutorial progress. Exclude bank and bailout loans. |
| Loan slots | Starting count by difficulty, 3 upgrades of +1 | Each active loan takes one. Free the slot on payoff. Ordinary borrowing requires a free slot. |
| Maximum per bank loan | Option D · starting base × 2 to the power of completed Loan Size upgrades + weekly costs × term weeks + 100% of item resale value | Three upgrades double the base only. Exclude cash. Apply limit individually. Do not subtract existing debt from this limit. |
| Loan term | 1 year initially. Research 2 years at prestige 2 and 5 years at prestige 4. | Terms are repayment periods. Calculate 48, 96 and 240 weeks at the current calendar. |
| Interest assets | Option C · item resale value + max(0, cash − outstanding bank principal) | Quote before each new loan. Exclude family debt. These assets affect only the surcharge. |
| Surcharge | 10 × bank principal ÷ adjusted assets, capped at 20 percentage points | Zero if no bank debt. With positive debt and nonpositive assets use 20. Add to the difficulty-adjusted base rate once. |
| Rate changes | Lock base plus surcharge at signing | Apply the additive research discount to the locked rate first, then temporary event points. Only the event adjustment expires. Recalculate payments for remaining months. Keep original payoff date. |
| Monthly loan repayment (calculated) | Balance × r ÷ (1 − (1 + r)^(−n)) | r is annual nominal rate ÷ 12 as a decimal. n is remaining months. At zero rate divide balance by n. Monthly payments are derived. |
| Early payoff | 5%, 10%, 50% or 100% of remaining balance | No fee. Partial repayment lowers the monthly amount and keeps the payoff date. Full repayment frees the slot. |
| Family bailout | Once per Campaign, 12-week reserve plus bank payoff | Forecast only installments actually due. Credit cash reserve only. Pay bank directly. Issue separate family loan even if temporarily over slot limit. |
| Bankruptcy | Warn on first negative week. Fail after 4 consecutive negative weeks. | Nonnegative cash breaks streak. Borrowing or accepting bailout resets countdown. Only tier 1 rivals can close. |
| Exploit tests | Five maximum Normal loans of $2.8M each can total $14M | 🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> Test repeated asset use, temporary expense increases and purchases financed by debt. Keep ordinary loans distinct from the bailout forecast. |

### Bank base rates after difficulty

| Decade | Easy base rate | Normal base rate | Hard base rate |
| --- | --- | --- | --- |
| 1980s | 2.5% | 5% | 7.5% |
| 1990s | 5% | 7.5% | 10% |
| 2000s | 7.5% | 10% | 12.5% |
| 2010s | 10% | 12.5% | 15% |
| 2020s | 12.5% | 15% | 17.5% |

**Tunable values.** Set the starting annual bank rate by difficulty and the decade increase separately. Custom uses the existing ×0.50–×2.00 slider on the Normal starting rate of 5% only. The default step is +2.5 percentage points from 1990 onward at each decade boundary. Apply the step only when quoting a new bank loan. Use the selected starting rate directly without a second difficulty multiplier.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Balance check.** Compare the starting spread and decade increase across difficulties, especially late-game borrowing with the [debt surcharge](Finances%20and%20Economy.md#bank-interest-surcharge). Family rates are independent.

### Base principal after Loan Size research

| Difficulty | Starting base | Loan Size I | Loan Size II | Loan Size III |
| --- | ---: | ---: | ---: | ---: |
| Easy | $31,250 | $62,500 | $125,000 | $250,000 |
| Normal | $25,000 | $50,000 | $100,000 | $200,000 |
| Hard | $18,750 | $37,500 | $75,000 | $150,000 |

### Repayment terms and unlocks

| Term | Weeks of expenses | Monthly payments | Availability |
| --- | ---: | ---: | --- |
| 1 year | 48 | 12 | From the start |
| 2 years | 96 | 24 | Research at prestige 2 |
| 5 years | 240 | 60 | Research at prestige 4 |

### Slots after research

| Difficulty | Starting slots | After Loan Slots I (prestige 2) | After II (prestige 3) | After III (prestige 4) |
| --- | ---: | ---: | ---: | ---: |
| Easy | 3 | 4 | 5 | 6 |
| Normal | 2 | 3 | 4 | 5 |
| Hard | 1 | 2 | 3 | 4 |

### Installments eligible for the bailout reserve

| Agreement | Amount to include |
| --- | --- |
| One-shot | Remaining installments due in the window, at most four |
| Per chapter | Weekly installments through the last covered chapter |
| Per arc | Weekly installments through the current arc’s end |
| Per time period | Weekly salary × covered weeks, up to 12, including paid time between titles |
| Per completed manga | Weekly installments through the forecast window or announced ending, whichever comes first. Keep the hidden target private. |

## Awards and prestige

Rules in [Awards](Awards.md) · [Prestige and Progression](Prestige%20and%20Progression.md) · [Mangaka](Mangaka.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Ceremony | Final week of December, 1 minute, skippable | Pause for the ceremony. Apply awards before annual ranking. 13 awards including 6 genre winners. |
| Eligibility | 6 chapters in year for series, 1 for mangaka or publisher | Include one-shots for people and companies. One genre per series. Up to 5 nominees. Solo winner automatic. Skip empty categories. |
| Scoring | 100 × value ÷ category leader, ±10% random adjustment | Omit all-zero metrics and redistribute weights. Zero for an empty score. Use each nominee’s own new fans. Alternative combines series gains. |
| Specialist awards | Art and Characters use 70% skill and 30% chapter quality | Annual means. Best Arc uses the highest completed arc score. |
| Permanent popularity | +15 first qualifying win, +7.5 per additional win | Ongoing series only. Include Mangaka of the Year for the active mangaka. Exclude Publisher of the Year. Bypass slowdown and chapter cap. |
| Temporary series awards | 4 elapsed weeks, +10% then +5 percentage points per extra win, maximum +30% | Cap each manga’s copies and new series fan bonus separately from its publisher’s new fan bonus. Five or more wins reach the cap. Same expiry for every win. |
| Award recruitment eligibility | 24 weeks, January–June | Mangaka or their work must win. Nominations and Publisher of the Year excluded. |
| Other rewards | Winning mangaka +10 motivation and +10 publisher relation once | Publisher of the Year adds 5% to publisher fans. Separate from four-week bonuses. |
| [Prestige precision](Prestige%20and%20Progression.md#point-precision) | 13A · Store fractional points as decimal | Rank at full precision. Default to whole points, rounding halves away from zero. Hover to see the exact decimal total. |
| [Monthly standings](Prestige%20and%20Progression.md#monthly-standings) | Rank out of all publishers, current tier, points, monthly change and movement lines | Rank is provisional. Fan points pending. Only year end changes tiers or applies movement rewards. |
| Annual fan points | Current fans before awards minus LastYearFans | Only one prior closing total. Update after ceremony, decade rewards and tier movement. Keep annual award fan gains distinct. |
| Starting points | 100 × current tier per year | Alternative 10 × tier. Reset annually. Compare publishers together. Rank by points then sales, net fan growth, average chapter quality, saved draw. |
| Tier distribution | Tiers 5 to 1 receive 10%, 15%, 30%, 25%, 20% | Advanced test only for custom bands. Floor and grant one minimum per band. Largest remainder with higher tier first on ties. |
| Movement | Maximum 2 tiers each way annually | Alternatives 1, 3 or uncapped. Promotion adds 2.5% publisher fans and relegation subtracts 2.5%, once. |
| Fallback ranking | Off. Match top and bottom 10% across adjacent tiers | Start at zero. Move only when lower publisher outscores upper. Keep separate from annual ranking. |

### Awards and prestige rewards

| Award | Prestige | Scoring |
| --- | ---: | --- |
| Publisher of the Year | +50 | All chapters published by the company |
| Mangaka of the Year | +30 | Score all chapters by the mangaka. [Credit one publisher](Awards.md#mangaka-and-publisher-awards) for prestige and base +10 relation by most chapters with the winner that year, then most copies sold with them that year, then a saved random draw. |
| Manga of the Year | +30 | All chapters of the series |
| Best New Series | +20 | Series that debuted this year |
| Best in genre (six awards) | +10 each | Rank Kodomo, Shonen, Shojo, Seinen, Josei and Gekiga separately |
| Best Art | +15 | Average Art score |
| Best Characters | +15 | Average Characters score |
| Best Arc | +15 | Highest score among arcs completed this year |

### Annual scoring weights

| Annual weights | Sales | Fans gained | Average quality |
| --- | ---: | ---: | ---: |
| Publisher, Mangaka and Manga of the Year | 50% | 35% | 15% |
| Best New Series and each genre award | 35% | 25% | 40% |

### Prestige points by performance

| Source | Points (placeholder) |
| --- | --- |
| Chapter quality above 70 | +1 per point above 70, per chapter |
| Chapter quality below 40 | -1 per point below 40, per chapter |
| Sales | +1 per $10,000 |
| Net annual fans gained | +1 per 1,000 |
| Net annual fans lost | -1 per 500 |
| Awards | [10–50 points per win](Awards.md#awards) |
| [Top three manga of the decade](Mangaka.md#publisher-decade-rewards) | 250, 150 or 100 by rank. Count the best placement in full and each additional placement at 50%. |

## Deferred options

Rules in [Ideas for Development](Ideas%20for%20Development.md)

Keep these off in the Campaign and demo. The [ideas document](Ideas%20for%20Development.md) keeps the longer proposals, examples and design questions. These controls are candidates for later builds.

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Content packs | Anime offers, studios, award campaigns, scandals, extra modes and markets | Timing, rewards, costs and eligibility remain undecided. Keep Japan-only Campaign active. |
| Rival behavior | AI loans, broader bankruptcy eligibility and difficulty-based bidding | Alternative rival bid and poaching frequency ×0.75 Easy and ×1.25 Hard. No change in the current presets. |
| Trend accuracy | Alternative 4-week report with 1,000 RP benchmark | Accuracy A = min(1, RP ÷ 1,000). Sample share between A and 2 − A times true share. No fixed time for the current RP-based project. |
| World generation | Topic or demographic trends, redistributing readers and dynamic topic allocation | Consider historical work for experienced mangaka and the older skill ranges below. |
| Staff and office | Pool lookup by due month, room-size worker caps, visible founder | Monthly scan remains active. Review at 500 staff or after adding 5–6 roles. |
| Endings | Variable Conclusion length of 5–10%, ordinary contract extension | Keep fixed 10% and the current notice choices for this test. |
| Recruitment | Alternate preferred prestige, introductions and Top 50 shortlist | Current direct offers require previous work together and positive relation. |
| Production | Hard editor ceiling 75 + 0.25 × editor genre expertise or a soft ceiling | Separate skill point targets, annual point sums and a dedicated one-shot arc remain alternatives. |
| Progression | Alternative prestige bands and relation XP curves | Use a single selected formula from the owning system. |
| Menus and delegation | Company history, rolling Top 50 periods, Management gates | Current ranking period is calendar year. Keep founder off-map. |
| Tutorial funding | Freeze deadline while earning cash or issue a shortfall loan | Current $11,000 gift stays one-time. |

### Earlier skill bands for comparison only

| Prestige | Burning Passion | Passion | Neutral (each) | Dislike | Hate |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 20 | 15 | 10 | 5 | 0 |
| 2 | 20–40 | 20–40 | 10–20 | 5 | 0 |
| 3 | 40–60 | 40–60 | 20–40 | 0–20 | 0–20 |
| 4 | 60–80 | 60–80 | 40–60 | 20–40 | 20–40 |
| 5 | 80–100 | 80–90 | 60–80 | 40–60 | 40–60 |

## Rival production difficulty

Read the following three controls once for all [active rival titles](Publishers.md#rival-series-simulation) at weekly close. In **Esc → Settings → Rival AI**, Game restores the campaign difficulty. Preset buttons load these defaults. Editing a slider activates Custom. Store overrides in roster snapshots. Each slider moves in whole percentage points.

| Rival setting | Custom range | Easy | Normal | Hard |
| --- | --- | ---: | ---: | ---: |
| Difficulty multiplier | 50–125% | 75% | 100% | 125% |
| Points per tick | 50–200% | 150% | 150% | 150% |
| Skill influence | 0–100% | 40% | 40% | 40% |

Skill influence scales only the two mood penalties and the stress deduction. A value of 0 removes these penalties. At 100% they have the same strength as the player formula. Genre expertise, work capacity, player actions and scores already published stay unchanged. The weekly allocation uses its own recovery rates below. These three sliders only affect the points calculation. Earlier snapshots retain their difficulty multiplier and adopt the trial defaults.

Multiply only the new contribution by both points controls. The default effective rates are ×1.125, ×1.50 and ×1.875 respectively. The [Unity preview](Prototype.md#rival-difficulty-test) uses the [level 1 recovery example](Publishers.md#ai-editor-targets). In Debug Mode, step the sample forward to compare the next week's allocation with the previous chapter's final quality.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Performance</strong></span> **Rival AI controls.** Profile both ordinary and release weeks with all presets, resets and saved overrides. See [Performance](Performance.md#rival-production-comparison).

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Rival difficulty trial.** Keep these defaults provisional. Track pass rates by mangaka tier, fan losses, rival market share, specialist scarcity and the difference from player outcomes across long campaigns and external playtests.

### AI editor targets

Approved prototype values for the [weekly calculation](Publishers.md#ai-editor-targets). Keep these separate from the existing three sliders and player work presets.

| Setting | Test value |
| --- | --- |
| Capacity B | 8 / 9 / 10 / 11 / 12 at editor levels 1 / 6 / 12 / 18 / 24 |
| Motivation and Inspiration minimum T | 30 + 70 × (level − 1) / 29, from 30 to 100 |
| Stress maximum | 100 − T, from 70 to 0 |
| Balanced shares | Production (B − 3) / B, each recovery 1 / B |
| Recovery and maintenance | Use exact shares. Preserve at least 25% production. |
| Work costs per capacity unit | 1 Motivation, 1 Inspiration and 1 Stress adjusted for Scheduling and mangaka genre level |
| Recovery per capacity unit | 2 + 0.05 × relevant skill + (B − 8) for each mood, 4.5 + (B − 8) for stress relief |
| Rival arc rate | ±10% once at arc start |
| [Rival chapter quality](Chapter%20Quality.md#rival-chapter-quality) | ±5% once after curve B and before rounding |

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **AI recovery and maintenance.** Check time to target, output while recovering and sustainable quality across editor levels. Vary starting conditions, recovery scaling and the 25% minimum.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **AI final quality.** Test ±5% against ±2%, ±10% and ±15% on the same chapters and seeds. Compare tier pass rates and fan losses near the cutoffs.

## Difficulty presets

Rules in [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Finances and Economy](Finances%20and%20Economy.md) · [Ideas for Development](Ideas%20for%20Development.md)

Choose **Easy**, **Normal**, **Hard** or **Custom**. The demo uses Normal, the baseline for testing. Custom retains its [underlying preset](#values-and-saved-presets).

**Custom sliders.** Player difficulty multipliers range from ×0.50 to ×2.00, with ×1.00 equal to Normal. Keep counts, fixed loan terms and world generation separate. The [payoff gift](Finances%20and%20Economy.md#starting-loan-payoff-gift) uses $10,000 as its base, giving a range of $5,000 to $20,000. The amounts in parentheses are previews.

The starting loan from your uncle funds the opening balance once and uses one loan slot. Only this loan has 0% interest over 10 years, including in Custom. Divide the starting loan by 120 to calculate the monthly repayment. Show it in Finances. Weekly office rent is a separate expense based on floor area, rent per tile and the rent multiplier.

- Overriding a difficulty setting changes the displayed label to Custom. Unlisted controls retain their Normal values. World generation is independent of difficulty. Adjusting world size, rival capacity, starting fans or event probabilities leaves the selected difficulty unchanged.
- Apply player difficulty modifiers once. Rivals follow [rival production difficulty](#rival-production-difficulty) for title production and use Normal for other difficulty fields. Use the [starting bank rate and decade step](#bank-base-rates-after-difficulty) before the debt surcharge. Apply the Custom multiplier only to the Normal starting rate. Use the listed loan amounts directly. Calculate the maximum loan slots from starting slots and completed upgrades.
- Scale copies before rounding and calculate revenue from those copies. Scale newly acquired fans once before the cap. Do not repeat the multiplier on conversions or scale existing fans. For example, $480 weekly rent becomes $360 on Easy or $600 on Hard.
- The RP modifier changes research output. RP requirements stay fixed. Scale positive work stress separately from recovery. Apply the XP modifier once to directly earned skill XP, excluding genre expertise and derived overall XP. These three controls can each be reset to ×1.
- When customizing, use whole counts for people, slots and titles. Keep minimums at or below maximums, probabilities within 0–100% and costs nonnegative. Normalize relative weights and require a nonzero total for each draw. Recalculate dependent previews after each change.

**18A update.** Shared world settings and market conditions apply to everyone. Keep [broader AI difficulty options](Ideas%20for%20Development.md#rival-difficulty-options) for later testing.

| Difficulty setting | Easy | Normal | Hard |
| --- | ---: | ---: | ---: |
| Starting loan from your uncle | $62,500 | $50,000 | $37,500 |
| Starting loan payoff gift | ×1.25 ($12,500) | ×1 ($10,000) | ×0.75 ($7,500) |
| Starting loan slots (including family loan) | 3 | 2 | 1 |
| Base borrowing limit per bank loan | $31,250 | $25,000 | $18,750 |
| Starting annual bank base rate (1980s) | 2.5% | 5% | 7.5% |
| Increase per decade for new bank loans | +2.5 points | +2.5 points | +2.5 points |
| Mangaka contract costs | ×0.75 | ×1 | ×1.25 |
| Weekly office rent | ×0.75 | ×1 | ×1.25 |
| Copies sold | ×1.25 | ×1 | ×0.75 |
| New fans | ×1.25 | ×1 | ×0.75 |
| Bailout loan annual interest | 3.75% | 5% | 6.25% |
| Bailout loan term | 7 years | 5 years | 3 years |
| Research output | ×1.10 | ×1 | ×0.90 |
| Player work stress gained | ×0.90 | ×1 | ×1.10 |
| Employee and mangaka skill XP | ×1.10 | ×1 | ×0.90 |
| [Rival difficulty multiplier](#rival-production-difficulty) | ×0.75 | ×1 | ×1.25 |
| Rival points per tick | 150% | 150% | 150% |
| Rival support skill influence | 40% | 40% | 40% |
