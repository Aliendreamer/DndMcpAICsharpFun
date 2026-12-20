# Small Leftovers (Dec 20) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Encounter themes match monsters, Warlocks pick their Mystic Arcanum spell, and the Library shows new or
removed books at once.

**Architecture:** Three independent fixes. The theme moves from a Qdrant keyword filter to an app-side match on
name/type/tags. Mystic Arcanum becomes a spell choice in both level-up paths, through one shared level table. A
singleton clears the Library's `list` cache entry when a book job ends, and on registration and deletion.

**Tech Stack:** .NET 11, xunit v3 + AwesomeAssertions + NSubstitute, FusionCache.

**Spec:** `openspec/changes/small-leftovers-dec20/` — `proposal.md`, `design.md`, `specs/*/spec.md`.

## Global Constraints

- The no-match note text is exactly `No monsters match "<theme>" at this level.`, where `<theme>` is the theme as the user typed it, trimmed.
- Mystic Arcanum level map: class level 11→6, 13→7, 15→8, 17→9. It applies to Warlock in both editions.
- The Mystic Arcanum choice key is `mysticArcanum`, with kind `OpenChoiceKind.Spells` and count 1. Its picks go into `SpellsKnown`.
- No HTTP route contract changes; warnings are errors; inject `TimeProvider` for any time read.
- Commit to `main` per task, ending with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. `dotnet` needs `dangerouslyDisableSandbox`.

## Review Focus

1. A theme with mixed case or surrounding spaces ("  Goblin ") matches the same monsters as "goblin" (Task 1).
2. Monster `Fields.type` comes in two shapes: a plain string (`"undead"`) and an object `{type, tags[]}`. Both are matched (Task 1).
3. The Arcanum choice excludes spells the hero already knows, and offers only spells of that exact level, not the highest slot level (Task 2).
4. A Warlock at 12→13 in 2024 gets the 7th-level choice (Task 2).
5. A cache clear when no library entry exists yet does not throw (Task 4).

---

### Task 1: Encounter theme matches name, type or tags

**Files:**
- Modify: `Features/Encounters/EntitySearchMonsterSource.cs`, `Features/Encounters/EncounterGenerator.cs`.
- Test: `DndMcpAICsharpFun.Tests/Encounters/EntitySearchMonsterSourceTests.cs`, `EncounterGeneratorTests.cs`.

**Interfaces — Produces:**
- `internal static bool ThemeMatches(string theme, string name, JsonElement fields)` in a new `internal static class MonsterTheme` in `EntitySearchMonsterSource.cs`. It does a case-insensitive contains on name, type and tags. If the trimmed theme is longer than 3 characters and ends in "s", it also tries the theme with that one "s" removed.
- `FindAsync` sends `Keyword: null` and `QueryText: theme ?? "monster"`. When a theme is given it uses `TopK: limit * 4` and filters the hits with `ThemeMatches`. It returns at most `limit` monsters.
- `EncounterGenerator`: when a theme was given and `candidates` is empty, return the result with no monsters and the note from Global Constraints.

- [ ] **Step 1: Write the failing tests.**
  - `Theme_is_not_sent_as_keyword`: the substitute receives a query whose `Keyword` is null.
  - `Theme_matches_tag`: given Fields `{"type":{"type":"humanoid","tags":["goblinoid"]}}` named "Bugbear", theme "goblin" keeps it.
  - `Theme_matches_string_type`: Fields `{"type":"undead"}` with theme "Undead" is kept.
  - `Theme_plural_matches`: "goblins" keeps "Goblin".
  - `Theme_no_match_drops`: an "Ogre" (giant) is dropped for "goblin".
  - Generator `Theme_with_no_candidates_returns_note`: the result has no monsters and `Note == "No monsters match \"goblin\" at this level."`.
- [ ] **Step 2: Run** `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~EntitySearchMonsterSource|FullyQualifiedName~EncounterGenerator"`. Expect FAIL.
- [ ] **Step 3: Implement** as described under Interfaces.
- [ ] **Step 4: Run** the same filter. Expect PASS. Then run `dotnet build` and confirm 0 warnings.
- [ ] **Step 5: Commit** with message `fix(encounters): theme matches monster name, type or tags`.

### Task 2: Mystic Arcanum in the hero level-up

**Files:**
- Create: `Features/LevelUp/MysticArcanum.cs`.
- Modify: `Features/LevelUp/LevelUpEngine.cs`.
- Test: `DndMcpAICsharpFun.Tests/LevelUp/LevelUpEngineTests.cs`.

**Interfaces — Produces:**
- `public static class MysticArcanum { public static int? SpellLevelAt(string className, int classLevel); }`: returns 6/7/8/9 for Warlock at 11/13/15/17, and null otherwise.
- In `LevelUpEngine`, after the spells block, when `SpellLevelAt(className, classLevel) is { } lvl`:
  - Call `Add(Make("mysticArcanum", OpenChoiceKind.Spells, $"Mystic Arcanum: one level-{lvl} spell", 1, await Opts(ChoiceListKind.Spell, lvl)) with { Taken = [.. sheet.SpellsKnown] })`.
  - The apply switch handles `"mysticArcanum"` like `"spells"`.
  - The already-known check message treats `mysticArcanum` like `spells`.

