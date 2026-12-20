# Tasks

## 1. Encounter theme

- [x] 1.1 Theme matched app-side on name/type/tags, keyword filter dropped, no-match note; verify with
  `EntitySearchMonsterSource`/`EncounterGenerator` tests (goblinoid tag, type undead, plural, no match).

## 2. Mystic Arcanum

- [x] 2.1 `MysticArcanum.SpellLevelAt` + `LevelUpEngine` choice `mysticArcanum` applied into `SpellsKnown`; verify with
  LevelUpEngine tests (warlock 10→11 offers 6th-level warlock spells, pick saved, known spell refused).
- [x] 2.2 Chat/MCP planner lists the Arcanum choice with that level's warlock spells; verify with planner/advice tests.

## 3. Library

- [x] 3.1 Library `list` cache cleared on job end, registration and deletion; verify with a test that a registration
  makes the next `ListAsync` include the book.

## 4. Integration

- [x] 4.1 Full suite green with Docker; live check: encounter "goblin" for a level 3 party, Warlock 10→11 plan via MCP,
  Library shows a book right after registering (or after a cache-clearing job end).

## Workflow follow-up

- Update roadmap leftovers; archive `small-leftovers-dec20`; run the skill-optimizer skill.

Progress notes: 760b32a5 (theme), 9889fdd2 (arcanum engine), 2cbc3821 + 78d793a8 (arcanum plan), 0657336f (library),
final-review fixes cb936fd0 (themes matched by words at word starts with simple plurals; themed search lists every
monster in the CR band instead of the semantic top 20; library invalidation on IngestionTracker's IBookListInvalidator
hook). Full suite 6473/6473. Live 2026-12-20 (Scratchpad, 4 heroes level 3, Medium): goblin → Hobgoblin Iron Shadow +
Hobgoblin; "orc warband" → Orog + Orc; undead → Undying Soldier + Shadow; "zzzz" → "No monsters fit". MCP plan_level_up
Warlock 10 → "Mystic Arcanum: one level-6 spell" with 17 warlock 6th-level spells. Library lists 19 books.
Duplicate feats: already fixed 2026-12-11/12 (5ea2c1c9, 853b798d), checked live.
