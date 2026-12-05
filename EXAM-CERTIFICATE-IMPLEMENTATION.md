# Exam Certificate Implementation

## Overview
Completed the exam certificate feature that generates a downloadable certificate when students pass the final exam.

## Components Created

### 1. CertComplete Component
**Location:** `frontend/src/components/CertComplete/`

**Files:**
- `CertComplete.tsx` - React component
- `CertComplete.module.css` - Styles matching cert-complete.html mockup

**Features:**
- A-series portrait format (620×877px, 1:1.414 aspect ratio)
- Parchment gradient background
- Shows full Austria map with all provinces lit
- "Course complete" eyebrow
- Course title (C# Basics)
- Student name in byline
- Date of completion
- Kiro Labs seal signature
- khouding.com footer

**Design:**
- Matches `design/mockups/cert-complete.html` template
- Double frame border
- Uses same visual language as CertMilestone component
- Off-screen rendering for html2canvas capture

### 2. ChapterTestScreen Updates
**Location:** `frontend/src/pages/ChapterTestScreen/ChapterTestScreen.tsx`

**Changes:**
1. Added imports:
   - `createPortal` from react-dom
   - `useAuth` context
   - `CertComplete` component
   - `downloadElementAsImage` utility

2. Added state:
   - `downloading` (boolean) - tracks certificate generation
   - `certRef` - ref to hidden certificate element for capture

3. Added function:
   - `handleDownloadCertificate()` - generates PNG from cert element

4. Updated result screen:
   - Different title for exam: "✓ Course complete" vs "✓ Chapter unlocked"
   - For exam pass: shows certificate download button + back to map
   - For chapter pass: shows "See it on the map" button (unchanged)
   - Certificate hidden off-screen, rendered via portal

## Certificate Flow

1. Student completes all exam problems
2. Clicks "Finish test"
3. Backend evaluates score
4. If passed:
   - Shows success overlay with "Course complete" message
   - Renders CertComplete component off-screen
   - Shows "Download certificate" button (only for logged-in users)
5. Click download:
   - html2canvas captures the cert component
   - Saves as `khouding-csharp-basics-complete.png`

## Existing Certificate System

**Chapter Milestones** (already implemented):
- Location: `frontend/src/components/CertMilestone/`
- Triggered after passing each chapter test
- Shows Austria map with lit provinces representing progress
- Displays unlocked city name
- Download button appears on CourseMap panel
- Square format (600×600px)

**Exam Certificate** (newly added):
- Triggered after passing final exam
- Shows all of Austria lit up
- Portrait format for professional framing
- Download button on exam success screen

## Testing

To test the exam certificate:

1. Navigate to `http://localhost:5173/courses/csharp-basics/exam`
2. Complete at least 6 of 15 problems (60% pass rate based on exam.yaml)
3. Click "Finish test"
4. If passed, verify:
   - Success message shows "Course complete"
   - Download certificate button appears
   - Clicking download generates PNG file
   - Certificate shows student name and current date

## Course Structure

**Certificates available:**
- 9 chapter milestone certificates (one per chapter after passing .T test)
- 1 final exam certificate (after passing exam with 60%+)
- Total: 10 certificates per student

## Dependencies

No new dependencies added. Uses existing:
- html2canvas (via downloadElementAsImage utility)
- react-dom (createPortal)
- Existing CSS token system
- Austria map data from `frontend/src/data/austriaMap.json`
