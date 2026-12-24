# book-administration Specification

## Purpose
The Books tab: every registered book, its live state, and the per-book pipeline actions, run from the app with the
admin's sign-in instead of the admin API key.

## Requirements

### Requirement: Books tab lists books with live state

The Books tab SHALL list every registered book with display name, 5etools key, page count, entity count and state. The
state SHALL be the running action with its progress when one runs, else the last action's outcome (done or failed with
its error), and SHALL update without a reload.

#### Scenario: Progress shown

- **WHEN** an admin starts "Render pages" on a book
- **THEN** that book's row shows the action running with page progress until it finishes

#### Scenario: Last error kept

- **WHEN** an action on a book fails and the app restarts
- **THEN** the book's row still shows the failure and its error

### Requirement: Books list is searched, filtered, paged and cached

The Books tab SHALL page the book list in the database, 50 books per page, ordered by title, with a search on title or
5etools key and an edition filter (All, 2014, 2024); the filter and page SHALL live in the page address. The page result
SHALL be cached and invalidated when a book is registered, deleted or finishes an action; live job state is never
cached.

#### Scenario: Search a page

- **WHEN** the admin searches "guide" with edition 2014
- **THEN** only 2014 books whose title or key contains "guide" are listed, at most 50 per page, with the total count

### Requirement: Book list API is paged and cacheable

`GET /admin/books` SHALL default to 50 records (at most 200), accept the search and edition filters, and send
`Cache-Control: private, max-age=30` and an `ETag`; a matching `If-None-Match` SHALL get `304 Not Modified`.

#### Scenario: Unchanged list

- **WHEN** a script repeats `GET /admin/books` with the `ETag` it received and nothing changed
- **THEN** the response is `304 Not Modified` with no body

### Requirement: Per-book actions

Each book SHALL offer: ingest text, extract entities (programmatic books only), apply overrides, fill fields from
5etools, re-embed entities, sync related lore, rebuild rule tables, render pages, a read-only coverage report, and
delete. Each action SHALL run the same service the matching `/admin` route uses and report to the book job tracker. While
an action runs on a book, that book's other actions SHALL be unavailable.

#### Scenario: Second action blocked

- **WHEN** extraction is running on a book
- **THEN** that book's action buttons are disabled until it ends

### Requirement: Delete needs the book's name

Deleting a book SHALL require the admin to type the book's display name, then remove the book as the existing book
deletion does.

#### Scenario: Wrong name

- **WHEN** the admin types a different name
- **THEN** the delete button stays disabled

### Requirement: Register a book

The tab SHALL register a new book from an uploaded PDF with a display name and an optional 5etools source key, which
the registration service validates against the 5etools registry (an unknown key is refused with a readable message). Registration SHALL start page rendering for the book, as the
`/admin/books/register` route does.

#### Scenario: Register

- **WHEN** an admin uploads a PDF with a name and key
- **THEN** the book appears in the list and its pages start rendering

### Requirement: Render all pages

The tab SHALL start rendering every registered book's pages and show the job's progress (books and pages done).

#### Scenario: Render all

- **WHEN** an admin clicks "Render all pages"
- **THEN** the render job starts for all registered books and its progress is shown

#### Scenario: Every Books page follows the run

- **WHEN** a render-all run is going and an admin opens the Books tab, or has it open in another tab
- **THEN** that page shows the run's progress (book N of M and the current book) and the "Render all pages" button
  is disabled until the run ends, without a reload

#### Scenario: Second start refused

- **WHEN** a render-all run is going and a second start is requested
- **THEN** no new run starts and the admin is told one is already running

#### Scenario: Run outlives the page

- **WHEN** the admin who started the run closes the Books tab
- **THEN** the run keeps being watched and its end is shown on any Books page open at that time

#### Scenario: Run started elsewhere is picked up

- **WHEN** the extractor is already rendering (started before an app restart or through the HTTP route) and an admin
  opens the Books tab
- **THEN** the page shows that run's progress and the button is disabled until it ends

### Requirement: Long book jobs report progress numbers

While extract entities or ingest text (block ingest) runs on a book, the book's row SHALL show progress numbers that update without
a reload: pages done of pages total for extract entities; a "reading PDF" note and then chunks embedded of total for
ingest text.

#### Scenario: Extract shows pages

- **WHEN** an admin starts extract entities on a book and the extractor has processed some pages
- **THEN** the book's row shows "Running: Extract entities (done/total)" with the extractor's page counts

#### Scenario: Ingest shows reading then chunks

- **WHEN** an admin starts ingest text on a book
- **THEN** the row shows the reading-PDF note while the PDF is read, then chunks embedded of total after each batch

### Requirement: Lost and failed work is shown on the book

A book whose work was still waiting when the app stopped SHALL show after the start that the work was lost and has to be started again. A search update that fails after a review SHALL be shown on
its book, naming the entry.

#### Scenario: Restart with work waiting

- **WHEN** the app restarts while "Ingest text" of a book waits
- **THEN** the book shows that it failed because of the restart, and nothing starts by itself

#### Scenario: The search update fails

- **WHEN** an entry is approved while Ollama is down
- **THEN** the book shows the failed update with the entry's name
