# Proposal

## Why

The owner reviewed https://github.com/dotnet/extensions as seven tables and chose to adopt it step by step, starting with
table 1, Microsoft.Extensions.AI (MEAI). We are on MEAI 9.7 while OllamaSharp and the MCP SDK already pull its 10.x core
(a mismatched pair today), and on .NET 10 while .NET 11 / C# 15 shipped in November 2026 with union types, closed
hierarchies and runtime async. The owner wants the upgrade done now ("update to 11", "in 11 we have unions") and then the
chosen MEAI pieces: chat/embedding telemetry and logging, embedding caching (FusionCache), structured output, a fair
trial of MEAI's chat-history reducer against our conversation notes, and our own steps rebuilt as pipeline clients.

## What Changes

- **BREAKING (build)**: every project targets `net11.0` with C# 15; the Docker images move to `sdk:11.0` / `aspnet:11.0`;
  the local SDK must be 11.x.
- Framework-tied packages move to their 11.x line (EF Core, Npgsql EF provider, AspNetCore.TestHost, Serilog.AspNetCore),
  MEAI to 11.0.1, OllamaSharp to 5.5.2, OpenTelemetry to 1.21, Qdrant.Client to 1.20, plus minor bumps. The discontinued
  `Microsoft.Extensions.AI.Ollama` preview is removed.
- C# 15 adoption: hand-rolled unions / closed hierarchies and throwing `_ =>` switch defaults become `union` types or
  closed hierarchies where that makes the compiler prove exhaustiveness; runtime async is on for every project.
- Chat and embedding calls emit OpenTelemetry **traces and metrics** (MEAI `UseOpenTelemetry`), exported over OTLP to the
  shared PersonalCommandCenter collector (Tempo/Grafana) together with ASP.NET Core and HttpClient traces. Prompt and
  answer text stays out of telemetry unless a config flag turns it on.
- MEAI `UseLogging` on the chat and embedding pipelines, quiet by default (Debug level).
- Embeddings go through MEAI's `IEmbeddingGenerator` pipeline; query-time embeddings (retrieval, query router) are cached
  in **FusionCache**; bulk ingestion embeddings bypass the cache.
- LLM calls with a fixed C# result type use MEAI structured output (`GetResponseAsync<T>`) instead of hand-parsed JSON.
- A measured trial of MEAI `SummarizingChatReducer` / `MessageCountingChatReducer` against our conversation notes; adopted
  only if the multi-turn eval is at least equal.
- Edition pinning moves into a delegating chat client in the pipeline (same behaviour, one place).
- Deferred (roadmap, not this change): semantic model routing + failover (need a second model), voice/realtime.

## Capabilities

### New Capabilities

- `ai-telemetry`: traces, metrics and logs for chat-model and embedding calls, their export, and the sensitive-data switch.
- `embedding-cache`: FusionCache-backed caching of query-time embeddings, its key, limits and bypass for ingestion.

### Modified Capabilities

- `central-build-configuration`: the shared target framework changes from net10.0 to net11.0 (C# 15).

## Impact

- `Directory.Build.props`, `Directory.Packages.props`, `Dockerfile`, every csproj (via props), local dev SDK.
- `Extensions/ChatExtensions.cs` (chat pipeline), `Extensions/ServiceCollectionExtensions.cs` (observability, Ollama
  clients), `Features/Embedding/*`, `Features/Chat/EditionPinnedTools.cs`, `Features/Chat/DndChatService.cs`,
  `Features/Ingestion/EntityExtraction/*` (structured output), `Features/Chat/ConversationNotesWriter.cs` (trial only).
- New packages: `OpenTelemetry.Exporter.OpenTelemetryProtocol`, `ZiggyCreatures.FusionCache` (+ its OpenTelemetry package).
- Verification needs Docker (persistence tests) and the GPU (live turns, full eval ~25 min, extraction regression set),
  each GPU run confirmed with the owner first.
- Not touched: MCP SDK 2.x, xunit v3, FluentAssertions 8 (commercial licence), NSubstitute 6, Microsoft.ML.Tokenizers 3 —
  each its own later change.
