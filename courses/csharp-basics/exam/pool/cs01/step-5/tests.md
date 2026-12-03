# Hidden tests, cs01-step-5

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1\nBread\n200\n2` | `Bread: 2 x 200 = 400\nSubtotal: 400\nTotal: 400\n` | single item no discount |
| t2 | `2\nCheese\n600\n2\nMilk\n120\n2` | `Cheese: 2 x 600 = 1200\nMilk: 2 x 120 = 240\nSubtotal: 1440\nDiscount: 144\nTotal: 1296\n` | two items with discount |
| t3 | `3\nRice\n80\n10\nMilk\n120\n2\nEggs\n300\n6` | `Rice: 10 x 80 = 800\nMilk: 2 x 120 = 240\nEggs: 6 x 300 = 1800\nSubtotal: 2840\nDiscount: 284\nTotal: 2556\n` | three items with discount |
| t4 | `4\nApple juice\n150\n3\nBread\n200\n2\nCheese\n600\n1\nRice\n80\n2` | `Apple juice: 3 x 150 = 450\nBread: 2 x 200 = 400\nCheese: 1 x 600 = 600\nRice: 2 x 80 = 160\nSubtotal: 1610\nDiscount: 161\nTotal: 1449\n` | four items no discount |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
