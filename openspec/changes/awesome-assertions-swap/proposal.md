# Proposal

## Why

FluentAssertions 8 is free only for non-commercial use (Xceed licence). AwesomeAssertions is the Apache-2.0 community fork with the same `.Should()` API, so swapping removes the licence question for good at almost no cost.

## What Changes

- Replace the `FluentAssertions` 8.11.0 package with `AwesomeAssertions` 9.6.0 in `Directory.Packages.props` (version) and `Directory.Build.targets` (shared test-stack reference).
- Change `using FluentAssertions;` to `using AwesomeAssertions;` in all 297 test files.
- Fix any compile or test fallout from FA 8-only APIs (AwesomeAssertions forked from FA 7), keeping each assertion's meaning; every such fix is listed in the commit.
- Update the docs that name the test stack: `CLAUDE.md`, the `dev-flow` skill, and the `central-build-configuration` spec (which also still lists the retired `coverlet.collector`).
- No application code or runtime behaviour changes.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `central-build-configuration`: the shared test-stack requirement names AwesomeAssertions instead of FluentAssertions, and Microsoft.Testing.Extensions.CodeCoverage instead of coverlet.collector.

## Impact

- Test projects only (all pick up the stack via `IsTestProject=true`); no app project references the assertion library.
- Build files: `Directory.Packages.props`, `Directory.Build.targets`.
- Docs: `CLAUDE.md`, `.claude/skills/dev-flow/SKILL.md`, `openspec/specs/central-build-configuration/spec.md`.
