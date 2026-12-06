# Design

## Context

FluentAssertions 8.11.0 has one `PackageVersion` (`Directory.Packages.props`) and one shared `PackageReference` (`Directory.Build.targets`). 297 test files use it, each through exactly one plain `using FluentAssertions;` line. No test uses FA configuration, `AssertionOptions` or licence setup, and no app project references it. AwesomeAssertions 9.6.0 is the newest release; 9.0 only renamed the namespace, and the fork is based on FA 7, so some FA 8-only assertions may not exist.

## Goals / Non-Goals

**Goals:**

- One package swap plus one namespace swap; the suite stays exactly as strong as before.

**Non-Goals:**

- Rewriting or modernising assertions beyond what the swap forces.
- Changing any other test package (xunit, NSubstitute, coverage).

## Decisions

- **Namespace swap by Serena `replace_in_files`, never sed.** Same one-line edit in 297 files; the dry run previews every change. Alternative (global using in `Directory.Build.targets`) rejected: hides the dependency and leaves 297 stale lines.
- **Fallout fixed in place, meaning kept.** Where an FA 8-only API is missing, use the nearest AwesomeAssertions equivalent that checks the same thing (or a plain xunit `Assert`), and list every such edit in the commit message. No test is deleted, skipped or weakened.
- **Spec delta, not skip_specs.** `central-build-configuration` names the assertion package in a requirement, so it is updated (also correcting the stale `coverlet.collector` entry to the coverage package actually used).

## Risks / Trade-offs

- [An FA 8-only assertion has no exact equivalent] → use a same-meaning replacement and call it out for owner review before commit.
- [Different failure-message text breaks a test that asserts on a message] → treat as fallout; fix the test's expectation only if the checked behaviour is unchanged.
- [Analyzer or warnings-as-errors fallout] → the build must stay at 0 warnings; fix, never suppress.