- [ ] **Step 1: Write the failing tests** (follow the existing warlock and spell test setups in `LevelUpEngineTests`):
  - `Warlock_11_offers_mystic_arcanum_level_6`: the choice key is `mysticArcanum`, and every option comes from the level-6 option list the fake data returns.
  - `Mystic_arcanum_pick_is_saved_as_known_spell`.
  - `Mystic_arcanum_refuses_a_known_spell`.
  - `Warlock_13_2024_offers_level_7`.
  - `Warlock_12_has_no_arcanum`.
  - `MysticArcanum.SpellLevelAt` as a theory: 11→6, 13→7, 15→8, 17→9; 12 → null; "Wizard" at 11 → null.
- [ ] **Step 2: Run** the `LevelUpEngineTests` filter. Expect FAIL.
- [ ] **Step 3: Implement.**
- [ ] **Step 4: Run** the `LevelUpEngineTests` and `HeroLevelUp` filters. Expect PASS, and `dotnet build` with 0 warnings.
- [ ] **Step 5: Commit** with message `feat(levelup): Warlock Mystic Arcanum spell pick`.

### Task 3: Mystic Arcanum in the chat/MCP level-up plan

**Files:**
- Modify: `Features/CharacterAdvice/LevelUpPlanner.cs` and `Features/CharacterAdvice/LevelUpAdviceService.cs`, wherever Spells choices get their options.
- Test: `DndMcpAICsharpFun.Tests/CharacterAdvice/LevelUpPlannerTests.cs`, `LevelUpAdviceServiceTests.cs`.

**Interfaces:**
- Consumes: `MysticArcanum.SpellLevelAt` (Task 2).
- Produces: the planner adds `OpenChoice(OpenChoiceKind.Spells, $"Mystic Arcanum: one level-{lvl} spell", [])` when the advanced class is Warlock at an arcanum level. The advice service fills that choice with warlock spells of exactly `lvl`, recognised by its label prefix `Mystic Arcanum:`. Other Spells choices keep their current filling.

- [ ] **Step 1: Write the failing tests.**
  - `Planner_warlock_14_to_15_has_arcanum_choice`: the label is `Mystic Arcanum: one level-8 spell`.
  - `Advice_fills_arcanum_with_that_level`: every option is a level-8 warlock spell from the fake provider.
- [ ] **Step 2: Run** the filter. Expect FAIL.
- [ ] **Step 3: Implement.**
- [ ] **Step 4: Run** the filter. Expect PASS, and `dotnet build` with 0 warnings.
- [ ] **Step 5: Commit** with message `feat(advice): level-up plan lists the Mystic Arcanum pick`.

### Task 4: Library follows registered and removed books

**Files:**
- Create: `Features/Library/LibraryListInvalidator.cs`.
- Modify: `Features/Library/LibraryExtensions.cs` (register it), and `Features/Admin/BookRegistrationService.cs` plus the deletion path (`BookAdminService.DeleteAsync`, the delete endpoint's service) where no job end follows.
- Test: `DndMcpAICsharpFun.Tests/Library/BookLibraryTests.cs` or a new `LibraryListInvalidatorTests.cs`.

**Interfaces — Produces:**
- `public sealed class LibraryListInvalidator` is a singleton built from `IFusionCacheProvider` and `BookJobTracker`.
- It exposes `public void Invalidate()`, which removes key `"list"` from the `library` cache.
- It subscribes to `BookJobTracker.Ended`. Resolve it once at startup, for example from `AddBookLibrary` with an `IHostedService` or from the first use, so the subscription exists. Follow how `BookListCache` is created.
- `BookLibrary` uses the const `ListKey = "list"`.

- [ ] **Step 1: Write the failing tests.**
  - `Ended_clears_the_library_list`: put `"list"` in the cache, raise a job end on a tracker, and `"list"` is gone.
  - `Invalidate_without_entry_does_not_throw`.
  - `Registration_clears_the_library_list`: through the registration service, or by asserting that `Invalidate` was called.
- [ ] **Step 2: Run** the filter. Expect FAIL.
- [ ] **Step 3: Implement.** Add the new service to `FullContainerScopeValidationTests` if `AddBookLibrary` is replicated there.
- [ ] **Step 4: Run** the filter. Expect PASS, and `dotnet build` with 0 warnings.
- [ ] **Step 5: Commit** with message `fix(library): new and removed books show at once`.

### Task 5: Integration

- [ ] **Step 1:** Run the full suite with Docker: `dotnet test`. Everything must pass.
- [ ] **Step 2:** Rebuild the app, `docker compose -f docker-compose.yml up -d --build app`, then check live:
  - MCP `build_encounter` for a level 3 party with theme "goblin" returns goblinoids.
  - MCP `plan_level_up` for Warlock 10 lists the Arcanum choice with 6th-level spells.
  - The Library still lists all books after the restart.
- [ ] **Step 3:** Tick `tasks.md` and update the roadmap leftovers line, then commit.
