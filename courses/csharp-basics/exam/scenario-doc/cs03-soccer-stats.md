# Soccer Match Stats

## What this is about
A soccer match has two teams. After the match, goals are recorded one by one, each with the name of the scorer and the minute the goal was scored. The program produces a match report showing the final score, each goal event, the top scorer, and a summary.

## How it works
- Teams are called Team A and Team B.
- Goals are entered as a list. Each goal entry names which team scored, who scored, and in what minute.
- Final score for each team = count of that team's goals from the goal list.
- Top scorer = the player with the most goals. If two players share the top, print the one who appears first in the input.
- Match result: print "Team A wins", "Team B wins", or "Draw" based on the goal counts.

## Example

Inputs:
```
Lions
Eagles
4
A
Costa
23
A
Muller
41
B
Rao
55
A
Costa
78
```

Expected output (Step 5 full report):
```
Lions vs Eagles
23' Costa (Lions)
41' Muller (Lions)
55' Rao (Eagles)
78' Costa (Lions)
Score: Lions 3 - 1 Eagles
Top scorer: Costa (2)
Result: Lions wins
```

---

## Steps

### Step 1: Read team names and print the match header

Read the two team names. Print the match header line.

Input format (2 lines):
```
<team A name>
<team B name>
```

Output format:
```
<team A name> vs <team B name>
```

Example input:
```
Lions
Eagles
```

Example output:
```
Lions vs Eagles
```

---

### Step 2: Read goal events and print each one

Extend step 1. After the team names, read the number of goals. Then read each goal: which team scored (A or B), the scorer's name, and the minute. Print each goal on its own line.

Input format:
```
<team A name>
<team B name>
<number of goals>
<team (A or B)>
<scorer name>
<minute>
... (repeated for each goal)
```

Output format per goal:
```
<minute>' <scorer name> (<team name>)
```

Use the full team name, not A or B, in the output.

Example input:
```
Lions
Eagles
2
A
Costa
23
B
Rao
55
```

Example output:
```
Lions vs Eagles
23' Costa (Lions)
55' Rao (Eagles)
```

---

### Step 3: Compute and print the final score

Extend step 2. After all goal lines, count how many goals each team scored from the goal list. Print the score line.

Output format:
```
Score: <team A name> <team A goals> - <team B goals> <team B name>
```

Example:
```
Score: Lions 1 - 1 Eagles
```

---

### Step 4: Find and print the top scorer

Extend step 3. After the score line, find the player with the most goals. If two players tie, use the one who appeared first in the input.

Output format:
```
Top scorer: <name> (<goals>)
```

Example:
```
Top scorer: Costa (2)
```

---

### Step 5: Print the match result

Extend step 4. After the top scorer line, print the match result based on the goal counts.

Rules:
- If team A goals > team B goals: `<team A name> wins`
- If team B goals > team A goals: `<team B name> wins`
- If equal: `Draw`

Output format:
```
Result: <outcome>
```

Full example output:
```
Lions vs Eagles
23' Costa (Lions)
41' Muller (Lions)
55' Rao (Eagles)
78' Costa (Lions)
Score: Lions 3 - 1 Eagles
Top scorer: Costa (2)
Result: Lions wins
```
