# Savings Calculator

## What this is about
A person deposits a fixed amount into a savings account every month. At the end of the saving period, the bank pays simple interest on the total saved. The program tracks monthly progress, computes interest, and tells the person how long it will take to reach a savings goal.

## How it works
- Simple interest (not compound): interest is calculated once on the final total, not month by month.
- Interest = total saved * annual rate / 100 (integer division, applied once at the end).
- Final balance = total saved + interest.
- Months to goal: find the smallest number of months N such that (monthly deposit * N) >= goal. No interest is applied for the goal calculation.
- All amounts are whole numbers (cents or units, as given).

## Example

Inputs (Step 5):
```
200
6
5
1500
```

(Monthly deposit: 200, months: 6, annual rate: 5%, savings goal: 1500)

Expected output (Step 5 full output):
```
Month 1: +200, total 200
Month 2: +200, total 400
Month 3: +200, total 600
Month 4: +200, total 800
Month 5: +200, total 1000
Month 6: +200, total 1200
Interest: 60
Final balance: 1260
Months to goal: 8
```

---

## Steps

### Step 1: Read deposit and months, print total saved (no interest)

Read the monthly deposit and the number of months. Compute and print the total saved. No interest yet.

Total saved = monthly deposit * months.

Input format (2 lines):
```
<monthly deposit>
<number of months>
```

Output format:
```
Total saved: <total saved>
```

Example input:
```
200
6
```

Example output:
```
Total saved: 1200
```

---

### Step 2: Read interest rate, compute and print interest and final balance

Extend step 1. Read the annual interest rate as a whole number (percent). Compute simple interest on the total saved and print the interest and final balance.

Interest = total saved * annual rate / 100 (integer division).
Final balance = total saved + interest.

Input format (3 lines):
```
<monthly deposit>
<number of months>
<annual rate>
```

Output format (after total saved):
```
Total saved: <total saved>
Interest: <interest>
Final balance: <final balance>
```

Example input:
```
200
6
5
```

Example output:
```
Total saved: 1200
Interest: 60
Final balance: 1260
```

---

### Step 3: Print monthly breakdown

Extend step 2. Before the totals, print one line per month showing the month number, the deposit, and the running total after that month.

Output format per month:
```
Month <n>: +<deposit>, total <running total>
```

The totals lines appear after all monthly lines.

Example output:
```
Month 1: +200, total 200
Month 2: +200, total 400
Month 3: +200, total 600
Month 4: +200, total 800
Month 5: +200, total 1000
Month 6: +200, total 1200
Total saved: 1200
Interest: 60
Final balance: 1260
```

---

### Step 4: Move interest to the final month line

Extend step 3. Remove the separate "Total saved" and "Interest" lines. Instead, add the interest to the last month's line, and print the final balance on that line.

Updated last month format:
```
Month <n>: +<deposit>, total <running total> + interest <interest> = <final balance>
```

All earlier month lines stay the same.

Example output:
```
Month 1: +200, total 200
Month 2: +200, total 400
Month 3: +200, total 600
Month 4: +200, total 800
Month 5: +200, total 1000
Month 6: +200, total 1200 + interest 60 = 1260
```

---

### Step 5: Print months to reach a savings goal

Extend step 4. Read one more input at the end: the savings goal. After all monthly lines, print how many months it takes to reach the goal using only deposits (no interest).

Months to goal = smallest N such that monthly deposit * N >= goal.

Output format (after all monthly lines):
```
Months to goal: <N>
```

Full example input:
```
200
6
5
1500
```

Full example output:
```
Month 1: +200, total 200
Month 2: +200, total 400
Month 3: +200, total 600
Month 4: +200, total 800
Month 5: +200, total 1000
Month 6: +200, total 1200 + interest 60 = 1260
Months to goal: 8
```
