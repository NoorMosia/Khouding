# Hidden tests, cs09-step-4

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `150\n100` | `Tier 1: 100 units x 10 = 1000\nTier 2: 50 units x 15 = 750\nTotal: 1750 cents\nChange: 50 units up\n` | usage went up by 50 |
| t2 | `100\n150` | `Tier 1: 100 units x 10 = 1000\nTotal: 1000 cents\nChange: 50 units down\n` | usage went down by 50 |
| t3 | `150\n150` | `Tier 1: 100 units x 10 = 1000\nTier 2: 50 units x 15 = 750\nTotal: 1750 cents\nChange: none\n` | no change |
| t4 | `350\n50` | `Tier 1: 100 units x 10 = 1000\nTier 2: 200 units x 15 = 3000\nTier 3: 50 units x 25 = 1250\nTotal: 5250 cents\nChange: 300 units up\n` | large increase |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
