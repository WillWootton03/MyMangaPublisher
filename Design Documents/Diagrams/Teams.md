# Teams — System Diagrams

**Source document:** [Teams](../Teams.md)

## What this system does

Editing teams let the player group editors and delegate decisions. You start with one editing team that you manage yourself.

- **No senior editor:** you make every decision, and no meeting room is needed.
- **Senior editor appointed:** any editor can be made a team's head. You then choose, one by one, which of eleven responsibilities they handle. The appointment opens the team’s saved settings. While the lead is available, delegated decisions run automatically. You still get a pause for everything you kept.
- **Meeting room:** a team with a senior editor needs one functional meeting room with a meeting table. Without it, only the senior editor is penalized, until the room works again or they step down.
- **Editor replacement.** Delegated assignment is one of eleven responsibilities. A separate switch controls auto-hiring for outstanding vacancies.

The tutorial and demo use one manual team. Team creation, promotions, delegation and meeting room penalties are outside those modes. Research teams follow the [research room rules](../Offices.md#research-rooms).

---

## Simulation and performance

```mermaid
flowchart TB
  A["Staff or leadership change"] --> B["Update affected team and lead availability"]
  B --> C["Route pending vacancies once through Editors"]
  D["New decision"] --> E{"Available lead and responsibility delegated?"}
  E -->|Yes| F["Owner resolves automatically"]
  E -->|No| G["Owner requests player decision"]
  H["Room, furniture or lead changes"] --> I["Refresh affected lead modifier"]
  J["Weekly close"] --> K["Employees checks stress once for working leads"]
```

[Work selection](../Calendar%20and%20Simulation.md#selecting-work) uses the editor’s team before removing membership. Process leadership changes before vacancy decisions. Recheck only affected room assignments. No polling per work step. The tutorial and demo always use manual handling.

[Performance checks](../Performance.md#editing-teams) count affected teams, routes, pauses, notices, hires and room checks. Verify that loading during leave preserves saved selections without another appointment pop-up or duplicate hire.

## Class diagram

[Team management](#team-management) · [Delegation](#delegation-and-decision-routing) · [Meeting rooms](#meeting-room-handling) · [Connections](#relation-diagram)

### Team management

```mermaid
classDiagram
  direction TB
  class EditingTeam {
    +Guid Id
    +Guid PublisherId
    +string Name
    +Guid? SeniorEditorId
    +Guid? MeetingRoomId
    +DelegationSettings Delegation
    +AppointSeniorEditor(Guid editorId) void
    +RemoveSeniorEditor() void
    +AssignMeetingRoom(Guid roomId) void
  }
  class TeamService {
    +CreateTeam(Guid publisherId, string name) EditingTeam
    +DisbandTeam(Guid teamId) void
    +MoveEditor(Guid editorId, Guid toTeamId) void
    +TeamOf(Guid editorId) EditingTeam
    +TeamsFor(Guid publisherId) List~EditingTeam~
    +RebuildMembershipIndex() void
    +OnLeadAvailabilityChanged(Guid editorId) void
  }
  TeamService o-- EditingTeam
  TeamService ..> Editor : reads TeamId
  TeamService ..> Employee : checks leave
```

[Team membership](../Teams.md#membership-and-appointments) is saved on `Editor.TeamId`. Index members in a runtime `Dictionary<Guid, HashSet<Guid>>` keyed by team ID. Rebuild it on load. Update only affected sets on hire, transfer and departure. The lead ID belongs to the team. [Editors](Editors.md#class-diagram) derives senior status by ID comparison. The first team follows the same rules as every other team.

| Trigger | Action |
| --- | --- |
| Appoint or replace | Verify membership, set the lead ID and immediately display the existing team settings. Preserve its room. |
| Temporary leave | Keep the appointment. Route new decisions manually. Skip delegated vacancy hiring. |
| Return | Reuse saved choices only if this editor still leads the team. No appointment prompt. |
| Resign, step down or transfer out | Clear the lead ID and any personal room penalty. Keep the team’s selections and room for the next appointment. |

### Delegation and decision routing

```mermaid
classDiagram
  direction TB
  class DelegationSettings {
    +HashSet~TeamResponsibility~ Delegated
    +bool AutoHire
    +Delegate(TeamResponsibility responsibility) void
    +Revoke(TeamResponsibility responsibility) void
  }
  class DecisionRouter {
    +Route(EditingTeam team, TeamResponsibility task) DecisionRoute
  }
  class TeamResponsibility {
    <<enumeration>>
    SetScoutingPreferences
    AcceptOrRejectPitches
    NegotiateAndSignContracts
    RenewContracts
    SelectStoryArcs
    HandleMangaEvents
    CancelOngoingManga
    AssignEditorsToManga
    ManageWorkloads
    HireEditors
    FireEditors
  }

  class DecisionRoute {
    <<enumeration>>
    Automatic
    PausePlayer
  }

  EditingTeam *-- DelegationSettings
  DelegationSettings --> TeamResponsibility
  DecisionRouter ..> EditingTeam : checks lead and selections
  DecisionRouter --> DecisionRoute
```

[Routing](../Teams.md#delegation) returns `Automatic` only for an available lead with that responsibility enabled. Otherwise return `PausePlayer`. Read the mode and current availability on each decision. Do not modify the saved switches during leave. The owning system retains the subject, decision ID and outcome. A route grants permission only. Calendar handles pause and resume.

| Responsibility | Executing system |
| --- | --- |
| Scouting preferences and pitches | Editors |
| Negotiation, signing and renewal | Contracts |
| Arc selection | Story Arcs with Manga |
| Manga event decisions | Events |
| Cancellation | Manga with Contracts |
| Assignments and workload | Editors |
| Hiring and dismissal | Employees |

**Vacancy exception.** Use [EditorVacancyService](Editors.md#class-diagram). On permanent departure, route affected assignments once. During paid leave, pause the editor’s titles and keep the assignments until return. Manual handling pauses for one notice. Delegated handling fills open slots first. For uncovered titles, recheck demand before hiring when `AutoHire` is on. If off or hiring fails, notify without pausing. A missing workstation alone pauses work while preserving the assignment. Never recruit for that reason alone.

### Meeting room handling

```mermaid
classDiagram
  direction TB
  class MeetingRoomCheck {
    +RefreshFor(EditingTeam team) void
  }
  MeetingRoomCheck ..> EditingTeam : lead and room IDs
  MeetingRoomCheck ..> Room : IsFunctional
  MeetingRoomCheck ..> GameSettings : proposed effects
  MeetingRoomCheck ..> Employee : affected lead only
```

[Offices](Offices.md#class-diagram) supplies `Room.IsFunctional(rules)`. Require one meeting room with a table per led team from appointment onward, regardless of delegation. Refresh the working lead’s productivity modifier when leadership, availability, room assignment or furniture changes. Remove it on restoration or loss of leadership. Apply any stress once via `Employee.UpdateStress()` at weekly close. Suspend workplace penalties during leave.

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `Editor` | Editors | Team membership and derived senior status |
| `Employee` | Employees | Employment, leave, weekly stress and Management XP |
| `Room` | Offices | Assigned meeting room functionality |
| `GameSettings` | Settings | Proposed modifier amounts |

### Key rules behind the members

All entity IDs are GUIDs. [20A · A](../Teams.md#senior-editor-availability) keeps eleven selections and one separate vacancy auto-hiring switch on the team. A new appointment opens them for review. Management thresholds remain a [future idea](../Ideas%20for%20Development.md#senior-editor-delegation). The [missing-room values](../Settings.md#teams-and-delegation) remain unconfirmed at −10% productivity and +2 stress per week.

---

## Relation diagram

How Teams connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Teams"]
    direction TB
    ED["<b>Editors</b><br/>team members, senior editor"]
    OFF["<b>Offices</b><br/>functional meeting rooms"]
    EMP["<b>Employees</b><br/>staff, leave, return and departure"]
    SET["<b>Settings</b><br/>proposed room modifiers"]
    GM["<b>Game Modes</b><br/>manual-only in tutorial and demo"]
  end

  T(["<b>Teams</b>"])

  subgraph OUT["Reads from Teams"]
    direction TB
    EDO["<b>Editors</b><br/>scouting preferences, pitches,<br/>assignments, vacancies"]
    CON["<b>Contracts</b><br/>negotiation, signing, renewals"]
    ARC["<b>Story Arcs</b><br/>arc selection"]
    MAN["<b>Manga</b><br/>cancellation"]
    EVT["<b>Events</b><br/>manga event choices"]
    EMPO["<b>Employees</b><br/>hiring and firing editors,<br/>lead penalty"]
    CAL["<b>Calendar</b><br/>pause or keep running"]
  end

  ED --> T
  OFF --> T
  EMP --> T
  SET --> T
  GM --> T
  T --> EDO
  T --> CON
  T --> ARC
  T --> MAN
  T --> EVT
  T --> EMPO
  T --> CAL

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef core fill:#7c3aed,stroke:#4c1d95,color:#ffffff
  class GM,CAL,SET,EVT setup
  class ED,EMP,EDO,EMPO people
  class CON,ARC,MAN pub
  class OFF co
  class T core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Editors → Teams | Editors are grouped in the staff list; any one can be appointed senior editor |
| Offices → Teams | A functional meeting room with a table satisfies a lead's requirement |
| Employees → Teams | Employment, departure and temporary leave determine whether the lead can act. |
| Settings → Teams | Read proposed room effects. The switch selections belong to each team. |
| Game Modes → Teams | The tutorial and demo keep the starting team manual |
| Teams → Editors | Delegated scouting preferences, pitch decisions, assignments, workloads and vacancy reassignment |
| Teams → Contracts | Delegated negotiation, signing and renewals |
| Teams → Story Arcs | Delegated arc selection |
| Teams → Manga | Route cancellations for execution with Contracts. |
| Teams → Events | Route manga event choices. Events retains the event and outcome. |
| Teams → Employees | Delegated hiring and firing; the missing-room penalty on the lead |
| Teams → Calendar | Delegated decisions keep the clock running; kept decisions pause it |
