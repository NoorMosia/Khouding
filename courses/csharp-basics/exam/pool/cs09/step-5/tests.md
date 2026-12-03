# Hidden tests, cs09-step-5

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `400\n50\n100\n200\n150\n75\n60\n90\n110\n80\n70\n120` | `Highest month: 1 (400 units)\nAnnual total: 1505 units\n` | peak in month 1 |
| t2 | `50\n100\n200\n150\n75\n60\n90\n110\n80\n70\n120\n400` | `Highest month: 12 (400 units)\nAnnual total: 1505 units\n` | peak in month 12 |
| t3 | `50\n100\n200\n350\n75\n60\n90\n110\n80\n70\n120\n130` | `Highest month: 4 (350 units)\nAnnual total: 1435 units\n` | peak in middle month 4 |
| t4 | `100\n100\n100\n100\n100\n100\n100\n100\n100\n100\n100\n100` | `Highest month: 1 (100 units)\nAnnual total: 1200 units\n` | all equal first month wins |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
