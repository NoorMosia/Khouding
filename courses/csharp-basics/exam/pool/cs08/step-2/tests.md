# Hidden tests, cs08-step-2

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `4\n8\nFlour\n400\ng` | `800 g Flour\n` | scale up double servings |
| t2 | `4\n2\nFlour\n400\ng` | `200 g Flour\n` | scale down half servings |
| t3 | `4\n4\nFlour\n400\ng` | `400 g Flour\n` | same servings no change |
| t4 | `4\n8\nSalt\n5\ng` | `10 g Salt\n` | scale up small amount rounds to 0 |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
