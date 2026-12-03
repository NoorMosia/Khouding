# Hidden tests, cs08-step-5

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `4\n8\n2\nFlour\n400\ng\nButter\n200\ng\nSugar\n100\ng\nSalt\n5\ng` | `Serves: 8\n800 g Flour\n400 g Butter\n` | scale down with two trace amounts |
| t2 | `4\n2\n2\nFlour\n400\ng\nButter\n200\ng\nSugar\n100\ng\nSalt\n5\ng` | `Serves: 2\n200 g Flour\n100 g Butter\n` | same servings no scaling |
| t3 | `4\n8\n1\nFlour\n400\ng` | `Serves: 8\n800 g Flour\n` | single ingredient scale down |
| t4 | `2\n4\n2\nFlour\n300\ng\nMilk\n250\nml` | `Serves: 4\n600 g Flour\n500 ml Milk\n` | scale up two ingredients |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
