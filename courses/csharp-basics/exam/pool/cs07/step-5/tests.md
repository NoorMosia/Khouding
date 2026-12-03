# Hidden tests, cs07-step-5

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1\nAlice\n180` | `Alice: 3:00\n1. Alice - 3:00\nGap: 0:00\n` | single runner gap is 0 |
| t2 | `2\nAlice\n180\nBob\n205` | `Alice: 3:00\nBob: 3:25\n1. Alice - 3:00\n2. Bob - 3:25\nGap: 0:25\n` | gap is 25 seconds |
| t3 | `3\nAlice\n180\nBob\n205\nCarol\n173` | `Alice: 3:00\nBob: 3:25\nCarol: 2:53\n1. Carol - 2:53\n2. Alice - 3:00\n3. Bob - 3:25\nGap: 0:32\n` | three runners gap 32 seconds |
| t4 | `5\nAlice\n180\nBob\n205\nCarol\n173\nDan\n310\nEve\n198` | `Alice: 3:00\nBob: 3:25\nCarol: 2:53\nDan: 5:10\nEve: 3:18\n1. Carol - 2:53\n2. Alice - 3:00\n3. Eve - 3:18\n4. Bob - 3:25\n5. Dan - 5:10\nGap: 2:17\n` | five runners large gap |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
