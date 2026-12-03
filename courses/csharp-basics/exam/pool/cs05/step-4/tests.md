# Hidden tests, cs05-step-4

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1\nHarry Potter\n10` | `Harry Potter: 50 cents\nTotal: 50 cents\n` | 50 cents under cap |
| t2 | `1\nHarry Potter\n100` | `Harry Potter: 500 cents\nTotal: 500 cents\n` | exactly 500 cents at cap |
| t3 | `1\nHarry Potter\n200` | `Harry Potter: 500 cents\nTotal: 500 cents\n` | 1000 cents over cap capped at 500 |
| t4 | `3\nHarry Potter\n200\nDune\n10\nFoundation\n0` | `Harry Potter: 500 cents\nDune: 50 cents\nFoundation: 0 cents\nTotal: 550 cents\n` | mix of over cap under cap and zero |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
