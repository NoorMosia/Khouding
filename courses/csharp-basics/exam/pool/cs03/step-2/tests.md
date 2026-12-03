# Hidden tests, cs03-step-2

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `Lions\nEagles\n0` | `Lions vs Eagles\n` | no goals only header |
| t2 | `Lions\nEagles\n1\nA\nCosta\n23` | `Lions vs Eagles\n23' Costa (Lions)\n` | single goal for team A |
| t3 | `Lions\nEagles\n3\nA\nCosta\n23\nB\nRao\n55\nA\nNkosi\n78` | `Lions vs Eagles\n23' Costa (Lions)\n55' Rao (Eagles)\n78' Nkosi (Lions)\n` | three goals for both teams |
| t4 | `Lions\nEagles\n4\nB\nRao\n10\nB\nRao\n34\nA\nCosta\n67\nB\nMuller\n89` | `Lions vs Eagles\n10' Rao (Eagles)\n34' Rao (Eagles)\n67' Costa (Lions)\n89' Muller (Eagles)\n` | four goals uneven distribution |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
