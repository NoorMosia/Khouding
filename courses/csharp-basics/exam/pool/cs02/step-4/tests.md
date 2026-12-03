# Hidden tests, cs02-step-4

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `2\nMaths\n75\nEnglish\n80` | `Maths: 75/100\nEnglish: 80/100\nAverage: 77\nResult: Pass\n` | clear pass average 77 |
| t2 | `2\nMaths\n30\nEnglish\n40` | `Maths: 30/100\nEnglish: 40/100\nAverage: 35\nResult: Fail\n` | clear fail average 35 |
| t3 | `2\nMaths\n50\nEnglish\n50` | `Maths: 50/100\nEnglish: 50/100\nAverage: 50\nResult: Pass\n` | exactly 50 is pass |
| t4 | `2\nMaths\n49\nEnglish\n49` | `Maths: 49/100\nEnglish: 49/100\nAverage: 49\nResult: Fail\n` | average 49 is fail |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
