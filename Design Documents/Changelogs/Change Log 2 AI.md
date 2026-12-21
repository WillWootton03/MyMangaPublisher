# Change Log 2 AI

**Implemented in the Unity prototype.** Test the [isolated rival series](../Prototype.md#rival-difficulty-test) under **Esc → Settings → Rival AI** with Debug Mode enabled. [Change Log 1](Change%20Log%201%20Sales%20and%20AI%20Publishing.md#ai-publishing) records the earlier implementation at `3456609`.

## Weekly work

| Area | Previous Unity behavior | Approved change |
| --- | --- | --- |
| Capacity | All 8–12 units produce points. | The editor’s level sets the same capacity. Split it by exact percentages once per week. |
| Working conditions | Support skills set all three values directly each week. | Carry the actual values forward. Encouragement and Ideation improve recovery. Scheduling reduces stress from work. |
| Targets | Fixed values capped stress at 80 and kept moods at 20 or more. | Both mood floors grow from 30 to 100 across levels 1–30. The stress ceiling falls from 70 to 0. |
| Intervention | No recovery decision. | Start Balanced. After a breach, fund recovery and preserve at least 25% production. Once safe, maintain only when Balanced would breach again. |
| Save state | Keep the locked arc rate, progress and results. | Also retain the intervention flag with the series and carry the mangaka’s conditions through releases and reloads. |

Use the [weekly formulas and example](../Publishers.md#ai-editor-targets). Apply 150% output, 40% mood and stress influence and the [chosen difficulty](../Settings.md#rival-production-difficulty) to new work only. Keep specialist matching and the single weekly batch. Player schedules and future AI hiring decisions are separate.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **AI recovery and maintenance.** Compare time to reach the targets, production while recovering and sustained output at levels 1, 12 and 30. See [prototype checks](../Prototype.md#rival-difficulty-test).

## Chapter quality

The previous chapter roll varied accumulated points by ±10% before scoring. Apply **±5% to the unrounded result of [curve B](../Chapter%20Quality.md#rival-chapter-quality)** once at release instead. A 70% chapter ranges from 66.5% to 73.5% before rounding. Save one score and reuse it for all downstream systems. Keep the 99% cap below the point target.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Balancing</strong></span> **AI final quality.** Test ±5% against ±2%, ±10% and ±15% on the same chapters and seeds. Compare tier pass rates and fan losses near the cutoffs.

Two existing ±10% rolls remain separate. The AI locks its arc factor at arc start. Unity already varies player points on every production tick, with no extra roll at release.

[Performance checks](../Performance.md#rival-production-comparison) retain the earlier timings as a baseline pending a new Unity run.
