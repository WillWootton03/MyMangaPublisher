# My Manga Publisher

Open this folder in Unity 6000.5.6f1. The name generator and weekly contract budget can be tested independently in the Editor.

## Try the weekly contract budget

Open **Tools → My Manga Publisher → Weekly Contract Budget**. Pay four weeks to see the one-shot drop off the payroll. Add, delay or end an agreement to update the budget and bailout preview. **Reset sample** restores the starting data. Changes last only for the current session.

See the [weekly payment experiment](Benchmarks/WeeklyContracts.md) for the rules, performance results and cash flow comparison.

## Try the name generator

1. Open **Tools → My Manga Publisher → Name Generator**. No scene or Play mode is required.
2. Choose Male or Female. Click **Generate name** to draw another pair.
3. Toggle **Family name first** to switch the display order. **Copy** puts the displayed name on the clipboard.

## Call it from C#

```csharp
using MyMangaPublisher.Names;

// Keep a generator between calls. Omit the seed for a fresh sequence.
var names = new NameGenerator(1980);
PersonName person = names.Generate(Gender.Female);
string given = person.FirstName;
string family = person.LastName;
string japaneseOrder = person.FamilyNameFirst;
string givenFirst = person.ToString();
```

The runtime assembly has no Unity engine dependency. Reference **MyMangaPublisher.Names** from other assembly definitions. A seed repeats the same sequence for the same call order, data and runtime. Store the two fields with each character. Use a separate ID because two people can share a name.

[NamePools.cs](Assets/Names/Runtime/NamePools.cs) is the editable source. It contains three hand-curated pools of 300 romanized names each. The two given-name lists are gameplay categories. Some names can be used by people of different genders. A shared surname list gives 90,000 pairs per pool. Choices are independent, equally likely and can repeat. The lists span generations and use simplified Latin spellings without long-vowel marks. No year or popularity weighting is applied.

For context on naming across generations and common surnames, see [Meiji Yasuda’s historical rankings](https://www.meijiyasuda.co.jp/profile/news/release/2026/pdf/20261203_01.pdf) and [名字由来net’s surname rankings](https://myoji-yurai.net/sp/prefectureRanking.htm). The game lists are not rankings.

## Verify

Open **Window → General → Test Runner → EditMode** and run **MyMangaPublisher.Names.Tests**. Six cases check pool sizes and spelling uniqueness, both gender pools and all surnames over 20,000 seeded draws, seed replay, display order and invalid input.

[Backend design and test plan](Backend-Plan.md)
