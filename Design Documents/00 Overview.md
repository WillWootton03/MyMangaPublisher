# My Manga Publisher: High-Level Overview

Dec 13, 2026 · @Someone

Every system gets a short breakdown here, and the full detail comes later, one system at a time. All placeholder guesses have now been settled with Will's answers.

## The game in one page

**Pitch.** A management / tycoon game set in rural Japan around 1980. You are a failed mangaka who comes home from Tokyo, rents a tiny office from your uncle, and builds a publishing company that grows to dominate manga in Japan and then the world.

**Player fantasy.** "I failed as an artist, but I have the eye. I find the talent nobody else sees and shape the history of manga." This is also the setup of the tutorial at the start of both Sandbox and Campaign games.

**Game modes.**

- **Campaign:** a run with a chosen run goal. Your uncle can bail you out once if you go broke.
- **Sandbox:** open-ended play with no end goal. Custom settings such as starting cash, number of rivals, and start year.

**World setting.** Chosen at the start of any game:

- **Dynamic:** every mangaka and manga is generated fresh, so each playthrough is unique.
- **Real-life based:** parody versions of real mangaka and manga appear when they historically would. Starting later means earlier parody manga already exist.

**Genre and presentation.** PC tycoon. Mostly UI, with a small low-poly office scene full of low-poly staff.

**Pillars.**

1. **Every run is unique.** Random talent, random manga, random events, and a chosen run goal.
2. **There is always a way out.** The game always offers an escape from game over.

**Reference points.** Game Dev Story (pace, charm, yearly awards), Mad Games Tycoon 2 (production pipeline and staff), Football Manager (scouting through staff rather than directly).

## Time and pacing

- The game runs in **real time**, in **weeks**. A week is the basic tick.
- Pause and speed controls (1x, 2x, 4x). One week takes about 10 to 15 seconds at 1x. The game auto-pauses when a decision needs the player (a pitch, a contract, an event).
- Editors can bring pitches **every week**.
- Each manga pays out on its **publication cycle**: weekly, bi-weekly, or monthly, as set in its contract.
- **Awards** close out **each year**.
- A game runs for as long as the player wants, letting them live through manga history. The Campaign's main story covers the first 5 in-game years.

**Decades.** Every 10 years (1980s, 1990s, 2000s, 2010s, 2020s) the UI, art style, and music update to match the new decade, and the player gets a breakdown of how the last decade went.

## Core loop

1. **Hire** editors (and later marketers and researchers).
2. **Intake:** editors bring pitches from mangaka.
3. **Sign:** the player offers contracts to the mangaka they want.
4. **Publish:** each cycle, manga earn sales, fans, and prestige.
5. **Awards:** at year end, wins boost sales, prestige, and fans.
6. **Expand:** move to bigger offices for more slots and boosts, then repeat at a larger scale.

## Systems overview

Each system lists its purpose, a basic breakdown, and what it connects to.

### Editors (drafted)

- **Purpose:** the talent pipeline. The player never searches for manga directly.
- **Basics:** hired into free office slots. Each week there is a base chance of a pitch, raised by editor skill. Editor skill caps the quality of pitches and of the manga they oversee, and drives mangaka growth.
- Each editor has a skill level, a genre specialty, and a salary. They roll 1 to 3 traits (for example "Talent Scout" or "Tough Love").
- Each manga gets one editor. An editor's level sets how many manga they can handle at once, and taking on more than that hurts their work.
- **Connects to:** Offices (slots), Mangaka, Manga, Finances (salary), Prestige.

### Mangaka

- **Purpose:** the talent. Who you sign decides how good your catalogue can become.
- **Basics:** each mangaka has a talent level, a growth potential, preferred genres, speed, and a personality.
- Mangaka grow with each published chapter, faster under a skilled editor. They can burn out, get poached by rivals, or demand more money once famous.
- **Legends** are earned, not pre-made. When a new era begins, legend slots open up for the top-selling manga, and those manga become legends.
- **Connects to:** Editors, Manga, Contracts, Events, Awards, Rivals.

### Manga

- **Purpose:** the product that earns money, fans, and prestige.
- **Basics:** each manga has a title, genre, topic, target age group, and quality. Quality comes from mangaka talent, capped by editor skill.
- Popularity does not decline on its own. It keeps growing while quality holds, and only drops if quality falls off. The player can still choose to end a series.
- Where manga come from depends on the world setting: generated each playthrough (Dynamic), or parody versions of real manga at their historical time (Real-life based).
- **Connects to:** Mangaka, Editors, Fans, Marketers and researchers, Awards, Finances.

