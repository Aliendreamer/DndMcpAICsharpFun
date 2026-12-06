# Eval Trend Report Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Every full-chain eval run, and the saved history of runs, appears in a Microsoft AI-evaluation HTML report
with per-case history per question set, without changing how cases are scored.

**Architecture:** A new `Tools/ModelEval/Trend/` folder maps a saved `EvalReport` JSON to `ScenarioRunResult`s
(`TrendMapper`) and writes them to a `DiskBasedResultStore` per set (`TrendRecorder`). A new `--mode trend` records
one report or rebuilds a set from all saved reports. `run-full.sh` calls it on the host after copying the report out,
then renders the HTML with the `aieval` .NET tool.

**Tech Stack:** .NET 11, `Microsoft.Extensions.AI.Evaluation` + `.Reporting` (+ `.Console` tool `aieval`), xunit v3,
FluentAssertions 8, bash.

**Spec:** `openspec/changes/eval-reporting/specs/eval-trend-report/spec.md`, design
`openspec/changes/eval-reporting/design.md` (D1-D9).

## Global Constraints

- No language-model judge, no NLP evaluator, no network call in trend mode.
- `--mode full` scoring, the JSON report format, `BaselineComparer` and `run-full.sh` exit codes are unchanged.
- Sets and paths: `core` → reports `Tools/ModelEval/reports`, cases `Tools/ModelEval/cases/manual.json`; `reference` /
  `crosscheck` → reports `Tools/ModelEval/reports/<set>`, cases `Tools/ModelEval/cases/<set>.json`. Store
  `Tools/ModelEval/reports/aieval/<set>/store`, HTML `Tools/ModelEval/reports/aieval/<set>/report.html`.
- `Tools/ModelEval/reports/aieval/` is git-ignored; JSON reports and `baseline.txt` stay tracked.
- Execution name = report file name without `.json`; scenario name = case id; iteration name = `"1"`..`"<Runs>"`;
  creation time = the report's `UtcTimestamp`.
- Metric names, exactly: `Passed` (boolean), `Outcome` (string), `Tools chosen` (boolean), `Evidence in tool data`
  (boolean), `Answer facts` (boolean), `Tools called` (string).
- Layer metrics from the outcome label: `pass` → all three true; `wrong-tool:*` and `bind-error` → all three false;
  `wrong-tool-data` / `wrong-tool-data:not-found` → tools true, evidence false, answer false; `wrong-answer` → tools
  true, evidence true, answer false; `infra-error` (or any unknown label) → the three layer metrics are omitted.
- `Passed` metric with `Interpretation.Failed = true` when false.
- Package versions in `Directory.Packages.props` only; Evaluation libraries and the `aieval` tool share one version,
  the newest compatible with `Microsoft.Extensions.AI` 11.0.1.
- Code edits with Serena tools; warnings are errors; `.editorconfig` has `insert_final_newline = false`; implementers do
  not commit (the controller commits after the owner OKs rulings); no GPU run without the owner's OK.

## Review Focus

- `--rebuild` is a flag with no value; `EvalArgs.Parse` loops `i < args.Length - 1`, so a trailing `--rebuild` would
  be silently ignored → Task 2 test `Parse_TrendRebuildAsLastArg_SetsRebuild`.
- A corrupt or unreadable `*-full.json` during rebuild → warning naming the file, the rest still loaded (same as
  `EvalReportStore.LatestBefore`) → Task 2 `Rebuild_SkipsCorruptReport`.
- An old report whose `RunDetails` is null, or shorter than `Outcomes` → cases still map, no answer text → Task 1
  `Map_NoRunDetails_MapsOutcomeOnly`.
- A case id missing from today's case file → recorded without a user prompt, not dropped → Task 1
  `Map_UnknownCaseId_NoPromptStillRecorded`.
- `aieval` not restored or recording throws inside `run-full.sh` → message printed, script exit code is the run's own
  → Task 3 Step 3 manual check.

---

### Task 1: Packages and mapping

**Files:**

- Modify: `Directory.Packages.props`, `Tools/ModelEval/ModelEval.csproj`
- Create: `.config/dotnet-tools.json`, `Tools/ModelEval/Trend/TrendMapper.cs`
- Test: `DndMcpAICsharpFun.Tests/ModelEval/TrendMapperTests.cs`

