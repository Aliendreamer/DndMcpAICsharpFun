# DMG 2014 Treasure Tables Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:executing-plans, with `book-ingestion`. Data only, one agent. Steps use checkbox (`- [ ]`) syntax.

**Goal:** The DMG 2014 treasure tables read right in chat and lore: Table A is its own entry, no table is served twice, and the hoard 11-16 rows cover 1 to 100.

**Architecture:** Four field changes on two entries of `dmg14.json`, made through `dmg14.overrides.json` and `apply-overrides`. No code, no schema, no id changes.

**Spec:** `design.md` and `specs/` beside this file, corrected on 2026-12-25 to "What the data says".

## What the data says (HEAD `aa23341c`, checked 2026-12-25)

| Table | Entry `dmg14.lore.…` (name) | Page field | State |
| --- | --- | --- | --- |
| Individual 0-4, 5-10, 11-16, 17+ | `identifying-a-magic-item-trimmed` (Individual Treasure Tables) | 136 | all 17 rows equal `loot.json` |
| Hoard 0-4, 5-10 | `gp-pp-trimmed` (Treasure Hoard: Challenge 0–4 and 5–10) | 137 | 17 and 29 rows, equal |
| Hoard 11-16 | `gp-pp` (Treasure Hoard: Challenge 11–16) | 137 (printed on 138) | 33 rows; the fourth says `11–12`, **as the page prints**; `loot.json` says 10-12 |
| Hoard 17+ | `potions-trimmed` (Treasure Hoard: Challenge 17+) | 139 | 25 rows equal the page; `loot.json` differs at 70 and 96 |
| Gemstones, Art Objects | `gemstones`, `art-objects` | 134 | every value present; leave alone |
| Magic Item Table A | `random-magic-items` (Random Magic Items) | 144 | 10337 chars: intro and **all of A to I** in 5etools wording; `fields.category` is `Gp Pp` |
| Magic Item Tables B to I | `magic-item-table-b` … `-i` | 144-149 | printed wording; leave alone |

- No row is lost. All four entries with odd ids are `Accepted`, already well named (name overrides), and served under those names (`get_entity` on `gp-pp`).
- Declined and not served already: `gemstones-trimmed`, `art-objects-trimmed`, `magic-item-table-b-trimmed`, `magic-item-table-c-trimmed`.
- Ids cannot be changed by an override (`OverrideMerger.Set`), and an override cannot create an entry except one trim rescue per host.
- `treasureTables` (28 rows, committed in `a0196edb`) links these 14 ids: the 6 named in rows 1-4 and 6-7 of the table above, `gemstones`, `art-objects` and
  `magic-item-table-b` … `-i`. The loader refuses a file whose link names no entity.
- The DMG 2014 is **book id 3** in the app (the file header says `"book": 4`, which is Eberron there). PDF `c3d5c60a9cdd4a17b025b0d7042ad558.pdf`.

## Global Constraints

- **Order:** after `encounter-rewards` Task 1 (done, `a0196edb`), and never while another agent builds, edits or commits in this tree. Nothing here renames,
  declines or merges any of the 14 linked ids.
- Canonical files: read HEAD with `git cat-file --filters HEAD:<path>` (sandbox off); write only through the app container as uid 1654, .NET escaping.
- Never `git stash`, never `git add -A`, never read `Config/appsettings.Production.json` or `.env`; no secret is printed.
- Scripts live in the scratchpad (`$S`), run with `python3 -I`.
- Commits on `main`, ending `Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`.

## Review Focus

- `apply-overrides` from an app image older than `a0196edb` writes the file **without `treasureTables`** (Task 2, Step 1).
- A magic item name or d100 range of B to I that only the long entry held (Task 2, Step 4).
- `override-drift` on the two edited hosts: it cannot be waived and takes the entry out of search (Task 2, Step 3).
- Fields changed elsewhere by the lore linker's recompute (Task 2, Step 3).

---

### Task 0: Owner decisions (nothing is written before the answers)

- [ ] Step 1: ask. The tasks below assume the recommended answer.
  1. Keep the ids and the two combined entries (recommended: splitting needs hand-added entries, which a re-extraction drops, or extractor code and new links).
  2. Hoard 11-16: write `10–12` (recommended: same as `treasureTables`, `loot.json`; no roll of 10 is left open) or keep the printed `11–12` (then skip that edit).
  3. Cut `random-magic-items` to the intro and Table A and name it "Magic Item Table A" (recommended), or leave it.
### Task 1: Override records

**Files:** modify `books/canonical/dmg14.overrides.json`. Create `$S/edit.py`.

- [ ] Step 1: `edit.py` loads HEAD's overrides and canonical file. First it writes the overrides back unchanged.
  Run: `python3 -I $S/edit.py --roundtrip | cmp - <HEAD copy>` — expected: no output (identical bytes; match indent, escaping and line ends until it is).
- [ ] Step 2 (decision 2): in the existing `canonicalText` and `fields.entries` overrides of `dmg14.lore.gp-pp`, set `extracted` to the entry's **current** HEAD
  value and `value` to the same with the one string `11–12 | 3d6 (10) 500 gp gems` replaced by `10–12 | 3d6 (10) 500 gp gems`. Append to each `reason`:
  ` 2026-12-25: the page prints 11–12, which leaves 10 to no row; corrected to 10–12 as in 5etools.`
- [ ] Step 3 (decision 3): in the `canonicalText` and `fields.entries` overrides of `dmg14.lore.random-magic-items`, set `extracted` to the current value and:
  - `canonicalText` value: the current text up to, not including, the line `Magic Item Table B`, without the line `See the Loot Generator page for an automated version of the tables below.`;
  - `fields.entries` value: element 0 (the intro) and the table with `caption` = `Magic Item Table A`, nothing else.
