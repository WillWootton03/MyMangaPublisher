# Relationships

Track three independent relations in one [campaign dictionary](Diagrams/Relationships.md#class-diagram). Name each score after the two parties. For an editor, the employee–publisher relation is called the editor–publisher relation. Both names refer to the same score.

## Starting values and limits

| Relation | Minimum | Starting score | Maximum |
| --- | ---: | ---: | ---: |
| Employee–publisher relation | 0 | 50 | 100 |
| Mangaka–publisher relation | 0 | 0 before the first signing | 100 |
| Editor–mangaka relation | 0 | 0 | 100 |

**Prototype A.** Only the first signed contract establishes a mangaka–publisher relation. Until then, treat the pair as unrecorded with an effective score of zero. Viewing a profile, scouting, receiving a pitch or accepting it for negotiation leaves the relation unchanged. The [player approach check](Contracts.md#player-initiated-recruitment) requires a prior signing and a current score above zero.

Initialize each pair once. Keep scores through renewals and repeat assignments. Clamp every update to 0–100.

For [tied recruitment bids](Contracts.md#ranking-competing-offers), read each tied bidder’s score before any signing gains. Missing scores count as zero. Resolve remaining ties through Contracts without creating entries.

## Score storage

**Prototype choice.** Use one central `Dictionary<RelationKey, float>` per campaign. A key contains the relation type and two GUIDs in the order below. Use the same order whichever party initiates the action. Neither party keeps a second copy. Manga IDs identify events, never a fourth relation type.

| Relation type | First GUID | Second GUID |
| --- | --- | --- |
| EmployeePublisher | Employee, including an editor | Publisher |
| MangakaPublisher | Mangaka | Publisher |
| EditorMangaka | Editor | Mangaka |

Store and save **positive scores only**. A missing key reads as zero. Clamp after each change and remove the key at zero. Keep fractional scores. For example, 6 − 10 removes the entry. Signing new work at zero creates a fresh positive entry. Deleting a score leaves past work intact.

Only [first employment with that publisher](Employees.md#relation) initializes 50. A monthly gain at zero starts from zero. Only a signed agreement can establish a mangaka–publisher relation. A positive score therefore satisfies the prior-signing check. At zero, direct approaches fail and the same new-title gain applies with or without earlier signings. No separate zero-score index is needed.

🔴 <span style="color:#FF5252;background-color:#161B22"><strong>High · Performance</strong></span> **Central dictionary.** Check how lookup times and retained memory change as the campaign grows. Listing every partner for one character requires a scan. Keep scans out of scheduled updates. [Retest at 5,000 and 50,000 positive pairs](Performance.md#relation-storage) in the Unity player.

**Debug count.** [Active relationships](Performance.md#debug-view) counts all positive pairs in the current campaign across all three relation types. Include retained positive scores from past work. Read the central dictionary’s count directly, with no separate counter or scan.

### Processing

- On the triggering action, read and update only the affected pair. Apply each distinct milestone once. A repeated notification or restored save cannot replay it.
- [WeeklyProcessor](Calendar%20and%20Simulation.md#period-processors) uses release results, due publication checks and the existing staff update. For player editors, apply the [overload loss](Editors.md#editor-overload) once per week with unprotected overload, regardless of the number of extra titles.
- MonthlyProcessor uses current employment assignments for the monthly gain, including employees at zero. YearEndProcessor uses credited [award results](Awards.md). None of these passes scans the score dictionary. See the [storage comparison](Performance.md#relation-storage).

## Relation changes

Use the correct pair below for each decision. A change to one pair leaves the others unchanged.

An employee–publisher relation **above 50** is required for staff counteroffers. The current publisher can [rebid for a mangaka](Contracts.md#renewals-rival-bids-and-cancellation) at any relation score. The [acceptance score](Contracts.md#acceptance-score) applies to an individual offer. Reaching −100 ends negotiations and costs 10 mangaka–publisher relation points. A failed third offer above −100 carries no relation penalty.

Use these values for prototype testing. Apply each trigger once per affected relation, even when another document describes the same event. Preserve fractional points.

### Employee–publisher relation

| Trigger | Change |
| --- | ---: |
| Each month employed | +1 |
| Approve a requested raise | +5 |
| Give a voluntary raise | +3 |
| Refuse a requested raise before the [resignation check](Employees.md#refused-raises) | −10 |
| Each [unmet office need](Employees.md#office-needs) per week after trait protection | −1 |
| Each week overloaded | −1 |
| Employee enters burnout | −5 |

### Mangaka–publisher relation

| Trigger | Change |
| --- | ---: |
| Commit to a new manga with no prior signing or a current score of 0 | +30 |
| Commit to a new manga with a positive score | +10 |
| Decline a pitch from a mangaka previously signed by this publisher | −10, minimum 0 |
| Successfully complete a contract | +5 |
| Renew a contract | +3 |
| Sign above the asking price | +1 per full 5% above the ask, up to +10 before modifiers |
| Grant a requested break | +5 |
| Win a mangaka award | +10 |
| Refuse a requested break | −10 |
| Negotiation reaches −100 acceptance | −10 |
| Publisher breaks an active contract | −30 |
| Publisher cancels a serialized manga before its Conclusion arc starts | Additional −20 |
| Allow the contract to expire normally | 0 |

Apply one new-title gain at signing, using the score before any signing bonuses. If an existing salary contract already covers the new manga, apply the gain when the publisher accepts the work. Renewing the same title uses the renewal rule alone. For an above-ask signing, use the [adjusted ask](Contracts.md#acceptance-score) for the offered length. [Pending advance agreements](Contracts.md#pending-advance-agreements) grant signing gains only on activation. The [positive gain modifiers](#positive-gain-modifiers) and above-ask bonus still apply.

A rejection reduces a previous signing’s relation once, so 6 falls to 0. With no prior signing, leave the pair unrecorded. A new pitch at zero can restore 30 base points on signing. A failed negotiation after pitch acceptance is a separate outcome.

Canceling a series mid-contract before its Conclusion costs 50 points in total, floored at zero. Once the Conclusion starts, breaking the contract costs 30 points. One-shots have no Conclusion arc and incur only the contract penalty. Discontinuation at expiry triggers neither penalty.

For Mangaka of the Year, apply the base +10 to the winner’s relation with the publisher saved by [Awards](Awards.md#mangaka-and-publisher-awards) for the 30 prestige points. Use the same result for ties. A shared editor–mangaka win is a separate trigger and grants +5 only to that credited pair.

Expiration alone adds no change. Award the completion bonus for fulfilling the agreed work and the renewal bonus for signing a renewal. An automatic Conclusion adjustment does not count as a renewal.

### Editor–mangaka relation

| Trigger | Change |
| --- | ---: |
| Begin a new manga together | +2 |
| Publish a chapter together | +0.25 |
| That chapter scores at least 80 | Additional +0.25 |
| Successfully complete a story arc | +3 |
| Successfully complete a manga | +10 |
| Win an award together | +5 |
| Miss a publication deadline | −2 |
| Mangaka enters burnout | −5 |
| Publisher cancels the manga | −10 |

One-shots earn the normal chapter gains and +10 for completing the manga. Skip the +3 for completing a story arc.

Distinct milestones can occur together. A chapter rated 80 that completes an ordinary arc earns 0.25 + 0.25 + 3 = 3.5 editor–mangaka relation points before Morale. Discontinuation does not trigger the cancellation penalty.

### Positive gain modifiers

| Trait or skill | Applies to | Effect |
| --- | --- | --- |
| Loyal | Employee–publisher or mangaka–publisher relation | +25% to gains |
| Fickle | Mangaka–publisher relation | −25% to gains |
| Editor Morale | Editor–mangaka relation | +0.5% to gains per Morale point |

Apply modifiers only to gains. Morale 60 increases the 3.5-point gain above by 30% to 4.55. A missed deadline still reduces the editor–mangaka relation by 2.

### Missed publication deadlines

**15A · B.** Deduct **2 editor–mangaka points per missed scheduled release** even during approved leave, illness, writer’s block, burnout or another delay. Check the original schedule after the week’s publications. An approved break can therefore improve the publisher relation and still cost the editor pair 2 points if a release is missed.

Count one miss per scheduled slot, regardless of overlapping causes. Two missed weekly slots cost 4 points. A monthly title loses 2 only when a monthly deadline passes without publication. A delayed one-shot has one slot. Apply the loss only to an assigned pair. If there is no editor, skip the loss and never charge a later replacement. Research deadlines and closed titles do not count. See [publication timing](Manga.md#from-pitch-to-ending).

## Editor–mangaka relation and XP

**Prototype A.** Multiply each person’s XP from work with this partner by 1 + 0.002 × their relation (+0.2% per point). A score of 50 turns 100 XP into 110 for each. Preserve fractions. Morale affects how quickly the relation grows.

**Alternatives for later testing.** Select only one model at a time. B gives unfamiliar pairs a penalty, with a percentage change of 0.4 × R − 10. C rewards long partnerships with a percentage change of 0.005 × R².

| Relation | A · Linear (prototype) | B · Initial unfamiliarity | C · Accelerating growth |
| ---: | ---: | ---: | ---: |
| 0 | 0% | -10% | 0% |
| 10 | +2% | -6% | +0.5% |
| 20 | +4% | -2% | +2% |
| 30 | +6% | +2% | +4.5% |
| 40 | +8% | +6% | +8% |
| 50 | +10% | +10% | +12.5% |
| 60 | +12% | +14% | +18% |
| 70 | +14% | +18% | +24.5% |
| 80 | +16% | +22% | +32% |
| 90 | +18% | +26% | +40.5% |
| 100 | +20% | +30% | +50% |

## Renewal acceptance

For negotiated renewals, check the current mangaka–publisher relation before submission. At zero the mangaka refuses. Otherwise apply the matching modifier once per offer, then [floor acceptance at −100](Contracts.md#acceptance-score) with no upper limit. Modifiers never accumulate across offers. Each band includes fractional scores up to the next threshold.

| Relation | Acceptance change |
| --- | ---: |
| 0 | Automatic refusal |
| Above 0 to under 10 | −40 |
| 10 to under 20 | −25 |
| 20 to under 30 | −10 |
| 30 to under 50 | 0 |
| 50 to under 70 | +5 |
| 70 to under 90 | +10 |
| 90 to 100 | +15 |

For example, an offer worth 90 points before the modifier becomes 65 at relation 15 and 100 at relation 75. Apply the +3 renewal gain only after signing. Initial signings and automatic Conclusion coverage adjustments skip this check.

## Related documents

[Editors](Editors.md), [Employees](Employees.md), [Mangaka](Mangaka.md), [Contracts](Contracts.md), [Events](Events.md)
