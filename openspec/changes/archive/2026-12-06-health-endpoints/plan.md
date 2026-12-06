# Health Endpoints Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** `/health` is liveness only; `/ready` and `/health/ready` check Postgres, Qdrant and Ollama (Ollama only
degrades) and answer with a JSON breakdown; Docker probes `/ready`.

**Architecture:** One static `HealthEndpoints` class in `Infrastructure/Health/` owns registration
(`AddDndHealthChecks`) and mapping (`MapDndHealthEndpoints`) plus the JSON writer; `Program.cs` calls both. A new
`PostgresHealthCheck` sits next to it; `OllamaHealthCheck` switches to `Degraded`. Endpoint tests build a small
`WebApplication` on `TestServer` (pattern: `DndMcpAICsharpFun.Tests/Retrieval/RetrievalEndpointsTests.cs`) with stub
checks tagged `ready`.

**Tech Stack:** .NET 11, ASP.NET Core health checks (in the shared framework — no new package), EF Core/Npgsql,
xunit v3, FluentAssertions, NSubstitute, Testcontainers Postgres (`PostgresFixture`, collection `"postgres"`).

**Spec:** `openspec/changes/health-endpoints/specs/infrastructure-clients/spec.md`,
`openspec/changes/health-endpoints/specs/ollama-health-check-tests/spec.md` (design: `openspec/changes/health-endpoints/design.md`)

## Global Constraints

- No new NuGet package. No Microsoft `HealthChecks.Common`, `Probes` or `ResourceUtilization`.
- Readiness tag is the string `ready`; check names are `postgres`, `qdrant`, `ollama`.
- Per-check timeout `TimeSpan.FromSeconds(3)`; `ollama` registered with `failureStatus: HealthStatus.Degraded`,
  `postgres`/`qdrant` with `HealthStatus.Unhealthy`.
- Readiness body: `{"status":"<Healthy|Degraded|Unhealthy>","checks":[{"name":"...","status":"...","durationMs":<long>,"description":<string|null>}]}`,
  content type `application/json`; never `entry.Exception` text, never `entry.Data`.
- Liveness `/health` runs no check (predicate `_ => false`), default plain-text writer.
- Status codes: ASP.NET defaults (Healthy 200, Degraded 200, Unhealthy 503).
- Descriptions: `"Postgres is unreachable"`, `"Qdrant is unreachable"` (unchanged), `"Ollama is unreachable"` (unchanged).
- Endpoint contract changes → `DndMcpAICsharpFun.http` AND `dnd-mcp-api.insomnia.json` in the same commit; README
  table lint clean (`pnpm lint:md`).
- Code edits with Serena tools; warnings are errors; implementers do not commit (the controller commits after the owner
  OKs rulings).

## Review Focus

- A check that throws out of `CheckHealthAsync` (not caught inside) → framework reports its `failureStatus`; the body
  still has no exception message → test in Task 2 (`Ready_CheckThrows_BodyHasNoExceptionMessage`).
- A hung dependency → readiness entry fails at the timeout with the registered failure status → Task 2 asserts the
  real registrations' `Timeout`/`FailureStatus`/`Tags` (`AddDndHealthChecks_RegistersReadyChecks`).
- `/health` with every readiness check failing or hung → still 200, quickly → Task 2 (`Health_IgnoresReadyChecks`).
- The 503 response is still JSON (content type and body), not an empty page → Task 2 (`Ready_Unhealthy_Returns503Json`).
- Postgres down while a factory itself throws on `CreateDbContextAsync` → Unhealthy, not an unhandled exception →
  Task 1 (`PostgresHealthCheck_FactoryThrows_ReturnsUnhealthy`).

---

### Task 1: Postgres check + Ollama degraded

**Files:**

- Create: `Infrastructure/Health/PostgresHealthCheck.cs`
- Modify: `Infrastructure/Ollama/OllamaHealthCheck.cs`
- Test: `DndMcpAICsharpFun.Tests/Persistence/PostgresHealthCheckTests.cs` (under Persistence so the no-DB filter skips it), `DndMcpAICsharpFun.Tests/Ollama/OllamaHealthCheckTests.cs`

**Interfaces:**

- Produces: `public sealed class PostgresHealthCheck(IDbContextFactory<AppDbContext> factory) : IHealthCheck` in namespace
  `DndMcpAICsharpFun.Infrastructure.Health`.

- [ ] **Step 1: Failing tests.** `PostgresHealthCheckTests` in `[Collection("postgres")]` with `PostgresFixture pg`
  (factory built as in `Resolution/ResolveSpellSlotsTests.cs` `DbFactory()`):
  - `PostgresHealthCheck_DatabaseReachable_ReturnsHealthy` → `result.Status.Should().Be(HealthStatus.Healthy)`.
  - `PostgresHealthCheck_DatabaseUnreachable_ReturnsUnhealthy` → factory over
    `Host=127.0.0.1;Port=1;Database=x;Username=x;Password=x;Timeout=2` → `Unhealthy`, description
    `"Postgres is unreachable"`.
  - `PostgresHealthCheck_FactoryThrows_ReturnsUnhealthy` → NSubstitute factory whose `CreateDbContextAsync` throws →
    `Unhealthy`, `result.Exception` is the thrown exception.
  - In `OllamaHealthCheckTests`, rename `..._ReturnsUnhealthy` to `CheckHealthAsync_WhenListLocalModelsFails_ReturnsDegraded`
    and assert `HealthStatus.Degraded` (description and attached exception assertions unchanged).
- [ ] **Step 2:** Run `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~HealthCheckTests"` → the new
  Postgres tests fail to compile / Ollama test fails on status.
