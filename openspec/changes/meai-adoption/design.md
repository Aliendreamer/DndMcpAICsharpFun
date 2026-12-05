# Design

## Context

See proposal.md for the why. Current state the design builds on:

- `Directory.Build.props` pins `net10.0`; `Dockerfile` uses `sdk:10.0` / `aspnet:10.0`; the local SDK is 10.0.404
  (installed with dotnetup). No `global.json`.
- MEAI is 9.7.0 in `Directory.Packages.props`, but OllamaSharp 5.4.25 and ModelContextProtocol.Core 1.3.0 already pull
  `Microsoft.Extensions.AI.Abstractions` 10.4/10.5. `Microsoft.Extensions.AI.Ollama` (discontinued preview) is still
  referenced by the main csproj; the chat runs on OllamaSharp's `OllamaApiClient` (`Extensions/ChatExtensions.cs`,
  `Tools/ModelEval/ModelClientFactory.cs`).
- The chat pipeline (`ChatExtensions.BuildChatClient`) already uses MEAI's builder: `UseFunctionInvocation` →
  `ConfigureOptions` (Ollama num_ctx, min_p, repeat penalty, sampling) → `NamedEntityBackstopChatClient` →
  `AnswerFromResultsChatClient`. So table-1 items #5 (ConfigureOptions) and #11 (delegating clients) are partly adopted.
- Edition pinning is a static helper (`EditionPinnedTools.Pin`) that `DndChatService` applies to the tool list before
  each request (two call sites).
- Embeddings do not use MEAI: `OllamaEmbeddingService : IEmbeddingService` calls OllamaSharp `EmbedAsync` directly
  (2000-char truncation, batching). Callers: retrieval (`FusedRetrievalService`), the query router (`ExemplarIndex`),
  ingestion orchestrators, re-grounding, Tier-1 grounding.
- LLM extraction already uses `ChatResponseFormat.ForJsonSchema` with a schema built at runtime
  (`OllamaEntityExtractionClient`); `QwenGroundingJudge` and others parse model JSON by hand.
- Observability (`AddObservability`) exports metrics only (Prometheus scrape); no traces. The app container shares the
  `personalcommandcenter_default` network with `personalcommandcenter-otel-collector-1` (OTLP 4317/4318) → Tempo.
- No cache library is referenced anywhere.

## Goals / Non-Goals

**Goals:**

- One consistent version line: net11.0, C# 15, MEAI 11.0.1, framework packages 11.x.
- Owner can open one chat request in Grafana/Tempo and see request → model → tool → embedding spans with timings.
- Repeated query embeddings never hit the GPU twice.
- Each phase is shippable on its own and ends at an owner checkpoint ("step by step").

**Non-Goals:**

- No behaviour change to chat answers, tools, MCP contracts or HTTP endpoints (`.http`/Insomnia untouched unless an
  endpoint changes, which none should).
- No rewrite of working code just to use new syntax: C# 15 features go where they make the compiler prove something
  (exhaustiveness) or remove hand-written plumbing.
- MCP SDK 2.x, xunit v3, FluentAssertions 8 (commercial licence from v8), NSubstitute 6, Microsoft.ML.Tokenizers 3,
  semantic model routing / failover, voice — later changes (roadmap).

## Decisions

### D1. Phase order: upgrade first, everything else on top

Phases: 0 platform upgrade → 1 C# 15 adoption → 2 telemetry + logging → 3 embeddings on MEAI + FusionCache →
4 structured output → 5 edition pinning as a pipeline client → 6 chat-reducer trial. Telemetry comes before caching so
the cache's effect is visible in traces. Each phase commits separately and stops for the owner's go.
*Alternative:* MEAI 10.11.1 on net10 first (OllamaSharp 5.5.2 is built against MEAI 10.8). Rejected by the owner
("update to 11"); the OllamaSharp risk is handled by D3.

### D2. Upgrade scope = framework-tied packages + low-risk minors

