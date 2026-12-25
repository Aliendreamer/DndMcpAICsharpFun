# developer-onboarding Specification

## Purpose
What the README and CLAUDE.md must tell a new developer.
## Requirements
### Requirement: README provides complete developer onboarding
The system SHALL provide a `README.md` at the project root that enables a new developer to understand, set up, and run the project without any additional context. The README SHALL NOT contain secrets, API keys, or credentials.

#### Scenario: New developer can understand the project purpose

- **WHEN** a developer reads the README Overview and Architecture sections
- **THEN** they understand that the project is a D&D RAG API that ingests PDF rulebooks, embeds them via Ollama into Qdrant, and exposes semantic search over HTTP

#### Scenario: Developer can identify all prerequisites with versions

- **WHEN** a developer reads the Prerequisites section
- **THEN** they see specific version requirements for Docker, docker compose v2, git-crypt, .NET 11 SDK, and Node 24+

#### Scenario: Developer can configure Claude Code from scratch

- **WHEN** a developer reads the Claude Code Setup section
- **THEN** they have step-by-step instructions to install: openspec CLI, user-scoped plugins (superpowers, serena), project-scoped plugins (csharp-lsp, dotnet-ai and the full dotnet-agent-skills suite), and how to install and expose the C# LSP server

#### Scenario: Developer can run the stack locally

- **WHEN** a developer reads the Running Locally section
- **THEN** they know to run `git-crypt unlock` first, then `./start.sh Development` or `./start.sh Production`, and understand what each environment configures differently

#### Scenario: Developer can find all API endpoints

- **WHEN** a developer reads the API Reference section
- **THEN** they see all endpoints documented: health checks (`/health`, `/ready`), admin book management (`POST /admin/books/register`, `GET /admin/books`, `POST /admin/books/{id}/ingest-blocks`, `DELETE /admin/books/{id}`), retrieval search (`GET /retrieval/search`, `GET /admin/retrieval/search`), and metrics (`GET /metrics`)

#### Scenario: Developer can find all observability UIs

- **WHEN** a developer reads the Observability section
- **THEN** they see the devinfra URLs for Grafana (`grafana.pcc.localhost`), Prometheus (`prometheus.pcc.localhost`), pgAdmin (`pgadmin.pcc.localhost`), and Qdrant UI (`qdrant.pcc.localhost/dashboard`)

### Requirement: CLAUDE.md documents the API Contracts convention
The system SHALL include an "API Contracts" section in `CLAUDE.md` that instructs Claude Code to update `DndMcpAICsharpFun.http` whenever any endpoint is added, changed, or removed.

#### Scenario: Convention is discoverable by Claude Code

- **WHEN** Claude Code starts a session in this repository
- **THEN** it reads the API Contracts rule from `CLAUDE.md` and applies it to any task involving endpoint changes

#### Scenario: Rule covers all HTTP method types

- **WHEN** a developer or AI adds a route using `MapGet`, `MapPost`, `MapPut`, or `MapDelete`
- **THEN** the CLAUDE.md rule requires a corresponding update to `DndMcpAICsharpFun.http` in the same commit

