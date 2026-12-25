# data-browsers Specification

## Purpose
The web pages for looking into the stored data during development.
## Requirements
### Requirement: The database tables can be browsed
The system SHALL document that pgAdmin, provided by the shared devinfra stack (`tools` group), is served at `http://pgadmin.pcc.localhost`, allowing developers to browse and query the application's tables.

#### Scenario: Tables are visible

- **WHEN** a browser navigates to `http://pgadmin.pcc.localhost` and connects to the Postgres server
- **THEN** the application's tables (including `IngestionRecords`) are listed and rows are browsable

#### Scenario: SQL queries can be executed

- **WHEN** a developer enters a SQL SELECT statement in the pgAdmin query tool
- **THEN** the results are returned and displayed in the browser

### Requirement: Qdrant Web UI is documented and accessible
The system SHALL document that the Qdrant built-in Web UI is served by the shared devinfra stack at `http://qdrant.pcc.localhost/dashboard`, allowing developers to browse collections and run test queries.

#### Scenario: Qdrant dashboard loads

- **WHEN** a browser navigates to `http://qdrant.pcc.localhost/dashboard`
- **THEN** the Qdrant Web UI loads and lists existing collections

#### Scenario: Collection content can be inspected

- **WHEN** a developer selects a collection in the Qdrant Web UI
- **THEN** vector count, payload schema, and sample points are displayed