### Contracts

- **Purpose:** the main decision point. How you sign people shapes cash flow and risk.
- **Basics:** a contract sets the publication cycle (weekly, bi-weekly, monthly), pay, and length.
- **Three contract types:** per chapter, per time period, and per completed manga (the chapter count is set when the contract is signed). Faster publication cycles raise the mangaka's weekly stress (burnout).
- Mangaka can accept, counter, or refuse. Renewals come up when contracts end. How negotiation works depends on the contract type.
- **Connects to:** Mangaka, Manga, Finances, Events.

### Fans

- **Purpose:** the audience. Fans turn into sales and help win awards.
- **Basics:** each manga builds its own fan base. Your company also has an overall reputation with readers.
- Fans are split by age group (kids, teen boys, teen girls, adults) and by genre taste. Fans of one series give a small boost to your new series in the same genre.
- **Trends:** genre tastes shift over time and set each genre's audience; details in the Trends doc.
- **Connects to:** Manga, Marketers and researchers, Awards, Finances.

### Marketers and researchers

- **Purpose:** the way to grow sales beyond raw quality.
- **Basics:** marketers boost sales of chosen manga. Researchers uncover boosts across genres, topics, and age groups.
- Marketers run campaigns (posters, TV ads, merchandise) that cost money for a temporary sales boost. Researchers reveal which genres and topics are trending now, and unlock permanent boosts through a research tree.
- **Connects to:** Offices (slots), Fans, Manga, Finances.

### Offices

- **Purpose:** the visible sign of growth, and the cap on staff.
- **Basics:** you start in your uncle's small office. Bigger properties give more editor and mangaka slots plus boosts.
- **5 office tiers**, from the uncle's office up to a Tokyo high-rise. Each tier adds floor area and floors. Placeholder sizes: the uncle's office is 20 x 20 with an optional second floor; tier 5 is a 10 to 20 story building at 100 x 100. Moving up costs a one-time lease signing fee, and rent rises with each tier.
- **Free-build space:** like Mad Games Tycoon, the player places desks and builds extra rooms wherever they want inside the space they have.
- **Connects to:** every staff system, Finances, the tutorial.

### Awards

