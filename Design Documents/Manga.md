# My Manga Publisher: Manga

Dec 14, 2026 · @Will

Manga are the product that earns money, fans, and prestige. My Manga Publisher is a real-time manga publishing tycoon in Unity, starting in rural Japan in 1980. [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU).

## Current design

- Each manga has a title, one of six genres (each a reader age group), a topic (a second is unlocked by research) and a status: Ongoing, Completed or Canceled.
- A manga is built from arcs. Quality is point-based: the mangaka generates points (the 6 skills, weighted by genre, set points per generation through a curve; 10 generations a week) against a max per chapter, scaled by arc fit and moved by stress, inspiration, motivation, creativity, editor skill and a small random swing. Overall quality is the average of all chapters.
- Each publication cycle (weekly, bi-weekly or monthly, set by contract) earns sales, fans and prestige.
- Popularity never declines with age. It grows while arc quality holds and drops if it falls off. The player can still end a series, but ending mid-arc loses the fans it brought in.
- **World setting:** in Dynamic, every manga is generated; in Real-life based, parody versions of real manga also appear at their historical time.
- **Legends:** at the end of each decade, its 3 highest-selling manga are declared legendary.
- **Legend mangaka's manga** sell 5× baseline copies while chapter quality is 70 or more. A chapter under 70 sells half its normal copies (10,000 becomes 5,000), and the fans those copies would have gained are lost instead, from both the manga and the company.

## Connects to

Mangaka, Editors, Contracts, Fans, Marketing, Research, Awards, Finances.

## Questions to explore

Open questions are listed at the end of the Detailed breakdown tab.


---

# Detailed breakdown

# FEATURE DESIGN DOCUMENT: Manga

