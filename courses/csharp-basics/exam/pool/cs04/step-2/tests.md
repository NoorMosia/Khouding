# Hidden tests, cs04-step-2

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1\nBurger\n850` | `Burger: 850\nRunning total: 850\n` | single dish |
| t2 | `2\nBurger\n850\nFries\n400` | `Burger: 850\nFries: 400\nRunning total: 1250\n` | two dishes |
| t3 | `3\nBurger\n850\nFries\n400\nSoda\n300` | `Burger: 850\nFries: 400\nSoda: 300\nRunning total: 1550\n` | three dishes |
| t4 | `4\nSteak\n2500\nSalad\n650\nWine\n1200\nDessert\n800` | `Steak: 2500\nSalad: 650\nWine: 1200\nDessert: 800\nRunning total: 5150\n` | four dishes varied prices |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
