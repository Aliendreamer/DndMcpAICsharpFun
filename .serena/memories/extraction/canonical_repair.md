# Repairing committed entities and AI review of flagged ones

The `book-ingestion` skill is the main source (re-extraction, override drift, trim rescues, loss guards, declines, batch sizes). This adds what it does not say. History: `mem:extraction/history`.

## Data repair without drift

- Field without an override: add one with `extracted` = the current committed value. Field with one: edit its `value` in place and write the same value in the canonical file. Never append a second override for the field (it changes the rescue base, kept `-trimmed` entities vanish, drift floods). After a bad apply, restore the canonical files from HEAD (`git cat-file --filters`) before applying again.
- Simulate first: a scratch console referencing the app project (`CanonicalJsonLoader`, `OverridesStore`, `OverrideMerger.Reapply`, `CanonicalJsonWriter`). Unchanged input reproduces the committed files byte for byte, so its output can be written directly.
- `notes` cannot be overridden: edit them in the canonical file (kept by a re-apply, lost on a re-extraction).
- MM and MTF scans are older printings, 5etools wording differs by errata: restore lost lines only, never "correct" wording to 5etools. BGG 5etools text equals the print.
- Damage averages that do not match their dice can be the book's misprint (17 checked on the page 2026-11-25, and the Vampiric Mind Flayer's "11 (1d6 + 4)"): leave them.
- Broken stat blocks can be Accepted: scan for cut sentences (art credits), glued page feet or tab letters, lost "Hit:" lines and swapped columns, not only the review pile.

## AI review rounds

- Reviewers compare each NeedsReview entity with page PNGs: render locally with pymupdf via `Tools/BookExtractor/.venv/bin/python` (system python lacks it), including the page after the last for continuations. Export and merge scripts are scratch and get rewritten each time.
- A merge that appends approvals must drop older approvals of the same entity, so the newest `waivedChecks` wins.
- Rounds end when the brief says "no cuts unless the text is held elsewhere; approve run-on text"; otherwise every round's cuts make new rescues.
- "Output blocked by content filtering" on a long transcription: retry once asking for short replies and transcription only into the file.
- Known gap, noted 2026-11-24 and not re-checked: lines held by newer extractions but masked by older text overrides, and lore glued to Monster stat blocks (e.g. Brass Dragon, Adult Blue Dracolich) would need an override merge and a Monster stop rule.
