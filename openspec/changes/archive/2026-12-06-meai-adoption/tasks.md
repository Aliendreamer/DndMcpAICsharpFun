# Tasks

Each group is one phase: commit it, then stop for the owner's go before the next (owner: "step by step").
GPU runs (live turns, full eval, extraction regression set) are confirmed with the owner first, with their duration.

## 0. Platform upgrade: .NET 11, C# 15, MEAI 11

- [x] 0.1 Install SDK 11.x locally (dotnetup; owner runs it if the sandbox blocks) — verify: `dotnet --list-sdks` shows 11.0.x
- [x] 0.2 `Directory.Build.props` → `net11.0`; `Dockerfile` → `sdk:11.0` / `aspnet:11.0` — verify: `dotnet build` targets net11.0 for every project
- [x] 0.3 `Directory.Packages.props`: bump the D2 list, remove `Microsoft.Extensions.AI.Ollama` (and its csproj reference), keep the held-back list — verify: restore succeeds, `grep Microsoft.Extensions.AI.Ollama` finds nothing
- [x] 0.4 Resolve OllamaSharp ↔ MEAI 11 per D3 (record any fallback as a ruling in this file) — verify: build 0 warnings
- [x] 0.5 Fix new analyzer warnings and API breaks without blanket suppressions — verify: `dotnet build` 0 warnings, 0 errors
- [x] 0.6 EF check — verify: `dotnet ef migrations has-pending-model-changes` reports none; persistence tests pass (Docker)
- [x] 0.7 Full test suite — verify: all tests pass (baseline 3015)
- [x] 0.8 Rebuild container, live checks: one chat turn with a tool call, one MCP `search_entities` call, `/health` Healthy, `/metrics` with admin key — verify: tool called, answer cites a book
- [x] 0.9 Update `CLAUDE.md`/README ".NET 10" mentions and the build-config spec reference; lint markdown — verify: `pnpm lint:md` 0 errors
- [x] 0.10 Full eval, both sets (~25 min GPU, ask owner) — verify: no category drops by more than one case vs pinned baselines
- [x] 0.11 Commit phase 0; owner checkpoint

## 1. C# 15 adoption

- [x] 1.1 Turn on runtime async in `Directory.Build.props` (D4) — verify: build 0 warnings, full suite passes, one live chat turn works
- [x] 1.2 Recon: list union / closed-hierarchy candidates into `csharp15-candidates.md` (file, current shape, proposed shape, JSON-serialized yes/no) — verify: file exists, every `_ => throw` switch default in Domain/ and Features/ is listed or ruled out
- [x] 1.3 Convert the approved candidates; JSON-serialized types keep byte-identical JSON — verify: golden/snapshot tests unchanged, no `_ => throw` left where a union now proves exhaustiveness, full suite passes
- [x] 1.4 Fix the .NET 11 Blazor analyzer findings (BL0012/BL0013/BL0016, suppressed project-wide in phase 0 with a comment in `DndMcpAICsharpFun.csproj`) and remove the `NoWarn` — verify: build 0 warnings without the suppression, Blazor UI smoke test (login, chat, campaign page)
- [x] 1.5 Move Qdrant search off the obsolete `SearchAsync` / `ScalarQuantization.AlwaysRam` (Qdrant.Client 1.20; pragmas added in phase 0) to the current API with identical results — verify: retrieval tests pass, same top hits for 3 live queries before/after
- [x] 1.6 Commit phase 1; owner checkpoint

## 2. Telemetry and logging (chat)

- [x] 2.1 Add `OpenTelemetry.Exporter.OpenTelemetryProtocol`; `AddObservability` adds tracing (ASP.NET Core, HttpClient, AI sources) and OTLP export from `OpenTelemetry:OtlpEndpoint`, keeping Prometheus — verify: unit test that with the endpoint unset no OTLP exporter is registered; `/metrics` still served
- [x] 2.2 `UseOpenTelemetry` + `UseLogging` in `BuildChatClient`, ModelEval's client factory and every other app `IChatClient` (notes, extraction, grounding judge), outside function invocation — verify: test with an in-memory activity listener sees a chat span with a child span per tool call
- [x] 2.3 Sensitive-data switch `OpenTelemetry:AiSensitiveData` default false — verify: test asserts no recorded span attribute contains the prompt text with defaults, and does with the switch on
- [x] 2.4 Compose: set `OpenTelemetry__OtlpEndpoint` for the app; rebuild; one chat turn — verify: the trace (request → chat → tool spans) is visible in Tempo via Grafana; confirm the collector host name (design open question)
- [x] 2.5 Commit phase 2; owner checkpoint

