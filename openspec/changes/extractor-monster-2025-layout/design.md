# Design

## Context

- The layout registry from `extraction-layout-strategies` picks a layout per `(EntityType, GameSystem)` and falls back to
  2014. `XMM` resolves to `DND5E_2024` through the slug `mm24`. No `(MONSTER, DND5E_2024)` layout exists, so the 2014
  `Monster2014Layout` runs and finds 0 of 503 monsters.
- The Monster Manual 2025 OCR is cached locally at `~/.cache/bookextractor-ocr/<hash>/ocr`. The PDF text layer is
  garbled ("Baneeo Devt" for Barbed Devil), so all work reads the OCR pages, as for the other books.
- The 2025 block, from page 33 (Barbed Devil):
  `BARBED DEVIL` / `Medium Fiend (Devil), Lawful Evil` / `AC 15` / `Initiative +3 (13)` / `HP 110 (13d8 + 52)` /
  `Speed 30 ft., Climb 30 ft.`.
  - The ability table runs in two rows of three, with `MOD SAVE` column heads:
    `Str 16 +3 +6  Dex 17 +3 +3  Con 18 +4 +4`.
  - Then `Skills …` / `Resistances Cold` / `Immunities Fire, Poison; Poisoned` / `Senses …; Passive Perception 18` /
    `Languages …` / `CR 5 (XP 1,800; PB +3)`.
  - Then the section heads `Traits`, `Actions`, `Bonus Actions`, `Reactions` and `Legendary Actions`.
  - Lore before the block opens with `Habitat …; Treasure …`.
- `MonsterFields` (canonical schema, `additionalProperties: false`) has `ac`, `hp`, `speed`, the six abilities, `save`,
  `skill`, `resist`, `immune`, `conditionImmune`, `vulnerable`, `senses`, `passive`, `languages`, `cr`, `trait`,
  `action`, `bonus`, `reaction`, `legendary`, `environment` and others. It has no Initiative or Gear field.
- The previous change's final review found two things to fix before more 2024 layouts land. The 2024 layouts import about
  46 private 2014 names. `REQUIRED_FIELDS` is keyed by type only.

## Goals / Non-Goals

**Goals:**

- `Monster2024Layout` with monster fields in the 2014 shape, schema-valid.
- Monster Manual 2025: ≥453 of 503 `XMM` monsters.
- 2024 Player's Handbook: ≥13 of 15 summon blocks, and no other change to its output.
- Shared helpers public; `REQUIRED_FIELDS` keyed by `(type, system)`.

**Non-Goals:**

- DMG 2024, the canonical format, the C# app and the LLM route.
- Empty 2024 layouts per type: a layout is chosen per system, and the 2024 DMG still needs the 2014 MagicItem layout.

## Decisions

1. **Layout.** `layouts/monster2024.py` registers `Monster2024Layout` for `(MONSTER, DND5E_2024)`.
   - `find` anchors each block on the size-type-alignment line followed within a few lines by `AC` and `Initiative`. The
     name is the heading line above it. Neighbour text is excluded with the same column and page rules as the other 2024
     layouts: skip the other column's lines, never stop at them.
   - `read` parses the header lines, the ability table, the property lines, CR and the sections into a builder.
   - Labels, regexes and factors are named module constants, aliased on the class (as R9 required in the last change).
2. **Ability table.** OCR may break the two rows of three into separate lines, or misread letters
   (`Srn '16 +3 +6`). Read it from a fixed sequence:
   - the six ability names, matched fuzzily;
   - three numbers after each name: score, mod and save.
   A save that differs from the mod becomes `save[<ability>] = "+N"`, the shape 2014 monsters use. An unreadable number
   fails a named check; it is never guessed.
3. **Fields.**
   - `cr` comes from `CR 5 (XP 1,800; PB +3)`, keeping only the CR value as 2014 does.
   - `Initiative` and `Gear` lines stay in the entity text only, since the schema has no field for them.
   - `Habitat` maps to `environment` only if 2014 monsters fill `environment` the same way. Otherwise it stays in the text.
     The implementer checks this and reports.
   - `Bonus Actions` entries go to `bonus`.
4. **Variants.** Several monsters print more than one block on a page, for example dragon age categories. Each block
   becomes its own Monster entity, named by its own heading line.
5. **Shared helpers.** The private 2014 names imported by `spell2024`, `feat2024`, `race2024`, `class2024`,
   `subclass2024` and the new layout move to public names. They go in the module that owns them, or in small shared
   modules where two families share one (`parsers/text.py` for `_join_text` and `tidy_case`). The old private names stay
   as aliases only where 2014 code still uses them. Behaviour must not change: fingerprints show 0 changed.
6. **Required fields.**
   - `REQUIRED_FIELDS: dict[tuple[EntityType, GameSystem], frozenset[str]]`, with a lookup `required_fields(type,
     system)` that falls back to the 2014 entry.
   - `EntityBuilder` gets the system from its context.
   - A 2024 monster requirement is defined only if the 2025 block truly lacks one of `{ac, cr, size, speed, type}`. It
     does not, so 2024 monsters fall back to the 2014 set.
7. **Gates.**
   - Fingerprint check: 0 changed for the 16 2014 books. `phb24` may only add Monster ids; then it is re-captured on
     purpose and the commit says so.
   - Coverage gate: no 2014 coverage rise, and `phb24` unheld lines do not rise.
   - Whole-book schema validation for `mm24` and `phb24`.
   - Roster scores with `tools/roster_compare.py`.
8. **Live data.**
   - Run `extract-programmatic` for `mm24`. This replaces the uncommitted LLM `mm24.json` and deletes the LLM sidecars,
     as the route always does. A copy of the LLM files is kept in the scratchpad.
   - Run `extract-programmatic` for `phb24`. Its overrides re-apply, and the new Monsters arrive flagged or accepted.
   - Then run the AI review loop on both: page images, batches of 4, 6 reviewers at a time, loss guards, and the
     no-cuts-unless-held rule from the final `phb24` round.

## Risks / Trade-offs

- **The 2025 ability table OCRs badly** (`Srn`, `lrr`, `Cxr`). Fuzzy matching runs over a fixed order of six names; an
  unreadable value fails a check instead of being guessed. The Barbed Devil fixture pins this.
- **Monsters printed across columns or pages.** Use the same column and page reach rules as the 2024 class and species
  layouts, with tests that assert both what an entry holds and what it does not.
- **Replacing the LLM `mm24` drops its 14 summon blocks found elsewhere.** The programmatic run must beat it on the
  roster, and the scratchpad copy is kept until the review is done.
- **Helper promotion touches 2014 modules.** It is renames only, gated by the fingerprint check.
