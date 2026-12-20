## 1. Langfuse client and config

- [ ] 1.1 Add `zborek.LangfuseDotnet` (API client only), `Langfuse` options, compose env; verify scores, datasets, dataset run items, trace delete; own `HttpClient` call for anything missing

## 2. Traces

- [ ] 2.1 Root span per chat question and eval turn; grouping attributes copied onto every span
- [ ] 2.2 App-made lookups (backstop) as spans; `OpenTelemetry__AiSensitiveData=true` in compose

## 3. Trace ids and links

- [ ] 3.1 Migration: `TraceId` on `EvalCaseResults` and `ChatTurns`; store on eval turns and assistant answers; `/admin/eval/turn` takes run/case ids, returns trace id (`.http` + insomnia)
- [ ] 3.2 Admin ▸ Eval "Open trace" link; admin-only chat "trace" link

## 4. Eval scores, datasets, cleanup

- [ ] 4.1 Scores per graded case; dataset per set; dataset run per in-app run
- [ ] 4.2 Daily cleanup worker for traces older than RetentionDays

## 5. Docs and live check

- [ ] 5.1 CLAUDE.md Observability row for Langfuse; live check with devinfra obs + llmtrace up
