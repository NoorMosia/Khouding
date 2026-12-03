# Student Gradebook

## What this is about
A teacher records marks for a student across several subjects. Each subject has a name and a mark out of 100. The program computes the student's average mark, decides whether they pass or fail, and identifies the highest and lowest scoring subjects.

## How it works
- Average = sum of all marks / number of subjects (integer division, round down).
- Pass if average >= 50, otherwise fail.
- Highest mark = the subject with the largest mark. If two subjects share the highest mark, print the first one read.
- Lowest mark = the subject with the smallest mark. If two subjects share the lowest mark, print the first one read.

## Example

Inputs:
```
3
Maths
72
English
45
Science
60
```

Expected output (Step 5 full report):
```
Maths: 72
English: 45
Science: 60
Average: 59
Result: Pass
Highest: Maths (72)
Lowest: English (45)
```

---

## Steps

### Step 1: Read one subject and print its line

Read one subject name and its mark. Print a formatted line.

Input format (2 lines):
```
<subject name>
<mark>
```

Output format:
```
<subject name>: <mark>
```

Example input:
```
Maths
72
```

Example output:
```
Maths: 72
```

---

### Step 2: Read multiple subjects and print each line

Extend step 1. First read the number of subjects. Then read each subject (name, mark) and print its line, as in step 1.

Input format:
```
<number of subjects>
<subject name>
<mark>
... (repeated for each subject)
```

Output format: one line per subject.

Example input:
```
3
Maths
72
English
45
Science
60
```

Example output:
```
Maths: 72
English: 45
Science: 60
```

---

### Step 3: Compute and print the average

Extend step 2. After all subject lines, print the average mark.

Average = sum of marks / number of subjects (integer division).

Add this line:
```
Average: <average>
```

Example (continuing step 2 example):
```
Maths: 72
English: 45
Science: 60
Average: 59
```

---

### Step 4: Print the pass/fail result

Extend step 3. After the average line, print whether the student passes or fails.

Rule: if average >= 50, print `Result: Pass`. Otherwise print `Result: Fail`.

Example:
```
Average: 59
Result: Pass
```

Example (failing case, average 40):
```
Average: 40
Result: Fail
```

---

### Step 5: Print highest and lowest subject

Extend step 4. After the result line, print the subject with the highest mark and the subject with the lowest mark.

If two subjects share the same extreme mark, use the first one read.

Output format:
```
Highest: <subject name> (<mark>)
Lowest: <subject name> (<mark>)
```

Full example output:
```
Maths: 72
English: 45
Science: 60
Average: 59
Result: Pass
Highest: Maths (72)
Lowest: English (45)
```
