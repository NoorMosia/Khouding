# Library Fines

## What this is about
A library charges a fine for every day a book is returned late. Each loan record has a book title and the number of days it is overdue (a positive number means overdue, zero or negative means on time or early). The program computes the fine for each book and a total.

## How it works
- Fine per book = days overdue * 5 cents. Only applies when days overdue > 0.
- If days overdue <= 0, the fine is 0.
- Maximum fine per book = 500 cents. If the calculated fine exceeds 500, cap it at 500.
- Total fine = sum of all individual (capped) fines.
- A book is "overdue" if days overdue > 0, otherwise it is "on time".

## Example

Inputs:
```
3
Dune
12
Hobbit
0
Shogun
150
```

Expected output (Step 5 summary):
```
Dune: 60 cents (12 days overdue)
Hobbit: 0 cents (on time)
Shogun: 500 cents (150 days overdue, capped)
Books returned: 3
Books overdue: 2
Total fines: 560 cents
```

---

## Steps

### Step 1: Read one book and print its fine

Read one book title and the number of days it is overdue. Compute the fine. Print the fine line.

Fine = days overdue * 5 (if days overdue > 0, otherwise 0). No cap yet.

Input format (2 lines):
```
<book title>
<days overdue>
```

Output format:
```
<book title>: <fine> cents (<days overdue> days overdue)
```

If days overdue <= 0, print:
```
<book title>: 0 cents (on time)
```

Example input:
```
Dune
12
```

Example output:
```
Dune: 60 cents (12 days overdue)
```

---

### Step 2: Read multiple books and print each fine

Extend step 1. First read the number of books. Then read each book (title, days overdue) and print its fine line.

Input format:
```
<number of books>
<book title>
<days overdue>
... (repeated)
```

Output format: one line per book, same as step 1 (no cap yet).

Example input:
```
2
Dune
12
Hobbit
0
```

Example output:
```
Dune: 60 cents (12 days overdue)
Hobbit: 0 cents (on time)
```

---

### Step 3: Compute and print the total fine

Extend step 2. After all book lines, print the total fine.

Total fine = sum of all individual fines (no cap yet).

Output:
```
Total fines: <total> cents
```

Example:
```
Dune: 60 cents (12 days overdue)
Hobbit: 0 cents (on time)
Total fines: 60 cents
```

---

### Step 4: Apply the per-book cap of 500 cents

Extend step 3. Apply the cap: if a book's fine exceeds 500 cents, set it to 500 and add "(capped)" to its output line.

Updated output format for a capped book:
```
<book title>: 500 cents (<days overdue> days overdue, capped)
```

Non-capped and on-time books print the same as before.

The total fine uses the capped values.

Example (150 days overdue = 750 cents raw, capped to 500):
```
Shogun: 500 cents (150 days overdue, capped)
```

---

### Step 5: Print the full summary

Extend step 4. After all book lines and before the total, print:
- How many books were returned (all books count here, overdue or not).
- How many books were overdue (days overdue > 0).

Then print the total fine (using capped values).

Output format:
```
Books returned: <count>
Books overdue: <count>
Total fines: <total> cents
```

Full example input:
```
3
Dune
12
Hobbit
0
Shogun
150
```

Full example output:
```
Dune: 60 cents (12 days overdue)
Hobbit: 0 cents (on time)
Shogun: 500 cents (150 days overdue, capped)
Books returned: 3
Books overdue: 2
Total fines: 560 cents
```
