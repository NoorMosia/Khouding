# Recipe Scaler

## What this is about
A recipe lists ingredients with amounts and units, written for a specific number of servings. If you want to cook for more or fewer people, each ingredient amount must be scaled. The program adjusts every ingredient and flags any that round down to zero.

## How it works
- Scale factor is applied using integer arithmetic only: scaled amount = (original amount * desired servings) / base servings (integer division, round down).
- If the scaled amount rounds down to 0 and the original amount was greater than 0, flag the ingredient with "(rounds to zero)".
- No floating-point arithmetic anywhere.

## Example

Inputs (Step 5):
```
4
3
Flour
300
grams
Eggs
2
whole
Butter
50
grams
Salt
1
pinch
```

(Base servings: 4, desired servings: 3)

Expected output (Step 5 full output):
```
Scaled recipe (3 servings from base of 4):
Flour: 225 grams
Eggs: 1 whole
Butter: 37 grams
Salt: 0 pinch (rounds to zero)
```

---

## Steps

### Step 1: Read one ingredient and print it

Read one ingredient: name, amount (whole number), and unit. Print the ingredient line.

Input format (3 lines):
```
<name>
<amount>
<unit>
```

Output format:
```
<name>: <amount> <unit>
```

Example input:
```
Flour
300
grams
```

Example output:
```
Flour: 300 grams
```

---

### Step 2: Read servings and compute the scaled amount

Extend step 1. Before reading the ingredient, read the base servings and desired servings. Compute the scaled amount for the ingredient.

Scaled amount = (amount * desired servings) / base servings (integer division).

Input format:
```
<base servings>
<desired servings>
<name>
<amount>
<unit>
```

Output format (scaled):
```
<name>: <scaled amount> <unit>
```

Example input:
```
4
3
Flour
300
grams
```

Example output:
```
Flour: 225 grams
```

---

### Step 3: Read multiple ingredients and print each scaled

Extend step 2. After the two servings values, read the number of ingredients. Then read each ingredient and print its scaled line.

Input format:
```
<base servings>
<desired servings>
<number of ingredients>
<name>
<amount>
<unit>
... (repeated)
```

Output format: one scaled line per ingredient.

Example input:
```
4
3
2
Flour
300
grams
Eggs
2
whole
```

Example output:
```
Flour: 225 grams
Eggs: 1 whole
```

---

### Step 4: Flag ingredients that scale to zero

Extend step 3. After scaling each ingredient, check if the scaled amount is 0 but the original amount was > 0. If so, add "(rounds to zero)" to that ingredient's line.

Output format for a flagged ingredient:
```
<name>: 0 <unit> (rounds to zero)
```

Example (1 pinch scaled from 4 to 3 servings = 0):
```
Salt: 0 pinch (rounds to zero)
```

Non-flagged ingredients print the same as before.

---

### Step 5: Print the full scaled recipe with a header

Extend step 4. Before all ingredient lines, print a header showing the desired servings and the base servings.

Header format:
```
Scaled recipe (<desired> servings from base of <base>):
```

Full example input:
```
4
3
4
Flour
300
grams
Eggs
2
whole
Butter
50
grams
Salt
1
pinch
```

Full example output:
```
Scaled recipe (3 servings from base of 4):
Flour: 225 grams
Eggs: 1 whole
Butter: 37 grams
Salt: 0 pinch (rounds to zero)
```
