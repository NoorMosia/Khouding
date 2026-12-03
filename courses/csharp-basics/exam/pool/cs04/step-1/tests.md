# Hidden tests, cs04-step-1

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Burger\n850` | `Burger: 850\n` | normal dish |
| t2 | `Water\n0` | `Water: 0\n` | edge zero price |
| t3 | `Steak\n2500` | `Steak: 2500\n` | expensive dish |
| t4 | `Soup of the day\n600` | `Soup of the day: 600\n` | multi-word dish name |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
