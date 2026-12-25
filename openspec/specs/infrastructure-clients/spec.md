# infrastructure-clients

## Purpose

Defines the requirements for registering and configuring external infrastructure clients (Qdrant, Ollama, PdfPig) in the DI container, along with typed options and health checks.

## Requirements

### Requirement: Qdrant client is registered in DI
The system SHALL register a `QdrantClient` instance in the DI container, configured from `appsettings.json` under the `Qdrant` section (host, port).

#### Scenario: Client resolves from DI

- **WHEN** a service requests `QdrantClient` from the DI container
- **THEN** a configured instance is returned without error

#### Scenario: Missing Qdrant config throws on startup

- **WHEN** the `Qdrant:Host` configuration value is empty
- **THEN** the application fails to start with a descriptive configuration error

### Requirement: Ollama client is registered in DI
The system SHALL register an `OllamaApiClient` (OllamaSharp) instance in the DI container, configured from `appsettings.json` under the `Ollama` section (base URL, embedding model name).

#### Scenario: Client resolves from DI

- **WHEN** a service requests `OllamaApiClient` from the DI container
- **THEN** a configured instance is returned without error

### Requirement: PDF bookmark reader is available
The system SHALL register `IPdfBookmarkReader`, backed by PdfPig, which reads a PDF's bookmark tree. Page text does not come from PdfPig.

#### Scenario: Bookmark reader is resolvable

- **WHEN** the ingestion pipeline requests an `IPdfBookmarkReader`
- **THEN** a PdfPig-backed reader is returned

### Requirement: Typed options classes exist for all infrastructure
The system SHALL provide `QdrantOptions`, `OllamaOptions`, and `IngestionOptions` strongly-typed classes bound via `IOptions<T>`.

#### Scenario: Options are populated from config

- **WHEN** `IOptions<QdrantOptions>` is resolved
- **THEN** its properties reflect the values in `appsettings.json`

### Requirement: Health checks report Qdrant and Ollama reachability

The system SHALL expose `GET /health` as liveness, which runs no dependency check and returns HTTP 200 while the process
serves requests. The system SHALL expose `GET /ready` and `GET /health/ready` as readiness, which check Postgres, Qdrant,
Ollama and the system that runs the fights, each with a timeout below the container healthcheck timeout. Postgres or
Qdrant unreachable, or a fight system that does not answer, SHALL make readiness `Unhealthy` (HTTP 503); Ollama
unreachable SHALL make it `Degraded` (HTTP 200). Readiness SHALL answer with a
JSON body naming the overall status and each check's name, status, duration and description, and SHALL NOT include
exception text or connection strings.

#### Scenario: Both dependencies healthy

- **WHEN** Postgres, Qdrant and Ollama are reachable
- **THEN** `GET /ready` returns HTTP 200 with overall status `Healthy` and one `Healthy` entry per check

#### Scenario: Ollama unreachable

- **WHEN** Ollama is not reachable and Postgres and Qdrant are
- **THEN** `GET /ready` returns HTTP 200 with overall status `Degraded` and the `ollama` entry `Degraded`

#### Scenario: One dependency unreachable

- **WHEN** Postgres or Qdrant is not reachable
- **THEN** `GET /ready` returns HTTP 503 with overall status `Unhealthy` and names the failed check

#### Scenario: The fight system has stopped

- **WHEN** the fight system does not answer and every other dependency is reachable
- **THEN** `GET /ready` returns HTTP 503 and names the `fights` entry as failed

#### Scenario: Liveness ignores dependencies

- **WHEN** every dependency is unreachable but the app process is running
- **THEN** `GET /health` returns HTTP 200

#### Scenario: No secrets in the body

- **WHEN** a check fails with an exception whose message holds a host or connection detail
- **THEN** the readiness body carries the check's description only, not the exception message
