# Proposal

## Why

Eight companion tools ignore the D&D edition: `generate_npc`, `generate_npc_party`, `plan_level_up`,
`recommend_build`, `critique_build`, `resolve_character_feature`, `multiclass_prerequisites` and
`calculate_crafting`. Some are hard-pinned to 2014 (`LevelUpEdition`, `BuildEdition` constants), some search both
editions and take whichever hit comes first. A 2024 table therefore gets 2014 level-up rules, 2014 crafting maths and
NPCs from either Monster Manual. The owner chose (2026-12-05, option B) that every core-book tool honours the edition
before MCP parity (`mcp-full-parity`) makes `edition` a required argument on them.

## What Changes

- **Edition source per call.** Hero tools use the edition of the hero's campaign; other tools use a given campaign's
  edition, else the chat's edition (today's `ToolEditionAsync` rule, extended to hero snapshots).
- **NPCs.** Archetype lookup restricted to the edition's Monster Manual; per-edition archetype menus and party rosters
  (2024 renames: Thug→Bandit, Cult Fanatic→Cultist Fanatic, Veteran→Warrior Veteran, Acolyte→Priest Acolyte).
- **Hero coaching.** `plan_level_up`, `recommend_build`, `critique_build` take the edition instead of a 2014 constant;
  2024 multiclass rules; 2024 spell-slot tables.
- **Character facts.** `resolve_character_feature` reads the edition's own tables (book-scoped lookup instead of a
  suffix match that turns ambiguous once 2024 tables exist); 2024 class tables projected from local 5etools data;
  2024 dragonborn breath weapon.
- **Crafting.** `calculate_crafting` gains the 2024 rules (PHB 2024 nonmagical crafting; DMG 2024 magic-item time and
  cost), cited to the 2024 books. The truncated phb24 crafting rule text is corrected via review overrides after
  checking the page images.

## Capabilities

### New Capabilities

- `edition-aware-companion-tools`: the edition each companion tool answers in, and the 2024 behaviour of each.

### Modified Capabilities

## Impact

- `Features/Npc/*`, `Features/CharacterAdvice/*`, `Features/Resolution/CharacterResolutionService.cs`,
  `MulticlassRules`, `MulticlassSlotTableSeeder`, `Features/Crafting/CraftingMath.cs`, `HeroRepository` (snapshot →
  campaign edition), `DndChatService` tool lambdas (pass edition; descriptions unchanged unless a 2024 citation is
  named in them).
- Data: 2024 structured tables (5etools projection), phb24/dmg24 overrides for the crafting rules, re-ingest of the
  touched books.
- Chat answers change for 2024 conversations → model-eval run before finishing (owner confirms GPU timing first).
