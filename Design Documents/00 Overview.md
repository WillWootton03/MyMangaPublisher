# My Manga Publisher

At 25, you lose your job as a mangaka in Tokyo and return to rural Japan with no savings. Your uncle lends you money and rents you his old office. You start a publishing company and manage its editors.

> **Playtesting rule for all documents.** Treat every number as a test value until explicitly confirmed. Approving a mechanic leaves its values open for tuning.

## The Campaign

Run a Japanese publisher from January 1980 through December 2029. Each [game year](Calendar%20and%20Reporting.md#the-simulation-clock) has 48 weeks. Staff and mangaka age and retire while you stay in charge. The story covers five years. Optional achievements run throughout the Campaign.

Choose a generated or historical world and a separate economic setting. Pitches, competitors and market events shape each run. If cash runs out, loans and a one-time family bailout can buy time. Bankruptcy ends the Campaign.

## What the player does

1. Hire editors and direct their scouting. Specialize or cover several audiences. Manage the starting team yourself. In the full game, appoint a lead to delegate decisions.
2. Review pitches and browse Japan’s 50 best-selling manga. You can [approach](Contracts.md#player-initiated-recruitment) an available mangaka you previously signed if your relation is positive. Agree on terms and assign an editor.
3. Choose story arcs and manage each editor’s workload.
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

Use Unity and C# for offline, single-player PC play on modest hardware. Keep manga, mangaka and events in editable spreadsheets or JSON. Support saves from the first playable build.

Game Dev Story informs the pace and annual awards, Mad Games Tycoon 2 the office and production systems, and Football Manager the use of staff for scouting.

## Production

Build and test each system in isolation. Once two systems work independently, test them together. Repeat after each addition.

1. **First publishing test.** Use four editors and a small group of mangaka. Assign editors to series, publish one chapter at a time, inspect the results and adjust values between releases. This test can run without weekly sales, research unlocks or annual awards. The normal Campaign starts with no staff and a choice of three first hires.
2. **First playable year.** Add hiring, contracts, the calendar and finances as each system passes its own tests. Run one office for a year. Introduce contract unlocks and awards when the systems they rely on are ready.
3. Add office expansion, fans, prestige and events.
4. Add marketing, research, rivals, goals and lifelines. Extend the Campaign through December 2029.
5. Complete historical content, art, audio and the tutorial.

Watch for excessive pauses, crowded menus and release schedules that leave little time for other decisions. Keep the historical content budget manageable.

## Editing guidelines

When condensing these documents, remove repetition and material that clearly falls outside the subject. Move relevant rules to their owning document and link back. Preserve mechanics, formulas, exceptions, worked examples, compatibility tables and alternative balance values. Check the changes against the previous version. Keep uncertain details for review.

## Review queue

All active prototype questions through group 79 are resolved. Group 74 remains deferred until office construction testing.

[Office asset values](Offices.md#office-build-checklist) can wait for placement tests. [Deferred ideas](Ideas%20for%20Development.md#open-questions) stay outside this review.

Next review: collect configurable gameplay and balancing values from all design documents in [Settings](Settings.md).
