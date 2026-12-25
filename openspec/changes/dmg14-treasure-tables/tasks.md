## 1. Rebuild the tables

- [ ] 1.1 Identify every DMG 2014 treasure table and its current (mislabelled/trimmed) entry; list them against the page images and `5etools/loot.json`.
- [ ] 1.2 Hand-author one clean, named Lore entry per table in `dmg14.json` (via the app container, per the book-ingestion skill), restoring the lost Hoard 11-16 row and folding any `-trimmed` rescue rows into the right table; record fixes in `dmg14.overrides.json`.

## 2. Guards and ingest

- [ ] 2.1 Run the keep-all-content and coverage gates (book-ingestion skill); no line becomes unheld, coverage does not rise.
- [ ] 2.2 `apply-overrides` and `ingest-entities` for dmg14; confirm the chat finds each named table (live `get_entity`/`search` check).

## 3. Finish

- [ ] 3.1 Review the canonical diff per field (additions and corrected ids only); commit; archive. No code or schema change.
