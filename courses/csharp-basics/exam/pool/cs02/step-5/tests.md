# Hidden tests, cs02-step-5

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `3\nMaths\n75\nEnglish\n60\nScience\n90` | `Maths: 75/100\nEnglish: 60/100\nScience: 90/100\nAverage: 75\nResult: Pass\nHighest: Science (90)\nLowest: English (60)\n` | clear highest and lowest |
| t2 | `3\nMaths\n50\nEnglish\n50\nScience\n50` | `Maths: 50/100\nEnglish: 50/100\nScience: 50/100\nAverage: 50\nResult: Pass\nHighest: Maths (50)\nLowest: Maths (50)\n` | all equal first occurrence wins |
| t3 | `1\nMaths\n75` | `Maths: 75/100\nAverage: 75\nResult: Pass\nHighest: Maths (75)\nLowest: Maths (75)\n` | single subject is both highest and lowest |
| t4 | `4\nMaths\n100\nEnglish\n0\nScience\n50\nHistory\n83` | `Maths: 100/100\nEnglish: 0/100\nScience: 50/100\nHistory: 83/100\nAverage: 58\nResult: Pass\nHighest: Maths (100)\nLowest: English (0)\n` | extreme marks at first and second positions |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
