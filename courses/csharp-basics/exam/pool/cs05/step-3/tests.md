# Hidden tests, cs05-step-3

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1\nHarry Potter\n0` | `Harry Potter: 0 cents\nTotal: 0 cents\n` | single book zero total |
| t2 | `2\nHarry Potter\n10\nDune\n-2` | `Harry Potter: 50 cents\nDune: 0 cents\nTotal: 50 cents\n` | two books one has fine |
| t3 | `3\nHarry Potter\n10\nDune\n0\nFoundation\n7` | `Harry Potter: 50 cents\nDune: 0 cents\nFoundation: 35 cents\nTotal: 85 cents\n` | three books sum of two fines |
| t4 | `4\nHarry Potter\n1\nDune\n5\nFoundation\n20\nNeuromancer\n-1` | `Harry Potter: 5 cents\nDune: 25 cents\nFoundation: 100 cents\nNeuromancer: 0 cents\nTotal: 130 cents\n` | four books varied days |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
