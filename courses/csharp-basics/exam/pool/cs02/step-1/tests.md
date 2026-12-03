# Hidden tests, cs02-step-1

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Maths\n75` | `Maths: 75/100\n` | normal mark |
| t2 | `English\n0` | `English: 0/100\n` | edge zero mark |
| t3 | `Science\n100` | `Science: 100/100\n` | edge perfect score |
| t4 | `History\n50` | `History: 50/100\n` | boundary pass mark |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
