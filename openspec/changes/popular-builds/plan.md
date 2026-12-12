# Popular builds Implementation Plan

> **For agentic workers:** superpowers:subagent-driven-development. Read `design.md` and `specs/` beside this file.

**Goal:** a light `/builds` page of named community builds, seeded from a reviewed file, editable by admins.

**Architecture:** one EF entity + repository + service (validation, admin check) + startup seeder; one Blazor page.
No HTTP route, no MCP tool, no chat change.

**Tech Stack:** .NET 11, EF Core / Npgsql, Blazor Server, xunit + AwesomeAssertions, Testcontainers Postgres.

**Spec:** `openspec/changes/popular-builds/specs/popular-builds/spec.md`, `design.md`.

## Global Constraints

- Work on `main`; stage by file name; never `Config/*`, `.vscode/*`, `.claude/*`, `.playwright-mcp/*`; do not push.
- Tracked files are read and edited through Serena only. Never `git stash` / `git stash pop`.
- App code never reads the clock directly; inject `TimeProvider` (`ClockGuardTests`).
- Warnings are errors; new `.cs` files end without a trailing newline; tests pass
  `TestContext.Current.CancellationToken`. A new `Add*` extension also goes in
  `FullContainerScopeValidationTests.BuildServiceCollection`.
- dotnet commands need `dangerouslyDisableSandbox` (git-crypt); persistence tests need Docker.
- UI: existing theme tokens only; every class has a self-sufficient rule in `wwwroot/app.css`; the window never
  scrolls (only `.main-content` / inner lists); phone breakpoint `max-width: 820px`.
