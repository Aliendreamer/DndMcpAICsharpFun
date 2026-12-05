# meai-adoption Phase 2 Implementation Plan — chat telemetry and logging

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. Steps use `- [ ]`.

**Goal:** every chat-model call is a trace span (model, duration, tokens, error) with a child span per tool call,
exported over OTLP to the PCC collector together with request and HttpClient spans; player text stays out by default;
MEAI call logging available at Debug.

**Spec:** `specs/ai-telemetry/spec.md` (all requirements except "Embedding calls are traced" — that lands in phase 3),
design D5. **Tasks:** 2.1–2.4.

## Global Constraints

- Source/meter name: `DndMcpAICsharpFun.AI` (one constant, e.g. `AiTelemetry.SourceName`).
- Config (section `OpenTelemetry`, bound to the existing `OpenTelemetryOptions`): `OtlpEndpoint` (string?, unset → no
  OTLP exporter), `AiSensitiveData` (bool, default false). `Enabled=false` still turns all telemetry off.
- Prometheus `/metrics` keeps working (admin-key guarded); no change to `/health`.
- Compose: app gets `OpenTelemetry__OtlpEndpoint=http://otel-collector:4317` (collector service on the shared
  `personalcommandcenter_default` network; OTLP gRPC 4317).
- Do not trace `/health` and `/metrics` requests (filter) — scrape noise.
- No behaviour change to chat answers or tool output; chat tool snapshots unchanged.
- Never read `Config/appsettings*.json`; never put secrets/config values in committed files except the compose env line.

## Review Focus

- Pipeline order: MEAI's `FunctionInvokingChatClient` creates tool-call spans only if it can find the
  `ActivitySource` — check MEAI 11 source for how it obtains it (inner `OpenTelemetryChatClient` via `GetService`), and
  order `UseFunctionInvocation`/`UseOpenTelemetry` so that BOTH model-call spans and per-tool spans exist. The test proves it.
- Sensitive data default off: no prompt text in span attributes or events.
- Every app `IChatClient` gets telemetry, not only the companion chat (notes writer, LLM extraction, grounding judge,
  ModelEval client factory) — find them all with a grep for `new OllamaApiClient`/`IChatClient` construction.
- `UseLogging` writes at Debug/Trace only — nothing new at default levels.

---

### Task 1 (2.1–2.3): telemetry in code, with tests

- [ ] Add `OpenTelemetry.Exporter.OpenTelemetryProtocol` 1.21.0 (central props + csproj).
- [ ] `OpenTelemetryOptions`: `OtlpEndpoint`, `AiSensitiveData`.
- [ ] `AddObservability`: `.WithTracing(AspNetCore (filter /health,/metrics), HttpClient, AddSource(AiTelemetry.SourceName))`;
  metrics `AddMeter(AiTelemetry.SourceName)`; OTLP exporter for traces and metrics only when `OtlpEndpoint` is set.
- [ ] Chat pipelines: `UseOpenTelemetry(loggerFactory, AiTelemetry.SourceName, c => c.EnableSensitiveData = opts.AiSensitiveData)`
  and `UseLogging(loggerFactory)` on every app chat client (see Review Focus).
- [ ] Tests (write first, record RED):
  `Chat_turn_with_tool_call_emits_chat_span_with_child_tool_span` (ActivityListener on the source; fake inner chat client
  that requests one tool call then answers; assert a chat span with model name and token usage tags, and a tool span named
  after the tool, parented under the turn's trace);
  `Prompt_text_is_not_recorded_by_default` / `Prompt_text_is_recorded_when_AiSensitiveData_is_on`;
  `Otlp_exporter_registered_only_when_endpoint_set`; `Telemetry_disabled_registers_no_tracer`.
- [ ] Build 0 warnings; full suite green; commit `feat(telemetry): trace chat-model and tool calls over OTLP`.

### Task 2 (2.4): compose + live

- [ ] `docker-compose.yml` app env: `OpenTelemetry__OtlpEndpoint=http://otel-collector:4317`; commit with task 1 or separately.
- [ ] Controller: rebuild, one chat turn, find the trace via `tempo:3200/api/search` (inside the app container) and
  confirm request → chat → tool spans; owner looks at it in Grafana.
