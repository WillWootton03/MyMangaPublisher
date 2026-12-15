# My Manga Publisher: Research

Dec 14, 2026 · @Will

Researchers unlock permanent company boosts through a research tree. My Manga Publisher is a real-time manga publishing tycoon in Unity, starting in rural Japan in 1980. [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU).

All numbers in this doc are placeholders until playtesting.

## Researchers

- Researchers are staff with a desk. Hiring, pay, raises, stress, mood and traits follow [Employees](https://claude.ai/artifact/Rca5qLSty8P7Au24tBzw6E).
- One skill, Research, from 1 to 100. XP to the next point = current skill x 10.
- Each generation, a researcher makes skill x 0.1 research points (skill 70 = 7), changed by stress, mood and traits. There are 10 generations a week, as for mangaka.
- Researchers work in teams that pool their points on one node, one team per research room ([Offices](https://claude.ai/artifact/EkZqk232qyLHcBRYNqv59L)).
- Research is available from the start. The uncle's office fits one researcher, and the tutorial has you research your first topic.

## Cost and speed

Each node has a cash price, paid when you start it, and a point cost. Topics and genres always cost the same. Every other node's cost is set by its tier: the decade or prestige level that opens it.

| Node or tier | Opens | Points | Cash | 1 researcher | 2 researchers | 4 researchers |
| --- | --- | --- | --- | --- | --- | --- |
| Topic | From the start | 100 | $10,000 | 2 weeks | 1 week | 0.5 weeks |
| Genre | From the start | 200 | $30,000 | 4 weeks | 2 weeks | 1 week |
| Tier 1 | 1980s or prestige 1 | 200 | $10,000 | 4 weeks | 2 weeks | 1 week |
| Tier 2 | 1990s or prestige 2 | 500 | $25,000 | 10 weeks | 5 weeks | 2.5 weeks |
| Tier 3 | 2000s or prestige 3 | 900 | $50,000 | 18 weeks | 9 weeks | 4.5 weeks |
| Tier 4 | 2010s or prestige 4 | 1,400 | $100,000 | 28 weeks | 14 weeks | 7 weeks |
| Tier 5 | 2020s or prestige 5 | 2,000 | $200,000 | 40 weeks | 20 weeks | 10 weeks |

Times are at skill 50 (50 points a week per researcher), with no stress, mood or trait changes. A prestige-gated node can only be started at that level or higher. Research already running finishes if you drop, and a researched node stays unlocked.

## Research nodes

| Node | Branch | Opens | What it does | Points to research |
| --- | --- | --- | --- | --- |
| Topic (shown as ?) | Genres and topics | From the start | Unlocks one topic | 100 |
| Genre | Genres and topics | From the start | Unlocks one genre | 200 |
| \[Decade\] \[room\] items | Office | Its decade, 1990s to 2020s | Unlocks that decade's items for one room: desk area, meeting room, staff room, library, reception, kitchen, dining hall, bathroom, building (doors, windows, elevator). Each is slightly better than the last decade's | Per room: 1990s 500, 2000s 900, 2010s 1,400, 2020s 2,000 |
| Loan size I to V | Business | One per decade | +25% maximum loan each | I 200, II 500, III 900, IV 1,400, V 2,000 |
| Loan interest I to V | Business | One per decade | -5% of your loan interest rate each | I 200, II 500, III 900, IV 1,400, V 2,000 |
| Contract costs I to V | Business | One per decade | -2% contract costs each | I 200, II 500, III 900, IV 1,400, V 2,000 |
| Per chapter contracts | Business | After your first one-shot release | Unlocks the Per chapter contract | 200 |
| Per time period contracts | Business | Prestige 3 | Unlocks the Per time period contract | 900 |
| Per completed manga contracts | Business | Prestige 4 | Unlocks the Per completed manga contract | 1,400 |
| Known genres only | Staff | Prestige 1 | Editors only pitch manga in genres you know | 200 |
| Known topics only | Staff | Prestige 1 | Editors only pitch manga with topics you know | 200 |
| Editor training I to V | Staff | One per prestige level | +5% editor skill XP each | I 200, II 500, III 900, IV 1,400, V 2,000 |
| Talent network I to V | Staff | One per prestige level | +3% pitch quality each | I 200, II 500, III 900, IV 1,400, V 2,000 |
| Workload planning I to V | Staff | One per prestige level | -10% overload penalty each | I 200, II 500, III 900, IV 1,400, V 2,000 |
| Staff comfort I to V | Staff | One per prestige level | +2 mood for all staff each | I 200, II 500, III 900, IV 1,400, V 2,000 |
| Stress care I to V | Staff | One per prestige level | -5% staff stress gain each | I 200, II 500, III 900, IV 1,400, V 2,000 |
| Assistants I to V | Production | One per prestige level | +3% mangaka points each | I 200, II 500, III 900, IV 1,400, V 2,000 |
| Mangaka health I to V | Production | One per prestige level | -5% mangaka stress gain each | I 200, II 500, III 900, IV 1,400, V 2,000 |
| Creative support I to V | Production | One per prestige level | +2 mangaka inspiration each | I 200, II 500, III 900, IV 1,400, V 2,000 |

- **Genres and topics:** you start with your company's main and secondary genres and 3 topics: one good fit for the main genre, one good fit for the secondary, and one neutral for both (if none, neutral for the main). Every current genre can be researched from the start. Pitches in unknown genres or topics: [Editors](https://claude.ai/artifact/3ktgYu3mHnVNQZiraxmTp8).
- **Office:** new decade items never unlock on their own. 1980s items are available from the start, and rooms can be researched in any order. Items and bonuses live in [Offices](https://claude.ai/artifact/EkZqk232qyLHcBRYNqv59L).
- **Business:** you start with only the One-shot contract. Loan rules live in [Finances](https://claude.ai/artifact/Djidb4KSFD8WUgM8iDVeLR), contract rules in [Contracts](https://claude.ai/artifact/SH2FTbtnZnMaJKEqDSDKxw).

## Not part of research

- Trends: a separate skill later (Trends doc).
- Marketing: channels unlock by decade only (Marketing doc).
- AI publishers don't research ([Publishers](https://claude.ai/artifact/FzBf2hWPuRPSDxnChAwJB7)).

## Connects to

Employees, Offices, Finances, Contracts, Editors, Mangaka, Manga, Run goals and modes (starting genres), Prestige, Publishers.

## Questions to explore

None open right now.