Move to 11.x: `Microsoft.EntityFrameworkCore(.Design)` 11.0.0, `Npgsql.EntityFrameworkCore.PostgreSQL` 11.0.0,
`Microsoft.AspNetCore.TestHost` 11.0.0, `Serilog.AspNetCore` 11.0.1, MEAI 11.0.1, every other `Microsoft.Extensions.*`
pinned in props to its 11.x. Also: OllamaSharp 5.5.2, OpenTelemetry.* 1.21.0 (Prometheus exporter 1.21.0-beta.1),
Qdrant.Client 1.20.0, Serilog.Formatting.Compact 3.1.0, PdfPig 0.1.16, NJsonSchema 11.6.2, Microsoft.NET.Test.Sdk
18.12.0, coverlet 10.1.1, Microsoft.ML.OnnxRuntime 1.32.0. Remove `Microsoft.Extensions.AI.Ollama`.
Held back (own changes): ModelContextProtocol 2.x, xunit.runner.visualstudio 4 / xunit v3, FluentAssertions 8,
NSubstitute 6, Microsoft.ML.Tokenizers 3. A held-back package that fails to restore or run on net11 is the exception:
bump it minimally and record why.
EF: after the upgrade `dotnet ef migrations has-pending-model-changes` must report none; if EF 11 wants a snapshot
refresh, add an empty-diff migration only if required, never a schema change.

### D3. OllamaSharp vs MEAI 11

OllamaSharp 5.5.2 declares MEAI ≥ 10.8; NuGet resolves it against 11.0.1. If it fails to compile or a live tool call
fails (MissingMethod/TypeLoad), the fallback order is: (a) a newer OllamaSharp if released, (b) MEAI 10.11.1 on net11
(everything we use exists in 10.x), recorded as a ruling. We do not fork OllamaSharp.

### D4. C# 15 adoption (phase 1)

- Runtime async on for every project: `<Features>$(Features);runtime-async=on</Features>` in `Directory.Build.props`
  (opt-in compiler feature in .NET 11 GA; there is no `UseRuntimeAsync` property — opt a method or type out with `[RuntimeAsyncMethodGeneration(false)]`, or a project with `<Features>` overridden). Verify with the full suite + live turn;
  one-line rollback.
- Union types / closed hierarchies: a recon pass lists candidates (abstract-record families, `_ => throw` switch defaults,
  "result-or-error" pairs, string-typed discriminators in domain code) into `openspec/changes/meai-adoption/csharp15-candidates.md`;
  convert those where exhaustiveness checking replaces a runtime throw or a nullable pair. JSON-serialized domain types
  (canonical files, MCP payloads) convert only if their JSON shape is byte-identical (golden/snapshot tests prove it).
- Other C# 15 syntax only in code touched anyway.

### D5. Telemetry (phase 2)

