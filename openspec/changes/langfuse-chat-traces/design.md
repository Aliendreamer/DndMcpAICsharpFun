## Context

The app sends OTLP to devinfra's collector (`OpenTelemetry:OtlpEndpoint`). The collector's `traces/langfuse` pipeline
tail-samples traces that contain a `gen_ai.operation.name` span (decision wait 60 s) and forwards them to
`http://langfuse-web:3000/api/public/otel`, project `devinfra`. MEAI's `OpenTelemetryChatClient` and
`FunctionInvokingChatClient` already emit model and tool spans under `DndMcpAICsharpFun.AI`; text is recorded only when
`OpenTelemetry:AiSensitiveData` is on. Blazor chat messages arrive over the circuit, so there is no request span to
hold a turn together. Eval turns run through `/admin/eval/turn` (console tool) or `InProcessEvalTurnClient` (Admin ▸
Eval runs).

## Goals / Non-Goals

**Goals:** one readable Langfuse trace per question with full text; grouping by chat day/eval run, user, case; links from Admin ▸ Eval and from chat answers (admins); eval scores, datasets and dataset runs; 30-day cleanup.

**Non-Goals:** a second export path to Langfuse; Langfuse prompt management; changing devinfra; showing traces to
players.

## Decisions

- **Approach A — the existing OTel path.** Considered: B, a community SDK as the tracer (hand-written traces, second
  path, would bypass the collector and Tempo); C, Tempo only (no readable LLM view). Owner picked A.
- **Root span per question** under source `DndMcpAICsharpFun.AI`, named `chat turn` / `eval turn`, with
  `langfuse.trace.name` = the question (trimmed to 200 chars) and `langfuse.observation.type` = `chain`.
- **Grouping attributes on every span:** `langfuse.session.id`, `langfuse.user.id`, `langfuse.trace.tags`. Set on the
  root, carried as Activity baggage or an ambient holder, and copied onto each span of `DndMcpAICsharpFun.AI` (and its
  HTTP children) by an `ActivityProcessor` / `ActivityListener` at start — Langfuse filters on trace attributes only
  when every span carries them. Chat session = `chat-{userId}-{yyyy-MM-dd}` (UTC day; the chat has no campaign/hero per conversation); eval session =
  `eval-{runId}` (in-app) or `eval-console-{yyyyMMdd-HHmmss}` passed by the console tool; user = internal user id,
  never email; tags = `chat`, or `eval`, `case:{caseId}`, `set:{set}`.
- **Full text:** `OpenTelemetry__AiSensitiveData=true` in `docker-compose.yml` only. Code and appsettings default off.
- **App lookups as spans:** the named-entity backstop and other app-made tool calls open a span
  (`langfuse.observation.type` = `tool`, name = the tool) with arguments and result when sensitive data is on.
- **Trace id storage:** nullable `TraceId` (32-hex) on `EvalCaseResults` and on assistant `ChatTurns`; one migration.
- **Links:** `{Langfuse:PublicUrl}/project/{Langfuse:ProjectId}/traces/{traceId}`; shown only to `dnd-admin`; hidden
  when Langfuse is not configured or the id is null.
- **Langfuse API via `zborek.LangfuseDotnet`'s REST client** (`AddLangfuse`, never its exporter). Task 1 checks it
  can create scores, datasets, dataset items, dataset run items and delete traces; any missing call is a small own
  `HttpClient` call behind the same interface.
- **Scores:** per case result, score `passed` (1/0) and a categorical `outcome` on the case's trace, sent after the
  case is graded. **Datasets:** one per set (`dnd-eval-reference`, `dnd-eval-crosscheck`), items keyed by case id
  (upserted from the case files at run start); each in-app run becomes dataset run `eval-{runId}` linking each case's
  trace. Failures to reach Langfuse are logged once per run and never fail the eval.
- **Cleanup:** daily background worker lists traces older than `Langfuse:RetentionDays` (default 30) for the project
  and deletes them in batches; skipped when Langfuse is not configured. Self-hosted OSS Langfuse has no retention
  setting (Enterprise only).
- **Config:** `Langfuse:Enabled`, `PublicUrl` (`http://langfuse.pcc.localhost`), `ApiUrl` (container:
  `http://langfuse-web:3000`), `ProjectId` (`devinfra`), `PublicKey`, `SecretKey`, `RetentionDays`. Keys come from
  `.env` (`LANGFUSE_PUBLIC_KEY` / `LANGFUSE_SECRET_KEY`); with no keys, API features switch off and tracing still works.

## Risks / Trade-offs

- Full text holds players' heroes and notes → stays in local devinfra only; off by default outside the dev compose.
- Pre-1.0 community package → used only for API calls behind our own interface; replaceable.
- Collector drops traces whose LLM span ends > 60 s after the first span → long eval answers may be missing; noted.
- Langfuse down → spans are dropped by the collector; scores/dataset calls log and continue.
