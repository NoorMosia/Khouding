# Race Results

## What this is about
Runners complete a race and their finish times are recorded in seconds. The program formats each time as minutes and seconds, ranks the runners from fastest to slowest, identifies the winner, and reports the gap between first and last place.

## How it works
- Formatted time: minutes = time / 60 (integer division), seconds = time % 60. Print as `mm:ss` with two digits for seconds (pad with a leading zero if seconds < 10).
- Rank runners by finish time, shortest time first.
- If two runners have the same time, the one entered first ranks higher.
- Gap = slowest time - fastest time (in seconds).

## Example

Inputs:
```
3
Alice
312
Bob
287
Carol
301
```

Expected output (Step 5 full report):
```
Alice: 5:12
Bob: 4:47
Carol: 5:01
1. Bob (4:47)
2. Carol (5:01)
3. Alice (5:12)
Winner: Bob (4:47)
Gap: 25 seconds
```

---

## Steps

### Step 1: Read one runner and print their formatted time

Read one runner's name and finish time in seconds. Print the name and time in `m:ss` format (minutes, colon, two-digit seconds).

Input format (2 lines):
```
<name>
<time in seconds>
```

Output format:
```
<name>: <m>:<ss>
```

Seconds are always two digits (pad with 0 if needed).

Example input:
```
Alice
312
```

Example output:
```
Alice: 5:12
```

Example with single-digit seconds (305 seconds = 5 minutes 5 seconds):
```
Alice: 5:05
```

---

### Step 2: Read multiple runners and print each formatted

Extend step 1. First read the number of runners. Then read each runner (name, time) and print their formatted line.

Input format:
```
<number of runners>
<name>
<time in seconds>
... (repeated)
```

Output format: one formatted line per runner.

Example input:
```
3
Alice
312
Bob
287
Carol
301
```

Example output:
```
Alice: 5:12
Bob: 4:47
Carol: 5:01
```

---

### Step 3: Find and print the winner

Extend step 2. After all runner lines, find the runner with the lowest time and print the winner.

If two runners tie, use the one entered first.

Output format:
```
Winner: <name> (<m>:<ss>)
```

Example:
```
Winner: Bob (4:47)
```

---

### Step 4: Rank all runners and print the ranked list

Extend step 3. Before the winner line, print all runners ranked from fastest to slowest.

Output format per rank:
```
<rank>. <name> (<m>:<ss>)
```

Ranks start at 1. If two runners have the same time, the one entered first gets the lower rank number.

Example:
```
1. Bob (4:47)
2. Carol (5:01)
3. Alice (5:12)
Winner: Bob (4:47)
```

---

### Step 5: Print the gap between fastest and slowest

Extend step 4. After the winner line, print the gap in seconds between the fastest and slowest runner.

Gap = slowest time - fastest time.

Output format:
```
Gap: <gap> seconds
```

Full example input:
```
3
Alice
312
Bob
287
Carol
301
```

Full example output:
```
Alice: 5:12
Bob: 4:47
Carol: 5:01
1. Bob (4:47)
2. Carol (5:01)
3. Alice (5:12)
Winner: Bob (4:47)
Gap: 25 seconds
```
