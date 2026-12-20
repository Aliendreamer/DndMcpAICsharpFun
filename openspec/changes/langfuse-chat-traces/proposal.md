## Why

The owner wants to open any chat or eval question and see every step it took: the prompts and answers of each model
call, each tool call with its arguments and results (the book text a search returned), the app's own lookups, timings
and tokens — "the browser's Network tab, but for the chat" (roadmap 15). devinfra already runs Langfuse (group
`llmtrace`) and its collector already forwards GenAI traces there, but today the traces have no question text, are not
grouped, and in the Blazor chat each model call lands in a trace of its own.

## What Changes

- One trace per question: a chat turn and an eval turn each open a root span named after the question.
- Langfuse grouping on every span of that trace: session (chat conversation / eval run), user (internal id), tags
  (hero, campaign / eval case).
- Full prompt, answer and tool text in traces in the dev compose (`OpenTelemetry__AiSensitiveData=true`); the code
  default stays off.
- The app's own lookups (named-entity backstop and other app-made `get_entity` calls) become spans.
- Eval: each case result stores its trace id; Admin ▸ Eval links a question to its trace; each case's result is sent to
  Langfuse as a score; the eval sets become Langfuse datasets and each run a dataset run.
- Chat: an assistant answer stores its trace id; admins see a "trace" link under it.
- A daily cleanup deletes Langfuse traces older than 30 days (self-hosted OSS Langfuse has no retention setting).
- Langfuse API calls go through the community `zborek.LangfuseDotnet` API client only (not its exporter).
- `/admin/eval/turn` accepts optional run and case ids and returns the trace id (`.http` + insomnia updated).

## Capabilities

### New Capabilities

- `langfuse-traces`: question-level traces, grouping, app lookups as spans, trace links, eval scores and datasets,
  30-day cleanup.

### Modified Capabilities

- `ai-telemetry`: the sensitive-data switch stays off by default in code and appsettings, and the dev compose turns it
  on so local Langfuse shows text.

## Impact

- Code: `Features/Chat` (turn root span, backstop span), `Infrastructure/AiTelemetry` (trace-attribute copying),
  `Features/Eval` (run/case tags, trace id, scores, datasets), Admin ▸ Eval and chat UI (links), a new Langfuse
  options/client registration and cleanup worker, one EF migration (trace id on `EvalCaseResults` and `ChatTurns`).
- Config: `Langfuse:*` (base URL, public/secret key, project id, retention days) via compose/`.env`.
- Package: `zborek.LangfuseDotnet` (central package management).
- Infra: the owner starts devinfra with `obs` and `llmtrace`; nothing changes in devinfra.