## 3. Embeddings on MEAI + FusionCache

- [x] 3.1 `OllamaEmbeddingService` becomes an adapter over an MEAI embedding generator (OllamaApiClient) with `UseOpenTelemetry`/`UseLogging`; truncation and batching kept — verify: test with a fake generator proves identical inputs (truncated text, batch sizes) and outputs vs the current behaviour
- [x] 3.2 Add FusionCache 2.10.0 (+ OpenTelemetry package); `FusionEmbeddingCache` (MEAI `CachingEmbeddingGenerator` subclass) with key `emb:{model}:{sha256(text)}`, `Embeddings:Cache:MaxEntries` 20000, `Embeddings:Cache:Duration` 24 h, fail-safe — verify: tests for hit (model called once for two identical queries), model change (no cross-model hit), cache throw → model call
- [x] 3.3 Keyed registrations: `"query"` (cached) for retrieval + query router, bulk (uncached) for ingestion, re-grounding, Tier-1 grounding; ingestion spans off unless `OpenTelemetry:TraceIngestion` — verify: DI test resolves each caller with the right generator; test that bulk embedding leaves the cache empty
- [x] 3.4 Rebuild; ask the same question twice — verify: Tempo shows one embedding span on the first turn, a cache hit (no model span) on the second; FusionCache hit metric increments
- [x] 3.5 Commit phase 3; owner checkpoint

## 4. Structured output

- [x] 4.1 Recon: list LLM calls whose result is a fixed C# type and that parse JSON by hand (append to `csharp15-candidates.md` under a "structured output" heading) — verify: list exists, `OllamaEntityExtractionClient` explicitly ruled out (runtime schema)
- [x] 4.2 Convert them to `GetResponseAsync<T>` — verify: unit tests with a fake chat client cover valid JSON, invalid JSON and a refusal for each converted call
- [x] 4.3 Extraction regression set (GPU, ask owner) — verify: no regression vs its last run
- [x] 4.4 Commit phase 4; owner checkpoint

## 5. Edition pinning as a pipeline client

- [x] 5.1 `EditionPinningChatClient` (D8) in `BuildChatClient`; `DndChatService` passes the edition via `ChatOptions.AdditionalProperties`; `EditionPinnedTools.Pin` call sites removed — verify: chat tool snapshots and all edition tests pass unchanged; new test proves every function-invocation round sees pinned tools
- [x] 5.2 Live 2014 and 2024 chat turns — verify: results carry the asked edition's `[2014]`/`[2024]` tags
- [x] 5.3 Commit phase 5; owner checkpoint

## 7. Held-back package upgrades (owner 2026-12-05: "update all"; before phase 6)

- [x] 7.1 Microsoft.ML.Tokenizers 0.22 → 3.0 (cross-encoder reranker) — verify: test pins identical token ids for fixed texts before/after; live search results byte-identical to a pre-change snapshot
- [x] 7.2 ModelContextProtocol + .AspNetCore 1.3 → 2.4.1 — verify: build 0 warnings, MCP snapshots unchanged, live personal-key edition checks (missing/invalid/2014/optional), one chat turn through the loopback MCP client
- [x] 7.3 Test stack: xunit v2 → v3 (runner 4), FluentAssertions 6.12 → 8.11, NSubstitute 5 → 6 — verify: same test count, all green
- [x] 7.4 Commit phase 7 (one commit per package); owner checkpoint (show rulings before closing)

## 6. Chat-reducer trial

- [x] 6.1 Wire `SummarizingChatReducer` and `MessageCountingChatReducer` as variants in the multi-turn harness (not production) — verify: harness runs each variant on conversation 1
- [x] 6.2 Run notes-only and full multi-turn eval for current notes vs both reducers (GPU, ask owner); write `reducer-trial.md` with the numbers and the decision — verify: file exists with scores per variant and "adopt"/"not adopted"
- [x] 6.3 If adopted: production wiring behind config + updated `chat-conversation-notes` spec delta; if not: nothing — verify: full suite passes
- [x] 6.4 Commit phase 6; owner checkpoint

## Workflow follow-up

- Archive: `openspec archive meai-adoption -y`, then skill notes (model-eval, dev-flow: .NET 11 SDK, tracing in Tempo).
- Roadmap: mark table 1 done in Serena `roadmap_later` TOP PRIORITY and start table 4 (Http.Resilience).

## Rulings and results

