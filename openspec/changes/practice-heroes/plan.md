# Practice Heroes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Heroes without a campaign, level-1 creation, a deterministic step-by-step level-up engine (single class, then
multiclass with class-mix edits), and an end summary.

**Architecture:** `Hero` gains `UserId` + `PracticeEdition` and an optional `CampaignId`; ownership moves from the
campaign join to `Hero.UserId`. The sheet JSON gains the origin, base scores, an ordered `LevelHistory` and an optional
frozen `Baseline`. A new `Features/LevelUp/` engine plans one step (due choices + cited options) and replays a history
into a sheet, reading class data through a cached `IClassDataSource` (entity store + `StructuredTables` class tables)
and reusing `LevelUpPlanner`, `EntityOptionProvider`, `SpellAccess`, `MulticlassSpellcasting`, `MulticlassRules`.
Blazor pages: creation `/heroes/new`, hero page also at `/heroes/{id}`, a level-up wizard and a Summary tab.

**Tech Stack:** .NET 11, EF Core + Npgsql, Blazor Server, FusionCache, xunit v3 + AwesomeAssertions, Testcontainers.

**Spec:** `openspec/changes/practice-heroes/specs/practice-heroes/spec.md`, design
`openspec/changes/practice-heroes/design.md` (owner decisions and accepted calls at its end).

## Global Constraints

- Edition is `DndVersion.Edition2014` / `Edition2024`; UI shows "2014" / "2024".
- No language model anywhere in the engine or creation; every offered feat, spell, subclass, species, background and
  class-specific option comes from the corpus for the hero's edition and carries its source (`CitedOption`). If a list
  has nothing in the corpus, the choice becomes a free-text field labelled "Not in the books on file: type your pick".
- Engine-owned sheet fields: `MaxHitPoints`, `Classes`, ability totals, `SpellSlots`, `SpellcastingAbility`,
  `SpellSaveDC`, `SpellAttackBonus`, `SpellsKnown`, `Features`, `ArmorProficiencies`, `WeaponProficiencies`,
  `ToolProficiencies`, `SkillProficiencies`, `Languages`. Never touched: `CurrentHitPoints` (except set to max when a
  practice hero is created), `UsedSpellSlots`, `Equipment`, `WornArmor`, `ArmorClass`, `Speed`, `Initiative`, `Alignment`,
  `ExperiencePoints`, `ResolvedChoices`.
- HP: level 1 of the first class = hit-die faces + CON mod; every later level = `faces/2 + 1` + CON mod, minimum 1 per
  level; recomputed from the total CON on every replay.
- Point buy: 27 points, scores 8–15, cost 8:0 9:1 10:2 11:3 12:4 13:5 14:7 15:9. Standard array: 15, 14, 13, 12, 10, 8.
- Ability totals cap at 20 (Epic Boon +1 may reach 30 in 2024).
- Ownership: every hero read/write is scoped by `Hero.UserId`; another user's hero id behaves as not found.
- Subagents: Serena for all code edits, `replace_content` in LITERAL mode only, check `git diff` per file before each
  commit; never `git stash`; never touch `Config/*`, `.env`, `.vscode/*`, `.claude/*`; stage files by name.
- Tests: `dotnet test --project DndMcpAICsharpFun.Tests --filter-class "*X*"` for one area (`--filter "~X"` runs
  nothing); persistence tests need Docker; every async test call passes `TestContext.Current.CancellationToken`.
- UI: theme tokens only (no new colours), window never scrolls (inner lists scroll), phone breakpoint 820px, buttons
  disabled while a step is saving.
- No HTTP endpoints are added (Blazor only), so `DndMcpAICsharpFun.http` does not change.

## Review Focus

1. A class or subclass the corpus lacks for that edition (homebrew name, 2024 Artificer): the step shows "X is not in
   the 2024 books on file" and offers nothing invented; no exception reaches the page. Test in Task 4.
2. Qdrant or the database is down mid-step: the page shows an error and nothing is half-saved (no snapshot, history
   unchanged). Test in Task 6 (engine throws → wizard keeps state) and Task 4 (replay is pure, no partial writes).
