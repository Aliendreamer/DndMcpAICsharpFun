## ADDED Requirements

### Requirement: Blocks job

The extractor service SHALL accept `POST /jobs` with `kind: "blocks"` and return the book's pieces in reading order
as `{ "items": [ { "type", "text", "page", "level" } ] }` (`type` is `section_header`, `text` or `table`; 1-based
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

### Requirement: Blocks keep sidebars and flatten tables

In the blocks job, sidebars and margin notes MUST be kept as `text` items, each table MUST be one `table` item with one
row per line and cells joined by ` | `, and running heads and page numbers MUST be left out.

#### Scenario: Table flattened

- **WHEN** a page has a table
- **THEN** one `table` item holds its rows, one per line, cells joined by ` | `

#### Scenario: Running head dropped

- **WHEN** a page has a running head and page number
- **THEN** neither appears as an item
