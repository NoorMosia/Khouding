# Hidden tests, cs05-step-1

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Harry Potter\n0` | `Harry Potter: 0 cents\n` | zero days no fine |
| t2 | `Harry Potter\n10` | `Harry Potter: 50 cents\n` | ten days overdue |
| t3 | `Harry Potter\n-3` | `Harry Potter: 0 cents\n` | negative days not overdue fine is 0 |
| t4 | `Harry Potter\n1` | `Harry Potter: 5 cents\n` | one day overdue minimum positive fine |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
