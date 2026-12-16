# Settings

Use **Normal** to reproduce the current prototype. Choose a [difficulty preset](#difficulty-presets) and adjust individual values to create a **Custom** game. For a larger publishing market, start with [world size](#world-size-and-publisher-capacity). For individual tests, edit a single system and keep the others at Normal.

This document describes configurable game rules. The linked design documents retain their original values and examples. The Unity settings menu and runtime overrides still need implementation.

## How to use these settings

- **Campaign setup** covers the world, population, preset and starting conditions. Save these choices when creating the world. Regenerating an existing roster or history requires a new game.
- **Advanced settings** expose the numeric inputs, toggles, weights and lookup tables below. Allow per-system resets, saved custom presets and independent overrides. Apply changes prospectively. Keep signed terms, earned progress, published results and completed research intact.
- **Proposed** marks additions without an approved default. **Unset** means the source supplies no number. **Alternative** and **deferred** choices start inactive. Keep tutorial scripts, hidden information and data integrity rules separate from balance controls.
- **Calculated values** such as total capacity, annual release counts, monthly payments, example outcomes and cumulative XP are previews. Derive them from their inputs. Do not offer a second independent slider for the same effect.
- Apply each preset modifier once. A custom override replaces that field. Display a percentage-point adjustment separately from a multiplier. Store precision until the owning system calls for rounding.

### Custom game controls

| What the player wants to change | Control | Default |
| --- | --- | --- |
| Number of companies | [Rival count](#world-size-and-publisher-capacity) plus the player | 4–10 rivals |
| Size of the available talent pool | [Starting rosters](#world-size-and-publisher-capacity) by role, including people already hired | Proposed 500 mangaka and 300 employees |
| Number of manga rival publishers can run | [Headcount, staffed slots and optional ceiling](#how-to-limit-rival-manga) | 10 editors per tier at most, 1–4 slots each, ceiling off |
| How quickly people improve | [Employee XP](#employees-and-recruitment), [editor genre XP](#editor-genre-expertise) and [mangaka XP](#mangaka) | Independent costs and rewards |
| Which combinations perform well | [Genre, topic and arc tables](#story-arcs) | Edit individual cells or reset a whole table |
| How expensive or rewarding a campaign feels | [Difficulty presets](#difficulty-presets) with individual overrides | Normal for testing |

**Proposed controls for large tables.** Allow one multiplier per numeric column or cost group, initialized to ×1, plus individual cell edits. For example, a research cost multiplier of ×1.25 turns 100 RP into 125 RP while keeping the cash price unchanged. An explicit 110 RP override replaces 125 RP. Show the original and effective values side by side. Use direct cell edits for probabilities, category names and compatibility grades.

## Find a system

- **Setup**  [World size and publisher capacity](#world-size-and-publisher-capacity) · [Campaign and calendar](#campaign-and-calendar) · [Tutorial and goals](#tutorial-and-goals)
- **People**  [Employees and recruitment](#employees-and-recruitment) · [Editors and pitches](#editors-and-pitches) · [Teams and delegation](#teams-and-delegation) · [Mangaka](#mangaka) · [Relationships](#relationships)
- **Publishing**  [Contracts and bidding](#contracts-and-bidding) · [Manga and popularity](#manga-and-popularity) · [Story arcs](#story-arcs) · [Chapter quality and XP](#chapter-quality-and-xp)
- **Market**  [Fans and reader markets](#fans-and-reader-markets) · [Trends and events](#trends-and-events) · [Sales and rankings](#sales-and-rankings) · [Marketing](#marketing)
- **Company**  [Research](#research) · [Offices and furniture](#offices-and-furniture) · [Finance and loans](#finance-and-loans) · [Awards and prestige](#awards-and-prestige)
- **Presets and alternatives**  [Deferred options](#deferred-options) · [Difficulty presets](#difficulty-presets)

## World size and publisher capacity

Rules in [00 Overview](00%20Overview.md) · [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Publishers](Publishers.md) · [Employees](Employees.md) · [Editors](Editors.md) · [Mangaka](Mangaka.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| World roster | Dynamic or Historical | Generate original rosters or include scheduled fictional counterparts. Choose independently of economy. |
| Economy | Dynamic or Historical | Choose one. Historical and random economic effects are mutually exclusive. |
| Country and campaign | Japan, January 1980 through December 2029 | Keep Japan fixed for this build. Date changes require matching decade tables. |
| Rival publishers | 4–10, plus the player | Integer setup control. Demo fixes 4. Minimum 5 companies including the player for five ranking bands. |
| Initial mangaka pool | Unset. Proposed 500 total | Count contracted and available mangaka once. Offer a number field and a warning if starting titles exceed available people. |
| Initial employee pools | Unset. Proposed 200 editors, 50 researchers and 50 marketers | Set each independently. These 300 are shared across the world. Count employed staff once. Reserve the opening hires before distributing staff. |
| Pool replacement | 12 months continuously unemployed for staff | Check monthly. Mangaka use separate retirement and recruitment rules. Their replacement count and frequency are unset. |
| Starting rival manga | Unset by tier | Proposed control for active titles per rival at setup. Validate against available mangaka, budget and staffed editor slots. |
| Rival editor limit | 10 × current prestige tier | Adjust the multiplier or override each tier. Dismiss only the excess, lowest average of eight Editing skills first. |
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

The proposed pool sizes are independent test inputs. Ten tier 5 rivals could theoretically employ 500 editors and cover 2,000 titles. A smaller shared pool intentionally creates competition for staff and mangaka. Show available and assigned counts at setup.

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
| Starting rival funds for editor salaries | 30% of starting budget | Set the first-year staffing share. Hire affordable editors after the player chooses. |
| AI hiring and research | Editors only, automatic unlocks by prestige and decade | Independent switches for later testing. No rival marketing department or bank loans in this prototype. |
| AI simulation | 100% staff productivity | Skip ordinary mood, stress, facilities and burnout. Apply temporary overload after relegation. |
| Rival relocation | Change editor limit immediately. Move over subsequent months. | Relocation delay is unset. |
| Rival closure | Prestige 1 eligible, replacement starts at 1 | Return staff and mangaka to pools, discontinue titles, archive records and clear debts. No inherited fans. |
| Rival styles | Safe, Niche, Trend Chaser, Talent Hunter | Style mix is unset. Bid increases appear under Contracts. |
| Rival production | Arc swing ±10%, then chapter factor 0.90–1.10 | Set the two draws independently. Use normal arc fit and schedule. Round and save one chapter score. |
| Rival pitch minimums | See editor threshold table | Only applies to pitches declined by the player. Regular rival pitches use the shared monthly roll. |

## Campaign and calendar

Rules in [00 Overview](00%20Overview.md) · [Calendar and Reporting](Calendar%20and%20Reporting.md) · [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Manga](Manga.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Founder | Age 25, off-map, remains in charge | Starting age and presentation. Story spans 5 years. Campaign continues afterward. |
| Company setup | Name, logo, 1 main genre and 1 secondary genre | Choose distinct genres. Start at prestige 1 with one manual team and no signed mangaka or hired staff. |
| Campaign length | 50 years, 600 months, 2,400 weeks | Derived from the date range. No playable 2030. |
| Clock | 4 weeks per month, 12 months per year, 10 work steps per week | Linked simulation constants. Changing them requires recalculating pay, loan periods, deadlines, reports and annual totals. |
| Playback | Pause, 1×, 2×, 4×. A week takes 10–15 seconds at 1×. | Allow speed selection. Pause on decisions retained by the player. |
| Reports | Monthly, annual and decade reviews | Five best-selling player titles per month. Close December before year-end rewards. No duplicate decade payouts. |
| Presentation | Decade changes in 1990, 2000, 2010 and 2020 | Office art, equipment, audio and interface follow the era. Preserve historical records. |
| History and saves | One saved overall score per chapter, 0–100 | Keep chapter order and closed titles. Keep fractional working values until the specified rounding step. Never reroll on load. |

### Publication cycle inputs and calculated output

| Schedule | Weeks per chapter | Steps per chapter | Releases per month | Releases per year |
| --- | ---: | ---: | ---: | ---: |
| Weekly | 1 | 10 | 4 | 48 |
| Every two weeks | 2 | 20 | 2 | 24 |
| Monthly | 4 | 40 | 1 | 12 |

## Tutorial and goals

Rules in [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Research](Research.md) · [Offices](Offices.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Tutorial switch | On until first completion, then off by default | Player may override in Campaign. Demo always on and locked to Normal. |
| Demo roster | Dynamic world, 4 rivals, Shonen and Kodomo | Fantasy, Mecha and Monster / Kaiju. Only Superhero is researchable as a topic. Per-chapter research enabled. Marketing disabled. |
| Starting building | Tier 1 with two 20 × 20 floors | Tutorial and demo add a furnished office. Ordinary start has no rooms. No starting meeting room. |
| Stage gates | 1–15 linear, 16–18 checklist, 19–22 checklist | Require all mandatory objectives in a stage. Bind objectives by mission number. Optional furniture never blocks progression. |
| End conditions | Finish 22 missions, fail mandatory setup or reach 1990 | Unlock achievement only for completion. Bankruptcy is separate. |
| First two signings | Missions 9 and 11, up to 3 attempts | Guide the last attempt to 100 points. Intervene before a −100 walk-away. Require manual acceptance. |
| First publication gift | $11,000 once after Mission 10 | Unrestricted and separate from loans. Protect against reload duplication. |
| Superhero pitch | Next week, forced known genre and unknown topic | Pause for research room, equipped workstation and guaranteed Research 50 hire. Skip hiring delay. |
| Superhero project | 100 RP, $10,000, 2× RP generation | Deadline 2 weeks. Only this project receives the bonus. Start the four production weeks after unlocking the topic. |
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
| Employee roles | Editing 8 skills, Marketing 3, Research 1 | All staff have all 12 ratings, each 1–100. One to three traits. Transfers preserve ratings and XP. |
| Ordinary candidates | Independent primary skill rolls by candidate tier | Outside the original department roll each skill from 1 to 20. Keep tier fixed on rehire. |
| Special hires | Three initial editor candidates, one tutorial researcher | Use scripted starting rules instead of ordinary rolls for these ratings. |
| Posting fee | $250 + $50 × requested count + highest selected tier surcharge | Pay once at submission. Zero matches possible. No refund or extra candidates. |
| Search range | 1 through current publisher prestige, inclusive | Allow exact tier. Recheck after relegation. Minimum skill and trait filters each require research. |
| Search delay | 1–2 game weeks | No delay for the guaranteed tutorial hire. |
| Candidate expiry | 12 consecutive months out of work | Start at creation for never-employed staff. Refresh that month, reset on rehire. Review performance at 500 employees. |
| Annual salary | $500 × (highest departmental average + overall level) | Use all three departments regardless of role. Pay weekly over 48 weeks. Ask for raises on level-up. |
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
| [Editing](Editors.md#skills) | Scouting, Story, Art Direction, Scheduling, Mentoring, Morale, Negotiation and Management | Sum ÷ 8 |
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
| Negotiate a contract | Negotiation | 10 per negotiation |
| Complete a chapter as its editor | Story, Art Direction and Scheduling | 5 each |
| Support an assigned mangaka during active production | Mentoring and Morale | 5 each per mangaka per active production week |
| Manage employees | Management | 2 per employee managed per week |
| Contribute research points to a project | Research | 1 per 10 RP contributed |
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
| Workaholic | Can take one work slot over their limit without the overload penalty, but asks for raises more often |
| Ambitious | Earns XP faster, but quits sooner if passed over for raises |
| Brings Lunch | Doesn't need the office kitchen |
| Eats at Desk | Doesn't need the dining hall |
| Iron Bladder | Doesn't need a bathroom |

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Productivity | 100% + 0.5 percentage points × (mood − 50) | Mood range 0–100. Target starts at 50. Move 5 points toward target weekly. |
| Unmet facility | +3 stress and −1 relation per week per shortage | −10 target mood per need. Affects everyone in the office. Check workstations individually. |
| Burnout | 100 stress triggers paid leave | Recover 20 weekly and return at 30 or below. No work or XP during leave. |
| Staff room stress relief | Enabled, exact stress reduction unset | Separate from the +5 mood target. Preserve stress limits of 0–100. |

### Mood and productivity bands

| Mood | State | Productivity | Stress |
| --- | --- | --- | --- |
| 70 to 100 | Happy | 110–125% | −1 per week |
| 30 to 69 | Content | 90–109.5% | No change |
| 0 to 29 | Upset | 75–89.5% | +1 per week |

### Weekly mood target adjustments

| Modifier | Mood |
| --- | --- |
| Each window in their room | +2, up to +10 |
| Office has a staff room | +5 |
| Each unmet office need | -10 |
| Overloaded | -10 |
| Raise refused in the last 8 weeks | -10 |
| Traits | Set by each trait |

## Editors and pitches

Rules in [Editors](Editors.md) · [Employees](Employees.md) · [Publishers](Publishers.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Starting choices | 3, each with five Editing skills at 10 and three at 30 | Cover all eight skills at 30 across the group. One is repeated twice. |
| Genre specialization | One random main genre and five other genres | Ratings from 1–100. Starting values and candidate probabilities below. |
| Pitch frequency | Once per editor each month, chance = free slots ÷ total slots | Clamp free slots to zero. Subtract each pending rival reservation once when finding free slots. No extra roll for a returning mangaka. |
| Returning salaried mangaka | Between series with stress below 20 | Priority over drawing from the available pool. |
| Pitch filters | Genre, topic, minimum skill and passion | Known-only research may force genre or topic independently. Fall back to the other eligible pool when empty. |
| Known genre and topic | 80% genre, 70% primary topic, independent | Preserve the roll across competing ideas. Tutorial opening and normal demo pitches require both known. |
| Deadlines | Unknown topic 2 weeks, unknown genre 4 weeks | Clocks start together on acceptance. Parallel research allowed. Missed deadline cancels agreement. |
| Effective Scouting | 70% Scouting + 30% matching expertise | Use unrounded score. Compare projected first-chapter quality. Present one best idea. |
| Pitch projection schedule | Monthly for all pitches (40 steps, 350-point target) | Use for editor selection and rival checks on declined pitches. [Watch for overestimates](Editors.md#weighted-pitch-selection) on faster signed schedules. |
| Stress in pitch projections | Assume zero stress (A, testing) | Applies to [editor selection and rival evaluations](Editors.md#weighted-pitch-selection). Actual stress still affects eligibility and production. |
| Scouting uncertainty | Draw lower and upper endpoints independently | Always contain the true rating. Clamp to valid 0 or 1 minimum and 100 maximum. Prototype Top 50 displays exact current skills. |
| Editor loss | Manual pause or delegated reassignment | Preserve paused chapter progress. After more than one game week show a warning. No unsupported title produces work. |

### Candidate tiers and initial expertise

| Roll | Candidate tier | Chance | Main genre | Each other genre |
| --- | ---: | ---: | ---: | ---: |
| 1–40 | 1 | 40% | 10 | 5 |
| 41–70 | 2 | 30% | 25 | 10 |
| 71–88 | 3 | 18% | 40 | 15 |
| 89–97 | 4 | 9% | 55 | 20 |
| 98–100 | 5 | 3% | 70 | 25 |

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
| Story | Feedback on plot, pacing and characters. Contributes 35% of effective editor skill |
| Art Direction | Feedback on layouts and panels. Contributes 35% of effective editor skill |
| Scheduling | Reduces delays and deadline stress |
| Mentoring | Increases [mangaka production skill XP](Mangaka.md#growth). The editor earns [support XP](Employees.md#task-based-skill-xp) each active week. |
| Morale | Reduces burnout and increases positive editor–mangaka relation gains by 0.5% per Morale point |
| Negotiation | Cheaper contracts, smaller raise demands and more accurate [pay and duration estimates](Contracts.md#estimate-accuracy). Maximum error falls from ±50% at skill 0 to zero at 100. |
| Management | Develops through work with editors and mangaka. A [future delegation option](Ideas%20for%20Development.md#senior-editor-delegation) would use this skill to unlock more demanding responsibilities. |

### Editor traits

| Trait | Effect |
| --- | --- |
| Talent Scout | Evaluate two extra ideas for each successful regular pitch search. |
| Tough Love | Mangaka grow faster but get more stressed |
| Nurturer | Mangaka stress drops faster |
| Perfectionist | Higher quality, but chapters run late more often |
| Smooth Talker | Adds five percentage points to the Negotiation discount when signing. Estimate accuracy stays the same. |
| Lone Wolf | Works better on one manga, worse when sharing a team |

### Editor genre expertise

| Setting | Prototype value | Other values to test |
| --- | ---: | --- |
| Editor genre XP cost multiplier | ×5 | ×1, ×2, ×10 |

Each publication awards **5 base editor genre XP** in its genre. The [cost multiplier](Employees.md#genre-expertise-xp) changes only the cost of the next expertise point. Higher values slow progress. XP per release, overall level, departmental skills and mangaka progression stay unchanged.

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
| Meeting rooms | 1 functional room per led editing team | Only the senior editor suffers the proposed missing-room penalty of −10% productivity and +2 stress weekly. Unconfirmed. |
| Delegation | 12 decisions assigned individually per team | Keep assignment and auto-hiring independent. Delegated tasks run without a global pause. |
| Vacancy handling | Reassign to open slots, then auto-hire if enabled | Otherwise notify the player. Suppress duplicate hiring. Show remaining vacancies. |

### Delegation switches for the full game

| Area | Responsibilities |
| --- | --- |
| Scouting | Set scouting preferences. Accept or reject pitches. |
| Contracts | Negotiate and sign contracts. Renew contracts. Approve mangaka raises. |
| Series | Select story arcs. Handle manga-related events. Cancel ongoing manga. |
| Staffing | Assign editors to manga. Manage workloads. Hire editors. Fire editors. |

## Mangaka

Rules in [Mangaka](Mangaka.md) · [Chapter Quality](Chapter%20Quality.md) · [Relationships](Relationships.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Generation age | 18–35 | Contracted mangaka postpone retirement. Retirement window 55–70. Annual skill decline follows employee age bands. |
| Six skills | Story, Art, Characters, Dialogue, Paneling, Worldbuilding | Range 0–100. Assign tags before deciding preferred genre. Draw independently within each prestige band. |
| Passion tags | One Burning Passion, one Passion, two Neutral, one Dislike, one Hate | Shuffle uniformly. Skill XP adjustments +25%, +15%, 0%, −15%, −25% respectively. |
| Potential caps | 100, 90, 80, 70, 60 by tag in the same order | Draw a hidden cap from the starting skill up to the applicable maximum. Existing caps constrain growth. |
| Preferred prestige | Highest current skill, bands below | Alternative C uses the mean of the top three. Keep separate from contract asking tier. |
| Trait count | 1 / 2 / 3 traits at 50% / 35% / 15% | Exclude opposites. Only one learning trait. Apply its multiplier last, once. |
| Skill XP cost | max(10, 10 × current skill) | 0→1 and 1→2 each cost 10. Preserve fractional XP. Age decline stops at 1, initial zeros remain possible. |
| Mentoring | +3% per 10 points above 50 | Apply to individual production skill XP with passion, preference and collaboration. |
| Genre progression | Level 1, zero earned XP in each genre. Maximum 100. | Next level costs current level ×1. Keep ×2 and ×10 as slower options. Carry surplus XP. Apply to player and rival releases. |
| Genre production | +0.15 percentage points per level | Use expertise before the chapter’s XP. Adjust stress generated by ×(1 − 0.0015 × level). Recovery unchanged. |
| Preferred and disliked genres | 1 preferred, 1 disliked, 4 neutral | Use Burning Passion and Hate. Main matches first, secondary if none. Preserve distinct choices. Preference affects production skill XP and Inspiration. Genre XP stays unchanged. |
| Moods | Inspiration, Motivation and Creativity 0–100 | Drift toward 50. Drift speed and individual event adjustments are unset. |
| Stress | 0–100. At 100, finish the week and resolve any completed release. Pause from next week until stress is 30 or less. | Use one activity per week. Preserve fractional stress. Salary continues between series. Resume pitch priority below 20. |
| Career | Temporary illness retains the agreement | Use the employee aging table on each skill. Active contracts prevent retirement. |
| Legend selection | Top 3 titles by copies each decade | One status per distinct mangaka. No replacement for duplicate winners. +15 launch popularity and ×10 pay. |

### Starting skill ranges

| Prestige | Burning Passion | Passion | Neutral (each) | Dislike | Hate |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 20 | 15 | 10 | 5 | 0 |
| 2 | 30–40 | 20–30 | 10–20 | 5 | 0 |
| 3 | 50–60 | 40–50 | 30–40 | 10–20 | 0–10 |
| 4 | 70–80 | 60–70 | 40–50 | 30–40 | 20–30 |
| 5 | 80–90 | 70–80 | 60–70 | 50–60 | 40–50 |

### Preferred publisher prestige

| Best current skill | Preferred prestige |
| --- | ---: |
| 0–20 | 1 |
| 21–40 | 2 |
| 41–60 | 3 |
| 61–80 | 4 |
| 81–100 | 5 |

### Eligible preference genres

| Burning Passion or Hate skill | Eligible genres | Role |
| --- | --- | --- |
| Story | Shonen, Seinen, Josei, Gekiga | Main |
| Art | Kodomo, Shojo, Gekiga | Main |
| Characters | Kodomo, Shonen, Shojo | Main |
| Dialogue | Seinen, Josei | Main |
| Paneling | Kodomo, Gekiga | Secondary |
| Worldbuilding | Shonen | Secondary |

### Skill XP by preference

| Genre preference | Production skill XP |
| --- | ---: |
| Preferred | +15% |
| Neutral | 0% |
| Disliked | −15% |

### Mangaka genre XP on publication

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
| Diva | Asks for raises more often, more motivation from pay | Humble | Asks for raises less often, less motivation from pay |
| Crowd Pleaser | +10 [starting popularity](Manga.md#popularity) for each new manga | — | — |
| Versatile | Disliked-genre penalty halved | Picky | Disliked-genre penalty doubled |
| Ambitious | Prefers shorter contracts to renegotiate sooner | — | — |

### Stress during production

| Schedule | Production weeks | Base stress per chapter | Stress per normal week |
| --- | ---: | ---: | ---: |
| Weekly | 1 | +3 | +3 |
| Every two weeks | 2 | +2 | +1 |
| Monthly | 4 | +1 | +0.25 |

### Recovery and working pace

| Recovery activity | Chapter production | Weekly stress change (test values) |
| --- | ---: | ---: |
| Take it easy | 50% | −3 |
| Between series | 0% | −5 |
| Take a break | 0% | −10 |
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
| Relation limits | 0–100, retain fractions | Start each pair once. Preserve on renewal. Clamp each change. Positive modifiers apply to gains only. |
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
| Each unmet office need per week | −1 |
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
| Approve a requested raise | +5 |
| Grant a requested break | +5 |
| Win a mangaka award | +10 |
| Refuse a requested break | −10 |
| Refuse a requested raise | −10 |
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
| Miss a publication deadline | −2 |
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
| One-shot catalog | Quality ≥60 or top 25% of monthly releases by sales | Retain permanently. Linked serialization needs the original available mangaka, positive relation and an unlocked contract. |
| Asking tier | Floor the mean of personal fan tier and last title quality tier | Debut tier 1. Draw primary once. Other listed preference becomes secondary. Keep choices through revisions. |
| Requested duration | Uniform 70–130% of remaining projected chapters or weeks | Replace bounds with matching traits. Average multiple lower and upper bounds separately. Round up, minimum 1. Hidden target never caps offers. |
| Price discount | 0.2% per Negotiation point | Smooth Talker adds 5 percentage points. Avoid double application. |
| Estimate error | ±(100 − Negotiation) ÷ 2 percent | Independently roll endpoints around the true request. Prefill a whole value in range. Editable beyond estimate. Exact at 100. |
| Adjusted ask | Original total ask × offered length ÷ requested length | For chapters and salary. Fixed scope retains its ask. |
| Duration penalty | 25 × absolute length difference ÷ requested length | Equivalent to 0.25 points per 1% deviation. Symmetric. Fixed scope exempt. |
| Pay points | 200 × offer ÷ adjusted ask − 100 | Subtract type, length and attempt penalties. Add applicable renewal or competitive adjustments. Minimum −100. No upper score cap. |
| Direct negotiation | 3 offers, −15 per previous submission | Recompute every attempt. Third offer requires 100. Tutorial exceptions apply. Preserve unrounded scores. |
| Early cancellation | Publisher only. 20% of unpaid contract value. | Whole-title liability limited to the current arc. −30 relation and another −20 before a serialized Conclusion. No fee at normal expiry. |
| Salary and chapter expiry | Discontinue immediately if not renewed | Discard incomplete chapter. At a Conclusion boundary choose to continue or discontinue. Extend automatically only inside an unfinished Conclusion. |
| Raises | Skill crosses a multiple of 10 or popularity becomes high | Reprice from current skills. Add 10% for popularity raises. Popularity threshold unset. |
| Direct recruitment | Prior signing and relation above 0 with an available mangaka | Top 50 and catalog included. Incoming pitches exempt. No contract with another publisher. |
| Advance offers | Final 10% of fixed terms or start of a whole-title Conclusion | Reserve future work only. Current publisher may counter regardless of relation. |
| Weekly bidding | 3 weeks, one submission per bidder each week | Only the highest score rolls. Threshold 70. Ties use highest relation then a saved uniform draw. Never sum the offers. |
| Unsuccessful bidding | 4-week recruitment break after an unsigned contest | An empty interest check causes no break. Return reserved slots on loss. |
| Rival interest | 10% × asking tier + 5% × publisher prestige | One check per eligible rival. Requires prestige, budget and free editor slot. No extra roll for multiple qualifications. |
| Rival opening target | Uniform from 0.75 × best Scouting through 100 | Use the estimate for pricing. Score actual terms. Weekly raises use the initial bid as the base. |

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

| Genre | Target audience |
| --- | --- |
| Kodomo | Children aged 0–7 |
| Shonen | Boys aged 8–17 |
| Shojo | Girls aged 8–17 |
| Seinen | Men aged 18–40 |
| Josei | Women aged 18–40 |
| Gekiga | Readers aged 41+ |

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

| Arc quality | Base change per release |
| --- | --- |
| Q ≤ 40 | −(0.12 + 2.88 × ((40 − Q) ÷ 40)²) |
| 40 < Q < 60 | 0 |
| Q ≥ 60 | 0.12 + 2.88 × ((Q − 60) ÷ 40)² |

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
| Opening and regular arcs | Beginning 5–10 weekly chapters. Offer 3 regular proposals. | Six base arcs, two unlockable genre arcs per genre. A short contract never shortens a planned arc. |
| Length scaling | Weekly 100%, every two weeks 75%, monthly 50% | Scale endpoints then round halves up. Conclusion length comes from its notice. |
| Ideal length | Rounded midpoint ± rounded 20% of endpoint spread | Reduce fit by 1% per chapter outside the band. Recalculate after scaling. |
| Fit ingredients | Genre–topic, arc–topic and genre–arc | Good +1, neutral 0, Poor −1. Genre arcs always score +1 for genre–arc. N/A excludes a combination. |
| Two topics | Sum the two ratings for each topic comparison | Only +2 scores Good and −2 scores Poor. Others neutral. |
| Beginning, one-shot and Conclusion | Both arc ratings zero. Topic fit 86%, 80% or 73%. | One-shots and Conclusions skip length and repetition penalties. No one-shot arc reward. |
| Repetition | Count intervening arcs, compound consecutive repeats | Apply to new arc fit before locking production. One intervening arc gives a flat penalty. |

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

The five compatibility tables are advanced data settings. A dash means neutral. Keep N/A combinations unavailable. Changing a rating affects future fit calculations. Preserve the fit already locked for a running arc.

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
| Low skill penalty | −10% per main skill below 15 or secondary below 10 | Combine once. Multiply by scheduled steps and arc fit. Lock base at arc start. |
| Raw production cap | 130% of locked base | Apply pace and additive modifiers before cap. Apply diminishing returns before dividing by the cycle target. Round the final 0–100 score once. |
| Editor influence | 35% Story + 35% Art Direction + 30% matching expertise | Subtract 50 and multiply by 0.3 percentage points. Clamp at ±15%. Apply overload separately. |
| Mood contribution | 1 percentage point per 5 points away from 50 | Inspiration, Motivation and Creativity each vary independently. |
| Mangaka stress penalty | A (testing) −0.2 × stress in percentage points | [Alternative C](Chapter%20Quality.md#chapter-modifier-values) uses −0.4 × max(0, stress − 50) instead. Both cap at −20%. See [burnout timing](Mangaka.md#pace-stress-and-moods). |
| Random variation | Default ±5%, selectable 0–10% | Separate from rival production swings. |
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

| Cycle | Work steps per chapter | Max points |
| --- | --- | --- |
| Weekly | 10 | 110 |
| Every two weeks | 20 | 210 |
| Monthly | 40 | 350 |

### Chapter modifiers

| Modifier | Effect on points |
| --- | --- |
| Stress | A (testing) subtracts 0.2 percentage points per stress point from chapter production, up to 20% at 100 stress. |
| Inspiration | -10% at 0, no change at 50, +10% at 100 |
| Motivation | -10% at 0, no change at 50, +10% at 100 |
| Creativity | -10% at 0, no change at 50, +10% at 100 |
| Effective editor skill | -15% at 0, no change at 50, +15% at 100 |
| Random swing | Plus or minus 5% by default |

### Diminishing return bands

| Credited share of the maximum | Raw points per 1 point |
| --- | --- |
| Up to 80% | 1 |
| 80% to 90% | 2 |
| 90% to 100% | 3 |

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
| Publisher specialties | +15% main genre and +5% secondary to sales and new fans | Apply to the matching genre once. Rivals follow the same audience rules. |
| Initial publisher fans | 830 across six genres | 500 main, 250 secondary and 20 each for four others. Derive the total after overrides. |
| Starting topics | 3 known topics, each with 20% in every genre | Divide 40% across the other 21. Generate after topic selection. Preserve totals when rounding. |
| Demographics | Children 0–12, teens 13–20, adults 21–64, elderly 65+ | Male and female for each. Keep all eight groups. A fan belongs to one genre/topic cell per following. |
| Topic split | 100% primary alone, or 70% primary and 30% secondary | Keep the original total after rounding. Maintain publisher attribution separately. |
| Launch draw | 10% of matching publisher fans and 2% from other genres | Count before first sales, including one-shots. Do not convert these readers back to the publisher. |
| Target audience | A · use full groups with matching gender and any age overlap | Alternatives B proportional age overlap or C all eight groups. Test 100% ceiling with C. |
| Fan ceiling | 130% of the trend-adjusted target readership | Casual purchases use 100%. If the audience shrinks, leave existing fans intact. |
| Acquisition | Remaining audience × popularity ÷ 100 × 2% per release | Apply fan modifiers once, then cap at remaining audience. Use the actual gain for conversions. |
| Inactivity | −1% per month | By genre and age group without an active title. |
| Legend reversal | Below 70 reverse min(100%, 5% × (70 − quality)) of projected gains | Reverse series and publisher chapter gains. Limit losses to existing counts. Keep separate arc rewards. |
| Conversion timing | Mangaka use running series quality. Publisher uses chapter quality and final arc quality. | Last chapter earns both publisher conversions. One-shots earn chapter conversion only. Preserve source attribution. |
| Closure | Completed 0%, Canceled 70%, Discontinued 30% loss | Apply to remaining publisher fans attributed to that title. Archive one lifetime series fan count. |
| Market evolution | Use decade total and demographic shares below | Historical uses estimates. Dynamic varies growth by roughly 20–30 percentage points either way. Override by decade. |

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

| Genre | Target | Male groups included | Female groups included |
| --- | --- | --- | --- |
| Kodomo | Children 0–7 | Children | Children |
| Shonen | Boys 8–17 | Children, teens | — |
| Shojo | Girls 8–17 | — | Children, teens |
| Seinen | Men 18–40 | Teens, adults | — |
| Josei | Women 18–40 | — | Teens, adults |
| Gekiga | Readers 41+ | Adults, elderly | Adults, elderly |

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

| Year | Total | Change from last decade |
| --- | --- | --- |
| 1980 | \~30M | Start |
| 1990 | \~38M | about +27% |
| 2000 | \~35M | about −8% |
| 2010 | \~30M | about −14% |
| 2020 | \~38M | about +27% |

Read a genre column to allocate followers. Normalize each demographic row to distribute a fixed reader population among genres. Allocate rounding remainders by largest fraction, then table order. Do not count the same following twice when filtering.

## Trends and events

Rules in [Trends](Trends.md) · [Events](Events.md) · [Fans](Fans.md)

| Control | Normal or current test value | Customization and limits |
| --- | --- | --- |
| Trend count and life | 1 major and 1 different minor genre for 1 year | Major audience +25%, minor +10%. No subtraction from other genres. Restore baseline before applying new boosts. |
| Trend fan bonus | +10% in either trending genre | All eight groups, even before discovery. Add the applicable readership event once. Separate from audience size. |
| Trend scoring | Count outgoing major copies at 75%, minor at 90% | Rank yearly copies before rounding. Break ties by fan growth, chapter quality, chapter count, then saved random draw. |
| Opening year | Dynamic draws two distinct genres. Historical uses decade presets. | Repeat simulated annual selection after the first year except on historical decade boundaries. |
| Visibility | Hidden until annual trend research | Clear at year end. Trend effects apply throughout the year. |
| Weekly individual events | 2% per active series, 2% per active research project, 0.5% per editor or marketer | Player only. Maximum 3 random events per week. Choose uniformly if over limit. Exclude mandatory notices. |
| Series event weights | See distribution below | Remove ineligible events, then normalize. Illness durations have relative weights 15, 7 and 3. |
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

### Effects of individual events

| Event | Rolled by | What happens (placeholder values) |
| --- | --- | --- |
| Break request | A highly stressed mangaka | Approve a week off to delay the release and income by one week. The title loses 2% of fans. Use [break recovery](Mangaka.md#pace-stress-and-moods) and add 5 publisher relation points before traits. Refusal adds 5 stress and costs 10 relation points. |
| Writer's block | A manga being serialized | The mangaka makes half points for 2 weeks, unless the player gives them a week off (handled like a postponed week). |
| Illness | A serialized manga | Delay the release 1, 2 or 4 weeks (common, less common or rare). The title loses 2%, 4% or 8% of fans respectively. [The contract continues](Contracts.md#renewals-rival-bids-and-cancellation). |
| Editor eureka | An editor | +10% quality on one assigned title for four weeks. |
| Editor slump | An editor | −10% quality on one assigned title for four weeks. |
| Research inspiration | A research project | +15% RP for four weeks. |
| Research dead zone | A research project | −15% RP for four weeks. |
| Marketing high | A marketer | +2.5% marketing productivity for four weeks. |
| Marketing slump | A marketer | −5% marketing productivity for four weeks. |

### Series event weights

| Series event | Selection weight |
| --- | ---: |
| Break request | 25% |
| Writer’s block | 20% |
| Illness lasting 1 week | 15% |
| Illness lasting 2 weeks | 7% |
| Illness lasting 4 weeks | 3% |
| Editor eureka | 15% |
| Editor slump | 15% |
| Total | 100% |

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
| Existing fan purchases | 70% of current followers | Include the launch draw. Later gains start buying next release. One payout per chapter. |
| Casual purchases | 2% × remaining target audience × (70% popularity + 30% chapter quality) | Scale popularity and quality to 0–1. Remaining audience floors at zero. Alternatives use popularity alone or popularity × quality. |
| Bonus order | Add specialty, running promotion and award percentages | Multiply by economy, difficulty and Legend factors. Sum demographic results before rounding. Alternatives fully additive or multiplicative. |
| Legend sales | ×5 for score ≥70, ×0.5 below | Standard mangaka ×1. Apply separate fan rules. |
| Pricing | Era-specific dollars per copy | Round copies once. Multiply by price. Track copies and revenue separately. |
| Market share | 12 trailing weeks | Publisher copies divided by market copies. Monthly chart uses this window. |
| Top list | 50 titles, default calendar-year copies | Require a release this year. Compare matching elapsed periods. Missing or zero prior sales show N/A after measured growth. |
| Recruitment view | Exact current skills in prototype | Always hide potential caps. Full-game alternative requires scouting. Do not let display sorting change top-ten bidding eligibility. |

### Price per copy

| Year from | Price per copy |
| --- | --- |
| 1980 | $1.50 |
| 1990 | $1.75 |
| 2000 | $2.00 |
| 2010 | $2.25 |
| 2020 | $2.50 |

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
| Launch | Pay once before chapter one | Apply starting popularity once. Creativity adjusts bonus, Budgeting adjusts price. Alternative Targeting factor 1 + 0.002 × Targeting. |
| Running boost | Prepay first promoted release, then pay per promoted chapter | Carry the advance through delays. Cancel future charges immediately. Prior payments nonrefundable. |
| Crossover boost share | 0.50 + 0.005 × (Targeting − 50) | Matching groups receive 100% of the boost. Apply to eligible purchases and fan gains by demographic. |
| Office modifiers | Marketing-only room +5% effect, copier −5% cost | Require a complete workstation, phone and current fax equivalent. |
| Channel progression | Add 25% of the 1980s base price per decade | Old channels keep their prices. Launch adds 1, 2 or 3 points by size. Running adds 1, 3 or 5 percentage points. |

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
| Researcher output | Research skill 1–100 × 0.1 RP per step | 10 steps per week. Apply room bonuses once before pooling. One team and one active project per room. |
| Shared projects | Multiple teams may pool output | Allow concurrent projects in separate rooms. Charge and credit each contribution once. |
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
| Loan interest I to V | Business | One per decade | -5% of your loan interest rate each | By tier |
| Contract costs I to V | Business | One per decade | -2% contract costs each | By tier |
| Per chapter contracts | Business | After your first one-shot release | Unlock per-chapter contracts | 200 RP + $10,000 |
| Per-arc contracts | Business | Prestige 2 | Unlock [one-arc agreements](Contracts.md#contract-types) | 500 RP + $25,000 |
| Per time period contracts | Business | Prestige 3 | Unlocks the Per time period contract | 900 |
| Per completed manga contracts | Business | Prestige 4 | Unlocks the Per completed manga contract | 1,400 |
| Known genres only | Staff | Prestige 1 | Editors only pitch manga in genres you know | 200 |
| Known topics only | Staff | Prestige 1 | Editors only pitch manga with topics you know | 200 |
| Editor training I to V | Staff | One per prestige level | +5% editor skill XP each | By tier |
| Talent network I to V | Staff | One per prestige level | +3% pitch quality each | By tier |
| Workload planning I to V | Staff | One per prestige level | −10% of base [overload penalties](Editors.md#editor-overload) per level for production and weekly stress | By tier |
| Staff comfort I to V | Staff | One per prestige level | +2 mood for all staff each | By tier |
| Stress care I to V | Staff | One per prestige level | -5% staff stress gain each | By tier |
| Assistants I to V | Production | One per prestige level | +3% mangaka points each | By tier |
| Mangaka health I to V | Production | One per prestige level | -5% mangaka stress gain each | By tier |
| Creative support I to V | Production | One per prestige level | +2 mangaka inspiration each | By tier |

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
| Tier 1 | 2 floors of 20 × 20 tiles | 800 total tiles, $480 weekly rent on Normal. Furnishings depend on tutorial selection. |
| Building generation | Floor count up to 10, shape ratio 1.0–2.0 | Roll area in tier range. Use feasible whole floor counts. Round dimensions and reroll invalid totals. |
| Rent | $0.60 per tile per week | Apply difficulty once. Lease fee uses destination weekly rent. |
| Lease and resale | 0 weeks for initial or downward move, 2 same tier, 4 upward | Store items or sell at 60% of purchase price. Use resale value for bank rules. |
| Room validity | At least 3 × 3 tiles, enclosed, with door and required assets | Walls use tile edges. Optional assets never block completion. Each complete workstation seats one employee. |
| Workstation | Desk, chair and computer, $880 at base prices | Marketer also needs phone and fax. Founder off-map. Mangaka work from home. |
| Facility demand | Kitchen, dining and bathroom checked independently across office | Sum functional item capacity. Exempt Brings Lunch, Eats at Desk and Iron Bladder from matching demand only. Shortages affect entire office. |
| Enrichment | Couch plus one TV, arcade or tagged game | Vending machine excluded. Dining chairs bundled with the table. |
| Research bonuses | First 2 shelves +5% each, second complete workstation +5% once | Maximum +15% per room, independent of occupancy. No whiteboard bonus in prototype. |
| Open asset values | Five asset rows marked TBD | Deferred. Whiteboard, reading chair and reception chair prices, dining set footprint, arcade price and footprint. Do not substitute zero. |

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
| Meeting room | 1 meeting table | Add meeting chairs or a presentation board | One per [editing team with a senior editor](Teams.md#meeting-rooms). Manually managed teams without a lead are exempt. |
| Staff room | 1 couch and 1 item tagged Enrichment | Add a coffee machine, a vending machine or another game | Helps staff recover from stress. |
| Kitchen | 1 fridge and 1 microwave | Add an oven for more capacity | Provides food for staff. |
| Dining hall | 1 dining table with chairs included | Add another table with chairs | Provides space for staff to eat. Extra tables increase capacity. |
| Bathroom | 1 toilet, 1 shower and 1 sink | Add another toilet or shower for more capacity | Covers staff bathroom needs. |
| Library | 1 bookshelf and 1 reading chair | Add a reading table or lamp | Improves editor skill XP. |
| Reception | 1 reception desk and 1 desk chair | Add waiting chairs or a company logo sign | Increases the chance of a rare walk-in candidate. |

### Asset prices, footprints, service capacity and effects

| Room | Asset | Size (tiles) | Serves | Base cost | Notes |
| --- | --- | --- | --- | --- | --- |
| Office | Desk | 1 × 2 | | $300 | Part of every editor and marketer workstation |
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
| Meeting room | Meeting table | 2 × 4 | | $600 | Required |
| Meeting room | Meeting chair | 1 × 1 | | $50 | |
| Meeting room | Presentation board | 1 × 2, on a wall | | $300 | Optional. Progresses from blackboard to whiteboard, overhead projector, digital projector and large screen |
| Kitchen | Oven | 1 × 1 | 4 | $800 | |
| Kitchen | Fridge | 1 × 2 | 2 | $400 | |
| Kitchen | Microwave | 1 × 1 | 2 | $300 | |
| Kitchen | Counter, sink, cupboard | 1 × 1 each | | $100 each | Decorative |
| Dining hall | Dining table with chairs | TBD | 2 | $200 | Required. Buy, place, move and sell the entire set as one asset. Chairs appear automatically. |
| Bathroom | Shower stall | 2 × 2 | 4 | $800 | |
| Bathroom | Toilet | 1 × 1 | 2 | $400 | |
| Bathroom | Sink | 1 × 1 | 1 | $200 | |
| Library | Bookshelf | 1 × 2 | | $200 | Required |
| Library | Reading chair | 1 × 1 | | TBD | Required |
| Library | Reading table | 1 × 2 | | $150 | |
| Library | Reading lamp | 1 × 1 | | $50 | |
| Staff room | Couch (sofa) | 1 × 3 | | $400 | Required |
| Staff room | Coffee table | 1 × 2 | | $100 | |
| Staff room | TV | 1 × 2 | | $300 | Enrichment. By decade |
| Staff room | Arcade machine | TBD | | TBD | Enrichment |
| Staff room | Coffee machine | 1 × 1 | | $200 | |
| Staff room | Vending machine | 1 × 1 | | $500 | Optional. Does not count as Enrichment |
| Reception | Reception desk | 2 × 3 | | $800 | Required |
| Reception | Desk chair | 1 × 1 | | TBD | Required at the reception desk |
| Reception | Waiting chair | 1 × 1 | | $60 | Optional visitor seating |
| Reception | Company logo sign | On a wall | | $300 | Shows your chosen logo |
| Any room | Plant, water cooler | 1 × 1 each | | $40 / $100 | Decorative |
| Any room | Rug | 2 × 3 | | $80 | Decorative |
| Any room | Wall art | On a wall | | $60 | Decorative |
| Building | Wall | One tile edge | | $20 | |
| Building | Door | One tile edge | | $100 | |
| Building | Window | One outer tile edge | | $150 | +2 room mood, up to +10 per room |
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
| Rate changes | Lock base plus surcharge at signing | Research discounts persist. Temporary bank events expire. Recalculate payments for remaining months. Keep original payoff date. |
| Monthly loan repayment (calculated) | Balance × r ÷ (1 − (1 + r)^(−n)) | r is annual nominal rate ÷ 12 as a decimal. n is remaining months. At zero rate divide balance by n. Monthly payments are derived. |
| Early payoff | 5%, 10%, 50% or 100% of remaining balance | No fee. Keep repayment frequency monthly. |
| Family bailout | Once per Campaign, 12-week reserve plus bank payoff | Forecast only installments actually due. Credit cash reserve only. Pay bank directly. Issue separate family loan even if temporarily over slot limit. |
| Bankruptcy | Warn on first negative week. Fail after 4 consecutive negative weeks. | Nonnegative cash breaks streak. Borrowing or accepting bailout resets countdown. Only tier 1 rivals can close. |
| Exploit tests | Five maximum Normal loans of $2.8M each can total $14M | Test repeated asset use, temporary expense increases and purchases financed by debt. Keep ordinary loans distinct from the bailout forecast. |

### Bank base rates after difficulty

| Decade | Easy base rate | Normal base rate | Hard base rate |
| --- | --- | --- | --- |
| 1980s | 2.25% | 3% | 3.75% |
| 1990s | 3% | 4% | 5% |
| 2000s | 3.75% | 5% | 6.25% |
| 2010s | 4.5% | 6% | 7.5% |
| 2020s | 5.25% | 7% | 8.75% |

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
| Temporary series awards | 4 elapsed weeks, +10% then +5 percentage points per extra win | Track each title’s sales and new fans separately from new publisher fans across winning titles. Same expiry for every win. |
| Award recruitment eligibility | 24 weeks, January–June | Mangaka or their work must win. Nominations and Publisher of the Year excluded. |
| Other rewards | Winning mangaka +10 motivation and +10 publisher relation once | Publisher of the Year adds 5% to publisher fans. Separate from four-week bonuses. |
| Annual fan points | Current fans before awards minus LastYearFans | Only one prior closing total. Update after ceremony, decade rewards and tier movement. Keep annual award fan gains distinct. |
| Starting points | 100 × current tier per year | Alternative 10 × tier. Reset annually. Compare publishers together. Rank by points then sales, net fan growth, average chapter quality, saved draw. |
| Tier distribution | Tiers 5 to 1 receive 10%, 15%, 30%, 25%, 20% | Advanced test only for custom bands. Floor and grant one minimum per band. Largest remainder with higher tier first on ties. |
| Movement | Maximum 2 tiers each way annually | Alternatives 1, 3 or uncapped. Promotion adds 2.5% publisher fans and relegation subtracts 2.5%, once. |
| Fallback ranking | Off. Match top and bottom 10% across adjacent tiers | Start at zero. Move only when lower publisher outscores upper. Keep separate from annual ranking. |

### Awards and prestige rewards

| Award | Prestige | Scoring |
| --- | ---: | --- |
| Publisher of the Year | +50 | All chapters published by the company |
| Mangaka of the Year | +30 | All chapters by the mangaka |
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
| Production | Hard editor ceiling 75 + 0.25 × editor skill or a soft ceiling | Separate skill point targets, annual point sums and a dedicated one-shot arc remain alternatives. |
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

## Difficulty presets

Rules in [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Finances and Economy](Finances%20and%20Economy.md) · [Ideas for Development](Ideas%20for%20Development.md)

Choose **Easy**, **Normal**, **Hard** or **Custom**. The demo uses Normal, the baseline for testing. Custom starts from a preset.

**Custom sliders.** Difficulty multipliers range from ×0.50 to ×2.00, with ×1.00 equal to Normal. Keep counts, fixed loan terms and world generation separate. The [payoff gift](Finances%20and%20Economy.md#starting-loan-payoff-gift) uses $10,000 as its base, giving a range of $5,000 to $20,000. The amounts in parentheses are previews.

The starting loan from your uncle funds the opening balance once and uses one loan slot. Only this loan has 0% interest over 10 years, including in Custom. Divide the starting loan by 120 to calculate the monthly repayment. Show it in Finances. Weekly office rent is a separate expense based on floor area, rent per tile and the rent multiplier.

- Overriding a difficulty setting switches the preset to Custom. Unlisted controls retain their Normal values. World generation is independent of difficulty. Adjusting world size, rival capacity, starting fans or event probabilities leaves the selected difficulty unchanged.
- Apply player modifiers once. The proposed scope leaves rivals at Normal. Apply the bank multiplier to the base rate before the debt surcharge. Use the listed loan amounts directly. Calculate the maximum loan slots from starting slots and completed upgrades.
- Scale copies before rounding and calculate revenue from those copies. Scale newly acquired fans once before the cap. Do not repeat the multiplier on conversions or scale existing fans. For example, $480 weekly rent becomes $360 on Easy or $600 on Hard.
- The RP modifier changes research output. RP requirements stay fixed. Scale positive work stress separately from recovery. Apply the XP modifier once to directly earned skill XP, excluding genre expertise and derived overall XP. These three controls can each be reset to ×1.
- When customizing, use whole counts for people, slots and titles. Keep minimums at or below maximums, probabilities within 0–100% and costs nonnegative. Normalize relative weights and require a nonzero total for each draw. Recalculate dependent previews after each change.

| Difficulty setting | Easy | Normal | Hard |
| --- | ---: | ---: | ---: |
| Starting loan from your uncle | $62,500 | $50,000 | $37,500 |
| Starting loan payoff gift | ×1.25 ($12,500) | ×1 ($10,000) | ×0.75 ($7,500) |
| Starting loan slots (including family loan) | 3 | 2 | 1 |
| Base borrowing limit per bank loan | $31,250 | $25,000 | $18,750 |
| Bank base interest rate multiplier | ×0.75 | ×1 | ×1.25 |
| Mangaka contract costs | ×0.75 | ×1 | ×1.25 |
| Weekly office rent | ×0.75 | ×1 | ×1.25 |
| Copies sold | ×1.25 | ×1 | ×0.75 |
| New fans | ×1.25 | ×1 | ×0.75 |
| Bailout loan annual interest | 3.75% | 5% | 6.25% |
| Bailout loan term | 7 years | 5 years | 3 years |
| Research output | ×1.10 | ×1 | ×0.90 |
| Work stress gained | ×0.90 | ×1 | ×1.10 |
| Employee and mangaka skill XP | ×1.10 | ×1 | ×0.90 |
