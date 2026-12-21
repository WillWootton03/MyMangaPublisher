# Fans — System Diagrams

**Source document:** [Fans](../Fans.md)

## What this system does

Fans tracks readers in three separate ways:

- **Series fans:** readers following one title. They are split into eight demographic groups (child, teen, adult or elderly; male or female) and into the title's one or two topics.
- **Personal fans:** a mangaka's own following, which moves with them between publishers.
- **Publisher fans:** your company's followers, counted by group, genre and topic, with a record of which title brought each one in. Rivals have the same.

**How fans grow.**
- **Every release.** Start new titles at zero. [Sales](Sales.md#release-calculation) counts series followers, publisher-only buyers and outside buyers separately. Only the latter two groups can join.
- **Conversion.** Use [2% × chapter quality ÷ 80](../Fans.md#market-saturation) and +15% in magazines. Keep the buyer’s demographic. Apply eligible modifiers, buyer caps and the [Legend exception](../Fans.md#legend-fan-penalty). Never repeat schedule or late adjustments.
- **Other followings.** Apply the personal rate to actual gains. Exclude publisher members from chapter and completed arc publisher conversions.

**How fans are lost.**
- [Tier and prior arc shortfalls](../Fans.md#series-fan-losses) can cost up to 9% and 6% of opening followers. Resolve both independently of gains.
- When a series ends, some of the publisher fans it brought in leave: none if Completed, 30% if Discontinued, 70% if Canceled.
- Each month, publisher fans in [unprotected genre and age groups](../Fans.md#monthly-inactivity) decline by 1%. Protection covers both genders.

The **reader market** holds how many readers of each group exist in each decade and how they split across genres. It is the pool every publisher draws from.

---

## Simulation and performance

```mermaid
flowchart TB
  A["Release or ending"] --> B["Update affected audience groups"]
  D["Month end"] --> E["Check 6 genres × 4 age groups per publisher"]
  E -->|Unprotected| B
  B -.-> C["Performance · batch time and counts"]
```

**[Work selection](../Calendar%20and%20Simulation.md#selecting-work).** Use aggregate demographics and topics. Process affected title and publisher groups only. Update active counts by genre when a title starts or ends. At month end, use those counts and target ages to build the protected pairs. Skip empty groups. Apply losses to the affected counts and their sources together. Retain annual data separately after archival.

**[Monthly fan benchmark](../Performance.md#monthly-fan-decline) · [Failure rules](../Performance.md#failure-rules).** Time coverage separately inside the full loss pass. Verify 8 counters per one-topic title and 16 per two-topic title under Option A. Compare group totals with the reference case. Run one settlement per chapter or one-shot. Check zero initial fans and disjoint buyers. Count a closing chapter once in the arc and apply both conversions. Test a near-full series with crossover gains, a reversed Legend chapter and two Shonen series where only one ends. Run identical fan inputs for the player and a rival. Verify equal results and independent coverage. Record active title counts by topic count, source cells updated and elapsed time. Check each publisher cell against the sum of its active, archived and independent contributions after losses and archiving.

## Class diagram

### Publisher counts and sources

```mermaid
classDiagram
  direction TB
  class PublisherFanBase {
    +Guid PublisherId
    +Genre MainSpecialty
    +Genre SecondarySpecialty
    -int[,,] counts
    +Dictionary~Guid, TitleContribution~ TitleContributions
    +FanContribution ArchivedBalance
    +FanContribution Independent
    +Total() int
    +Query(AudienceFilter filter) int
    +Add(FanKey key, int fans, Guid? sourceTitle) void
    +Remove(FanKey key, int fans, Guid? sourceTitle) void
    +ApplyPercent(float percent) void
    +MonthlyDrift(HashSet~GenreAgeKey~ activeGroups) void
    +SpecialtyBonus(Genre genre)$ float
  }

  class FanContribution {
    -int[,,] counts
    +Total() int
    +Add(FanKey key, int fans) void
    +RemoveProportional(int fans) void
  }

  class TitleContribution {
    -int[,] byGroupAndTopic
    +Total() int
    +Add(DemographicGroup group, int slot, int fans) void
    +RemoveProportional(int fans) void
    +MergeInto(FanContribution target, Manga title) void
  }

  PublisherFanBase *-- FanContribution
  PublisherFanBase *-- TitleContribution
  TitleContribution ..> FanContribution : archives into
  PublisherFanBase ..> FanKey
  PublisherFanBase ..> AudienceFilter
```

### Series and arc counts

```mermaid
classDiagram
  direction TB
  class SeriesFanBase {
    +Guid MangaId
    -int[,] counts
    -int[] sharedByGroup
    +Shared(DemographicGroup group) int
    -int[,] eligibleArcGains
    +int LifetimeGains
    -int[,] arcGainsByGroupAndTopic
    +ArcGains() int
    +ArcBreakdown() TopicSplit
    +Total() int
    +Query(AudienceFilter filter) int
    +AddGains(TopicSplit gains) void
    +RemovePercent(float percent) void
    +ApplyReleaseLoss(float rate) void
    +ResetArcGains() void
  }

  class TopicSplit {
    +GroupGains Primary
    +GroupGains? Secondary
  }

  SeriesFanBase ..> Manga : reads by ID
  SeriesFanBase ..> TopicSplit
  SeriesFanBase ..> AudienceFilter
  TopicSplit --> GroupGains
```

### Audience queries

```mermaid
classDiagram
  direction TB
  class AudienceFilter {
    +List~Gender~ Genders
    +List~AgeGroup~ AgeGroups
    +List~Genre~ Genres
    +List~Topic~ Topics
    +Matches(DemographicGroup group, Genre genre, Topic topic) bool
  }

  class Gender {
    <<enumeration>>
    Male
    Female
  }

  class AgeGroup {
    <<enumeration>>
    Children
    Teens
    Adults
    Elderly
  }

  AudienceFilter ..> Gender
  AudienceFilter ..> AgeGroup
```

### Groups and keys

```mermaid
classDiagram
  direction TB
  class GroupGains {
    -float[] byGroup
    +Get(DemographicGroup group) float
    +Set(DemographicGroup group, float fans) void
    +Total() float
    +Scale(float multiplier) GroupGains
    +RoundPreservingTotal() int[]
  }

  class FanKey {
    +DemographicGroup Group
    +Genre Genre
    +Topic Topic
  }

  class DemographicGroup {
    <<enumeration>>
    MaleChildren
    FemaleChildren
    MaleTeens
    FemaleTeens
    MaleAdults
    FemaleAdults
    MaleElderly
    FemaleElderly
  }

  FanKey --> DemographicGroup
  GroupGains ..> DemographicGroup
```

### Reader market

```mermaid
classDiagram
  direction TB
  class ReaderMarket {
    +int Year
    -int[] population
    -int[,] baselineReaders
    -int[,] currentReaders
    +Population(DemographicGroup group) int
    +Readers(DemographicGroup group, Genre genre) int
    +BaselineReaders(DemographicGroup group, Genre genre) int
    +StoreBaseline(Genre genre, DemographicGroup group, int readers) void
    +StoreCurrent(Genre genre, DemographicGroup group, int readers) void
    +SetDecade(int year, MarketSize size, DemographicSplit split) void
    +GenreAudience(Genre genre, AudienceOption option) GroupGains
  }

  class AudienceOption {
    <<enumeration>>
    TargetGroups
    ProportionalOverlap
    AllGroups
  }

  class MarketSize {
    <<enumeration>>
    Standard
    Historical
  }
  class DemographicSplit {
    <<enumeration>>
    Historical
    Even
    Randomized
  }
  ReaderMarket ..> MarketSize
  ReaderMarket ..> DemographicSplit
  MarketAllocator ..> ReaderMarket : writes reader counts
  ReaderMarket ..> AudienceOption
  ReaderMarket ..> DemographicWeights : reads
```

### Demographic weights

```mermaid
classDiagram
  direction TB
  class DemographicWeights {
    -float[,] weights
    +Weight(DemographicGroup group, Genre genre) float
    +GenreShare(DemographicGroup group, Genre genre) float
    +GenreDistribution(Genre genre) float[]
    +TargetGroups(Genre genre) byte
  }

  MarketAllocator ..> DemographicWeights : reads row
  StartingFanGenerator ..> DemographicWeights : allocates nonzero starts
```

`TargetGroups()` returns one bit per [target demographic](../Fans.md#audience-by-target-group) in the enum order above. Cache the six masks and invalidate them when configuration changes. [Marketing](../Marketing.md#demographic-targeting) reuses them for both sales and new fans. Monthly inactivity uses the separate age-only rule.

### New followers per release

```mermaid
classDiagram
  direction TB
  class FanGainCalculator {
    +BaseNewFans(GroupPurchases buyers, int quality, PublicationFormat format) decimal
    +SeriesLossRate(int tier, int quality, float? priorMean) float
    +ApplyModifiers(GroupGains gains, GainModifiers modifiers) GroupGains
    +LimitToBuyers(GroupGains gains, GroupPurchases[] buyers) GroupGains
    +SplitByTopic(GroupGains gains, Topic primary, Topic? secondary)$ TopicSplit
    +LegendReversalRate(int chapterQuality)$ float
  }

  class GainModifiers {
    +float TrendBonus
    +float[] ReadershipEventByGroup
    +float[] CampaignByGroup
    +float SeriesAwardBonus
    +float SpecialtyBonus
    +float DifficultyMultiplier
  }

  FanGainCalculator ..> GroupPurchases : reads settled sources
  FanGainCalculator ..> GainModifiers : applies
  FanGainCalculator ..> TopicSplit : returns
```

### Conversions and losses

```mermaid
classDiagram
  direction TB
  class PublisherFanConverter {
    +ConvertChapter(TopicSplit eligibleGains, int quality, float publisherBonus) int
    +ConvertArc(SeriesFanBase series, float arcQuality, float publisherBonus) int
    +ConvertToMangaka(GroupGains newFans, float seriesQuality) int
    +ApplyLegendPenalty(title, seriesGain, publisherGain, rate) void
    -Allocate(Guid title, TopicSplit basis, int fans) void
  }

  class ConversionRules {
    <<static>>
    +MangakaShare(float seriesQuality)$ float
    +ChapterConversion(int chapterQuality)$ float
    +ArcCompletionBonus(float arcQuality)$ float
    +EndingLoss(MangaStatus status)$ float
  }

  PublisherFanConverter ..> ConversionRules : uses
  PublisherFanConverter ..> PublisherFanBase : updates
  PublisherFanConverter ..> SeriesFanBase : reads arc gains
```

### Starting fans

```mermaid
classDiagram
  direction TB
  class StartingFanGenerator {
    +Generate(int openingFans, Genre main, Genre alt, Topic[] topics) PublisherFanBase
  }

  StartingFanGenerator ..> PublisherFanBase : creates
```

### Archiving

```mermaid
classDiagram
  direction TB
  class FanArchiver {
    +Archive(SeriesFanBase series, MangaStatus status) int
    +ApplyEventLoss(SeriesFanBase series, float percent) void
  }

  FanArchiver ..> PublisherFanBase : updates
  FanArchiver ..> ConversionRules : uses
```

### Referenced types

| Type | Owning system | Used for |
| --- | --- | --- |
| `Manga`, `PublicationFormat`, `Genre`, `Topic`, `MangaStatus` | [Manga](Manga.md) | Look up genre and locked topics by MangaId. Final status sets the ending loss. |
| `GroupPurchases` | [Sales](Sales.md#sales-history) | Settled buyer counts by source, kept only through conversion |
| `MarketAllocator` | [Trends](Trends.md) | Allocate baseline readers and apply trends once to produce current counts. |
| `GenreAgeKey` | Fans (helper) | A genre and age group pair with an active series |

All IDs are `Guid` (`System.Guid`). The full publisher grid indexes eight demographics, six genres and 24 topics (1,152 combinations). Series and arc breakdowns each use eight demographics and the title’s one or two topics. [Publisher attribution](../Fans.md#tracking-publisher-fans-by-title) uses the same layout for the player and every rival.

- `TitleContributions` maps each active manga ID to a separate `TitleContribution` with 8 × 1 or 8 × 2 counters. Each slot refers to the primary or secondary topic on Manga. Use its genre and topics to update the corresponding publisher cells.
- `FanContribution` holds the publisher-wide independent and archived balances. After the ending loss, `MergeInto()` transfers retained source counts to `ArchivedBalance` without increasing publisher totals. Release the title record.

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `StartingFanGenerator.Generate()` | Player default zero. Skip distribution at zero. For rivals use the [14B tier total](../Publishers.md#starting-rival-fans). Scale the 500 / 250 / 20 / 20 / 20 / 20 weights to that total. In each genre allocate 20% to each starting topic and distribute 40% among the other 21. Apply the demographic column and preserve whole totals. |
| `SpecialtyBonus()` | Player only. Main +15% new fans and ×1.10 sales before the reader cap. Secondary +5% new fans and +5% sales. Keep the main genre XP bonus separate. |
| `MonthlyDrift()` | [8A · B](../Fans.md#monthly-inactivity). For each publisher, including rivals, apply −1% once at month end to each unprotected genre and age group. Active Shonen protects Shonen children and teens of both genders across every topic. |
| `ReaderMarket.SetDecade()` | [Standard or historical population](../Fans.md#reader-market), independent of historical, even or seeded randomized weights. |
| `ReaderMarket.GenreAudience()` | Keep separate genre counts for [whole target groups](../Fans.md#audience-by-target-group). Shonen targets male children and male teens. Proportional overlap and all groups remain alternatives. |
| `Shared()` | Current followers of both, counted under series purchases. Track publisher credit separately by title. |
| `BaseNewFans()` | (Publisher-only + outside buyers) × 2% × quality ÷ 80. Multiply by 1.15 for magazines. |
| `LimitToBuyers()` | Cap by eligible purchases and room per demographic. Retain publisher origin for [conversion](../Fans.md#market-saturation). |
| `SeriesLossRate()` | [Reversed piecewise](../Fans.md#series-fan-losses). Tier floors 10 / 20 / 35 / 50 / 65. Arc starts at 10 below prior mean, skipped without a prior chapter. Both cap at 30 points below. |
| `ApplyReleaseLoss()` | Deduct once from opening series fans, reduce overlap proportionally and preserve publisher membership. Record gains separately. |
| `ApplyModifiers()` | Combine the +10% trend rate with eligible readership effects. Apply campaign targeting, series award and specialty once. Apply fan difficulty before the [audience limit](../Fans.md#market-saturation). Sales already accounted for schedule and delay. |
| `SplitByTopic()` | One topic gets everything; two topics split 70% primary, 30% secondary |
| `LegendReversalRate()` | Below 70 for a Legend, use `min(100%, (70 − quality) × 5%)`. |
| `ApplyLegendPenalty()` | Project both chapter gains without crediting them. [Replace them with losses](../Fans.md#legend-fan-penalty), rounded half up and limited to available series fans and this title’s publisher contributions. Skip personal, lifetime and arc gains for that chapter. A closing arc can still earn its bonus on earlier actual gains. |
| `ArcGains()` | Sum actual gains in the [arc breakdown](../Fans.md#publisher-fan-conversion), including the last chapter. Keep the publisher-eligible subset separately. Reset after the arc bonus. |
| `SeriesAwardBonus`, `publisherBonus` | Read [separate four-week windows](../Fans.md#award-bonuses). Apply the title bonus to new followers and the catalog bonus to publisher conversions. Each starts at +10%, adds 5 points per extra win and caps at +30%. |
| `MangakaShare()` | Series quality <40: 5%, 40s: 10%, 50s: 15%, 60s: 20%, 70s: 25%, 80s: 30%, 90+: 35% of new series fans |
| `ChapterConversion()` | For gains new to the publisher. Chapter quality <40: 1%, 40s: 2%, 50s: 3%, 60s: 5%, 70s: 7.5%, 80s: 10%, 90s: 12.5%, 100: 15% |
| `ArcCompletionBonus()` | Arc quality below 60: 0%, then 5 / 7.5 / 10 / 12.5 / 15%, on gains still eligible after chapter conversions. A one-shot gets no arc bonus |
| `Allocate()` | Use the title ID to find its publisher. Allocate conversions proportionally by group and topic. Update both the publisher total, shared count and source record. |
| `EndingLoss()` | Completed 0%, Discontinued 30%, Canceled 70% of that title's credited publisher fans |
| `FanArchiver.Archive()` | Settle final conversions, apply the ending loss once, merge the title's contributions into the archived balance, keep one lifetime fan count, release all counters |
| `ApplyEventLoss()` | Break −2%, illness −2 / 4 / 8% of the title's fans |

---

## Relation diagram

How Fans connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Fans"]
    direction TB
    MAN["<b>Manga</b><br/>score, prior mean, genre and topics"]
    SOLD["<b>Sales</b><br/>format and buyers by source"]
    TR["<b>Trends</b><br/>audience boosts, +10% new fans"]
    EVT["<b>Events</b><br/>readership events, illness and break losses"]
    MKT["<b>Marketing</b><br/>campaign demographic targeting"]
    AW["<b>Awards</b><br/>4-week bonus, Publisher of the Year +5%"]
    PRE["<b>Prestige</b><br/>promotion and relegation ±2.5%"]
    MK["<b>Mangaka</b><br/>tier, Legend and decade rewards"]
    GM["<b>Game Modes</b><br/>specialty genres, difficulty"]
    RES["<b>Research</b><br/>three starting topics"]
    CAL["<b>Calendar</b><br/>monthly drift, decade population"]
  end

  F(["<b>Fans</b>"])

  subgraph OUT["Reads from Fans"]
    direction TB
    SAL["<b>Sales</b><br/>genre audience, followers and overlap"]
    MKO["<b>Mangaka</b><br/>personal fans"]
    PREO["<b>Prestige</b><br/>net annual fan change"]
    AWO["<b>Awards</b><br/>fans gained this year"]
    MANO["<b>Manga</b><br/>current and lifetime fans"]
    PUB["<b>Publishers</b><br/>rival fan bases, Top 50 lifetime fans"]
    CALO["<b>Calendar</b><br/>reports"]
    TRO["<b>Trends</b><br/>population, baseline and weights"]
  end

  MAN --> F
  SOLD --> F
  TR --> F
  EVT --> F
  MKT --> F
  AW --> F
  PRE --> F
  MK --> F
  GM --> F
  RES --> F
  CAL --> F
  F --> SAL
  F --> MKO
  F --> PREO
  F --> AWO
  F --> MANO
  F --> PUB
  F --> CALO
  F --> TRO

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#15803d,stroke:#14532d,color:#ffffff
  class GM,CAL,CALO setup
  class MK,MKO people
  class MAN,MANO pub
  class TR,TRO,MKT,SAL,SOLD aud
  class RES co
  class EVT,AW,PRE,PREO,AWO,PUB comp
  class F core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Sales → Fans | Format and settled buyers by demographic and source. Skip repeat series buyers. |
| Manga → Fans | Chapter score, prior arc mean for loss, final arc and series quality for conversions, genre, topics and ending status |
| Trends → Fans | [Trends](../Trends.md#starting-market-shares) allocates readers and applies trend adjustments. Fans stores the results. Trending genres also get +10% new fans in every group. |
| Fans → Trends | Population, weights and baseline counts for allocation. Manga supplies [annual series gains](../Trends.md#annual-selection-and-tiebreakers) for ties. |
| Events → Fans | Readership effects change new fans for all groups matching an age, gender or age and gender pair for six months; breaks and illness remove 2–8% of a title's fans |
| Marketing → Fans | Running campaigns give full boosts to target groups and a smaller crossover share to the rest |
| Awards → Fans | For four weeks, cap the series award bonus at +30% separately for each title’s new fans and each publisher’s new fans. Publisher of the Year separately adds 5% publisher fans. |
| Prestige → Fans | Promotion adds 2.5% publisher fans, relegation removes 2.5% |
| Mangaka → Fans | Tier sets the quality floor. A Legend's chapter below 70 reverses part of its fan gains; decade rewards add publisher fans |
| Game Modes / Research → Fans | Default zero. Two specialties and three known topics distribute any nonzero start. |
| Calendar → Fans | Monthly drift; decade population changes the reader market |
| Fans → Sales | Distinct counts by genre and group. Shared followers count once as series buyers. |
| Fans → Mangaka | Personal fans set the starting popularity band and contract fan tier |
| Fans → Prestige / Awards | Net annual fan change becomes prestige points; yearly gains feed award scoring |
| Fans → Publishers | Rivals keep their own fan bases with the same rules; Top 50 shows lifetime fans |
