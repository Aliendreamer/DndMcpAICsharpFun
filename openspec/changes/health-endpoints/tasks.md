# Tasks

## 1. Health endpoints

- [ ] 1.1 `PostgresHealthCheck` over `IDbContextFactory<AppDbContext>.Database.CanConnectAsync`, with tests
- [ ] 1.2 `OllamaHealthCheck` returns `Degraded` on failure; update its tests
- [ ] 1.3 Register postgres/qdrant/ollama tagged `ready` with a 3 s timeout; map `/health` (no checks) and
  `/ready` + `/health/ready` (tag `ready`, JSON writer without exception text)
- [ ] 1.4 Endpoint tests: liveness 200 with failing deps; readiness Healthy/Degraded/Unhealthy codes and JSON shape; no
  exception message in the body
- [ ] 1.5 `Dockerfile` and `docker-compose.yml` healthchecks probe `/ready`
- [ ] 1.6 `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`, README endpoint table (lint clean)
- [ ] 1.7 Full suite green with 0 warnings

## 2. Live check and close

- [ ] 2.1 Rebuild the app container; healthy; `/ready` JSON lists three Healthy checks; `/health` 200; baseline
  searches byte-identical
- [ ] 2.2 Roadmap: Table 6 done (Microsoft Common/Probes/ResourceUtilization not adopted); Table 2 next
