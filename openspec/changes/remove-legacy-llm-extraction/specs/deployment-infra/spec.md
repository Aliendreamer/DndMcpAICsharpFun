## MODIFIED Requirements

### Requirement: API collection matches registered routes

The importable API collection SHALL contain a request for every registered route, keeping `dnd-mcp-api.insomnia.json` in sync with the `.http` file and the registered endpoints, and SHALL NOT contain a request for any route that is no longer registered (for example `POST /admin/canonical/normalize`). (COR-22)

#### Scenario: Every route has a collection entry
- **WHEN** the registered routes are compared to the collection
- **THEN** every registered route has a corresponding request

#### Scenario: Removed routes have no collection entry
- **WHEN** the collection is searched for `/admin/canonical/normalize`, `/admin/canonical/fix-types`, or the `extract-entities`, `reground-entities`, `backfill-entities` and `flag-unknown-entities` book routes
- **THEN** no request is found
