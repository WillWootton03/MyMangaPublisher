# My Manga Publisher: Mangaka

Dec 14, 2026 · @Will

Mangaka are the talent: who you sign decides how good your catalogue can become. My Manga Publisher is a real-time manga publishing tycoon in Unity, starting in rural Japan in 1980. [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU).

## Stats

All values marked placeholder will be tuned in playtesting.

| Stat | Range | What it does |
| --- | --- | --- |
| 6 skills | 1-100 each | Each skill generates points for the skills a chapter's genre needs (see Manga) |
| Potential cap | Per skill, hidden | Rolled after starting skills, from the starting value up to the tag's max: Burning passion 100, Passion 90, Neutral 80, Dislike 70, Hate 60. The editor's Scouting shows it as a range |
| Inspiration, Motivation, Creativity | 0-100 | Each ±1% chapter quality per 5 points from 50 (see Manga) |
| Stress | 0-100 | Up to −20% chapter quality at 100 (see Manga) |
| Age | 18-35 at generation | Only sets when they retire |

## Skills and passions

| Skill | Covers |
| --- | --- |
| Story | Plot and arcs |
| Art | Drawing quality |
| Characters | Character design and depth |
| Dialogue | Writing and voice |
| Paneling | Layout and flow |
| Worldbuilding | Setting and lore |

Each mangaka tags 4 of the 6 skills: one **Burning passion**, one **Passion**, one **Dislike** and one **Hate**; the other 2 are **Neutral**. Tags change XP gain for that skill: Burning passion +25%, Passion +15%, Dislike −15%, Hate −25% (placeholders).

**Starting skills** depend on company prestige level. Level 1 uses fixed values. From level 2 up, the two passions roll in the current band, neutrals roll one band below (minimum 10), and dislike and hate roll two bands below (5 and 0 when no band is that low). Example rolls:

| Prestige | Band | Burning | Passion | Neutral | Neutral | Dislike | Hate | Avg skill |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | fixed | 20 | 15 | 10 | 10 | 5 | 0 | 10 |
| 2 | 20-40 | 36 | 27 | 14 | 10 | 5 | 0 | 15 |
| 3 | 40-60 | 55 | 46 | 33 | 24 | 14 | 6 | 30 |
| 4 | 60-80 | 74 | 63 | 52 | 45 | 33 | 24 | 49 |
| 5 | 80-100 | 94 | 85 | 71 | 66 | 52 | 43 | 69 |

You can't search for mangaka directly, but you can tell editors to pitch only mangaka above a skill level or with a passion in a chosen skill (see Editors).

## Getting mangaka

- Mangaka reach you only through editors' pitches; higher company prestige brings better candidates.
- **Parody mangaka** appear only in the Real-life based world setting (see Run Goals/Modes); in Dynamic, every mangaka is generated. Each has a debut year, hand-set skills, tags and caps (in a later generation doc), and fixed preferred genres. During that year an editor with a free slot may bring them to you. If you decline, or no editor brings them within the year, they sign with a rival.
- A mangaka works on only one manga at a time.

## Growth

Each skill earns XP from the points it generated for a chapter (genres need different skills, see Manga). That XP is adjusted by the skill's passion tag, the editor's Mentoring (+3% per 10 points above 50), editor relation and the genre rule below. A skill's next point costs that skill × 10 XP.

## Genres

A mangaka has 1 or 2 preferred genres and up to 2 disliked genres. A preferred genre gives +15% potential quality, −15% stress gain and +15% XP; a disliked genre gives the reverse.

## Traits

Each mangaka rolls traits at generation: 1 trait (50%), 2 (35%) or 3 (15%). Traits come in opposite pairs, and a mangaka never has both of a pair. Each mangaka shows a label built from their traits, for example Prodigy + Iron Will = "Tireless Prodigy" (an adjective from one trait plus a noun from another; a single trait shows its own name).

| Trait | Effect | Opposite | Effect |
| --- | --- | --- | --- |
| Prodigy | +25% XP | Slow Learner | −25% XP |
| Iron Will | −25% stress gain | Volatile | +25% stress gain |
| Perfectionist | +10% chapter quality, +25% stress gain | Slapdash | −10% chapter quality, −25% stress gain |
| Trend Chaser | Inspiration rises faster in the trending genre | Contrarian | Inspiration rises slower in the trending genre |
| Loyal | Publisher relation grows faster | Fickle | Publisher relation grows slower |
| Diva | Asks for raises more often, more motivation from pay | Humble | Asks for raises less often, less motivation from pay |
| Crowd Pleaser | New manga start with extra hype | Unknown | New manga start with less hype |
| Versatile | Disliked-genre penalty halved | Picky | Disliked-genre penalty doubled |

## Stress and moods

- **Stress** per week while serialized: weekly +3, bi-weekly +2, monthly +1 (placeholder). It falls by 5 a week between series (placeholder), and pacing lowers it as set in Manga.
- **Burnout** at 100 stress: their manga goes on a forced hiatus until stress is back to 30.
- **Moods** drift slowly back toward 50. Inspiration rises with preferred genres and good-fit arcs and falls with disliked genres. Motivation rises with sales, popularity and pay and falls after a refused raise. Creativity falls when arc types repeat and recovers during breaks.
- **Between series**, a signed mangaka rests until stress is below 20, then their editor brings you a new pitch from them.

## Raises, poaching and retiring

- **Raises:** asked for when any skill crosses a multiple of 10 or one of their manga reaches high popularity. Refusing lowers motivation and publisher relation. Contract terms belong to Contracts.
- **Poaching:** same rule as editors. You can counter only if publisher relation is over 50; otherwise they leave.
- **Leaving and retiring:** they retire between ages 55 and 70, giving the 10-chapter ending notice on their current manga. They may also leave when a contract ends if relation is low.

## Legends

- When a new era begins, legend slots open for the top-selling manga, and their mangaka become Legends.
- You only see Legends from past eras; the current era's Legends are revealed when it ends.
- Legends' new manga start with extra hype, and rivals find them harder to poach.
- Their cost is in Contracts (10×) and their sales and fan rules are in Manga (5× sales at quality 70+, a big loss under 70).

## Appearance

Characters use the low-poly base character (about 480 triangles, randomizable parts).

## Connects to

Editors, Manga, Contracts, Fans, Events, Awards, Rivals, Run Goals/Modes (world setting).