**Engine:** Unity (C#) | **Platform:** PC | **Status:** Draft | **Parent:** [My Manga Publishing Company: High-Level Overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU)

## 1. Overview

A manga is a series your company publishes, and the product that earns money, fans and prestige. This doc covers what a manga is, how it runs from pitch to legend, and how it affects the world. The rules for sales, fans and trends are in separate documents.

**Depends on:** Mangaka, Editors, Contracts

**Used by:** Fans, Marketing, Research, Awards, Prestige, Finances

## 2. Design

### 2.1 Properties

| Property | Rule |
| --- | --- |
| Title | Auto-generated from genre and topic, with a randomize button; you can also type your own. Parody manga use slightly altered real titles |
| Genre | One of six reader categories (below); decides which arc types are available |
| Topic | What the story is about (list below). One per manga at game start; research unlocks a second. Topics are fixed when the manga is created and can't be added later |
| Overall quality | The average quality of all its chapters; drives sales (see 2.2) |
| Popularity | 0 to 100; drives how many new fans the manga brings in. Grows while arc quality holds, faster the higher the quality; growth slows sharply above 90. Drops only if quality falls off |
| Fan base | Each manga tracks its own fans and the publisher fans it has generated |
| Publication cycle | Weekly, bi-weekly or monthly, set by contract |
| Staff | One editor per manga; an overloaded editor hurts its work |
| Status | Ongoing, Completed or Canceled |

**Genres.** Genre and topic are the two main tags on a manga. Genres follow the usual manga reader categories.

| Genre | Readers | Examples |
| --- | --- | --- |
| Kodomo | Kids under 8 | Pokemon, Beyblade |
| Shonen | Teen boys, 8 to 18 | Naruto, One Piece, My Hero Academia |
| Shojo | Teen girls, 8 to 18 | Sailor Moon, Fruits Basket, Blue Spring Ride |
| Seinen | Adult men, 18 to 40 | Berserk, Monster, Goodnight Punpun |
| Josei | Adult women, 18 to 40 | Nana, Paradise Kiss |
| Gekiga | Over 40 | Tomorrow Joe, Golgo 13 |

**Topics.** There are 24 at launch:

Detective, Drama, Ecchi / Erotic, Fantasy (includes Isekai), Harem, Historical (includes historical fiction and alternative histories), Horror, Magical / Magical Girl, Martial Arts, Mecha (machines and robots), Monster / Kaiju, Psychological, Romance, Romantic Comedy, School, Science Fiction (includes Cyberpunk), Shōjo-ai / Yuri (girls' love), Shōnen-ai / Yaoi (boys' love), Slice of Life, Sports, Spy, Superhero, Supernatural, Thriller.

Ecchi / Erotic is available only in the adult genres: Seinen, Josei and Gekiga.

### 2.2 Quality

Chapter quality comes from points. The mangaka generates points while a chapter is being made, and the points it ends with, measured against the chapter's max points, give its quality from 0 to 100. A manga works like a project folder: the arcs inside it are the actual projects, and each arc has its own quality, so one series can have strong and weak stretches.

1. **Base points.** Each generation, the mangaka's skills are combined by the genre's weights (table below) into an effective skill from 0 to 100. The points curve then turns effective skill into points per generation, from 0 to 10. Decimals are kept; only the final chapter quality is rounded. Only the mangaka generates points; the editor and the mangaka's state act as modifiers.
2. **Skill points by genre.** Mangaka have 6 skills (Story, Art, Characters, Dialogue, Paneling, Worldbuilding; see Mangaka). Points are generated per skill, and each genre sets which skills a chapter needs and a minimum number of points for each. For example, Seinen leans on Story and Dialogue, while Shonen leans on Story, Worldbuilding and Characters. The points each skill generates also decide that skill's XP (see Mangaka). Weights are in the table below (placeholder). Minimum: both main skills of the genre must be at least 15, and both secondary skills at least 10. Each one that falls short takes 10% off the chapter's points (placeholder).
3. **Generations.** A week holds 10 generations (placeholder). Every generation adds stress to the mangaka; the stress rules belong to Mangaka.
4. **Arc base.** Base points × generations per chapter × arc fit gives the arc's base points. It is locked when the arc starts; growth in the mangaka shows from the next arc.
5. **Chapter points.** Each chapter starts at its arc's base and is moved by the modifiers below. It can reach up to 130% of the arc's base, but never pass the chapter's max points.
6. **Chapter quality** = chapter points ÷ max points × 100, after weighting.

| Genre | Story | Art | Characters | Dialogue | Paneling | Worldbuilding |
| --- | --- | --- | --- | --- | --- | --- |
| Kodomo | 15% | 25% | 25% | 10% | 15% | 10% |
| Shonen | 25% | 15% | 20% | 5% | 15% | 20% |
| Shojo | 20% | 20% | 25% | 20% | 10% | 5% |
| Seinen | 30% | 15% | 15% | 25% | 10% | 5% |
| Josei | 25% | 10% | 20% | 30% | 10% | 5% |
| Gekiga | 30% | 20% | 10% | 20% | 15% | 5% |

**Example:** a Seinen mangaka with Story 80, Art 40, Characters 50, Dialogue 70, Paneling 30 and Worldbuilding 20 makes 2.4 + 0.6 + 0.75 + 1.75 + 0.3 + 0.1 = 5.9, so 6 points per generation. Story earns the most XP that chapter.

**Sample mangaka writing Seinen.** Chapter quality at 80% arc fit, typical / best case. "Seinen-shaped" puts Burning passion on Story and Passion on Dialogue; "Kodomo-shaped" puts them on Art and Characters, with Dialogue as Dislike. Max skills follow the potential caps in Mangaka (100, 90, 80, 80, 70, 60); prestige 3 skills use its example roll.

| Genre | Main (35% each) | Secondary (12.5% each) | Minor (2.5% each) |
| --- | --- | --- | --- |
| Kodomo | Art, Characters | Story, Paneling | Dialogue, Worldbuilding |
| Shonen | Story, Characters | Worldbuilding, Art | Paneling, Dialogue |
| Shojo | Characters, Art | Story, Dialogue | Paneling, Worldbuilding |
| Seinen | Story, Dialogue | Art, Characters | Paneling, Worldbuilding |
| Josei | Dialogue, Story | Characters, Art | Paneling, Worldbuilding |
| Gekiga | Story, Art | Dialogue, Paneling | Characters, Worldbuilding |

**Points curve (placeholder).** Steep in the middle and flat at the top, so a mid-level mangaka in their own genre writes decent chapters, while 90+ quality stays hard. In Unity this is an AnimationCurve; values between points are interpolated.

| Effective skill | 10 | 20 | 25 | 30 | 40 | 45 | 50 | 60 | 70 | 80 | 90 | 100 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Points per generation | 1 | 2.5 | 3.4 | 4.5 | 6.8 | 7.6 | 8.0 | 8.6 | 9.0 | 9.4 | 9.7 | 10 |

**Sample mangaka writing Seinen.** Chapter quality at 80% arc fit, typical / best case. Skills use the example rolls in Mangaka. "Seinen-shaped" has passions on Story and Dialogue; "Kodomo-shaped" has them on Art and Characters. Max skills use the potential caps (100, 90, 80, 80, 70, 60).

| Genre | Main (30% each) | Secondary (15% each) | Minor (5% each) |
| --- | --- | --- | --- |
| Kodomo | Art, Characters | Story, Paneling | Dialogue, Worldbuilding |
| Shonen | Story, Characters | Worldbuilding, Art | Paneling, Dialogue |
| Shojo | Characters, Art | Story, Dialogue | Paneling, Worldbuilding |
| Seinen | Story, Dialogue | Art, Characters | Paneling, Worldbuilding |
| Josei | Dialogue, Story | Characters, Art | Paneling, Worldbuilding |
| Gekiga | Story, Art | Dialogue, Paneling | Characters, Worldbuilding |

**Points curve (placeholder).** Rises steadily through the middle and flattens at the top, so each prestige level is a clear step up while 90+ quality stays hard. In Unity this is an AnimationCurve; values between points are interpolated.

| Effective skill | 10 | 20 | 30 | 40 | 50 | 60 | 70 | 80 | 90 | 100 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Points per generation | 1.2 | 3.0 | 4.1 | 4.95 | 6.2 | 7.7 | 8.5 | 9.0 | 9.6 | 10 |

**Sample mangaka writing Seinen.** Chapter quality at 80% arc fit, typical / best case. Skills use the example rolls in Mangaka. "Seinen-shaped" has passions on Story and Dialogue; "Kodomo-shaped" has them on Art and Characters. Max skills use the potential caps (100, 90, 80, 80, 70, 60).

**Skill weights by genre (placeholder).** Each genre has 2 main skills at 40%, 2 secondary skills at 7.5% and 2 minor skills at 2.5%.

| Genre | Main (40% each) | Secondary (7.5% each) | Minor (2.5% each) |
| --- | --- | --- | --- |
| Kodomo | Art, Characters | Story, Paneling | Dialogue, Worldbuilding |
| Shonen | Story, Characters | Worldbuilding, Art | Paneling, Dialogue |
| Shojo | Characters, Art | Story, Dialogue | Paneling, Worldbuilding |
| Seinen | Story, Dialogue | Art, Characters | Paneling, Worldbuilding |
| Josei | Dialogue, Story | Characters, Art | Paneling, Worldbuilding |
| Gekiga | Story, Art | Dialogue, Paneling | Characters, Worldbuilding |

**Points curve (placeholder).** Rises steadily through the middle and flattens at the top, so each prestige level is a clear step up while 90+ quality stays hard. In Unity this is an AnimationCurve; values between points are interpolated.

| Effective skill | 10 | 20 | 30 | 40 | 50 | 60 | 70 | 80 | 90 | 100 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Points per generation | 1.0 | 2.5 | 3.7 | 4.5 | 5.4 | 6.8 | 7.9 | 8.6 | 9.3 | 10 |

**Current weighted setup (agreed baseline).** This table is the reference for the weights and points curve above. It shows mangaka writing a Seinen manga at 80% arc fit, as typical / best case chapter quality. "Seinen-shaped" mangaka have their passions on Seinen's main skills (Story and Dialogue); "Kodomo-shaped" mangaka have them on Art and Characters, with Dialogue as Dislike, so they are writing outside their strengths. Skills use the example rolls in Mangaka; max skills use the potential caps (100, 90, 80, 80, 70, 60). Weekly gap is how far the mismatched mangaka trails on a typical weekly chapter.

| Mangaka | Effective skill | Points per generation | Weekly | Bi-weekly | Monthly | Weekly gap |
| --- | --- | --- | --- | --- | --- | --- |
| Seinen-shaped, prestige 2 | 27 | 3.4 | 24 / 32 | 26 / 33 | 31 / 40 |  |
| Kodomo-shaped, prestige 2 | 13 | 1.4, two skills under minimum | 8 / 10 | 8 / 11 | 10 / 13 | 16 |
| Seinen-shaped, prestige 3 | 45 | 5.0 | 36 / 47 | 38 / 49 | 45 / 59 |  |
| Kodomo-shaped, prestige 3 | 27 | 3.4, Dialogue under minimum | 22 / 29 | 23 / 30 | 28 / 36 | 14 |
| Seinen-shaped, prestige 4 | 64 | 7.2 | 53 / 68 | 55 / 72 | 66 / 83 |  |
| Kodomo-shaped, prestige 4 | 46 | 5.0 | 37 / 48 | 38 / 50 | 46 / 60 | 16 |
| Seinen-shaped, prestige 5 | 84 | 8.9 | 65 / 82 | 68 / 84 | 81 / 92 |  |
| Kodomo-shaped, prestige 5 | 65 | 7.4 | 54 / 70 | 57 / 74 | 68 / 84 | 11 |
| Seinen-shaped, max skills | 91 | 9.4 | 68 / 84 | 72 / 86 | 83 / 94 |  |
| Kodomo-shaped, max skills | 78 | 8.4 | 61 / 80 | 64 / 82 | 77 / 90 | 7 |
| Perfect (all 100) | 100 | 10 | 73 / 87 | 76 / 90 | 86 / 96 |  |

The gap is about 15 through prestige 4 and narrows near the skill caps, because a maxed mangaka is still decent in their weak skills and the curve flattens at the top. Lowering Dislike and Hate potential caps in Mangaka would widen it there if needed.

**Pacing.** When a mangaka's stress is high, you (or the mangaka) can change their pace. Values are placeholders.

| Pace | Points per generation | Stress |
| --- | --- | --- |
| Normal | Full | Rises with each generation |
| Take it easy | Half | Falls slowly |
| Take a break | None | Falls quickly |

**Max points by cycle (placeholder).** A longer cycle gives the mangaka more generations, but the max grows more slowly than the time, so slower series make better chapters.

**Sample quality by cycle.** Chapter quality with 80% arc fit, shown as typical (no modifiers) / best case (modifiers push it to the 130% cap), after weighting.

| Cycle | Generations per chapter | Max points |
| --- | --- | --- |
| Weekly | 10 | 110 |
| Bi-weekly | 20 | 210 |
| Monthly | 40 | 350 |

**Sample quality by cycle.** Chapter quality with 80% arc fit, shown as typical (no modifiers) / best case (modifiers push it to the 130% cap), after weighting.

| Effective skill | Points per generation | Weekly | Bi-weekly | Monthly |
| --- | --- | --- | --- | --- |
| 30 | 3.7 | 27 / 35 | 28 / 37 | 34 / 44 |
| 50 | 5.4 | 39 / 51 | 41 / 53 | 49 / 64 |
| 75 | 8.25 | 60 / 78 | 63 / 81 | 75 / 89 |
| 90 | 9.3 | 68 / 84 | 71 / 86 | 83 / 94 |
| 100 | 10 | 73 / 87 | 76 / 90 | 86 / 96 |

A top mangaka tops out in the high 80s on a weekly cycle. Bi-weekly is a small step up and monthly a clear one, and only a top mangaka on a monthly cycle gets near 100.

These maxes are a starting base, to be tuned in playtesting.

**Arc fit score (placeholder).** Three ratings count: arc and topic, genre and topic, and genre and arc. Each scores +1 (Good), 0 (neutral) or -1 (Poor), and the total sets arc fit. With two topics, apply the two-topic rule to each of the two topic ratings first. A genre arc takes its topic rating from the genre arc table and always scores +1 for genre and arc.

| Total | Arc fit |
| --- | --- |
| +3 | 100% |
| +2 | 93% |
| +1 | 86% |
| 0 | 80% |
| -1 | 73% |
| -2 | 66% |
| -3 | 60% |

**Two topics (placeholder).** Each topic scores +1 (Good), 0 (neutral) or -1 (Poor), and the two are added. Only +2 counts as Good and only -2 as Poor; everything else is neutral. With one topic, its own rating applies.

**Point modifiers.** These change the points a chapter earns. They add together before being applied.

| Modifier | Effect on points |
| --- | --- |
| Stress | Takes off up to 20% at maximum stress |
| Inspiration | -10% at 0, no change at 50, +10% at 100 |
| Motivation | -10% at 0, no change at 50, +10% at 100 |
| Creativity | -10% at 0, no change at 50, +10% at 100 |
| Editor skill | -15% at 0, no change at 50, +15% at 100 |
| Random swing | Plus or minus 5% by default |

Inspiration, motivation and creativity each move 1% for every 5 points away from 50. Editor skill moves 3% for every 10 points away from 50 (placeholder).

**Example:** a mangaka with effective skill 75 makes 8.25 points a generation, 82.5 in a week. A weekly arc with 80% fit has a base of 66 points. With no stress, all three moods at 75 (+5% each) and an editor at 70 (+6%), a chapter earns 66 × 1.21 = 80 of 110 points, a quality of 73.

**Randomness setting.** The player can change the swing, from 0 (none) up to 10%. The default is 5%, for players who want some variation without too much.

**Weighting.** Points get harder to earn as a chapter nears its max. All modifiers are applied first to give raw points, which are then converted as below. Filling the max takes raw points equal to 130% of it.

| Share of max points | Raw points per 1 point |
| --- | --- |
| Up to 80% | 1 |
| 80% to 90% | 2 |
| 90% to 100% | 3 |

**What the scores mean.** These apply to chapter quality and guide balancing (placeholder labels). Low scores are expected early and do not by themselves count against a brand new publisher; how scores are judged depends on prestige, which is handled outside this document.

| Score | Meaning |
| --- | --- |
| 50 | Average: an okay chapter, nothing special but not bad |
| 60 | Better than average |
| 70 | Good |
| 80 | Very good |
| 90 | Incredible, a really well done chapter |
| 100 | A masterpiece, very rare and very hard to reach |

**Overall quality** is the average quality of all the manga's chapters. It is not set when the manga is created. Every chapter counts equally, so a weak early arc stays in the average for good.

### 2.3 Arcs

**Beginning arc.** Every manga opens with a Beginning arc, which has no special type. Its fit is scored on genre and topic only (the two arc ratings count as 0), and it runs 5 to 10 chapters, following the same length rules as other arcs. Arc types are chosen after it.

**Arc types.** You start the game with six base arcs. Each genre also adds two arcs of its own. You choose a chapter count within the arc's range, and it is locked once chosen. Research, your own experience and the editor's knowledge gradually show which length works best. The best length is the middle of the arc's range, and genre does not change it. The leeway, either way, is 20% of the range's size, rounded to whole chapters, with no penalty inside it. Past that, arc fit drops 1% for every further chapter (placeholder). Example: a Tournament has a best length of 59 and is free from 55 to 63; at 69 it is 6 chapters past that, so arc fit drops 6%.

| Base arc | Chapters (placeholder) | Best length | No penalty |
| --- | --- | --- | --- |
| Confession | 5 to 10 | 8 | 7 to 9 |
| Training | 11 to 21 | 16 | 14 to 18 |
| Rescue | 22 to 32 | 27 | 25 to 29 |
| Mystery / Case | 33 to 47 | 40 | 37 to 43 |
| Tournament | 48 to 69 | 59 | 55 to 63 |
| War | 70 to 100 | 85 | 79 to 91 |

**Arc length by cycle (placeholder).** The chapter ranges above are for weekly manga. Bi-weekly manga use 75% of each range and monthly manga use 50%, rounded, so a long arc doesn't run for most of a decade. Best length and the no-penalty leeway are worked out from the scaled range the same way. Genre arcs and the Beginning arc scale the same. Time shown is the longest version of each arc.

| Arc | Weekly | Bi-weekly (75%) | Monthly (50%) |
| --- | --- | --- | --- |
| Confession | 5 to 10 (up to 2 months) | 4 to 8 (up to 4 months) | 3 to 5 (up to 5 months) |
| Training | 11 to 21 (up to 5 months) | 8 to 16 (up to 7 months) | 6 to 11 (up to 11 months) |
| Rescue | 22 to 32 (up to 7 months) | 17 to 24 (up to 11 months) | 11 to 16 (up to 1.3 years) |
| Mystery / Case | 33 to 47 (up to 11 months) | 25 to 35 (up to 1.3 years) | 17 to 24 (up to 2 years) |
| Tournament | 48 to 69 (up to 1.3 years) | 36 to 52 (up to 2 years) | 24 to 35 (up to 2.9 years) |
| War | 70 to 100 (up to 1.9 years) | 53 to 75 (up to 2.9 years) | 35 to 50 (up to 4.2 years) |

**Genre arcs.** Each genre adds two arcs of its own, usable only in that genre and unlocked by research (placeholder). They follow the same length rules as the base arcs. A genre arc always counts as Good for genre fit, while topic fit still varies. Repeating one costs more than repeating a base arc (see Repeating an arc).

| Genre | Arc | What happens | Chapters | Best | No penalty |
| --- | --- | --- | --- | --- | --- |
| Kodomo | Lesson Story | A small mistake teaches the hero something | 5 to 11 | 8 | 7 to 9 |
| Kodomo | Treasure Hunt | Friends follow clues to a prize | 11 to 21 | 16 | 14 to 18 |
| Shonen | Power Awakening | The hero unlocks a new ability | 5 to 11 | 8 | 7 to 9 |
| Shonen | Rival Showdown | A long rivalry comes to a head | 11 to 21 | 16 | 14 to 18 |
| Shojo | School Festival | An event throws the cast together | 5 to 11 | 8 | 7 to 9 |
| Shojo | Love Triangle | A second suitor forces a choice | 16 to 30 | 23 | 20 to 26 |
| Seinen | Career Climb | The hero fights to rise at work | 20 to 40 | 30 | 26 to 34 |
| Seinen | Conspiracy | A cover-up unravels layer by layer | 30 to 50 | 40 | 36 to 44 |
| Josei | Fresh Start | Life is rebuilt after a breakup or move | 10 to 20 | 15 | 13 to 17 |
| Josei | Work and Family | Duties at home and work collide | 16 to 30 | 23 | 20 to 26 |
| Gekiga | Fall from Grace | A bad choice costs the hero everything | 16 to 30 | 23 | 20 to 26 |
| Gekiga | Revenge | A wrong is repaid at great cost | 30 to 50 | 40 | 36 to 44 |

**Choosing the next arc.** You do not pick freely. When a new arc is needed, the editor brings a list of 3 arcs the mangaka is considering, says how well each might do, and asks which you want. The view comes as a score range based on the editor's scouting skill: a weak editor might say 10 to 80, a very skilled one exactly 60. You make the choice. The scouting rules belong to Editors.

**Repeating an arc.** Running the same arc type again too soon lowers the new arc's quality.

| Different arcs in between | Base arc penalty | Genre arc penalty |
| --- | --- | --- |
| None (back to back) | 30%, compounding with each further repeat | 50%, compounding with each further repeat |
| One | 15% | 25% |
| Two or more | None | None |

**Example:** a tournament arc would score 60. Run straight after another tournament it scores 42, and a third in a row scores about 29. Tournament, War, Tournament costs the second tournament 15%. Tournament, Training, Confession, Tournament costs nothing. A genre arc scoring 60 drops to 30 when repeated back to back, and to 15 the third time.

**To define**

- Idea: let the 15% repeat penalty stack. It stays a flat 15% for now; revisit in playtesting

### 2.4 Fit Tables

**Genre fit by topic.** Ecchi / Erotic is not available in Kodomo, Shonen or Shojo.

| Topic | Kodomo | Shonen | Shojo | Seinen | Josei | Gekiga |
| --- | --- | --- | --- | --- | --- | --- |
| Detective | - | Poor | Poor | Good | - | Good |
| Drama | Poor | Poor | - | - | Good | Good |
| Ecchi / Erotic | N/A | N/A | N/A | Good | - | Poor |
| Fantasy | Good | Good | - | - | Poor | Poor |
| Harem | Poor | Good | Good | - | - | Poor |
| Historical | Poor | Poor | - | Good | - | Good |
| Horror | Poor | - | Poor | Good | - | Good |
| Magical / Magical Girl | Good | - | Good | Poor | - | Poor |
| Martial Arts | - | Good | Poor | - | Poor | Good |
| Mecha | Good | Good | Poor | - | Poor | - |
| Monster / Kaiju | Good | Good | Poor | - | Poor | - |
| Psychological | Poor | Poor | - | Good | Good | - |
| Romance | Poor | Poor | Good | - | Good | - |
| Romantic Comedy | - | - | Good | Poor | Good | Poor |
| School | - | Good | Good | Poor | - | Poor |
| Science Fiction | Good | - | Poor | Good | Poor | - |
| Shōjo-ai / Yuri | - | Poor | Good | - | Good | Poor |
| Shōnen-ai / Yaoi | - | - | Good | Poor | Good | Poor |
| Slice of Life | Good | Poor | - | Poor | Good | - |
| Sports | - | Good | - | Poor | Poor | Good |
| Spy | Poor | - | Poor | Good | - | Good |
| Superhero | Good | Good | Poor | - | Poor | - |
| Supernatural | Good | - | Good | Poor | Poor | - |
| Thriller | Poor | Poor | - | Good | - | Good |

**Genre fit by arc.**

| Arc | Kodomo | Shonen | Shojo | Seinen | Josei | Gekiga |
| --- | --- | --- | --- | --- | --- | --- |
| Tournament | - | Good | Poor | - | Poor | Good |
| Training | Good | Good | - | Poor | - | Poor |
| Rescue | Good | - | Good | - | Poor | Poor |
| Mystery / Case | - | Poor | Poor | Good | Good | - |
| Confession | Poor | - | Good | Poor | Good | - |
| War | Poor | Poor | - | Good | - | Good |

**Arc fit by topic.** Every topic has 2 Good, 2 Poor and 2 neutral arcs, and every arc is Good for 8 topics and Poor for 8. A dash means neutral.

| Topic | Tournament | Training | Rescue | Mystery / Case | Confession | War |
| --- | --- | --- | --- | --- | --- | --- |
| Detective | Poor | - | Good | Good | - | Poor |
| Drama | Poor | Poor | - | - | Good | Good |
| Ecchi / Erotic | Good | Good | - | Poor | - | Poor |
| Fantasy | Good | - | - | Poor | Poor | Good |
| Harem | Poor | Good | - | Poor | Good | - |
| Historical | - | Poor | Poor | Good | - | Good |
| Horror | Poor | Poor | Good | Good | - | - |
| Magical / Magical Girl | Good | - | Good | Poor | Poor | - |
| Martial Arts | Good | Good | Poor | - | Poor | - |
| Mecha | - | Good | Poor | Poor | - | Good |
| Monster / Kaiju | - | Poor | Good | - | Poor | Good |
| Psychological | Poor | Poor | - | Good | Good | - |
| Romance | Poor | - | Good | - | Good | Poor |
| Romantic Comedy | Good | Good | Poor | - | - | Poor |
| School | Good | - | Poor | - | Good | Poor |
| Science Fiction | Poor | - | Poor | Good | - | Good |
| Shōjo-ai / Yuri | - | Good | - | Poor | Good | Poor |
| Shōnen-ai / Yaoi | - | Poor | Good | - | Good | Poor |
| Slice of Life | Poor | Good | Poor | - | Good | - |
| Sports | Good | Good | Poor | Poor | - | - |
| Spy | - | Poor | Good | Good | Poor | - |
| Superhero | - | - | Good | Poor | Poor | Good |
| Supernatural | Good | - | - | Good | Poor | Poor |
| Thriller | - | Poor | - | Good | Poor | Good |

**Genre arc fit by topic.** Every topic is Good for 4 genre arcs and Poor for 4. Ecchi/Erotic only reaches Seinen, Josei and Gekiga, so it gets 2 of each. No topic is Poor for both arcs of the same genre. A dash means neutral.

| Topic | Lesson Story | Treasure Hunt | Power Awakening | Rival Showdown | School Festival | Love Triangle |
| --- | --- | --- | --- | --- | --- | --- |
| Detective | Poor | Good | - | Poor | - | Poor |
| Drama | Good | Poor | Poor | - | Poor | Good |
| Ecchi/Erotic | N/A | N/A | N/A | N/A | N/A | N/A |
| Fantasy | Good | Good | Good | Poor | - | - |
| Harem | Poor | - | - | Poor | Good | Good |
| Historical | Poor | Good | Poor | - | Poor | - |
| Horror | - | Good | - | Poor | Poor | - |
| Magical/Magical Girl | Good | Good | Good | Poor | - | Poor |
| Martial Arts | Poor | - | Good | Good | Poor | - |
| Mecha | Poor | - | Good | Good | - | Poor |
| Monster/Kaiju | Good | Good | Good | Poor | - | Poor |
| Psychological | - | Poor | - | - | - | Poor |
| Romance | - | Poor | Poor | - | Poor | Good |
| Romantic Comedy | Good | Poor | Poor | - | Good | Good |
| School | Good | - | Poor | Good | Good | Good |
| Science Fiction | Poor | Good | Poor | Good | - | Poor |
| Shōjo-ai/Yuri | Good | - | Poor | - | Good | Good |
| Shōnen-ai/Yaoi | - | Poor | - | Poor | Good | Good |
| Slice of Life | Good | Poor | Poor | - | Good | - |
| Sports | - | Poor | - | Good | - | Poor |
| Spy | Poor | - | Poor | Good | Poor | - |
| Superhero | Good | - | Good | Good | - | Poor |
| Supernatural | - | - | Good | Poor | Good | Poor |
| Thriller | Poor | - | Good | - | Poor | - |

| Topic | Career Climb | Conspiracy | Fresh Start | Work and Family | Fall from Grace | Revenge |
| --- | --- | --- | --- | --- | --- | --- |
| Detective | Good | Good | Good | Poor | - | - |
| Drama | Good | - | - | Good | - | Poor |
| Ecchi/Erotic | - | Poor | Good | - | Good | Poor |
| Fantasy | Poor | - | - | Poor | Good | Poor |
| Harem | - | Poor | Good | - | Good | Poor |
| Historical | Good | - | - | Poor | Good | Good |
| Horror | Poor | Good | - | Poor | Good | Good |
| Magical/Magical Girl | - | Poor | - | Good | - | Poor |
| Martial Arts | Good | - | Poor | - | Poor | Good |
| Mecha | - | Poor | Poor | - | Good | Good |
| Monster/Kaiju | Poor | - | Poor | - | - | Good |
| Psychological | Poor | Good | Poor | Good | Good | Good |
| Romance | - | Good | Good | Good | Poor | - |
| Romantic Comedy | - | Poor | - | Good | Poor | - |
| School | - | Poor | Poor | - | Poor | - |
| Science Fiction | Poor | Good | - | - | Good | - |
| Shōjo-ai/Yuri | - | Poor | Good | Poor | Poor | - |
| Shōnen-ai/Yaoi | Poor | Good | - | Good | Poor | - |
| Slice of Life | Good | Poor | Good | - | - | Poor |
| Sports | Good | Poor | Good | Good | - | Poor |
| Spy | Good | Good | Poor | - | - | Good |
| Superhero | Poor | Good | - | Poor | Poor | - |
| Supernatural | Poor | - | Good | Poor | - | Good |
| Thriller | Poor | Good | Poor | - | Good | Good |

### 2.5 Lifecycle

1. **Pitched.** An editor brings it in from a mangaka. The player never searches for manga directly.
2. **Signed.** The contract sets the publication cycle, pay and length.
3. **Publishing.** It runs cycle after cycle, building quality history, popularity and fans.
4. **Ended.** Its status becomes Completed or Canceled, and either one is final.
5. **Legend.** At the end of each decade, its 3 highest-selling manga are declared legendary. Having one of yours named raises your prestige and boosts your fans. Its mangaka becomes a Legend: their manga sell 5× at quality 70 or more, and take a big sales loss below 70 (placeholder; see Mangaka).

**Ending notice.** A series ending is announced 10 chapters ahead (placeholder). A manga is never canceled automatically for low sales; ending it is always the player's call, unless the mangaka chooses to finish.

1. The mangaka may come to you to say the manga will end in 10 chapters.
2. If not, you are prompted as the contract nears its end: renew, or cancel.
3. If you cancel, you tell the mangaka to wrap up, and the manga is marked Canceled.

A manga is marked Completed when it reaches a designated final chapter. The mangaka sets that chapter, announcing it with the 10-chapter notice. If you call the ending, it is Canceled.

**Ending mid-arc.** The publisher loses the publisher fans it gained from that manga. A manga that brought in nearly all your fans takes nearly all of them with it; one that brought in 10 costs you only 10. This applies even with 10 chapters' notice: if the current arc has 30 chapters left, you either run the extra 20 to finish it or end on time and lose the fans.

**Hiatus.** A manga pauses only when an event such as illness or injury causes it, and returns when the mangaka is healthy. The player cannot pause it. Those rules belong to Events.

### 2.6 Publication Cycle

1. **Set quality.** Calculate the chapter from its arc and the mangaka's current state (see 2.2).
2. **Move popularity.** It grows each chapter while arc quality holds, and higher quality earns more popularity per chapter. It drops if quality falls off. Quality holds when a new arc is no more than 5 points below the average of the last 3 arcs (or of as many as exist). Age alone never lowers it.
3. **Pay out.** The manga earns sales, fans and prestige. Income comes only from the newest chapter, so it stops when the series ends; there are no back-catalogue sales.

**Popularity.** Popularity runs from 0 to 100 and decides how many new fans a manga brings in each cycle. Below 90 it grows at its normal rate; above 90 it creeps slowly towards 100, so only a long run of strong chapters gets there. When quality falls off, popularity drops, and the further quality falls the bigger the drop (rates are placeholders).

**Starting popularity.** A new manga starts at 0 unless it has hype. Hype comes mainly from the mangaka's prestige and name recognition, and marketing can add to it. The marketing rules belong to Marketing.

### 2.7 World Setting

The setting chosen at the start of a game decides where manga come from.

- **Dynamic:** every manga is generated fresh, so each playthrough is unique.
- **Real-life based:** about 100 to 200 parody manga appear at their historical time, alongside many manga generated during the game. Starting later means earlier parody manga already exist.

**How a parody manga reaches you.** The quality of its first chapter and the prestige of its mangaka decide whether they approach one of your editors or someone else. A new company is unlikely to draw a top name but may get a smaller one; a large company may get either. If it comes to you, you can publish it.

### 2.8 Effects on the World

| What it produces | Effect on the world |
| --- | --- |
| Sales | Money reaches the company each cycle and shows in the weekly ledger |
| Sales by genre | Feed the market trends (see the Trends doc) |
| Fans | They turn into sales, help win awards, and give your new series in the same genre a small boost |
| Prestige | Raises company level and draws better editor and mangaka candidates |
| Chapters | The mangaka grows with each one, faster under a skilled editor |
| Year's performance | Quality, fans and sales put it up for awards against rival manga; a win boosts sales, prestige and fans |
| Top sales | The decade's 3 best sellers are declared legendary; yours add prestige and fans |
| Ending mid-arc | The publisher loses the fans that manga brought in |

*Diagram: One manga feeds money, readers and reputation into the world (what one manga changes in the world)*

### 2.9 Rival Manga

Manga from rival publishers, and any manga you don't publish yourself, use a simpler version of the same formula, worked out once per arc.

1. **Arc score.** When a rival arc starts, it gets one quality score: the mangaka's points per generation × generations × arc fit, measured against the cycle's max points, plus a random swing of up to ±10%. The swing stands in for moods, editor and stress.
2. **Chapters.** Rivals have no chapter-level quality: every chapter in the arc counts at the arc score, including for prestige (see Publishers). They have no stress, pacing or per-chapter modifiers.
3. **Arc length.** Each rival arc gets a generated chapter count within its range for the cycle, so its length is known when it starts. A skilled editor usually lands it inside the no-penalty range; a weak editor is more likely to land outside it, which lowers arc fit as usual.
4. **Everything else.** Popularity, fans, sales, awards and legends follow the same rules as your manga, so the two can be compared directly.

## 3. UI

- **Inbox:** new manga arrive here as editor pitches.
- **Catalogue:** the panel for the company's manga.
- **Covers:** simple 2D art in a manga ink style.
- **Quality display:** exact scores for now, shown per arc (for example, Tournament arc: 86). Every chapter has its own points and quality score, which drive sales, popularity and prestige, but the player only browses arcs for now. May switch to labels later.

## 4. Technical Design

- Manga titles are data-driven, held in spreadsheets or JSON so they are easy to tune. About 100 to 200 parody manga are authored; all others are generated.
- Manga are part of the save data; saving and loading are supported from day one.

## 5. Open Questions

None at present. The one item to revisit in playtesting is listed under To define in 2.3.
