# Shopping Cart

## What this is about
A customer shops online and adds items to a cart. Each item has a name, a unit price in cents, and a quantity. The program builds a receipt showing each item, a subtotal, any discount, and the final total.

## How it works
- Price per line = unit price × quantity.
- Subtotal = sum of all line prices.
- If subtotal > 1000 cents, apply a 10% discount: discount = subtotal / 10 (integer division).
- Total = subtotal - discount.
- All amounts are in whole cents. No floating-point arithmetic.

## Example

Inputs:
```
Apple juice
150
3
Bread
200
2
Cheese
600
1
```

Expected output (Step 5 full receipt):
```
Apple juice: 3 x 150 = 450
Bread: 2 x 200 = 400
Cheese: 1 x 600 = 600
Subtotal: 1450
Discount: 145
Total: 1305
```

---

## Steps

### Step 1: Read one item and print its line total

Read one item from the console. Print the line total.

Input format (3 lines):
```
<name>
<unit price in cents>
<quantity>
```

Output format:
```
<name>: <quantity> x <unit price> = <line total>
```

Example input:
```
Bread
200
2
```

Example output:
```
Bread: 2 x 200 = 400
```

---

### Step 2: Read multiple items and print each line

Extend step 1. First read the number of items. Then read each item (name, unit price, quantity) and print its line, as in step 1.

Input format:
```
<number of items>
<name>
<unit price in cents>
<quantity>
... (repeated for each item)
```

Output format: one line per item, same format as step 1.

Example input:
```
2
Bread
200
2
Cheese
600
1
```

Example output:
```
Bread: 2 x 200 = 400
Cheese: 1 x 600 = 600
```

---

### Step 3: Compute and print the subtotal

Extend step 2. After printing all item lines, print the subtotal.

Subtotal = sum of all line totals.

Add this line after all item lines:
```
Subtotal: <subtotal>
```

Example (continuing the step 2 example):
```
Bread: 2 x 200 = 400
Cheese: 1 x 600 = 600
Subtotal: 1000
```

---

### Step 4: Apply the discount and print it

Extend step 3. After the subtotal line, check if a discount applies.

Rule: if subtotal > 1000, discount = subtotal / 10 (integer division, round down).

If a discount applies, print:
```
Discount: <discount>
```

If no discount applies, print nothing extra.

Always print the total last:
```
Total: <total>
```

Total = subtotal - discount (or subtotal if no discount).

Example with discount (subtotal 1450):
```
Subtotal: 1450
Discount: 145
Total: 1305
```

Example without discount (subtotal 1000):
```
Subtotal: 1000
Total: 1000
```

---

### Step 5: Print the full formatted receipt

Extend step 4. The output must now include all item lines, the subtotal, the discount line (only if applicable), and the total. No other changes to the logic.

Full example input:
```
3
Apple juice
150
3
Bread
200
2
Cheese
600
1
```

Full example output:
```
Apple juice: 3 x 150 = 450
Bread: 2 x 200 = 400
Cheese: 1 x 600 = 600
Subtotal: 1450
Discount: 145
Total: 1305
```
