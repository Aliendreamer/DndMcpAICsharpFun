# Plan: a reader for Cosmere books

Spec: `proposal.md`, `design.md`, `specs/`. Branch: `cosmere`. Two parts are built side by side and meet at the contract below.

## Rules for both parts

- No sentence, picture or page of a Cosmere book in code, tests, commits, reports or logs. Tests use made-up text.
- The D&D reader's results and the D&D pages' behaviour do not change.
- A test covers a rule a user would notice; tests are written first and seen failing.
- No fallback from one game to another, in C# or Python: an unknown game is refused.

## The contract

**Job** (`POST /jobs`): `{"pdfPath", "bookSlug", "game": "dnd" | "cosmere", "kind", "types"}`.

- `game` is required: missing is 422, unknown is 400. The app always sends it.
- For `cosmere` the only kind is `"reading"`; `types` must be absent. For `dnd` the kinds stay `"entities"` and `"blocks"`, and
  `"reading"` is 400.

**Result of a reading** (`GET /jobs/{id}/result`):

```json
{
  "game": "cosmere",
  "book": "some-book",
  "blocks": [
    {
      "id": "some-book.p12.3",
      "kind": "text | sidebar | table | caption",
      "headings": ["Chapter 1: Name", "Section", "Part"],
      "page": 12,
      "box": [57, 118, 291, 343],
      "text": "Activation: [1 action]",
      "style": "body",
      "table": { "title": "Name", "rows": [["Type", "Damage"], ["Axe", "1d6 keen"]] }
    }
  ],
  "report": {
    "pages": 410,
    "blocks": 0,
    "contentsLines": 0,
    "tables": 0,
    "symbols": { "1 action": 0 },
    "leftOut": { "foot": 0, "page-number": 0, "artist": 0, "order-line": 0, "decoration": 0, "description": 0 },
    "looks": [{ "page": 12, "reason": "unplaced-line | unknown-symbol | uncertain-table | contents-line | no-text", "detail": "short, no book text" }],
    "needsLook": true
  }
}
```

- `page` is the PDF page, from 1. `box` is in PDF points. `table` is there only for tables; `text` then holds the rows, one a line.
- `style` is a name from the style table (`body`, `flavour`, `sidebar`, `entry-title`, ...), so that B2 to B5 can tell entries apart.
- `detail` never quotes the book. It says for example "line at 57,118" or "9 parts, 1.4 wide".

**Files the app writes:** `books/canonical/cosmere/<slug>.json` (the result without its report) and
`books/canonical/cosmere/<slug>.report.json`, each written whole or not at all.

## Part A: the game of a book (C#)

1. `Domain/GameSystem.cs` (`Dnd`, `Cosmere`); `IngestionRecord.GameSystem`, stored as text, default `Dnd`; the migration.
2. Registration (route and form) takes the game; missing means D&D on the route, as before. For Cosmere an edition, a book type or
   a 5etools key is refused on the route and not asked in the form; the record's `Version` is empty.
3. The slug of a Cosmere book comes from its title only. Two books of one slug are refused.
4. The list shows the game and filters by it; the route `GET /admin/books` takes `game`.
5. Which action fits which game is one pure function (`BookActions.For(GameSystem)` or similar), asked by the page, the service, the
   routes and the queue's worker: Cosmere has Extract (shown as "Read the book"), RenderPages and Delete.
6. The extraction runner asks for a `reading` for Cosmere and writes the two files; nothing goes to Qdrant. The ending message is
   "Read N pages: B blocks, T tables, S symbols. L places need a look."
7. The other places that walk all books (reconcile, coverage, Library, chat's book lists, maintenance) leave Cosmere books alone.
8. Uploading 250 MB works; the limit is checked and raised where needed.
9. `.http`, Insomnia, the help page's part about adding a book.

## Part B: the reader (Python)

1. `systems.py`: `GameSystem` becomes `DndEdition` everywhere; a new `Game` (`dnd`, `cosmere`); the job route per the contract.
2. Package `bookextractor/cosmere/`: `lines.py` (lines with spans, fonts, colours, small drawings), `styles.py` (the only place that
   names a font or a size), `symbols.py`, `order.py`, `tables.py`, `headings.py`, `reading.py` (puts it together), `report.py`.
3. The steps, the symbols' words and the left-out reasons as in `design.md`, decisions 3, 4 and 7.
4. It must not import a D&D parser, layout or checker; a test keeps that.
5. Shared with D&D: the PDF path check, the job state, the page pictures, the cache folder.

## After both parts

The coordinator merges, formats, runs the affected tests and the D&D fingerprints (0 changed), reads the four real books on this PC
and compares 20 pages of each with their pictures (tasks 3.1 and 3.2). Then one review.
