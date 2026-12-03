# khouding — Build Phase 4 Brief

> Phase 3 (progress, drafts, section titles) and the post-Phase-3 polish sprint are complete.
> This brief covers the course exam, certificates, analytics, and deploy.

---

## Read these first

1. `tasks/70-architecture.md` — §5 (content schema), §6 (data model), §7b (auth decisions)
2. `BUILD-PHASE-3.md` — full context on what Phase 3 built
3. `conventions/10-secrets-and-config.md` — secrets handling

---

## What is already built (do not rebuild)

- Chapter tests: draw from pool, attempt stored in `ChapterTestAttempts`, pass/fail recorded
- Chapter unlock: map lights up on pass, side panel reveals city + fact
- Progress tracking: reading, quiz, problems solved — all persisted
- Section nav: lit dots, resume label, progress counts
- Full student flow: reading → quiz → problems → chapter test → map unlock

---

## Phase 4 tasks

### 1. Course exam (highest priority)

#### Content structure

```
courses/csharp-basics/exam/          — course-level, NOT inside any chapter
  exam.yaml                          — source of truth (see schema below)
  scenario-doc/
    cs01-shopping-cart.md            — full scenario document shown during exam
    cs02-student-gradebook.md
    cs03-soccer-stats.md
    cs04-restaurant-bill.md
    cs05-library-fines.md
    cs06-savings-calculator.md
    cs07-race-results.md
    cs08-recipe-scaler.md
    cs09-electricity-bill.md
  pool/
    cs01/
      step-1/                        — ordinary problem folder
      step-2/
      step-3/
      step-4/
      step-5/
    cs02/
      ...
```

#### Unlock condition

The exam is locked until all 9 chapter tests are passed (all regions lit).
It is shown on the course map as a greyed-out element until that condition is met.
Once unlocked it becomes clickable and routes to the exam screen.

#### `exam.yaml` schema

```yaml
id: csharp-basics/9.E
kind: course-exam
title: "C# Basics — Final Exam"
draw: 3                    # case studies per attempt
pass: 3                    # must pass all drawn case studies (100%)
step_pass: 5               # must pass all steps in each case study (100%)
max_attempts: 3            # after 3 failed attempts, remediation required
window_hours: 48           # time per attempt
shuffle: true              # shuffle which case studies are drawn
pool:
  - id: cs01-shop
    title: "The Shop"
    sections_tested:        # sections this case study covers (for remediation mapping)
      - 2.1-reading-input
      - 2.2-converting-to-numbers
      - 3.2-division-and-integer-division
      - 4.2-the-if-statement
    steps: [step-1, step-2, step-3, step-4, step-5]
  - id: cs02-bank
    ...
```

#### Exam rules

- **No forfeit mechanic.** This is a certification exam. No peeking at solutions.
- **100% pass required.** All steps in all drawn case studies must pass.
- **3 attempts, then remediation.** After 3 failed attempts, the exam locks until remediation is complete.
- **Fresh draw per attempt.** Each attempt draws 3 different case studies from the pool (no repeats within an attempt; may repeat across attempts if pool is small).
- **Pool minimum: 9 case studies.** Ensures 3 draws with no repeats per attempt.
- **Scenario document shown during exam.** Each case study has a scenario `.md` file shown as a panel (same as the cheatsheet panel in the coding screen). No other reference material.

#### Remediation (after 3 failed attempts)

- The system identifies which steps the student failed on 2 or more of 3 attempts.
- Each step in `exam.yaml` lists the `sections_tested` it covers.
- Those sections are flagged as "revisit" in the student's progress (new state, amber indicator in sidebar).
- The affected chapter tests must be re-passed.
- **The map does not un-light.** Progress rows are not deleted. The student's earned lights stay.
- The exam re-unlocks once all flagged sections are re-completed and affected chapter tests re-passed.
- Framing: "The exam found gaps in chapters X and Y. Revisit those sections and you're ready."

#### Data model additions

```sql
-- Course exam attempts
CREATE TABLE exam_attempts (
  id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id         text NOT NULL REFERENCES "AspNetUsers"("Id"),
  exam_id         text NOT NULL,           -- e.g. "csharp-basics/9.E"
  course_id       text NOT NULL,
  drawn_case_ids  text NOT NULL,           -- comma-separated case study IDs
  attempt_number  int  NOT NULL,           -- 1, 2, or 3
  started_at      timestamptz NOT NULL DEFAULT now(),
  completed_at    timestamptz,
  passed          bool
);

-- Per-step results within an attempt
CREATE TABLE exam_step_results (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  attempt_id  uuid NOT NULL REFERENCES exam_attempts(id),
  case_id     text NOT NULL,
  step_id     text NOT NULL,
  passed      bool NOT NULL,
  submitted_at timestamptz NOT NULL DEFAULT now()
);

-- Remediation requirements
CREATE TABLE exam_remediations (
  id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id         text NOT NULL REFERENCES "AspNetUsers"("Id"),
  exam_id         text NOT NULL,
  section_id      text NOT NULL,           -- section that needs revisiting
  created_at      timestamptz NOT NULL DEFAULT now(),
  cleared_at      timestamptz             -- set when section re-completed + chapter test re-passed
);
```

#### Backend endpoints

```
GET  /api/courses/:courseId/exam              — returns current attempt or creates new one
POST /api/courses/:courseId/exam/step         — submits a step result
POST /api/courses/:courseId/exam/complete     — finalises the attempt
GET  /api/courses/:courseId/exam/status       — passed | in_progress | locked | needs_remediation
GET  /api/courses/:courseId/exam/remediation  — list of sections to revisit
```

