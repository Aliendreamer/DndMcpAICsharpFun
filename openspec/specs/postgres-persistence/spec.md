# postgres-persistence Specification

## Purpose
The app's relational data lives in PostgreSQL, reached through EF Core.

## Requirements

### Requirement: Relational data is persisted in PostgreSQL via Npgsql
The system SHALL persist all relational data (ingestion records, users, campaigns, heroes, snapshots, chat turns) in PostgreSQL through the single `AppDbContext` using the Npgsql provider.

#### Scenario: App connects to Postgres on startup
- **WHEN** the application starts with a valid Postgres connection configured
- **THEN** `AppDbContext` connects via Npgsql and EF migrations are applied, creating all tables

### Requirement: Database connection is configured by a connection string
The system SHALL read two Postgres logins from configuration, overridable by environment variables: the schema-owner login (host, port, database, user, password) used only for migrations, and the runtime login (`Postgres__AppUser`, `Postgres__AppPassword`, role `dnd_app`, not the table owner, no superuser or BYPASSRLS) used for every other query so that row-level security applies. Secrets SHALL NOT be committed in clear text; credentials SHALL come from the git-crypt `Config/appsettings*.json` files or environment variables. The app SHALL refuse to start when the runtime login is the owner login or a role that bypasses row-level security.

#### Scenario: Connection comes from configuration
- **WHEN** the app builds the data-context options
- **THEN** the connection strings for both logins are composed from configuration/environment, not a hardcoded value

#### Scenario: Startup tolerates Postgres readiness
- **WHEN** Postgres is briefly unavailable at startup
- **THEN** the connection retries (retry-on-failure) rather than crashing immediately

### Requirement: The model maps enums as strings and the character sheet as JSON
The `AppDbContext` model SHALL define its tables, indexes and unique constraints, SHALL store enums as strings, and SHALL store `CharacterSheet` as a JSON column.

#### Scenario: Character sheet round-trips
- **WHEN** a hero snapshot is saved to Postgres and loaded again
- **THEN** the character sheet is the same as what was saved
