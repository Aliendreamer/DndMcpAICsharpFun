# Design: popular builds

## Approaches

1. **Seed file in the repo, added on startup when missing (picked).** Reviewed like the canonical book files; admin
   edits are never overwritten; more builds can ship later by adding to the file.
2. Seed rows in an EF migration: admin edits clash with later migrations, and the text is hard to review in C#.
3. Admin form only, empty start: simplest code, but the owner types all builds by hand.

Also decided in the brainstorm: no sync (suggestions from the news feed may come later; a full automatic sync was
rejected as too heavy), tags are free and multiple (`video game` + `BG3`, other D&D-based games too), filter by edition,
class and tag.

## Decisions

- Entity `PopularBuild`: `Id`, `Slug` (unique), `Name`, `Edition` (`"2014"`/`"2024"`), `Classes` (`List<string>`,
  Postgres `text[]`), `Tags` (`List<string>`, `text[]`), `Summary` (one line), `HowItWorks` (plain text, paragraphs),
  `SourceTitle`, `SourceUrl`, `Progression` (JSON column, list of `{ Level, Class, ClassLevel, Gains }`), `CreatedAt`,
  `UpdatedAt`. Progression is JSON because it is always shown with its build and never searched alone (same as
  `HeroSnapshot.CharacterSheet`).
- Only notable levels get a progression row (subclass, feat, dip, key spell): about 6–12 rows a build.
- `PopularBuildRepository` on `IDbContextFactory<AppDbContext>`; `PopularBuildService` validates (slug pattern
  `^[a-z0-9-]+$`, edition, ≥1 class, absolute http/https URL, levels 1–20) and refuses writes from non-admins.
- Seeder runs after migrations at startup: reads `Data/popular-builds.json` (copied to output), inserts slugs it has
  never seeded, and records each seeded slug in a small `SeededBuildSlugs` table (owner 2026-12-12), so admin deletes
  and slug renames stick while new file entries still arrive. On first run with this table, slugs already in
  `PopularBuilds` count as seeded.
  A bad file logs an error and does not stop the app.
- Filtering happens in memory on the loaded list (tens of builds); class and tag match case-insensitively.
- Page `/builds` after News in the sidebar: list with filters on the left, detail on the right; on a phone the detail
  follows the list. Only inner lists scroll. Admin controls inside an admin-role check; the form is on the same page.
- Starting list content: written from the guides found in the brainstorm (RPGBOT, Wargamer, Comicbook, PC Gamer), every
  class, subclass, feat and spell name checked against `books/canonical/` (no GPU). BG3 builds are the tabletop-legal
  version and their "how it works" ends with a line on the differences from the game. Source links point to the guide
  that describes the build.

## Follow-up (owner 2026-12-12, after the first browser check)

- (Tried and reverted 2026-12-12: the owner found the stacked layout less clear; the list stays a column on the left
  with the detail on the right.) Vertical layout: filters, then a short band of compact build cards (name, edition, classes; wraps; scrolls inside
  when it outgrows the band, about 3 lines at 1280 px), then the detail filling the remaining height and scrolling
  inside. Same order on a phone.
- Every starting build's table runs to character level 20, still only at notable levels (about 10–14 rows). A test
  asserts the last row of every starting build is level 20.
- The live database is refreshed by deleting starting builds that are still untouched (`CreatedAt = UpdatedAt`) and
  their `SeededBuildSlugs` rows, then restarting (one-off, by hand; no code).
