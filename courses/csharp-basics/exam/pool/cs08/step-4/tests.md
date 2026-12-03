# Hidden tests, cs08-step-4

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `4\n2\n2\nFlour\n400\ng\nButter\n200\ng\nSugar\n100\ng\nSalt\n5\ng` | `200 g Flour\n100 g Butter\n` | no trace amounts same servings |
| t2 | `4\n8\n1\nFlour\n400\ng\nButter\n200\ng\nSugar\n100\ng\nSalt\n5\ng` | `800 g Flour\n` | salt becomes trace amount |
| t3 | `10\n1\n2\nFlour\n2\ng\nSalt\n1\ng` | `Flour: trace amount\nSalt: trace amount\n` | all ingredients become trace |
| t4 | `4\n8\n3\nFlour\n400\ng\nButter\n200\ng\nSugar\n100\ng\nSalt\n5\ng` | `800 g Flour\n400 g Butter\n200 g Sugar\n` | mix of normal and trace |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