- **Purpose:** the yearly highlight; each win adds prestige ([Awards doc](https://claude.ai/artifact/CK1pf2YqWG5efcdVWHbd1h)).
- **Basics:** a ceremony in the last week of December, before the prestige ladder. Every publisher competes, the player and all AI publishers. A win gives prestige, popularity, fans, and mangaka motivation.
- **Categories (11, fixed for now):** Publisher of the Year, Mangaka of the Year, Manga of the Year, Best New Series, Best Series per age group (4), Best Art, Best Characters, and Best Arc. Top 5 by a points score from sales, fans gained, and quality are nominated; a ±10% roll picks the winner.
- **Connects to:** Manga, Mangaka, Fans, Prestige, Publishers, Run goals.

### Events

- **Purpose:** the moment-to-moment drama and the source of tough choices.
- **Basics:** events such as mangaka production problems and editors pushing pitches ask the player to decide.
- Event types: production problems (missed deadline, burnout, writer's block), staff (poaching offers, raise demands), market (boom, recession, new magazine trend), and history (real-era moments, like the rise of anime adaptations). Each has 2 or 3 choices with trade-offs.
- **Connects to:** almost everything; events are how systems push on each other.

### Prestige and progression

- **Purpose:** long-term growth for the company across a run.
- **Basics:** Prestige comes from published cycles and awards.
- Prestige points earned each year rank publishers on a yearly ladder; promotion or relegation moves your prestige (1 to 5) up or down. There are no perks; long-term bonuses come from research. Higher prestige also brings better editor and mangaka candidates to you. Staff and mangaka level up on their own.
- **Connects to:** Manga, Awards, Editors, Mangaka.

### Rivals

- **Purpose:** gives "dominate the space" a meaning and gives awards competition.
- **Basics:** 2 to 10 AI rival publishers share the market with you.
- Rivals compete for mangaka, poach staff, and win awards. Market share is shown as a simple chart.
- **Connects to:** Mangaka, Editors, Awards, Fans, Run goals.

### Run goals

- **Purpose:** makes each run different and gives it an end point.
- **Basics:** used in Campaign mode and chosen at the start: dominate the space, reach a set wealth, reach a set prestige, own a set number of prestigious manga, or sign a set number of prestigious mangaka. Completing one grants an achievement. Sandbox mode has no run goal.
- There is no win screen: the game plays like a life, and a completed run goal grants an achievement while play continues. **Difficulty settings** change how manga releases happen, how sales and new fans are affected, rent costs, new contract costs, and how aggressive rival publishers are.
- **Connects to:** Finances, Awards, Rivals, Manga, Mangaka.

### Finances and lifelines

- **Purpose:** the pressure that makes decisions matter, plus the "always a way out" pillar.
- **Basics:** money in from sales; money out on salaries, contracts, rent, and marketing.
- **Lifelines:** bank loans in both modes. In Campaign mode only, your uncle can also bail you out.
- **Weekly ledger:** money updates every week as sales come in and costs go out, with a monthly report. **Loans:** research raises the maximum loan size, and the interest rate rises with your debt compared to the assets you own. **Bankruptcy** starts after 4 weeks of negative cash. **Uncle bailout:** once per Campaign, and you keep your current office. Game over comes when you are bankrupt with no loan or bailout left.
- **Connects to:** everything that costs or earns money.

## Setting, story, and tutorial

- Japan around 1980, before many household-name manga existed. The player lives through manga history.
- No main characters and no overarching story. The tutorial is the story: your uncle teaches the basics in his office and steps back once you move out. It opens both Campaign and Sandbox games.
- Historical manga use slightly altered real titles for copyright reasons.

## Presentation

- **Art.** A low-poly 3D office the player builds in, with staff at desks. A low-poly base character (about 480 triangles, randomizable parts) already exists. Manga covers and portraits as simple 2D art in a manga ink style. The art style updates each decade.
- **UI.** Most play happens in panels: inbox (pitches and events), staff, catalogue, contracts, finances, and a yearly calendar. The look changes every decade, starting as a 1980s office (paper folders, stamps, desk calendar) and moving through the 1990s, 2000s, 2010s, and 2020s.
- **Audio.** Music evolves each decade, starting with 1980s-style Japanese music. Typewriter, stamp, and phone sounds for UI feedback; a big fanfare for awards.

## Technical

- **Engine:** Unity (C#). The base character already includes a Unity C# randomizer script.
- PC, single player, offline. Very low hardware requirements.
- Data-driven content (mangaka, manga titles, events in spreadsheets or JSON) so systems are easy to tune. Save and load from day one.

## Production

**First playable:** one office, Editors, Mangaka, Manga, simple Contracts, Finances, and one year ending in Awards. If that loop is fun, everything else layers on.

**Milestones:**

1. First playable: the loop above with placeholder UI.
2. Growth: Offices, Fans, Prestige, Events.
3. Depth: Marketers and researchers, Rivals, Run goals, Lifelines, Sandbox mode.
4. Content and polish: history content, art, audio, tutorial.

**Risks:** balancing many linked systems; the amount of historical content; keeping a UI-heavy game readable.

## Future ideas

Kept out of the first build; worked through after a playable prototype. Details in [Ideas for development](https://claude.ai/artifact/XUKHyujBaGcCWsiwfVDJQo).

- **Anime adaptations:** studios offer to adapt popular manga, boosting sales and fans; would add a Best Anime Adaptation award.
- **Award campaigns and scandals:** ways to sway the yearly awards.

## Questions to settle

Every question below has been answered. The answers are built into the sections above.

| # | Area | Question | Suggested answer | Will's answer |
| --- | --- | --- | --- | --- |
| 1 | Title | What is the final game title? | Keep the working title for now | My Manga Publisher |
| 2 | References | Which games is this most like? | Game Dev Story, Mad Games Tycoon 2, Football Manager | Keep |
| 3 | Pacing | What speed controls, and how long is a week? | Pause, 1x, 2x, 4x; 10 to 15 seconds per week at 1x; auto-pause on decisions | Keep |
| 4 | Pacing | How long is a run, and does it end at a set year? | 20 to 30 in-game years (1980 to early 2000s), with the option to keep playing | Runs forever; Campaign main story lasts 5 in-game years |
| 5 | Editors | What stats does an editor have? | Skill level, genre specialty, salary, one trait | Skill, specialty, salary; rolls 1 to 3 traits |
| 6 | Editors | Is each manga assigned to one editor? | Yes; each editor handles a few manga at once | One editor per manga; editor level sets how many they can handle; overload hurts |
| 7 | Mangaka | How do mangaka change over time? | Grow with each chapter (faster under a good editor); can burn out, be poached, or ask for raises | Keep |
| 8 | Mangaka | Are there special "legend" mangaka? | Yes, lightly altered nods to real creators who appear in their era | Earned: each new era opens legend slots for top-selling manga |
| 9 | Manga | Do series rise and fall, and who ends them? | Popularity rises, peaks, declines; the player decides when to end a series | No natural decline; drops only if quality falls |
| 10 | Manga | How are titles made? | Altered real titles for historical manga; generated from word lists for the rest | World setting at start: Dynamic (all generated) or Real-life based (parodies at their historical time) |
| 11 | Contracts | Which terms can the player set? | Pay type (page rate or flat), royalty share, length, exclusivity; faster cycles earn more but risk burnout | Types: per chapter, per time, per completed manga; faster cycles raise weekly stress |
| 12 | Contracts | Can mangaka negotiate? | They accept, counter, or refuse; renewals come up when contracts end | Keep; varies by contract type |
| 13 | Fans | How are fans split? | By age group (kids, teen boys, teen girls, adults) and genre taste | Keep |
| 14 | Fans | Does reader taste change over time? | Yes, genre popularity shifts by decade | Genre tastes shift over time; see the Trends doc |
| 15 | Marketers and researchers | What do they actually do? | Marketers run paid, timed campaigns; researchers reveal trends and unlock permanent boosts in a research tree | Keep |
| 16 | Offices | How many office tiers, and how do you unlock them? | About 5: uncle's room up to a Tokyo tower, then overseas; each has rent and a cash plus prestige requirement | 5 tiers, no overseas; tiers add area and floors (20x20 up to 100x100, 10-20 stories) |
| 17 | Offices | Can offices be upgraded? | A few upgrade spots per office (break room, archive, print room) | Free-build like Mad Games Tycoon: place desks and rooms anywhere |
| 18 | Awards | What are the categories? | Best New Series, Best Series per age group, Mangaka of the Year; rivals compete | Keep, and add Publisher of the Year, Best Art, Best Characters, Best Arc |
| 19 | Events | What kinds of events are there? | Production, staff, market, and history events, each with 2 or 3 choices | Keep |
| 20 | Prestige | What does company prestige give? | Yearly ladder sets prestige 1-5 (no perks); staff and mangaka level up separately | Rename XP to Prestige; yearly ladder sets prestige 1-5; prestige also raises candidate quality |
| 21 | Rivals | What do rivals do? | Compete for mangaka, poach staff, win awards; market share shown in a chart | Keep |
| 22 | Run goals | Are there difficulty settings, and can you keep playing after a win? | Yes to both; difficulty changes target size and starting cash | No win; run goals give achievements. Difficulty affects releases, sales, new fans, rent, contract costs, rival aggression |
| 23 | Finances | When does bankruptcy start? | Weekly ledger and monthly report; bankrupt after about 8 weeks of negative cash | Weekly ledger plus monthly report; bankrupt after 4 weeks of negative cash |
| 24 | Finances | How do loans and the bailout work? | Loans have interest and get harder as debt grows; uncle bails you out once and you move back to his office | Research raises loan size; interest rises with debt vs assets. Uncle bailout once per Campaign; you keep your office |
| 25 | Sandbox | What can the player customize? | Starting cash, number of rivals, start year | Keep |
| 26 | Art | What is the art direction? | Low-poly 3D office diorama; 2D ink-style manga covers and portraits | Keep; art style updates each decade |
| 27 | UI | What should the UI look like? | A 1980s office: paper folders, stamps, desk calendar | UI updates each decade, 1980s to 2020s; decade-in-review every 10 years |
| 28 | Audio | What should it sound like? | City-pop and lo-fi music; typewriter, stamp, and phone sounds; fanfare at awards | Music evolves each decade, starting with 1980s Japanese music |
| 29 | Technical | How is content stored? | Data-driven (JSON or spreadsheets); save and load from day one | Keep |
| 30 | Production | Are the first playable and milestones right? | Yes, as written in Production | Keep |
