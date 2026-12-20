# Leftovers Dec 20 (b) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Four leftovers:

- entry search rows show their page;
- Tasha's Beast Master Companions is no longer a subclass, through a new `type` override;
- the level-up planner finds classes without an embedding and caches its listings;
- encounter monsters get chat cards.

**Architecture:** Each fix is local to one feature folder. The type override extends `OverrideMerger`. The planner
cache follows the `LibraryListInvalidator` pattern: a singleton `IBookListInvalidator` plus a `BookJobTracker.Ended`
subscription.

**Tech Stack:** .NET 11, Blazor Server, FusionCache, xunit v3, AwesomeAssertions, NSubstitute.

**Spec:** `openspec/changes/leftovers-dec20b/` (proposal.md, design.md, specs/*/spec.md)

## Global Constraints

- Work on `main`. Make one commit per task, ending with the line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- Use the Serena MCP tools for every code edit, including tests. Never edit code with Bash or Python.
- `dotnet build` must report 0 warnings; warnings are errors.
- Use no magic strings: parse enums once at the data boundary (`Enum.TryParse<EntityType>`), never `case "Rule":` in logic.
- Use FusionCache for any cache.
- Never read `Config/appsettings*.json` or `.env`.
- Run tests with `dotnet test --project DndMcpAICsharpFun.Tests --filter ...`. They need `dangerouslyDisableSandbox`.
- No HTTP route changes, so the `.http` and Insomnia files stay as they are.

## Review Focus

- A `type` override with a value in a different case (`"rule"`), or an unknown value. The first applies as Rule; the second is refused, and the entry is unchanged.
- A type override for an entry whose type is already that value. It is a no-op, with no drift reported.
- A planner class lookup with different case (`"ranger"`). Exact-name matching stays case-insensitive, as before.
- Cached listings after a book is registered or deleted. The next call reads them again.
- A `build_encounter` result whose group has no `monster` object, or one with no name. It is skipped without an exception.

---

### Task 1: Entry search rows show their page

**Files:**
- Modify: `CompanionUI/Pages/Library/ReaderContents.razor`
- Create or modify: a small pure helper for the row's page text, such as `public static string PageLabel(int pdfPage)` returning `"p. 217"`. Put it beside the Library code (for example `Features/Library/BookEntryText.cs`), because there is no bUnit.
- Test: `DndMcpAICsharpFun.Tests/Library/BookEntryTextTests.cs`

- [ ] Step 1: Write the failing test `PageLabel_shows_the_page` (`217` gives `"p. 217"`), and run it to see RED.
- [ ] Step 2: Implement the helper. Render it in each search result row as a third span with class `bookreader-contents-page`, after the type. Add a muted style for it in `wwwroot/app.css` next to `.bookreader-contents-type`.
- [ ] Step 3: Run the Library tests, then build.
- [ ] Step 4: Commit `feat(library): entry search rows show their page`.

### Task 2: Type override, and Beast Master Companions becomes a Rule

**Files:**
- Modify: `Features/Ingestion/Programmatic/OverrideMerger.cs`: in `GetCurrent` and `Set`, add the `type` field.
- Modify: `books/canonical/tce.overrides.json`: add one override.
- Test: `DndMcpAICsharpFun.Tests/Programmatic/OverrideMergerTests.cs`

**Interfaces:** `OverrideMerger.TrySet(e, "type", value, out why)`. The value is a JSON string. It is parsed with `Enum.TryParse<EntityType>(s, ignoreCase: true)` and must be `Enum.IsDefined`, because a bare number must be refused. The result is `e with { Type = parsed }`. `GetCurrent` returns the type's name as a JSON string. Use a const for the field name (`TypeField = "type"`), like `RelatedLoreField`.

- [ ] Step 1: Write the failing tests:
  - `Type_override_sets_the_entity_type` (`"Rule"` on a Subclass gives a Rule, with the same id and text);
  - `Type_override_ignores_case` (`"rule"`);
  - `Type_override_refuses_unknown_type` (`"Wizardry"` and `"7"` give null and a non-empty `why`);
  - `Type_override_reads_current_type` (`GetValue(e, "type")` gives `"Subclass"`).

  Run them to see RED.
- [ ] Step 2: Implement it. Check the code that applies overrides, and the drift and retire logic that compares `extracted`. Make sure that path works for `type` the same way it does for `name`, with no special case.
- [ ] Step 3: Add the override to `tce.overrides.json`, keeping the file's existing formatting and order:
  - `entityId: tce.subclass.beast-master-companions`
  - `field: type`
  - `value: Rule`
  - `extracted: Subclass`
  - `reason: "optional Beast Master feature (Primal Companion), not a subclass"`
  - `at`: the current UTC time
  - `extractedAbsent: false`
- [ ] Step 4: Run the `OverrideMerger`, `Programmatic` and `EntityOptionProvider` tests, then build.
- [ ] Step 5: Commit `fix(data): Beast Master Companions is a rule, not a subclass (type override)`.
- (The controller applies the TCE overrides live after a rebuild. The implementer does not call live endpoints.)

### Task 3: Faster level-up planner

**Files:**
- Modify: `Features/CharacterAdvice/LevelUpAdviceService.cs`. The class lookup at about lines 115-131 and the current-subclass lookup at about lines 154-172 change from `SearchDiagnosticAsync` to `retrieval.ListFullAsync(query with { Name = <name> }, ct)`, then the same case-insensitive name and edition match. Read `Features/LevelUp/ClassDataSource.FindExactAsync` (about line 159) and copy its approach, including any name-variant handling it does.
- Modify: `Features/CharacterAdvice/EntityOptionProvider.cs`. Cache the results of its `ListAsync` and `ListFullAsync` calls in a named FusionCache `"level-up-options"`, for 1 hour. The key is a stable string of the whole query plus the cap. Cache only non-empty results.
- Create: `Features/CharacterAdvice/LevelUpOptionsInvalidator.cs`. It is a singleton `IBookListInvalidator` that clears the cache (`RemoveByTag` or `Clear`) and subscribes to `BookJobTracker.Ended`, like `Features/Library/LibraryListInvalidator.cs`. Register it in `CharacterAdviceServiceCollectionExtensions`, with the named cache. `FullContainerScopeValidation` must stay green.
- Tests: `LevelUpAdviceServiceTests` (the fakes must now serve `ListFullAsync` for classes) and a new `LevelUpOptionsCacheTests`.

- [ ] Step 1: Write the failing tests:
  - `Class_lookup_does_not_use_semantic_search`: a fake whose `SearchDiagnosticAsync` throws still plans Ranger 2→3;
  - `Option_listing_is_read_once_while_cached`: two plans make one `ListFullAsync` call per query;
  - `Book_change_clears_option_cache`: after `Invalidate()`, the listing is read again.

  Run them to see RED.
- [ ] Step 2: Implement it. Update the existing fakes so they answer `ListFullAsync` by `Name`/`Type`/`Edition`. Keep every existing test's meaning.
- [ ] Step 3: Grep the plan path (`LevelUpAdviceService`, `EntityOptionProvider`, `LevelUpPlanner`) for remaining `SearchAsync` or `SearchDiagnosticAsync` calls. List each in the report with what it does. Don't change them.
- [ ] Step 4: Run the `CharacterAdvice`, `LevelUp` and `FullContainerScopeValidation` filters, then build.
- [ ] Step 5: Commit `perf(advice): exact class lookup without embedding; cached option listings`.

### Task 4: Encounter monsters get cards

**Files:**
- Modify: `Features/Chat/ChatCards.cs` (`Pick`). When the root is an object with a `groups` array, add `groups[i].monster` through `Add` with type Monster. The type is parsed once; `Add` gets an optional default type used when the JSON has none.
- Test: `DndMcpAICsharpFun.Tests/Chat/ChatCardsTests.cs`

- [ ] Step 1: Write the failing tests. Use a `build_encounter`-shaped result: `{"difficulty":"Medium",...,"groups":[{"monster":{"id":"mm14.monster.goblin","name":"Goblin","cr":0.25,...},"count":4},{"monster":{"id":"mm14.monster.hobgoblin","name":"Hobgoblin",...},"count":1}]}`.
  - `Encounter_monsters_get_cards`: an answer naming both picks both ids.
  - `Encounter_group_without_monster_is_skipped`: no exception.

  Run them to see RED.
- [ ] Step 2: Implement it.
- [ ] Step 3: Run the `Chat` tests, then build.
- [ ] Step 4: Commit `feat(chat): cards for monsters in built encounters`.

### Task 5: Wrap-up (controller)

- [ ] Run the full suite and rebuild the container. Apply the TCE overrides (Admin ▸ Books or `POST /admin/books/{id}/apply-overrides`).
- [ ] Check live:
  - a Ranger 2→3 plan lists 8 archetypes;
  - cold and warm planner times;
  - a reader search for "regional effects" shows pages;
  - a chat or MCP encounter answer has cards (or the card picker on a real result).
- [ ] Tick `tasks.md` and update the roadmap leftovers line.