- [ ] **Step 3:** Implement `PostgresHealthCheck.CheckHealthAsync`: `await using` a context from
  `CreateDbContextAsync(ct)`, `Database.CanConnectAsync(ct)`; `true` → `Healthy()`; `false` →
  `Unhealthy("Postgres is unreachable")`; any exception → `Unhealthy("Postgres is unreachable", ex)`. Ollama: `Unhealthy`
  → `Degraded` (same description, exception attached).
- [ ] **Step 4:** Same filter → PASS.

### Task 2: Endpoints, wiring, probe path, contracts

**Files:**

- Create: `Infrastructure/Health/HealthEndpoints.cs`
- Modify: `Program.cs:86-89` (registration) and `Program.cs:120-123` (mapping), `Dockerfile:44-45`,
  `docker-compose.yml:63`, `DndMcpAICsharpFun.http:6-13`, `dnd-mcp-api.insomnia.json` (health requests),
  `README.md:224-225`
- Test: `DndMcpAICsharpFun.Tests/Infrastructure/HealthEndpointsTests.cs`

**Interfaces:**

- Consumes: `PostgresHealthCheck` (Task 1), `QdrantHealthCheck`, `OllamaHealthCheck`.
- Produces, in `public static class HealthEndpoints` (namespace `DndMcpAICsharpFun.Infrastructure.Health`):
  - `public const string ReadyTag = "ready";`
  - `public static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(3);`
  - `public static IHealthChecksBuilder AddDndHealthChecks(this IServiceCollection services)` — registers `postgres`
    (`Unhealthy`), `qdrant` (`Unhealthy`), `ollama` (`Degraded`), each tags `[ReadyTag]`, timeout `CheckTimeout`.
  - `public static IEndpointRouteBuilder MapDndHealthEndpoints(this IEndpointRouteBuilder app)` — `/health`
    (`Predicate = _ => false`), `/ready` and `/health/ready` (`Predicate = r => r.Tags.Contains(ReadyTag)`,
    `ResponseWriter = WriteReadyJsonAsync`).
  - `internal static Task WriteReadyJsonAsync(HttpContext context, HealthReport report)` — body per Global Constraints,
    camelCase via `System.Text.Json`, `durationMs = (long)entry.Duration.TotalMilliseconds`.

- [ ] **Step 1: Failing tests** in `HealthEndpointsTests`: a `TestServer` app that calls `services.AddHealthChecks()` with
  stub `IHealthCheck`s (delegate `AddCheck(name, () => result, tags: ["ready"])` or an inline class) and
  `app.MapDndHealthEndpoints()`:
  - `Ready_AllHealthy_Returns200Json` → 200, `application/json`, `status` `Healthy`, one entry per stub with `name`,
    `status`, `durationMs`.
  - `Ready_OneDegraded_Returns200Degraded` → 200, `status` `Degraded`.
  - `Ready_Unhealthy_Returns503Json` → 503, `application/json`, `status` `Unhealthy`, failed entry named.
  - `Ready_CheckThrows_BodyHasNoExceptionMessage` → stub throws `new Exception("Host=secret-db;Password=pw")`; body
    does not contain `secret-db` nor `pw`.
  - `HealthReady_Alias_MatchesReady` → `/health/ready` same status code and `status` as `/ready`.
  - `Health_IgnoresReadyChecks` → with an Unhealthy `ready` stub, `/health` → 200, body `Healthy`.
  - `AddDndHealthChecks_RegistersReadyChecks` → build a provider from `new ServiceCollection().AddDndHealthChecks()`;
    `IOptions<HealthCheckServiceOptions>.Value.Registrations` has names `postgres`, `qdrant`, `ollama`, each with
    `Tags` containing `ready` and `Timeout == CheckTimeout`; `FailureStatus` `Unhealthy`, `Unhealthy`, `Degraded`.
- [ ] **Step 2:** `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~HealthEndpointsTests"` → fails to compile.
- [ ] **Step 3:** Implement `HealthEndpoints`; in `Program.cs` replace the `AddHealthChecks()...` block with
  `builder.Services.AddDndHealthChecks();` and the three `MapHealthChecks` lines with `app.MapDndHealthEndpoints();`.
- [ ] **Step 4:** Same filter → PASS.
- [ ] **Step 5:** `Dockerfile` `HEALTHCHECK` and `docker-compose.yml` healthcheck curl `http://localhost:5101/ready`.
  `.http`: `/health` titled "Liveness (no dependency checks)", `/ready` "Readiness (Postgres + Qdrant + Ollama, JSON;
  Ollama down = Degraded 200)", alias likewise; mirror names/descriptions in the Insomnia JSON. README rows:
  `/health` "Liveness (process only)", `/ready` "Readiness (Postgres + Qdrant + Ollama; JSON)". `pnpm lint:md` → 0 errors.
- [ ] **Step 6:** Full gates: `dotnet build` 0 warnings; `dotnet test --project DndMcpAICsharpFun.Tests` all green;
  `dotnet format --verify-no-changes`.

### Task 3 (controller): Live check and close

- [ ] Rebuild (`docker compose -f docker-compose.yml up -d --build app`), wait for `healthy`.
- [ ] `curl -s localhost:5101/ready` → 200 JSON, three `Healthy` entries; `/health` → 200 `Healthy`; baseline
  searches byte-identical (scratchpad `snap.sh` vs `qb.txt`).
- [ ] Owner OK on rulings → commit → tick `tasks.md` → `openspec archive health-endpoints -y` → dev-flow skill note →
  roadmap (Table 6 done; Microsoft Common/Probes/ResourceUtilization not adopted; Table 2 next).
