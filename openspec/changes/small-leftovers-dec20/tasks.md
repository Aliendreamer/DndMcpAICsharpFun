# Tasks

## 1. Encounter theme

- [ ] 1.1 Theme matched app-side on name/type/tags, keyword filter dropped, no-match note; verify with
  `EntitySearchMonsterSource`/`EncounterGenerator` tests (goblinoid tag, type undead, plural, no match).

## 2. Mystic Arcanum

- [ ] 2.1 `MysticArcanum.SpellLevelAt` + `LevelUpEngine` choice `mysticArcanum` applied into `SpellsKnown`; verify with
  LevelUpEngine tests (warlock 10→11 offers 6th-level warlock spells, pick saved, known spell refused).
- [ ] 2.2 Chat/MCP planner lists the Arcanum choice with that level's warlock spells; verify with planner/advice tests.

## 3. Library

- [ ] 3.1 Library `list` cache cleared on job end, registration and deletion; verify with a test that a registration
  makes the next `ListAsync` include the book.

## 4. Integration

- [ ] 4.1 Full suite green with Docker; live check: encounter "goblin" for a level 3 party, Warlock 10→11 plan via MCP,
  Library shows a book right after registering (or after a cache-clearing job end).

## Workflow follow-up

- Update roadmap leftovers; archive `small-leftovers-dec20`; run the skill-optimizer skill.
