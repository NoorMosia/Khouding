# Hidden tests, cs06-step-5

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1000\n12\n6\n2000` | `Month 1: 1000\nMonth 2: 2000\nMonth 3: 3000\nMonth 4: 4000\nMonth 5: 5000\nMonth 6: 6000\nMonth 7: 7000\nMonth 8: 8000\nMonth 9: 9000\nMonth 10: 10000\nMonth 11: 11000\nMonth 12: 12000 + 720 interest = 12720\nTotal saved: 12000\nInterest: 720\nFinal balance: 12720\nGoal: 2000\nReached in 2 months\n` | goal reached early at month 2 |
| t2 | `1000\n12\n6\n12000` | `Month 1: 1000\nMonth 2: 2000\nMonth 3: 3000\nMonth 4: 4000\nMonth 5: 5000\nMonth 6: 6000\nMonth 7: 7000\nMonth 8: 8000\nMonth 9: 9000\nMonth 10: 10000\nMonth 11: 11000\nMonth 12: 12000 + 720 interest = 12720\nTotal saved: 12000\nInterest: 720\nFinal balance: 12720\nGoal: 12000\nReached in 12 months\n` | goal reached at last month |
| t3 | `1000\n12\n6\n20000` | `Month 1: 1000\nMonth 2: 2000\nMonth 3: 3000\nMonth 4: 4000\nMonth 5: 5000\nMonth 6: 6000\nMonth 7: 7000\nMonth 8: 8000\nMonth 9: 9000\nMonth 10: 10000\nMonth 11: 11000\nMonth 12: 12000 + 720 interest = 12720\nTotal saved: 12000\nInterest: 720\nFinal balance: 12720\nGoal: 20000\nNot reached\n` | goal not reached in 12 months |
| t4 | `1000\n6\n5\n0` | `Month 1: 1000\nMonth 2: 2000\nMonth 3: 3000\nMonth 4: 4000\nMonth 5: 5000\nMonth 6: 6000 + 300 interest = 6300\nTotal saved: 6000\nInterest: 300\nFinal balance: 6300\nGoal: 0\nReached in 1 months\n` | goal of zero reached immediately at month 1 |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
