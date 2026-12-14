## MODIFIED Requirements

### Requirement: Database connection is configured by a connection string
The system SHALL read two Postgres logins from configuration, overridable by environment variables, rather than a SQLite file path: the schema-owner login (host, port, database, user, password) used only for migrations, and the runtime login (`Postgres__AppUser`, `Postgres__AppPassword`, role `dnd_app`, not the table owner, no superuser or BYPASSRLS) used for every other query so that row-level security applies. Secrets SHALL NOT be committed; production credentials SHALL come from environment/secret configuration. The app SHALL refuse to start when the runtime login is the owner login or a role that bypasses row-level security.

#### Scenario: Connection comes from configuration
- **WHEN** the app builds the data-context options
- **THEN** the connection strings for both logins are composed from configuration/environment, not a hardcoded value

#### Scenario: Startup tolerates Postgres readiness
- **WHEN** Postgres is briefly unavailable at startup
- **THEN** the connection retries (retry-on-failure) rather than crashing immediately
