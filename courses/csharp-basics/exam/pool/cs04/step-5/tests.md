# Hidden tests, cs04-step-5

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `2\nBurger\n850\nFries\n400\n1` | `Burger: 850\nFries: 400\nSubtotal: 1250\nService charge: 187\nTotal: 1437\nPer person: 1437\n` | one diner pays full amount |
| t2 | `2\nBurger\n850\nFries\n400\n2` | `Burger: 850\nFries: 400\nSubtotal: 1250\nService charge: 187\nTotal: 1437\nPer person: 718\n` | two diners even split |
| t3 | `2\nBurger\n850\nFries\n400\n4` | `Burger: 850\nFries: 400\nSubtotal: 1250\nService charge: 187\nTotal: 1437\nPer person: 359\n` | four diners even split |
| t4 | `3\nSteak\n2500\nSalad\n650\nWine\n1200\n3` | `Steak: 2500\nSalad: 650\nWine: 1200\nSubtotal: 4350\nService charge: 652\nTotal: 5002\nPer person: 1667\n` | three diners uneven integer division |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