- Edition is exactly `"2014"` or `"2024"`. Source URL: absolute `http`/`https` only.
- No GPU use and no chat/eval runs (the owner's GPU is busy).

## Review Focus

- Seed file missing or malformed JSON: app starts, one error logged, nothing seeded (Task 2 test).
- Seed entry with a bad URL / edition / duplicate slug in the file: that entry skipped with a warning, the rest seeded.
- Admin saves a build with a slug another build uses: refused with a message, not a DB exception (Task 1 test).
- Non-admin calling the service write methods directly: refused (Task 1 test), not only hidden in the UI.
- Long build name / long "how it works" / 12-row table at 390 px: wraps, no sideways scroll (Task 5 check).

---

### Task 1: Entity, migration, repository, service

**Files:** new `Domain/PopularBuild.cs`, `Features/PopularBuilds/PopularBuildRepository.cs`,
`Features/PopularBuilds/PopularBuildService.cs`; modify `Infrastructure/Persistence/AppDbContext.cs`,
`Extensions/DatabaseExtensions.cs` (register singletons beside `HeroRepository`); new migration
`Migrations/<stamp>_PopularBuilds`. Tests: `DndMcpAICsharpFun.Tests/Persistence/PopularBuildRepositoryTests.cs`
(pattern: `McpApiKeyRepositoryTests`), `DndMcpAICsharpFun.Tests/PopularBuilds/PopularBuildServiceTests.cs`.

**Interfaces (produces):**

- `sealed class PopularBuild { int Id; string Slug; string Name; string Edition; List<string> Classes;
  List<string> Tags; string Summary; string HowItWorks; string SourceTitle; string SourceUrl;
  List<ProgressionStep> Progression; DateTimeOffset CreatedAt; DateTimeOffset UpdatedAt }`
- `sealed record ProgressionStep(int Level, string Class, int ClassLevel, string Gains)`
- Mapping: unique index on `Slug`; `Classes`/`Tags` as Npgsql `text[]`; `Progression` as a JSON string column with a
  value comparer, malformed JSON → empty list (the `DeserializeBookKeys` containment pattern).
- `PopularBuildRepository(IDbContextFactory<AppDbContext>)`: `Task<IReadOnlyList<PopularBuild>> ListAsync(ct)` (by
  name), `Task<PopularBuild?> GetAsync(int id, ct)`, `Task<bool> SlugExistsAsync(string slug, int? exceptId, ct)`,
  `Task<int> AddAsync(PopularBuild, ct)`, `Task UpdateAsync(PopularBuild, ct)`, `Task<bool> DeleteAsync(int id, ct)`,
  `Task<IReadOnlySet<string>> SlugsAsync(ct)`.
- `PopularBuildService(PopularBuildRepository, IAuthorizationService, TimeProvider)`:
  `static IReadOnlyList<string> Validate(PopularBuild)` (messages; empty = valid),
  `Task<SaveResult> SaveAsync(ClaimsPrincipal user, PopularBuild build, ct)` (add when `Id == 0`, else update; stamps
  dates), `Task<bool> DeleteAsync(ClaimsPrincipal user, int id, ct)`,
  `static IReadOnlyList<PopularBuild> Filter(IEnumerable<PopularBuild>, string? edition, string? @class, string? tag)`.
  `record SaveResult(bool Saved, IReadOnlyList<string> Errors)`. Non-admin (policy `AuthPolicies.Admin`) →
  `SaveResult(false, ["Only admins can change builds."])` / `false`.

- [ ] Failing tests: repository round-trip incl. `Classes`, `Tags`, 3 progression rows; unique slug enforced.
  `Validate`: slug `Sorlock` (uppercase) refused, edition `"5e"` refused, no classes refused, URL `javascript:alert(1)`
  and `rpgbot.net/x` (relative) refused, progression level 0 or 21 refused, a full valid build → no errors.
  `SaveAsync`: non-admin refused, duplicate slug → error "A build with this short name already exists.", valid admin
  save stamps `CreatedAt`/`UpdatedAt` from a `FakeTimeProvider`. `Filter`: class `warlock` matches Sorlock
  (`["Sorcerer","Warlock"]`) and Hexadin (`["Paladin","Warlock"]`), tag `bg3` matches only `BG3`-tagged, edition
  `2024` excludes 2014, nulls → all.
- [ ] Implement; add the migration (`dotnet ef migrations add PopularBuilds`); build 0 warnings; run
  `~PopularBuild`; commit `feat(builds): popular builds store`.

### Task 2: Seeder and starting list

**Files:** new `Features/PopularBuilds/PopularBuildSeeder.cs`, `Data/popular-builds.json`; modify
`DndMcpAICsharpFun.csproj` (`Content Include="Data/**"` copied to output), `Extensions/WebApplicationExtensions.cs`
(`MigrateDatabaseAsync` runs the seeder after `MulticlassSlotTableSeeder`), `Extensions/DatabaseExtensions.cs`.
Tests: `DndMcpAICsharpFun.Tests/Persistence/PopularBuildSeederTests.cs`, plus one test that loads the real
`Data/popular-builds.json` and asserts every entry passes `PopularBuildService.Validate` and slugs are unique.

**Interfaces:** `PopularBuildSeeder(PopularBuildRepository, TimeProvider, ILogger<PopularBuildSeeder>)`,
`Task<int> SeedAsync(string path, CancellationToken ct)` returning the number added. File = JSON array of
`PopularBuild` (camelCase, no `id`/dates).

- [ ] Failing tests: empty DB + 2-entry file → 2 added; second run → 0 added; an edited existing build keeps its
  edited `Summary`; an entry failing `Validate` is skipped, others added; missing file / malformed JSON → 0, no throw.
- [ ] Implement seeder and wiring.
- [ ] Write `Data/popular-builds.json` — the owner-approved list. 2014: Sorlock, Sorcadin, Hexadin (alias Lockadin in
  name or summary; tags `video game`, `BG3`), Bardadin, Gloom Stalker assassin (`video game`, `BG3`), Gloom Stalker
  sniper, Polearm Sentinel, Goodberry Life Cleric, Bear-barian, Swashbuckler, Swords Bard (`video game`, `BG3`),
  Tavern Brawler thrower (`video game`, `BG3`). 2024: Conjure Minor Elementals Wizard, rope-binding Open Hand Monk,
  Bugbear Gloom Stalker ambusher, Spirit Guardians Cleric, Musician support Bard, Sorcadin, Weapon Mastery Fighter.
  Each: 6–12 progression rows at notable levels; "how it works" 2–4 short paragraphs in our own words (no copied guide
  text); BG3 builds are the tabletop-legal version and end with one line on differences from the game; source = the
  guide describing it (RPGBOT, Wargamer, Comicbook, PC Gamer links from the design). Check every class, subclass,
  feat and spell name against `books/canonical/` for that edition (grep, no GPU); rename or drop any that is absent
  and list them in the report.
- [ ] Build, run `~PopularBuild`, commit `feat(builds): starting list of popular builds`.

### Task 3: Builds page

**Files:** new `CompanionUI/Pages/Builds.razor` (`@page "/builds"`, `[Authorize]`, InteractiveServer, no prerender);
modify `CompanionUI/Layout/MainLayout.razor` (sidebar "Builds" link after News, an existing `Icon` name in the style
of the others), `CompanionUI/Components/Icon.razor` only if a new glyph is needed, `wwwroot/app.css`.

- Head: `h1` "Popular builds", muted line "Well-known community builds, with where to read more."
- Filters: edition (All / 2014 / 2024), class (from the loaded builds' classes), tag (from the loaded tags); uses
  `PopularBuildService.Filter`.
- List items: name, edition chip, classes, tag chips. Empty filter result: "No builds match these filters."
- Detail: name, edition, classes, tags, summary, source link (`target="_blank" rel="noopener noreferrer"`, text =
  `SourceTitle` + ↗), progression table (Level | Class | Gains), "How it works" (paragraphs split on blank lines).
  Nothing chosen: muted "Pick a build to see how it plays."
- Desktop: list left, detail right, each scrolls inside. ≤ 820 px: detail below the list.
- [ ] Implement, build 0 warnings, run `FullyQualifiedName!~Persistence`, commit `feat(builds): builds page`.

### Task 4: Admin form

**Files:** `CompanionUI/Pages/Builds.razor` (or a new `CompanionUI/Components/BuildEditor.razor`), `wwwroot/app.css`.

- Admin only (same `AuthPolicies.Admin` check as `MainLayout`): "Add build" in the head; "Edit" and "Delete" on the
  detail. Form fields: short name, name, edition, classes and tags (comma-separated), summary, how it works
  (textarea), source title, source URL, progression rows (level, class, class level, gains) with add/remove.
- Save calls `PopularBuildService.SaveAsync`; errors listed above the buttons; success returns to the detail.
  Delete asks "Delete <name>? This can't be undone." with Delete / Cancel.
- [ ] Implement, build 0 warnings, commit `feat(builds): admins add, edit and delete builds`.

### Task 5: Check (controller)

- [ ] Full tests (Docker up), rebuild the app container, browser check `/builds` at 1280 and 390 px as admin and
  non-admin: filters, detail, add/edit/delete, no window scroll. Tick `tasks.md`, commit
  `docs(openspec): popular-builds tasks done`.

---

## Follow-up (owner 2026-12-12): level 20 and vertical layout

### Task 6: Every starting build to level 20

**Files:** `Data/popular-builds.json`; test in `DndMcpAICsharpFun.Tests/PopularBuilds/` (the real-file test).

- [ ] Failing test first: every entry's last progression row has `Level == 20`; levels strictly increase; per class the
  class level increases; sum of final class levels = 20.
- [ ] Extend each of the 19 builds to character level 20 at notable levels only (ASIs/feats, subclass features,
  Extra Attack, new spell levels, capstones), about 10–14 rows; keep slugs, edition, classes, tags, sources. Multiclass
  splits beyond the current last row follow the build's stated plan (e.g. Sorlock 18/2, Bear-barian 3/17). Edition-
  accurate feature levels; check names against `books/canonical/` (no GPU). Update "how it works" only where the late
  levels change the advice.
- [ ] Run `dotnet test --filter-class "*PopularBuild*"`; commit `feat(builds): starting builds run to level 20`.

### Task 7: Vertical one-screen layout

**Files:** `CompanionUI/Pages/Builds.razor`, `wwwroot/app.css`.

- `.builds-page` fills `.main-content` height (flex column, `min-height: 0`), never scrolls.
- Order: head, filters, `.builds-list` as a wrapping band of compact cards (name, edition chip, classes; tags dropped
  from the card) with `max-height` ≈ 3 card rows and `overflow-y: auto`, then `.builds-detail` with `flex: 1 1 0;
  min-height: 0; overflow-y: auto`. The admin form takes the detail's place in the same flow.
- Same order at ≤ 820 px (remove the old side-by-side and phone-stack rules that no longer apply).
- [ ] Implement, build 0 warnings, `FullyQualifiedName!~Persistence` green, commit `feat(builds): stacked one-screen layout`.

### Task 8: Check (controller)

- [ ] Tests, rebuild, delete untouched seeded rows (`CreatedAt = "UpdatedAt"`) and their `SeededBuildSlugs`, restart,
  browser check at 1280×800 and 390×844: no window scroll, detail scrolls inside, every table ends at 20.