- [ ] Step 4: add two overrides on the same entry: `name` (`extracted` `"Random Magic Items"`, `value` `"Magic Item Table A"`) and `fields.category`
  (`extracted` `"Gp Pp"`, `value` `"Random Magic Items"`, as B to I have). Keep its approval.
- [ ] Step 5: add one decline, `dmg14.lore.random-magic-items-trimmed`, reason `junk: 5etools copy of Tables B to I, each held in printed wording by its own magic-item-table entry`.
  It takes effect only if Task 2 Step 4 passes.
- [ ] Step 6: write the result to `$S/dmg14.overrides.json`.
  Run: `diff <HEAD copy> $S/dmg14.overrides.json` — expected: changes only in the records of Steps 2 to 5.

### Task 2: Apply without re-embedding, and check

**Files:** `books/canonical/dmg14.json` (written by the app), `dmg14.overrides.json`.

- [ ] Step 1: rebuild the app from a clean, committed tree: `docker compose -f docker-compose.yml up -d --build app`.
  Check: `docker inspect -f '{{.Created}}' dndmcpaicsharpfun-app-1` — expected: later than `git log -1 --format=%cI a0196edb`, and the app answers `/ready`.
- [ ] Step 2: copy the overrides in, then apply:
  `docker exec -i -u 1654 dndmcpaicsharpfun-app-1 sh -c 'cat > /books/canonical/dmg14.overrides.tmp && mv /books/canonical/dmg14.overrides.tmp /books/canonical/dmg14.overrides.json' < $S/dmg14.overrides.json`
  Then `POST http://localhost:5101/admin/books/3/apply-overrides?reingest=false` with curl **inside** the container, the admin key read there as
  `Tools/ModelEval/run-full.sh` does (`key()`), never echoed. If `ASPNETCORE_ENVIRONMENT` there is not `Development`, stop and ask. Expected: 200 `{bookId: 3, …}`.
- [ ] Step 3: `$S/diff.py` compares HEAD's `dmg14.json` with the working file, per top-level key and per entity field.
  Expected, and nothing else: `treasureTables` (28), `itemWeights`, `magicItemGuide`, `tables` equal; entities 1317 → 1318;
  `dmg14.lore.gp-pp`: `canonicalText`, `fields`; `dmg14.lore.random-magic-items`: `name`, `canonicalText`, `fields`; both `Accepted`, no `override-drift`
  or `override-unapplied` check; new `dmg14.lore.random-magic-items-trimmed`, `disposition` `Declined`.
  On any other difference, write HEAD's two files back the same way as Step 2 and report it.
- [ ] Step 4 (no text lost): `$S/held.py`, letters and digits only, over entities that are not `Declined`:
  - for every row of the `DMG` tables B to I in `5etools/loot.json`, its range (`01–15`, `00`) is in `magic-item-table-<x>`: expected 0 missing;
  - for every line of HEAD's long entry that no live entity holds verbatim, print it with the row of the same range from that table's own entry. Read the list:
    each pair must be the same item in other wording (`+1 shield` / `Shield, +1`). The rescue simulation gives 9 long lines: Mac-Fuirmidh cittern (F),
    seven figurines (G, printed as `Bronze griffon` … `Serpentine owl`), `Studded leather armor of resistance` (H). Check those 9 on the page images too.
  - An item that only the long entry holds stops the plan: remove the decline and report.
- [ ] Step 5: `grep -c '11–12 | 3d6' books/canonical/dmg14.json` — expected 0 (decision 2 = `10–12`).
- [ ] Step 6: coverage gate. `coverage_scan.py <ocr-cache> dmg14 --out $S/cov-{before,after}` (skill, "Coverage gate"), before = HEAD's file.
  Expected: the unheld count does not rise.
- [ ] Step 7: `dotnet test --project DndMcpAICsharpFun.Tests --filter-class "*Treasure*"` (sandbox off, Docker running): all pass. Then the whole suite once.
- [ ] Step 8: `git add books/canonical/dmg14.json books/canonical/dmg14.overrides.json` and commit
  `fix(dmg14): Magic Item Table A as its own entry, hoard 11-16 row 10-12 (roadmap 46)`.

### Task 3: Re-embed (GPU: ask the owner first)

- [ ] Step 1: ask for a time; the 8 GB card is shared with the owner's games. Wait for a yes.
- [ ] Step 2: `POST /admin/books/3/ingest-entities` (same way as Task 2 Step 2, or Admin ▸ Books "Re-embed"). Wait for the `Completed IngestEntities` log line.
- [ ] Step 3: `get_entity dmg14.lore.random-magic-items` — name "Magic Item Table A", no "Magic Item Table B" in the text, header not "Gp Pp lore";
  `get_entity dmg14.lore.gp-pp` — row `10–12`; `get_entity dmg14.lore.random-magic-items-trimmed` — not found.
- [ ] Step 4: `search_lore` (edition 2014) for "Treasure Hoard Challenge 11-16" and "Magic Item Table A": each entry is among the first results.

### Task 4: Finish

- [ ] Step 1: tick `tasks.md`, `openspec archive dmg14-treasure-tables -y`, `/lint-md` with 0 errors, commit. Tell the owner it is live.

## Seen, not part of this change

- Nine other entries also carry `fields.category` `Gp Pp` (wands, weapons, wondrous items and more), which puts "Gp Pp lore" in their embedded text.
- `dmg14.lore.treasure-tables` (the intro on p133) reads `TReasuRe TABLEs` and `1116`.
