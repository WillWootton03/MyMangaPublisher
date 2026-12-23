# Editing teams

Start with one editing team. The player manages its editors directly. Delegation comes later. See the [Teams diagrams](Diagrams/Teams.md#class-diagram).

## Tutorial and demo

Keep the starting team under manual control. The founder works off-map. Hiring editors, including the second editor in Mission 21, requires no meeting room. Team creation, promotions, delegation and meeting room penalties are outside the tutorial prototype and demo.

## Team leadership

In the full game, group editors in the staff list. Even twenty teams of one can remain under manual control. Creating a team leaves leadership and delegation unchanged.

Appoint any [editor](Editors.md) as a team’s head to make them its **senior editor**. The same rule applies to the starting team and every team created later.

| Team leadership | Who handles decisions? | Meeting room |
| --- | --- | --- |
| No senior editor | The player handles every decision. Delegation is unavailable. | None required |
| Senior editor appointed | The lead handles the responsibilities the player delegates. The player retains the rest. | One functional room for that team |

### Membership and appointments

[Editor.TeamId](Diagrams/Editors.md#class-diagram) is the saved membership record. A team stores its lead’s editor ID and assigned meeting room ID. Compare the editor’s ID with that team’s lead ID to determine senior status. On load, rebuild a lookup from each team ID to its member IDs. Update only the affected teams on a hire, transfer or departure. The starting team follows the same rules as every other team.

**Appointment.** Appoint a member of the team and immediately open that team’s [delegation settings](#delegation). Show all 11 responsibilities and the separate auto-hiring switch with their current selections. A new team starts under manual control. Changing the lead preserves the selections and room assignment. The player can review or change the selections in the pop-up. Closing it leaves the displayed settings intact.

### Senior editor availability

**20A · A.** Keep the team’s settings separate from whether the lead can act. Check the lead’s availability before routing affected vacancies, including the lead’s own titles.

| Change | Decision handling | Saved team state |
| --- | --- | --- |
| Temporary absence, including burnout leave | The player handles new decisions. Use the manual vacancy menu for permanent departures only. The absent editor keeps all assigned manga. Suspend automatic hiring for vacancies. | Keep the lead ID, room and all selections. |
| Same lead returns | Resume the saved delegation automatically for future decisions. | No appointment pop-up. Never repeat a decision already handled. |
| Lead steps down, transfers out or leaves permanently | Clear the lead ID. The player takes over until another appointment. | Keep the room assignment and selections. Clear the former lead’s room penalty. |
| New lead appointed, including during an absence | Immediately open the settings pop-up with the retained choices. Route future decisions through the new lead. | Replace the lead ID. An earlier lead returning from leave cannot displace the new one. |

## Meeting rooms

- No meeting room comes with the [starting building](Offices.md#starting-layout). The requirement begins on appointment, even before the player delegates the first task.
- Assign one [functional room](Offices.md#rooms) with a meeting table to each team with a lead. A replacement lead uses the same room.
- A missing room or table penalizes only the team lead. Clear the penalty when the room works again or the editor steps down. A team without a lead returns to manual control.
- Research teams follow their own [research room rules](Offices.md#research-rooms).

**Proposed test values only.** Use the [office room check](Offices.md#rooms) on appointment, room reassignment, a change in room or furniture availability and return from leave. While the room is missing or nonfunctional, reduce only the working lead’s productivity by 10%. If still short at weekly close, [Employees](Employees.md#stress) adds 2 stress once. A room change never awards stress immediately. Suspend workplace effects during burnout leave. Both amounts remain unconfirmed.

## Delegation

Choose responsibilities individually for each team. The eleven responsibilities below and the independent vacancy auto-hiring switch are for the full game. Teams determines whether the player or the available senior editor handles each decision. The system that owns the action executes it once. The [simulation manager](Calendar%20and%20Simulation.md#the-simulation-clock) pauses for player decisions and keeps running for automatic ones.

| Area | Responsibilities |
| --- | --- |
| Scouting | Set scouting preferences. Accept or reject pitches. |
| Contracts | Negotiate and sign contracts. Renew contracts. |
| Series | Select story arcs. Handle manga-related events. Cancel ongoing manga. |
| Staffing | Assign editors to manga. Manage workloads. Hire editors. Fire editors. |

**Routing.** Editors handles scouting, pitches, assignment and workloads. Contracts handles signing and renewal. Story Arcs supplies arc selection, Events handles manga event choices, and Manga coordinates cancellation with Contracts. Employees handles hiring and dismissal. Keep the pending choice with its owner and use its ID across pauses and reloads.

**Editor replacement.** Set assignment and vacancy auto-hiring separately for each team. The latter is distinct from delegating ordinary hiring. Delegated reassignment runs without pausing. If no slots remain, auto-hiring determines whether to recruit or notify the player. Manual teams use the paused menu. If recruitment fails, send the same nonblocking notice as when automatic hiring is off. Losing a workstation alone keeps the editor assigned and pauses affected work without opening a vacancy. See [editor vacancies](Editors.md#editor-unavailable) for the full procedure.

*Future idea.* Test [Management requirements by responsibility](Ideas%20for%20Development.md#senior-editor-delegation) for more demanding decisions.
