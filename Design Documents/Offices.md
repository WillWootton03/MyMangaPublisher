# Offices

Prestige unlocks five tiers of office buildings in Japan. The player builds rooms and chooses how to use each floor.

## Current design

- Start in the uncle’s office. Japan has five tiers, up to a Tokyo high-rise. Prestige N unlocks tier N. Players can stay in a smaller office.
- Generate listings with different floor sizes and floor counts at game start. Players design their own layout.
- **Lease and rent.** For testing, calculate the upfront lease fee using the destination office's weekly rent. The starting office and moves to a lower tier have no lease fee. Moving within a tier costs two weeks of rent. Moving up costs four weeks of rent. Weekly rent equals total area times $0.60 per tile before difficulty adjustments. A 64,000-tile building costs $38,400 a week on Normal.
- **Moving items.** When you move to any office, you choose to keep all items (they go to an inventory in the build menu) or sell all items. Selling an item, at any time, returns 60% of its purchase price.
- **Every employee needs a workstation**, so office space caps your staff. The founder works off-map in the prototype and needs no workstation. Mangaka work from home and need no desk.
- [Rivals](Publishers.md#ai-publishers) use a fixed base size for their tier and skip listings.
- A [family bailout](Finances%20and%20Economy.md#family-bailout) lets the player keep the current office.

## Office listings

At game start, the game generates 3 office buildings per tier. Each building rolls a total floor area, then a floor count, then a floor shape, so the floors always add up to the building's total area. A building has at most 10 floors. Area is counted in grid tiles.

| Tier | Total area (tiles) | Area per floor (tiles) | Example |
| --- | --- | --- | --- |
| 1 (uncle's office) | 600 to 800 | 300 to 400 | 20 × 20, 2 floors = 800 |
| 2 | 1,200 to 1,800 | 400 to 900 | 20 × 40, 2 floors = 1,600 |
| 3 | 2,500 to 4,000 | 600 to 1,600 | 30 × 40, 3 floors = 3,600 |
| 4 | 6,000 to 10,000 | 1,200 to 3,600 | 50 × 60, 3 floors = 9,000 |
| 5 | 25,000 to 64,000 | 2,500 to 10,000 | 80 × 80, 10 floors = 64,000 or 100 × 100, 3 floors = 30,000 |

### Generating a building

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

Each room needs walls, a door and at least 3 × 3 tiles. Allow enough space to fit its required items. A room becomes usable when it meets the minimum furnishing requirements below. The [tutorial](Game%20Modes%20and%20Tutorial.md#room-objectives) uses the same checklist. Optional items never block room completion.

| Room | Minimum furnishings | Optional objectives | Purpose |
| --- | --- | --- | --- |
| Office | 1 desk, 1 chair and 1 computer | Add a second workstation for another employee or a window for mood | Editors and marketers work here. Marketers also need a phone and fax machine at their station. |
| Research room | 1 desk, 1 chair and 1 computer | Add an extra workstation, a whiteboard or reference bookshelves to improve productivity | Houses one research team. |
| Meeting room | 1 meeting table | Add meeting chairs or a presentation board | The founder's team needs one room from the first regular editor hire. Each hired senior editor needs a separate room for their team. |
| Staff room | 1 couch and 1 item tagged Enrichment | Add a coffee machine, a vending machine or another game | Helps staff recover from stress. |
| Kitchen | 1 fridge and 1 microwave | Add an oven for more capacity | Provides food for staff. |
| Dining hall | 1 dining table with chairs included | Add another table with chairs | Provides space for staff to eat. Extra tables increase capacity. |
| Bathroom | 1 toilet, 1 shower and 1 sink | Add another toilet or shower for more capacity | Covers staff bathroom needs. |
| Library | 1 bookshelf and 1 reading chair | Add a reading table or lamp | Improves editor skill XP. |
| Reception | 1 reception desk and 1 desk chair | Add waiting chairs or a company logo sign | Increases the chance of a rare walk-in candidate. |

A complete workstation has a desk, chair and computer. Each employee needs their own station. The minimum equips the room for its first worker. A marketer's phone and fax are role requirements, so an editor can use the office without them.

**Enrichment.** A TV, an arcade machine or any other game tagged Enrichment qualifies. A vending machine never counts. The couch is a separate requirement.

**Staff needs.** Add up the capacity of service items in functional rooms across the office. Check the kitchen, dining hall and bathroom separately. Exclude employees with Brings Lunch, Eats at Desk and Iron Bladder from the respective demand counts. Mangaka work from home.

If even one place is missing, apply the [unmet need penalty](Employees.md#office-needs) once to everyone in that office, including employees exempt from demand. Remove it when capacity recovers.

## Research rooms

Each functional research room houses one team. Only researchers use it. Count complete workstations for staffing capacity, even in the uncle’s office. [Research](Research.md#researchers) covers project assignment and pooling across rooms.

The first two reference bookshelves each give +2% team RP. One extra workstation gives +5%. The whiteboard’s productivity bonus is pending.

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
| Research room | Research table | 1 × 2 | | $200 | Holds 2 computers |
| Research room | Whiteboard | Wall | | TBD | Optional productivity bonus |
| Research room | Reference bookshelf | 1 × 2 | | $300 | +2% team research points each. Only 2 per room count |
| Research room | Extra workstation | 1 × 2 | | $600 | +5% team research points. Only 1 per room counts |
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

All sizes, "Serves" values and costs are placeholders until playtesting. Items that serve more staff cost more.

## Related documents

[Employees](Employees.md), [Finances and Economy](Finances%20and%20Economy.md), [Research](Research.md)

## Open questions

**57A.** Mission 3 establishes a meeting room requirement without a building mission. What happens until the player supplies a meeting table in a functional room?

**57B.** Does the $600 extra research workstation seat a researcher, or is it a bonus item? Can a research table replace the desk in a staffed workstation?
