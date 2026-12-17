# Backend design and test plan

Name generation is implemented. An isolated [weekly contract budget](Benchmarks/WeeklyContracts.md) tests payment timing and bailout estimates. Negotiation, live game finances and saved games remain separate work. The following is a proposed order for the Japan-only Campaign. Each row represents one short design document and one independently testable system. The examples are test ideas, not settled balance rules.

## What each document needs

- **Purpose and boundaries.** What does this system decide? Which decisions belong elsewhere?
- **Data.** List fields, units, ranges, starting values and identifiers. Separate saved values from values calculated on demand.
- **Rules.** Specify player actions, automatic updates, timing, random chances, limits and failures. Identify inputs supplied by other systems and results returned to them.
- **Worked examples.** Give starting values, an action and the expected result for a normal case, an edge case and a rejected action. Mark undecided numbers as provisional.

Plain answers in chat are enough to draft each document. No art, interface mockups or finished balancing tables are needed.

## First playable

| Document | Decisions to capture | Standalone test with sample inputs |
|---|---|---|
| 1. Mangaka | Starting ages, talent, potential, speed, genre preferences, personality, stress, growth, aging, retirement and legend status | Feed a sample chapter result and editor skill into one creator. Check growth at the potential limit and retirement behavior. |
| 2. Manga | Title creation, genre, topic, audience, quality, chapters, popularity and ending conditions | Supply fixed talent and editor skill. Check the quality cap and verify that stable quality never causes a popularity drop. |
| 3. Editors | Genre skills, hiring, pitch odds, scouting instructions, assignment limits, traits and delegation | Supply two pitches and a controlled random roll. Compare a specialist with an overloaded editor. |
| 4. Studio or office | Define whether a studio means the publisher’s premises or a creator’s team. For premises, cover staff slots, rent, move costs and expansion. | Use sample occupants. Check a full office, a rejected hire and a move. |
| 5. Contracts | Pay type, release schedule, negotiation, renewals, agreed chapters, early termination and who pays | Compare normal completion, cancellation with a fee and cancellation without one. |
| 6. Calendar | Week progression, months, release dates, pause behavior, year-end order and the 2020 cutoff | Advance across a month and a year boundary. Verify each due action occurs exactly once. |
| 7. Sales | What affects sales per release and what figures the ledger receives | Supply one release with fixed inputs. Check the result and a week with no release. |
| 8. Publisher finances | Starting cash, income, salary, rent, contract costs, weekly ledger, monthly reports and rescue rules | Feed sample transactions. Compare three negative weeks with four and test an exhausted bailout. |
| 9. Awards | Eligibility, categories, scoring, ties and rewards | Supply a small fixed set of nominees. Verify winners and one reward per win. |

## When to combine systems

Keep each module independent of scenes and UI. Use ordinary C# objects, explicit dates and seeded randomness. Substitute small samples for unbuilt systems. Run each module’s EditMode tests alone before adding a separate integration test for a pair that already passes. Keep the isolated tests running after integration.

1. **Names + Mangaka.** Assign a generated name to a creator. Give two test creators identical names and confirm their IDs stay distinct.
2. **Mangaka + Manga.** Publish one chapter and verify the chapter count and growth change exactly once using a sample editor skill.
3. **Editors + Manga.** Verify the assigned editor limits quality. Then connect real creator growth.
4. **Contracts + Calendar.** Check release timing and the last contracted chapter. Add sales and finance only after each passes independently.
5. **First year.** Connect the office, people, contracts, releases, ledger and awards. Save and reload before a release and check for missing or duplicated results.

Later briefs can cover fans and trends, prestige, marketing, research, rivals and recruitment, events and Campaign goals. Keep the same individual tests before integration.

## Next conversation

Start with a single ordinary mangaka. What should their profile contain on arrival? Which stats can change, what are their ranges and what happens after one chapter? A sample creator before and after a release will give us the first test case.
