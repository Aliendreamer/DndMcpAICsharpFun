# Hero From a Build Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** A hero can follow one curated build of its edition: level-ups are pre-filled from the build, off-build class/subclass/ASI-feat picks need a confirm, and hero cards show "On build" or "Off build since level N".

**Architecture:** `ProgressionStep` gains optional `Subclasses`/`Feats` lists (inside the build's JSON column); `Hero` gains a nullable `BuildId` FK. A pure `BuildDrift` holds every match rule; a `BuildFollowService` (scoped by acting user) loads build + the hero's latest snapshot and answers status, compare, link, unlink and per-level guidance. Nothing about drift is stored, so it is always computed from the build's current version and the hero's current levels.

**Tech Stack:** .NET 11, EF Core + Npgsql (migrations in `/Migrations`), Blazor Server, xunit + AwesomeAssertions, Testcontainers Postgres (`PostgresFixture`, `TestDb`, `[Collection("postgres")]`).

**Spec:** `openspec/changes/hero-from-build/design.md` (authority, especially "Rules settled after the builder check"), `proposal.md`, `tasks.md`, `specs/build-following-heroes/spec.md`, `specs/popular-builds/spec.md`.

## Global Constraints

- Serena symbolic tools for every `.cs`/`.razor` read and edit; never read `Config/appsettings*.json` or `.env*`.
- Warnings-as-errors for every project (`Directory.Build.props`); the build must stay clean.
- No magic strings: the `subclass` and `asi` choice keys, the `feat:` prefix and edition values come from constants/enums. No such constants exist yet (the engine uses literals); Task 2 adds `ChoiceKeys` and `AsiValue` and all new code uses them. Do not refactor old literals.
- `TimeProvider`, never `DateTime.Now`/`UtcNow`.
- Pages fit one screen with no window scroll (only an overflowing inner list scrolls).
- Every interactive page keeps `<SignedOutGuard />`.
- Mutating services take the acting user and check ownership (a hero of another user behaves as not found); builds stay admin-only for writes (`AuthPolicies.Admin`).
- Confirm dialogs reuse the `.spell-dialog` CSS.
- No HTTP route changes are expected. If one happens, update `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` in the same commit.
- Markdown lint clean (`pnpm lint:md`) for README/docs edited.
- Persistence tests need Docker (Postgres Testcontainer). Run `dotnet` with the sandbox disabled (git-crypt Config).
- Commit straight to `main`, staging files by name, message trailer exactly: `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- Existing tests use `new ProgressionStep(l, c, cl, gains)` and `Should().Be(...)`; the new members must be optional and default to `null` so those keep passing.

## Review Focus

1. A hero whose latest sheet has no `LevelHistory` row for level L (imported baseline, or a snapshot with a blank/missing `subclass`/`asi` choice): "unknown", never off build. Pinned in Task 2.
2. A build edited after linking (row removed, gap, last row shorter than the hero): the level is unchecked, the marker recomputes, nothing is saved on the hero. Pinned in Tasks 2 and 3.
3. A multi-level target (`Take levels 4-6`) auto-commits levels that ask nothing; for a linked hero an off-build class must stop the run at the confirm instead of being saved silently. Pinned in Task 8.
4. Option lists unavailable (store outage, empty list) when an admin saves picks or the seeder fills them: refuse / skip without partial writes and without setting `PicksSeededAt`. Pinned in Tasks 4 and 5.
5. Hero moved into a campaign of another edition, build deleted, or build edition changed: link inactive (no pre-fill, no check, "Build is for 2014 - Unlink") or cleared, never an exception. Pinned in Tasks 3 and 9.

---

## File Structure

- Domain: `Domain/PopularBuild.cs` (`ProgressionStep`), `Domain/Hero.cs` (`BuildId`), `Domain/SeededBuildSlug.cs` (`PicksSeededAt`).
- `Infrastructure/Persistence/AppDbContext.cs` (Hero FK), new migration in `/Migrations`.
- New `Features/LevelUp/ChoiceKeys.cs` (constants, `AsiValue` helpers).
- New `Features/PopularBuilds/BuildDrift.cs` (pure rules), `BuildFollowService.cs` (status/compare/link/unlink/guidance), `BuildPickValidator.cs` (shared by service and seeder).
- Edits: `PopularBuildRepository`, `PopularBuildService`, `PopularBuildSeeder`, `HeroRepository`, `HeroCreationService`, `Data/popular-builds.json`, `Extensions/DatabaseExtensions.cs` (DI).
- UI: `Pages/Builds.razor`, `Pages/HeroCreate.razor`, `Pages/Heroes.razor`, `Pages/Campaigns/HeroDetail.razor`, `Components/LevelUpWizard.razor`, `Components/LevelStepPanel.razor`, new `Components/BuildConfirmDialog.razor`, new `Components/BuildLinkPanel.razor`.

---

### Task 1: Data model and migration

**Files:**
- Modify: `Domain/PopularBuild.cs`, `Domain/Hero.cs`, `Domain/SeededBuildSlug.cs`, `Infrastructure/Persistence/AppDbContext.cs` (the `Hero` entity block near `modelBuilder.Entity<Hero>`)
- Create: `Migrations/<timestamp>_HeroFollowsBuild.cs` (+ Designer, snapshot updated) via `dotnet ef migrations add HeroFollowsBuild`
- Test: `DndMcpAICsharpFun.Tests/Persistence/PopularBuildRepositoryTests.cs`, `DndMcpAICsharpFun.Tests/Campaign/HeroRepositoryTests.cs`

**Interfaces:**
- Produces:
  - `record ProgressionStep(int Level, string Class, int ClassLevel, string Gains, IReadOnlyList<string>? Subclasses = null, IReadOnlyList<string>? Feats = null)`
  - `Hero.BuildId { get; init; } : int?`
  - `SeededBuildSlug.PicksSeededAt { get; set; } : DateTimeOffset?`
  - `HeroRepository.SetBuildAsync(long heroId, long userId, int? buildId) : Task<bool>` (owner-scoped `ExecuteUpdateAsync`; false when not the owner's hero)
  - `HeroRepository.CreatePracticeAsync(..., int? buildId = null)` trailing optional parameter

- [ ] **Step 1: Write failing persistence tests**
  - `PopularBuildRepositoryTests.Progression_PicksLists_RoundTripThroughJson`: add a build with a step `Subclasses = ["Draconic Bloodline"], Feats = ["feat:War Caster", "CHA+2"]`, reload, assert both lists equal and a step without lists reloads with both `null`.
  - `PopularBuildRepositoryTests.DeleteBuild_UnlinksFollowingHeroes_KeepsSnapshots`: create build, practice hero with `buildId`, delete build via `DeleteAsync`, assert `GetByIdAsync(hero).BuildId` is null and the hero still has its snapshot.
  - `HeroRepositoryTests.SetBuild_OtherUsersHero_ReturnsFalseAndChangesNothing`.
- [ ] **Step 2: Run to verify failure**
  Run: `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~PopularBuildRepositoryTests|FullyQualifiedName~HeroRepositoryTests"` (sandbox disabled). Expected: compile FAIL on the new members.
- [ ] **Step 3: Implement** the members above. In `AppDbContext` add to the `Hero` block `e.HasOne<PopularBuild>().WithMany().HasForeignKey(h => h.BuildId).OnDelete(DeleteBehavior.SetNull); e.HasIndex(h => h.BuildId);`. `DeserializeProgression` needs no change (optional members bind from JSON). Add the migration; check the generated Up only adds `BuildId` (+FK, index) to `Heroes` and `PicksSeededAt` to `SeededBuildSlugs`.
- [ ] **Step 4: Run tests**; same command. Expected: PASS. Also run `dotnet build` (warnings are errors).
- [ ] **Step 5: Commit** (stage the domain, DbContext, migration files, snapshot, repository and tests by name): `feat(builds): hero build link and per-level pick lists (data model)`.

---

### Task 2: Match rules (`BuildDrift`) and choice-key constants

**Files:**
- Create: `Features/LevelUp/ChoiceKeys.cs`, `Features/PopularBuilds/BuildDrift.cs`
- Test: `DndMcpAICsharpFun.Tests/PopularBuilds/BuildDriftTests.cs`

**Interfaces:**
- Consumes: `ProgressionStep`, `PopularBuild`, `LevelStep` (`Level`, `Class`, `Choices`).
- Produces:
  - `static class ChoiceKeys { const string Subclass = "subclass"; const string Asi = "asi"; }`
  - `static class AsiValue { const string FeatPrefix = "feat:"; static bool TryFeatName(string value, out string name); static IReadOnlyDictionary<string,int>? AbilityIncreases(string value) }` (the latter returns null for a feat; tokens split on `,` and `|`, ability keys upper-cased; the same rules as `LevelUpEngine.TryParseAsi` for the ability part)
  - `enum PickKind { Class, Subclass, Asi }`
  - `record PickDifference(PickKind Kind, IReadOnlyList<string> Allowed, string Chosen)`
  - `static class BuildDrift`:
    - `ProgressionStep? RowFor(PopularBuild build, int characterLevel)`
    - `IReadOnlyList<PickDifference> Differences(ProgressionStep row, string chosenClass, string? subclass, string? asi)` (blank/null subclass or asi = unknown = no difference)
    - `bool AsiMatches(string entry, string chosen)` (rule 1)
    - `int? OffBuildSince(PopularBuild build, IReadOnlyList<LevelStep> levels)` (lowest off-build level; levels with no row are skipped)

- [ ] **Step 1: Write failing tests** (one per rule in design.md; spec values):
  - `AsiMatches_FeatEntry_ComparesFeatNameOnly`: entry `feat:War Caster` matches `feat:war caster|STR+1` and `feat:War Caster|#2:STR+1`; does not match `feat:Alert` or `CHA+2`.
  - `AsiMatches_PlainEntryCha2_AcceptsEverySplitRaisingCha`: `CHA+2` matches `CHA+2` and `CHA+1,CON+1`; not `STR+2`, not `CON+1,DEX+1`, not a feat pick; entry `CHA+2` vs hero `CHA+1,CON+1` matches (requirement: every ability named in the entry is raised).
  - `Differences_ClassMismatch_ListsBuildClassAndChosen`: row Warlock vs chosen Fighter returns one `PickDifference(Class, ["Warlock"], "Fighter")`.
  - `Differences_ClassCompare_IsCaseInsensitive`.
  - `Differences_RowListsNoSubclassesOrFeats_ChecksOnlyClass`.
  - `Differences_BlankOrMissingSubclassAndAsi_AreUnknownNotOff`.
  - `Differences_AnyAllowedValueMatches_NotJustFirst`: feats `["feat:War Caster","CHA+2"]`, chosen `CHA+2` is on build.
  - `OffBuildSince_ReturnsLowestOffLevel`: levels 1-4 where 3 and 4 differ returns 3.
  - `OffBuildSince_LevelWithNoRow_IsSkipped` (gap), and `...LevelPastLastRow_IsSkipped`.
  - `OffBuildSince_ClassLevelIgnored_MulticlassKeysOnCharacterLevel`: hero took Warlock at character level 4 where the build's level-4 row says Warlock with a different `ClassLevel`; on build.
  - `OffBuildSince_AllOnBuild_ReturnsNull`; `...EmptyHistory_ReturnsNull`.
- [ ] **Step 2: Run to verify failure**: `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~BuildDriftTests"`. Expected: compile FAIL.
- [ ] **Step 3: Implement** the signatures above. All name comparison `StringComparison.OrdinalIgnoreCase`. A class mismatch is always a difference; subclass/asi are checked only when the row's list is non-empty and the hero's value is non-blank.
- [ ] **Step 4: Run tests.** Expected: PASS.
- [ ] **Step 5: Commit**: `feat(builds): build drift and pick matching rules`.

---

### Task 3: `BuildFollowService` (status, compare, link, unlink, guidance)

**Files:**
- Create: `Features/PopularBuilds/BuildFollowService.cs`
- Modify: `Features/PopularBuilds/PopularBuildRepository.cs`, `Features/Campaigns/HeroRepository.cs` (`GetAllByUserAsync` also returns the hero's edition: add trailing `DndVersion? Edition = null` to `HeroWithCampaign`, filled from the campaign's edition else `PracticeEdition`), `Extensions/DatabaseExtensions.cs` (register `BuildFollowService` where `PopularBuildService` is)
- Test: `DndMcpAICsharpFun.Tests/PopularBuilds/BuildFollowServiceTests.cs` (`[Collection("postgres")]`)

**Interfaces:**
- Consumes: `BuildDrift`, `HeroRepository.GetForUserAsync(heroId, userId)` (returns hero + effective edition; latest sheet in `Hero.LatestSnapshot.Sheet.LevelHistory`), `HeroRepository.SetBuildAsync`.
- Produces:
  - `PopularBuildRepository.GetManyAsync(IEnumerable<int> ids) : Task<IReadOnlyDictionary<int, PopularBuild>>`, `GetBySlugAsync(string slug)`, `CountFollowersAsync(int buildId) : Task<int>`
  - `enum BuildState { OnBuild, OffBuild, OtherEdition }`
  - `record HeroBuildStatus(PopularBuild Build, BuildState State, int? OffSince)`
  - `record BuildCompare(bool EditionMatches, int? OffSince)`
  - `record BuildGuidance(PopularBuild Build, ProgressionStep? Row)` (`Row` null = "no guidance for this level")
  - `BuildFollowService.StatusAsync(long heroId, long userId, CancellationToken ct) : Task<HeroBuildStatus?>` (null = not linked or not the user's hero)
  - `BuildFollowService.StatusFor(Hero hero, DndVersion edition, PopularBuild? build) : HeroBuildStatus?` (pure, for the hero list)
  - `BuildFollowService.CompareAsync(long heroId, long userId, int buildId, CancellationToken ct) : Task<BuildCompare?>`
  - `BuildFollowService.LinkAsync(long heroId, long userId, int buildId, CancellationToken ct) : Task<string?>` (error text or null; refuses a different edition or another user's hero)
  - `BuildFollowService.UnlinkAsync(long heroId, long userId, CancellationToken ct) : Task`
  - `BuildFollowService.GuidanceAsync(long heroId, long userId, int characterLevel, CancellationToken ct) : Task<BuildGuidance?>` (null when not linked, build gone, or edition mismatch)

- [ ] **Step 1: Write failing tests** (real hero + snapshots through `HeroRepository`, build through `PopularBuildRepository`):
  - `Link_SameEdition_StoresLink_AndStatusIsOnBuild`.
  - `Link_OtherEdition_Refused_NothingStored` (error text names the edition).
  - `Link_OtherUsersHero_Refused`; `Unlink_OtherUsersHero_ChangesNothing`.
  - `Link_NeverChangesHeroLevels`: latest snapshot id and `LevelHistory` identical before and after link and unlink.
  - `Compare_LevelFourHeroLeftBuildAtThree_ReportsOffSince3_AndLinksNothing` (spec scenario).
  - `Compare_MatchingHero_OffSinceNull`.
  - `Status_BuildEditedAfterLevelSaved_ReportsOffSinceFive_LevelsUnchanged` (spec scenario "A build is edited after a level was saved").
  - `Status_HeroMovedToOtherEditionCampaign_IsOtherEdition_AndGuidanceIsNull` (set via a build whose edition differs from the hero's effective edition).
  - `Guidance_LevelWithoutRow_ReturnsBuildWithNullRow`; `Guidance_NotLinked_ReturnsNull`; `Guidance_BuildDeleted_ReturnsNull`.
- [ ] **Step 2: Run to verify failure**: `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~BuildFollowServiceTests"`. Expected: compile FAIL.
- [ ] **Step 3: Implement.** Edition compare: `build.Edition == "2014"/"2024"` against `DndVersion` through one helper next to the service (no string cases elsewhere). `OffSince` comes from `BuildDrift.OffBuildSince(build, sheet.LevelHistory)`. Ownership is enforced by going through `GetForUserAsync`/`SetBuildAsync`.
- [ ] **Step 4: Run tests.** Expected: PASS.
- [ ] **Step 5: Commit**: `feat(builds): follow service - status, compare, link, unlink, guidance`.

---

### Task 4: Pick validation, admin save, edition-change guard

**Files:**
- Create: `Features/PopularBuilds/BuildPickValidator.cs`
- Modify: `Features/PopularBuilds/PopularBuildService.cs`, DI registration
- Test: `DndMcpAICsharpFun.Tests/PopularBuilds/BuildPickValidatorTests.cs`, extend `PopularBuildServiceTests.cs`

**Interfaces:**
- Consumes: `IClassDataSource.OptionsAsync(ChoiceListKind.Subclass, className, 0, edition, ct)` and `(ChoiceListKind.Feat, "", 0, edition, ct)`, `AsiValue`, `PopularBuildRepository.CountFollowersAsync`.
- Produces:
  - `BuildPickValidator(IClassDataSource data)` with `Task<IReadOnlyList<string>> ValidateAsync(PopularBuild build, CancellationToken ct)`: one error per bad value, each naming the value (e.g. `Unknown feat "Warcaster Supreme" at level 6.`). Subclasses are checked against the subclass list of the row's class; feats entries are valid when `feat:<Name>` with the name in the Feat list, or a valid ability entry (`STR+2`, `STR+1,CON+1`, total 1-2, six abilities only). An empty option list for the edition yields a single error "Option lists for 2014 are not loaded; try again in a moment" (no value is accepted blindly).
  - `PopularBuildService` ctor gains `BuildPickValidator`; `SaveAsync` runs `ValidateAsync`; on update, if the stored edition differs and `CountFollowersAsync > 0` returns `SaveResult(false, ["3 heroes follow this build; its edition can't change."])` (singular "1 hero follows").

- [ ] **Step 1: Write failing tests** (fake `IClassDataSource` with small lists, like `SwitchableData` in `HeroLevelUpServiceTests`):
  - `Validate_UnknownFeat_NamesTheValue` ("Warcaster Supreme").
  - `Validate_UnknownSubclass_NamesTheValue`; `Validate_SubclassOfWrongClass_Refused`.
  - `Validate_AbilityEntries_Accepted`: `CHA+2`, `STR+1,CON+1`; refused: `CHA+3`, `XYZ+2`, `CHA+1,CON+1,DEX+1`.
  - `Validate_FeatList_EmptyFromStore_RefusedNotAccepted` (Review Focus 4).
  - `Validate_NoPicks_NoErrors` (existing builds still save).
  - Service: `Save_NonAdmin_StillRefused` (existing), `Save_EditionChangeWithFollowers_Refused_NamingCount` (3 heroes), `Save_EditionChangeWithoutFollowers_Saved`, `Save_UnrelatedEditWithFollowers_Saved`.
- [ ] **Step 2: Run to verify failure**: `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~BuildPickValidatorTests|FullyQualifiedName~PopularBuildService"`. Expected: FAIL.
- [ ] **Step 3: Implement.** Keep the static `PopularBuildService.Validate` as is (the seed-file test and seeder use it); picks validation is the new async step after it. Option names compare `OrdinalIgnoreCase` against `CitedOption.Name`.
- [ ] **Step 4: Run tests.** Expected: PASS.
- [ ] **Step 5: Commit**: `feat(builds): validate allowed picks, refuse edition change while heroes follow`.

---

### Task 5: Seed data for the 19 builds and the once-only backfill

**Files:**
- Modify: `Data/popular-builds.json`, `Features/PopularBuilds/PopularBuildSeeder.cs`, `Features/PopularBuilds/PopularBuildRepository.cs`
- Test: `DndMcpAICsharpFun.Tests/Persistence/PopularBuildSeederTests.cs`, `DndMcpAICsharpFun.Tests/PopularBuilds/PopularBuildSeedFileTests.cs`

**Interfaces:**
- Consumes: `BuildPickValidator.ValidateAsync`.
- Produces:
  - `PopularBuildSeeder` ctor gains `BuildPickValidator`.
  - `PopularBuildRepository.GetPicksSeededAtAsync(string slug)` and `BackfillPicksAsync(string slug, IReadOnlyDictionary<int,(IReadOnlyList<string>? Subclasses, IReadOnlyList<string>? Feats)> picksByLevel, DateTimeOffset now)` (one save: fills only rows whose list is empty/null, touches no other field, sets `PicksSeededAt`).

- [ ] **Step 1: Draft the picks in `Data/popular-builds.json`** (implementer task, owner reviews the data). For each of the 19 builds, read each progression row's `gains` text and add `subclasses`/`feats` arrays to that row only when the text names something concrete:
  - `Sorcerous Origin (Draconic Bloodline or Wild Magic)` or `Otherworldly Patron`-style rows: `subclasses` = the named options in the order written, using the exact name the option list uses (look the names up in the edition's Subclass list for that row's class; fix spelling to match, drop any that don't exist).
  - `Feat: War Caster` or `Take the Sentinel feat` rows: `feats` = `["feat:War Caster"]`.
  - `Ability Score Improvement: +2 Charisma` rows: `feats` = `["CHA+2"]`; `+1 Dex/+1 Con` style rows: `["DEX+1,CON+1"]`.
  - `Ability Score Improvement or feat` with no specifics, and rows with no concrete text: leave both lists out (the build says nothing).
  - Never invent a value; if a name doesn't validate, omit it and list it in the commit body. Every value must pass the validator.
  The owner reviews this file's diff before the change is archived (controller flags it in Task 11).
- [ ] **Step 2: Write failing tests.**
  - Seed file: `SeedFile_EveryDraftedPick_PassesTheValidatorAgainstCanonicalBooks` loads option lists from `books/canonical` the same way `HeroLevelUpServiceTests.SwitchableData.Load` does (extract that loader to a shared test helper rather than duplicating) and asserts `ValidateAsync` returns no errors for all 19 builds; plus `SeedFile_AtLeastOneBuildHasPicks`.
  - Seeder (Postgres): `Seed_NewBuildWithPicks_StoresPicks_AndSetsPicksSeededAt`; `Seed_ExistingSeededBuildWithoutPicks_BackfillsOnce_OnlyEmptyRows_OtherFieldsUntouched` (admin-edited summary kept); `Seed_AdminClearedFilledList_NotRefilledOnNextRun` (spec scenario); `Seed_RowWithAdminPicks_NotOverwritten`; `Seed_OptionListsUnavailable_AddsBuildWithoutPicks_LeavesPicksSeededAtNull_ThenFillsNextRun` (Review Focus 4); `Seed_AdminDeletedBuild_NotReAdded` (existing test must still pass).
- [ ] **Step 3: Run to verify failure**: `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~PopularBuildSeed"`. Expected: FAIL.
- [ ] **Step 4: Implement** the seeder flow: after the existing add/mark logic, for each seeded-and-present build whose `PicksSeededAt` is null, validate the file entry's picks; if valid, backfill and stamp; if invalid or lists unavailable, log a warning naming the slug and stamp nothing. New builds are added with their picks when valid (stamped `SeededAt`), else without.
- [ ] **Step 5: Run tests.** Expected: PASS.
- [ ] **Step 6: Commit**: `feat(builds): seed allowed subclasses and feats for the starting builds`.

---

### Task 6: Builds page - per-row inputs, detail view, "Make a hero from this build"

**Files:**
- Modify: `CompanionUI/Pages/Builds.razor` (`BuildRow` model near line 446-465, the row editor, the progression table near line 215-230, the detail action area near line 175-200)
- Test: manual live check in Task 11 (the project has no component-test harness); add a pure unit test for the comma-separated parse/format helper if one is extracted.

**Interfaces:**
- Consumes: `PopularBuildService.SaveAsync` (now validates picks), `ProgressionStep` new members.
- Produces: link `/heroes/new?build=<slug>` (consumed by Task 7).

- [ ] **Step 1: Write failing test** `BuildRowPicksTests`: `ParsePicks("Draconic Bloodline, Wild Magic")` returns the two names in order, trimmed, blanks dropped, empty text returns `null`; `FormatPicks(["a","b"])` returns `"a, b"`. (A small static helper placed beside `BuildRow`, e.g. `CompanionUI/Pages/BuildRowPicks.cs`.)
- [ ] **Step 2: Run to verify failure**: `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~BuildRowPicksTests"`. Expected: FAIL.
- [ ] **Step 3: Implement.** Add two optional text inputs per row ("Allowed subclasses", "Allowed feats / ASI", placeholder "comma-separated, first is the default"), mapped through the helper into `ProgressionStep`. The detail progression table shows them as small lines under the row's gains. Validation errors from the service already render in the form; the offending value is in the message. Add `<a class="btn btn--primary" href="/heroes/new?build=@selected.Slug">Make a hero from this build</a>` in the detail actions for every signed-in user (not admin-gated). Keep one screen: the added inputs sit in the existing row grid; the table scrolls inside its own container.
- [ ] **Step 4: Run tests and `dotnet build`.** Expected: PASS, no warnings.
- [ ] **Step 5: Commit**: `feat(builds): allowed picks per row and make-a-hero action on the Builds page`.

---

### Task 7: Hero creation with a build

**Files:**
- Modify: `Features/LevelUp/HeroCreationService.cs` (`NewHeroInput` trailing `int? BuildId = null`), `CompanionUI/Pages/HeroCreate.razor` (query param, picker, edition lock, level-1 class pre-fill, confirm), new `CompanionUI/Components/BuildConfirmDialog.razor`
- Test: `DndMcpAICsharpFun.Tests/LevelUp/HeroCreationServiceTests.cs`

**Interfaces:**
- Consumes: `PopularBuildRepository.GetBySlugAsync`, `ListAsync`, `BuildDrift.RowFor/Differences`, `HeroRepository.CreatePracticeAsync(..., buildId)`.
- Produces:
  - `HeroCreationService` ctor gains `PopularBuildRepository`; `NewHeroInput` gains `int? BuildId = null`; `CreateAsync` fails with "That build is for 2014" when `BuildId` names a build of another edition, and "That build no longer exists" when missing; on success the hero's `BuildId` is set.
  - `BuildConfirmDialog` parameters: `IReadOnlyList<PickDifference> Differences`, `EventCallback OnKeep`, `EventCallback OnUseBuild`. Renders `.spell-dialog` markup; each line `Build: Warlock - you chose: Fighter`; buttons "Keep my choice" and "Use the build's pick". Reused by Task 8.

- [ ] **Step 1: Write failing tests** in `HeroCreationServiceTests`: `Create_WithSameEditionBuild_LinksHero`; `Create_WithOtherEditionBuild_RefusedNothingSaved`; `Create_WithMissingBuild_RefusedNothingSaved`; `Create_WithoutBuild_BuildIdNull` (existing behaviour).
- [ ] **Step 2: Run to verify failure**: `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~HeroCreationServiceTests"`. Expected: FAIL.
- [ ] **Step 3: Implement** the service part. Then the page: `[SupplyParameterFromQuery(Name = "build")] string? BuildSlug`; an optional "Follow a build" select listing builds of the current edition (changing edition clears a build of the other edition only when the edition is not locked); when a build is chosen (picker or query) set `_edition` to the build's, disable the edition select, and pre-select the build's level-1 class (still changeable). On Create, if the chosen class differs from the build's level-1 row class, show `BuildConfirmDialog` ("Keep my choice" creates; "Use the build's pick" resets the class and stays). Keep `<SignedOutGuard />`; the picker fits the existing form grid.
- [ ] **Step 4: Run tests and `dotnet build`.** Expected: PASS.
- [ ] **Step 5: Commit**: `feat(heroes): create a hero that follows a build`.

---

### Task 8: Level-up wizard pre-fill and confirm

**Files:**
- Modify: `CompanionUI/Components/LevelUpWizard.razor`, `CompanionUI/Components/LevelStepPanel.razor` (seed `AsiState` from an existing answer)
- Create: `Features/PopularBuilds/BuildPrefill.cs`; modify `Features/LevelUp/ChoiceKeys.cs` to add `AsiValue.ToState(string value)` returning mode/first/second/feat fields (kept beside `AsiValue` so it is unit-testable)
- Test: `DndMcpAICsharpFun.Tests/PopularBuilds/BuildPrefillTests.cs`

**Interfaces:**
- Consumes: `BuildFollowService.GuidanceAsync`, `BuildDrift.Differences`, `BuildConfirmDialog`, `LevelStepPanel` answers dictionary (`Answers[ChoiceKeys.Asi]`, `Answers[ChoiceKeys.Subclass]`).
- Produces: `BuildPrefill.Apply(StepPlan plan, ProgressionStep? row, IDictionary<string,string> answers) : bool` static helper in `Features/PopularBuilds/BuildPrefill.cs` (sets `subclass` to the first allowed value that is one of the plan's options, `asi` to the first allowed entry whose feat/ability form is acceptable; never overwrites an answer already present; returns true when anything was set). `AsiValue.ToState` as described.

- [ ] **Step 1: Write failing tests.**
  - `Apply_SorlockLevelSix_PicksFirstFeatWarCaster` (spec scenario: row feats `["feat:War Caster"]`, plan has an `asi` choice; answers get `feat:War Caster`).
  - `Apply_SubclassFirstAllowedNotInOptions_SkipsToNextAllowed`; `Apply_NoneInOptions_SetsNothing`.
  - `Apply_RowWithoutLists_SetsNothing`; `Apply_NullRow_SetsNothing` (gap level).
  - `Apply_ExistingAnswer_NotOverwritten`.
  - `AsiValue.ToState_ParsesPlusTwoSplitAndFeat`: `CHA+2` gives mode abilities2/First CHA; `CHA+1,CON+1` gives abilities11; `feat:War Caster` gives feat mode with name (so the panel shows the pre-fill).
- [ ] **Step 2: Run to verify failure**: `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~BuildPrefillTests"`. Expected: FAIL.
- [ ] **Step 3: Implement the helper, then the wizard.** In `LevelUpWizard` (it already has `HeroId`/`UserId`/`Edition`):
  - On plan load, `GuidanceAsync(HeroId, UserId, _sheet.Level + 1)`. Show a card line "Build: <name> - <row.Class> - <row.Gains>" as a hint; when `Row` is null show "The build has no guidance for this level." and pre-fill nothing.
  - Pre-select `_className` from `Row.Class` when that class is `Allowed` in `ClassChoices()`; otherwise show "The build's class (X) can't be taken now: <reason>" and leave the class unselected. Everything stays editable.
  - After `PlanAsync`, call `BuildPrefill.Apply`; if the subclass was set, run the existing `ReplanAsync` path (the plan can change); if the asi was set, bump `_planVersion` so `LevelStepPanel` rebuilds, and make `LevelStepPanel.AsiFor` initialise a fresh `AsiState` from `Answers` via `AsiValue.ToState`.
  - Before `CommitAsync` in `NextAsync`, compute `BuildDrift.Differences(row, _plan.Class, _choices.GetValueOrDefault(ChoiceKeys.Subclass), _choices.GetValueOrDefault(ChoiceKeys.Asi))`; non-empty: show `BuildConfirmDialog`. "Keep my choice" continues the commit; "Use the build's pick" resets the class/subclass/asi differences to the build's first values and stays in the wizard (nothing saved).
  - In `RunCoreAsync`, for a linked hero stop auto-committing when the planned class is off-build (Review Focus 3), showing the same confirm instead of saving; this keeps `LevelUpFlow.Decide` untouched.
- [ ] **Step 4: Run tests and `dotnet build`.** Expected: PASS.
- [ ] **Step 5: Commit**: `feat(levelup): pre-fill and confirm off-build picks for build-following heroes`.

---

### Task 9: Hero list and hero page marker, link with compare, unlink

**Files:**
- Modify: `CompanionUI/Pages/Heroes.razor`, `CompanionUI/Pages/Campaigns/HeroDetail.razor` (near the subline at line ~46 and the move-to-campaign area), new `CompanionUI/Components/BuildLinkPanel.razor`
- Test: `DndMcpAICsharpFun.Tests/PopularBuilds/BuildMarkerTextTests.cs`

**Interfaces:**
- Consumes: `BuildFollowService.StatusFor`, `StatusAsync`, `CompareAsync`, `LinkAsync`, `UnlinkAsync`, `PopularBuildRepository.GetManyAsync`/`ListAsync`, `HeroWithCampaign.Edition`.
- Produces: `static class BuildMarker { string Text(HeroBuildStatus status) }` in `Features/PopularBuilds/BuildMarker.cs`: `On build: Sorlock`, `Off build since level 6`, `Build is for 2014` (other edition).

- [ ] **Step 1: Write failing tests** `BuildMarker.Text` for the three states (exact strings above).
- [ ] **Step 2: Run to verify failure**: `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~BuildMarkerTextTests"`. Expected: FAIL.
- [ ] **Step 3: Implement.**
  - `Heroes.razor`: load builds once (`GetManyAsync` of the heroes' `BuildId`s) and show `BuildMarker.Text(StatusFor(...))` as a small `entity-card-meta` line on both card groups when linked. No extra per-hero queries.
  - `HeroDetail.razor`: show the marker under the subline. Linked: **Unlink** button. Other-edition state: "Build is for 2014" plus **Unlink**. Not linked: **Link a build** opens `BuildLinkPanel`: a picker of same-edition builds, on choose calls `CompareAsync` and shows "Matches the build" or "Off build since level N" with **Link** and **Cancel**; nothing is linked until **Link**. Reload the marker after link/unlink and after `OnLevelTaken`. All calls pass the page's `_userId`.
- [ ] **Step 4: Run tests and `dotnet build`.** Expected: PASS.
- [ ] **Step 5: Commit**: `feat(heroes): build marker, link with compare, unlink`.

---

### Task 10: Docs

**Files:**
- Modify: `README.md` (one short paragraph/bullet on build-following heroes and the Builds page action), `CLAUDE.md` only if it lists the Builds feature (grep first; otherwise leave), any `.claude/skills/*/SKILL.md` that describes heroes/builds or the level-up wizard (grep `Builds`, `level-up`, `LevelUpWizard` in `.claude/skills` and `docs/`)
- Test: markdown lint

- [ ] **Step 1: Edit** the files found by the grep (one or two sentences each: heroes can follow a build; `PicksSeededAt` once-only backfill; where `BuildDrift`/`BuildFollowService` live).
- [ ] **Step 2: Lint**: `pnpm lint:md:fix` then `pnpm lint:md`. Expected: `0 error(s)`.
- [ ] **Step 3: Confirm no route changed**: `git diff --stat` shows no `MapGet/MapPost` edits; if one exists, update `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` too.
- [ ] **Step 4: Commit** the edited files by name: `docs: build-following heroes`.

---

### Task 11: Final suite and live walk-through (controller)

Done by the controller, not an implementer subagent (needs Docker, the rebuilt app and the owner's eyes).

- [ ] **Step 1:** `dotnet build` clean, then the full `dotnet test DndMcpAICsharpFun.Tests` green (Docker running).
- [ ] **Step 2:** Rebuild and start the app image (stack up first); confirm startup applies the migration and the seeder log shows picks backfilled once.
- [ ] **Step 3: Live walk-through** (Playwright or by hand, signed in): Builds page shows the two lists, an admin save with a bogus feat names it; "Make a hero from this build" on the Sorlock opens `/heroes/new?build=sorlock` with edition locked and Sorcerer pre-selected; create the hero; level to 6 with pre-fill; take an off-build class and see the confirm (both buttons); marker shows "Off build since level N" on the hero page and card; unlink; link an existing hero and see the compare step; every page fits one screen at laptop size.
- [ ] **Step 4:** Show the owner the `Data/popular-builds.json` pick diff for review before archiving.
- [ ] **Step 5:** After the owner's go: `openspec archive hero-from-build -y`, skill tune-up, roadmap refresh (see `tasks.md` follow-up).

---

## Self-Review

- **Spec coverage:** link/unlink/ownership/edition (Tasks 1, 3); compare-before-link (3, 9); pre-fill by character level, gaps, multiclass class-not-allowed note (8); confirm dialog with both buttons (7, 8); match rules incl. split ability and unknown (2); markers and other-edition state (3, 9); delete unlinks (1); admin validation, unknown value named, edition-change refusal (4); seeder once-only backfill and admin-cleared-not-refilled (5); Builds page inputs, detail, make-a-hero (6); creation edition lock, level-1 pre-fill, confirm (7); no route changes (10).
- **Step scan:** every step names files, signatures and the exact test names with spec values.
- **Type consistency:** `ProgressionStep` members, `PickDifference`, `BuildDrift`, `BuildFollowService` signatures, `BuildGuidance`, `BuildConfirmDialog`, `ChoiceKeys`/`AsiValue` are defined once (Tasks 1, 2, 3, 7) and used under those names later.
- **Proportion:** signatures, test names and assertions only; UI steps describe behaviour, not markup.

## Open points for the owner or controller

- The stored ability-split format in code is `STR+1,CON+1` (comma) and a feat is `feat:Name|STR+1` (pipe before the feat's picks); design.md writes the split as `CHA+1|CON+1`. The plan follows the code and `AsiValue` accepts both separators in entries.
- `ChoiceKeys` does not exist yet; Task 2 adds it for new code only (old literals in the engine and `LevelStepPanel` are left alone).
- Admin save and seeder refuse picks when the edition's option list is empty (outage); design.md does not say so explicitly.
- `HeroWithCampaign` gains an optional `Edition` so the hero list marker needs no extra queries.
