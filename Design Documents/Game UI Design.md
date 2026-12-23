# Game UI Design

## What stays on screen

- Lead with the outcome or decision. Prefer familiar icons, short labels and Title Case headers. Give icons a concise tooltip.
- Keep the parent menu in place. Open secondary choices and details in smaller pop-outs. Preserve the player’s filters, selection and scroll position.
- Use green for gains, red for losses, neutral text for zero. Add signs to changes. Use sound once for important events, respecting volume settings.
- Keep the paper, green and gold theme for 1980. Match each later era’s palette. Give scrollbars a slim track, rounded thumb and a wider grab area. Hide them when the content fits.

## Hover Dropdowns

- Require more than **0.3 seconds** of continuous hover on the same trigger. Use real time even while paused or at higher game speeds. Leaving early or switching targets starts a fresh timer.
- Once open, keep the dropdown visible on the trigger, across the gap and anywhere inside the dropdown. Give the open panel priority over controls underneath it. Close on exit and reset on menu changes.
- Keep direct clicks and visual highlights immediate. Test quick passes, edges, movement into the panel, adjacent targets and reopening after exit.

## Month Recap and Year in Review

| Area | Visible by default | On hover |
| --- | --- | --- |
| Cash | Starting Cash, Ending Cash, Total Change | Hover **Total Change** for revenue, operating expenses, individual costs, operating profit, loan payments and other cash movements. |
| Studio | Outstanding Debt, Publisher Fans, Fan Change | Hover **Fan Change** for publisher and series changes. |
| Titles | Five bestsellers by copies with their revenue, Top Chapter and Top Completed Arc | Reveal long titles. |
| Period | Monthly Market Share for four weeks or annual Top Revenue | Use only the selected period. |
| Inbox | Two notices | Scroll vertically for more. |

**Profit and expenses belong only in the Total Change pop-out.** Keep them off the main recap and Reports summary, including the recent activity lines. Use the same rule for both monthly and annual views. Positive operating profit appears green without a plus sign. Losses and expenses appear red. Show each operating cost as a component of the subtotal so the player can see it is counted once.

Total Change equals Ending Cash minus Starting Cash. Keep its sign and color. A $14,334.84 operating profit and $416.67 loan payment produce a green +$13,918.17 when there are no other cash movements.

See [Reports](Calendar%20and%20Simulation.md#reports) for timing and [Sales](Sales.md#where-the-figures-go) for market share.
