# Hidden tests, cs03-step-4

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Lions\nEagles\n0` | `Lions vs Eagles\nScore: Lions 0 - 0 Eagles\nTop scorer: none\n` | no goals top scorer is none |
| t2 | `Lions\nEagles\n1\nA\nCosta\n23` | `Lions vs Eagles\n23' Costa (Lions)\nScore: Lions 1 - 0 Eagles\nTop scorer: Costa (1)\n` | one goal one scorer |
| t3 | `Lions\nEagles\n3\nA\nCosta\n23\nB\nRao\n55\nA\nCosta\n78` | `Lions vs Eagles\n23' Costa (Lions)\n55' Rao (Eagles)\n78' Costa (Lions)\nScore: Lions 2 - 1 Eagles\nTop scorer: Costa (2)\n` | clear top scorer with two goals |
| t4 | `Lions\nEagles\n4\nA\nCosta\n23\nB\nRao\n34\nA\nNkosi\n67\nB\nRao\n89` | `Lions vs Eagles\n23' Costa (Lions)\n34' Rao (Eagles)\n67' Nkosi (Lions)\n89' Rao (Eagles)\nScore: Lions 2 - 2 Eagles\nTop scorer: Rao (2)\n` | tie at two goals each first occurrence Costa wins |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
