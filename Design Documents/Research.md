# Research

Researchers pool their work on permanent unlocks and annual market reports. See the [Research diagrams](Diagrams/Research.md#class-diagram).

## Researchers

- Research is available from the start. In the [scripted Superhero sequence](Game%20Modes%20and%20Tutorial.md#scripted-superhero-pitch), Mission 13 supplies the first researcher. Only that tutorial project receives double progress. Its price and deadline stay the same.
- Each researcher needs a complete workstation in a [research room](Offices.md#research-rooms). On [station loss](Offices.md#workstation-assignments), keep earned RP and pause only the affected contributions. A project with no eligible contributors makes no progress. Pay, XP, stress, mood and traits follow [Employees](Employees.md).
- Research skill ranges from 1 to 100. Use a flat rate of **Research skill × 1 RP per game week** before modifiers. At skill 70, this gives 70 RP per week, equivalent to 7 RP per tenth of a week. Prorate elapsed time without rolling individual contribution chances.
- Each research room has one team and one project slot. The team holds its assignment. Derive each project’s participating teams from those assignments. A team can work on either a permanent unlock or the annual report. Several teams can share a project across rooms and offices.
- Assign separate teams to simultaneous [pitch deadlines](Editors.md#pitches). Track cost and progress per unlock.

## Cost and speed

Charge once per project at the start, even when several teams contribute. Use the matching tier for each track level. When only RP is listed, use the standard cash cost for the required prestige tier. Explicit costs take priority.

**Research progress.** A permanent project stores its accumulated RP and references its node by a stable string ID. Read required RP from the campaign’s node definition. An annual report uses its own yearly requirement. Use GUIDs for active projects. Never assign a fixed research duration. Any time estimate must state the assumed researcher output. Pitch deadlines and loan repayment terms are separate game rules.

| Node or tier | Opens | Required RP | Cash |
| --- | --- | --- | --- |
| Topic | From the start | 100 | $10,000 |
| Genre | From the start | 200 | $30,000 |
| Tier 1 | 1980s or prestige 1 | 200 | $10,000 |
| Tier 2 | 1990s or prestige 2 | 500 | $25,000 |
| Tier 3 | 2000s or prestige 3 | 900 | $50,000 |
| Tier 4 | 2010s or prestige 4 | 1,400 | $100,000 |
| Tier 5 | 2020s or prestige 5 | 2,000 | $200,000 |

A prestige-gated node can only be started at that level or higher. Research already running finishes if you drop, and a researched node stays unlocked.

### Immediate completion

1. Count each eligible researcher once. Apply [mood productivity](Employees.md#mood) to their base rate. Apply the [room bonus](Offices.md#research-rooms) before pooling. Include the [difficulty setting](Settings.md#difficulty-presets), applicable world RP effects and the project’s [current event](Events.md#replacing-active-effects) once each. Only scripted Superhero research doubles progress. Preserve fractions.
2. Use the [shared clock](Calendar%20and%20Simulation.md#period-processors). While the rate is steady, the next possible completion is **remaining RP ÷ combined RP per week** weeks away. If that instant falls inside a work step, process the credit at that instant. Recalculate after staffing, room, skill or modifier changes, crediting elapsed work at the old rate first. A paused clock earns nothing. A zero-output project waits for a change.
3. Pool contributions for the same instant before testing completion. **Check every RP credit immediately.** At or above the requirement, cap progress, apply the unlock or report once, release the participating teams and notify waiting systems at that instant. Resolve credits before a deadline or year reset at the same instant. No extra credit at the end of the step or week. A new assignment can use only time after it starts.

**Early finish.** At 95/100 RP with 100 RP per week after modifiers, the last 5 RP take 0.05 weeks. The unlock is available 60% through the first of twelve ticks, at 5% of the week.

### Final contribution and XP

**16A · A, prototype.** For each project, let R be RP remaining before a credit and G the sum of all eligible contributions after modifiers for the same time interval. Skip zero output. Credit each researcher **their contribution × min(1, R ÷ G)**. The project receives exactly min(R, G). Discard any excess. Apply output modifiers once when calculating contributions. Give each contributor **1 base [Research XP](Employees.md#task-based-skill-xp) per 10 credited RP**. Keep fractions. Apply any departmental XP bonus once, after capping RP. Save partial progress so reloading cannot credit the same work again. Use the same rule for annual reports. Team order never determines XP.

| At 94/100 RP | Offered RP | Credited RP | Base Research XP |
| --- | ---: | ---: | ---: |
| Researcher A | 8 | 4 | 0.4 |
| Researcher B | 4 | 2 | 0.2 |
| Total | 12 | 6 | 0.6 |

### Per-chapter contract research

The first published one-shot makes **Per chapter contracts** available in Business. The project costs $10,000 and requires 200 RP. The [first tutorial invitation](Game%20Modes%20and%20Tutorial.md#first-tutorial-serialization-invitation) appears the week after both Superhero research and one-shot qualification are complete. Keep it available while the player researches the contract type, at the normal RP rate. For other qualifying one-shots, if the player receives a [serialization invitation](Contracts.md#serialization-research-window) while the contract type is locked, the player has two game weeks to finish the project for that invitation. Notify Contracts immediately on completion so it can enable **Negotiate now**.

The two weeks limit the direct opportunity. Research still completes at 200 RP. At 100 RP per week, a project starting from zero finishes exactly at the end of week two, before expiry. At 50 RP per week, it reaches 100 RP by the deadline and needs another 100 RP to unlock the contract type.

## Research nodes

The six branches are Genres and topics, Story arcs, Office, Business, Staff and Production. Use a stable string ID for each individual unlock and track level. Store completed node IDs once per publisher, including starting knowledge. Derive known genres, topics, filters, secondary-topic permission and completed track levels from those IDs. Keep pitch and serialization deadlines with the opportunities that use the unlock. Several opportunities can wait for one project without paying for it again.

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

### Staff recruitment

These projects use the standard cost for their required prestige tier. Recruitment upgrades must be completed in order. The minimum skill and trait filters unlock independently. The [candidate tier range](Employees.md#job-postings) is available from the start and follows current prestige.

| Project | Branch | Requires | Effect | RP | Cash |
| --- | --- | --- | --- | ---: | ---: |
| Recruitment I | Staff | Prestige 2 | Raise the [posting limit](Employees.md#job-postings) from 10 to 20 candidates | 500 | $25,000 |
| Recruitment II | Staff | Prestige 3 and Recruitment I | Raise the limit to 30 candidates | 900 | $50,000 |
| Recruitment III | Staff | Prestige 4 and Recruitment II | Raise the limit to 50 candidates | 1,400 | $100,000 |
| Minimum skill filter | Staff | Prestige 2 | Require a minimum rating in a selected skill | 500 | $25,000 |
| Trait filter | Staff | Prestige 3 | Require a specific trait | 900 | $50,000 |

## Starting knowledge

- **Genres and topics.** Unlock the two chosen genres. In a regular Campaign, pick three distinct topics, one suited to each genre and one neutral to both. If necessary, use a third topic neutral to the main genre. Reserve Superhero for its scripted pitch whenever the tutorial is enabled. The demo uses [fixed topics](Game%20Modes%20and%20Tutorial.md#tutorial-and-demo). Mark the three topics as researched before [generating fans](Fans.md#starting-topic-distribution). All other genres can be researched immediately.
- **Office.** Start with 1980s items. Research later upgrades in any room order. Equipment and benefits appear in [Offices](Offices.md#assets).
- **Business.** Start with only the [one-shot contract](Contracts.md#contract-types). Bank loans start with a one-year term. See [Finances](Finances%20and%20Economy.md#bank-borrowing-limit) for borrowing limits. Magazines are available immediately. Self-publishing is a separate permanent Business node at prestige 2. Apply the usual tier 2 cost and RP rules. Unlocking a format does not change old releases or contract types.

## Story arc research

Research each genre’s two arcs in [the listed order](Story%20Arcs.md#length-and-selection) after unlocking that genre. Neither requires Analysis.

Give each of the six base arcs and twelve genre arcs its own Analysis I–III track. Exclude Beginning and Conclusion. This gives 18 tracks and 54 Analysis nodes.

For example, Tournament Arc Analysis I, II and III cost 1,400 RP in total. Progress applies to Tournament across all titles and release schedules. It leaves War and all other tracks unchanged. Use the [schedule-adjusted lengths](Story%20Arcs.md#length-and-selection) for the current title. On a weekly schedule, Tournament Arc Analysis III reveals 55–63 chapters. Research improves guidance without changing the underlying length rules.

## Annual market trend research

1. Research [Market Trend Analysis](#research-nodes) once in Business at prestige 1 or higher. Only this unlock appears in the tree. It enables the annual room action without revealing the trends.
2. At the start of each year, clear the previous year’s discovery status. Select **Research Market Trends** in a functional research room and assign its team to the current year’s report. The player can start later in the year, including after buying the unlock. The action uses the room’s project slot.
3. Contribute **800 RP** per publisher for that year using normal team output and room bonuses. Multiple teams can share one report. There is no separate cash fee for this action in the prototype. For example, a single researcher at skill 50 with no modifiers generates 50 RP per week, so 800 RP would take 16 weeks.
4. Reveal the [current major and minor trends](Trends.md#current-design) together for the rest of that year. Research never changes the selected genres or their effects. Disable repeat research once complete. Save the report year and progress separately from permanent unlocks. A shared report uses one project ID across all contributing teams. For testing, unfinished progress expires at the year boundary.

## Systems outside the tree

- [Marketing channels](Marketing.md#channels-by-decade) unlock automatically by decade.
- [Rival publishers](Publishers.md#ai-publishers) receive automatic unlocks.

## Related documents

[Employees](Employees.md), [Editors](Editors.md), [Offices](Offices.md), [Contracts](Contracts.md)
