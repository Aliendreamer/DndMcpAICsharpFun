# meai-adoption Phase 0 Implementation Plan — .NET 11, C# 15, MEAI 11

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. Steps use `- [ ]`.

**Goal:** the whole solution builds and tests on net11.0 / C# 15 with MEAI 11.0.1 and the D2 package set, behaviour unchanged.

**Architecture:** central build files only (`Directory.Build.props`, `Directory.Packages.props`), the main csproj (drop one
reference), `Dockerfile`, then whatever API/analyzer fixes the compiler demands.

**Tech Stack:** .NET SDK 11.0.100 (installed), EF Core 11 + Npgsql 11, MEAI 11.0.1, OllamaSharp 5.5.2.

**Spec:** `openspec/changes/meai-adoption/{proposal,design}.md` (D2, D3), `specs/central-build-configuration/spec.md`.

## Global Constraints

- Warnings-as-errors stays on; no blanket `NoWarn`. A targeted `#pragma`/`NoWarn` needs a one-line justification comment.
- Held back, do NOT bump: ModelContextProtocol(.AspNetCore) 1.3.0, xunit.runner.visualstudio, xunit, FluentAssertions 6.x, NSubstitute 5.x, Microsoft.ML.Tokenizers.
- No behaviour change: chat tool snapshots (`DndMcpAICsharpFun.Tests/Chat/Snapshots/*`) and canonical-schema output must not change. If a schema file regenerates differently, stop and report.
- Never read `Config/appsettings*.json` (git-crypt; sandbox-masked). dotnet commands need `dangerouslyDisableSandbox: true`.
- Use Serena tools for `.cs` edits. Work on `main`.

## Review Focus

- EF Core 11 model drift: `dotnet ef migrations has-pending-model-changes` must say no changes.
- OllamaSharp 5.5.2 against MEAI 11: a compile-clean build can still fail at runtime (MissingMethodException) — the live turn in 0.8 is the proof, done by the controller.
- ModelEval and SchemaGenerator tools also build on net11 (they inherit the props).
- Dockerfile: both stages moved to 11.0.

---

### Task 1: Upgrade and make it build and test green

**Files:** `Directory.Build.props`, `Directory.Packages.props`, `DndMcpAICsharpFun.csproj`, `Dockerfile`, any `.cs` the compiler flags.

- [ ] Step 1: `Directory.Build.props`: `TargetFramework` → `net11.0`. `Dockerfile`: `sdk:10.0` → `sdk:11.0`, `aspnet:10.0` → `aspnet:11.0`.
- [ ] Step 2: `Directory.Packages.props` versions:
  Microsoft.Extensions.AI 11.0.1; OllamaSharp 5.5.2; Microsoft.EntityFrameworkCore 11.0.0; Microsoft.EntityFrameworkCore.Design 11.0.0;
  Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0; Microsoft.AspNetCore.TestHost 11.0.0; Serilog.AspNetCore 11.0.1;
  Serilog.Formatting.Compact 3.1.0; OpenTelemetry.Extensions.Hosting / Instrumentation.AspNetCore / Instrumentation.Http / Instrumentation.Runtime 1.21.0;
  OpenTelemetry.Exporter.Prometheus.AspNetCore 1.21.0-beta.1; Qdrant.Client 1.20.0; PdfPig 0.1.16; NJsonSchema 11.6.2;
  Microsoft.NET.Test.Sdk 18.12.0; coverlet.collector 10.1.1; coverlet.msbuild 10.1.1; Microsoft.ML.OnnxRuntime 1.32.0.
  Remove the `Microsoft.Extensions.AI.Ollama` PackageVersion and its PackageReference in `DndMcpAICsharpFun.csproj`.
  Any other `Microsoft.Extensions.*`/`Microsoft.AspNetCore.*` pinned at 10.x → its latest 11.x.
- [ ] Step 3: `dotnet restore` — expected success. If a bumped package fails on net11 or conflicts, take the nearest working version and note it.
- [ ] Step 4: `dotnet build -v q` — fix errors/warnings at the cause. If OllamaSharp 5.5.2 does not compile against MEAI 11.0.1, apply design D3: MEAI 10.11.1, note it as the ruling. Expected: `0 Warning(s) 0 Error(s)`.
- [ ] Step 5: `dotnet ef migrations has-pending-model-changes` (project root; install/refresh `dotnet-ef` 11 as a local or global tool if needed) — expected "No changes have been found".
- [ ] Step 6: `dotnet test DndMcpAICsharpFun.Tests -v q` (Docker running) — expected all pass (baseline 3015 passed, 0 failed). `git status` shows no changed snapshot or `Schemas/canonical/*` files.
- [ ] Step 7: Update `CLAUDE.md` (".NET 10.0" → ".NET 11.0", "`net10.0`" → "`net11.0`") and any README/docs mention of .NET 10 as the target; `pnpm lint:md` → 0 errors.
- [ ] Step 8: Commit: `build: .NET 11 + C# 15, MEAI 11.0.1, EF Core/Npgsql 11 and package refresh` (+ Co-Authored-By trailer).
