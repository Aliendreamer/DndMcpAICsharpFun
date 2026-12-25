# postgres-test-isolation Specification

## Purpose
Database tests run against a real PostgreSQL and don't influence each other.

## Requirements

### Requirement: Persistence tests run against real Postgres via Testcontainers
The system's persistence tests SHALL execute against a real PostgreSQL instance provided by Testcontainers, so they exercise the Npgsql provider and Postgres SQL behavior rather than a substitute engine. A single container SHALL be shared by the test classes, each borrowing its own copy of a migrated template database. Migrations and the emptying of tables SHALL run as the owner login; the code under test SHALL connect as the runtime role `dnd_app`, which the test server creates, so row-level security applies in every persistence test.

#### Scenario: One container serves the persistence tests
- **WHEN** persistence tests run
- **THEN** a single `postgres:18-alpine` container serves them, the `dnd_app` role is created, migrations are applied as the owner to a template database, and the `AppDbContext` under test connects as `dnd_app`

#### Scenario: Non-persistence tests need no database
- **WHEN** tests outside the persistence collection run
- **THEN** they do not start a Postgres container

### Requirement: Tests are isolated by emptying the database
The system SHALL delete the rows of all tables before each persistence test, keeping the schema, so tests are independent without recreating the container or the database per test.

#### Scenario: State does not leak between tests
- **WHEN** one persistence test inserts rows and a subsequent test runs
- **THEN** the subsequent test sees a clean database (all tables emptied)
