# Electricity Bill

## What this is about
A household is charged for electricity based on how many units they use in a month. The charge rate increases in tiers: cheap for the first units, more expensive for the next, and highest for heavy usage. The program computes the bill, compares months, and reports annual usage.

## How it works
Pricing tiers (applied in order, units consumed fill each tier before spilling into the next):
- Tier 1: first 100 units at 10 cents each.
- Tier 2: next 200 units (units 101 to 300) at 15 cents each.
- Tier 3: any units above 300 at 25 cents each.

Total bill = sum of costs across all tiers that apply.

All amounts are whole cents. No floating-point arithmetic.

## Example

Usage: 350 units
- Tier 1: 100 units * 10 = 1000 cents
- Tier 2: 200 units * 15 = 3000 cents
- Tier 3: 50 units * 25 = 1250 cents
- Total: 5250 cents

---

## Steps

### Step 1: Read units and print which tier bands apply

Read the number of units consumed. For each tier that has any units in it, print how many units fall in that tier.

Input format (1 line):
```
<units consumed>
```

Output format: one line per tier that has units. Skip tiers with 0 units.

```
Tier 1: <units> units
Tier 2: <units> units
Tier 3: <units> units
```

Example input:
```
350
```

Example output:
```
Tier 1: 100 units
Tier 2: 200 units
Tier 3: 50 units
```

Example input (80 units, only tier 1):
```
80
```

Example output:
```
Tier 1: 80 units
```

---

### Step 2: Compute cost per tier and print breakdown

Extend step 1. For each tier that has units, also print the cost for that tier.

Output format per tier:
```
Tier 1: <units> units x 10 = <cost> cents
Tier 2: <units> units x 15 = <cost> cents
Tier 3: <units> units x 25 = <cost> cents
```

Skip any tier with 0 units.

Example input:
```
350
```

Example output:
```
Tier 1: 100 units x 10 = 1000 cents
Tier 2: 200 units x 15 = 3000 cents
Tier 3: 50 units x 25 = 1250 cents
```

---

### Step 3: Compute and print the total bill

Extend step 2. After the tier breakdown, print the total bill.

Total = sum of all tier costs.

Output:
```
Total: <total> cents
```

Example:
```
Tier 1: 100 units x 10 = 1000 cents
Tier 2: 200 units x 15 = 3000 cents
Tier 3: 50 units x 25 = 1250 cents
Total: 5250 cents
```

---

### Step 4: Read previous month's usage and print the change

Extend step 3. After the current month's usage, read the previous month's usage. After the total, print whether usage went up or down and by how many units.

Input format (2 lines):
```
<current month units>
<previous month units>
```

Rules:
- If current > previous: `Usage up by <difference> units`
- If current < previous: `Usage down by <difference> units`
- If equal: `Usage unchanged`

Output format:
```
Usage up by <difference> units
```
or
```
Usage down by <difference> units
```
or
```
Usage unchanged
```

Example input:
```
350
300
```

Output after the total:
```
Usage up by 50 units
```

---

### Step 5: Read 12 months of usage, print highest month and annual total

Replace the previous month input with 12 months of usage. Read 12 values, one per line. For each month, compute its bill using the same tier rules. Then print the month number with the highest usage and the annual total bill.

If two months have the same highest usage, print the first one.

Input format (12 lines):
```
<month 1 units>
<month 2 units>
...
<month 12 units>
```

Output format:
```
Highest usage: month <n> (<units> units)
Annual total: <total> cents
```

Example input (abbreviated to show the pattern):
```
200
180
220
300
350
410
390
370
280
240
210
190
```

Expected output:
```
Highest usage: month 6 (410 units)
Annual total: 47300 cents
```

Workings for the annual total (each month computed with tier rules):
- 200 units: 1000 + 1500 = 2500
- 180 units: 1000 + 1200 = 2200
- 220 units: 1000 + 1800 = 2800
- 300 units: 1000 + 3000 = 4000
- 350 units: 1000 + 3000 + 1250 = 5250
- 410 units: 1000 + 3000 + 2750 = 6750
- 390 units: 1000 + 3000 + 2250 = 6250
- 370 units: 1000 + 3000 + 1750 = 5750
- 280 units: 1000 + 2700 = 3700
- 240 units: 1000 + 2100 = 3100
- 210 units: 1000 + 1650 = 2650
- 190 units: 1000 + 1350 = 2350

Sum: 2500 + 2200 + 2800 + 4000 + 5250 + 6750 + 6250 + 5750 + 3700 + 3100 + 2650 + 2350 = 47300 cents
