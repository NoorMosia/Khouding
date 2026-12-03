# Hidden tests, cs05-step-5

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `2\nHarry Potter\n0\nDune\n-1` | `Harry Potter: 0 cents\nDune: 0 cents\nTotal: 0 cents\nBooks returned on time: 2\nBooks overdue: 0\n` | all on time zero fines |
| t2 | `2\nHarry Potter\n10\nDune\n5` | `Harry Potter: 50 cents\nDune: 25 cents\nTotal: 75 cents\nBooks returned on time: 0\nBooks overdue: 2\n` | all overdue |
| t3 | `3\nHarry Potter\n200\nDune\n-1\nFoundation\n0` | `Harry Potter: 500 cents\nDune: 0 cents\nFoundation: 0 cents\nTotal: 500 cents\nBooks returned on time: 2\nBooks overdue: 1\n` | mix overdue on time and boundary |
| t4 | `4\nHarry Potter\n1\nDune\n5\nFoundation\n200\nNeuromancer\n-2` | `Harry Potter: 5 cents\nDune: 25 cents\nFoundation: 500 cents\nNeuromancer: 0 cents\nTotal: 530 cents\nBooks returned on time: 1\nBooks overdue: 3\n` | four books two overdue two on time |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
