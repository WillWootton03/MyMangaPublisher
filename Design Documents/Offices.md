# My Manga Publisher: Offices

Dec 14, 2026 · @Will

Offices are the visible sign of growth and the cap on staff: a free-build space you expand through 5 tiers. My Manga Publisher is a real-time manga publishing tycoon in Unity, starting in rural Japan in 1980. [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU).

All sizes, fees and rents in this doc are placeholders until playtesting.

## Current design

- You start in your uncle's small office, where the tutorial happens.
- **5 office tiers**, from the uncle's office up to a Tokyo high-rise. No overseas branch.
- **Tier N unlocks at prestige level N.** You can choose to stay in a smaller, cheaper office.
- **Free-build space:** like Mad Games Tycoon, the player places desks and builds rooms wherever they want.
- **Office sizes are random.** At game start, each tier gets its own list of office buildings with different floor sizes and floor counts (see Office listings).
- **Moving in costs 1 month's rent up front** (4 weeks) as the lease fee. After that, weekly rent is the main cost. Weekly rent is set by the building's total area, not its tier: $0.60 per tile per week (placeholder), so a 64,000-tile tier 5 building costs $38,400 a week. Difficulty settings change rent.
- **Moving down a tier** is allowed and lowers your rent, with no lease fee. When you move to any office, you choose to keep all items (they go to an inventory in the build menu) or sell all items. Selling an item, at any time, returns 60% of its purchase price.
- **Every employee needs a workstation**, so office space caps your staff. Mangaka work from home and need no desk.
- **AI publishers use the same tiers.** After an AI publisher's prestige level changes, it resizes to the matching office tier over a few months. AI publishers don't use the office listings; they just get a set base size for their tier ([Publishers](https://claude.ai/artifact/FzBf2hWPuRPSDxnChAwJB7)).
- **Bankruptcy and bailout:** if the uncle bails you out in Campaign, you keep your current office. Bankruptcy and loan rules live in [Finances](https://claude.ai/artifact/Djidb4KSFD8WUgM8iDVeLR).
- Office art is low-poly 3D, with staff at desks, and the style updates each decade.

## Office listings

At game start, the game generates 3 office buildings per tier. Each building rolls a total floor area, then a floor count, then a floor shape, so the floors always add up to the building's total area. A building has at most 10 floors. Area is counted in grid tiles.

| Tier | Total area (tiles) | Area per floor (tiles) | Example |
| --- | --- | --- | --- |
| 1 (uncle's office) | 600 to 800 | 300 to 400 | 20 x 20, 2 floors = 800 |
| 2 | 1,200 to 1,800 | 400 to 900 | 20 x 40, 2 floors = 1,600 |
| 3 | 2,500 to 4,000 | 600 to 1,600 | 30 x 40, 3 floors = 3,600 |
| 4 | 6,000 to 10,000 | 1,200 to 3,600 | 50 x 60, 3 floors = 9,000 |
| 5 | 25,000 to 64,000 | 2,500 to 10,000 | 80 x 80, 10 floors = 64,000 or 100 x 100, 3 floors = 30,000 |

How one building is rolled:

1. Roll the total area A, a random whole number in the tier's range.
2. Roll the floor count F, a random whole number from A ÷ (max area per floor), rounded up, to the smaller of 10 and A ÷ (min area per floor), rounded down.
3. Floor area = A ÷ F. Roll a shape ratio R between 1.0 and 2.0 (1.0 is square, 2.0 is twice as long as wide).
4. Width W = √(floor area ÷ R), rounded. Depth D = floor area ÷ W, rounded.
5. The building's real total area is W x D x F. Rounding can move it a few tiles off the roll, so this final number is the one the game stores and shows.

All ranges are placeholders until playtesting.

## Building

Every office is built on a tile grid: an 80 x 80 floor is 80 tiles by 80 tiles, and every item's size is given in tiles (see Assets).

- **Walls** sit on the edges between tiles, so they don't use up floor tiles. The building's outer walls come with the office.
- **Rooms** are areas closed off by walls with at least one door. The player sets each room's type (kitchen, library and so on), and that room's items can only go in a room of that type.
- **Doors** connect rooms. Staff walk through doors to reach the kitchen, dining hall and bathroom.
- **Windows** go on outer walls. Each window gives the staff working in that room +2 mood, up to +10 per room (placeholder). Higher mood raises productivity and lowers stress (see [Employees](https://claude.ai/artifact/Rca5qLSty8P7Au24tBzw6E)).
- **Floors** are joined by stairs, and later by an elevator. Each floor has its own grid.
- Every room has a type (see Rooms) and a minimum size. Editors and marketers work in offices; researchers work in research rooms.

## Rooms

Every room has a type and a minimum size of 3 x 3 tiles (placeholder). A work room's staff cap is the number of complete workstations in it.

| Room type | Required items | What it does |
| --- | --- | --- |
| Office | Per editor: desk and computer. Per marketer: desk, computer, phone and fax machine. | Editors and marketers work here, in the same room if you like. An office with only marketers shows as a Marketing office and gives them +5% campaign effect. |
| Research room | Per researcher: computer and chair. Computers sit on tables or desks. | Holds one research team (see Research rooms). No editors or marketers. |
| Meeting room | Meeting table, chairs and a presentation board | Each senior editor's editing team needs its own meeting room. No meeting room, no senior editor. |
| Staff room |  | Staff stress falls faster. |
| Library | Bookshelves | Small bonus to editor skill XP. |
| Reception | Reception desk | Better chance of a rare walk-in candidate. |
| Kitchen |  | Staff need food. How many staff it serves depends on its items. |
| Dining hall |  | Staff eat their lunch break here. How many it serves depends on its tables. |
| Bathroom |  | Staff need a bathroom. How many it serves depends on its items. |

**Staff needs:** the kitchen, dining hall and bathroom are needs. Each item in those rooms serves a set number of staff, and the room serves the total of its items (see Assets). For each need your office doesn't cover for every staff member, every employee gains stress and loses relation with your publisher each week (amounts in Employees). Some staff traits remove one need for that person (Brings Lunch, Eats at Desk, Iron Bladder; see [Employees](https://claude.ai/artifact/Rca5qLSty8P7Au24tBzw6E)). Mangaka work from home and have no office needs.

## Research rooms

Each research room holds one research team, so the number of research rooms sets how many teams you can run. Researcher rules live in [Research](https://claude.ai/artifact/X4xRXDqDgb9y52Ep2LcDtN).

- Research rooms are separate from offices: only researchers work in them.
- Each researcher needs a computer and a chair. The room's cap is its number of computer-and-chair sets.
- Everyone in a team works on the same node and pools their research points. Two teams can work on two different nodes at once.
- Bonus items: each reference bookshelf gives +2% team research points (up to 2 count) and an extra workstation gives +5% (1 counts), so a room tops out at +9%. You can place more, but extras give no bonus (placeholders). There is no whiteboard in research rooms.

## Marketers in offices

There is no separate marketing room. Marketers work in offices, next to editors if you like. Marketer rules live in [Marketing](https://claude.ai/artifact/BretLYe8ujokTCEn1bscS9).

- Each marketer needs a desk, a computer, a phone and a fax machine. The fax machine changes by decade to whatever does its job in that era.
- An office where every worker is a marketer shows as a **Marketing office**: its marketers get +5% campaign effect. It is still the same room type.
- A copier in an office gives its marketers -5% campaign cost.

## Assets

Objects the player can place, by room. "Serves" is how many staff the item covers for a need. Items marked "by decade" change model each decade (1980s to 2020s) to match the era. A new decade's items give slightly better bonuses and must be researched one room and item type at a time before you can place them; 1980s items are available from the start (see [Research](https://claude.ai/artifact/X4xRXDqDgb9y52Ep2LcDtN)).

| Room | Asset | Size (tiles) | Serves | Base cost | Notes |
| --- | --- | --- | --- | --- | --- |
| Office | Desk | 1 x 2 |  | $300 | Part of every editor and marketer workstation |
| Office | Office chair | 1 x 1 |  | $80 |  |
| Office | Computer | On a desk |  | $500 | Every workstation. By decade: typewriter, word processor, CRT PC, flat-screen PC, laptop |
| Office | Phone | On a desk |  | $100 | Marketers. By decade: desk phone to smartphone |
| Office | Fax machine | On a desk |  | $300 | Marketers. By decade: fax machine, then its modern equivalent |
| Office | Copier | 1 x 2 |  | $600 | -5% campaign cost for marketers in that office. By decade: copier, plotter, large-format printer |
| Research room | Computer | On a table or desk |  | $500 | One per researcher. By decade |
| Research room | Chair | 1 x 1 |  | $80 | One per researcher |
| Research room | Research table | 1 x 2 |  | $200 | Holds 2 computers |
| Research room | Reference bookshelf | 1 x 2 |  | $300 | +2% team research points each; only 2 per room count |
| Research room | Extra workstation | 1 x 2 |  | $600 | +5% team research points; only 1 per room counts |
| Meeting room | Meeting table | 2 x 4 |  | $600 | Required |
| Meeting room | Meeting chair | 1 x 1 |  | $50 |  |
| Meeting room | Presentation board | 1 x 2, on a wall |  | $300 | Required. By decade: blackboard, whiteboard, overhead projector, digital projector, large screen |
| Kitchen | Oven | 1 x 1 | 4 | $800 |  |
| Kitchen | Fridge | 1 x 2 | 2 | $400 |  |
| Kitchen | Microwave | 1 x 1 | 2 | $300 |  |
| Kitchen | Counter, sink, cupboard | 1 x 1 each |  | $100 each | Look only |
| Dining hall | Dining table | 1 x 2 | 2 | $200 |  |
| Dining hall | Dining chair | 1 x 1 |  | $50 | Look only |
| Bathroom | Shower stall | 2 x 2 | 4 | $800 |  |
| Bathroom | Toilet | 1 x 1 | 2 | $400 |  |
| Bathroom | Sink | 1 x 1 | 1 | $200 |  |
| Library | Bookshelf | 1 x 2 |  | $200 |  |
| Library | Reading table | 1 x 2 |  | $150 |  |
| Library | Reading lamp | 1 x 1 |  | $50 |  |
| Staff room | Sofa | 1 x 3 |  | $400 |  |
| Staff room | Coffee table | 1 x 2 |  | $100 |  |
| Staff room | TV | 1 x 2 |  | $300 | By decade |
| Staff room | Coffee machine | 1 x 1 |  | $200 |  |
| Staff room | Vending machine | 1 x 1 |  | $500 |  |
| Reception | Reception desk | 2 x 3 |  | $800 | Required |
| Reception | Waiting chair | 1 x 1 |  | $60 |  |
| Reception | Company logo sign | On a wall |  | $300 | Shows your chosen logo |
| Any room | Plant, water cooler | 1 x 1 each |  | $40 / $100 | Look only |
| Any room | Rug | 2 x 3 |  | $80 | Look only |
| Any room | Wall art | On a wall |  | $60 | Look only |
| Building | Wall | One tile edge |  | $20 |  |
| Building | Door | One tile edge |  | $100 |  |
| Building | Window | One outer tile edge |  | $150 | +2 room mood, up to +10 per room |
| Building | Stairs | 2 x 4 |  | $2,000 |  |
| Building | Elevator | 2 x 2 |  | $10,000 |  |

All sizes, "Serves" values and costs are placeholders until playtesting. Items that serve more staff cost more.

## Connects to

Employees (desks, needs, mood), Editors and Marketing (staff space), Research, Publishers (AI office tiers), Prestige, Finances (lease, rent, bailout), Run goals and modes (tutorial in the uncle's office).

## Questions to explore

1. None open right now.
