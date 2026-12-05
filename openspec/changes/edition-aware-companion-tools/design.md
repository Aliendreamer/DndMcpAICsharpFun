# Design

## Context

See the recon of 2026-12-05 (summarised here). Campaign carries `Edition` (`DndVersion`); Hero → `CampaignId`;
HeroSnapshot → `HeroId`. `DndChatService.ToolEditionAsync(campaignId)` = owned campaign's edition, else the chat
edition. Edition-aware patterns already exist: `RuleSources.KeysFor(edition)`, `BookCatalog.EditionOf(book)`,
`EditionOrder`, `EntitySearchQuery.Edition`, `EntitySearchMonsterSource`.

Per tool today:

- NPC (`NpcGenerationService`): one `EntitySearchQuery(archetype, Monster, Edition: null, TopK: 1)` + exact name;
  `NpcArchetypes.Common` and `NpcPartyTemplates` are MM 2014 names.
- Level-up (`LevelUpAdviceService` const `LevelUpEdition = "Edition2014"`; `LevelUpPlanner` slot maths via
  `MulticlassSlotTableSeeder` phb14 tables; `MulticlassRules` 2014 incl. Artificer).
- Recommend / critique: each has `const BuildEdition = "Edition2014"`.
- Resolution (`CharacterResolutionService`): tables found by `CanonicalId.EndsWith(".table.<class>")`, ambiguous when
  two books define it; slots via the seeder; breath weapon via the phb14 dragonborn ancestry table/choice set.
- Crafting (`CraftingMath`): XGE maths, hard-coded citations in the lambda.
- Data: phb24 has 12 classes (no Artificer); no 2024 StructuredTables/ChoiceSets; phb24 crafting rules truncated
  (`table-cut`); mm24 lacks Thug and Cult Fanatic and renames Veteran/Acolyte.

## Goals / Non-Goals

**Goals:** each of the eight tools answers in the requested edition with 2024 data from our 2024 books (or local
5etools XPHB/XDMG/XMM data where the canonical text lacks a table); 2014 answers unchanged.

**Non-Goals:** the MCP surface (separate change `mcp-full-parity`); new tools; changing 2014 behaviour; 2024
supplements beyond PHB/DMG/MM; hero-sheet edition (heroes inherit the campaign's).

**Anti-goals:** a 2024 answer silently built from 2014 data; a 2014 answer that changes; inventing 2024 numbers that
are not in our books or 5etools.

## Decisions

### D1. Edition source

- `HeroRepository` gains a snapshot-for-user lookup that also returns the owning campaign's `Edition` (one query,
  same ownership chain as today).
- Hero tools (`plan_level_up`, `critique_build`, `resolve_character_feature`, `multiclass_prerequisites` with a
  snapshot): the hero's campaign edition. Without a snapshot (`multiclass_prerequisites` general form,
  `recommend_build`): the chat edition. Campaign tools keep `ToolEditionAsync`. NPC/crafting: chat edition.
- Services take `DndVersion edition` explicitly; no service reads the chat state.

### D2. NPCs

- Query with `Edition = edition` (and the edition's Monster Manual key), TopK large enough that the exact-name match
  runs across hits.
- `NpcArchetypes` and `NpcPartyTemplates` become per-edition. 2024 map: Thug→Bandit, Cult Fanatic→Cultist Fanatic,
  Veteran→Warrior Veteran, Acolyte→Priest Acolyte; every 2024 roster name must exist in mm24 (test against the
  canonical file).
- The returned NPC names its source book (already cited) — no format change.

### D3. Hero coaching

- `LevelUpEdition` / `BuildEdition` constants become the passed edition (string form `Edition2014`/`Edition2024`
  where the entity filter needs it).
- `MulticlassRules` per edition: 2024 class list (no Artificer), 2024 prerequisites and multiclass proficiencies as
  printed in the PHB 2024 (verify against phb24 text / page image; 5etools XPHB `multiclassing` fields as source).
- Spell slots: 2024 multiclass spellcaster table and half/third-caster rules from XPHB data, seeded as phb24 tables
  next to the phb14 ones. Subclass names that decide third-casters (Eldritch Knight, Arcane Trickster) checked for 2024.
- Subclass level and ASI detection already read class features; verify on all 12 phb24 classes.

### D4. Character facts

- Table lookup scoped by book: `StartsWith("<bookSlug>.table.")` where the slug is the edition's PHB (`phb14`/`phb24`).
- 2024 class tables projected from local 5etools XPHB data with the existing `Tools/ProjectTables` path (the
  `project-tables-from-5etools` mechanism), then `StructuredFactProjector` as for 2014.
- Breath weapon 2024: per the PHB 2024 dragonborn (damage type from ancestry; damage dice by character level; cone or
  line choice; Dex save DC 8 + Con mod + PB). Verify against phb24 text/page image; cite phb24.

### D5. Crafting

- `CraftingMath` gains 2024 functions; `calculate_crafting` picks by edition and cites the 2024 book.
- Nonmagical 2024 (PHB 2024 "Crafting Nonmagical Items" / "Time"): raw materials cost half the purchase cost; time in
  days = purchase cost ÷ 10, rounded up; helpers divide the time (PHB 2024 limits on helpers apply).
- Magic items 2024 (DMG 2024 "Crafting Magic Items" time-and-cost table by rarity).
- Every number is verified against the book page images before it is encoded; the truncated phb24 (and any dmg24)
  rule entities get overrides with the full text, then `apply-overrides` (no re-extraction — books are frozen).

### D6. Chat wiring

- `DndChatService` lambdas pass the edition (D1). Tool names/parameters unchanged; descriptions change only where they
  name a 2014-only book as the citation.

## Risks / Trade-offs

- **Eval movement.** 2024 conversations now get 2024 answers; run the reference + cross-check sets before finishing
  (GPU; owner confirms timing). 2014 cases must not regress.
- **Data correctness.** All 2024 numbers come from our books / 5etools and are checked against page images; anything
  not found is reported honestly ("not in the 2024 books") rather than invented.
- **Missing 2024 equivalents** (e.g. an archetype with no XMM block): the tool says so and offers the edition's menu.

## Left to the builder

Method signatures, where per-edition data lives (classes vs JSON), test layout, the exact projection invocation.
