# Edition-Aware Companion Tools Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make `generate_npc`, `generate_npc_party`, `plan_level_up`, `recommend_build`, `critique_build`,
`resolve_character_feature`, `multiclass_prerequisites` and `calculate_crafting` answer in the chosen edition (2014 or
2024), with 2024 data from our 2024 books.

**Architecture:** Services take an explicit `DndVersion edition`; the chat lambdas decide it (hero → hero's campaign,
campaign → campaign, else chat edition). Per-edition data (NPC menus, multiclass rules, slot tables, crafting maths)
lives beside the 2014 data, selected by edition. 2014 paths stay byte-for-byte the same.

**Tech Stack:** .NET 10, EF Core/Npgsql, Qdrant entity retrieval, xUnit + FluentAssertions + NSubstitute,
Testcontainers Postgres.

**Spec:** `openspec/changes/edition-aware-companion-tools/design.md` and
`specs/edition-aware-companion-tools/spec.md` — read both before starting a task.

## Global Constraints

- Warnings are errors (`Directory.Build.props`); `dotnet build` must report 0 warnings.
- Edit code with Serena tools (project rule); work directly on `main`; commit per task.
- A 2014 answer SHALL be unchanged: every existing test keeps passing unmodified, unless a task names the test.
- Never invent 2024 numbers: every 2024 value comes from `books/canonical/{phb24,dmg24,mm24}.json`, local `5etools/`
  XPHB/XDMG/XMM data, or a page image of the 2024 PDF; the task's test cites where it came from.
- Books are frozen: fix canonical text only through `books/canonical/<slug>.overrides.json` (+ `apply-overrides`),
  never by re-extraction.
- Edition values: `DndVersion.Edition2014` / `DndVersion.Edition2024`; entity filters use `edition.ToString()`.
- `dotnet` commands need `dangerouslyDisableSandbox: true` (git-crypt); persistence tests need Docker.

## Review Focus

- Artificer (or another 2014-only class) on a hero in a 2024 campaign → an honest "not in the 2024 books" result, not
  2014 data and not an exception. Test in Task 5.
- A hero whose campaign is 2024 but whose sheet names 2014 subclass spellings (e.g. a renamed subclass) → resolves via
  the 2024 entity or says not found; never silently uses phb14. Test in Task 6.
- `calculate_crafting` in 2024 with a rarity the DMG 2024 table lacks, or `crafters` = 0/negative → error message,
  as in 2014. Test in Task 2.
- NPC archetype the model passes in 2014 spelling during a 2024 chat ("Veteran", "Thug") → mapped to the 2024 name,
  not "not in corpus". Test in Task 3.
- `multiclass_prerequisites` general form (`heroSnapshotId` 0) in a 2024 chat → 2024 rule text. Test in Task 4.

---

### Task 1: Snapshot with its campaign's edition

**Files:**
- Modify: `Features/Campaigns/HeroRepository.cs`
- Test: `DndMcpAICsharpFun.Tests/Campaign/HeroRepositoryTests.cs` (existing file; add tests)

**Interfaces:**
- Produces: `Task<(HeroSnapshot Snapshot, DndVersion Edition)?> GetSnapshotWithEditionForUserAsync(long snapshotId, long userId)`
  — same ownership chain as `GetSnapshotForUserAsync`; `null` when not found or not owned.

- [ ] **Step 1: Write failing tests** `GetSnapshotWithEdition_returns_campaign_edition` (campaign `Edition2024` →
  tuple edition `Edition2024`, snapshot id matches) and `GetSnapshotWithEdition_null_for_other_user`.
- [ ] **Step 2: Run** `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~HeroRepositoryTests"` — FAIL (method missing).
- [ ] **Step 3: Implement** with one query joining snapshot → hero → campaign (filter `campaign.UserId == userId`).
- [ ] **Step 4: Run** the same filter — PASS.
- [ ] **Step 5: Commit** `feat(campaigns): hero snapshot with its campaign's edition`.

