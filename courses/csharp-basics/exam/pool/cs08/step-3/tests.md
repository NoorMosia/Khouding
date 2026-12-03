# Hidden tests, cs08-step-3

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `4\n2\n1\nFlour\n400\ng` | `200 g Flour\n` | single ingredient scale down by half |
| t2 | `2\n4\n2\nFlour\n300\ng\nMilk\n250\nml` | `600 g Flour\n500 ml Milk\n` | two ingredients scale up |
| t3 | `4\n4\n3\nFlour\n400\ng\nButter\n200\ng\nSugar\n100\ng` | `400 g Flour\n200 g Butter\n100 g Sugar\n` | three ingredients same servings |
| t4 | `4\n8\n4\nFlour\n400\ng\nButter\n200\ng\nSugar\n100\ng\nSalt\n5\ng` | `800 g Flour\n400 g Butter\n200 g Sugar\n10 g Salt\n` | four ingredients scale up salt becomes trace |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
