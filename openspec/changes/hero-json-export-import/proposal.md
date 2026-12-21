## Why

Roadmap 41 (4). A player cannot take a hero out of the app or bring one in: moving a hero between installs, keeping a
copy, or sharing a build means retyping the sheet.

## What Changes

- **Export:** each of your heroes on `/heroes` gets "Export JSON", which downloads its latest sheet as a small
  versioned file.
- **Import:** `/heroes` gets "Import JSON". A valid file becomes a new practice hero of yours (no campaign), with the
  sheet as its first snapshot. Move it into a campaign the usual way.

## Capabilities

### Modified Capabilities

- `practice-heroes`: import creates a practice hero; export of any hero you own.

## Impact

- New `Features/Campaigns/HeroJson.cs` (format + validation, pure) and a service using `HeroRepository`.
- `CompanionUI/Pages/Heroes.razor`, one small download helper in `wwwroot`.
- No HTTP endpoint, no migration, no RLS change (export reads through the user's own rows; import uses
  `CreatePracticeAsync`).
