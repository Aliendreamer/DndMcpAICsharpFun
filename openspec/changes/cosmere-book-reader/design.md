# Design

## What we know from the books (trial read, 2026-12-26)

- The Mistborn and Stormlight handbooks and world guides have a good text layer. No OCR is needed.
- Both worlds use the same fonts for the body, the sidebars and the tables. The style of a talent's name differs between them.
- Action symbols come in two ways: as characters of the font `CosmereDingbats`, and as tiny drawings that are no text at all.
  Each drawing has its own shape, and the Mistborn handbook prints the legend. With it, all 334 symbols after "Activation:" in
  the Stormlight handbook and 417 in the Mistborn one were read. Seven more hits there look like ordinary text; a check must
  confirm it.
- 52 of 288 two-column pages looked out of order. In the six pages sampled, the cause was the line at the foot of the page.
- Tables without a frame were not found, and tables that were found lost spaces ("1d6keen").
- Some copies have the shop's order number on every page, others have none.

## Decisions

### 1. `GameSystem` is an enum

`GameSystem { Dnd, Cosmere }` in `Domain`, stored as text. It is the choice we save, filter and send to the reader. What differs
behind the choice (a D&D edition, a Cosmere world) is not part of it; in a campaign that becomes a union type, in A1.

The Python reader already has a `GameSystem` that means the D&D edition. It is renamed to `DndEdition`, so that one word has one
meaning.

### 2. Two readers, no shared rules

- The D&D reader (`bookextractor`) keeps its code and its results.
- The Cosmere reader is a package of its own (`cosmere`) with its own line: text, position, font, size, colour and symbols.
- Shared is only what knows no game: opening a PDF, page pictures, the job queue, the cache.
- The job names the game, and an unknown one is refused. There is **no fallback** from one reader to the other.

Rejected: Cosmere as another "layout" of the D&D reader. Its lines have no fonts, and its last resort is the 2014 layout.

### 3. Steps of a page

1. Read lines with fonts, and the small drawings.
2. Turn both kinds of symbols into words: `[1 action]`, `[2 actions]`, `[3 actions]`, `[free action]`, `[reaction]`,
   `[special]`, `[always active]`. `[opportunity]` and `[complication]` stand for the plot die's sides.
3. Leave out the running foot, page numbers, artists' names and the shop's order line.
4. Put lines in order: full-width parts, then the left column, then the right. A sidebar is a block of its own.
5. Join words split at a line's end and titles split into letters.
6. Read tables from the positions of their cells, with or without a frame.
7. Give each block its headings, page and position.

Which font means what is a table in one place (`styles.py`), with one entry per book line where they differ.

### 4. Nothing disappears silently

After a run each printed line is either in a block, or left out for a named reason (foot, page number, artist, order line).
Anything else is listed in the report with its page. An unknown small drawing beside text is listed too, never guessed.

### 5. Where the result goes

`books/canonical/cosmere/<book>.json` and a report beside it. A folder of its own, since everything that walks
`books/canonical/*.json` expects D&D entries. **Nothing of a Cosmere book enters `dnd_blocks` or `dnd_entities`,** so the D&D
chat can't answer with Cosmere rules. For the same reason "Ingest text" and the D&D-only actions are not offered for one.

### 6. The books are private

The repository is public. No page, picture or sentence of a book goes into a test, a commit in plain text or a log. Tests use
made-up pages; the check on the real books runs on this PC and reports only counts and page numbers.

### 7. Only the book proves the book

D&D books are compared with 5etools. For Cosmere there is no such source, and we don't look for one: the PDF is the only truth.
Nothing is filled in from elsewhere, not from the web and not by a language model. What we compare, tried on 2026-12-26:

| Check | Result of the trial |
| --- | --- |
| Each line of the table of contents stands on its page | Mistborn Handbook: 151 of 152 |
| Each talent named as a prerequisite has an entry | Mistborn Handbook: all but one ("Worse Case Scenario") |
| Defences are 10 + two attributes | 220 of 245 stat blocks; the other 25 are higher, probably a bonus |
| Names in the index | no use for talents: it lists almost none |

The first check belongs to this change. The others need entries, so they come with the books (B2 to B5), each of which names its
own checks. Good candidates there: a talent tree's box against the talent's own text, and a stat block printed in two books.

A failed check is a **question for a person, never a correction**: the book has exceptions and slips of its own. The reader shows
the page's picture beside the text, and a correction is kept by hand, as for the D&D books.

## Risks

- **A mistake that is the same in both places** is not found by any check. That is why pages are also compared by eye (task 3).
- **A later book uses other styles.** It shows in the report as unread lines, and gets an entry in the style table.
- **A shape could mean two things.** Shapes are compared by their number of parts and their proportions; the seven known ones
  differ clearly. An unknown one is reported.
- **Big files.** The handbooks are 150 to 250 MB; the upload and the reader's memory must take that.
