# Hidden tests, cs09-step-1

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `50` | `Tier 1: 50 units at 10 cents\n` | tier 1 only 50 units |
| t2 | `150` | `Tier 1: 100 units at 10 cents\nTier 2: 50 units at 15 cents\n` | tiers 1 and 2 |
| t3 | `350` | `Tier 1: 100 units at 10 cents\nTier 2: 200 units at 15 cents\nTier 3: 50 units at 25 cents\n` | all three tiers |
| t4 | `100` | `Tier 1: 100 units at 10 cents\n` | exactly at tier 1 boundary |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
