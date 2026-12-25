# unified-app-host Specification

## Purpose
One host serves the API, the MCP server and the pages.
## Requirements
### Requirement: A single host serves the API, MCP server, and Blazor UI
The system SHALL run as one ASP.NET Core host that simultaneously exposes the ingestion/RAG/admin API, the MCP server endpoint (`/mcp`), and the Blazor UI, on a single port (5101). There SHALL be exactly one deployable application project.

#### Scenario: UI and API served from one host
- **WHEN** the application is running
- **THEN** Blazor UI routes (e.g. login, campaigns, heroes, chat) and API routes (e.g. `/admin/...`, `/retrieval/...`, `/mcp`) are all served by the same process on port 5101

### Requirement: Cookie authentication for the UI coexists with API-key and MCP auth
The system SHALL authenticate Blazor UI users via cookie authentication while guarding the `/admin` API routes with the admin API key (the Blazor admin pages use the `dnd-admin` role) and `/mcp` with an MCP key or a realm access token. The auth schemes SHALL be path-scoped and SHALL NOT interfere with one another.

#### Scenario: UI requires a signed-in user
- **WHEN** an unauthenticated user requests a protected UI page
- **THEN** they are redirected to the login page

#### Scenario: Admin API still requires the API key
- **WHEN** a request hits an `/admin` route without a valid `X-Admin-Api-Key`
- **THEN** the request is rejected regardless of any UI cookie state

#### Scenario: MCP endpoint still requires the MCP key
- **WHEN** a request hits `/mcp` without a valid MCP key or access token
- **THEN** the request is rejected by the MCP auth middleware


