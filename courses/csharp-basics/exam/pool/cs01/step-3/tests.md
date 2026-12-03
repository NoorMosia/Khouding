# Hidden tests, cs01-step-3

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1\nBread\n200\n2` | `Bread: 2 x 200 = 400\nSubtotal: 400\n` | single item subtotal equals line total |
| t2 | `2\nApple juice\n150\n3\nCheese\n600\n1` | `Apple juice: 3 x 150 = 450\nCheese: 1 x 600 = 600\nSubtotal: 1050\n` | two items varying prices |
| t3 | `3\nRice\n80\n10\nMilk\n120\n2\nEggs\n300\n6` | `Rice: 10 x 80 = 800\nMilk: 2 x 120 = 240\nEggs: 6 x 300 = 1800\nSubtotal: 2840\n` | three items subtotal crosses 1000 |
| t4 | `4\nBread\n200\n2\nMilk\n120\n1\nCheese\n600\n2\nRice\n80\n5` | `Bread: 2 x 200 = 400\nMilk: 1 x 120 = 120\nCheese: 2 x 600 = 1200\nRice: 5 x 80 = 400\nSubtotal: 2120\n` | four items mixed quantities |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