### Task 2: 2024 crafting (data check, overrides, maths)

**Files:**
- Modify: `Features/Crafting/CraftingMath.cs`
- Modify: `books/canonical/phb24.overrides.json` (and `dmg24.overrides.json` if its crafting entity is cut)
- Test: `DndMcpAICsharpFun.Tests/Crafting/CraftingMathTests.cs` (existing; add)

**Interfaces:**
- Produces: `NonmagicalCraft2024 CraftNonmagical2024(int purchaseCostGp, int crafters = 1)` with record
  `NonmagicalCraft2024(int MaterialsGp, int Days, int Crafters)`; `MagicItemCraft2024 CraftMagicItem2024(Rarity rarity)`
  with record `MagicItemCraft2024(Rarity Rarity, int Days, int GoldCostGp)`.

- [ ] **Step 1: Verify the rules on the page images.** Find the PHB 2024 "Crafting" pages (entities
  `phb24.rule.crafting-nonmagical-items`, `phb24.rule.crafting-equipment`, `phb24.rule.time`; their `page`) and the
  DMG 2024 "Crafting Magic Items" table; render each page from the PDF under `books/` with
  `pdftoppm -f N -l N -r 110 -png` into the scratchpad and read it. Record: raw-material cost fraction, days formula,
  helper limit, and the rarity → days / GP table. If a value differs from the design's D5, the page wins; note it in
  the commit message.
- [ ] **Step 2: Fix the truncated canonical text** by adding overrides (`field: "fields.entries"`, full text from the
  page, `extracted` = current value) in `phb24.overrides.json` (and `dmg24` if needed), following the existing
  override entries' shape.
- [ ] **Step 3: Write failing tests** with the verified values, e.g. `CraftNonmagical2024(50)` → materials 25, days 5;
  `CraftNonmagical2024(55)` → days 6 (round up); two crafters halve the days (round up); helper limit enforced as
  printed; `CraftMagicItem2024(Rarity.Rare)` → the table's days/GP; `crafters <= 0` treated as 1 (same as 2014).
- [ ] **Step 4: Run** `--filter "FullyQualifiedName~CraftingMathTests"` — FAIL.
- [ ] **Step 5: Implement** both functions; 2014 functions untouched.
- [ ] **Step 6: Run** — PASS. **Commit** `feat(crafting): 2024 crafting rules (PHB/DMG 2024), phb24 crafting text restored`.

### Task 3: NPCs per edition

**Files:**
- Modify: `Features/Npc/NpcGenerationService.cs`, `Features/Npc/NpcArchetypes.cs`, `Features/Npc/NpcPartyTemplates.cs`
- Test: `DndMcpAICsharpFun.Tests/Npc/` (existing NPC tests; add)

**Interfaces:**
- Produces: `GenerateAsync(string concept, string archetype, double? maxCr, DndVersion edition, CancellationToken ct)`;
  `GeneratePartyAsync(string theme, DndVersion edition, CancellationToken ct)`;
  `NpcArchetypes.For(DndVersion edition) : IReadOnlyList<string>`; `NpcArchetypes.Normalize(string archetype, DndVersion edition) : string`
  (maps 2014 spellings to 2024: Thug→Bandit, Cult Fanatic→Cultist Fanatic, Veteran→Warrior Veteran,
  Acolyte→Priest Acolyte; identity otherwise); `NpcPartyTemplates.Resolve(string theme, DndVersion edition)`.

- [ ] **Step 1: Write failing tests:** query carries `Edition = "Edition2024"` and a TopK > 1 with exact-name match
  across hits (substitute `IEntityRetrievalService`); `Normalize("Veteran", Edition2024) == "Warrior Veteran"`;
  `Normalize("Veteran", Edition2014) == "Veteran"`; a data test that loads `books/canonical/mm24.json` and asserts every
  name in `For(Edition2024)` and every 2024 roster archetype exists as an mm24 Monster; the same for 2014 against
  `mm14.json`.
