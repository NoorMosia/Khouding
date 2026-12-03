# Hidden tests, cs07-step-3

> GENERATED human mirror. Expected values produced by running the reference
> solution (the oracle), never hand-typed. Regenerate: `node kh.mjs gen`.
> Multiple varied inputs incl. edge cases → a hardcoded literal cannot pass all of them.

| # | stdin | expected stdout | why |
|---|-------|-----------------|-----|
| t1 | `1\nAlice\n180` | `Alice: 3:00\nWinner: Alice (3:00)\n` | single runner wins by default |
| t2 | `2\nAlice\n180\nBob\n205` | `Alice: 3:00\nBob: 3:25\nWinner: Alice (3:00)\n` | clear winner |
| t3 | `3\nAlice\n180\nBob\n205\nCarol\n173` | `Alice: 3:00\nBob: 3:25\nCarol: 2:53\nWinner: Carol (2:53)\n` | winner is not first in list |
| t4 | `4\nAlice\n180\nBob\n205\nCarol\n173\nDan\n310` | `Alice: 3:00\nBob: 3:25\nCarol: 2:53\nDan: 5:10\nWinner: Carol (2:53)\n` | four runners winner in middle |

Pass condition: stdout matches expected exactly (CRLF→LF normalized) for **all** cases.
