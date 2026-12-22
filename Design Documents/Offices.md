# Offices

Prestige unlocks five tiers of office buildings in Japan. The player builds rooms and chooses how to use each floor. See the [Offices diagrams](Diagrams/Offices.md).

## Current design

- Begin in the uncle’s Tier 1 building. Each prestige tier unlocks the matching office tier, up to a Tokyo high-rise at tier 5. Moving is optional.
- Generate listings at game start. Tier 1 has fixed dimensions. Tiers 2–5 vary in size and floor count.
- **Lease and rent.** For testing, calculate the upfront lease fee using the destination office's weekly rent. The starting office and moves to a lower tier have no lease fee. Moving within a tier costs two weeks of rent. Moving up costs four weeks of rent. Weekly rent equals total area times $0.60 per tile before difficulty adjustments. A 64,000-tile building costs $38,400 a week on Normal.
- **Moving items.** A confirmed move automatically sells all owned items in the old building. Individual and bulk sales return 60% of purchase price. See [moving buildings](#moving-buildings).
- **Every employee needs a workstation**, so office space caps your staff. The founder works off-map in the prototype and needs no workstation. Mangaka work from home and need no desk.
- [Rivals](Publishers.md#ai-publishers) use a fixed base size for their tier and skip listings.
- A [family bailout](Finances%20and%20Economy.md#family-bailout) lets the player keep the current office.

## Office listings

Generate three buildings per tier. Every Tier 1 building has two 20 × 20 floors, totaling 800 tiles. At $0.60 per tile, weekly rent is $480 on Normal.

| Tier | Total area (tiles) | Area per floor (tiles) | Example |
| --- | --- | --- | --- |
| 1 | 800 | 400 | Fixed at 20 × 20 on each of two floors |
| 2 | 1,200 to 1,800 | 400 to 900 | 20 × 40, 2 floors = 1,600 |
| 3 | 2,500 to 4,000 | 600 to 1,600 | 30 × 40, 3 floors = 3,600 |
| 4 | 6,000 to 10,000 | 1,200 to 3,600 | 50 × 60, 3 floors = 9,000 |
| 5 | 25,000 to 64,000 | 2,500 to 10,000 | 80 × 80, 10 floors = 64,000 or 100 × 100, 3 floors = 30,000 |

### Rival offices

**12B · A, prototype.** Use the midpoint of each tier’s area range for [rivals](Publishers.md#ai-publishers). Use the occupied tier until the [scheduled move](Publishers.md#rival-office-moves). Apply the same lease rule as for the player. Moving up costs four weeks of destination rent once. Moving down is free. Skip floor generation, furnishings, workstation limits and ordinary facility checks.

| Office tier | Fixed tiles | Weekly rent at $0.60 | Rent over 48 weeks |
| --- | ---: | ---: | ---: |
| 1 | 800 | $480 | $23,040 |
| 2 | 1,500 | $900 | $43,200 |
| 3 | 3,250 | $1,950 | $93,600 |
| 4 | 8,000 | $4,800 | $230,400 |
| 5 | 44,500 | $26,700 | $1,281,600 |

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Balance risk across all tiers.** Compare rent as a share of revenue, negative cash weeks and cash reserves before and after moves for players and rivals. Test low and high player areas at each difficulty alongside the fixed rival sizes. Watch the jump from Tier 4 to Tier 5.

### Starting layout

**Phase 3 playtest.** Use a single 12 × 12 floor on the Tier 1 village plot. The 6 × 6 furnished office occupies the upper-right corner, leaving 108 tiles outside it. The door on the street side is the fixed building entrance. The starter room, entrance, interior door, desk, chair and computer cost $0 and contribute $0 to resale and bank collateral. A replacement bought by the player uses its actual purchase price. Keep the $480 weekly Normal rent for this layout test. The full campaign keeps the planned building sizes.

The [tutorial setting](Game%20Modes%20and%20Tutorial.md#tutorial-and-demo) determines the initial furnishings. Outside this playtest, starts use the Tier 1 dimensions above.

| Start | Rooms and furnishings |
| --- | --- |
| Campaign with tutorial on | One enclosed office with a door, one desk, a computer on the desk and one chair. |
| Demo | Same furnished office as the tutorial. The tutorial is always on. |
| Campaign with tutorial off | Both floors start empty, without rooms or furniture. The player builds the first office. |

No start includes a meeting room. The player can remodel the starting office and move or remove its furnishings.

### Generating a building

Use the fixed dimensions above for Tier 1. Only tiers 2–5 use the following rolls, with a maximum of ten floors.

1. Roll the total area A, a random whole number in the tier's range.
2. Roll the floor count F, a random whole number from A ÷ (max area per floor), rounded up, to the smaller of 10 and A ÷ (min area per floor), rounded down.
3. Floor area = A ÷ F. Roll a shape ratio R between 1.0 and 2.0 (1.0 is square, 2.0 is twice as long as wide).
4. Width W = √(floor area ÷ R), rounded. Depth D = floor area ÷ W, rounded.
5. After rounding, calculate area per floor (W × D) and total area (W × D × F). Both must fall within the tier limits, including the endpoints. If either falls outside its range, discard the building and repeat from step 1 for that listing. Store and display the actual total area of the accepted building. Use this area to calculate rent.

All ranges are placeholders until playtesting.

## Moving buildings

Track the **total purchase cost of currently owned assets** for each building. Add the actual price paid on purchase and subtract that same amount on sale. Count each owned item once, including purchased fixtures. Count the dining table and each purchased chair separately, even when attached. Repositioning an item, changing the catalog price or unlocking research leaves the total unchanged. Rebuild the total from item records on load.

**Resale value = current assets’ total purchase cost × 60%.** Use this value for the move quote and [bank calculations](Finances%20and%20Economy.md#bank-borrowing-limit). The quote also shows the destination lease fee separately.

> All items in your current building will be sold for **$6,000**. The new lease costs **$960**. Move to the new building?
>
> **Sell all and move** · **Cancel**

Example above assumes $10,000 in purchases and a same-tier move to another $480/week building. Net cash rises by $5,040. The new rent is a recurring expense.

- **Cancel** leaves the building, items, staff assignments and ledger untouched. If the sale or lease amount changes before confirmation, show the revised quote first.
- **Confirm** sells everything and pays the lease in one transaction. Clear the old items and total, change the current building and update rent once. Recheck [workstations](#workstation-assignments) and room effects. Notify [Mission 22](Game%20Modes%20and%20Tutorial.md#tutorial-and-demo) only after a successful move out of the uncle’s building.
- A bailout that keeps the current building triggers no sale. [Furniture inventory](Ideas%20for%20Development.md#building-inventory) is deferred.

## Building

In the Furnish tab, search by item name, item type or assigned room. Partial words and minor spelling mistakes are accepted. Search narrows the selected room and item type. Clearing the search preserves those filters.

Show the grid only while Build is open. Use **Furnish** for items, **Rooms** for zones, **Structure** for doors, windows and archways, and **Tools** for Move, Wall and Remove room. **Finishes** opens a small flooring and wall palette. Shift-click to fill and hold Alt to restore a base finish.

The first-year Build menu offers **Office, Research, Kitchen and Bathroom**. A room works when a walkable route from the building entrance reaches a marked tile and the room meets its furniture checklist. Open zones and partially marked enclosures are valid. A blocked route suspends the room until access returns. Hover or select a room to see its tile count, item count and needs in the upper left. Red labels, outlines and bold red bullets flag incomplete rooms. Office and Research also show shared mood and current productivity.

**Build history.** Ctrl+Z reverses the full original transaction within the current Build session, even if a week ends. Ctrl+Y or Ctrl+Shift+Z repeats it. Closing Build clears both stacks on every floor. Loading starts a fresh history. Buying a desk for $1,000 and undoing it returns $1,000. Selling that desk pays $600. Undoing the sale restores the desk and takes back the $600. A move is free.

- **Walls** sit on the edges between tiles, so they don't use up floor tiles. The building's outer walls come with the office.
- **Room designation** is free. Drag at least 3 × 3 tiles to start. Extend a matching zone by dragging from it or marking a tile along a shared open edge. One tile can join two matching rooms. Diagonal contact alone keeps rooms separate. Shift-click fills to walls and doorways while preserving the existing type. A stroke that would overwrite a different type is rejected. Irregular shapes survive wall edits, undo and reload. Use Delete on a selection, Ctrl-click a zone or press Y and click to remove its designation. The walls, fixtures and furniture stay.
- **Wall controls.** Drag straight for one wall or diagonally for a rectangle. Each stroke uses one undo entry and charges $20 per new edge. Shift-drag removes the existing interior edges along the line or rectangle. A wall edit leaves the room type unchanged.
- **Rugs** can share tiles with furniture. Keep each rug within the floor and clear of walls and other rugs. A new wall cannot cut through a rug.
- **Wall items** use one continuous wall face, centered vertically on the window opening. Opposite faces can hold separate items. Keep the exterior face of the building, doorways and windows clear. Lowering a wall hides its items while still allowing a full placement preview. Removing a shared room boundary only removes items if their supporting wall is actually removed.
- Check furniture compatibility against the designated type, even while construction is incomplete. A room becomes usable only after it meets the full checklist.
- Place windows on outside walls. Show the full window mesh only while its wall is at full height. Lowering or hiding that wall hides the mesh and leaves the window count unchanged. The first three windows in a room each add 2 to its workers’ weekly [mood target](Employees.md#mood), up to +6. Doors provide access and have no mood bonus.
- [Stairs](#changing-floors) connect floors. Elevator travel is deferred.

### Changing floors

The Phase 3 playtest uses one floor and hides floor controls. The following rules apply when two 20 × 20 floors are enabled. Page Up, Page Down and the right-hand stair control select one floor at a time without wrapping. Show the current floor and total. Keep the camera, wall display mode, build menu and music in place. Switching views does not require a staircase.

Keep both floors loaded. Only the visible floor accepts placement and renders its contents. Each grid owns its occupancy, rooms, finishes, items and undo history. A hidden workstation still counts toward the building's totals. See [performance checks](Performance.md#office-floor-switching).

Hold a furnishing and change floors to carry it. A successful drop moves the same purchase, including attached seats and surface items. A separately dragged accessory still needs a compatible surface. Canceling or dropping on an invalid tile restores the original placement. A transfer or stair edit is one undoable action shared by both floors. If a newer action exists on the other floor, undo that action first.

**Stairs.** Place a 2 × 4 flight only where there is a floor above. Leave one walkable tile at the foot and one at the upper exit, aligned with the model and rotation. Keep both landing paths free of solid furniture and blocking walls. Reject a stair if its upper opening would displace an item, block access or cross a wall. The top floor always shows an invalid red stair preview.

The eight corresponding tiles upstairs reveal the stairwell and cannot receive items, rugs or paint. Moving, rotating or deleting the stairs restores the original finish and releases the old reservations. Undo and redo update both floors together. Count the stair purchase only once.

### Door and window counts

Store the **full door count** and up to **3 windows** per room for prototype checks. Keep every physical opening on the floor plan for access, editing and resale. A shared door counts once for each adjoining room.

Recount the affected rooms’ wall edges when boundaries or openings change and rebuild counts on load. Apply the cap only to windows. For example, removing one of four windows leaves three, so the bonus stays at +6. Weekly checks read the stored counts.

## Rooms

A designated room becomes functional once it meets the [construction and access rules](#building) and has the required items below. Use the same checklist for [tutorial objectives](Game%20Modes%20and%20Tutorial.md#room-objectives). Check the cooler and bin separately for [room mood](#shared-room-mood).

| Room | Minimum furnishings | Optional objectives | Purpose |
| --- | --- | --- | --- |
| Office | 1 desk, 1 chair and 1 computer | Add a second workstation for another employee or a window for mood | Editors and marketers work here. Marketers also need a phone and fax machine at their station. |
| Research room | 1 desk, 1 chair and 1 computer | Add a second complete workstation, reference bookshelves or a whiteboard | Houses one [research team](#research-rooms). |
| Meeting room | 1 meeting table with six included chairs | Add a presentation board | One per [editing team with a senior editor](Teams.md#meeting-rooms). Manually managed teams without a lead are exempt. |
| Staff room | 1 couch and 1 item tagged Enrichment | Add a coffee machine, a vending machine or another game | [Staff recovery](Employees.md#stress) once per office. −2 stress per week. The full model also grants +5 target mood. |
| Kitchen | 1 fridge and 1 microwave | Add an oven for more capacity | Provides food for staff. |
| Dining hall | 1 dining table with attached dining chairs | Attach more chairs or add a furnished table | Provides space for staff to eat. Extra tables increase capacity. |
| Bathroom | 1 toilet, 1 shower and 1 sink | Add another toilet or shower for more capacity | Covers staff bathroom needs. |
| Library | 1 bookshelf and 1 reading chair | Add a reading table or lamp | Improves editor skill XP. |
| Reception | 1 reception desk | Add a phone, waiting chairs or a company logo sign | Increases the chance of a rare walk-in candidate. |

**Staff capacity.** Each complete workstation in a functional office or research room supports one employee. A workstation needs a desk, chair and computer. See [marketer equipment](#marketers-in-offices) for additional requirements. Room size sets no further staffing limit.

*Future idea.* Test a [maximum worker count based on room size](Ideas%20for%20Development.md#room-size-and-staffing) alongside workstation capacity.

**Enrichment.** A TV, an arcade machine or any other game tagged Enrichment qualifies. A vending machine never counts. The couch is a separate requirement.

**Meeting rooms.** The [team leadership rules](Teams.md#meeting-rooms) determine room requirements and penalties. The tutorial and demo have no team leads or meeting room requirements.

**First-year playtest.** Check for a functional kitchen and bathroom at weekly close. One of each covers all staff. These rooms prevent a [missing facility penalty](Employees.md#office-needs) without rewarding extra capacity. The desk, chair and computer requirement applies to workrooms only. Defer dining hall checks until that room is available.

### Shared room mood

**Use the tier of the office the player occupies.** Prestige unlocks buildings. A promotion, relegation or viewing a listing leaves the room target unchanged. Recalculate when the player moves into a different building. The same rule applies to offices and research rooms.

**Check essentials first.** A room needs its [normal checklist](#rooms), a water cooler and a trash can. A workroom needs at least one complete workstation. Missing any essential forces actual and target mood to 0 for that room’s workers at weekly close, even with extra furnishings. A missing cooler or bin affects mood while a valid station can still operate. Removing a workstation component stops work at that station. If another complete station remains, it still counts. Non-work rooms keep their own equipment requirements.

**Score installed items.** Use equipment levels 1–5. A level 1 item contributes 5 points and each higher level adds 5, up to 25. Research unlocks new models. It leaves the levels of installed items unchanged.

| Category | What counts | Points |
| --- | --- | ---: |
| Workstation | One desk with its connected computer and chair, including a vacant set | 5 × lowest level of the three |
| Incomplete workstation | Desk missing its computer, chair or both | 0 |
| Supplemental | Desk accessories, plants, bookshelves, sofas, printers, water coolers and similar décor | 5 × each item’s level |
| Trash can | Required for mood. A recycling bin also qualifies. | 0 |

Count each placed item once. A desk plant fills the one accessory slot. Its points count once as supplemental. The computer uses its dedicated mount and the chair belongs to its station. Allow bookshelves in offices, research rooms and libraries. The [research multiplier](#research-rooms) stays separate. For testing, treat an eligible model with no specified level as level 1.

**Use points only.** The two categories fill independently. No fixed quantity of desks or extras is required beyond the essentials. Extra points in one category cannot fill the other.

| Occupied office tier | Workstation points for 60 mood | Supplemental points for 40 mood | Total points at both targets |
| --- | ---: | ---: | ---: |
| 1 | 15 | 10 | 25 |
| 2 | 30 | 20 | 50 |
| 3 | 45 | 30 | 75 |
| 4 | 60 | 40 | 100 |
| 5 | 75 | 50 | 125 |

For occupied tier **T**, let **W** and **S** be the workstation and supplemental point totals in one workroom.

- Workstation mood = min(60, 60 × W ÷ (15 × T)).
- Supplemental mood = min(40, 40 × S ÷ (10 × T)).
- Shared room mood = workstation mood + supplemental mood. Keep fractions until display.

Calculate once per room and give every worker the full shared value. [Employees](Employees.md#mood) applies windows and individual modifiers, clamps the target and updates actual mood at weekly close. Refresh the Build preview on edits. Rebuild from the occupied building and installed items on moving or loading without applying an extra weekly step.

**Downsizing example.** One level 3 workstation and one level 2 water cooler give 15 and 10 points. With a bin and a functional room, they give 50 shared mood in a tier 2 office and 100 in tier 1. The same editor can keep their equipment and work alone. See the [room comparison](Changelogs/Skills.md#room-comparison).

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **Equipment and office moves.** Test whether the combined rent savings and mood gains make downsizing too attractive. Compare identical furnishings across an upgrade and a move back down, including a solo editor with high-level equipment.

### Full facility capacity

**Staff needs.** Add up the capacity of service items in functional rooms across the office. Check the kitchen, dining hall and bathroom separately. Count every employee in that office toward all three needs, regardless of traits.

Refresh capacity counts when rooms or staff change. At weekly close, [WeeklyProcessor](Calendar%20and%20Simulation.md#period-processors) calls Offices once per player office to flag each facility where even one place is missing. [Employees](Employees.md#office-needs) applies the penalties to everyone except those protected for that facility. Brings Lunch protects against kitchen shortages, Eats at Desk against dining hall shortages and Iron Bladder against bathroom shortages. A shortage resolved before the weekly check has no effect. Updating the displayed capacity never applies penalties.

**Example.** With 10 employees and 9 kitchen places, kitchen demand is 10. If two employees have Brings Lunch, the other eight receive the kitchen penalties.

## Employee arrivals and departures

Each office day represents one game week. Only employees hired by the player have a physical model. Dismissing an employee removes the model. Rehiring that person restores their appearance. The founder, mangaka, rival staff and hiring pool stay off the office floor.

- During the eight-second morning at normal speed, staff fade in one at a time. Employees with the longest walks start first. They start just outside the front door in tiers 1 and 2 and inside the elevator in tiers 3–5. They follow open aisles and doors to their assigned chairs.
- During work, seated staff type and use the mouse. New hires enter during the day. Employees without an accessible, compatible workstation wait off the main path if space permits. Waiting does not count as working.
- During the eight-second evening, employees stand, retrace their routes and fade out. At 1× the entrance stays empty for 0.75 seconds between the last departure and the first arrival. That interval is split between evening and morning. Speed and pause apply to the entire [office day](Calendar%20and%20Simulation.md). Entering Build temporarily hides the team and restores each chair for editing. Closing Build rechecks the routes and assignments.

## Workstation assignments

A workstation is a desk with its chair and computer. Use the desk’s GUID as the workstation ID. Store the assignment once on the employee. Replacing the computer or chair keeps the same station ID. Removing the desk invalidates the assignment. Use an explicit selection when supplied. Otherwise select a random free, compatible station in the intended room or team area, save the assignment and keep it until it changes or becomes invalid. A station seats one employee. Check eligibility on hire, transfer, reassignment and layout changes.

| Employee | Required workplace | If the station becomes unusable (12A · A) |
| --- | --- | --- |
| Editor | Functional office | Pause production on that editor’s manga. Preserve progress and assignments. |
| Researcher | Functional research room for the assigned team | Pause that researcher’s contribution. Keep earned RP and continue other eligible contributions. |
| Marketer | Functional office with the required phone and fax equivalent at the station | Remove the marketer from their campaigns. [Suspend until reassigned](Marketing.md#campaign-lifecycle), retaining unused advances. |

During a move or remodel, an employee left without a suitable station stays employed, idle and paid. They still count toward facility demand. Show affected staff and allow reassignment. Resume eligible work once the station is restored or replaced and other blockers clear. A missing station alone never triggers replacement hiring. Recheck campaign eligibility separately when assigning a marketer.

## Research rooms

Each functional research room houses one team and can host [annual trend research](Research.md#annual-market-trend-research) once unlocked. Each complete workstation costs $880 ($300 desk, $80 chair and $500 computer) and seats another researcher even after the productivity bonus reaches its cap.

| Furnishing | Bonus to the room’s research points (RP) | Maximum per room |
| --- | --- | ---: |
| Reference bookshelf | +5% each for the first two | +10% |
| Complete workstation beyond the first | +5% when the second station is installed | +5% |

Offices calculates the room multiplier for [Research](Research.md#immediate-completion). Add both bonuses up to **+15% per room**. Count installed stations, even if vacant. Extra shelves and stations are allowed. The whiteboard has no assigned bonus yet.

For example, a room with four complete workstations and three reference bookshelves seats four researchers. If they produce 200 RP in a week before furnishings, the room contributes 230 RP to the [project](Research.md#researchers).

## Marketers in offices

Marketers can share offices with editors. Each needs a phone and the current decade’s fax equivalent at their workstation. An office staffed entirely by marketers displays as a **Marketing office** and gives +5% campaign effect. A copier reduces [campaign costs](Marketing.md#campaigns) in its office by 5%.

## Assets

Use the table below for item footprints, base prices and service capacity. “Serves” counts staff per item. The [research system](Research.md#research-nodes) tracks each category’s unlocked equipment, including decade and building fixtures. Each gated model references a stable research node string ID. Starting equipment needs no node. Start with 1980s equipment. A new decade makes upgrades eligible for research. Validate the model against completed research for the category before placement. New models give slightly better bonuses. Keep the purchased model and price on existing items. Read the model’s era from its research definition without storing a separate decade on the item.

Use distinct placement types for floor tiles, surface attachments, wall mounts and exterior-wall mounts. Windows require an exterior edge. Walls and doors occupy tile edges. Check room compatibility and available space before charging.

### Dining tables and chairs

Choose a dining chair and hover over a 2 × 2 dining table. The preview faces inward on the side nearest the pointer, accounting for the tabletop shape and rotation. A loose chair takes one floor tile. An attached chair reserves the two tiles along its side. Keep both tiles free of obstructions and check for walls between the chair and table. An occupied or blocked side shows a red preview. The other sides and corner tiles remain independent.

Hovering, selecting or moving a table highlights the four table tiles plus two tiles for each attached chair. With one chair the shape is 3 × 2. Opposite chairs give 4 × 2, adjacent chairs give 3 × 3 with the outside corner missing, and all four chairs give 12 tiles in a 4 × 4 cross. The highlight rotates with the table.

Drag a chair to a different side, another dining table or an empty floor tile. Moving or rotating the table carries its chairs and accessories. Reject the entire move if any part is blocked. Deleting a table removes its attached items, and undo restores them. Remove a chair alone to free its side. Meeting tables still include their chairs.

### Surface placement

| Surface | Accessory slots | Other attachments |
| --- | ---: | --- |
| Office or research desk | 1 | Separate computer mount. Only the accessory slot can hold a supplemental desk item. |
| Wall shelf | 2 per shelf | Upper and middle shelves have independent slots. |
| Dining table | 1 | Centered on the tabletop. The DiningTable surface has its own layout, independent of its four chairs. |
| Floor counter or base cabinet | 1 | Includes floor cupboards. Center the item on the worktop. |
| Kitchen island or coffee bar | 2 | One slot per tile across the 2 × 1 top. |
| Coffee table or reading table | 2 | Keep the reading lamps clear. |
| TV stand | 2 | A TV fits between the accessories. |
| Reception desk | 1 | Phone only. |
| Bookshelf | 1 | Compatible small plants only. |
| Sofa or reading chair | 2 or 1 | Cushions only. |

In the placement prototype, the phone and fax compete for the same desk slot. The planned [marketer equipment](#marketers-in-offices) requirement needs a separate solution when staffing is implemented. A writing tool and ink pot use one slot together, as does a speaker pair. Accessories need a compatible surface and move, rotate and sell with it. Move or remove an accessory individually to free just its slot.

Edit **BuildCatalogue → Surface Slots** before starting play. Each array entry adds one target. X and Z offset it from the surface center, Y raises it above the top. Positions turn with the furniture. On shelves, X follows the wall grid and Z projects into the room. Each placed surface stores its own occupants. Leave enough space between positions for the models.

### Kitchen placement

Adjacent floor cabinets, counters and ovens meet side to side at a common worktop height of 0.9 units. Wall cupboards also meet along their sides. Trim the ends against perpendicular walls. Each piece remains independently movable.

Counters, base cabinets, islands and coffee bars sit on the floor and share the Counter surface type. Microwaves, coffee makers and toasters require this surface. Regular small surface items, including food and drink accessories, can also go here.

Wall cupboards and range hoods have no slots. A fixture over either tile blocks the entire worktop. An empty counter can sit under a cupboard. Reject placing or moving a cupboard above a loaded counter and moving a loaded counter under a cupboard. Removing the cupboard frees the worktop if no other fixture covers it.

Full-size fridges and vending machines need clearance from wall cupboards and shelves. Check both placement orders and every occupied tile when moving or rotating them.

A range hood needs an oven on the tile directly below it, on the same side of the wall. Move the hood to another oven or remove it before moving or deleting the oven. The oven may rotate in place.

### Bathroom placement

Place a toilet on a free tile or over any tile in an empty toilet stall. The stall reserves its whole footprint. Its single toilet sits inside, faces the door and follows the stall when moved or rotated. Drag the toilet out to detach it. Deleting a furnished stall removes both pieces. Undo restores the pair. Only the toilet contributes toilet capacity.

A standalone toilet needs one walkable tile directly in front of the bowl. The placement arrow points to that tile. Keep the tile clear of furniture and keep the edge between it and the toilet free of walls. A toilet inside a stall uses the space inside the enclosure. Sinks, urinals and showers require no extra standing tile.

A toilet roll sits at the center of one wall tile. It can hang beside an empty tile. Placing, moving or removing either item leaves the other in place. When a toilet shares the wall’s room-facing tile, the roll must be on its left or right. Check this at the destination when placing or moving either item and when rotating a toilet. A roll cannot share a tile with an empty or occupied stall.

### Door placement

Doors require an interior wall and one walkable tile on each side. Enforce this in either placement order. Reject furniture, connected chairs and lower shelves that would obstruct either tile, including when moved. Rugs and upper shelves leave the tiles walkable. Moving or removing a door releases its old tiles unless another door still needs them.

Show a red outline and tint when a new or moving door snaps to an invalid wall. While dragging, show the original wall with its finishes intact. Cancelling or dropping on an invalid edge restores the original door without a charge or undo entry.

### Footprints and prices

| Room | Asset | Size (tiles) | Serves | Base cost | Notes |
| --- | --- | --- | --- | --- | --- |
| Office | Desk | 1 × 2 | | $300 | Buy the desk empty. Changing the desk’s style or decade preserves any computer already installed. Research governs future computer upgrades. |
| Office | Office chair | 1 × 1 | | $80 | |
| Office | Computer | On a desk | | $500 | Workstation equipment progresses from typewriter to word processor, CRT PC, flat-screen PC and laptop |
| Office | Phone | On a desk | | $100 | Marketers use the era’s phone, from desk phone to smartphone |
| Office | Fax machine | On a desk | | $300 | Marketers use a fax machine or its modern equivalent |
| Office | Copier | 1 × 2 | | $600 | −5% campaign cost in this office. Later versions include the plotter and large-format printer |
| Research room | Desk | 1 × 2 | | $300 | One per researcher |
| Research room | Computer | On a desk | | $500 | One per researcher. By decade |
| Research room | Chair | 1 × 1 | | $80 | One per researcher |
| Research room | Whiteboard | 2 wall tiles or 1 × 2 standing | | $200 | Optional. No RP bonus in this test. |
| Research room | Reference bookshelf | 1 × 2 | | $300 | +5% team RP each, up to two per room |
| Meeting room | Meeting table with six chairs | 3 × 4 | 6 | $600 | One item. The tabletop is 3 tiles long and 2 wide. Three chairs along each long side add two rows to the width. Move, rotate, change and sell the entire set together. |
| Meeting room | Presentation board | 2 wall tiles or 1 × 2 standing | | $300 | Optional. Progresses from blackboard to whiteboard, overhead projector, digital projector and large screen |
| Kitchen | Oven | 1 × 1 | 4 | $800 | |
| Kitchen | Fridge | 1 × 1 | 2 | $400 | Two units tall. Keep the space above it clear. |
| Kitchen | Mini fridge | 1 × 1 | | $200 | Separate compact model. Prototype price. |
| Kitchen | Dishwasher | 1 × 1 | | $300 | Fits alongside counters. Prototype price. |
| Kitchen | Microwave | 1 × 1 | 2 | $300 | Uses one clear counter slot. |
| Kitchen | Counter, base cabinet | 1 × 1 each | | $100 each | One centered slot. Slab variants include the counter base. |
| Kitchen | Kitchen island | 2 × 1 | | $200 | Two slots, one per tile. |
| Kitchen | Sink | 1 × 1 | | $100 | Decorative |
| Kitchen | Wall cupboard | 1 wall tile | | $100 | Blocks the entire worktop below. |
| Kitchen | Range hood | 1 wall tile | | $100 | Only above an oven. |
| Kitchen | Toaster | 1 × 1 | | $100 | Uses one clear counter slot. |
| Dining hall | Dining table | 2 × 2 | 2 | $200 | Buy empty. Up to four attached dining chairs, one per side. Service capacity remains a separate testing value. |
| Dining hall | Dining chair | 1 × 1 loose | | $60 | Buy separately. Attaching reserves both tiles along the chosen side. |
| Bathroom | Shower stall | 1 × 1 | 4 | $800 | One tile for every style. |
| Bathroom | Toilet | 1 × 1 | 2 | $400 | Leave the tile in front clear when freestanding. |
| Bathroom | Sink | 1 × 1 | 1 | $200 | |
| Bathroom | Toilet stall | 2 × 2 | | $200 | Prototype. Holds one separately purchased toilet. |
| Bathroom | Toilet roll | 1 wall tile | | $60 | Prototype. Mount independently on a free wall. Beside a toilet, use the left or right side only. |
| Bathroom | Bench | 2 × 1 | | $100 | Prototype. |
| Bathroom | Locker, cleaning cart | 1 × 1 | | $100 | Prototype price per item. |
| Bathroom | Urinal | 1 wall tile | | $200 | Prototype. |
| Bathroom | Hand dryer | 1 wall tile | | $100 | Prototype. |
| Bathroom | Privacy divider, soap dispenser, paper towels, towel rack | 1 wall tile | | $60 | Prototype price per item. |
| Library | Bookshelf | 1 × 2 | | $200 | Required |
| Library | Reading chair | 1 × 1 | | $80 | Required |
| Library | Reading table | 1 × 2 | | $150 | |
| Library | Reading lamp | 1 × 1 | | $50 | |
| Staff room | Couch (sofa) | 1 × 3 | | $400 | Required |
| Staff room | Coffee table | 1 × 2 | | $100 | |
| Staff room | TV stand | 1 × 2 | | $120 | Two accessories plus a TV |
| Staff room | TV | 1 × 2 or on stand | | $300 | Enrichment. By decade |
| Staff room | Arcade machine | 1 × 1 | | $500 | Enrichment |
| Staff room | Pouf | 1 × 1 | | $60 | |
| Reception | Waiting bench | 1 × 2 | | $120 | |
| Various | Editorial supplies, small desk equipment, remote or cushion | On a compatible surface | | $40 | Unless individually priced above |
| Staff room, kitchen, dining hall | Coffee bar | 2 × 1 | | $200 | Two counter slots. Prototype price. |
| Staff room, kitchen, dining hall | Coffee maker | 1 × 1 | | $200 | Uses one clear counter slot. |
| Staff room, kitchen, dining hall | Coffee supplies | 1 × 1 | | $40 | Small surface item. Prototype price. |
| Staff room, kitchen, dining hall | Vending machine | 1 × 1 | | $500 | Optional. Does not count as Enrichment |
| Reception | Reception desk | 3 × 2 | | $800 | Starts empty. A phone can be placed and removed separately. Computers and chairs cannot attach to this counter. |
| Reception | Waiting chair | 1 × 1 | | $60 | Optional visitor seating |
| Reception | Company logo sign | On a wall | | $300 | Shows your chosen logo |
| Any room | Plant, water cooler | 1 × 1 each | | $40 / $100 | Both give 5 supplemental points per item level. A cooler is required for mood. |
| Any room | Trash can | 1 × 1 | | Existing catalog price | Required for mood. A recycling bin qualifies. Bins give 0 points. |
| Any room | Rug | 2 × 3 standard, 1 × 2, 2 × 2, 3 × 3 or 1 × 9 | | $80 | Rotatable. Furniture can stand on a rug. |
| Any room | Wall art | 1 or 2 adjacent wall tiles | | $60 | Center at window height. |
| Various | Wall clocks, shelves, noticeboards and mirrors | 1 or 2 adjacent wall tiles | | $60 | Prototype price per item. Use the wall art placement rules. |
| Building | Room designation | At least 3 × 3 tiles | | Free | Mark or clear any size of room. No resale or collateral value. |
| Building | Interior wall | One tile edge | | $20 per edge | Pay once for each new edge, even when two rooms share it. Exterior walls come with the building. |
| Building | Door | One tile edge | | $100 | Count every door. No mood bonus. |
| Building | Window | One outer tile edge | | $150 | +2 target mood for each of the first 3 windows, up to +6 per room |
| Building | Stairs | 2 × 4 | | $2,000 | |
| Building | Elevator | 2 × 2 | | $10,000 | |

Treat sizes, service capacities and prices as playtest values.

## Related documents

[Employees](Employees.md), [Finances and Economy](Finances%20and%20Economy.md), [Research](Research.md)

## Office build checklist

**74A · Placement test.** For Mission 6, check separate purchases and attached dining chairs. Verify all four sides on round and rectangular tables. See [footprints and prices](#footprints-and-prices).
