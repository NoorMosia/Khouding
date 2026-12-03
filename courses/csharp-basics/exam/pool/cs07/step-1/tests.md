# Hidden tests, cs07-step-1

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Alice\n180` | `Alice: 3:00\n` | exactly three minutes |
| t2 | `Bob\n45` | `Bob: 0:45\n` | under one minute single digit seconds need padding |
| t3 | `Carol\n3661` | `Carol: 61:01\n` | over one hour |
| t4 | `Dan\n0` | `Dan: 0:00\n` | edge zero seconds |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
