# My Manga Publisher

At 25, you lose your job as a mangaka in Tokyo and return to rural Japan without savings. Your uncle lends you the starting cash and rents you his old office. You found a manga publishing company and manage its editors yourself.

> **Playtesting rule for all documents.** Treat every number as a test value until explicitly confirmed. Approving a mechanic leaves its values open for tuning.

## The Campaign

Run a publisher in Japan from January 1980 through December 2029. The [calendar](Calendar%20and%20Reporting.md#the-simulation-clock) has four weeks per month and 48 weeks per year. You stay in charge as staff and creators age and retire. The story spans five years. Optional achievements run in the background throughout the Campaign.

Choose a generated or historical world and a separate economic setting. Pitches, competitors and market events shape each run. If cash runs out, loans and a one-time family bailout can buy time. Bankruptcy ends the Campaign.

## What the player does

1. Hire editors and direct their scouting. Build a specialty or cover several audiences. Start with one team under your direct supervision. In the full game, promote an editor to team lead to delegate decisions.
2. Review pitches and browse Japan’s 50 best-selling manga. Approach available creators, agree on terms and assign an editor to each title.
3. Guide each series by choosing arcs and managing workload. A promising debut might mean stretching your best editor too thin.
4. Publish chapters. Track quality, popularity, sales and fans. Decide which contracts to renew and how to handle a series that ends early.
5. Reinvest in staff, office space, marketing and research. Compete for annual awards and a place on the prestige ladder.

## Where to find the rules

| Look up | Design documents |
| --- | --- |
| Campaign setup and time | [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Calendar and Reporting](Calendar%20and%20Reporting.md) |
| People and progression | [Employees](Employees.md) · [Editors](Editors.md) · [Teams](Teams.md) · [Mangaka](Mangaka.md) · [Relationships](Relationships.md) |
| Publishing a series | [Manga](Manga.md) · [Story Arcs](Story%20Arcs.md) · [Chapter Quality](Chapter%20Quality.md) · [Contracts](Contracts.md) |
| Audience and revenue | [Fans](Fans.md) · [Trends](Trends.md) · [Sales](Sales.md) · [Marketing](Marketing.md) |
| Company operations | [Offices](Offices.md) · [Research](Research.md) · [Finances and Economy](Finances%20and%20Economy.md) |
| Competition and events | [Publishers](Publishers.md) · [Events](Events.md) · [Awards](Awards.md) · [Prestige and Progression](Prestige%20and%20Progression.md) |
| Deferred features and alternatives | [Ideas for Development](Ideas%20for%20Development.md) |

## Presentation and technology

Most decisions happen in the inbox, staff list, catalog, contracts panel, ledger and calendar. A low-poly 3D office shows employees at work. Covers and portraits use 2D ink illustrations. The existing character model has about 480 triangles and interchangeable parts randomized in C#.

The 1980s office uses paper folders, stamps, desk calendars and Japanese music from the period. Typewriter, stamp and telephone sounds accompany actions. A fanfare marks the awards. The interface, art and music change each decade.

Build for offline, single-player PC play in Unity and C#, targeting modest hardware. Keep titles, creators and events in editable spreadsheets or JSON. Support saving and loading from the first playable build.

Game Dev Story informs the pace and annual awards, Mad Games Tycoon 2 the office and production systems, and Football Manager the use of staff for scouting.

## Production

Build and test each system in isolation. Once two systems work independently, test them together. Repeat after each addition.

1. **First publishing test.** Use four editors and a small group of mangaka. Assign editors to series, publish one chapter at a time, inspect the results and adjust values between releases. This test can run without weekly sales, research unlocks or annual awards. The four editors are a test roster only.
2. **First playable year.** Add hiring, contracts, the calendar and finances as each system passes its own tests. Run one office for a year. Introduce contract unlocks and awards when the systems they rely on are ready.
3. Add office expansion, fans, prestige and events.
4. Add marketing, research, rivals, goals and lifelines. Extend the Campaign through December 2029.
5. Complete historical content, art, audio and the tutorial.

Watch for excessive pauses, crowded menus and release schedules that leave little time for other decisions. Keep the historical content budget manageable.

## Review queue

All 73 review groups are complete. [Deferred ideas](Ideas%20for%20Development.md#open-questions) remain outside this prototype review.
