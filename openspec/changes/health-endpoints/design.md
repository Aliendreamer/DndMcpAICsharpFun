# Design

## Context

`Program.cs` registers `QdrantHealthCheck` (`ListCollectionsAsync`) and `OllamaHealthCheck` (`ListLocalModelsAsync`)
untagged and maps `/health`, `/ready` and `/health/ready` with no predicate, so all three run both checks. Docker
(`Dockerfile` `HEALTHCHECK`, compose `healthcheck`) probes `/health` every 15 s with a 5 s timeout. Nothing in compose
waits on the app's health, and `restart: unless-stopped` does not restart an unhealthy container, so the Docker status
is an indicator, not a trigger. Relational data uses `IDbContextFactory<AppDbContext>`. The `deployment-infra` spec
(COR-25) requires the container healthcheck to fail when the app is not ready.

## Goals / Non-Goals

**Goals:**

- Liveness and readiness mean different things and the endpoints say which.
- Readiness covers every dependency the app cannot serve without: Postgres and Qdrant.
- Ollama trouble (model reload, GPU busy) is visible but does not mark the container unhealthy.
- One look at `/ready` says which dependency is broken.

**Non-Goals:**

- Microsoft `HealthChecks.Common` (manual out-of-service toggle — single host), `Probes` (Kubernetes TCP probes — this
  runs on Docker Compose), `ResourceUtilization` (Docker and Grafana already show CPU and memory).
- Checking SearXNG, the book extractor or the OTel collector (optional features; their callers already degrade).
- Auth on the health endpoints.

## Decisions

- **D1 Approaches:** A — Docker probes `/ready`, Ollama counts as `Degraded` (200) (picked by the owner: keeps COR-25
  and still fixes the Ollama false alarm); B — Docker probes a process-only `/health` (rejected: reverses COR-25 and
  hides a Postgres or Qdrant outage from the container status).
- **D2 Tags:** the three dependency checks carry the tag `ready`; `/health` maps with a predicate that runs no check;
  `/ready` and `/health/ready` run checks tagged `ready`.
- **D3 Postgres check:** a hand-written `PostgresHealthCheck` over `IDbContextFactory<AppDbContext>` and
  `Database.CanConnectAsync`, same shape as the existing two checks; no new package (owner's call, same pattern as
  Qdrant/Ollama).
- **D4 Ollama degraded:** `OllamaHealthCheck` returns `Degraded("Ollama is unreachable", ex)`; ASP.NET Core maps
  `Degraded` to 200 by default, `Unhealthy` to 503.
- **D5 JSON body:** readiness writes
  `{"status":"Healthy","checks":[{"name":"postgres","status":"Healthy","durationMs":12,"description":null}]}`;
  description only (never `exception`, never data); liveness keeps the default plain-text writer.
- **D6 Timeout:** each `ready` check is registered with a 3 s timeout (under Docker's 5 s); a timed-out check reports
  its failure status (Unhealthy for Postgres/Qdrant, Degraded for Ollama).
- **D7 Probe path:** `Dockerfile` and `docker-compose.yml` healthchecks curl `/ready`.

## Risks / Trade-offs

- A Postgres or Qdrant blip of over ~75 s (5 retries × 15 s) now shows the container unhealthy where before only an
  Ollama blip did; this is intended — the app really cannot serve then.
- With the Ollama retry pipeline (`AddDndResilience`) a slow Ollama may hit the 3 s timeout before the retries finish;
  the result is `Degraded`, which is the honest answer.
