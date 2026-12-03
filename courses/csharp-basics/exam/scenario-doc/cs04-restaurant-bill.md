# Restaurant Bill

## What this is about
A table at a restaurant orders several dishes. Each dish has a name and a price in cents. The program builds a bill: it lists each dish, computes the subtotal, adds a service charge, and splits the total evenly between the diners.

## How it works
- Subtotal = sum of all dish prices.
- Service charge = subtotal * 15 / 100 (integer division, round down).
- Total = subtotal + service charge.
- Split per person = total / number of diners, rounded up to the nearest cent.
  - Use ceiling division: split = (total + diners - 1) / diners (integer arithmetic).
- All amounts are in whole cents.

## Example

Inputs:
```
3
Pasta
850
Salad
420
Juice
300
3
```

Expected output (Step 5 full bill):
```
Pasta: 850
Salad: 420
Juice: 300
Subtotal: 1570
Service charge: 235
Total: 1805
Per person: 602
```

---

## Steps

### Step 1: Read one dish and print its price

Read one dish name and its price. Print a formatted line.

Input format (2 lines):
```
<dish name>
<price in cents>
```

Output format:
```
<dish name>: <price>
```

Example input:
```
Pasta
850
```

Example output:
```
Pasta: 850
```

---

### Step 2: Read multiple dishes and print each with a running total

Extend step 1. First read the number of dishes. Then read each dish (name, price) and print its line. After each dish, also print the running total so far.

Input format:
```
<number of dishes>
<dish name>
<price in cents>
... (repeated)
```

Output format per dish:
```
<dish name>: <price>
Running total: <running total>
```

Example input:
```
2
Pasta
850
Salad
420
```

Example output:
```
Pasta: 850
Running total: 850
Salad: 420
Running total: 1270
```

---

### Step 3: Compute and print the subtotal

Extend step 2. Remove the running total lines. After all dish lines, print the subtotal only.

Subtotal = sum of all dish prices.

Output after all dish lines:
```
Subtotal: <subtotal>
```

Example:
```
Pasta: 850
Salad: 420
Juice: 300
Subtotal: 1570
```

---

### Step 4: Add the service charge and print the total

Extend step 3. After the subtotal line, compute and print the service charge and total.

Service charge = subtotal * 15 / 100 (integer division).
Total = subtotal + service charge.

Output:
```
Service charge: <service charge>
Total: <total>
```

Example:
```
Subtotal: 1570
Service charge: 235
Total: 1805
```

---

### Step 5: Read number of diners and print the split

Extend step 4. After the dish count input, read the number of diners as the last input. After printing the total, print the amount each person owes.

Split = ceiling division: (total + diners - 1) / diners.

Output:
```
Per person: <split>
```

Full example input:
```
3
Pasta
850
Salad
420
Juice
300
3
```

Full example output:
```
Pasta: 850
Salad: 420
Juice: 300
Subtotal: 1570
Service charge: 235
Total: 1805
Per person: 602
```
