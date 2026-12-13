## MODIFIED Requirements

### Requirement: Removed admin endpoints are absent from .http and from routing
The `DndMcpAICsharpFun.http` file SHALL NOT contain example blocks for `POST /admin/books/{id}/extract`, `POST /admin/books/{id}/ingest-json`, `POST /admin/books/{id}/extract-page/{pageNumber}`, `POST /admin/books/{id}/cancel-extract`, `POST /admin/books/{id}/extract-entities`, `POST /admin/books/{id}/reground-entities`, `POST /admin/books/{id}/backfill-entities` (all types and one type), `POST /admin/books/{id}/flag-unknown-entities`, `POST /admin/canonical/fix-types`, or `POST /admin/canonical/normalize`. The application SHALL respond with HTTP 404 to any request against those routes.

#### Scenario: Calls to removed routes return 404

- **WHEN** any HTTP method is issued against `/admin/books/{id}/extract`, `/admin/books/{id}/ingest-json`, `/admin/books/{id}/extract-page/{n}`, `/admin/books/{id}/cancel-extract`, `/admin/books/{id}/extract-entities`, `/admin/books/{id}/reground-entities`, `/admin/books/{id}/backfill-entities`, `/admin/books/{id}/flag-unknown-entities`, `/admin/canonical/fix-types`, or `/admin/canonical/normalize`
- **THEN** the application returns HTTP 404 because the route is no longer registered

#### Scenario: .http file does not document removed endpoints

- **WHEN** the `.http` file is searched for `extract-entities`, `reground-entities`, `backfill-entities`, `flag-unknown-entities`, `fix-types`, `canonical/normalize`, `ingest-json`, `extract-page`, or `cancel-extract`
- **THEN** no example block is dedicated to a removed route, and the surviving routes (for example `extract-programmatic`) are documented
