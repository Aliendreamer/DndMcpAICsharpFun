# Spec Delta

## MODIFIED Requirements

### Requirement: Health checks report Qdrant and Ollama reachability

The system SHALL expose `GET /health` as liveness, which runs no dependency check and returns HTTP 200 while the process
serves requests. The system SHALL expose `GET /ready` and `GET /health/ready` as readiness, which check Postgres, Qdrant
and Ollama, each with a timeout below the container healthcheck timeout. Postgres or Qdrant unreachable SHALL make
readiness `Unhealthy` (HTTP 503); Ollama unreachable SHALL make it `Degraded` (HTTP 200). Readiness SHALL answer with a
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

#### Scenario: Liveness ignores dependencies

- **WHEN** every dependency is unreachable but the app process is running
- **THEN** `GET /health` returns HTTP 200

#### Scenario: No secrets in the body

- **WHEN** a check fails with an exception whose message holds a host or connection detail
- **THEN** the readiness body carries the check's description only, not the exception message
