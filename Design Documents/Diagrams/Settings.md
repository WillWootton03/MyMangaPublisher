# Settings — System Diagrams

**Source document:** [Settings](../Settings.md)

## What this system does

The [design documents](../Settings.md#how-to-use-these-settings) define the rules and test values. Settings validates choices, saves them and supplies the effective values to each system.

**Two kinds of settings.**
- **Campaign setup** is chosen when the world is created and saved with it. It covers:
  - world roster and economy
  - number of rivals and enabled rival personalities
  - opening pools of 500 mangaka, 200 editors and 50 marketers in the playable prototype
  - opening rival occupancy and optional limits by tier

  Changing these needs a new game.
- **Advanced settings** cover each system's inputs. You can reset one system at a time, save custom presets, and override single values. Changes apply from now on, never to signed terms, earned progress or published results.

**Difficulty presets.** Keep Easy, Normal or Hard as the base. The player sees **Custom** while any difficulty override is active. The three [rival production rates](../Settings.md#rival-production-difficulty) follow the base difficulty or an AI override. Rivals use Normal elsewhere. Difficulty covers the following fields.
- the starting loan, payoff gift and loan slots
- the loan base and interest
- contract costs and rent
- copies sold and new fans
- bailout terms
- research output, work stress and skill XP
- rival difficulty multiplier, points per tick and support skill influence

Custom difficulty multipliers range from ×0.50 to ×2.00 for players and ×0.50 to ×1.25 for rivals. The separate rival output slider is 50–200% and support influence is 0–100%. Normal starts at ×1, 150% and 40%.

**Labels and rules for values.**
- **Labels:** each value is marked active, *proposed* (no approved default), *unset* (no number yet), *alternative* or *deferred*. The last two start off.
- **Calculated previews:** values such as capacity or a monthly payment are worked out from their inputs and never get their own slider.
- **Large tables:** eligible numeric columns and cost groups accept multipliers. Explicit cell edits take precedence.

---

## Simulation and performance

[Calendar and Simulation](../Calendar%20and%20Simulation.md#work-by-system) supplies the current absolute week when settings change. [Settings](../Settings.md#settings-lookup-and-validation) validates the proposed inputs before committing them. Build the caches on creation and load. On edits and resets, refresh only affected entries and dependent previews. Weekly, monthly and annual processing reads the resolved values.

🟡 <span style="color:#FFEB3B;background-color:#161B22"><strong>Light · Performance</strong></span> **Settings access.** [Debug counters and tests](../Performance.md#settings-access) cover reads by scope, misses, validations, keys refreshed, previews, timings and allocations. Check unchanged weeks and a Hard save with a Custom player override. Verify saved rival rates after loading and check that unrelated fields stay at Normal.

## Class diagram

[Campaign](#campaign-configuration) · [Definitions](#setting-definitions) · [Presets](#presets-and-overrides) · [Validation](#validation-and-previews) · [Connections](#relation-diagram)

Each panel shows the relevant members of the same `GameSettings` instance.

### Campaign configuration

```mermaid
classDiagram
  direction TB
  class GameSettings {
    +CampaignSetup Setup
    +Difficulty BasePreset
    +IsCustom() bool
  }
  class CampaignSetup {
    +WorldSetting World
    +EconomySetting Economy
    +int StartYear
    +int EndYear
    +int StartingPublisherFans
    +MarketSize ReaderMarketSize
    +DemographicSplit ReaderSplit
    +int RivalCount
    +List~PublisherStyle~ EnabledRivalStyles
    +int MangakaPool
    +int EditorPool
    +int ResearcherPool
    +int MarketerPool
    +bool RivalMangaCeilingOn
    +bool IsLocked
    +Lock() void
  }
  class SettingTable
  NewGameSetup --> GameSettings : uses
  GameSettings *-- CampaignSetup
  CampaignSetup ..> SettingTable : tier occupancy and ceilings
```

[Game Modes](Game%20Modes%20and%20Tutorial.md#new-game-setup) supplies the tutorial and demo choices. The demo requires Normal, a Dynamic world, five rivals and the tutorial. Keep the roster and economy selections independent in Campaign.

Apply [70/30 staffing](../Settings.md#genre-demographics-and-roster-generation) separately to rival focus, editor specialties and mangaka preferences. The tutorial replaces only rival focus with one rival in each genre except Shonen. Generate editors and marketers at startup in the playable prototype. Protect the three player options from immediate rival hiring. See [staffing cutoffs](../Publishers.md#editor-slot-reservations) and [player specialty rates](../Fans.md#publisher-fans).

[Publishers](../Publishers.md#starting-rival-manga) calculates opening titles after hiring. Read **40%, 50%, 60%, 70%, 80%** for tiers 1–5 from the setup table and round staffed slots × occupancy half up. Apply availability, affordability, capacity and the [optional ceiling](../Settings.md#how-to-limit-rival-manga). Blank uses staffed capacity and zero blocks new titles. Never regenerate a catalog on a tier change.

### Setting definitions

```mermaid
classDiagram
  direction TB
  class SettingsSection {
    +SystemId System
    +string OwningDocument
    +Dictionary~SettingKey, SettingDefinition~ Definitions
    +Dictionary~SettingKey, SettingTable~ Tables
  }
  class SettingKey {
    <<struct>>
    +SystemId System
    +string Name
  }
  class SettingDefinition {
    +string Label
    +SettingType Type
    +ValueUnit Unit
    +SettingStatus Status
    +SettingValue? DefaultValue
    +SettingValue? Min
    +SettingValue? Max
    +bool IsCalculatedPreview
    +bool AffectedByDifficulty
  }
  class SettingTable {
    -SettingValue[,] Defaults
    +Original(int row, int column) SettingValue
    +Effective(int row, int column) SettingValue
  }
  class SettingValue {
    <<struct>>
    +SettingType Type
    -TypedPayload Value
  }
  SettingsSection ..> SettingKey : indexes by
  SettingsSection *-- SettingDefinition
  SettingsSection *-- SettingTable
  SettingDefinition ..> SettingValue
  SettingTable ..> SettingValue
```

`SettingValue` stores one [typed value](../Settings.md#values-and-saved-presets) matching the definition. `TypedPayload` denotes that single value. Use `int` for whole counts, `decimal` for money and exact rates, `float` for ordinary multipliers and weights, `bool` for toggles, enums for fixed choices and text for names. An unset default has no payload. Use value equality for the immutable system and name key.

| Metadata | Supported values |
| --- | --- |
| SystemId | WorldSize, CampaignAndCalendar, TutorialAndGoals, Employees, Editors, Teams, Mangaka, Relationships, Contracts, Manga, StoryArcs, ChapterQuality, Fans, TrendsAndEvents, Sales, Marketing, Research, Offices, Finance, AwardsAndPrestige, Deferred |
| ValueUnit | Count, Multiplier, Percent, PercentagePoints, Probability, Currency, Weeks, Points |
| SettingStatus | Active, Proposed, Unset, Alternative, Deferred |

### Presets and overrides

```mermaid
classDiagram
  direction TB
  class GameSettings {
    +Dictionary~SystemId, SettingsSection~ Sections
    -Dictionary~SettingKey, SettingOverride~ Overrides
    -Dictionary~SettingKey, TableEdits~ Edits
    -Dictionary~SettingKey, SettingValue~ PlayerValues
    -Dictionary~SettingKey, SettingValue~ RivalValues
    +Effective(SettingKey key, Scope scope) SettingValue
    +Override(SettingKey key, SettingValue value, int week) void
    +ClearOverride(SettingKey key) void
    +ApplyPreset(Difficulty preset) void
    +ResetSystem(SystemId system) void
    +ResetAll() void
  }
  class DifficultyPreset {
    +Difficulty Level
    +Dictionary~SettingKey, SettingValue~ Values
    +For(Difficulty level)$ DifficultyPreset
    +MultiplierRange()$ Vector2
  }
  class SettingOverride {
    +SettingValue Value
    +int AppliedWeek
  }
  class TableEdits {
    -Dictionary~CellKey, SettingValue~ Cells
    -Dictionary~int, float~ ColumnMultipliers
    -Dictionary~GroupId, float~ GroupMultipliers
    +SetCell(int row, int column, SettingValue value) void
    +SetColumnMultiplier(int column, float value) void
    +SetGroupMultiplier(GroupId group, float value) void
    +ResetTable() void
  }
  GameSettings ..> DifficultyPreset : resolves
  GameSettings *-- SettingOverride
  GameSettings *-- TableEdits
```

#### Saved presets

```mermaid
classDiagram
  direction TB
  class SavedPreset {
    +Guid Id
    +string Name
    +Difficulty BasePreset
    +CampaignSetup SetupChoices
    +Dictionary~SettingKey, SettingValue~ Overrides
    +Dictionary~SettingKey, TableEdits~ Edits
  }
  class CustomPresetStore {
    -Dictionary~Guid, SavedPreset~ Presets
    +Save(string name, GameSettings settings) SavedPreset
    +Load(Guid presetId) SavedPreset
    +Delete(Guid presetId) void
  }
  CustomPresetStore o-- SavedPreset
  SavedPreset ..> TableEdits : saved copy
```

`Scope` selects Player or Rival. `CellKey` identifies a row and column within its table. `GroupId` identifies an eligible cost group. Keep the original table immutable.

[Reusable presets](../Settings.md#values-and-saved-presets) copy the setup choices, base, explicit values and all table edits, including enabled personalities, cell edits and column or group multipliers. Load into validation first. Preserve the current campaign’s locked choices and apply live edits from its current week. Only a campaign save restores application dates. Rebuild caches on load.

#### Rival production

```mermaid
classDiagram
  direction TB
  class GameSettings {
    +RivalProductionRates RivalProduction
    +SetRivalProduction(RivalProductionRates overrideOrNull) void
  }
  class RivalProductionRates {
    <<struct>>
    +float points
    +int outputPercent
    +int influencePercent
    +double Output «derived»
    +double Influence «derived»
    +For(Difficulty preset)$ RivalProductionRates
    +Validate() void
  }
  GameSettings *-- RivalProductionRates : AI override
  RivalSeriesSimulator ..> GameSettings : weekly close
```

Pass null to clear the override. Resolve the [production rates](../Settings.md#rival-production-difficulty) once at weekly close. [Rival production](Publishers.md#rival-production) multiplies only new points by `Output = points × outputPercent / 100`. Apply `Influence = influencePercent / 100` only to mood and stress penalties. At Normal the defaults give ×1.50 output and 0.40 influence. [Editor targets](../Settings.md#ai-editor-targets) govern the weekly split independently of these sliders. The ±10% arc factor and ±5% final-quality roll occur at arc start and release respectively.

### Validation and previews

```mermaid
classDiagram
  direction TB
  class SettingsValidator {
    +Validate(GameSettings candidate) List~ValidationIssue~
    +ValidateSetup(CampaignSetup setup) List~ValidationIssue~
    -CheckRange(SettingDefinition def, SettingValue value) ValidationIssue?
    -CheckWeights(SettingTable table) ValidationIssue?
  }
  class ValidationIssue {
    +SettingKey Key
    +string Message
    +IssueSeverity Severity
  }
  class IssueSeverity {
    <<enumeration>>
    Warning
    Error
  }
  class PreviewCalculator {
    +Preview(SettingKey key, GameSettings settings) SettingValue
    +DependentsOf(SettingKey key) List~SettingKey~
  }
  SettingsValidator ..> GameSettings : checks candidate
  SettingsValidator ..> ValidationIssue : reports
  ValidationIssue --> IssueSeverity
  PreviewCalculator ..> GameSettings : reads accepted inputs
```

Reject invalid candidates before replacing any live values. Normalize nonzero weight sets. Recalculate the affected read-only previews after acceptance. Never reroll a saved roster or repeat a payment while validating.

### Types owned by other systems

| Type | Owning system | Used for |
| --- | --- | --- |
| `Difficulty`, `WorldSetting`, `EconomySetting` | Game Modes and Tutorial | Preset choice, world and economy setup |
| `PublisherStyle` | [Publishers](Publishers.md#publisher-records) | Personalities available at setup |
| `Vector2` | Unity | Custom ranges for player and rival fields |

Saved presets use GUIDs. Use stable setting keys for configuration values. Each consumer supplies the player or rival scope for difficulty fields. Shared rules use the same input for both.

### Key rules behind the members

| Member | Rule |
| --- | --- |
| `CampaignSetup.Lock()` | Saved when the world is created; changing the roster or history needs a new game |
| `CampaignSetup.EnabledRivalStyles` | [14C · A](../Publishers.md#rival-personality-selection). Validate at least one distinct supported style. Keep a stable ordering. Save the list when the campaign starts. The equal percentages are calculated for display. |
| `CampaignSetup.RivalCount` | 4–10 (demo fixes 5); at least five companies including the player for the five ranking bands |
| Talent pools | 500 mangaka, 200 editors and 50 marketers. Reserve three player choices before rival hires. World preview also includes 50 researchers. |
| `Effective()` | Read the cached value for the requested scope. Player precedence is override, base preset, definition default. Rival production uses the AI override or base preset. Other rival fields use Normal. Apply the result once. |
| `SettingTable.Effective()` | Use an explicit cell edit first. Otherwise apply the eligible column or cost-group multiplier to the original. Display original and effective values together. Use direct edits for probabilities, names and grades. |
| `Override()` | Apply from the current week. Preserve signed terms, earned progress, published results and completed research. Only difficulty overrides change the displayed preset to Custom. |
| `ResetSystem()` | Clear that section’s overrides and table edits. Restore the base preset and shared defaults without changing other sections or locked setup. |
| `DifficultyPreset.For()` | Easy / Normal / Hard: research output ×1.10 / ×1 / ×0.90; work stress ×0.90 / ×1 / ×1.10; skill XP ×1.10 / ×1 / ×0.90; plus the loan, cost, sales, fan and bailout [preset values](../Settings.md#difficulty-presets). Game Modes and Finances read these through GameSettings. Use [rival rates](../Settings.md#rival-production-difficulty) separately at week-end. |
| `MultiplierRange()` | Allow player difficulty ×0.50–2.00 and rival difficulty ×0.50–1.25. Validate rival output and support influence [separately](../Settings.md#rival-production-difficulty). |
| `CampaignSetup` | [Fans](Fans.md#reader-market) reads starting fans (default zero), population mode and demographic split. Save the seeded weights with the game. |
| `SettingTable.Effective()` for Sales and Fans | [Purchase rates](../Settings.md#sales-and-rankings), outside schedule factors, format terms, conversion and [separate loss controls](../Settings.md#sales-and-fan-balancing) apply to future releases only. |
| `SettingStatus` | Alternative and deferred values start off. Unset values have no number until one is chosen |
| `IsCalculatedPreview` | Derived from inputs and shown read-only; never a second slider for the same effect |
| `SettingsValidator.Validate()` | Whole counts for people, slots and titles; minimum ≤ maximum; probabilities 0–100%; costs not negative; weight tables need a nonzero total; warn when starting titles exceed available people |
| `ValueUnit` | Percentage-point adjustments are shown separately from multipliers; precision is kept until the owning system rounds |

---

## Relation diagram

How Settings connects to the other systems. On the left are the systems that send it data or decisions; on the right are the systems that read from it.

```mermaid
flowchart LR
  subgraph IN["Feeds into Settings"]
    direction TB
    GM["<b>Game Modes</b><br/>new-game setup, difficulty choice"]
    CAL["<b>Calendar</b><br/>current week for overrides"]
    DEBUG["<b>Performance</b><br/>debug inspection request"]
  end

  S(["<b>Settings</b>"])

  subgraph OUT["Read their values from Settings"]
    direction TB
    SETUP["<b>Game Modes</b>, <b>Calendar</b><br/>world, campaign, tutorial and goals"]
    PEOPLE["<b>Employees</b>, <b>Editors</b>, <b>Teams</b>,<br/><b>Mangaka</b>, <b>Relationships</b>"]
    PUBG["<b>Contracts</b>, <b>Manga</b>,<br/><b>Story Arcs</b>, <b>Chapter Quality</b>"]
    AUD["<b>Fans</b>, <b>Trends</b>, <b>Sales</b>, <b>Marketing</b>"]
    CO["<b>Offices</b>, <b>Research</b>, <b>Finances</b>"]
    COMP["<b>Publishers</b>, <b>Events</b>,<br/><b>Awards</b>, <b>Prestige</b>"]
  end

  GM --> S
  CAL --> S
  DEBUG -.-> S
  S -.-> METRICS["<b>Performance</b><br/>cache counters and timings"]
  S --> SETUP
  S --> PEOPLE
  S --> PUBG
  S --> AUD
  S --> CO
  S --> COMP

  classDef setup fill:#eef1f5,stroke:#64748b,color:#1f2328
  classDef people fill:#f3eefc,stroke:#7c3aed,color:#1f2328
  classDef pub fill:#e9f1fd,stroke:#2563eb,color:#1f2328
  classDef aud fill:#e8f6ec,stroke:#15803d,color:#1f2328
  classDef co fill:#fdf0e4,stroke:#c2410c,color:#1f2328
  classDef comp fill:#fdebef,stroke:#be123c,color:#1f2328
  classDef core fill:#64748b,stroke:#334155,color:#ffffff
  classDef plain fill:#ffffff,stroke:#9aa0a6,color:#1f2328
  class GM,CAL,SETUP setup
  class PEOPLE people
  class PUBG pub
  class AUD aud
  class CO co
  class COMP comp
  class DEBUG,METRICS plain
  class S core
  style IN fill:#fafaf8,stroke:#d6d6d0
  style OUT fill:#fafaf8,stroke:#d6d6d0
```

| Connection | What passes between them |
| --- | --- |
| Game Modes → Settings | Validate setup and lock world choices at creation. Keep the original difficulty base when applying player overrides. |
| Calendar → Settings | Overrides record the week they start, so earlier results never change |
| Settings ↔ Performance | Debug inspection reads cached values, source and counters. Report validation and refresh costs without running balance calculations again. |
| Settings → every system | Read cached values for the proper scope and resolve table cells through `SettingTable.Effective()`. Shared rules stay independent of difficulty. |
