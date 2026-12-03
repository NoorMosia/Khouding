# Hidden tests, cs09-step-3

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `50` | `Tier 1: 50 units x 10 = 500\nTotal: 500 cents\n` | tier 1 only |
| t2 | `150` | `Tier 1: 100 units x 10 = 1000\nTier 2: 50 units x 15 = 750\nTotal: 1750 cents\n` | tiers 1 and 2 |
| t3 | `350` | `Tier 1: 100 units x 10 = 1000\nTier 2: 200 units x 15 = 3000\nTier 3: 50 units x 25 = 1250\nTotal: 5250 cents\n` | all three tiers |
| t4 | `100` | `Tier 1: 100 units x 10 = 1000\nTotal: 1000 cents\n` | exactly at tier 1 boundary |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
