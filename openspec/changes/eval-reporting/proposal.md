# Proposal

## Why

The chat-quality eval (`Tools/ModelEval`) saves one JSON report per run (87 so far) but has no trend view: seeing which
cases flipped, or how a set's pass rate moved since November, means diffing JSON by hand. This is dotnet/extensions
Table 2. Microsoft's `Microsoft.Extensions.AI.Evaluation.Reporting` stores runs and renders an HTML report with per-case
history, and it needs no judge model.

## What Changes

- Add Microsoft's evaluation **Reporting** library (and its core library for custom metrics) to `Tools/ModelEval`, plus
  the `aieval` .NET tool that renders the HTML report.
- Our existing checks become report metrics, with no change to how a case passes: outcome, tools chosen right, tool
  data held the evidence, answer held the facts, tools called, answer text.
- **Every new run** is recorded into the report store automatically at the end of `run-full.sh`, and the HTML page is
  regenerated.
- **One-time backfill**: all saved JSON reports are loaded into the store in date order, so the history starts in
  November.
- Reference, cross-check and core runs keep **separate histories**.
- The report store and HTML are **git-ignored** and can be rebuilt from the JSON reports at any time. The JSON reports
  and `baseline.txt` files stay tracked and stay the source of truth. Baselines, the 90% goal line and exit codes are
  unchanged.
- **Not adopted**: LLM-judge evaluators (Quality: groundedness, relevance, truth, ...) — no strong local judge on the
  8 GB GPU and no paid cloud API (owner, 2026-12-06); NLP evaluators (BLEU/F1/GLEU) — need reference answers and
  punish correct answers worded differently; Safety/Azure evaluators.

## Capabilities

### New Capabilities

- `eval-trend-report`: recording eval runs into a browsable store and rendering an HTML report with per-case history
  across runs, per question set, rebuildable from the saved JSON reports.

### Modified Capabilities

None. The full-chain eval's scoring, JSON report, baseline comparison and exit codes are unchanged.

## Impact

- `Tools/ModelEval` (new converter command and mapping code), `Tools/ModelEval/run-full.sh` (record + render step).
- New packages in `Directory.Packages.props`: `Microsoft.Extensions.AI.Evaluation`,
  `Microsoft.Extensions.AI.Evaluation.Reporting`; new local tool manifest `.config/dotnet-tools.json` with
  `Microsoft.Extensions.AI.Evaluation.Console` (`aieval`).
- `.gitignore`: the report store and HTML.
- `model-eval` skill: how to open, rebuild and read the report.
- No change to the app host, its endpoints, or the GPU time of a run.
