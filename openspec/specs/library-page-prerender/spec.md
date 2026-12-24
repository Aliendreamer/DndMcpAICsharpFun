# library-page-prerender Specification

## Purpose
TBD - created by archiving change library-page-prerender. Update Purpose after archive.

## Requirements

### Requirement: Pre-render library page images once
The system SHALL provide an admin action that renders every not-yet-cached reader page image (and the cover) of one or
all registered books into the book extractor's persistent cache, skipping pages already cached.

#### Scenario: First run renders missing pages
- **WHEN** an admin starts the render job for all books
- **THEN** every page without a cached reader image is rendered and cached, and the status reports rendered, skipped and failed counts

#### Scenario: Re-run is cheap
- **WHEN** the job is started again after a finished run
- **THEN** no page is rendered again and every page is reported as skipped

#### Scenario: Only one job at a time
- **WHEN** a render job is started while one is running
- **THEN** no second job starts, the books the running job does not have yet are added to it, and its status (which
  counts them) is returned

#### Scenario: The same books again
- **WHEN** a render job is started for books the running job already has
- **THEN** the running job's status is returned unchanged

### Requirement: New books are rendered automatically
The system SHALL start the render job for a book when the book is registered, without failing the registration if the
job cannot start.

#### Scenario: Register a book
- **WHEN** a new book is registered
- **THEN** a render job for that book starts in the background

### Requirement: No work on start
The system SHALL NOT render pages on application or extractor start.

#### Scenario: Restart
- **WHEN** the app and the extractor restart
- **THEN** no render job starts until an admin or a registration starts one
