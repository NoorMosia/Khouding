# Hidden tests, cs08-step-1

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Flour\n300\ng` | `300 g Flour\n` | standard ingredient |
| t2 | `Milk\n250\nml` | `250 ml Milk\n` | liquid with ml unit |
| t3 | `Salt\n5\ntsp` | `5 tsp Salt\n` | small amount |
| t4 | `Eggs\n3\nwhole` | `3 whole Eggs\n` | whole unit |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
