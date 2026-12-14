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