- [ ] **Step 2: Run** `--filter "FullyQualifiedName~Npc"` — FAIL.
- [ ] **Step 3: Implement.** 2014 query keeps its current result for existing tests (edition filter `Edition2014`).
- [ ] **Step 4: Run** — PASS. **Commit** `feat(npc): NPCs and parties from the edition's Monster Manual`.

### Task 4: Multiclass rules and slot tables per edition

**Files:**
- Modify: `Features/Resolution/MulticlassRules.cs`, `Features/Resolution/MulticlassSlotTableSeeder.cs`,
  `Features/Resolution/CharacterResolutionService.cs` (`ResolveMulticlassValidityForUserAsync`, the requirement path)
- Test: `DndMcpAICsharpFun.Tests/Resolution/MulticlassRulesTests.cs`, `DndMcpAICsharpFun.Tests/Persistence/MulticlassSlotTableSeederTests.cs`

**Interfaces:**
- Produces: `MulticlassRules.KnownClasses(DndVersion edition)`, `CanMulticlassInto(string @class, CharacterSheet sheet, DndVersion edition)`,
  `Requirement(string @class, DndVersion edition)`, `MulticlassProficiencies(string @class, DndVersion edition)`;
  `MulticlassSlotTableSeeder.SlotsForCasterLevel(MulticlassSpellcasting.SlotSource src, DndVersion edition)`;
  `ResolveMulticlassValidityForUserAsync(long heroSnapshotId, long userId, string targetClass, DndVersion fallbackEdition, CancellationToken ct)`
  (uses the snapshot's campaign edition when a snapshot is given — Task 1).
- Keep the existing 2014 overloads delegating with `Edition2014` so untouched callers compile.

- [ ] **Step 1: Source the 2024 data** from `5etools/` XPHB class files (`multiclassing` requirements and
  proficienciesGained; multiclass spellcaster slot table) and confirm against phb24 text. Artificer absent in 2024.
- [ ] **Step 2: Write failing tests:** 2024 `KnownClasses` has 12 classes, no Artificer; a 2024 prerequisite and a
  2024 proficiency set per the source; `Requirement("Artificer", Edition2024)` is null → validity result says not in
  the 2024 rules; 2024 slots for caster level 5 equal the XPHB table row; seeded 2024 tables use `phb24.table.*` ids.
- [ ] **Step 3: Run** `--filter "FullyQualifiedName~Multiclass"` — FAIL.
- [ ] **Step 4: Implement** per-edition dictionaries and the 2024 seed.
- [ ] **Step 5: Run** — PASS. **Commit** `feat(resolution): 2024 multiclass rules and spell-slot tables`.

### Task 5: Level-up, recommend and critique take the edition

**Files:**
- Modify: `Features/CharacterAdvice/LevelUpAdviceService.cs`, `LevelUpPlanner.cs`, `BuildRecommenderService.cs`,
  `BuildCritiqueService.cs`, `EntityOptionProvider.cs` (only if it needs the edition threaded)
- Test: existing `DndMcpAICsharpFun.Tests/CharacterAdvice/*` (add)

**Interfaces:**
- Consumes: Task 1 `GetSnapshotWithEditionForUserAsync`; Task 4 edition-aware multiclass/slot APIs.
- Produces: `PlanForUserAsync(long heroSnapshotId, long userId, string? targetClass, bool considerDip, CancellationToken ct)`
  (edition from the snapshot's campaign — signature unchanged); `CritiqueForUserAsync(long heroSnapshotId, long userId, CancellationToken ct)`
  (same); `RecommendBuildOptionsAsync(string className, string concept, int? targetLevel, DndVersion edition, CancellationToken ct)`.
- Remove the `LevelUpEdition` / `BuildEdition` constants.

- [ ] **Step 1: Write failing tests:** a 2024-campaign hero's level-up searches with `Edition2024` and uses the 2024
  slot/multiclass rules; a 2014-campaign hero produces exactly today's advice (existing tests); Artificer hero in a
  2024 campaign → advice says the class is not in the 2024 books (no exception, no 2014 data);
  `RecommendBuildOptionsAsync(..., Edition2024, ...)` filters on `Edition2024`; critique of a 2024 hero flags the
  subclass due at level 3 from 2024 class features.
- [ ] **Step 2: Run** `--filter "FullyQualifiedName~CharacterAdvice"` — FAIL.
- [ ] **Step 3: Implement.**
- [ ] **Step 4: Run** — PASS. **Commit** `feat(advice): level-up, build recommendation and critique in the campaign's edition`.

### Task 6: Character facts read the edition's tables

**Files:**
- Modify: `Features/Resolution/CharacterResolutionService.cs`; 2024 tables via the existing `Tools/ProjectTables`
  projection (`project-tables-from-5etools` mechanism) for phb24 → canonical tables → `StructuredFactProjector`.
- Test: `DndMcpAICsharpFun.Tests/Resolution/*` (add)

**Interfaces:**
- Consumes: Task 1, Task 4.
- Produces: `ResolveForUserAsync(long heroSnapshotId, long userId, string feature, CancellationToken ct)` (edition from
  the snapshot's campaign; signature unchanged). Table lookup by `CanonicalId.StartsWith($"{bookSlug}.table.")` with
  `bookSlug` = `phb14` / `phb24` for the edition.

- [ ] **Step 1: Project the 2024 class tables** for phb24 with the existing tool; check the class tables and the 2024
  dragonborn breath-weapon data exist (tables written into the canonical through the tool's normal path — no
  re-extraction). Commit the data change separately: `data(phb24): 2024 class tables projected from 5etools`.
- [ ] **Step 2: Write failing tests:** "class features" for a 2024 Wizard with both phb14 and phb24 wizard tables
  present → phb24 table, not ambiguous; same for 2014 → phb14 (unchanged); "spell slots" in 2024 → Task 4 data;
  2024 dragonborn breath weapon → damage type from ancestry, dice by character level, DC 8 + Con mod + PB, cited
  phb24 (values from the phb24 text/page image); a 2024 hero with a subclass name not in phb24 → not-found result.
- [ ] **Step 3: Run** `--filter "FullyQualifiedName~Resolution"` — FAIL.
- [ ] **Step 4: Implement.**
- [ ] **Step 5: Run** — PASS. **Commit** `feat(resolution): character facts from the edition's own tables; 2024 breath weapon`.

### Task 7: Chat wiring and verification

**Files:**
- Modify: `Features/Chat/DndChatService.cs` (tool lambdas only)
- Test: existing chat tool tests (add)

**Interfaces:**
- Consumes: Tasks 2–6.

- [ ] **Step 1: Write failing tests:** with chat edition 2024, `generate_npc`, `generate_npc_party`,
  `recommend_build`, `calculate_crafting` and `multiclass_prerequisites` (snapshot 0) receive `Edition2024`;
  `calculate_crafting` in 2024 returns the Task 2 numbers with a "Player's Handbook (2024)" / "Dungeon Master's Guide
  (2024)" citation; tool names and parameter schemas are unchanged (compare to today's).
- [ ] **Step 2: Run** `--filter "FullyQualifiedName~Chat"` — FAIL.
- [ ] **Step 3: Implement:** pass the edition into each lambda; crafting picks 2014/2024 maths and citation.
- [ ] **Step 4: Run the full suite** `dotnet test DndMcpAICsharpFun.Tests` — all pass; `dotnet build` 0 warnings.
- [ ] **Step 5: Commit** `feat(chat): companion tools answer in the chat's edition`.
- [ ] **Step 6 (controller, live):** rebuild the app container, `POST /admin/books/{phb24}/apply-overrides` (and
  dmg24 if changed) and re-ingest phb24 tables; smoke one 2024 crafting and one 2024 NPC question in the chat. Then ask
  the owner before the GPU eval run (reference + cross-check).
