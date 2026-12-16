# Offices

Prestige unlocks five tiers of office buildings in Japan. The player builds rooms and chooses how to use each floor.

## Current design

- Begin in the uncle’s Tier 1 building. Each prestige tier unlocks the matching office tier, up to a Tokyo high-rise at tier 5. Moving is optional.
- Generate listings at game start. Tier 1 has fixed dimensions. Tiers 2–5 vary in size and floor count.
- **Lease and rent.** For testing, calculate the upfront lease fee using the destination office's weekly rent. The starting office and moves to a lower tier have no lease fee. Moving within a tier costs two weeks of rent. Moving up costs four weeks of rent. Weekly rent equals total area times $0.60 per tile before difficulty adjustments. A 64,000-tile building costs $38,400 a week on Normal.
- **Moving items.** When you move to any office, you choose to keep all items (they go to an inventory in the build menu) or sell all items. Selling an item, at any time, returns 60% of its purchase price.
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

### Starting layout

The [tutorial setting](Game%20Modes%20and%20Tutorial.md#tutorial-and-demo) determines the initial furnishings. All starts use the Tier 1 dimensions above.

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

## Building

Each floor has a tile grid. Item dimensions are listed in tiles in the asset table.

- **Walls** sit on the edges between tiles, so they don't use up floor tiles. The building's outer walls come with the office.
- Assign a type to each enclosed room. Only compatible furnishings can go inside it. Doors connect rooms and let staff reach facilities.
- Place windows on outside walls. Each adds 2 mood for workers in the room, up to 10.
- Stairs and later elevators connect floors.

## Rooms

A functional room needs walls, a door, at least 3 × 3 tiles and space for all required items. Use the same checklist for [tutorial objectives](Game%20Modes%20and%20Tutorial.md#room-objectives). Optional items never block completion.

| Room | Minimum furnishings | Optional objectives | Purpose |
| --- | --- | --- | --- |
| Office | 1 desk, 1 chair and 1 computer | Add a second workstation for another employee or a window for mood | Editors and marketers work here. Marketers also need a phone and fax machine at their station. |
| Research room | 1 desk, 1 chair and 1 computer | Add a second complete workstation, reference bookshelves or a whiteboard | Houses one [research team](#research-rooms). |
| Meeting room | 1 meeting table | Add meeting chairs or a presentation board | One per [editing team with a senior editor](Teams.md#meeting-rooms). Manually managed teams without a lead are exempt. |
| Staff room | 1 couch and 1 item tagged Enrichment | Add a coffee machine, a vending machine or another game | Helps staff recover from stress. |
| Kitchen | 1 fridge and 1 microwave | Add an oven for more capacity | Provides food for staff. |
| Dining hall | 1 dining table with chairs included | Add another table with chairs | Provides space for staff to eat. Extra tables increase capacity. |
| Bathroom | 1 toilet, 1 shower and 1 sink | Add another toilet or shower for more capacity | Covers staff bathroom needs. |
| Library | 1 bookshelf and 1 reading chair | Add a reading table or lamp | Improves editor skill XP. |
| Reception | 1 reception desk and 1 desk chair | Add waiting chairs or a company logo sign | Increases the chance of a rare walk-in candidate. |

**Staff capacity.** Each complete workstation in a functional office or research room supports one employee. A workstation needs a desk, chair and computer. [Marketers](#marketers-in-offices) also need a phone and the current decade’s fax equivalent. Room size sets no additional staffing limit.

*Future idea.* Test a [maximum worker count based on room size](Ideas%20for%20Development.md#room-size-and-staffing) alongside workstation capacity.

**Enrichment.** A TV, an arcade machine or any other game tagged Enrichment qualifies. A vending machine never counts. The couch is a separate requirement.

**Meeting rooms.** The [team leadership rules](Teams.md#meeting-rooms) determine room requirements and penalties. The tutorial and demo have no team leads or meeting room requirements.

**Staff needs.** Add up the capacity of service items in functional rooms across the office. Check the kitchen, dining hall and bathroom separately. Exclude employees with Brings Lunch, Eats at Desk and Iron Bladder from the respective demand counts.

If even one place is missing, apply the [unmet need penalty](Employees.md#office-needs) once to everyone in that office, including employees exempt from demand. Remove it when capacity recovers.

## Research rooms

Each functional research room houses one team of researchers. Once unlocked, select [Research Market Trends](Research.md#annual-market-trend-research) in the room to assign its team to the current year’s report. A complete workstation costs $880 at the current item prices ($300 desk, $80 chair and $500 computer). Each station adds one place for a researcher, even after the productivity bonus reaches its cap.

| Furnishing | Bonus to the room’s research points (RP) | Maximum per room |
| --- | --- | ---: |
| Reference bookshelf | +5% each for the first two | +10% |
| Complete workstation beyond the first | +5% when the second station is installed | +5% |

Add both bonuses up to **+15% per room**. Count installed stations, even if vacant. Extra shelves and stations are allowed. The whiteboard has no assigned bonus yet.

For example, a room with four complete workstations and three reference bookshelves seats four researchers. If they produce 200 RP in a week before furnishings, the room contributes 230 RP to the [project](Research.md#researchers).

## Marketers in offices

Marketers can share offices with editors. Each needs a phone and the current decade’s fax equivalent at their workstation. An office staffed entirely by marketers displays as a **Marketing office** and gives +5% campaign effect. A copier reduces [campaign costs](Marketing.md#campaigns) in its office by 5%.

## Assets

Objects the player can place, by room. "Serves" is how many staff the item covers for a need. Items marked "by decade" change model each decade (1980s to 2020s) to match the era. A new decade's items give slightly better bonuses and must be researched one room at a time before you can place them. 1980s items are available from the start (see [Research](Research.md)).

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

Treat sizes, service capacities and prices as playtest values.

## Related documents

[Employees](Employees.md), [Finances and Economy](Finances%20and%20Economy.md), [Research](Research.md)

## Office build checklist

**74A · Parked until placement testing.** Set the dining set footprint before testing Mission 6. Price the whiteboard, reading chair and reception chair. Set the arcade machine’s price and footprint. Keep the [asset table](#assets) as the source for these values. None affects the four-editor publishing test.
