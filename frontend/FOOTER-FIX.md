# Footer Fix & Profile Page Update

## Issue
The footer was appearing fixed/sticky on course pages (`/courses/csharp-basics`, `/courses/csharp-basics/sections/:id`) when it should not show at all in the app zone (pages with sidebar).

## Root Cause
The `isAppZone` detection logic in `Layout.tsx` was not correctly identifying course home and section view pages, so they were being treated as public pages with footer.

## Fix

### Layout.tsx
Updated the `isAppZone` detection to use a proper regex pattern:

**Before:**
```typescript
const isAppZone = pathname.includes('/problems/') ||
  pathname.includes('/sections/') ||
  pathname.includes('/tests/') ||
  (pathname.includes('/courses/') && pathname.split('/').length > 3)
```

**After:**
```typescript
const isAppZone = 
  pathname.includes('/problems/') ||
  pathname.includes('/tests/') ||
  /^\/courses\/[^/]+(\/(sections\/[^/]+)?)?$/.test(pathname)

const hideFooter = 
  pathname.includes('/problems/') || 
  pathname.includes('/tests/') ||
  /^\/courses\/[^/]+(\/(sections\/[^/]+)?)?$/.test(pathname)
```

The regex pattern matches:
- `/courses/:courseId` (course home)
- `/courses/:courseId/sections/:sectionId` (section view)

These pages use `AppLayout` with the sidebar, so they should **not** render the footer in the outer `Layout` component.

### AppLayout Height Fix
Fixed the height calculation to match the actual Nav height:

**Before:** `height: calc(100dvh - 54px);`
**After:** `height: calc(100dvh - 68px);`

The Nav component is actually 68px tall, not 54px.

## Profile Page Updates
Updated Profile page styling to match the reference HTML spacing:

- Narrower max-width: `1100px → 640px` (more focused layout)
- Increased padding: `36-48px → 60-90px`
- Larger heading: `22px → 28px`
- More field spacing: `16px → 20px`
- Larger labels: `12px → 13px` with font-weight 500
- Larger field values: `14px → 15px`
- Larger input: `14px → 15px` with more padding
- Wider input: `220px → 280px`
- Larger login rows with more padding
- Larger reserved box padding: `18px → 24px`

## Result
- Footer no longer appears on course home or section view pages ✓
- Footer still shows on Landing, Catalog, and Profile pages ✓
- Footer hidden on coding screen and test pages ✓
- Profile page has better spacing and typography ✓
- AppLayout height correctly accounts for Nav ✓
