# Hidden tests, cs03-step-3

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Lions\nEagles\n0` | `Lions vs Eagles\nScore: Lions 0 - 0 Eagles\n` | no goals score 0-0 |
| t2 | `Lions\nEagles\n1\nA\nCosta\n23` | `Lions vs Eagles\n23' Costa (Lions)\nScore: Lions 1 - 0 Eagles\n` | one goal score 1-0 |
| t3 | `Lions\nEagles\n3\nA\nCosta\n23\nB\nRao\n55\nA\nNkosi\n78` | `Lions vs Eagles\n23' Costa (Lions)\n55' Rao (Eagles)\n78' Nkosi (Lions)\nScore: Lions 2 - 1 Eagles\n` | three goals score 2-1 |
| t4 | `Lions\nEagles\n4\nB\nRao\n10\nB\nRao\n34\nA\nCosta\n67\nB\nMuller\n89` | `Lions vs Eagles\n10' Rao (Eagles)\n34' Rao (Eagles)\n67' Costa (Lions)\n89' Muller (Eagles)\nScore: Lions 1 - 3 Eagles\n` | four goals score 1-3 |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
