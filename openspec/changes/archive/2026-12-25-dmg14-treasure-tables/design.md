# Design

Checked against the committed `dmg14.json`, the page images of the hoard tables and `loot.json` on 2026-12-25. The details per entry are in `plan.md`.

## Decisions

1. **Ids and combined entries stay.** Individual Treasure is one entry for all bands, Treasure Hoard 0-4 and 5-10 share one. They are named for what they
   hold. An override can't change an id or split an entry, and `treasureTables` links to 14 of them. (Recommended to the owner; their word can change it.)
2. **10-12 instead of the printed 11-12**, as in `treasureTables` and 5etools: no other row covers a 10.
3. **The printed page wins elsewhere**: at rolls 70 and 96-00 of the hardest hoards our text equals the page and `loot.json` doesn't, so nothing changes there.
4. **Tables B to I leave the long entry only after a check** that each row is held by its own table's entry.
5. **The app is rebuilt before "Apply overrides"**: the app that runs now is older than `treasureTables` and would probably write the file without them.

## Risks

- A name that only the long entry holds would be lost: the plan compares row by row and stops when it finds one.

## As built (2026-12-25)

The plan set each changed override's `extracted` to the current text. That was wrong: the app computes a rescue entry
from an override's `extracted`, so `dmg14.lore.gp-pp-trimmed` (the hoard tables 0–4 and 5–10) vanished. Instead
`extracted` stays as it was, only `value` changes, and the same value is written into `dmg14.json`, so a re-apply finds
it in place and a later re-extraction sees no drift. With that no `random-magic-items-trimmed` entry appears, so the
planned decline was not needed. All 356 rows of Tables B to I are held by their own entries. The app also filled the
empty `keywords` of `dmg14.monster.avatar-of-death` from its traits. The entries were
checked with `search_entities` (each is the first result); `search_lore`, which the plan names, reads only the book's running text.
