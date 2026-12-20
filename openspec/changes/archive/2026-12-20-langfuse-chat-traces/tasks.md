## 1. Langfuse client and config

- [x] 1.1 Add `zborek.LangfuseDotnet` (API client only), `Langfuse` options, compose env; verify scores, datasets, dataset run items, trace delete; own `HttpClient` call for anything missing

## 2. Traces

- [x] 2.1 Root span per chat question and eval turn; grouping attributes copied onto every span
- [x] 2.2 App-made lookups (backstop) as spans; `OpenTelemetry__AiSensitiveData=true` in compose

## 3. Trace ids and links

- [x] 3.1 Migration: `TraceId` on `EvalCaseResults` and `ChatTurns`; store on eval turns and assistant answers; `/admin/eval/turn` takes run/case ids, returns trace id (`.http` + insomnia)
- [x] 3.2 Admin ▸ Eval "Open trace" link; admin-only chat "trace" link

## 4. Eval scores, datasets, cleanup

- [x] 4.1 Scores per graded case; dataset per set; dataset run per in-app run
- [x] 4.2 Daily cleanup worker for traces older than RetentionDays

## 5. Docs and live check

- [x] 5.1 CLAUDE.md Observability row for Langfuse; live check with devinfra obs + llmtrace up
