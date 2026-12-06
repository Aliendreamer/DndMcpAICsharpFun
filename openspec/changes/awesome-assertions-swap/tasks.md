# Tasks

## 1. Package swap

- [ ] 1.1 Replace `FluentAssertions` 8.11.0 with `AwesomeAssertions` 9.6.0 in `Directory.Packages.props` and the shared reference in `Directory.Build.targets` (verify: `git grep FluentAssertions -- '*.props' '*.targets'` returns nothing)
- [ ] 1.2 Change `using FluentAssertions;` to `using AwesomeAssertions;` in all 297 test files with Serena `replace_in_files` (verify: `git grep -l "using FluentAssertions" -- '*.cs'` returns nothing; 297 files now use `AwesomeAssertions`)

## 2. Fallout

- [ ] 2.1 Fix compile errors from FA 8-only APIs, keeping each assertion's meaning; record each fix (verify: `dotnet build` succeeds with 0 warnings, 0 errors)
- [ ] 2.2 Run the full test suite with Docker up and fix any failures the swap caused (verify: all 3197 tests pass; none deleted or skipped; test count unchanged)
- [ ] 2.3 Run `dotnet format` scoped to the changed files (verify: `--verify-no-changes` passes for them)

## 3. Docs

- [ ] 3.1 Update `CLAUDE.md` (test-stack line) and `.claude/skills/dev-flow/SKILL.md` ("FluentAssertions 8" → AwesomeAssertions) (verify: `pnpm lint:md` reports 0 errors; `git grep FluentAssertions` shows only archive/history mentions)

## Workflow follow-up

- Commit to main listing every fallout fix.
- `openspec archive awesome-assertions-swap -y` (syncs the `central-build-configuration` spec).
- Run the `skill-optimizer` skill.
