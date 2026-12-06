# Proposal

## Why

Table 6 of the dotnet/extensions roadmap asked for `/health` to also check Ollama and Qdrant. A recon on 2026-12-06
found it already does, but in the wrong way: `/health`, `/ready` and `/health/ready` all run the same checks, so the
"liveness" endpoint fails whenever Ollama is busy or reloading a model (the container then shows `unhealthy` although
the app serves logins, campaigns and lookups fine). Postgres, which login, campaigns and chat need, is not checked at
all, and the response is a bare `Healthy`/`Unhealthy` word that does not say which dependency broke.

## What Changes

- `/health` becomes liveness only: it runs no dependency checks and answers 200 while the process serves requests.
- `/ready` and `/health/ready` are readiness: Postgres (new check), Qdrant and Ollama.
- Ollama unreachable reports `Degraded` (HTTP 200), not `Unhealthy`; Postgres or Qdrant unreachable reports `Unhealthy`
  (HTTP 503).
- Readiness answers with a JSON body: overall status plus each check's name, status, duration and description. No
  exception text, no connection strings. The endpoints stay public.
- Each readiness check has a timeout so a hung dependency cannot hold `/ready` past Docker's 5 s healthcheck timeout.
- The Dockerfile `HEALTHCHECK` and the compose healthcheck probe `/ready` instead of `/health` (keeps COR-25: unhealthy
  when not ready).
- Microsoft `HealthChecks.Common`, `Probes` and `ResourceUtilization` are not adopted.
- `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json` and `README.md` describe the new contract.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `infrastructure-clients`: the health requirement splits liveness from readiness, adds Postgres, makes Ollama degraded
  instead of unhealthy, and adds the JSON body.
- `ollama-health-check-tests`: Ollama unreachable now yields `Degraded`, not `Unhealthy`.

## Impact

- Code: `Program.cs` (health registration and mapping), new `PostgresHealthCheck`, `OllamaHealthCheck` result status,
  a small JSON response writer.
- Deployment: `Dockerfile` and `docker-compose.yml` healthcheck path.
- Docs/contracts: `.http`, Insomnia collection, README endpoint table.
- No new NuGet package.
