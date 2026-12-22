# Offices — System Diagrams

[Offices design](../Offices.md) · [Room checklist](../Offices.md#rooms) · [Asset table](../Offices.md#assets) · [Move confirmation](../Offices.md#moving-buildings)

## What this system does

The player builds rooms and places furniture on a tile grid. Each building tracks the purchase cost of its current assets.

**Buildings and moving.**
- **Start:** the Phase 3 test uses one 12 × 12 floor with a free 6 × 6 office in the upper-right corner. Keep two 20 × 20 floors for the full Tier 1 listings.
- **Tiers:** each prestige tier unlocks the matching office tier, up to a Tokyo high-rise at tier 5. Three listings are generated per tier at game start.
- **Rent:** $0.60 per tile per week.
- **Moving.** Moving is optional. A same-tier lease costs two weeks of the destination rent, an upgrade costs four and a downgrade is free. Confirm the sale of all items before moving.
- **Selling.** Recover 60% of original purchase cost. The move quote shows the sale and the lease separately.

**Rooms.**
- **Room designation.** Drag a typed area at least 3 × 3. Matching zones expand or join along open edges. Shift-click fills to walls and doorways. Delete, Ctrl-click and the Y removal tool clear just the designation. The Wall tool draws a line or a rectangle independently.
- **Phase 3 rooms** include Office, Research, Kitchen and Bathroom. Meeting rooms, staff rooms, dining halls, libraries and reception remain planned.

**Staff and needs.**
- **Workstations.** Editors and marketers use functional offices. Researchers use research rooms. Marketers also need a phone and the required fax equivalent. Rival staffing follows prestige limits.
- **Shared needs.** In the first-year test check for a functional kitchen and bathroom. Defer dining hall checks until the room is available. The full model compares their capacities with headcount. Apply individual trait protection once.
- **Room mood.** Require a cooler, trash can and the room’s normal checklist. In a workroom that includes a complete workstation. Failure sets actual and target mood to zero. Otherwise give each worker the full [room score](../Offices.md#shared-room-mood) based on the occupied building’s tier. No extra item counts apply. The first three windows each add 2. Doors add nothing.

**Equipment.** Validate models against completed research for the relevant category. Keep purchased models when new research unlocks.

Rivals use [fixed tier areas](../Offices.md#rival-offices). Skip listings, layout generation and ordinary workstation and facility checks.

---

## Simulation and performance

```mermaid
flowchart TB
  A["Move, layout, assignment or staff change"] --> B["Refresh affected rooms, mood items and capacity"]
  B --> C["Recheck affected stations and notify work systems"]
  B --> D["Update room objectives and display"]
  W["WeeklyProcessor · staff close"] --> E["Read essentials and needs once<br/>Score each room using the occupied tier"]
  E --> F["Employees · apply weekly effects once"]
```

- **Immediate.** Update only affected rooms, links and totals. A shared wall can affect two rooms. Recheck assignments and marketing eligibility on equipment loss. A move rebuilds the affected building. No layout edit applies a weekly penalty.
- **Weekly.** [WeeklyProcessor](../Calendar%20and%20Simulation.md#period-processors) calls `OfficeNeeds.Shortages()` once per player office before staff settlement. Pass the result, staff room availability and each workroom’s final mood inputs to Employees. Skip rivals and avoid furniture scans per employee.
- **Test.** Record elapsed time, rooms refreshed, affected workers and shortage calls in the [dispatch trace](../Performance.md#period-dispatch-trace). Repair a shortage before weekly close and expect zero penalties. Repeat with a persistent shortage across a save during December week 4. Fail on repeated charges or penalties, stale capacity or duplicate assignments. Use the [shared limits](../Performance.md#timing-targets).

## Class diagram

### Building generation and moves

```mermaid
classDiagram
  direction TB
  class ListingGenerator {
    +GenerateListings(Random rng) List~Building~
    +GenerateBuilding(int tier, Random rng) Building
    -RollArea(int tier, Random rng) int
    -RollFloors(int tier, int area, Random rng) int
    -FitShape(float floorArea, Random rng) Vector2Int
  }
  class Building {
    +Guid Id
    +int Tier
    +string Name
    +List~Floor~ Floors
    +int TotalArea
    +bool IsStartingOffice
    +decimal AssetPurchaseTotal
    +WeeklyRent(decimal difficulty) decimal
    +LeaseFee(Building current, decimal difficulty) decimal
    +ResaleValue() decimal
  }
  class OfficeService {
    +QuoteMove(Building target) MoveQuote
    +ConfirmMove(MoveQuote quote) bool
  }
  class MoveQuote {
    +Guid OriginId
    +Guid DestinationId
    +decimal SaleProceeds
    +decimal LeaseFee
  }
  ListingGenerator ..> Building : generates
  OfficeService ..> Building : moves
  OfficeService ..> MoveQuote : validates
```

| Member | Rule |
| --- | --- |
| `GenerateListings()` | Three listings per tier at setup. Tier 1 has two 20 × 20 floors. Apply the [starting layout](../Offices.md#starting-layout) only on game start. No start has a meeting room. |
| `GenerateBuilding()` | Follow [floor and area limits](../Offices.md#generating-a-building) for tiers 2–5. Choose a feasible floor count up to 10 and a ratio of 1.0–2.0. Reroll the listing if either rounded area is outside its inclusive limits. Save the actual total. |
| `WeeklyRent()`, `LeaseFee()` | Use actual tiles × $0.60 and apply difficulty once. Tier 1 costs $480 weekly on Normal. Calculate the lease from destination rent. The starting lease is free. |
| `AssetPurchaseTotal`, `ResaleValue()` | Update on purchase or sale, including owned fixtures. Moving an item changes neither cost nor ownership. Rebuild on load. The bank and move quote use the same 60% resale calculation. |
| `QuoteMove()`, `ConfirmMove()` | Display the amounts before commitment. Cancel has no effects. Revalidate the origin, destination and amounts. Requote if changed. On success settle once, clear old assets, update rent and assignments, then notify Game Modes. Keeping an office in a bailout requires no move. |

### Construction and room checks

```mermaid
classDiagram
  direction TB
  class Floor {
    +int Index
    +int Width
    +int Depth
    +TileGrid Grid
    +List~Room~ Rooms
    +List~PlacedItem~ Items
    +List~WallEdge~ Walls
  }
  class TileGrid {
    -bool[,] occupied
    +IsFree(RectInt area) bool
    +Occupy(RectInt area) void
    +Release(RectInt area) void
  }
  class WallEdge {
    +Vector2Int Tile
    +EdgeSide Side
    +WallFeature Feature
    +bool IsOuter
    +Guid? PurchasedItemId
  }
  class Room {
    +Guid Id
    +RoomType Type
    +RectInt Bounds
    +Set~Tile~ Footprint
    +List~Guid~ ItemIds
    +int Doors
    +int Windows
    +RefreshOpeningCounts() void
    +IsAccessible() bool
    +IsFunctional(RoomRules rules) bool
    +MissingRequirements(RoomRules rules) List~string~
    +ServiceCapacity(NeedType need) int
    +MeetsMoodRequirements() bool
    +SharedRoomMood(int officeTier) float
    +ResearchMultiplier() float
    +MarketingEffectMultiplier() float
    +CampaignCostMultiplier() decimal
  }
  Floor *-- TileGrid
  Floor *-- WallEdge
  Floor *-- Room
```

`OfficeService.BuildWall()` edits a tile edge (north, east, south or west). An edge holds a wall, door or window. Exterior walls come with the building. Marking and clearing a room is free. Each new interior wall edge costs $20. See [room construction](../Offices.md#building). Count a purchased fixture once even when two rooms share its edge. Stairs and later elevators link floors.

`TileGrid` records the bounding rectangle, type and any irregular footprint. A wall edit preserves the designation. `RoomInspection` checks whether a marked tile can be reached from the entrance and verifies the [room checklist](../Offices.md#rooms). Open rooms are allowed. A missing cooler or bin forces the room’s mood to zero. Track this separately from the workstation check. A staff room requires a couch and an Enrichment item. Vending machines never qualify.

`Room.RefreshOpeningCounts()` reads the room’s actual wall edges after edits or on load. Cache [Doors = actual doors and Windows = min(actual windows, 3)](../Offices.md#door-and-window-counts). Keep every opening on the grid. Refresh both rooms for a shared door, retaining one purchase record. Pass the capped window count to Employees at weekly close.

### Furniture and equipment

```mermaid
classDiagram
  direction TB
  class PlacedItem {
    +Guid Id
    +AssetType Asset
    +Guid? RoomId
    +Vector2Int Position
    +int Rotation
    +Guid? MountId
    +int AttachmentSlot
    +ChairAt(int side) PlacedItem
    +decimal PurchasePrice
    +ResaleValue() decimal
  }
  class AssetDefinition {
    +AssetType Type
    +string DisplayName
    +PlacementType Placement
    +Vector2Int Footprint
    +NeedType? Serves
    +int Capacity
    +decimal BaseCost
    +bool IsEnrichment
    +string? RequiredResearchId
    +float ResearchBonus
  }
  class PlacementType {
    <<enumeration>>
    Floor
    Desk
    DiningSeat
    Wall
    ExteriorWall
  }
  class AssetCatalog {
    +Get(AssetType type) AssetDefinition
    +ForRoom(RoomType room) List~AssetDefinition~
    +IsUnlocked(AssetType type, research) bool
    +LoadFromData(string json)$ AssetCatalog
  }
  PlacedItem ..> AssetDefinition : purchased model
  AssetCatalog o-- AssetDefinition
  AssetDefinition --> PlacementType
```

```mermaid
classDiagram
  direction TB
  class OfficeService {
    +BuildWall(Floor floor, WallEdge edge) void
    +AssignRoom(Floor floor, RectInt bounds, RoomType type) Room
    +RemoveDesignation(Room room) void
    +PlaceItem(Floor floor, AssetType asset, Placement target) PlacedItem
    +MoveItem(PlacedItem item, Placement target) bool
    +SellItem(PlacedItem item) decimal
  }
  class RoomRules {
    +Vector2Int MinimumSize
    +RequiredAssets(RoomType room) List~AssetType~
    +OptionalObjectives(RoomType room) List~AssetType~
    +Allows(RoomType room, AssetType asset) bool
  }
  OfficeService ..> RoomRules : validates
  OfficeService ..> AssetCatalog : checks unlocks
```

- **Placement** supplies the tile, rotation and relevant desk or wall edge. Verify room compatibility, required research and available space before charging. Rugs occupy a separate layer beneath floor furniture. A wall item claims one or two adjacent edges on one face at window height. Doors and windows reserve both faces. Desk attachments and wall mounts use their support. Exterior windows require an outside edge.
- **Kitchen placement** uses [counter slots and overhead checks](../Offices.md#kitchen-placement). TileGrid checks both the wall fixture and the floor item against the same room-facing tile. A range hood requires an oven. A covered island loses access to both slots.
- **Bathroom placement** follows the [stall and toilet roll rules](../Offices.md#bathroom-placement). The stall owns the floor tiles and one toilet slot. A standalone toilet reserves its front tile using the shared access grid. The roll and toilet move independently. When they share a tile, placement and rotation require the roll to be on a side wall.
- **Dining chairs** use [four table-relative sides](../Offices.md#dining-tables-and-chairs), independent of accessory slots. Each chair is a separate purchase. Moving or removing the table includes its attached chairs. A chair can also be moved or removed individually. Highlight the table and occupied rows only. The DiningTable surface accepts one centered accessory.
- **Research** owns equipment progression. The purchased asset identifies its model. Check its research requirement or starting availability. Never save a decade per item or replace placed equipment automatically. A later unlock cannot change an earlier purchase price.
- **Costs** use `decimal`. Unknown prices and footprints stay [deferred](../Offices.md#office-build-checklist). Use the same resale rate for an individual sale and a whole-building sale.

### Employee movement

```mermaid
flowchart LR
  A[Player hire] --> B[Create model from shared rig and employee ID]
  B --> C{Arrival point}
  C -->|Tiers 1 and 2| D[Front door]
  C -->|Tiers 3 to 5| E[Elevator and landing]
  E --> D
  D --> F{Accessible assigned chair?}
  F -->|Yes| G[Walk to chair, sit and work]
  F -->|No| H[Wait in free space]
  G --> I[Stand and retrace route]
  H --> J[Retrace route]
  I --> K[Leave until next morning]
  J --> K
  K --> C
```

`OfficeRoutes` shares one search from the front door between room checks and staff paths. A layout change invalidates that search. `OfficeGridPreview` checks the player's staff revision so hires and departures do not require scanning the global employee pool every frame. The simulation clock drives staggered arrivals, work poses and departures. Routes share a walking speed. The longest route starts first, with space between employees at the door. Each employee fades in and out at the entrance. Reserve 0.375 seconds inside each eight-second commute for an empty entrance between days. The animation system awards no production ticks. Dismissal and office teardown release the model and animation graph.

### Workstations and assignments

```mermaid
classDiagram
  direction TB
  class Employee {
    +Guid? WorkstationId
  }
  class Workstation {
    +Guid DeskId
    +Guid? ChairId
    +Guid? ComputerId
    +Guid? PhoneId
    +Guid? FaxId
    +IsComplete() bool
    +IsMarketerReady() bool
    +Supports(Employee employee) bool
  }
  class OfficeService {
    +StaffCapacity(Building building) int
    +AssignStation(Employee employee, Guid? requestedStationId) bool
    +RecheckAssignments(Room room) void
  }
  Employee --> Workstation : WorkstationId matches DeskId
  Workstation ..> PlacedItem : groups
  OfficeService ..> Workstation : checks eligibility
```

`Employee` references [Employees](Employees.md). Store the assignment only on `Employee.WorkstationId`. It references `Workstation.DeskId`, the desk’s GUID. Replacing a component leaves that key intact. Removing the desk clears the assignment. Prefer the selected compatible station, otherwise randomly select an eligible free station and keep the result. Do not reroll on a weekly check or reload.

- **Capacity.** Count complete desk, chair and computer sets in functional offices and research rooms. Check the [role requirements](../Offices.md#workstation-assignments) before assigning. The off-map founder and home-based mangaka need none.
- **Station loss.** The employee remains paid and idle. Pause that editor’s manga or researcher’s contribution. [Marketing](../Marketing.md#campaign-lifecycle) removes the marketer from affected campaigns and suspends them until reassignment. Do not treat lost equipment as a resignation.

### Facilities and room effects

```mermaid
classDiagram
  direction TB
  class OfficeNeeds {
    +Capacity(NeedType need, List~Room~ rooms) int
    +Shortages(int headcount, bool presenceOnly) List~NeedType~
    +HasStaffRoom() bool
  }
  class NeedType {
    <<enumeration>>
    Kitchen
    Dining
    Bathroom
  }
  WeeklyProcessor ..> OfficeNeeds : once per player office
  OfficeNeeds ..> Room : refresh on edits
  OfficeNeeds ..> NeedType
```

| Input | Rule |
| --- | --- |
| Capacity | Sum service in functional rooms. Oven 4, fridge 2, microwave 2, furnished dining table 2, shower 4, toilet 2 and sink 1. |
| Shortages | First year checks for presence only. In the full model, with 10 staff and 9 kitchen places, two Brings Lunch holders still count. Only the other eight take the kitchen penalties. A tenth place restored before close prevents all kitchen penalties. |
| `MeetsMoodRequirements()` | Functional room with a water cooler and trash can. A workroom needs a complete desk, chair and computer set. |
| `SharedRoomMood(officeTier)` | Pass the occupied `Building.Tier` as T. Each complete workstation earns 5 × its lowest component level. Each supplemental item earns 5 × its own level. Apply the [independent caps](../Offices.md#shared-room-mood) once per room. Workstations fill 60 mood at 15 × T points, extras fill 40 at 10 × T. Return the combined score, preserving fractions. |
| Staff room and windows | Pass functional staff room availability once per office and window count per employee’s room to [Employees](../Employees.md#office-needs). |
| Research | `Room.ResearchMultiplier()` returns 1.00–1.15 for a functional research room. Count the first two reference bookshelves and the second complete station [even if vacant](../Offices.md#research-rooms). Recompute when furnishings change. |
| Marketing | `Room.MarketingEffectMultiplier()` gives 1.05 for an all-marketer office, otherwise 1. `Room.CampaignCostMultiplier()` gives 0.95 with a copier, otherwise 1. |
| Meeting room | [Teams](../Teams.md#meeting-rooms) checks one functional meeting room per led team and penalizes only its lead. |
| Reception and library | Reception improves walk-in chance. The library improves editor skill XP. |

Instance IDs use `System.Guid`. `AssetDefinition.RequiredResearchId` references a stable [research node string ID](Research.md#research-tree) or is empty for starting equipment. Tile coordinates and bounds use Unity’s `Vector2Int` and `RectInt`. The panels show different members of the same `OfficeService`.

## Relation diagram

How Offices connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Offices"]
    direction TB
    PRE["<b>Prestige</b><br/>office tier unlocks"]
    RES["<b>Research</b><br/>decade equipment per room type"]
    FIN["<b>Finances</b><br/>cash for rent, moves, furniture"]
    EMP["<b>Employees</b><br/>office headcount"]
    GM["<b>Game Modes</b><br/>starting layout, room missions, difficulty"]
    CAL["<b>Calendar</b><br/>weekly facility check"]
  end

  O(["<b>Offices</b>"])

  subgraph OUT["Reads from Offices"]
    direction TB
    EMPO["<b>Employees</b><br/>workstations, needs, windows,<br/>staff room, reception"]
    RESO["<b>Research</b><br/>research rooms and bonuses"]
    MKT["<b>Marketing</b><br/>phones, fax, copier, marketing office"]
    TEAM["<b>Teams</b><br/>meeting rooms"]
    FINO["<b>Finances</b><br/>rent, lease fees, purchases,<br/>resale value"]
    PUB["<b>Publishers</b><br/>rival office tiers"]
    GMO["<b>Game Modes</b><br/>room checks and completed move"]
  end

  PRE --> O
  RES --> O
  FIN --> O
  EMP --> O
  GM --> O
  CAL --> O
  O --> EMPO
  O --> RESO
  O --> MKT
  O --> TEAM
  O --> FINO
  O --> PUB
  O --> GMO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#c2410c,stroke:#7c2d12,color:#ffffff
  class GM,GMO,CAL setup
  class EMP,EMPO,TEAM people
  class MKT aud
  class RES,FIN,RESO,FINO co
  class PRE,PUB comp
  class O core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Prestige → Offices | Office tier N unlocks at prestige N |
| Research → Offices | Each new decade's equipment, researched one room type at a time; 1980s items are available from the start |
| Finances → Offices | Cash for rent, lease fees, construction and furniture |
| Employees → Offices | Staff counts and workstation requirements, including employees with protective traits |
| Game Modes → Offices | Furnished or empty starting office; building missions use the room checklist; difficulty adjusts rent |
| Calendar → Offices | Dispatch the weekly shortage check. New decades make equipment research available. |
| Offices → Game Modes | Supply required and optional room checks and confirm a completed move for Mission 22. |
| Offices → Employees | Workstations, room essentials, shared room scores, shortages by facility, windows, reception and functional staff room availability. Employees applies [trait protection](../Employees.md#office-needs) and [staff room recovery](../Employees.md#stress) once per week. |
| Offices → Research | Research rooms house teams; furnishings add RP |
| Offices → Marketing | Marketer equipment, the marketing office bonus and the copier discount |
| Offices → Teams | Meeting rooms for teams with a senior editor |
| Offices → Finances | Rent, actual prices paid, resale at 60%, and confirmed sale and lease amounts. Build undo reverses the exact amount. Close or load clears both history stacks. |
| Offices → Publishers | Rivals use fixed [area and rent](../Offices.md#rival-offices) for the occupied tier |