- 2026-12-05 phase 0 eval: reference 67/71 then 68/71 (96%, new pin 20261205-181806); cross-check 47/53 twice → traced to
  the level-up router change d0f6660c (49/53 with it reverted, .NET 11 kept) → fixed in 92431686 (plan_level_up only on
  level-up questions) → cross-check 50/53 (pin 51 kept, −1 = run noise). .NET 11 itself showed no regression.
- Live: the 8B model sends the told class as targetClass → heroless plan_level_up now takes it as className (fix after 92431686).
- 2026-12-05 phase 1: runtime async on (847→47 compiler state machines), live chat OK. C# 15 conversions 1-5 (owner: "do 1-5"):
  UnionExtraction / FieldsExtraction / EditionResolution unions, BookRegistrationResult closed record, SlotKind enum (never
  serialized). Live MCP with a personal key: missing/invalid edition errors unchanged, 2014 and optional-tool calls OK.
  The SlotKind switch keeps one `_ => throw` (enums cannot be exhaustive, CS8524).
- 2026-12-05 phase 2: live trace 63d1df6d… in Tempo: POST /admin/eval/turn → orchestrate_tools → chat ministral (47.8 s cold) →
  execute_tool search_entities (6.1 s) → chat (7.4 s); no prompt text in the trace. Collector host confirmed `otel-collector:4317`.
- 2026-12-05 phase 3: live — 3 searches byte-identical to the pre-change snapshot (fresh and cached); Tempo: one
  `embeddings mxbai-embed-large` span per first query, none on the repeats (cache hits). OllamaSharp's generator drops
  `truncate` unless `AdditionalProperties["truncate"]=true` (done, wire-tested). MEAI's embedding span has no input-count
  tag → spec scenario reworded to "no model span on a cache hit".
- 2026-12-05 phase 4: recon found no call that hand-parses JSON into a fixed C# type (grounding judge = yes/no prefix,
  extraction = runtime schema, notes/chat = free text) → nothing converted, 4.3 GPU regression set moot (extraction
  unchanged). Added a wire test that `ChatResponseFormat.ForJsonSchema` still reaches Ollama as `format` (guards the
  OllamaSharp↔MEAI mapping extraction depends on).
- 2026-12-05 phase 5: live — 2024 turn where the model passed edition "[2024]" (invalid) still got phb24 first → pinning
  applied by the pipeline client; 2014 results listing the 2024 counterpart third is normal (same as a direct 2014 call).
- 2026-12-05 owner review of all rulings (items 1-12): all OK except held-back packages → upgrade them all (MCP SDK 2.x,
  xunit v3, FluentAssertions 8 — owner accepts its licence, NSubstitute 6, Microsoft.ML.Tokenizers 3). runtime async for all.
- 2026-12-05 phase 7.1: Tokenizers 3.0, token ids identical to 0.22 (full 512 arrays, mask, no-padding pinned). Owner: fix
  accents → `RemoveNonSpacingMarks=true` per ms-marco config (lowercase + strip accents); only the accented pin changed
  (Mordenkainén no longer [UNK]). 42 canonical books contain 0 accented chars → snapshot searches identical, eval skipped.
  CJK handling not pinned (owner: don't care).
- 2026-12-05 phase 7.2: MCP SDK 2.4.1, stateless HTTP (owner 1a). Live: shared key 6 tools without handshake, personal key
  20 tools + edition errors unchanged, 401 on the request after revoke, GET 405, chat via loopback OK. Owner OK'd rulings
  (session tests replaced by per-request ones). fetch.sh simplified to one stateless tools/list; .http/Insomnia say 405.
- 2026-12-05 phase 7.3: NSubstitute 6.2, FluentAssertions 8.11 (one rename, no meaning change), xunit.v3 4.0.4 on the
  Microsoft Testing Platform (global.json; command `dotnet test --project DndMcpAICsharpFun.Tests`), xUnit1051 fixed at 767
  sites (owner 4a). Two Qdrant test classes now delete their collections (container nofile limit). Owner 5b: coverlet →
  Microsoft.Testing.Extensions.CodeCoverage 18.12 (`--coverage --coverage-output-format cobertura` → TestResults/;
  first run 80.3% lines, 36068/44908). 3072/3072.
- 2026-12-06 phase 6: SummarizingChatReducer measured (harness `meai` variant): facts 24/30 + 3 leaks vs our notes 30/30
  + 0. MessageCounting = 2026-11-29 window 2/9. Not adopted; 6.1 covers the summarizing variant only (the counting
  variant is the existing window run). Owner agreed to skip the full answer run. Details in reducer-trial.md.
