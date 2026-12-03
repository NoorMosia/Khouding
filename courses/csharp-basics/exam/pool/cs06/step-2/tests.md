# Hidden tests, cs06-step-2

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1000\n12\n6` | `Total saved: 12000\nInterest: 720\nFinal balance: 12720\n` | standard case 6 percent interest |
| t2 | `500\n6\n10` | `Total saved: 3000\nInterest: 300\nFinal balance: 3300\n` | higher rate |
| t3 | `1000\n12\n0` | `Total saved: 12000\nInterest: 0\nFinal balance: 12000\n` | zero interest rate |
| t4 | `1500\n24\n5` | `Total saved: 36000\nInterest: 1800\nFinal balance: 37800\n` | longer term |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
