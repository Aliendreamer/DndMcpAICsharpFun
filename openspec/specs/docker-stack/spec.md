# docker-stack

## Purpose

Defines the containerisation and Docker Compose requirements for running the full application stack locally and in production.
## Requirements
### Requirement: Docker Compose defines the app and the book extractor
The system SHALL provide a `docker-compose.yml` that defines the services `app` (ASP.NET Core) and `book-extractor`, both joined to the external `devinfra` network, where Postgres, Qdrant, Ollama and SearXNG are provided.

#### Scenario: Stack starts cleanly

- **WHEN** the devinfra services are up and `docker compose up` is run from the project root
- **THEN** `app` and `book-extractor` start and reach a healthy state

#### Scenario: Development health follows readiness

- **WHEN** Postgres or Qdrant is not reachable
- **THEN** the `app` service of `docker-compose.yml` does not report healthy

### Requirement: Books are kept outside the app image
The system SHALL mount the PDF books directory into `app`: the host directory `./books` in `docker-compose.yml`, the named volume `books_data` in `docker-compose.prod.yml`.

#### Scenario: Books are mounted in app container

- **WHEN** the `app` container starts
- **THEN** the books are accessible at the configured `Ingestion:BooksPath`

### Requirement: Dockerfile uses multi-stage build
The system SHALL provide a `Dockerfile` with a build stage (`sdk:11.0`) and a runtime stage (`aspnet:11.0`), producing a minimal final image.

#### Scenario: Image builds successfully

- **WHEN** `docker build` is run from the project root
- **THEN** the image is produced without error and contains no SDK tooling

### Requirement: Admin API key is injected via environment variable
The system SHALL read the admin API key from the encrypted `Config/appsettings.Production.json` file loaded automatically by the ASP.NET Core host at runtime. The `Admin__ApiKey` environment variable SHALL NOT be defined in `docker-compose.yml`.

#### Scenario: Key is loaded from encrypted config

- **WHEN** the `app` container starts with git-crypt-decrypted config files present
- **THEN** the app reads `Admin:ApiKey` from `Config/appsettings.Production.json` without any environment variable override

### Requirement: Each compose file sets its own environment
`docker-compose.yml` SHALL set `ASPNETCORE_ENVIRONMENT=Development` and `docker-compose.prod.yml` SHALL set `ASPNETCORE_ENVIRONMENT=Production`; `start.sh` SHALL choose the file, and no shell variable or `.env` file takes part.

#### Scenario: Development environment is set via start.sh

- **WHEN** `./start.sh Development` is run
- **THEN** the `app` container receives `ASPNETCORE_ENVIRONMENT=Development` and loads `Config/appsettings.Development.json`

#### Scenario: Production environment is set via start.sh

- **WHEN** `./start.sh Production` is run
- **THEN** the `app` container receives `ASPNETCORE_ENVIRONMENT=Production` and loads `Config/appsettings.Production.json`
