# Proposal

## Why

A level-up choice (subclass, ability increase, spells, maneuvers and so on) is a text key whose rules are spread over
four places: the engine plans it, checks the answer and applies it, and the level-up panel draws it. When one place does
not know a kind, nothing fails. That is how Battle Masters were never asked for maneuvers (audit C1) and how a fighting
style the hero already had could be picked again (C6). Most keys are also repeated as plain text instead of one constant.

This is pattern 2 (Strategy) of `docs/audits/2026-12-22-design-pattern-proposal.md`.

## What Changes

- Each of the 15 kinds of choice becomes one class that holds its three rules: when to ask and with which options, which
  answer to refuse, and what the answer does to the sheet. The engine becomes a loop over an ordered list of them.
- One test runs the same checks over every kind, so a new kind cannot skip one.
- Every key is a constant, used by the engine, the panel, the wizard and the hero pages.
- **New behaviour, one case:** when a subclass gives picks but the book data has no number for them, the level-up says so
  instead of silently not asking. A Battle Master would have shown this from the start.
- Everything else stays the same: the same choices in the same order, and saved heroes replay to the same sheet.

Out of scope: new kinds of picks (Arcane Shots, Runes, Elemental Disciplines), which become one new class each later; the
level 19 rule for 2024 (an open decision in the audit); the GPU step that fills in the maneuver data.

## Capabilities

### New Capabilities

- `level-up-choices`: what a level asks the player to pick, which answers are refused, and what a pick does to the hero.

### Modified Capabilities

None.

## Impact

- New: `Features/LevelUp/Choices/` (interface, context, one class per kind, the ordered list), contract tests, recorded plans.
- Changed: `LevelUpEngine.cs` (planning, checking, applying), `ChoiceKeys.cs`, `HeroLevelUpService.cs`,
  `LevelStepPanel.razor`, `LevelUpWizard.razor`, `HeroCreate.razor` (keys only).
- No database change: saved level histories keep their keys. No HTTP, MCP tool or prompt change. No GPU run needed.
