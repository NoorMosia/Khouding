# Hidden tests, cs01-step-1

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Bread\n200\n2` | `Bread: 2 x 200 = 400\n` | normal item |
| t2 | `Apple juice\n150\n3` | `Apple juice: 3 x 150 = 450\n` | multi-word name |
| t3 | `Cheese\n600\n1` | `Cheese: 1 x 600 = 600\n` | quantity of one |
| t4 | `Rice\n80\n10` | `Rice: 10 x 80 = 800\n` | larger quantity |
| t5 | `Milk\n0\n5` | `Milk: 5 x 0 = 0\n` | edge - zero price |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
