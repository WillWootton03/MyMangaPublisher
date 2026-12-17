# Awards — System Diagrams

**Source document:** [Awards](../Awards.md)

## What this system does

Every December, all publishers compete for **13 awards**. Finish week 48, close December, then score the year’s eligible releases. Pause for a skippable one-minute ceremony with nominees and a fanfare.

| Award | Prestige | Judged on |
| --- | --- | --- |
| Publisher of the Year | +50 | All the company's chapters |
| Mangaka of the Year | +30 | All the mangaka's chapters |
| Manga of the Year | +30 | All the series' chapters |
| Best New Series | +20 | Series that debuted this year |
| Best in genre (×6) | +10 each | Each genre ranked separately |
| Best Art | +15 | Average Art score |
| Best Characters | +15 | Average Characters score |
| Best Arc | +15 | Best arc finished this year |

**Scoring.**
- **Measures:** most awards weigh **sales, fans gained and average quality**. Publisher, Mangaka and Manga of the Year use 50 / 35 / 15%; Best New Series and the genre awards use 35 / 25 / 40%.
- **Scaling:** each measure is scaled against the best entry.
- **Nominees:** the top five are nominated, and a ±10% random swing picks the winner.
- **Eligibility:** a series needs six chapters this year. A mangaka or publisher needs only one.

