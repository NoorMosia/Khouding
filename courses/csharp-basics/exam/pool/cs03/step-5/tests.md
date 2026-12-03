# Hidden tests, cs03-step-5

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Lions\nEagles\n0` | `Lions vs Eagles\nScore: Lions 0 - 0 Eagles\nTop scorer: none\nResult: Draw\n` | no goals draw |
| t2 | `Lions\nEagles\n3\nA\nCosta\n23\nB\nRao\n55\nA\nNkosi\n78` | `Lions vs Eagles\n23' Costa (Lions)\n55' Rao (Eagles)\n78' Nkosi (Lions)\nScore: Lions 2 - 1 Eagles\nTop scorer: Costa (1)\nResult: Lions wins\n` | team A wins 2-1 |
| t3 | `Lions\nEagles\n4\nB\nRao\n10\nB\nRao\n34\nA\nCosta\n67\nB\nMuller\n89` | `Lions vs Eagles\n10' Rao (Eagles)\n34' Rao (Eagles)\n67' Costa (Lions)\n89' Muller (Eagles)\nScore: Lions 1 - 3 Eagles\nTop scorer: Rao (2)\nResult: Eagles wins\n` | team B wins 1-3 |
| t4 | `Lions\nEagles\n2\nA\nCosta\n30\nB\nRao\n75` | `Lions vs Eagles\n30' Costa (Lions)\n75' Rao (Eagles)\nScore: Lions 1 - 1 Eagles\nTop scorer: Costa (1)\nResult: Draw\n` | one goal each draw |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
