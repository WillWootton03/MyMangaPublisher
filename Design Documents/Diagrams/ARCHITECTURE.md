# My Manga Publisher — System Architecture

How the game's systems fit together, drawn from the design documents. Each box names the system that owns that step in bold; its color shows the system's group.

| Color | Group | Systems |
| --- | --- | --- |
| Gray | Setup and time | Settings, Game Modes and Tutorial, Calendar and Simulation, Performance |
| Purple | People | Employees, Editors, Teams, Mangaka, Relationships |
| Blue | Publishing a series | Contracts, Manga, Story Arcs, Chapter Quality |
| Green | Audience and revenue | Fans, Trends, Sales, Marketing |
| Orange | Company operations | Offices, Research, Finances and Economy |
| Red | Competition and events | Publishers, Events, Awards, Prestige and Progression |

For the interactive version with tabs, open [architecture.html](architecture.html).

## Contents

- [System map](#system-map)
- [Core gameplay loop](#core-gameplay-loop)
- [Simulation dispatch](#simulation-dispatch)
- [Game clock: what runs when](#game-clock-what-runs-when)
- [From pitch to signed contract](#from-pitch-to-signed-contract)
- [Publishing a chapter](#publishing-a-chapter)
- [Series lifecycle: arcs and endings](#series-lifecycle-arcs-and-endings)
- [Mangaka career and retirement](#mangaka-career-and-retirement)
- [Staff and teams](#staff-and-teams)
- [Money and company growth](#money-and-company-growth)
- [Year end: awards, prestige, trends](#year-end-awards-prestige-trends)
- [Rival publishers](#rival-publishers)

## System map

Every system in the game, colored by the six groups the overview document uses. Arrows show only the main hand-offs; the other tabs show how they work in detail. Calendar and Simulation dispatches work across systems. Performance measures each batch. The dispatch view shows how the manager selects eligible work.

```mermaid
flowchart TD
  SET["<b>Settings</b><br/>tunable values for every system"]
  GM["<b>Game Modes and Tutorial</b><br/>new-game setup, missions, achievements"]
  CAL["<b>Calendar and Simulation</b><br/>weekly, monthly, yearly ticks and reports"]
  SET --> GM --> CAL
  CAL --> SIM["SimulationManager"]
  SCH["SimulationScheduler"] -->|due jobs| SIM
  ACTIVE["ActiveCollections"] -->|recurring work| SIM
  SIM -.-> PERF["<b>Performance</b><br/>timings and alerts"]
  OFF["<b>Offices</b><br/>buildings, rooms, workstations"]
  EMP["<b>Employees</b><br/>hiring, pay, mood, stress, aging"]
  TEAM["<b>Teams</b><br/>senior editors, delegation"]
  ED["<b>Editors</b><br/>scouting, pitches, guidance"]
  MK["<b>Mangaka</b><br/>skills, traits, stress, careers"]
  REL["<b>Relationships</b><br/>three relation scores"]
  CON["<b>Contracts</b><br/>negotiation, bidding, renewals"]
  ARC["<b>Story Arcs</b><br/>arc choice and fit"]
  CQ["<b>Chapter Quality</b><br/>production points to a score"]
  MAN["<b>Manga</b><br/>series, popularity, endings"]
  TR["<b>Trends</b><br/>yearly genre boosts"]
  MKT["<b>Marketing</b><br/>launch and running campaigns"]
  FAN["<b>Fans</b><br/>series, mangaka, publisher fans"]
  SAL["<b>Sales</b><br/>copies, revenue, Top 50"]
  FIN["<b>Finances and Economy</b><br/>ledger, loans, bankruptcy"]
  RES["<b>Research</b><br/>permanent unlocks, trend report"]
  AW["<b>Awards</b><br/>13 December awards"]
  PRE["<b>Prestige and Progression</b><br/>tiers 1–5"]
  PUBS["<b>Publishers</b><br/>10–200 AI rivals"]
  EVT["<b>Events</b><br/>random and world events"]
  OFF -->|desks cap staff| EMP
  EMP -->|staff rules| ED
  TEAM -->|delegated decisions| ED
  ED -->|pitches| CON
  MK -->|signs| CON
  REL -->|acceptance odds| CON
  CON -->|signed series| MAN
  ED -->|level and expertise| CQ
  MK -->|skills and moods| CQ
  ARC -->|arc fit| CQ
  CQ -->|chapter score| MAN
  MAN -->|genre, topics, score and prior arc mean| FAN
  MAN -->|score, Hype, format and dates| SAL
  FAN -->|readers, followers and overlap| SAL
  SAL -->|buyers by source and format| FAN
  TR -->|bigger audiences| FAN
  MKT -->|boosts| SAL
  SAL -->|revenue| FIN
  MAN -->|yearly results| AW
  AW -->|prestige points| PRE
  RES -->|unlocks contract types, topics, arcs| CON
  PRE -.->|unlocks tiers| OFF
  PUBS -->|sign and manage agreements| CON
  EVT -.->|illness| MAN
  EVT -.->|economy| SAL
  EVT -.->|readership| FAN
  classDef setup fill:#eef1f5,stroke:#64748b,stroke-width:1.5px,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,stroke-width:1.5px,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,stroke-width:1.5px,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,stroke-width:1.5px,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,stroke-width:1.5px,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,stroke-width:1.5px,color:#1f2328
  class SET,GM,CAL,SIM,SCH,ACTIVE,PERF setup
  class OFF,FIN,RES co
  class EMP,TEAM,ED,MK,REL people
  class CON,ARC,CQ,MAN pub
  class TR,MKT,FAN,SAL aud
  class AW,PRE,PUBS,EVT comp
```

**Reading the map**
  - Editors, marketers and researchers are all Employees; the Editors box adds the editor-specific rules.
  - Rivals use the same Sales, Fans, Awards and Prestige rules as you, so they connect to almost everything. The *Rival publishers* tab shows that without cluttering this map.
  - Ideas for Development holds deferred features (anime adaptations, scandals, sandbox mode, rival loans, a company history menu). They are not part of the current architecture, so they are not drawn.

## Core gameplay loop

The player's loop in its simplest form, matching the five steps in the overview document.

```mermaid
flowchart TD
  A["<b>Employees</b> and <b>Offices</b><br/>hire staff, give them desks"] --> B["<b>Editors</b><br/>scout and pitch mangaka"]
  B --> C["<b>Contracts</b><br/>negotiate and sign"]
  C --> D["<b>Story Arcs</b> and <b>Chapter Quality</b><br/>choose arcs, produce chapters"]
  D --> E["<b>Sales</b> and <b>Fans</b><br/>each release earns money and readers"]
  E --> F["<b>Finances</b><br/>cash in the weekly ledger"]
  F --> G["Reinvest in <b>Offices</b>, <b>Research</b>,<br/><b>Marketing</b> and more staff"]
  G --> A
  E --> H["<b>Awards</b> and <b>Prestige</b><br/>each December"]
  H -->|higher tiers unlock better staff, offices, research| G
  classDef setup fill:#eef1f5,stroke:#64748b,stroke-width:1.5px,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,stroke-width:1.5px,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,stroke-width:1.5px,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,stroke-width:1.5px,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,stroke-width:1.5px,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,stroke-width:1.5px,color:#1f2328
  class A,B people
  class C,D pub
  class E aud
  class F co
  class H comp
```

## Simulation dispatch

[Calendar and Simulation](../Calendar%20and%20Simulation.md#simulation-components) owns the clock and reporting. [Component diagrams](Calendar%20and%20Simulation.md) show the class responsibilities.

```mermaid
flowchart TB
  CLOCK["<b>Calendar and Simulation</b><br/>week, step and phase"] --> M["SimulationManager"]
  S["SimulationScheduler<br/>work due now"] --> M
  A["ActiveCollections<br/>eligible records"] --> M
  M --> W1["WeeklyProcessor"]
  M --> M1["MonthlyProcessor"]
  M --> Y1["YearEndProcessor"]
  W1 --> R["System resolvers<br/>one batch per task"]
  M1 --> R
  Y1 --> R
  R --> C["Commit results and update membership"]
  C --> Q["Reports at the relevant close"]
  M -.-> P["<b>Performance</b><br/>timings, counters and alerts"]
  R -.-> P
```

The manager runs the [period processors](../Calendar%20and%20Simulation.md#period-processors) in weekly, monthly, then yearly order when due. Each processor owns one ordered list of calls. Resolvers process selected batches. Update membership when state changes. Recheck scheduled work before applying it, then commit each effect once. Follow the [performance targets](../Performance.md#timing-targets) and [alert rules](../Performance.md#failure-rules). Each system diagram records its trigger, eligible records and failure check.

## Game clock: what runs when

At 1× each week has 8 seconds for arrival, 30 seconds for 12 work ticks and 8 seconds for departure. Only work dispatches ticks. Finish the week, then close the month, then run year end. December week 4 releases count toward that year’s awards. The game pauses only for decisions the player has not delegated.

**Setup:** Settings (difficulty) → Game Modes and Tutorial (world, economy, rivals, genres, topics) → Calendar (January 1980, prestige 1, uncle's office, pick 1 of 3 editors)

**Every week**

1. **Chapter Quality** and **Research** — advance player production and credit staffed projects during the twelve ticks. Apply credits before simultaneous deadlines.
1. **Publishers** — close player production and run [rival production](Publishers.md#rival-production) once at weekly close, including weeks between releases.
1. **Manga** — resolve due releases using each rival’s saved score. Check missed slots, then expire due marketing campaigns.
1. **Offices**, **Employees** and **Mangaka** — check player facilities once, settle work, support XP and recovery.
1. **Events** — resolve series events on ticks, then weekly triggers until three total.
1. **Contracts** and **Finances** — advance agreements once per publisher, post installments and remaining charges, refresh expenses and check cash.

**Every 4th week · month end**

1. **Sales** and **Contracts** — rank all four weeks of releases and queue sales-only invitations.
1. **Events** — check break requests once per eligible mangaka.
1. **Employees** — apply employment relations and replace candidates unemployed for 12 months.
1. **Editors** and **Publishers** — roll pitches with capacity and settle due rival moves.
1. **Fans** — apply 1% drift to unprotected genre and age groups.
1. **Finances** and **Calendar** — collect loan payments, close the ledger and issue the monthly report.

**Every 48th week · year end**

1. **Prestige** — fan points from net fan change
1. **Awards** — December ceremony
1. **Mangaka** — Legends and decade rewards (decade ends only)
1. **Prestige** — rank publishers, promote and relegate
1. **Trends** and **Events** — archive the closing trends. Prepare new trends and events only for a playable next year.
1. **Calendar** — year-end news

**Every 10 years**

1. **Calendar** — report the past decade, including the final 2020–2029 review.
1. **Marketing** and **Research** — on entry into a playable decade, update presentation, unlock channels and make the new office equipment researchable.
**Campaign ends** in December 2029 with final standings, or after 4 weeks of negative cash (bankruptcy).

**Notes**
- Close each applicable period in order. Decade rewards fall inside the annual sequence before ranking. See [year end](#year-end-awards-prestige-trends).

## From pitch to signed contract

How a new manga reaches the player and gets signed. Most titles arrive as editor pitches; the player can also approach a mangaka they have signed before.

```mermaid
flowchart TD
  A["<b>Editors</b><br/>monthly roll per editor<br/>chance = free slots ÷ total slots"] --> B{"Rested salaried mangaka<br/>between series?"}
  B -->|yes| C["Compare only that mangaka's ideas"]
  B -->|no| D["<b>Editors</b><br/>choose genre and topic pools<br/>known genre 80%, known topic 70%, search filters"]
  C --> E
  D --> E["<b>Editors</b><br/>evaluate up to 7 ideas by Effective Scouting<br/>present the single best pitch"]
  E --> F{"Player decides, or a<br/><b>Teams</b> senior editor if delegated"}
  F -->|decline| G["<b>Relationships</b><br/>rejection penalty if signed before"]
  G --> H["<b>Publishers</b><br/>pitch meets rival’s quality threshold<br/>and a qualified editor has room"]
  F -->|accept| I["<b>Manga</b><br/>roll the hidden story length"]
  I --> SC{"Current salary covers this title?"}
  I -.-> K["<b>Research</b> deadlines start together<br/>2 weeks per unknown topic, 4 for a genre"]
  SC -->|yes| R
  SC -->|no| L["<b>Contracts</b> negotiation<br/>asking tier from personal fans and last quality<br/>exact pay, type and duration requested"]
  L --> N{"Offer score<br/>up to 3 offers"}
  N -->|"−100 or lower"| O["Walk away<br/><b>Relationships</b> −10"]
  N -->|"above −100 and below 100"| P{"Attempt 1 or 2?"}
  P -->|no| FAIL["Close unsigned"]
  P -->|yes| CH{"Positive score and<br/>percentage roll succeeds?"}
  CH -->|no| RETRY["Use the next attempt"]
  RETRY --> N
  CH -->|yes| Q
  N -->|"100 or higher"| Q["<b>Contracts</b> signed"]
  Q --> NEW["<b>Finances</b> add new agreement to payroll once"]
  NEW --> R["<b>Relationships</b> new-title gain<br/><b>Editors</b> slot assigned"]
  R --> J{"Required research complete?"}
  K -.-> J
  J -->|pending| WAIT["Wait for research<br/>Check credits before expiry"]
  WAIT -->|on time| S
  WAIT -->|miss| STOP{"Salary already covered<br/>the pitch at acceptance?"}
  STOP -->|yes| REST["Drop proposal · resume paid rest<br/>No fee or relation penalty"]
  STOP -->|no| ENDDEAL["Cancel the new agreement once"]
  J -->|yes| S["<b>Marketing</b><br/>optional launch campaign"]
  S --> T["Proceed with eligible production<br/>see Publishing a chapter"]
  subgraph ALT["Approaching a mangaka yourself"]
    direction TB
    U["<b>Sales</b> Top 50, later catalog approach or profile"] --> V{"Available, signed together before<br/>and relation above 0?"}
    V -->|no| X["Blocked"]
    V -->|yes| Y2["<b>Contracts</b> weekly bidding, up to 3 weeks<br/>rivals reserve a qualified editor and bid"]
    Y2 -->|nobody signs| Z["<b>Mangaka</b><br/>4-week stress break, offers blocked"]
  end
  Y2 -->|you win| Q
  classDef setup fill:#eef1f5,stroke:#64748b,stroke-width:1.5px,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,stroke-width:1.5px,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,stroke-width:1.5px,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,stroke-width:1.5px,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,stroke-width:1.5px,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,stroke-width:1.5px,color:#1f2328
  class A,D,E,G,R,Z,F people
  class H comp
  class I,L,Q,Y2 pub
  class K co
  class S,U aud
```

**Notes**
- The player starts with one-shots. [Research](../Research.md#research-nodes) makes per-chapter contracts researchable after the first one-shot. Per-arc, salary and whole-title research open at prestige 2, 3 and 4.
- [Direct negotiation](../Contracts.md#acceptance-score) rejects scores of 0 or less without a roll. Each retry consumes the next attempt. Missions 9 and 11 use [guided offers](../Game%20Modes%20and%20Tutorial.md#guided-one-shot-negotiations).

## Publishing a chapter

What happens during production and in what order a release resolves. The order matters: sales are calculated before new fans are added.

```mermaid
flowchart TD
  I1["<b>Mangaka</b><br/>skills, moods, stress,<br/>genre level, traits"] --> P
  I2["<b>Editors</b><br/>8–12 usable ticks,<br/>genre expertise ±20%, overload"] --> P
  I3["<b>Story Arcs</b><br/>arc fit, length, repetition"] --> P
  I4["<b>Research</b> and <b>Events</b><br/>bonuses, illness, writer's block"] --> P
  P["<b>Chapter Quality</b> · player production tick<br/>rate × two mood factors × adjusted modifier, minimum zero"]
  P --> R1["1 · <b>Chapter Quality</b><br/>150 / 270 / 480 target · curve B<br/>rivals only · ±5% before rounding<br/>100 only at target"]
  AI["<b>Rivals</b> · weekly production share<br/>bank points until due"] --> R1
  R1 --> R2["2 · <b>Manga</b><br/>retain prior arc mean · update popularity<br/>include launch bonus once"]
  R2 --> R3["3 · <b>Fans</b><br/>series, publisher only and outside<br/>new titles start with zero followers"]
  R3 --> R4["4 · <b>Sales</b><br/>schedule on outside demand only<br/>cap, apply delay, round · copies × format price"]
  R4 --> R5["5 · <b>Fans</b><br/>convert non-series buyers · tier and arc losses<br/>then mangaka and publisher conversions"]
  R5 --> R6["6 · Progress<br/><b>Mangaka</b> skill and genre XP · editor XP<br/><b>Relationships</b> gains · <b>Prestige</b> points · <b>Awards</b> yearly totals"]
  MKT["<b>Marketing</b><br/>one running campaign result"] -.-> R4
  MKT -.-> R5
  R4 -.->|revenue| FIN["<b>Finances</b><br/>weekly ledger"]
  TRD["<b>Trends</b><br/>+10% new fans in trending genres"] -.-> R5
  R6 --> OS{"One-shot?"}
  OS -->|yes| DONE
  OS -->|no| Q{"Last chapter<br/>of the arc?"}
  Q -->|no| NX["Next chapter"]
  Q -->|yes| AB["<b>Fans</b> arc completion bonus<br/><b>Relationships</b> +3 editor–mangaka"]
  AB --> Q2{"Was it the<br/>Conclusion arc?"}
  Q2 -->|yes| DONE["<b>Manga</b> Completed<br/>see Series lifecycle"]
  Q2 -->|no| NA["<b>Manga</b> ending check, then eligible arc<br/>see Series lifecycle"]
  classDef setup fill:#eef1f5,stroke:#64748b,stroke-width:1.5px,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,stroke-width:1.5px,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,stroke-width:1.5px,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,stroke-width:1.5px,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,stroke-width:1.5px,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,stroke-width:1.5px,color:#1f2328
  class I1,I2 people
  class I3,P,DONE,NA pub
  class I4,FIN co
  class MKT,TRD,AB aud
```

**Notes**
- Sales uses specialty, campaign, award, economy, difficulty, Legend and schedule modifiers. One-shots earn chapter rewards and the manga completion relation gain. They skip the arc bonus and arc relation gain.
- Rivals accumulate [weekly points](../Publishers.md#rival-series-simulation). At release they apply curve B, vary the unrounded quality by ±5%, round once and reuse that score in steps 2–6.

## Series lifecycle: arcs and endings

A series runs arc by arc until it is Completed, Canceled or Discontinued. Poor sales alone never end a series.

```mermaid
flowchart TD
  A["<b>Contracts</b> signed"] --> OS{"One-shot?"}
  OS -->|yes| OS1["4 production weeks, publish once<br/>then Completed"]
  OS1 --> OS2{"Quality 60+ at release or monthly top 25%<br/>by copies, including all cutoff ties?"}
  OS2 -->|first qualification| HOLD{"Mission 10 in active tutorial?"}
  HOLD -->|yes| GUIDE["Reserve original mangaka<br/>Prompt week after qualification and Mission 14"]
  GUIDE -->|contract type locked| KEEP["Wait without expiry during tutorial"]
  GUIDE -->|unlocked| READY
  KEEP -->|unlocked| READY
  GUIDE -->|decline| OS5
  KEEP -->|decline| OS5
  HOLD -->|no| OS3["One prompt the week after qualification"]
  OS3 -->|unlocked| READY["Enable Negotiate now"]
  OS3 -->|locked| WAIT["2 weeks to finish per-chapter research"]
  WAIT -->|on time| READY
  WAIT -->|missed| MARKET["Open market immediately"]
  MARKET --> OS6
  READY -->|click| OS4["Direct negotiation · up to 3 offers"]
  OS3 -->|decline| OS5["4-week break"]
  OS4 -->|ends unsigned| OS5
  OS5 --> OS6["Later approach · weekly bidding if eligible"]
  OS4 -->|sign| B
  OS6 -->|win| B
  OS -->|no| B["<b>Story Arcs</b><br/>Beginning arc"]
  B --> C["Arc runs chapter by chapter"]
  C --> D{"Arc ends at or past 90%<br/>of the hidden length?"}
  D -->|no| E["<b>Story Arcs</b><br/>editor shows 3 proposals with fit estimates<br/>player picks one and locks its length"]
  E --> C
  D -->|yes| F["<b>Manga</b> ending notice<br/>Conclusion arc = 10% of the hidden length"]
  F --> G{"<b>Contracts</b><br/>Conclusion covered?"}
  G -->|active agreement| H["Conclusion arc<br/>extend only if coverage runs out during it"]
  H --> I["Completed"]
  G -->|contract ends here| J{"Player: Continue<br/>or Discontinue?"}
  J -->|continue| COVER{"Chapter or salary terms confirmed<br/>or new arc deal signed?"}
  COVER -->|yes| H
  COVER -->|no| K
  J -->|discontinue| K["Discontinued"]
  C -.->|ordinary expiry mid-arc| L{"<b>Contracts</b> renewed?<br/>Check positive relation"}
  L -->|yes| C
  L -->|no| K
  C -.->|publisher cancels| M["Canceled<br/>20% fee, <b>Relationships</b> −30 or −50"]
  C -.->|illness, break, burnout| PZ["Still Ongoing, release slips<br/><b>Manga</b> paused-manga alert after more than one week"]
  PZ -.-> C
  I --> AR
  K --> AR
  M --> AR
  AR["<b>Fans</b> archive the title<br/>loss from remaining contributions<br/>Completed 0% · Discontinued 30% · Canceled 70%<br/>retain lifetime gains and chapter scores"]
  AR --> MK["<b>Mangaka</b><br/>between series or free agent<br/>see Mangaka career"]
  classDef setup fill:#eef1f5,stroke:#64748b,stroke-width:1.5px,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,stroke-width:1.5px,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,stroke-width:1.5px,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,stroke-width:1.5px,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,stroke-width:1.5px,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,stroke-width:1.5px,color:#1f2328
  class A,OS3,B,E,F,G,L pub
  class AR aud
  class MK people
```

## Mangaka career and retirement

A mangaka's life from creation to retirement. They work on one title at a time and keep their skills, genre experience and personal fans across publishers.

```mermaid
flowchart TD
  A["<b>Mangaka</b> created<br/>Dynamic world: random · Historical: fixed debut year<br/>6 skills with hidden caps, passions, 1–3 traits, genre likes"] --> C["Available"]
  C -->|pitched by an editor| D["<b>Editors</b><br/>present pitch and reserve slot"]
  C -->|Top 50 or later catalog approach| E["<b>Contracts</b><br/>weekly bidding against rivals"]
  E -->|nobody signs| SB["4-week stress break, then Available again"]
  D --> F["<b>Contracts</b><br/>signed with a publisher"]
  E -->|signed| F
  F --> G["<b>Mangaka</b> working on one title<br/>stress builds; at 100 a burnout hiatus until 30 or lower<br/>skill and genre XP"]
  G -.->|a title in the decade's top 3| LG["<b>Mangaka</b> Legend<br/>+15 starting popularity, 10× pay"]
  G --> LAST["Resolve any due advance bids once"]
  LAST --> ENDTERM{"Retirement pending at expiry?"}
  ENDTERM -->|no| H{"Contract ends"}
  ENDTERM -->|yes| R5
  H -->|renewal| F2["Signed again: back to working"]
  H -->|pending advance agreement| CHECK{"Available, affordable and editor ready?"}
  CHECK -->|yes| F2
  CHECK -->|no| U
  G -->|series ends with salary remaining| BS["Rest between series<br/>below 20 stress, next successful pitch has priority"]
  BS -->|covered title accepted| G
  BS -->|term ends| LAST
  H -->|unsuccessful contest| BR["Serve any remaining recruitment break"]
  BR --> U
  H -->|no contest and no renewal| U["Available again"]
  R1["From 55 · annual skill decline and birthday check<br/>Use the employee age tables"]
  R1 --> R3{"Retirement confirmed?"}
  R3 -->|not due| KEEP["Continue career"]
  R3 -->|yes, under contract| R4["Block new deals and wait for actual expiry<br/>including salary and Conclusion coverage"]
  R4 -->|coverage ends| ENDTERM
  R3 -->|yes, free| R5["<b>Mangaka</b> retires · keep title history"]
  R5 --> NEWFACE["Immediately generate one new mangaka aged 18–35"]
  classDef setup fill:#eef1f5,stroke:#64748b,stroke-width:1.5px,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,stroke-width:1.5px,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,stroke-width:1.5px,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,stroke-width:1.5px,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,stroke-width:1.5px,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,stroke-width:1.5px,color:#1f2328
  class A,D,G,LG,R5 people
  class E,F pub
```

**Retirement and recruitment**
- [Mangaka retirement](../Mangaka.md#retirement-and-replacement) uses employee probabilities on birthdays from 55 through 70. A confirmed retirement blocks renewals and new contracts. Generate one new mangaka immediately on retirement.
- [Historical debuts](../Mangaka.md#getting-mangaka) use scheduled fictional counterparts and require editor capacity.

## Staff and teams

Editors, marketers and researchers share one set of employee rules. Office workstations cap how many you can hire.

```mermaid
flowchart TD
  A["<b>Employees</b> job posting<br/>fee, tier range up to current prestige, 1–2 weeks"] --> B["Shared candidate pool<br/>rivals hire from it too"]
  RC["<b>Offices</b> reception<br/>rare walk-in candidates"] -.-> B
  RS["<b>Research</b><br/>more candidates, skill and trait filters"] -.-> A
  B --> C{"<b>Offices</b><br/>free workstation?"}
  C -->|no| CX["Build rooms or move office first"]
  C -->|yes| D["Hire and assign a role"]
  D --> E1["<b>Editors</b><br/>1–4 manga slots by level"]
  D --> E2["<b>Marketing</b><br/>one campaign per slot"]
  D --> E3["<b>Research</b><br/>one team per research room"]
  E1 --> T["<b>Teams</b><br/>full game only · appoint a lead and assign a room,<br/>delegate chosen decisions"]
  D --> WK
  subgraph WK["Every week"]
    direction TB
    W1["Missing essentials force mood to 0<br/>Otherwise use the room score for the occupied tier<br/>and individual effects"] --> W2["Productivity and stress"]
    W2 --> W3["Stress 100: paid burnout leave<br/>until 30 or lower"]
    W4["Overall level increases → check pay<br/>Request only if calculated pay exceeds agreed pay<br/>Refusal may lead to resignation"]
  end
  WK --> OUT
  subgraph OUT["Ways an employee leaves"]
    direction TB
    O1["Poached: you can counter only if<br/><b>Relationships</b> score is above 50"]
    O2["Dismissed, no fee"]
    O3["Retires at 55–70<br/>after six months' notice"]
    O4["May resign after a refused raise"]
  end
  OUT --> ROLE{"Former role?"}
  ROLE -->|editor| U["<b>Editors</b><br/>apply team leadership changes first"]
  ROLE -->|marketer| AM["<b>Marketing</b><br/>suspend and unassign campaigns"]
  ROLE -->|researcher| AR["<b>Research</b><br/>stop only their contribution"]
  W3 --> WL["Keep assignments and pay<br/>pause work for four weeks<br/>resume after recovery"]
  U --> V{"Team delegates<br/>reassignment?"}
  V -->|no| V1["Game pauses<br/>player reassigns or hires"]
  V -->|yes| V2["Lead reassigns<br/>auto-hires if enabled"]
  V1 -->|still uncovered| PM["<b>Manga</b><br/>pause only uncovered titles<br/>alert after more than one week"]
  V2 -->|still uncovered| PM
  O1 -.-> NEXT["Transfer to hiring publisher"]
  O2 -.-> POOL["Return to pool<br/>replace after 12 months unemployed"]
  O4 -.-> POOL
  classDef setup fill:#eef1f5,stroke:#64748b,stroke-width:1.5px,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,stroke-width:1.5px,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,stroke-width:1.5px,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,stroke-width:1.5px,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,stroke-width:1.5px,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,stroke-width:1.5px,color:#1f2328
  class A,E1,T,U people
  class RC,RS,E3,C co
  class E2 aud
  class PM pub
```

**Office effects**
- [Library and reception](../Offices.md#rooms) improve editor skill XP and walk-in recruitment. Their amounts are still unset.

## Money and company growth

Cash is tracked weekly. Spending on offices, research, marketing and staff is how the company grows; loans and the uncle's bailout are the safety nets before bankruptcy.

```mermaid
flowchart TD
  subgraph IN["Money in"]
    I1["<b>Sales</b><br/>chapter revenue"]
    I2["<b>Game Modes</b><br/>tutorial and payoff gifts"]
    I3["<b>Offices</b><br/>item resale at 60%"]
  end
  subgraph OUTF["Money out"]
    O1["<b>Employees</b><br/>wages, posting fees"]
    O2["<b>Contracts</b><br/>mangaka installments"]
    O3["<b>Offices</b><br/>rent, rooms, furniture"]
    O4["<b>Marketing</b><br/>campaigns"]
    O5["<b>Research</b><br/>project costs"]
  end
  I1 --> CASH
  I2 --> CASH
  I3 --> CASH
  O1 --> CASH
  O2 --> CASH
  O3 --> CASH
  O4 --> CASH
  O5 --> CASH
  CASH["<b>Finances</b><br/>weekly ledger, monthly report"] --> Q{"Cash below 0?"}
  Q -->|no| G["Reinvest in <b>Offices</b>, <b>Research</b>,<br/><b>Marketing</b> and more <b>Employees</b>"]
  PR["<b>Prestige</b> tier"] -.->|unlocks office tiers, research nodes, candidate tiers| G
  Q -->|yes| CD["<b>Finances</b><br/>pause, warn, 4-week countdown"]
  CD --> L1["Bank loan<br/>needs a free slot, rate rises with debt<br/>monthly repayments"]
  CD --> L2["Family bailout, once<br/>clears bank loans + 12-week reserve"]
  CD --> BK["Still negative after 4 weeks<br/>bankruptcy, Campaign ends"]
  classDef setup fill:#eef1f5,stroke:#64748b,stroke-width:1.5px,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,stroke-width:1.5px,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,stroke-width:1.5px,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,stroke-width:1.5px,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,stroke-width:1.5px,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,stroke-width:1.5px,color:#1f2328
  class I1,O4 aud
  class I2 setup
  class I3,O3,O5,CASH,CD co
  class O1 people
  class O2 pub
  class PR comp
```

## Year end: awards, prestige, trends

Everything that happens after December closes, in order. All publishers, including rivals, go through the same steps.

```mermaid
flowchart TD
  A["<b>Calendar</b><br/>Week 48 complete, then December closed"] --> B["<b>Prestige</b><br/>fan points from the year's net fan change"]
  B --> C["<b>Awards</b> · 13 categories<br/>use category rules and skip empty fields"]
  C --> C1["<b>Manga</b> · ongoing titles only<br/>+15 popularity, then +7.5 per additional win"]
  C --> C2["<b>Sales</b> and <b>Fans</b> · four weeks<br/>+10%, then +5 points per extra series award<br/>30% cap per title and per publisher"]
  C --> C3["<b>Contracts</b> · qualifying wins<br/>enable rival interest next January–June"]
  C --> C4["<b>Mangaka</b> of the Year<br/>+10 motivation and +10 base relation"]
  C --> C5["Publisher of the Year<br/>+5% publisher fans"]
  C --> D{"End of a decade?"}
  D -->|yes| E["<b>Mangaka</b> top 3 titles by decade sales<br/>make Legends; their publishers get fans and prestige"]
  D -->|no| F
  E --> F["<b>Prestige</b> rank all publishers<br/>target bands 10 / 15 / 30 / 25 / 20%, move up to 2 tiers"]
  F --> G["Promotion +2.5% fans · relegation −2.5%<br/><b>Publishers</b> relegated rivals drop excess editors"]
  G --> ENDQ{"December 2029?"}
  ENDQ -->|yes| FINAL["<b>Calendar</b> final standings<br/>decade review and Campaign end"]
  ENDQ -->|no| H["<b>Trends</b> · rank by adjusted sales<br/>or use historical decade presets"]
  H --> I["<b>Events</b> world events<br/>economy roll or historical timeline, readership shifts"]
  I --> J["<b>Calendar</b><br/>year-end news; decade review when due"]
  J --> K["Next January · trends hidden until researched"]
  classDef setup fill:#eef1f5,stroke:#64748b,stroke-width:1.5px,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,stroke-width:1.5px,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,stroke-width:1.5px,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,stroke-width:1.5px,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,stroke-width:1.5px,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,stroke-width:1.5px,color:#1f2328
  class A,J setup
  class B,C,F,I comp
  class C1,C3 pub
  class C2,H aud
  class C4,E people
```

[Series awards](../Awards.md#series-awards) boost each winning title’s sales and new series fans. The publisher’s separate window boosts new publisher fans across its catalog. [Popularity](../Awards.md#popularity-at-the-ceremony) also counts the current mangaka’s win.

## Rival publishers

Rivals share the reader market, staff pool and rankings. [Production](Publishers.md#rival-production) requires a specialist or a [qualified same-tier substitute](../Publishers.md#editor-slot-reservations). Rivals hire from the shared editor pool at generation while the three opening choices stay protected.

```mermaid
flowchart TD
  A1["<b>Publishers</b> each AI rival<br/>starting budget by tier · editor cap 10 × tier<br/>move offices 1–3 months after a tier change<br/>style: safe, niche, trend chaser or talent hunter"]
  A1 --> SIM
  subgraph SIM["Simplified rules"]
    A2["<b>Employees</b><br/>editors only · specialist first"]
    A3["<b>Research</b><br/>unlocks arrive automatically"]
    A4["<b>Weekly production</b><br/>arc rate, opening conditions and work share<br/>settle work and recovery once<br/>score only at release"]
  end
  A1 --> GET
  subgraph GET["How rivals get new titles"]
    G1["<b>Editors</b><br/>monthly pitches in main genre"]
    G2["Your declined pitches<br/>at or above their quality threshold"]
    G3["<b>Contracts</b><br/>reserve a qualified editor"]
  end
  A1 --> SHARED
  subgraph SHARED["Same rules and pools as the player"]
    S1["<b>Mangaka</b><br/>talent pool"]
    S2["<b>Fans</b> and <b>Trends</b><br/>reader market"]
    S3["<b>Sales</b><br/>Top 50, market share"]
    S4["<b>Awards</b> and <b>Prestige</b><br/>yearly ladder"]
    S5["<b>Events</b><br/>world events"]
  end
  A1 --> X["Relegation · dismiss only excess staff<br/>lowest Editing average first<br/>fill matching slots before overloading"]
  A1 --> Y["Tier 1 · four consecutive negative weeks<br/>close and replace without transferring history"]
  classDef setup fill:#eef1f5,stroke:#64748b,stroke-width:1.5px,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,stroke-width:1.5px,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,stroke-width:1.5px,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,stroke-width:1.5px,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,stroke-width:1.5px,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,stroke-width:1.5px,color:#1f2328
  class A1,S4,S5 comp
  class A2,G1,S1 people
  class A3 co
  class A4,G3 pub
  class S2,S3 aud
```

## Open values

- [Offices](../Offices.md#rooms) defines the library and reception benefits. Their test values remain open.
