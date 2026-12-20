## ADDED Requirements

### Requirement: Blocks job

The extractor service SHALL accept `POST /jobs` with `kind: "blocks"` and return the book's pieces in reading order
as `{ "items": [ { "type", "text", "page", "level" } ] }` (`type` is `section_header` or `text`; 1-based
`page`; `level` only on headings). The job MUST report pages done of total and share the one-job-at-a-time guard.

#### Scenario: Two-column page in order

- **WHEN** a page has two text columns
- **THEN** every item of the left column comes before the right column's items

#### Scenario: Sidebar kept

- **WHEN** a page has a sidebar box
- **THEN** its text appears as a `text` item on that page

#### Scenario: Entity job unchanged

- **WHEN** `POST /jobs` is sent without `kind`
- **THEN** it runs the entity extraction exactly as before

### Requirement: Blocks keep sidebars and table rows as text

In the blocks job, sidebars and margin notes MUST be kept as `text` items, table rows MUST stay in reading order as
lines of a `text` item (one printed row per line; the extractor has no general table finder, so no `table` items are
made), and running heads and page numbers MUST be left out.

#### Scenario: Table rows kept

- **WHEN** a page has a table
- **THEN** its rows appear, one per line, inside a `text` item on that page

#### Scenario: Running head dropped

- **WHEN** a page has a running head and page number
- **THEN** neither appears as an item
