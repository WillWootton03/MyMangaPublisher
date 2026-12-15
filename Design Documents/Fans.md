# My Manga Publisher: Fans

Dec 14, 2026 · @Will

Fans are the audience: they turn into sales and help win awards. My Manga Publisher is a real-time manga publishing tycoon in Unity, starting in rural Japan in 1980. [Full overview](https://claude.ai/artifact/HP7X9EZHkQpJcvQNCTuEmU).

## Fans per genre

Publisher fans are counted per genre and age group instead of as one number, for example 4,000 Romance teen girls and 1,500 Sports teen boys. Being strong in a genre helps your next series in it far more than one in a genre you haven't built up.

- **Where genre fans come from.** When a series ends, the share that converts (by quality, see the table below) becomes publisher fans of its genres and age group. A manga with two genres splits its fans 70% to the main genre and 30% to the second (placeholder). Starting fans come from your past mangaka work: at company creation you set a main and a secondary genre (see Run Goals and Game Modes). Main genre gets 500, secondary 250, and each other genre 20 (table below). The main genre also gives +15% sales and fans gained, the secondary +5% (placeholders).
- **New series.** 10% of your publisher fans in the new series' genre and age group read chapter 1, and 2% of your fans in other genres do (placeholders).
- **Drift.** The 1% monthly drift is per genre and age group: it only hits ones where you have no series running.
- **Trends.** Each genre's fans grow within that genre's audience, which trends set (see [Trends](https://claude.ai/artifact/H46Uea9is9VQrXXQ6Cuyg9)). The trend marker's fans by genre view shows these numbers.
- **Rivals** track fans per genre by the same rules, so a rival can own a genre.

**Starting fan split** (base values, placeholder):

| Genre | Fans |
| --- | --- |
| Main genre | 500 |
| Secondary genre | 250 |
| Each of the 22 other genres | 20 (440 in all) |
| Total | 1,190 |

Each genre's starting fans are split by the 1980 reader market age split: kids 20%, teen boys 29%, teen girls 17%, adults 34% (placeholder).

## Current design

All numbers in this doc are placeholders until playtesting.

- **Two kinds of fans.** Each manga tracks its own fans, and the publisher fans it has brought to your company.
- **Who they are.** Fans are split by age group (kids, teen boys, teen girls, adults) and by genre taste.
- **Fans to sales.** Each chapter sells its manga fans × a buy rate (placeholder 70%), plus casual buyers that scale with popularity.
- **Gaining fans.** A manga's popularity (0 to 100, see Manga) decides how many new fans it brings in each cycle, up to 130% of its genre's audience in its age group (placeholder; the extra 30% is readers who cross over for a hit, see Reader market below). Readers are not used up: one reader can follow many manga, so your series and rival series in the same genre each draw on the same audience.
- **Publisher fans try new series.** Publisher fans in the new series' genre and age group (10%) and in other genres (2%) read chapter 1, giving it a starting fan base (see Fans per genre). Publisher fans also count toward awards and prestige.
- **Series ends normally.** A share of its fans become publisher fans, set by the series' overall quality (table below). The rest go back to being general readers that any manga can win.
- **Publisher fans drift.** In each genre and age group where you have no series running, 1% of those fans leave each month (placeholder).
- **Losing fans.** Fans leave when quality falls, since popularity drops. Ending a manga mid-arc loses all the publisher fans it brought in (see Manga).
- **Marketing.** A campaign targets one genre: that genre's fans get the full boost to new fans and sales, other fans a share (see Marketing).
- **Awards and Legends.** An award win or a Legend title boosts fans. A Legend mangaka's chapter under quality 70 loses the fans its copies would have gained, from both the manga and the company.
- **Events.** Events can add or remove fans (see Events).
- **Rivals.** Rival manga gain and lose fans by the same rules as yours.
- **Starting fans.** You start with 1,190 publisher fans in both modes, from your own past work as a mangaka, split by the main and secondary genre you set at company creation (placeholder; see Fans per genre).
- **Difficulty** changes how fast new fans are gained.

## Series end: fans who become publisher fans

| Series quality | Share of manga fans who become publisher fans |
| --- | --- |
| Under 60 | 0% |
| 60 | 10% |
| 70 | 15% |
| 80 | 20% |
| 90 | 25% |
| 100 | 30% |

## Reader market

Each age group has a number of potential manga readers. Each genre's share of them (set by trends, which have their own doc) is that genre's audience, and every manga in the genre draws fans from it without using it up. The age split for each decade comes from the estimate below: 1980 kids 20%, teen boys 29%, teen girls 17%, adults 34%; 1990 15/21/12/52; 2000 11/16/9/64; 2010 10/15/8/67; 2020 7/10/5/78 (placeholder). The 1980 numbers are the baseline, and each later decade grows or shrinks by the change in the table.

- **Real-life world:** reader numbers follow the real-life estimates below each decade.
- **Dynamic world:** each decade rolls a random change around the real-life one, roughly 20 to 30 points either side. Example: if real life grew 150%, the game rolls between 120% and 170%.

| Year | Youth readers (age 6-18) | Adult readers | Total | Change from last decade |
| --- | --- | --- | --- | --- |
| 1980 | \~19.5M | \~10M | \~30M | Start |
| 1990 | \~18M | \~20M | \~38M | about +27% |
| 2000 | \~13M | \~22M | \~35M | about −8% |
| 2010 | \~10M | \~20M | \~30M | about −14% |
| 2020 | \~8.5M | \~30M | \~38M | about +27% |

Youth readers = Japan's population aged 6-18 ([population ages 0-14](https://www.indexmundi.com/facts/japan/indicator/SP.POP.0014.TO): 27.5M in 1980, 15.7M in 2020) × the share who read manga (88% of elementary pupils in 1985, 68% in 2023; high schoolers 77% to 49%, [school library surveys](https://www.docswell.com/s/ichiiida/5MX7XN-2024-09-29-113849)). Adult readers are a rough estimate from the market's size: the market peaked in the mid-1990s, fell through the 2000s and hit a record ¥704.3 billion in 2024 ([nippon.com](https://www.nippon.com/ja/japan-data/h02328/)) while youth readers kept shrinking, so the growth came from adults and digital. No survey of adult manga readers by decade was found.

## Connects to

Manga, Marketing, Awards, Rivals, Events, Prestige, Finances, Trends.

## Questions to explore

None open. All numbers get tuned in playtesting.
