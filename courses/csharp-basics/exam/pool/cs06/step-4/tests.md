# Hidden tests, cs06-step-4

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1000\n1\n6` | `Month 1: 1000 + 60 interest = 1060\nTotal saved: 1000\nInterest: 60\nFinal balance: 1060\n` | one month last month is also first |
| t2 | `1000\n3\n6` | `Month 1: 1000\nMonth 2: 2000\nMonth 3: 3000 + 180 interest = 3180\nTotal saved: 3000\nInterest: 180\nFinal balance: 3180\n` | three months last month shows interest |
| t3 | `500\n6\n5` | `Month 1: 500\nMonth 2: 1000\nMonth 3: 1500\nMonth 4: 2000\nMonth 5: 2500\nMonth 6: 3000 + 150 interest = 3150\nTotal saved: 3000\nInterest: 150\nFinal balance: 3150\n` | six months |
| t4 | `500\n12\n4` | `Month 1: 500\nMonth 2: 1000\nMonth 3: 1500\nMonth 4: 2000\nMonth 5: 2500\nMonth 6: 3000\nMonth 7: 3500\nMonth 8: 4000\nMonth 9: 4500\nMonth 10: 5000\nMonth 11: 5500\nMonth 12: 6000 + 240 interest = 6240\nTotal saved: 6000\nInterest: 240\nFinal balance: 6240\n` | twelve months |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
