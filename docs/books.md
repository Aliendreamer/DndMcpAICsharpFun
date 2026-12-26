# Books: adding, tagging and searching

Admins add books on **Admin > Books** (`/admin/library`) or through the HTTP routes. The routes need the header
`X-Admin-Api-Key`. Every route has an example in [DndMcpAICsharpFun.http](../DndMcpAICsharpFun.http).

## Admin pages

- **Books**: every registered book with its state; ingest, extract, apply overrides, fill fields, re-embed, sync
  related lore, rebuild rule tables, render pages, coverage, delete, and register a PDF.
- **Review** (`/admin/review`): the queue of entries to check against the book page.
- **Maintenance**: one-off actions over the whole index, one at a time.

## From PDF to search

1. `POST /admin/books/register` uploads the PDF to disk under a generated name, with status `Pending`.
2. `POST /admin/books/{id}/ingest-blocks` queues the work:
   - read the PDF bookmarks for section and category names;
   - ask the book extractor for the text, in reading order;
   - drop pieces shorter than 40 characters and pieces that are mostly numbers;
   - embed each piece with `mxbai-embed-large` and store it in the Qdrant collection `dnd_blocks`.

No language model is used during ingestion. Sections come from the bookmarks, passed down from parents, so a
monster under "Monsters (A-Z)" is a monster. A book without bookmarks uses the headings the extractor found. The
headings are also used when the bookmark pages do not match the text.

Structured records (classes, spells, monsters and more) are a separate step. They are kept in
`books/canonical/<slug>.json`, which can be corrected by hand, and stored in `dnd_entities`. Programmatic
extraction works only for the books it was checked on.

## Notes

- The book extractor runs on the CPU and does one job at a time. A second job is refused. Pages without a text
  layer go through OCR once and are cached. Only embedding uses the graphics card.
- Running `ingest-blocks` again is safe: the earlier points of that file are deleted first.
- Only the first 2000 characters of a piece are embedded, but the full text is stored and shown.
- After the book files change, run **Rebuild rule tables**.

## The 5etools source key: match first, invent last

Before registering an official book, call `GET /admin/5etools/sources` and pass its key as `fivetoolsSourceKey`.

- Entity ids are then made from the key, the same as `POST /admin/5etools/import` makes them
  (for example `mpmm.monster.yuan-ti-anathema`).
- The edition comes from the registry's publication year, not from `version`.
- Keywords, SRD flags and other data flow in on import.
- Without the key, records from the PDF and records from 5etools do not match.

For homebrew or third-party books leave the key out; ids are made from `displayName`. The register response always
lists `suggestedSources` with close name matches.

## version and bookType

| Book | `fivetoolsSourceKey` | `version` | `bookType` |
| --- | --- | --- | --- |
| Player's Handbook 2014 | `PHB` | `Edition2014` | `Core` |
| Player's Handbook 2024 | `XPHB` | `Edition2024` | `Core` |
| Monster Manual 2014 | `MM` | `Edition2014` | `Core` |
| Monster Manual 2025 | `XMM` | `Edition2024` | `Core` |
| Dungeon Master's Guide 2014 | `DMG` | `Edition2014` | `Core` |
| Dungeon Master's Guide 2024 | `XDMG` | `Edition2024` | `Core` |
| Volo's Guide to Monsters | `VGM` | `Edition2014` | `Supplement` |
| Xanathar's Guide to Everything | `XGE` | `Edition2014` | `Supplement` |
| Tasha's Cauldron of Everything | `TCE` | `Edition2014` | `Supplement` |
| Mordenkainen Presents: Monsters of the Multiverse | `MPMM` | `Edition2014` | `Supplement` |
| Adventures such as Curse of Strahd | check the sources list | `Edition2014` | `Adventure` |
| Settings such as Eberron or Wildemount | check the sources list | `Edition2014` | `Setting` |

`version` is the rules edition the book was written for. `bookType` is its role: `Core` (the three core books),
`Supplement` (more rules), `Adventure` (a story), `Setting` (a world), `Unknown` (the default).

## Search

`GET /retrieval/search` searches the book text. `q` is required. The optional filters work together:

| Parameter | Values |
| --- | --- |
| `version` | `Edition2014`, `Edition2024` |
| `category` | `Spell`, `Monster`, `Class`, `Race`, `Background`, `Item`, `Rule`, `Combat`, `Adventuring`, `Condition`, `God`, `Plane`, `Treasure`, `Encounter`, `Trap`, `Trait`, `Lore`, `Unknown` |
| `sourceBook` | a book's name |
| `bookType` | `Core`, `Supplement`, `Adventure`, `Setting`, `Unknown` |
| `topK` | default 5, capped by `Retrieval:MaxTopK` |

`GET /admin/retrieval/search` is the same with point ids and exact scores.

For example `?q=fireball&category=Spell&bookType=Core&version=Edition2014` returns only spell text from the 2014
core books.
