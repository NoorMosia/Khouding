# Hidden tests, cs03-step-1

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Lions\nEagles` | `Lions vs Eagles\n` | normal team names |
| t2 | `Real Madrid\nBarcelona` | `Real Madrid vs Barcelona\n` | multi-word team names |
| t3 | `Ajax\nPSV` | `Ajax vs PSV\n` | short abbreviation names |
| t4 | `City\nUnited` | `City vs United\n` | common nickname names |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
