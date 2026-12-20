# Design

## Context

- `TurnTracing.StartTurn` opens a true root span per question and keeps a `TraceGrouping` in an `AsyncLocal`;
  `TraceGroupingProcessor.OnStart` stamps it on every child span. This plays the role of Langfuse's recommended
  OTel Baggage, so experiment attributes ride the same path (no Baggage, which would also leak into outbound headers).
- Langfuse docs (integrations/native/opentelemetry/experiments): experiment context on every span
  (`langfuse.experiment.id`, `.name`, `.dataset.id`); item root attributes (`langfuse.observation.input`/`.output`,
  `langfuse.experiment.item.expected_output`); item context on every span (`langfuse.experiment.item.id`,
  `langfuse.experiment.item.root_observation_id` = the root's own span id). One trace per item. Scores on the root:
  trace id + span id as observation id.
- In-app runs execute in-process (`InProcessEvalTurnClient` → `DndChatEvalTurnRunner`); console runs call
  `POST /admin/eval/turn` with `session`, `caseId`, `set`. Both end in `DndChatEvalTurnRunner.RunAsync`, which builds
  the grouping.

## Goals / Non-Goals

**Goals:** every tagged eval turn (in-app and console) lands in a Langfuse experiment linked to the set's dataset;
in-app scores show on the experiment items.

**Non-Goals:** scores for console runs; a separate `langfuse.environment`; changing chat (non-eval) traces;
backfilling old runs; the `/admin/eval/turn` contract.

## Decisions

- **Experiment from the session (deviation from the brainstorm's two new request fields, simpler, same outcome):**
  id = session, name = `<session> · <set> · <model>` (model = `Ollama:ChatModel`). A turn without a session
  (`eval-adhoc`) gets no experiment.
- **Item id = case id**, matching the dataset item ids the sink already upserts. A case's second turn (the book
  question) is a second trace with the same item id; acceptable, Langfuse shows both under the item.
- **Dataset id lookup** through the zborek SDK `GetDatasetAsync(name)`, cached in FusionCache (named cache, 1 h;
  a miss is cached briefly, 1 min). Failure or missing dataset → the name `dnd-eval-<set>` as a local identifier
  (allowed by the docs). The no-op API returns null.
- **Root attributes:** input = prompt, output = answer text, only when `OpenTelemetry:AiSensitiveData` is on (same rule
  as the trace name). Expected output (in-app only) = the case's expected facts joined by newline, always (authored test
  data, as for dataset items).
- **Scores:** `ILangfuseApi.ScoreAsync` gains an optional observation id; the turn result carries the root span id
  in-process only (`ChatTurnResult` → `TurnDto.RootSpanId` → `RunScore`), and the sink passes it. The HTTP response is
  unchanged.
- **Remove** `ILangfuseApi.LinkDatasetRunItemAsync` and its call.

## Risks / Trade-offs

- [Langfuse attribute names change] → Keys are constants in one place (`TurnTracing`).
- [Dataset lookup slows the first turn] → One cached call per set per hour; failures fall back to the name.
- [Experiment items only visible after ingestion] → The live check waits and queries `listExperiments` with a
  `fromStartTime` before the run.
