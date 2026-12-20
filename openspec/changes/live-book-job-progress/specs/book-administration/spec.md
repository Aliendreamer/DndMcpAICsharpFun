# Spec Delta

## MODIFIED Requirements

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

## ADDED Requirements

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
