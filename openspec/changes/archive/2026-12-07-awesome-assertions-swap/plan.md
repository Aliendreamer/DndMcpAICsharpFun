# AwesomeAssertions Swap Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace FluentAssertions 8.11.0 with AwesomeAssertions 9.6.0 in every test project, with the suite exactly as strong as before.

**Architecture:** One package swap in the central build files, one namespace swap in 297 test files, then fix only the fallout the swap forces. Docs that name the test stack are updated in the same task.

**Tech Stack:** .NET 11, xunit v3 on Microsoft Testing Platform, Central Package Management, Serena MCP for edits.

**Spec:** `openspec/changes/awesome-assertions-swap/` (proposal.md, design.md, specs/central-build-configuration/spec.md)

## Global Constraints

- Package: `AwesomeAssertions` version `9.6.0`; namespace `AwesomeAssertions`.
- No `FluentAssertions` reference left in `*.props`, `*.targets`, `*.csproj` or any `.cs` file.
- Build: `dotnet build` → 0 warnings, 0 errors (warnings-as-errors; fix, never suppress).
- Full suite: 3197 tests, all pass; none deleted, skipped, or weakened. Test count must equal 3197.
- All `.cs` edits through Serena (`replace_in_files`, `replace_content`). Do NOT edit `.cs` with sed, python, perl or any Bash script.
- Never run `git stash` / `git stash pop`.
- `dotnet` needs the sandbox disabled (git-crypt Config); full suite needs Docker running.
- Commit directly to `main`.

## Review Focus

1. An FA 8-only assertion replaced by one that checks less (e.g. `BeEquivalentTo` options dropped, a strict-order check becoming unordered) → the reviewer compares each fallout diff hunk against the original assertion's meaning.
2. A test that asserted on an FA failure-message string → expectation changed only if the behaviour checked is unchanged.
3. Test count drift (a file that stops compiling inside a `#if`, or a test class silently excluded) → the final run must report exactly 3197 total, 3197 passed.
4. A stray `global using FluentAssertions` or `FluentAssertions.*` sub-namespace (`FluentAssertions.Execution`, `FluentAssertions.Extensions`) → `git grep FluentAssertions -- '*.cs'` must be empty, not just the plain `using` line.
5. Formatting drift in edited files (using-order after the rename) → scoped `dotnet format --verify-no-changes` on every touched file.

---

### Task 1: Swap FluentAssertions for AwesomeAssertions

**Files:**

- Modify: `Directory.Packages.props:66` (`PackageVersion`)
- Modify: `Directory.Build.targets:10` (`PackageReference`)
- Modify: the 297 test files listed by `git grep -l "using FluentAssertions" -- '*.cs'`
- Modify: `CLAUDE.md:40` (test-stack line), `.claude/skills/dev-flow/SKILL.md:50` (`# assertions are FluentAssertions 8; ...`)

**Interfaces:**

- Consumes: nothing.
- Produces: test stack where every test file has `using AwesomeAssertions;`.

- [ ] **Step 1: Record the baseline**

Run: `git grep -n "FluentAssertions" -- '*.cs' | grep -v "^[^:]*:[0-9]*:using FluentAssertions;$"`
Expected: empty (only the plain `using` line exists). If anything prints, list it — those lines need the same rename.

- [ ] **Step 2: Swap the package**

In `Directory.Packages.props` replace `<PackageVersion Include="FluentAssertions" Version="8.11.0" />` with `<PackageVersion Include="AwesomeAssertions" Version="9.6.0" />`. In `Directory.Build.targets` replace `<PackageReference Include="FluentAssertions" />` with `<PackageReference Include="AwesomeAssertions" />`.

- [ ] **Step 3: Swap the namespace**

Serena `replace_in_files`: `using FluentAssertions;` → `using AwesomeAssertions;`, all `*.cs`. Run with `dry_run` first, check it lists 297 files, then apply.
Verify: `git grep -l "FluentAssertions" -- '*.cs'` → empty; `git grep -l "using AwesomeAssertions;" -- '*.cs' | wc -l` → `297`.

- [ ] **Step 4: Build and fix compile fallout**

Run: `dotnet build`
Expected: 0 warnings, 0 errors. For each error from an API that AwesomeAssertions lacks, replace it with the nearest assertion that checks the same thing (or an xunit `Assert`). Record each fix as `file:line — old → new — why same meaning` for the commit message.

- [ ] **Step 5: Run the full suite**

Run (Docker up): `dotnet test --project DndMcpAICsharpFun.Tests`
Expected: total 3197, passed 3197, failed 0, skipped 0. Fix any swap-caused failure the same way as Step 4 and record it.

- [ ] **Step 6: Scoped format check**

Run: `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes --include <each touched .cs file>` (batch the file list if long).
Expected: exit code 0 — read the rc yourself.

- [ ] **Step 7: Docs**

`CLAUDE.md:40`: `xunit, FluentAssertions, Test.Sdk, coverlet` → `xunit, AwesomeAssertions, Test.Sdk, coverage`. `dev-flow` skill line 50: `FluentAssertions 8` → `AwesomeAssertions 9`.
Run: `pnpm lint:md` → `0 error(s)`.
Verify: `git grep -l FluentAssertions` lists only `openspec/` (change dir, archive, the spec to be synced on archive) and `.serena/memories/roadmap_later.md`.

- [ ] **Step 8: Commit**

```bash
git add Directory.Packages.props Directory.Build.targets CLAUDE.md .claude/skills/dev-flow/SKILL.md <all touched test files>
git commit -m "test: swap FluentAssertions 8 for AwesomeAssertions 9.6.0

<list of every fallout fix, or 'No fallout: namespace swap only.'>"
```

Tick tasks 1.1–3.1 in `openspec/changes/awesome-assertions-swap/tasks.md` in the same commit.
