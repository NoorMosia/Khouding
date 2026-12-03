# Hidden tests, cs01-step-4

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1\nBread\n200\n2` | `Bread: 2 x 200 = 400\nSubtotal: 400\nTotal: 400\n` | subtotal 400 no discount |
| t2 | `2\nCheese\n600\n2\nMilk\n120\n2` | `Cheese: 2 x 600 = 1200\nMilk: 2 x 120 = 240\nSubtotal: 1440\nDiscount: 144\nTotal: 1296\n` | subtotal 1440 triggers discount |
| t3 | `2\nRice\n500\n2\nOil\n1\n1` | `Rice: 2 x 500 = 1000\nOil: 1 x 1 = 1\nSubtotal: 1001\nDiscount: 100\nTotal: 901\n` | subtotal exactly 1001 triggers discount |
| t4 | `3\nApple juice\n300\n2\nBread\n200\n2\nMilk\n120\n1` | `Apple juice: 2 x 300 = 600\nBread: 2 x 200 = 400\nMilk: 1 x 120 = 120\nSubtotal: 1120\nDiscount: 112\nTotal: 1008\n` | subtotal exactly 1000 no discount |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