**Interfaces:**

- Consumes: `EvalReport`, `CaseReport`, `RunDetail` (`Tools/ModelEval/Full/`).
- Produces: `internal static class TrendMapper` (namespace `DndMcpAICsharpFun.Tools.ModelEval.Trend`) with
  `public static IReadOnlyList<ScenarioRunResult> Map(EvalReport report, string executionName,
  IReadOnlyDictionary<string, string> promptsById)` and `public const string` fields `Passed`, `Outcome`, `ToolsChosen`,
  `Evidence`, `AnswerFacts`, `ToolsCalled` holding the metric names from Global Constraints.

- [ ] **Step 1: Spike (no commit of spike code).** Add the two packages and the tool manifest
  (`dotnet new tool-manifest`, `dotnet tool install Microsoft.Extensions.AI.Evaluation.Console --version <same>`).
  In a scratch test, build one `ScenarioRunResult` with `CreationTime` = 2026-11-01, write it with
  `new DiskBasedResultStore(dir).WriteResultsAsync(...)`, and render `dotnet tool run aieval report --path <dir>
  --output <file>.html`. Confirm (a) the constructor accepts a past creation time and the HTML shows it; (b) whether
  the report caps how many executions it shows (record the flag if any). Write both answers to the report file. If (a)
  fails, stop and report NEEDS_CONTEXT.
- [ ] **Step 2: Failing tests** in `TrendMapperTests` (build reports with `EvalReportTests.Report(...)`):
  - `Map_Pass_AllLayersTrue` → `Passed` true, three layer booleans true, `Outcome` `"pass"`.
  - `Map_WrongAnswer_ToolsAndEvidenceTrueAnswerFalse`.
  - `Map_WrongToolData_EvidenceAndAnswerFalse` (both `wrong-tool-data` and `wrong-tool-data:not-found`).
  - `Map_WrongToolOrBindError_AllLayersFalse` (`wrong-tool:not-chosen`, `bind-error`).
  - `Map_InfraError_OmitsLayerMetrics` → only `Passed` (false), `Outcome`, and `Tools called` if detail exists.
  - `Map_PassedFalse_InterpretationFailed`.
  - `Map_NamesAndTime` → scenario = case id, execution = given name, iterations `"1"`,`"2"` for `Runs = 2`,
    `CreationTime` = report `UtcTimestamp`.
  - `Map_NoRunDetails_MapsOutcomeOnly` and a case with 2 outcomes but 1 detail → second iteration has no text.
  - `Map_UnknownCaseId_NoPromptStillRecorded` → no user message, result present.
  - `Map_WithDetail_ResponseIsAnswerTextAndToolsCalledJoined` → `"search_entities, get_entity"`.
- [ ] **Step 3:** `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~TrendMapperTests"` → fails
  to compile.
- [ ] **Step 4:** Implement `TrendMapper.Map`: one result per (case, run index); user message = prompt when found;
  response = `RunDetail.Text` when present; metrics per Global Constraints.
- [ ] **Step 5:** Same filter → PASS; `dotnet build` 0 warnings.

### Task 2: Trend mode, recorder, backfill

**Files:**

- Create: `Tools/ModelEval/Trend/TrendRecorder.cs`, `Tools/ModelEval/Trend/TrendSets.cs`, `Tools/ModelEval/Trend/TrendRunner.cs`
- Modify: `Tools/ModelEval/EvalArgs.cs`, `Tools/ModelEval/Program.cs`, `.gitignore`
- Test: `DndMcpAICsharpFun.Tests/ModelEval/TrendRecorderTests.cs`, `DndMcpAICsharpFun.Tests/ModelEval/EvalArgsTests.cs`
  (create if absent)

**Interfaces:**

