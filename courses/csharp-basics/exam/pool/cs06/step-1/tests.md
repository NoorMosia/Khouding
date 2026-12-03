# Hidden tests, cs06-step-1

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1000\n12` | `Total saved: 12000\n` | monthly 1000 for 12 months |
| t2 | `500\n6` | `Total saved: 3000\n` | monthly 500 for 6 months |
| t3 | `250\n1` | `Total saved: 250\n` | single month |
| t4 | `1500\n24` | `Total saved: 36000\n` | larger deposit over 24 months |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
