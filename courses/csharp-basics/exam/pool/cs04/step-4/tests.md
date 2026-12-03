# Hidden tests, cs04-step-4

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1\nBurger\n850` | `Burger: 850\nSubtotal: 850\nService charge: 127\nTotal: 977\n` | single dish service charge on small subtotal |
| t2 | `2\nBurger\n850\nFries\n400` | `Burger: 850\nFries: 400\nSubtotal: 1250\nService charge: 187\nTotal: 1437\n` | two dishes |
| t3 | `3\nBurger\n850\nFries\n400\nSoda\n300` | `Burger: 850\nFries: 400\nSoda: 300\nSubtotal: 1550\nService charge: 232\nTotal: 1782\n` | three dishes |
| t4 | `4\nSteak\n2500\nSalad\n650\nWine\n1200\nDessert\n800` | `Steak: 2500\nSalad: 650\nWine: 1200\nDessert: 800\nSubtotal: 5150\nService charge: 772\nTotal: 5922\n` | four dishes large subtotal |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