- Consumes: `TrendMapper.Map` (Task 1), `EvalReportStore.Load`, `ManualCases.Load(path)` → `EvalCase.Prompt`.
- Produces:
  - `EvalArgs`: mode `"trend"` accepted; new members `string? TrendSet`, `string? TrendReportPath`, `bool TrendRebuild`
    (`--set`, `--report`, `--rebuild`); error when trend mode has neither or both of `--report`/`--rebuild`, or a set
    other than `core|reference|crosscheck`.
  - `internal sealed record TrendSet(string Name, string ReportsDir, string CasesPath, string StoreDir)` and
    `public static TrendSet For(string name, string repoRoot)` in `TrendSets.cs` (paths per Global Constraints).
  - `internal static class TrendRecorder`: `Task RecordAsync(string reportPath, TrendSet set, CancellationToken ct)`
    and `Task<int> RebuildAsync(TrendSet set, TextWriter log, CancellationToken ct)` (returns runs loaded).
  - `Program.cs`: `if (a.Mode == "trend") return await TrendRunner.RunAsync(a);` (thin; exit 0 ok, 1 error).

- [ ] **Step 1: Failing tests:**
  - `Parse_TrendRebuildAsLastArg_SetsRebuild` (`--mode trend --set reference --rebuild`).
  - `Parse_TrendWithoutReportOrRebuild_Error`, `Parse_TrendUnknownSet_Error`.
  - `Record_WritesOneExecution` (temp dirs; store lists execution named after the file).
  - `Record_SameReportTwice_NoDuplicate`.
  - `Rebuild_LoadsAllInDateOrder_AndIsRepeatable` (3 reports; rebuild twice → 3 executions, creation times ascending).
  - `Rebuild_SkipsCorruptReport` (one file `{`; log mentions its name; others loaded).
  - `Record_CrossSetIsolation` (recording into crosscheck leaves the reference store empty).
- [ ] **Step 2:** Run `--filter "FullyQualifiedName~TrendRecorderTests|FullyQualifiedName~EvalArgsTests"` → fail.
- [ ] **Step 3:** Implement: fix the arg loop so valueless `--rebuild` is read at any position; `RebuildAsync` deletes
  `StoreDir`, loads `*-full.json` ordered by name (timestamp prefix), skips unreadable with a log line; prompts from
  the set's case file (missing file → empty map).
- [ ] **Step 4:** Same filter → PASS.
- [ ] **Step 5:** `.gitignore` `Tools/ModelEval/reports/aieval/`. Backfill:
  `dotnet run --project Tools/ModelEval -- --mode trend --set <s> --rebuild` for reference, crosscheck, core, then
  `dotnet tool run aieval report --path Tools/ModelEval/reports/aieval/<s>/store --output
  Tools/ModelEval/reports/aieval/<s>/report.html`. Expected: runs loaded = count of `*-full.json` per set (reference
  50); `git status` shows no `aieval/` files.

### Task 3: run-full.sh, skill, gates

**Files:**

- Modify: `Tools/ModelEval/run-full.sh`, `.claude/skills/model-eval/SKILL.md`

**Interfaces:**

- Consumes: `--mode trend --set <set> --report <file>` (Task 2), the `aieval` tool manifest (Task 1).

- [ ] **Step 1:** In `run-full.sh`, after `Saved $reports/$report`: run
  `dotnet "$out/bin/ModelEval.dll" --mode trend --set "$set_name" --report "$reports/$report"` on the host, then
  `dotnet tool run aieval report --path <store> --output <html>`; print `Trend report: <html>`. Either failing prints
  `Trend report not updated: <reason>` and does not change `code`. Skipped for `--set all` (each inner call records).
- [ ] **Step 2:** Skill: a short "Trend report" section — where the HTML is, `--rebuild` command, what each metric
  means, that it never affects pass/fail; `dotnet tool restore` once.
- [ ] **Step 3: Manual checks (no GPU):** with `aieval` uninstalled from the manifest path (rename `.config` temporarily),
  call only the new trend block against an existing report → message printed, exit code unchanged; restore.
- [ ] **Step 4:** Full gates: `dotnet build` 0 warnings; `dotnet test --project DndMcpAICsharpFun.Tests` green; scoped
  `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes --include <each touched .cs>` rc 0.

### Task 4 (controller): Live check and close

- [ ] Owner OK → short GPU run: `Tools/ModelEval/run-full.sh --set reference --manual /tmp/<3 cases>.json`; the HTML
  shows it as latest; delete that partial JSON report and `--rebuild` reference.
- [ ] Owner OK on rulings → commit → tick `tasks.md` → `openspec archive eval-reporting -y` → roadmap (Table 2 done,
  Table 7 next) → skill-optimizer.