**Rewards besides prestige.**
- **Popularity:** ongoing winning series gain popularity at once, +15 for the first win and +7.5 for each extra.
- **Four-week bonus.** Each winning manga gains extra copies sold and new series fans. Its publisher gains extra new publisher fans across all audiences, even if the winning title ends. Sales bonuses apply only to the winning titles. Cap each title and publisher independently at +30%.
- **Mangaka of the Year.** Use the [same publisher](../Awards.md#mangaka-and-publisher-awards) for the 30 prestige points and the base +10 mangaka–publisher relation gain. Compare chapters with the winner that year, then copies sold from that work, then draw once if still tied. The mangaka gains 10 motivation once.
- **Shared wins.** An editor and mangaka who win together gain a base +5 relation for that win.
- **Recruitment.** A winning mangaka or the mangaka of a winning title qualifies for rival bids from January through June.
- **Publisher of the Year:** +5% publisher fans.

---

## Simulation and performance

```mermaid
flowchart TB
  W["Resolve all week 48 releases"] --> A["Close December and retain annual totals"]
  A --> B["Score eligible nominees, including week 48 finishes"]
  B -->|Mangaka of the Year| D["Most chapters with the winner this year"]
  D -->|tie| E["Most copies of that work sold this year"]
  E -->|tie| F["Draw once among remaining leaders"]
  D -->|one leader| G["Save one publisher for prestige and relation"]
  E -->|one leader| G
  F --> G
  B -.-> C["Performance · batch time and counts"]
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** Accumulate at publication. When an arc closes, retain a reference to its history entry in this year’s batch. Evaluate current-year entrants once using preserved totals, including closed titles. Apply saved results once before resetting. Check that a mangaka with 30 chapters at A and 10 at B scores on all 40 chapters. Only A receives the 30 prestige points and the base +10 relation gain. Repeat with equal chapter counts and check that sales of unrelated titles have no effect. For equal copies as well, reload after selection and verify the saved publisher receives both rewards once.

**[Performance check](../Performance.md#failure-rules).** An arc that starts in December and ends in January enters only the new year’s pool. Test a monthly title with at least six chapters in the award year ending an arc in December week 4. Include it in this year’s Best Arc pool exactly once, even if the title closes. Repeat with a one-week delay and verify the arc moves to the next year’s pool. Recheck the six-chapter minimum for that year. Time scoring separately from presentation. Check the 4,752-release workload and skip empty categories without a draw.

## Class diagram

### Annual inputs and ceremony

```mermaid
classDiagram
  direction TB
  class AwardCeremony {
    +int Year
    +List~AwardResult~ Results
    +Run(AwardInputs inputs, Random rng) List~AwardResult~
    +ApplyRewards() void
    +IsSkippable() bool
  }
  class AwardInputs {
    +RecordPublisherGains(Guid publisherId, int actualGains) void
    +Aggregate(List~Manga~ titles) void
    +LeadingPublishers(Guid mangakaId) List~Guid~
    +ArcsFor(Guid mangaId) List~CompletedArc~
  }
  AwardCeremony ..> AwardInputs : reads
  AwardCeremony ..> AwardScorer : scores
  AwardCeremony ..> AwardRewardService : applies results
  AwardInputs ..> YearlyMangaStats : reads
  AwardInputs ..> Mangaka : reads personal gains
  AwardInputs ..> CompletedArc : filters
```

### Award categories

```mermaid
classDiagram
  direction TB
  class AwardDefinition {
    +AwardType Type
    +string DisplayName
    +int PrestigePoints
    +Genre? Genre
    +NomineeType Nominee
    +MeasureWeights Weights
  }
  class AwardType {
    <<enumeration>>
    PublisherOfTheYear
    MangakaOfTheYear
    MangaOfTheYear
    BestNewSeries
    BestKodomo
    BestShonen
    BestShojo
    BestSeinen
    BestJosei
    BestGekiga
    BestArt
    BestCharacters
    BestArc
  }
  class NomineeType {
    <<enumeration>>
    Publisher
    Mangaka
    Manga
    Arc
  }
  class MeasureWeights {
    +float Sales
    +float FansGained
    +float Quality
    +Redistribute(bool salesZero, bool fansZero, bool qualityZero) MeasureWeights
  }
  AwardDefinition --> AwardType
  AwardDefinition --> NomineeType
  AwardDefinition *-- MeasureWeights
```

### Scoring and results

```mermaid
classDiagram
  direction TB
  class AwardScorer {
    +Eligible(AwardDefinition award, AwardInputs inputs) List~Nominee~
    +NormalizeMeasure(List~Nominee~ entries, Measure measure)$ void
    +WeightedScore(Nominee nominee, MeasureWeights weights)$ float
    +TopFive(List~Nominee~ nominees)$ List~Nominee~
    +PickWinner(List~Nominee~ nominees, Random rng) Nominee
  }
  class Nominee {
    +Guid EntityId
    +float Sales
    +float FansGained
    +float Quality
    +float WeightedScore
    +float AdjustedScore
  }
  class AwardResult {
    +AwardType Type
    +int Year
    +List~Nominee~ Nominees
    +Guid? WinnerId
    +Guid? WinnerPublisherId
    +bool Skipped
  }
  class Measure {
    <<enumeration>>
    Sales
    FansGained
    Quality
  }
  AwardScorer ..> Nominee : creates
  AwardScorer ..> Measure
  AwardResult o-- Nominee
  AwardCeremony o-- AwardResult
```

### Rewards and history

```mermaid
classDiagram
  direction TB
  class AwardRewardService {
    +GrantPrestige(AwardResult result) void
    +ApplyPopularity(List~AwardResult~ results) void
    +SeriesBonus(int wins)$ float
    +StartBonusWindow(List~AwardResult~ results, int week) void
    +RewardMangaka(Guid mangakaId, Guid publisherId) void
    +RewardSharedWin(Guid editorId, Guid mangakaId) void
    +RewardPublisherOfYear(Guid publisherId) void
    +MarkRecruitable(Guid mangakaId, int year) void
  }
  class AwardBonusWindow {
    +Guid RecipientId
    +bool IsPublisher
    +int Wins
    +int ExpiresWeek
    +Bonus() float
    +IsActive(int week) bool
  }
  class AwardRecord {
    +AwardType Type
    +int Year
    +Guid WinnerId
  }
  AwardRewardService ..> AwardBonusWindow : creates
  AwardRewardService ..> AwardRecord : creates
  AwardRewardService ..> PopularityCalculator : asks for gain
  AwardRewardService ..> RelationService : triggers gains
```

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `MangaCatalog`, `Manga` | [Manga](Manga.md#catalog-and-chapter-history) | Titles with releases in the award year, including closed titles, and their mangaka and publisher IDs |
| `YearlyMangaStats` | [Manga](Manga.md#annual-totals) | Read each title’s sales, series gains, chapter count and quality, Art and Characters totals through `Manga.YearStats` |
| `PopularityCalculator` | [Manga](Manga.md#release-and-popularity) | Calculate the permanent popularity gain for the number of qualifying wins |
| `RelationService` | [Relationships](Relationships.md#class-diagram) | Apply the two distinct relation triggers with the normal gain modifiers and limits |
| `CompletedArc` | [Manga](Manga.md#arc-history) | Final quality and the closing chapter’s absolute release week |
| `Genre` | Manga | Genre awards |

All IDs are `Guid` (`System.Guid`). `AwardRecord` is defined here and stored on titles, mangaka and publishers.

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `RecordPublisherGains()` | Count actual publisher conversions once, including eligible arc bonuses. Save the award-year total through title closure and reloads. Read personal gains from `Mangaka.PersonalFansGainedThisYear` and series gains from `YearlyMangaStats`. Never add either a second time. |
| `Aggregate()` | After December closes, read `MangaCatalog.WithReleasesThisYear()` once. Group sales, chapter counts and quality sums by mangaka and publisher. Divide each quality sum by the group’s chapter count. Include one-shots and closed titles. Use the nominee’s own fan gains. |
| `LeadingPublishers()` | For the winning mangaka, keep the publishers with the highest total `ChaptersThisYear`. On a tie, keep only those with the most copies from that mangaka’s titles that year. Use the sums of `YearlyMangaStats.CopiesThrough(48, false)` from the same aggregation. |
| `AwardCeremony.Run()` | For Mangaka of the Year, take the sole leading publisher or draw uniformly once among tied leaders. Save `AwardResult.WinnerPublisherId` before applying rewards. Both prestige and relation read this ID, including after reload. |
| `Eligible()` | Manga awards: at least six chapters this year, in the series' own genre. Mangaka and publishers: one chapter is enough, one-shots included. A series can win several awards |
| Fans gained | Prototype: each nominee's own new fans this year (series fans, personal fans or publisher fans). Alternative: total new series fans across their releases |
| `AwardInputs.ArcsFor()` | For Best Arc, use eligible series with six or more chapters this year. Return only arcs with [`CalendarDate.Year(CompletedWeek)`](Calendar%20and%20Simulation.md#calendar-and-release-calculations) equal to the ceremony year. Use the current year’s references grouped by title, including closed titles. |
| `NormalizeMeasure()` | Each entry gets `100 × value ÷ best value`; zero scores zero |
| `Redistribute()` | A measure that is zero for everyone is dropped and its weight shared out in proportion |
| `TopFive()` | Top five by weighted score; fewer if fewer qualify; a sole nominee wins; nobody eligible skips the award with a notice |
| `PickWinner()` | Each nominee's score × a random 0.90–1.10; highest wins |
| Best Art and Best Characters | Divide `ArtScoreTotal` and `CharacterScoreTotal` by the same `ChaptersThisYear` in `YearlyMangaStats`. Keep fractions. Manga resets these values after all year-end readers finish. |
| `GrantPrestige()` | Publisher 50, Mangaka and Manga 30, Best New Series 20, Art / Characters / Arc 15, each genre 10; applied before the annual ranking |
| `ApplyPopularity()` | For each ongoing title, count its series wins plus its current mangaka’s Mangaka of the Year win. Exclude Publisher of the Year. Pass that count to `PopularityCalculator.AwardGain()` and apply the result once with `Manga.ApplyPopularityChange()`. |
| `SeriesBonus()` | Zero wins give 0%. Otherwise use `min(30%, 10% + (wins − 1) × 5%)` separately for each manga and publisher. Five and six wins both give +30%. |
| `AwardBonusWindow` | Four elapsed weeks. Manga: copies and new series fans on each release, lost if the series ends. Publisher: new publisher fans from all its series wins |
| `RewardMangaka()` | For Mangaka of the Year, grant +10 motivation once. Send `MangakaAwardWon` to Relationships for the winner and `WinnerPublisherId` (base +10). |
| `RewardSharedWin()` | Send `AwardWonTogether` once per shared win for the credited editor and mangaka (base +5). Relationships handles Morale and the relation limit. |
| `RewardPublisherOfYear()` | +5% publisher fans |
| `MarkRecruitable()` | A mangaka or their work winning in December becomes a rival target from January to June |

---

## Relation diagram

How Awards connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Awards"]
    direction TB
    MAN["<b>Manga</b><br/>genre, chapters, arcs, quality and specialist totals"]
    SAL["<b>Sales</b><br/>sales this year"]
    FAN["<b>Fans</b><br/>publisher gains this year"]
    MKA["<b>Mangaka</b><br/>personal gains this year"]
    PUB["<b>Publishers</b><br/>every publisher competes"]
    CAL["<b>Calendar</b><br/>after December close"]
  end

  A(["<b>Awards</b>"])

  subgraph OUT["Reads from Awards"]
    direction TB
    PRE["<b>Prestige</b><br/>award points"]
    MANO["<b>Manga</b><br/>popularity gains"]
    SALO["<b>Sales</b><br/>4-week series bonus"]
    FANO["<b>Fans</b><br/>bonus window, Publisher of the Year +5%"]
    MK["<b>Mangaka</b><br/>motivation"]
    REL["<b>Relationships</b><br/>publisher and editor relation gains"]
    CON["<b>Contracts</b><br/>rival recruitment window"]
    GM["<b>Game Modes</b><br/>Award winner achievement"]
  end

  MAN --> A
  SAL --> A
  FAN --> A
  MKA --> A
  PUB --> A
  CAL --> A
  A --> PRE
  A --> MANO
  A --> SALO
  A --> FANO
  A --> MK
  A --> REL
  A --> CON
  A --> GM

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#be123c,stroke:#881337,color:#ffffff
  class CAL,GM setup
  class MK,MKA,REL people
  class MAN,MANO,CON pub
  class SAL,FAN,SALO,FANO aud
  class PUB,PRE comp
  class A core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Manga → Awards | Genre, series fan gains, chapters this year, average quality, finished arcs, archived titles' totals |
| Chapter Quality → Manga → Awards | Manga records the pre-XP Art and Characters scores on release. Awards reads their annual totals. |
| Sales / Fans → Awards | Sales and actual publisher fan gains this year |
| Mangaka → Awards | Annual personal fan gains across all titles and publishers |
| Publishers → Awards | Player and rival titles, mangaka and companies compete under the same rules |
| Calendar → Awards | Run after week 48 and December close, before prestige ranking and annual reset |
| Awards → Prestige | Award points, applied before the annual ranking |
| Awards → Manga | Immediate popularity for ongoing winning series |
| Awards → Sales / Fans | For four weeks, boost copies and new series fans for winning titles and new publisher fans across the publisher’s catalog. Publisher of the Year separately adds 5% publisher fans. |
| Awards → Mangaka / Relationships | Mangaka of the Year grants +10 motivation and base +10 relation with the credited publisher. A shared win grants base +5 editor–mangaka relation. |
| Awards → Contracts | Winning mangaka become rival targets from January to June |
| Awards → Game Modes | Winning any award earns the Award winner achievement |
