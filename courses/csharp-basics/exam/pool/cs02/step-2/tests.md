# Hidden tests, cs02-step-2

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1\nMaths\n75` | `Maths: 75/100\n` | single subject |
| t2 | `2\nMaths\n75\nEnglish\n60` | `Maths: 75/100\nEnglish: 60/100\n` | two subjects |
| t3 | `3\nMaths\n75\nEnglish\n60\nScience\n45` | `Maths: 75/100\nEnglish: 60/100\nScience: 45/100\n` | three subjects |
| t4 | `4\nMaths\n100\nEnglish\n0\nScience\n50\nHistory\n83` | `Maths: 100/100\nEnglish: 0/100\nScience: 50/100\nHistory: 83/100\n` | four subjects varied marks |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