3. After removing a class, some steps have unanswered due choices: the wizard walks those pending steps first and
   cannot advance past them. Test in Task 7.
4. Target level outside 1–20, or below the current level, or a hero already at 20: refused with a message. Test in
   Task 4 (engine refuses a step past 20) and Task 6 (target validation).
5. Opening another user's practice hero by URL (`/heroes/123`) shows "Hero not found". Test in Task 1.

---

### Task 1: Heroes without a campaign (domain, migration, ownership)

**Files:**

- Modify: `Domain/Hero.cs`, `Infrastructure/Persistence/AppDbContext.cs`, `Features/Campaigns/HeroRepository.cs`
- Modify (ownership joins only): every `Heroes`→`Campaigns` ownership join in `Features/` (found by
  `search_for_pattern` on `h.CampaignId equals c.Id`), including `CharacterResolutionService`, `LevelUpAdviceService`,
  `BuildCritiqueService`, `Combat*`, `McpEditionRules`, `EncounterDesignService`, `ChatRepository` where they check a
  hero's owner
- Create: migration `HeroOwnerAndPracticeEdition`
- Test: `DndMcpAICsharpFun.Tests/Persistence/PracticeHeroRepositoryTests.cs`

**Interfaces:**

- Produces: `Hero(long Id, long? CampaignId, string Name, DateTime CreatedAt)` with init properties
  `long UserId` and `DndVersion? PracticeEdition`; `HeroWithCampaign(Hero Hero, string? CampaignName)`;
  `HeroRepository.CreatePracticeAsync(long userId, string name, DndVersion edition, CharacterSheet sheet) → Task<long>`;
  `HeroRepository.GetForUserAsync(long heroId, long userId) → Task<(Hero Hero, DndVersion Edition)?>` (edition =
  campaign's edition, else `PracticeEdition`); `HeroRepository.MoveToCampaignAsync(long heroId, long campaignId, long userId)
  → Task<MoveResult>` with `enum MoveResult { Moved, NotFound, EditionMismatch, AlreadyInCampaign }`;
  `GetSnapshotWithEditionForUserAsync` returns the effective edition for practice heroes too.

- [ ] **Step 1: Write failing persistence tests**: `CreatePractice_ListsWithNullCampaignName`,
  `GetForUser_OtherUsersHero_ReturnsNull`, `MoveToCampaign_SameEdition_Moves` (afterwards `CampaignId` set,
  `PracticeEdition` null), `MoveToCampaign_OtherEdition_ReturnsEditionMismatch`, `SnapshotWithEdition_PracticeHero_UsesPracticeEdition`,
  `ExistingCampaignHero_UserIdBackfilledFromCampaign` (insert via the migrated schema helper, assert `UserId`).
- [ ] **Step 2: Run** `--filter-class "*PracticeHeroRepositoryTests*"` → compile failure.
- [ ] **Step 3: Implement.** Migration adds `UserId bigint NOT NULL` (backfilled with
  `UPDATE "Heroes" h SET "UserId" = c."UserId" FROM "Campaigns" c WHERE c."Id" = h."CampaignId"` before the NOT NULL),
  `PracticeEdition` nullable int, `CampaignId` nullable, index on `UserId`. `CreateAsync(campaignId, name)` sets
  `UserId` from the campaign. Every ownership check uses `h.UserId == userId`; campaign-scoped listings keep
  `CampaignId`. `DeleteAsync` scopes by `UserId`.
- [ ] **Step 4: Run** the new tests and `--filter-class "*Hero*"`, `"*Resolution*"`, `"*CharacterAdvice*"` → PASS.
- [ ] **Step 5: Commit** `feat(heroes): heroes may exist without a campaign`.

### Task 2: Sheet origin, base scores, level history; ability-score rules

**Files:**

- Modify: `Domain/CharacterSheet.cs`
- Create: `Domain/LevelStep.cs`, `Features/LevelUp/AbilityScoreRules.cs`, `Features/LevelUp/OriginRules.cs`
- Test: `DndMcpAICsharpFun.Tests/LevelUp/AbilityScoreRulesTests.cs`, `.../LevelUp/OriginRulesTests.cs`,
  `.../Persistence/HeroSnapshotLevelHistoryRoundTripTests.cs`

**Interfaces:**

- Produces on `CharacterSheet`: `AbilityScores? BaseScores`, `HeroOrigin? Origin`, `List<LevelStep> LevelHistory`
  (default empty), `CharacterSheet? Baseline` (null for practice heroes; omitted from JSON when null).
- `public sealed record AbilityScores(int Str, int Dex, int Con, int Int, int Wis, int Cha)`.
- `public sealed class HeroOrigin { string Species; string Background; string ScoreMethod /* "array"|"pointbuy"|"manual" */;
  Dictionary<string,int> Increases /* "STR"→2 */; string? OriginFeat; bool CustomOrigin }`.
- `public sealed class LevelStep { int Level; string Class; int ClassLevel; Dictionary<string,string> Choices }`.
  Choice keys: `subclass`, `asi` (`"STR+2"`, `"STR+1,CON+1"` or `"feat:<name>"` optionally `"feat:<name>|CON+1"`),
  `fightingStyle`, `expertise`, `invocations`, `metamagic`, `maneuvers`, `skills`, `cantrips`, `spells` (comma-separated
  names), `swapOut`/`swapIn` (optional), `epicBoon`.
- `AbilityScoreRules.PointBuyCost(AbilityScores) → int`; `AbilityScoreRules.Validate(string method, AbilityScores) →
  string?` (null = ok, else the message, e.g. "3 points over the 27-point budget");
  `AbilityScoreRules.StandardArray = [15,14,13,12,10,8]`.
- `OriginRules.SpeciesIncreases2014(RaceFields) → IReadOnlyDictionary<string,int>` (fixed bonuses; empty when the race
  only has a "choose" block); `OriginRules.Background2024(string background) → (string[] Abilities, string OriginFeat)?`
  from a hand table of the 16 PHB 2024 backgrounds; `OriginRules.ValidateIncreases(DndVersion, HeroOrigin) → string?`
  (2024: +2/+1 or +1/+1/+1 among the background's three; 2014 custom origin: +2/+1 on different scores).

- [ ] **Step 1: Failing tests**: `PointBuy_27Points_Ok`, `PointBuy_Over_ReportsPoints` (15,15,15,15,8,8 → "9 points
  over"), `PointBuy_ScoreAbove15_Refused`, `Array_MustBeAPermutation`, `Background2024_Acolyte` → (INT, WIS, CHA) and
  "Magic Initiate (Cleric)", `Increases2024_NotInBackgroundAbilities_Refused`, `Species2014_Dwarf_Hill` parses the
  5etools `ability` element to CON+2 (+ WIS+1 for the subrace when given), round-trip of a sheet with history, baseline
  and origin through the `CharacterJson` column (persistence test).
- [ ] **Step 2: Run** → FAIL. **Step 3: Implement.** **Step 4: Run** → PASS.
- [ ] **Step 5: Commit** `feat(heroes): origin, base scores and level history on the sheet`.

### Task 3: Cached class data source

**Files:**

- Create: `Features/LevelUp/IClassDataSource.cs`, `Features/LevelUp/ClassDataSource.cs`,
  `Features/LevelUp/ClassSpecificOptions.cs`, `Features/LevelUp/LevelUpServiceCollectionExtensions.cs`
- Modify: `Program.cs` and `FullContainerScopeValidationTests.BuildServiceCollection` (`services.AddLevelUp()` in both)
- Test: `DndMcpAICsharpFun.Tests/LevelUp/ClassDataSourceTests.cs`, `.../LevelUp/ClassSpecificOptionsTests.cs`

**Interfaces:**

- `public sealed record ClassData(string Name, DndVersion Edition, ClassFields Fields, IReadOnlyList<ProgressionRow> Table)`;
  `public sealed record ProgressionRow(int Level, int? Cantrips, int? SpellsKnown, int? Prepared, int? InvocationsKnown)`
  parsed from the `<book>.table.<class>` rows (columns "Cantrips Known"/"Cantrips", "Spells Known", "Prepared Spells",
  "Invocations Known"/"Eldritch Invocations"); edition table selection as `CharacterResolutionService.TablesBySuffix`.
- `IClassDataSource`:
  `Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct)`;
  `Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct)`;
  `Task<IReadOnlyList<CitedOption>> OptionsAsync(ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)`
  with `enum ChoiceListKind { Subclass, Feat, EpicBoon, Spell, Cantrip, FightingStyle, Metamagic, Invocation, Maneuver, Species, Background }`.
- Caching: FusionCache, key `levelup:{kind}:{edition}:{class}:{level}`, 6 h; a null class is cached 5 min.
- `ClassSpecificOptions.Names(ChoiceListKind, DndVersion) → IReadOnlyList<string>`: hand lists of fighting styles,
  metamagic, maneuvers; invocations come from Lore entities with category "Eldritch Invocations"; 2024 fighting styles and
  Epic Boons are Feat entities whose names match the hand list / start with "Boon of". Each name is kept only when an
  entity with that exact name exists in the edition (its source becomes the citation).

- [ ] **Step 1: Failing tests** with the existing retrieval/DB test doubles: `Sorcerer2014_Table_HasCantripsAndSpellsKnown`
  (level 1 → 4 cantrips, 2 known), `Sorcerer2024_Table_UsesPreparedColumn`, `UnknownClass_ReturnsNull`,
  `SecondCall_IsServedFromCache` (retrieval called once), `Metamagic2014_KeepsOnlyNamesInCorpus`.
- [ ] **Steps 2–4:** run → FAIL, implement, run → PASS.
- [ ] **Step 5: Commit** `feat(levelup): cached class data source`.

### Task 4: Level-up engine, single class

**Files:**

- Create: `Features/LevelUp/LevelUpEngine.cs`, `Features/LevelUp/LevelUpModels.cs`
- Test: `DndMcpAICsharpFun.Tests/LevelUp/LevelUpEngineTests.cs` (fake `IClassDataSource` with Fighter, Wizard,
  Sorcerer, Rogue data for both editions)

**Interfaces:**

- `public sealed record StepChoice(string Key, OpenChoiceKind Kind, string Label, int Count, IReadOnlyList<CitedOption> Options, bool FreeText)`.
- `public sealed record StepPlan(int Level, string Class, int ClassLevel, int HpGain, IReadOnlyList<FeatureGain> Features,
  IReadOnlyList<StepChoice> Choices, IReadOnlyList<string> Notes)`.
- `public sealed record ReplayResult(CharacterSheet Sheet, IReadOnlyList<DroppedChoice> Dropped,
  IReadOnlyList<PendingChoice> Pending, IReadOnlyList<string> Warnings)`;
  `DroppedChoice(int Level, string Key, string Value, string Reason)`; `PendingChoice(int Level, string Key)`.
- `LevelUpEngine(IClassDataSource data, LevelUpPlanner planner)`:
  `Task<StepPlan> PlanStepAsync(CharacterSheet sheet, string className, DndVersion edition, CancellationToken ct)`;
  `Task<ReplayResult> ReplayAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)` (pure: returns a new
  sheet, never mutates the input); `Task<ReplayResult> ApplyStepAsync(CharacterSheet sheet, LevelStep step, DndVersion edition, CancellationToken ct)`
  (append + replay; throws `ArgumentException` past level 20 or when a due choice is missing).
- Replay start: practice heroes from `Origin` + `BaseScores`; campaign heroes from a copy of `Baseline` (steps only
  append; baseline fields kept). Due choices per step come from `LevelUpPlanner.Plan` plus: `skills` at the hero's level 1
  (class `startingProficiencies` choose list), `cantrips`/`spells` counts from the table row differences (known casters;
  2024 Bard/Ranger/Sorcerer/Warlock use the "Prepared Spells" difference; Wizard: 2 spellbook spells per level, 6 at level 1;
  Cleric/Druid/Paladin and 2014 Wizard preparation: no pick), `epicBoon` at 2024 level 19 instead of `asi`.
- Derived: as in Global Constraints; spell DC = 8 + PB + mod, attack = PB + mod, slots via `MulticlassSlotTableSeeder`.

- [ ] **Step 1: Failing tests**: `Fighter4_OffersAsiOrFeat_WithSources`, `Fighter5_NoChoices_ExtraAttackFeature`,
  `Wizard1_SixSpellbookSpellsAndThreeCantrips`, `Sorcerer2014_Level2_OneNewSpellKnown`, `Hp_Fighter1Con14_Is12_Fighter2_Is19`,
  `RaisingCon_RecomputesHpForAllLevels`, `Replay_IsDeterministic` (two replays → equal JSON), `Replay_DoesNotTouchCurrentHpOrEquipment`,
  `Level21_Refused`, `MissingDueChoice_Refused`, `UnknownClass_NoteAndNoOptions` (Review Focus 1),
  `Edition2024_Level19_OffersEpicBoon`, `CampaignBaseline_Fighter5_NextStepIsLevel6_BaselineFeaturesKept`.
- [ ] **Steps 2–4:** run → FAIL, implement, run → PASS.
- [ ] **Step 5: Commit** `feat(levelup): deterministic level-up engine (single class)`.

### Task 4b: Spell progressions in the book data (owner decision 2026-12-12)

Why: the book extractor builds classes/subclasses from PDF text and never reads their spellcasting tables, and the
5etools fill-fields step skips every `programmatic` entity, so `cantripProgression`/`spellsKnownProgression`/
`casterProgression`/`subclassTableGroups` are missing from `books/canonical/*.json` (all 174 subclasses; most classes).
The fix lives in the data so a Qdrant rebuild reproduces it.

**Files:**

- Modify: `Features/Ingestion/FivetoolsIngestion/FieldFillAllowlist.cs`, `EntityFieldFillService.cs`,
  `Domain/Entities/Fields/ClassFields.cs`, `Domain/Entities/Fields/SubclassFields.cs`, `Features/LevelUp/LevelUpEngine.cs`
- Delete: `Features/LevelUp/ThirdCasterTables.cs` (and its tests become data-driven)
- Modify (data): `books/canonical/<official books>.json` via `POST /admin/books/{id}/fill-fields` (or the service directly)
- Test: `DndMcpAICsharpFun.Tests/Entities/Admin/EntityFieldFillServiceTests.cs`, `.../LevelUp/LevelUpEngineTests.cs`

**Interfaces / rules:**

- Allowlist: Class adds `cantripProgression`, `spellsKnownProgression`, `preparedSpells`, `spellsKnownProgressionFixed`;
  Subclass adds `cantripProgression`, `spellsKnownProgression`.
- `EntityFieldFillService`: programmatic entities of type Class or Subclass ARE filled, but only with the
  progression subset (`casterProgression`, `cantripProgression`, `spellsKnownProgression`, `preparedSpells`,
  `spellsKnownProgressionFixed`, `subclassTableGroups`, `spellcastingAbility`) and only when missing — never
  overwriting. Other programmatic types stay skipped.
- `ClassFields`/`SubclassFields` expose `CasterProgression`, `CantripProgression`, `SpellsKnownProgression`,
  `SubclassTableGroups` (JsonElement where shapes vary).
- Engine: Eldritch Knight / Arcane Trickster (and any subclass with progression data) read counts from
  `SubclassFields` — 2014 `cantripProgression`/`spellsKnownProgression`, 2024 the `subclassTableGroups` "Spells
  Prepared" column; class tables keep priority for classes. Cite the subclass entity's source.
- Owner (2026-12-12): no re-ingest. Run the fill code locally against `books/canonical/*.json` with the local
  `5etools/` data (no admin endpoint, no container), check the diff touches only those fields, commit the canonical
  JSON. The live Qdrant `dnd_entities` records get only a payload update of the same fields (set-payload, no
  re-embedding, no GPU) if the owner agrees; a future rebuild reads them from the JSON.

- [ ] **Step 1: Failing tests**: `FillFields_ProgrammaticSubclass_GetsMissingProgressionOnly`,
  `FillFields_ProgrammaticClass_ExistingFieldNotOverwritten`, `FillFields_ProgrammaticSpell_StillSkipped`,
  engine `EldritchKnight2014_Fighter3_CountsFromSubclassData`, `ArcaneTrickster2024_Rogue3_PreparedFromTableGroups`.
- [ ] **Steps 2–4:** run → FAIL, implement, run → PASS; delete ThirdCasterTables.
- [ ] **Step 5:** run fill on the books, verify with a script that only allowlisted keys were added, commit
  `data(canonical): spell progressions for classes and subclasses from 5etools`.
- [ ] **Step 6:** (owner agreed) `POST /admin/books/{id}/ingest-entities` for each changed book (re-embeds entities from the
  JSON; brief GPU embedding, no extraction); spot-check Eldritch Knight. The programmatic extraction path runs the fill
  after rewriting a canonical, so a re-extraction keeps these fields.
- [ ] **Step 7: Commit** code `feat(ingestion): fill spell progressions on programmatic classes and subclasses`.

### Task 5: Practice group, creation page, hero page without a campaign

**Files:**

- Modify: `CompanionUI/Pages/Heroes.razor`, `CompanionUI/Pages/Campaigns/HeroDetail.razor` (add
  `@page "/heroes/{HeroId:long}"`, `CampaignId` optional, edition from `GetForUserAsync`, back link to `/heroes` for practice
  heroes, "Move to campaign" select limited to same-edition campaigns), `wwwroot/app.css`
- Create: `CompanionUI/Pages/HeroCreate.razor` (`/heroes/new`), `CompanionUI/Components/LevelStepPanel.razor`
  (renders one `StepPlan`: options as selects/checkbox lists limited to `Count`, free text when `FreeText`)
- Test: `DndMcpAICsharpFun.Tests/LevelUp/HeroCreationServiceTests.cs`; create `Features/LevelUp/HeroCreationService.cs`

**Interfaces:**

- `HeroCreationService.CreateAsync(long userId, NewHeroInput input, CancellationToken ct) → Task<CreateResult>`;
  `NewHeroInput(string Name, DndVersion Edition, string Species, string Background, string Class, string ScoreMethod,
  AbilityScores Scores, Dictionary<string,int> Increases, bool CustomOrigin, Dictionary<string,string> Level1Choices)`;
  `CreateResult(long? HeroId, string? Error)`. Validates with Task 2 rules, applies level 1 through `ApplyStepAsync`, saves
  via `CreatePracticeAsync` with snapshot label "Level 1 (<Class> 1)".

- [ ] **Step 1: Failing tests**: `Create_PointBuyOverBudget_ReturnsErrorAndSavesNothing` (spec scenario),
  `Create_2024Background_AppliesIncreases_KeepsBaseScores` (spec scenario), `Create_Fighter_SavesLevel1WithHp`,
  `Create_MissingName_Error`.
- [ ] **Steps 2–4:** run → FAIL, implement service + pages, run → PASS.
- [ ] **Step 5:** Heroes page: a "Practice" group (cards link to `/heroes/{id}`) above campaign heroes, and a
  "New practice hero" button. Creation page: one screen, origin form left, level-1 `LevelStepPanel` right; at ≤820px
  stacked.
- [ ] **Step 6:** Hero page "Delete hero" button (owner request 2026-12-12) for practice AND campaign heroes: inline
  confirm ("Delete <name> and all its saved levels? This can't be undone." → Delete / Cancel), calls
  `HeroRepository.DeleteAsync(heroId, userId)` (already owner-scoped), then navigates to `/heroes` (practice) or
  `/campaigns/{id}` (campaign hero). Persistence test `Delete_RemovesHeroAndSnapshots_LeavesCampaign` and
  `Delete_OtherUsersHero_NoOp`.
- [ ] **Step 7: Commit** `feat(heroes): practice heroes, level-1 creation and hero delete`.

### Task 6: Step-by-step level-up wizard

**Files:**

- Create: `CompanionUI/Components/LevelUpWizard.razor`, `Features/LevelUp/HeroLevelUpService.cs`
- Modify: `CompanionUI/Pages/Campaigns/HeroDetail.razor` (Level up tab hosts the wizard; the old candidate cards are
  removed, the "Ask the assistant to recommend" link stays), `wwwroot/app.css`
- Test: `DndMcpAICsharpFun.Tests/LevelUp/HeroLevelUpServiceTests.cs`

**Interfaces:**

- `HeroLevelUpService.NextAsync(long heroId, long userId, CancellationToken ct) → Task<StepPlan?>` (null at 20);
  `HeroLevelUpService.CommitStepAsync(long heroId, long userId, LevelStep step, CancellationToken ct) → Task<ReplayResult>`
  (replays, then saves one snapshot labelled "Level N (<Class> M)"; nothing saved when replay throws);
  campaign heroes without history get `Baseline` = a copy of their current sheet on first use.
- Wizard: target level input (current+1..20, default current+1), current step panel, Next (disabled while busy),
  steps with no choices auto-commit until a step needs input or the target is reached, a compact list of taken levels.

- [ ] **Step 1: Failing tests**: `Commit_SavesOneSnapshotPerLevel`, `Commit_EngineThrows_NothingSaved` (Review Focus 2),
  `Next_AtLevel20_ReturnsNull`, `CampaignHero_FirstUse_CreatesBaselineFromCurrentSheet` (spec scenario),
  `OtherUser_Unauthorized`.
- [ ] **Steps 2–4:** run → FAIL, implement, run → PASS.
- [ ] **Step 5: Commit** `feat(levelup): step-by-step level-up wizard`.

### Task 7: Multiclass in the engine and class-mix edits

**Files:**

- Modify: `Features/LevelUp/LevelUpEngine.cs`, `Features/Resolution/MulticlassRules.cs` (2014 also requires the
  current classes' prerequisites, PHB 2014 p.163), `Features/LevelUp/HeroLevelUpService.cs`
- Test: `DndMcpAICsharpFun.Tests/LevelUp/MulticlassEngineTests.cs`, `.../Resolution/MulticlassRulesTests.cs` (add)

**Interfaces:**

- `LevelUpEngine.ClassOptions(CharacterSheet sheet, DndVersion edition) → IReadOnlyList<ClassOption>`;
  `ClassOption(string Class, bool Allowed, string Reason)` (reason "needs Charisma 13" style from `MulticlassRules.Requirement`).
- Edits (all return `ReplayResult`, all pure): `ChangeStepClassAsync(sheet, int level, string newClass, edition, ct)`,
  `RemoveClassAsync(sheet, string removed, string reassignTo, edition, ct)`; adding a class = changing a level's class.
  Only levels in `LevelHistory` are editable (never baseline levels).
- Replay with several classes: each step's `ClassLevel` recomputed; a stored choice is kept when the same key is due at
  that step's (class, class level), else listed in `Dropped` with reason "Sorcerer level removed" style; due keys without
  a value are `Pending`; a class whose prerequisites fail at the step it is first taken adds a `Warnings` entry, levels kept.
  Multiclass proficiencies from `MulticlassRules.MulticlassProficiencies`; slots via the combined caster table.
- Service: `ChangeStepClassAsync`/`RemoveClassAsync` on `HeroLevelUpService` save one snapshot labelled "Edited classes".

- [ ] **Step 1: Failing tests**: `Charisma12_SorcererNotOffered_NeedsCharisma13` (spec scenario),
  `RemovePaladin6Sorcerer2_ToPaladin_IsPaladin8_SorcererSpellsDropped_PaladinChoicesKept` (spec scenario),
  `ChangeLevel4ToWarlock_AsiDroppedAndInvocationsPending` (Review Focus 3), `Multiclass2014_RequiresCurrentClassPrereq`,
  `TwoFullCasters_UseCombinedSlots`, `BaselineLevels_NotEditable`.
- [ ] **Steps 2–4:** run → FAIL, implement, run → PASS.
- [ ] **Step 5: Commit** `feat(levelup): multiclass steps and class-mix edits`.

### Task 8: Multiclass in the wizard

**Files:**

- Modify: `CompanionUI/Components/LevelUpWizard.razor`, `wwwroot/app.css`

- [ ] **Step 1:** Each new step starts with "Take level N in:" radio list from `ClassOptions` (default: the class
  levelled last; disallowed classes shown disabled with their reason).
- [ ] **Step 2:** Taken-levels list: per tool-added level a "Change class" select; per class a "Remove" button that asks
  which class receives its levels; after an edit show the dropped choices list and route to pending steps before Next.
- [ ] **Step 3:** Build + `--filter-class "*LevelUp*"` green.
- [ ] **Step 4: Commit** `feat(levelup): multiclass in the level-up wizard`.

### Task 9: Hero summary

**Files:**

- Create: `Features/LevelUp/HeroSummaryService.cs`, `CompanionUI/Components/HeroSummaryPanel.razor`
- Modify: `CompanionUI/Pages/Campaigns/HeroDetail.razor` (new "Summary" tab; also shown by the wizard when the target is
  reached), `wwwroot/app.css`
- Test: `DndMcpAICsharpFun.Tests/LevelUp/HeroSummaryServiceTests.cs`

**Interfaces:**

- `HeroSummaryService(PopularBuildRepository builds).BuildAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
  → Task<HeroSummary>`; `HeroSummary(IReadOnlyList<string> Facts, IReadOnlyList<string> Strengths,
  IReadOnlyList<string> WeakSpots, PopularBuild? MatchingBuild)`.
- Facts: attacks per turn (1 + Extra Attack features: "Extra Attack" 2, "(2)"/"Two Extra Attacks" 3, "(3)"/"Three Extra
  Attacks" 4), Sneak Attack `ceil(rogue/2)d6`, Aura of Protection `+CHA mod (min 1)` within 10 ft (30 ft at Paladin 18),
  highest slot level × count, Pact Magic slots, spell save DC, max HP, proficiency bonus.
- Strengths/weak-spot rules (each one line): heavy armour + attacks ≥ 2 → "Front-line fighter"; any aura → "Protects
  allies nearby"; highest slot ≥ 5 → "Strong spellcaster"; Sneak Attack ≥ 5d6 → "Big single hits"; ≥ 4 skill
  expertise/proficiencies above 6 → "Skill expert"; CON mod ≤ 0 → weak "Fragile: low Constitution"; no armour
  proficiency → weak "Needs protection"; no spells and no ranged weapon proficiency → weak "Few ranged options".
- Matching build: same edition and same class set (case-insensitive); ties broken by the hero's subclass names appearing
  in the build's summary, how-it-works or progression text; null when none.
- "Ask the companion": link `/?prompt=` + "Write a play guide for hero snapshot {id} ({name}): how to play it each
  round, its strengths and its weak spots." (same pattern as the existing assistant link).

- [ ] **Step 1: Failing tests**: `Fighter11_ThreeAttacks`, `Paladin18_Aura30Feet_PlusChaMod`, `Rogue9_Sneak5d6`,
  `LowCon_FragileWeakSpot`, `Paladin6Warlock1Hexblade2014_MatchesHexadin` (spec scenario), `NoMatch_NullBuild`.
- [ ] **Steps 2–4:** run → FAIL, implement, run → PASS.
- [ ] **Step 5: Commit** `feat(heroes): hero summary with strengths and matching build`.

### Task 10: Verify

- [ ] **Step 1:** `dotnet build` (0 warnings) and the FULL `dotnet test --project DndMcpAICsharpFun.Tests` (Docker on).
- [ ] **Step 2:** `docker compose -f docker-compose.yml up -d --build app`, wait healthy, sign in `test`/`test`.
- [ ] **Step 3:** Browser at 1280 and 390 px: create a 2024 Fighter by point buy, level to 6 (ASI at 4, Extra Attack at 5
  auto), add a Wizard level at 7, remove it again, take it to 10; Summary tab; move it to a 2024 campaign; open a
  campaign hero's Level up tab (baseline). Check no window scroll and no sideways scroll; click and read inside one
  `browser_evaluate` with a 1.5 s wait.
- [ ] **Step 4:** Tick `tasks.md`; commit `docs(openspec): practice-heroes tasks done`.
