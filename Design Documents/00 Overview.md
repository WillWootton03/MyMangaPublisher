# My Manga Publisher

At 25, you lose your job as a mangaka in Tokyo and return to rural Japan with no savings. Your uncle lends you money and rents you his old office. You start a publishing company and manage its editors.

> **Playtesting rule for all documents.** Treat every number as a test value until explicitly confirmed. Approving a mechanic leaves its values open for tuning.

## How to use the design documents

The Markdown documents in the root of `Design Documents` are the source of truth. Each system’s document defines its rules. [Settings](Settings.md) collects configurable values. Balance alternatives and future ideas stay inactive until approved.

**Design flags** combine a severity and a type. Search for either or both, such as `High · Balancing` or `High · Performance`.

- **Balancing** marks gameplay outcomes to tune during playtesting.
- **Performance** marks processing time, memory or save size to measure. Link the concern to its [test workload](Performance.md#workloads). Use the [failure rules](Performance.md#failure-rules) to classify actual test results.

- 🟡 **Light** covers local tuning and rare edge cases.
- 🟠 **Medium** marks recurring effects that can skew decisions, affect pacing or slow repeated operations.
- 🔴 **High** marks potential exploits or major effects on finances, competition, progression or simulation speed.

Use [the diagrams](Diagrams/ARCHITECTURE.md) as visual guides when implementing the systems. If a diagram conflicts with the written rule, follow the rule and correct the diagram. Record approved gameplay changes in the owning document first.

## The Campaign

Run a Japanese publisher from January 1980 through December 2029. Each [game year](Calendar%20and%20Simulation.md#the-simulation-clock) has 48 weeks. Staff and mangaka age and retire while you stay in charge. The story covers five years. Optional achievements run throughout the Campaign.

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
| Campaign setup and time | [Settings and presets](Settings.md) · [Game Modes and Tutorial](Game%20Modes%20and%20Tutorial.md) · [Calendar and Simulation](Calendar%20and%20Simulation.md) |
| People and progression | [Employees](Employees.md) · [Editors](Editors.md) · [Teams](Teams.md) · [Mangaka](Mangaka.md) · [Relationships](Relationships.md) |
| Publishing a series | [Manga](Manga.md) · [Story Arcs](Story%20Arcs.md) · [Chapter Quality](Chapter%20Quality.md) · [Contracts](Contracts.md) |
| Audience and revenue | [Fans](Fans.md) · [Trends](Trends.md) · [Sales](Sales.md) · [Marketing](Marketing.md) · [Change Log 1 Sales and AI Publishing](Changelogs/Change%20Log%201%20Sales%20and%20AI%20Publishing.md) |
| Company operations | [Offices](Offices.md) · [Research](Research.md) · [Finances and Economy](Finances%20and%20Economy.md) |
| Competition and events | [Publishers](Publishers.md) · [Change Log 2 AI](Changelogs/Change%20Log%202%20AI.md) · [Events](Events.md) · [Awards](Awards.md) · [Prestige and Progression](Prestige%20and%20Progression.md) |
| Simulation performance | [Performance budgets, debugging and retests](Performance.md) · [Simulation architecture](Diagrams/Calendar%20and%20Simulation.md) |
| Deferred features and alternatives | [Ideas for Development](Ideas%20for%20Development.md) |

## Presentation and technology

Most decisions happen in the inbox, staff list, catalog, contracts panel, ledger and calendar. A low-poly 3D office shows employees at work. Covers use 2D ink illustrations. Keep initials for employee icons. The office character set contains 60 outfit combinations with 1,056–1,556 triangles each. Only player hires need a model and an Animator in the office. Remove both when employment ends.

### Shared employee animations

[Shared_Character_Citizen.glb](../Assets/GameAssets/Characters/Shared/Shared_Character_Citizen.glb) supplies the 18 shared clips. Each outfit keeps the same 13 bones, bone names, hierarchy and rest pose. Its mesh has its own skin weights. An individual Animator can play the shared clips at its own time.

- **New outfit** — Export the mesh and armature from Blender with animation export disabled. In the Unity GLB Inspector select **Animation → None** and **Scene Object Creation → Always**, then Apply. This preserves the `Rig/Hips` path even without embedded motion. Keep the GLB and its `.meta` together.
- **New motion** — Author it once on the master rig. Export the master with the full set of actions and use **Animation → Mecanim** for that file. The original outfit GLBs still contain their standalone animations for external previews. Unity skips those copies.
- **Check** — Run `EmployeeAnimationTests` in Edit Mode to catch duplicate imports or changed bone paths. When spawning a player hire, put the Animator on the model root above `Rig`.

The 1980s office uses paper folders, stamps, desk calendars and Japanese music from the period. Typewriter, stamp and telephone sounds accompany actions. A fanfare marks the awards. The interface, art and music change each decade.

### Game menu and sound settings

Outside build mode, press **Esc** or click **Menu** to open the game menu. Esc backs out one screen at a time. The office ignores camera and build input while the menu is open. Both windows follow the office UI decade.

The prototype lists Resume, Save, Load, Settings, Quit to Main Menu and Exit Game in that order. Only Settings and Exit Game are active. Exit Game closes the standalone game or ends Play mode in Unity.

**Settings → Sound** is available from the title screen and the game menu. All five sliders start at 100% and last for the current session, including a return to the title screen. Changes take effect during dragging.

| Control | What it adjusts |
| --- | --- |
| Total Volume | Final output after peak limiting. Muting keeps the other four settings and playback positions intact. |
| Effects | Item pickup, placement, sales, structure placement and nearby workstation typing. |
| UI | Menu clicks, floor changes, recap page turns and office moves. Clicks reuse the placement recording at a higher pitch and reduced level. |
| Music | The personal playlist in My Songs. |
| Ambiance | Office and nature loops blended by zoom, plus passing traffic. |

### Office audio

The office shuffles the My Songs playlist at session start and cycles through it. A single song loops. The bottom-left player shows the track title, progress, animated bars and previous, play/pause and next buttons. After five seconds of playback, Previous restarts the current song. At five seconds or earlier it goes back one track. Both actions preserve the pause state. Collapse the player to a music-note button without changing playback. Pausing music leaves effects active.

Give new assets and player actions appropriate sound feedback as they are added. Standard build items inherit the placement cues. Selecting an item for placement or picking it up plays one pickup cue. A successful drop plays a distinct cue once, even for a group. Hovering, dragging between cells, failed or cancelled drops, undo and redo are silent. Pickup uses Item Swing and landing uses Item Place.

For new interactions, reuse an effect from the [audio library](../Assets/Offices/Resources/GameAudioLibrary.asset) through `OfficeAudio.PlayEffect` when the action occurs. After adding audio to `Assets/GameAssets`, run **Tools → My Manga Publisher → Refresh Audio Library** and check the action in Play mode with music both playing and paused.

### Technology

Use Unity and C# for offline, single-player PC play on modest hardware. Keep manga, mangaka and events in editable spreadsheets or JSON. Identify every saved record, such as publishers, employees, mangaka, manga and contracts, by a GUID. Support saves from the first playable build.

Game Dev Story informs the pace and annual awards, Mad Games Tycoon 2 the office and production systems, and Football Manager the use of staff for scouting.

## Production

Build the [Game Demo](Game%20Demo.md) first. Its 22 tutorial missions are the first playable release target. Build and test each system in isolation. Once two systems work independently, test them together. Repeat after each addition. Run the [performance checks](Performance.md#test-plan) at each stage and review failed cases before sign-off.

1. **First publishing test.** Use four editors and a small group of mangaka. Assign editors to series, publish one chapter at a time, inspect the results and adjust values between releases. This test can run without weekly sales, research unlocks or annual awards. The normal Campaign starts with no staff and a choice of three first hires.
2. **First playable year.** Add hiring, contracts, the calendar and finances as each system passes its own tests. Run one office for a year. Introduce contract unlocks and awards when the systems they rely on are ready.
3. Add office expansion, fans, prestige, events, research, rivals, goals and lifelines. Integrate tutorial missions as their systems become playable.
4. Verify the [demo](Game%20Demo.md#prototype-checks) through the December 1989 cutoff, including all 22 missions, saves and failure paths. Keep marketing disabled.
5. After the demo, add marketing, extend the Campaign through December 2029 and complete historical content, art and audio.

Watch for excessive pauses, crowded menus and release schedules that leave little time for other decisions. Keep the historical content budget manageable.

## Editing guidelines

When condensing these documents, remove repetition and material that clearly falls outside the subject. Move relevant rules to their owning document and link back. Preserve mechanics, formulas, exceptions, worked examples, compatibility tables and alternative balance values. Check the changes against the previous version. Keep uncertain details for review.

## Review queue

Questions through 87 are resolved. No open decisions remain for the first publishing test.

Group 74 remains deferred until [office placement testing](Offices.md#office-build-checklist). [Deferred ideas](Ideas%20for%20Development.md#open-questions) stay outside this review.