#### Frontend

- New route: `/courses/:courseId/exam`
- Similar to `ChapterTestScreen` but:
  - Shows the scenario document as a persistent side panel (not collapsible during exam)
  - Steps presented sequentially within each case study (must pass step N before attempting N+1)
  - No cheatsheet tab — scenario doc is the only reference
  - On completion: triggers certificate generation if passed

---

### 2. Certificates

#### Chapter certificate (image only)

Triggered when a chapter test is passed. Downloadable from the map side panel.

**Content:**
- khouding wordmark
- "Chapter Complete"
- Chapter title (e.g. "Getting Started & Variables")
- Region title (e.g. "The Foundations")
- City unlocked (e.g. "Linz")
- Student display name
- Date
- Vivid color background matching the chapter's province color

**Implementation:** styled React component rendered to canvas via `html2canvas`, exported as PNG.

#### Course certificate (image + PDF)

Triggered when the course exam is passed.

**Image content:**
- khouding wordmark
- Course title ("C# Basics")
- "Course Complete"
- Austria flag emoji + "Austria"
- The Austria fact
- Student display name
- Date
- Vivid full-bleed design

**PDF content (more formal):**
- All image content
- Verification code (UUID stored in `certificates` table)
- "This certifies that [name] has completed [course] on [date]"
- khouding branding

**Certificate table:**

```sql
CREATE TABLE certificates (
  id               uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id          text NOT NULL REFERENCES "AspNetUsers"("Id"),
  course_id        text NOT NULL,
  kind             text NOT NULL,   -- "chapter" | "course"
  chapter_number   int,             -- for chapter certificates
  verification_code text NOT NULL UNIQUE DEFAULT gen_random_uuid()::text,
  issued_at        timestamptz NOT NULL DEFAULT now()
);
```

**Verification endpoint:**
```
GET /api/certificates/:verificationCode — public, returns certificate metadata
```

**Implementation:** `html2canvas` + `jsPDF` (browser-side). No server-side PDF generation for v1.

---

### 3. Analytics (Plausible)

**What to track:**

Page analytics (automatic with Plausible script):
- Page views, unique visitors, referrers, devices, countries

Custom events (manual instrumentation):
- `section_started` — student opens a section
- `reading_completed` — student clicks "Got it → Quiz"
- `quiz_passed` — quiz pass event
- `quiz_failed` — quiz fail event
- `problem_solved` — individual problem solved
- `section_lit` — section reaches lightsAt threshold
- `chapter_test_started`
- `chapter_test_passed`
- `chapter_test_failed`
- `exam_started`
- `exam_passed`
- `exam_failed`
- `certificate_downloaded` — chapter or course

These events give a complete funnel: landing → register → first section → first problem solved → section lit → chapter test → exam → certificate.

**Setup:** add Plausible script to `index.html`, create a `usePlausible` hook for custom events.

**Self-hosted vs cloud:** cloud ($9/month) for v1, self-host later if data ownership becomes important.

---

### 4. Deploy

#### Services

| Service | Platform | URL |
|---|---|---|
| Frontend | Cloudflare Pages | `khouding.tszuk.co.za` |
| Backend | Render (Pro) | `api.khouding.tszuk.co.za` |
| Execution adapter | Render (Pro) | `exec.khouding.tszuk.co.za` |
| Database | Neon (already hosted) | unchanged |

#### Frontend env vars (Cloudflare Pages)

```
VITE_API_BASE_URL=https://api.khouding.tszuk.co.za
```

Update `client.ts` to prefix all API calls with `import.meta.env.VITE_API_BASE_URL ?? ''`.

#### Backend env vars (Render)

```
ConnectionStrings__Postgres=<neon pooler connection string>
Resend__ApiKey=<resend api key>
Resend__FromAddress=khouding@tszuk.co.za
Frontend__BaseUrl=https://khouding.tszuk.co.za
ExecutionService__BaseUrl=https://exec.khouding.tszuk.co.za
Authentication__Google__ClientId=<prod client id>
Authentication__Google__ClientSecret=<prod client secret>
Authentication__GitHub__ClientId=<prod client id>
Authentication__GitHub__ClientSecret=<prod client secret>
```

#### Execution adapter env vars (Render)

```
Judge0__BaseUrl=https://ce.judge0.com
```

#### Dockerfiles

Backend and execution adapter each need a `Dockerfile`. Frontend is a static build — Cloudflare Pages builds it from the repo directly.

#### OAuth production callback URLs

```
Google:  https://khouding.tszuk.co.za/api/auth/callback/google
GitHub:  https://khouding.tszuk.co.za/api/auth/callback/github
```

#### Deploy checklist

- [ ] Dockerfiles for backend and execution adapter
- [ ] `VITE_API_BASE_URL` wired into frontend fetch calls
- [ ] CORS updated for production origin
- [ ] Cloudflare Pages project created, build command: `pnpm build`, output: `dist`
- [ ] Render services created, Dockerfiles referenced
- [ ] All env vars set on Render
- [ ] DNS: `khouding.tszuk.co.za` → Cloudflare Pages, `api.` and `exec.` → Render
- [ ] OAuth apps updated with production callback URLs
- [ ] Smoke test: register, section, quiz, problems, chapter test, map unlock

---

## Build order

1. Deploy (get the site live first)
2. Analytics (Plausible script + custom events)
3. Course exam content authoring (9 case studies)
4. Course exam UI + backend
5. Chapter certificates (image)
6. Course certificate (image + PDF)
7. Remediation UI (amber dots, revisit flow)
