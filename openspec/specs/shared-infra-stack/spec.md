# shared-infra-stack Specification

## Purpose
TBD - created by archiving change keycloak-profile-theme-devinfra. Update Purpose after archive.

## Requirements

### Requirement: The app runs on the devinfra stack
The app's compose files SHALL join the external network `devinfra` (from `~/projects/scriptsRepo/docker`) and SHALL NOT reference `personalcommandcenter_default`. The app SHALL reach `postgres`, `qdrant`, `ollama`, `searxng` and `otel-collector` by those service names. Keycloak SHALL keep its public address `http://localhost:8180/realms/Dnd`, and the app's backchannel SHALL be `http://keycloak.pcc.localhost` through devinfra's Traefik, which answers the `*.pcc.localhost` names as network aliases on `devinfra`.

#### Scenario: App starts on devinfra

- **WHEN** only the devinfra services the app needs are running and the app container starts
- **THEN** `/ready` reports healthy, and sign-in, chat with search, and an entity lookup work

#### Scenario: Observability is optional

- **WHEN** the `obs` group is not running
- **THEN** the app still starts and serves requests

### Requirement: MinerU is not part of devinfra
The devinfra stack SHALL NOT define a MinerU service. The app SHALL start and serve chat, lookups and entity ingestion without it. Block ingestion MAY fail with a connection error until roadmap 16 replaces it.

#### Scenario: Ingest blocks without MinerU

- **WHEN** an admin starts "Ingest blocks" for a book
- **THEN** the job fails with an error naming the PDF converter, and the app keeps running

### Requirement: Devinfra creates the app's database login
The devinfra stack SHALL have a one-shot service `dnd-app-role-init`. It SHALL create or fix the `dnd_app` login (LOGIN, NOSUPERUSER, NOBYPASSRLS, NOCREATEDB, NOCREATEROLE, no group roles, CONNECT on `dnd`) with the Postgres password (`PGPASSWORD`), the same one the app uses unless it sets its own; an existing role keeps its password. It SHALL skip with a message when the `dnd` database does not exist. It SHALL be in its own profile `dnd`, so stacks that don't run this app never start it.

#### Scenario: Role is created

- **WHEN** `dnd-app-role-init` runs against a Postgres with a `dnd` database and no `dnd_app` role
- **THEN** `dnd_app` exists with those flags, and `DbRoleGuard` lets the app start

### Requirement: Live data moves to devinfra once, without re-ingesting
A one-time copy SHALL move the PersonalCommandCenter volumes for Postgres, Qdrant and Ollama into devinfra's `postgres-data`, `qdrant-data` and `ollama-data`, with both stacks stopped. The copy SHALL refuse to write into a destination volume that already holds data. It SHALL leave the source volumes unchanged. After the copy, the app's users, campaigns, heroes, chat history, Keycloak users and realms, every Qdrant collection and every Ollama model SHALL be present, with no book re-ingest.

#### Scenario: Copy succeeds

- **WHEN** the copy runs with both stacks stopped and the devinfra volumes empty
- **THEN** devinfra starts and shows the same users, campaigns, entity and block counts, and model list as before

#### Scenario: Destination not empty

- **WHEN** a devinfra destination volume already holds data
- **THEN** the copy stops before writing anything and says which volume

### Requirement: The live realm is brought up to date by a script
Because realm import skips an existing realm, an idempotent script `keycloak/apply-dnd-realm.sh` in devinfra SHALL apply the realm settings to the live `Dnd` realm: the user profile (username and email only), the login and email themes `dnd`, and the existing admin settings (the `dnd-web` service account and its realm-management roles, SMTP to Mailpit, reset password on). `Dnd-realm.json` SHALL carry the same settings for a fresh start.

#### Scenario: Run twice

- **WHEN** the script runs twice against the live realm
- **THEN** the second run succeeds and changes nothing

### Requirement: The app is also served through Traefik
devinfra's Traefik SHALL route `http://dnd.pcc.localhost` to the app container, and the proxy SHALL answer that name on the `devinfra` network. Signing in and out SHALL work from that address. `http://localhost:5101` SHALL keep working, and MCP SHALL stay on it.

#### Scenario: Sign in through Traefik

- **WHEN** a signed-out user opens `http://dnd.pcc.localhost/campaigns` and signs in
- **THEN** they land on `http://dnd.pcc.localhost/campaigns`, signed in, and live pages update

#### Scenario: Old address still works

- **WHEN** a user opens `http://localhost:5101`
- **THEN** sign-in works as before
