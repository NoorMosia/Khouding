# Styling Update Summary

Updated the navigation pages (Landing, Catalog, Nav, Footer) to match the reference HTML design while keeping the current color tokens.

## Changes Made

### 1. Footer (Multi-column layout)
- **Before**: Single-row layout with inline links
- **After**: Multi-column footer with brand section + 3 column groups (Courses, Resources, Company)
- Added tagline under logo
- Separated copyright into bottom bar
- Responsive: Stacks to single column on mobile

### 2. Landing Page
**Hero Section:**
- Increased padding: `80px → 100px`
- Larger heading: `40-64px → 44-68px`
- Larger subtitle: `17px → 18px`
- Increased button padding: `14px → 15px`
- Larger stats: `36px → 42px` with more spacing
- Changed stat label from mono uppercase to regular UI font

**Sections:**
- Increased section padding: `80px → 90px`
- Larger section titles: `32px → 36px`
- Larger section subtitles: `15px → 16px`
- More spacing in section headers: `48px → 56px`

**Category Cards:**
- Increased padding: `28px → 32px`
- Larger title: `17px → 18px`
- Larger description: `13.5px → 14px`
- More spacing in meta: `16px → 20px`
- Changed from mono to UI font for meta
- Increased grid gap: `20px → 24px`
- Min card width: `260px → 280px`

**Course Cards:**
- Taller cover: `160px → 180px`
- More cover padding: `20-22px → 24-26px`
- Larger cover title: `24px → 26px`
- Increased body padding: `18-20px → 20-24px`
- Larger card title: `17px → 18px`
- Larger description: `13px → 14px`
- Larger CTA text: `11.5px → 12px`
- Larger hover shadow and more lift: `6px 24px → 6px 28px` with `-3px → -4px` transform
- Min card width: `280px → 300px`
- Increased grid gap: `24px → 28px`

**Feature Cards:**
- Increased padding: `28px → 32px`
- Larger title: `17px → 18px`
- Larger description: `13.5px → 14px`
- Min card width: `280px → 300px`
- Increased grid gap: `20px → 24px`

**CTA Banner:**
- Increased padding: `80px → 90px`
- Larger title: `36px → 40px`
- Larger description: `16px → 17px`
- Increased button padding: `14px → 15px`
- Wider max-width: `600px → 640px`

### 3. Catalog Page
- Increased top/bottom padding: `52-80px → 60-90px`
- Larger heading: `32px → 36px`
- Larger lead: `15px → 16px`
- Increased header margin: `28px → 32px`
- Larger filter buttons: `12.5px → 13px` with more padding
- Increased filter gap: `6px → 8px`
- More filter margin: `40px → 48px`
- Larger section title: `18px → 20px`
- Increased section margin: `48px → 56px`
- Min card width: `280px → 300px`
- Increased grid gap: `20px → 24px`

**Course Cards (matching Landing):**
- Taller cover: `160px → 180px`
- More cover padding: `18-16px → 24-22px`
- Increased body padding: `16-18px → 20-24px`
- Larger card title: `16px → 17px`
- Larger description: `13px → 14px`
- Larger CTA: `11.5px → 12px`
- Larger hover shadow and more lift
- Already uses linear gradients ✓

### 4. Responsive Updates
Added more comprehensive mobile breakpoints:
- Smaller hero heading on mobile: `36px`
- Smaller hero sub on mobile: `16px`
- Smaller section titles on mobile: `28px`
- Smaller CTA title on mobile: `32px`
- Adjusted stat spacing on mobile

## Color Tokens
All existing color tokens preserved:
- `--accent`, `--accent-fg`, `--accent-soft`
- `--text`, `--text-muted`, `--text-faint`
- `--bg`, `--surface`, `--surface-2`, `--panel`
- `--border`, `--border-soft`

## Typography
Font families unchanged:
- UI: Inter
- Serif: Source Serif 4
- Mono: JetBrains Mono

## Result
The pages now have more breathing room, larger typography, and better visual hierarchy while maintaining the exact same color scheme and design tokens.
