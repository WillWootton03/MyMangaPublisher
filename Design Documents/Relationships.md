# Relationships

Track three independent relations. Name each score after the two parties. For an editor, the employee–publisher relation is called the editor–publisher relation. Both names refer to the same score.

## Starting values and limits

| Relation | Minimum | Starting score | Maximum |
| --- | ---: | ---: | ---: |
| Employee–publisher relation | 0 | 50 | 100 |
| Mangaka–publisher relation | 0 | 0 before the first signing | 100 |
| Editor–mangaka relation | 0 | 0 | 100 |

**Prototype A.** Only the first signed contract establishes a mangaka–publisher relation. Until then, treat the pair as unrecorded with an effective score of zero. Viewing a profile, scouting, receiving a pitch or accepting it for negotiation leaves the relation unchanged. The [player approach check](Contracts.md#player-initiated-recruitment) requires a prior signing and a current score above zero.

Initialize each pair once, before applying any changes. Keep existing scores through renewals and repeat assignments. Clamp each updated score to 0–100. Use the editor–mangaka relation for collaboration and the employee–publisher relation for staff counteroffers.

For [tied recruitment bids](Contracts.md#ranking-competing-offers), use the existing relation with each tied publisher before awarding signing gains. A recorded score of zero is a valid score. Do not create a relation just to resolve a tie.

## Relation changes

Use the employee–publisher relation for staff counteroffers, the mangaka–publisher relation for contract bids and renewals, and the editor–mangaka relation for collaboration XP.

An employee–publisher relation **above 50** is required for staff counteroffers. The current publisher can [rebid for a mangaka](Contracts.md#renewals-rival-bids-and-cancellation) at any relation score. The [acceptance score](Contracts.md#acceptance-score) applies to an individual offer. Reaching −100 ends negotiations and costs 10 mangaka–publisher relation points. A failed third offer above −100 carries no relation penalty.

Use these values for prototype testing. Apply each trigger once per affected relation, even when another document describes the same event. Preserve fractional points.

### Employee–publisher relation

| Trigger | Change |
| --- | ---: |
| Each month employed | +1 |
| Approve a requested raise | +5 |
| Give a voluntary raise | +3 |
| Refuse a requested raise | −10 |
| Each unmet office need per week | −1 |
| Each week overloaded | −1 |
| Employee enters burnout | −5 |

### Mangaka–publisher relation

| Trigger | Change |
| --- | ---: |
| Commit to a new manga with no prior signing or a current score of 0 | +30 |
| Commit to a new manga with a positive score | +10 |
| Decline a pitch from a creator previously signed by this publisher | −10, minimum 0 |
| Successfully complete a contract | +5 |
| Renew a contract | +3 |
| Sign above the asking price | +1 per full 5% above the ask, up to +10 before modifiers |
| Approve a requested raise | +5 |
| Grant a requested break | +5 |
| Win a creator award | +10 |
| Refuse a requested break | −10 |
| Refuse a requested raise | −10 |
| Negotiation reaches −100 acceptance | −10 |
| Publisher breaks an active contract | −30 |
| Publisher cancels a serialized manga before its Conclusion arc starts | Additional −20 |
| Allow the contract to expire normally | 0 |

Apply one new-title gain at signing, using the score before any signing bonuses. If an existing salary contract already covers the new manga, apply the gain when the publisher accepts the work. Renewing the same title uses the renewal rule alone. The [positive gain modifiers](#positive-gain-modifiers) and above-ask bonus still apply.

Apply the decline penalty once per rejected pitch. With no previous signing, leave the pair unrecorded. A score of 6 drops to 0. The player can still receive a pitch at zero and regain 30 base points by signing the new work. A failed negotiation after accepting a pitch is separate from declining it.

Canceling a series mid-contract before its Conclusion costs 50 points in total, floored at zero. Once the Conclusion starts, breaking the contract costs 30 points. One-shots have no Conclusion arc and incur only the contract penalty. Discontinuation at expiry triggers neither penalty.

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

## Editor–mangaka relation and XP

**Prototype A.** Both people gain 0.2% extra XP per point of editor–mangaka relation for work they do together. Multiply each eligible XP gain once by 1 + 0.002 × R, where R is this pair's relation. At 50, 100 base XP becomes 110 for each person earning that amount. Apply the bonus only to XP attributable to this pair. Keep fractional XP. Morale affects how fast the relation grows.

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

For a negotiated renewal with the current publisher, use the current mangaka–publisher relation. At zero the mangaka refuses before an offer is submitted. Otherwise apply the matching point modifier once to each offer before clamping its [acceptance score](Contracts.md#acceptance-score). Never accumulate the modifier across offers. The bands include fractional scores up to the next threshold.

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