- Chat: `.UseOpenTelemetry(loggerFactory, sourceName: "DndMcpAICsharpFun.AI", configure: c => c.EnableSensitiveData = <flag>)`
  placed **outermost-but-one** in `BuildChatClient` — outside `UseFunctionInvocation` so tool-call spans nest under the
  chat span (MEAI's FunctionInvokingChatClient emits per-tool activities). Same for the ModelEval client factory and the
  extraction/notes clients (any `IChatClient` built in the app).
- Embeddings: via phase-3 generator pipeline `.UseOpenTelemetry(...)`. Phase 2 lands chat first; embedding spans arrive
  with phase 3 (spec scenario verified at the end of phase 3).
- Export: `WithTracing(t => t.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddSource("DndMcpAICsharpFun.AI", "Experimental.Microsoft.Extensions.AI*").AddOtlpExporter())`
  and OTLP for metrics too (`AddMeter` for the AI source), keeping the Prometheus exporter. Endpoint from
  `OpenTelemetry:OtlpEndpoint` (compose: `http://otel-collector:4317`; unset → no OTLP exporter, Prometheus only).
- Sensitive data: `OpenTelemetry:AiSensitiveData` (bool, default false everywhere, never set in committed config).
- Logging (#3): `.UseLogging(loggerFactory)` in both pipelines; it logs at Debug/Trace, so the Serilog default level
  keeps it silent; enabling is a config override for `Microsoft.Extensions.AI`.
- Health and `/metrics` guard unchanged.

### D6. Embeddings on MEAI + FusionCache (phase 3)

- `IEmbeddingService` stays the app-facing interface (many callers, tests). `OllamaEmbeddingService` becomes a thin
  adapter over an `IEmbeddingGenerator<string, Embedding<float>>` built from OllamaSharp's `OllamaApiClient`
  (which implements it): `.AsBuilder().UseOpenTelemetry().UseLogging().Build()`. Truncation (2000 chars) and batching
  stay in the adapter so vectors are bit-identical (a test compares old vs new vectors for fixed texts against a fake).
- Two registrations: the **query** generator (adds the cache) and the **bulk** generator (no cache). Retrieval and the
  query router get the query one (keyed service `"query"`); ingestion, re-grounding and Tier-1 grounding the bulk one.
- Cache: FusionCache 2.10.0, memory-only (L1), registered with `AddFusionCache("embeddings")`; implemented as a
  subclass of MEAI's `CachingEmbeddingGenerator` (abstract read/write cache hooks) backed by `IFusionCache`.
  Key = `emb:{model}:{sha256(text)}`; size limit `Embeddings:Cache:MaxEntries` (default 20 000 ≈ 80 MB at 1024 dims),
  duration `Embeddings:Cache:Duration` (default 24 h; vectors are deterministic per model). Cache exceptions are
  swallowed with a warning (FusionCache fail-safe) → model call. `ZiggyCreatures.FusionCache.OpenTelemetry` adds
  hit/miss metrics.
- *Alternative:* MEAI `DistributedCachingEmbeddingGenerator` over an `IDistributedCache` — rejected: FusionCache is the
  owner's standard and is not itself an `IDistributedCache`; a second cache stack for one use is waste.

### D7. Structured output (phase 4)

`GetResponseAsync<T>` only where the result is a fixed C# type (grounding judge and similar fixed-shape calls found in a
recon pass). The schema-at-runtime extraction (`OllamaEntityExtractionClient`) keeps `ForJsonSchema` — `T` cannot
express a per-request schema. Gate: unit tests with a fake chat client + the extraction regression set (GPU, ask owner).

### D8. Edition pinning as a pipeline client (phase 5)

`EditionPinningChatClient : DelegatingChatClient` reads the edition from `ChatOptions.AdditionalProperties["edition"]`
and pins the tools on each request; `DndChatService` sets the property instead of calling `EditionPinnedTools.Pin`.
The pinning logic moves unchanged. Placed outside `UseFunctionInvocation` so every round sees the pinned tools. Chat
tool snapshots and edition tests must pass unchanged.

### D9. Chat-reducer trial (phase 6)

Wire MEAI `SummarizingChatReducer` (and `MessageCountingChatReducer` as the "last N turns" variant) behind a config switch
in the multi-turn harness only, run the notes-only and full multi-turn eval (model-eval skill) against the current
notes, and record the numbers in `openspec/changes/meai-adoption/reducer-trial.md`. Adopt in production only if it is at
least equal on facts kept; otherwise record "not adopted" — both are valid outcomes of this task.

## Risks / Trade-offs

- [EF Core 11 / Npgsql 11 behaviour change] → persistence tests on real Postgres (Testcontainers) + `has-pending-model-changes`.
- [New .NET 11 analyzers break warnings-as-errors] → fix them in phase 0; no blanket `NoWarn`, a targeted suppression
  needs a justification comment.
- [OllamaSharp binary-incompatible with MEAI 11] → D3 fallback.
- [Runtime async is newer code in the runtime] → full suite + live turns + full eval; one-line rollback.
- [Telemetry leaks player text] → sensitive data off by default and a test asserts no prompt text in recorded spans.
- [Trace volume from ingestion (thousands of embed calls)] → bulk generator spans are sampled out unless
  `OpenTelemetry:TraceIngestion` is true (default false).
- [Eval drift from the upgrade] → full eval both sets after phase 0 (≈25 min GPU, owner confirms first); compare to the
  pinned baselines; a drop > 1 case in any category blocks the next phase.
- [Docker base images] → `sdk:11.0` / `aspnet:11.0` exist at GA; the container must be force-recreated.

## Migration Plan

Phase by phase on main, each phase its own commits, rebuild with `docker compose -f docker-compose.yml build app` +
`up -d --force-recreate app`. Local dev installs SDK 11 with dotnetup (owner runs it if the sandbox blocks it). Rollback =
revert the phase's commits; phase 0 rollback also restores the 10.0 images. Docs (`CLAUDE.md` ".NET 10.0" mentions, README)
updated in phase 0 and linted.

## Open Questions

- Exact OTLP service host name inside the PCC compose (`otel-collector` assumed from the container name) — confirmed in
  phase 2 by sending one trace.
