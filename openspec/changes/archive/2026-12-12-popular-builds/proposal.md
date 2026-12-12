# Proposal: popular builds

## Why

The owner wants the well-known named builds players talk about (Sorlock, Swashbuckler, Hexadin, and builds made
popular by Baldur's Gate 3) in one place, each with a source to read further, a level-by-level table and how it works
(2026-12-12). The app must stay light: no sync, no model, nothing running in the background.

## What Changes

- A `PopularBuilds` table and a `/builds` page for signed-in users, in the sidebar: a list filtered by edition, class
  and tag; the chosen build shows its summary, source link, progression table and "how it works".
- Admins (`dnd-admin`) add, edit and delete builds through a form.
- A reviewed starting list in `Data/popular-builds.json` (about 12 builds for 2014, 7 for 2024) is added on startup
  when missing; existing builds are never overwritten.

## Capabilities

### New Capabilities

- `popular-builds`: a curated, admin-editable list of named community builds.

## Impact

- New: `Features/PopularBuilds/`, `Data/popular-builds.json`, `CompanionUI/Pages/Builds.razor`, sidebar link, CSS,
  an EF migration.
- No HTTP route, no MCP tool, no chat change, no GPU.
- Not part of this: chat or `recommend_build` using the builds, a sync, news-feed suggestions (roadmap), learning
  sources (roadmap 0g).
