# Spell Loadouts Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development.

**Goal:** Named spell loadouts per hero with one active, shown as prepared on the hero page.

**Architecture:** A new RLS-protected table and repository (modelled on `HeroAuraRepository` and its migration
`20261220205417_AddHeroAuraStates`); a panel component on the hero page reads and writes only through the repository.

**Tech Stack:** .NET 11, EF Core/Postgres FORCE RLS, Blazor Server, xunit.v3, AwesomeAssertions, bUnit.

**Spec:** `openspec/changes/spell-loadouts/design.md`, `specs/campaign-hero-pages/spec.md`.

## Global Constraints

- Serena for C#/razor edits; warnings are errors; no magic strings (limits and messages are named constants).
- Limits exactly: 10 loadouts per hero; 100 spells per loadout; name 1–60 chars trimmed, unique per hero
  case-insensitive; one active loadout per hero.
- Only the hero's owner writes; readers = whoever can read the hero's snapshots. FORCE RLS enforces it (the database is
  the source of truth); `CampaignAccess` mirrors it in C#. Archived campaigns read-only. Look-only sessions refuse
  writes (25006 → `LookOnlyException`).
- A write to hero data announces `CampaignChanged` after it commits (campaign heroes only). Pages never replace unsaved
  text (`EditNotice`); reload only from the component callback.
- Switching loadouts never creates a snapshot. Database tests run as `dnd_app`. Stage by name; commit on main with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Never stage `Config/*`, `.vscode/settings.json`,
  `.claude/loop.md`, `.claude/output-styles`.
- Update CLAUDE.md's RLS sentence and live-update rule list to include "spell loadout" (lint with
  `pnpm lint:md`, 0 errors).

## Review Focus

- A DM, co-DM, player or viewer of the campaign cannot write another player's loadouts, even calling the repository
  directly (RLS, not only C#).
- A practice hero's loadouts are visible to its owner only.
- Moving a hero to another campaign (or out) keeps its loadouts and the new campaign's members see them.
- Two activations racing leave exactly one active (partial unique index + transaction).
- Deleting the hero deletes its loadouts (cascade) and the daily purge works.

---

### Task 1: Table and repository

**Files:** `Domain/HeroSpellLoadout.cs`; `AppDbContext` mapping; a migration `AddHeroSpellLoadouts` with RLS policies
(copy the style of `Migrations/20261220205417_AddHeroAuraStates.cs`); `Features/Campaigns/HeroSpellLoadoutRepository.cs`;
registration next to `HeroAuraRepository`; tests `DndMcpAICsharpFun.Tests/Campaign/HeroSpellLoadoutRepositoryTests.cs`.

**Interfaces — Produces:**
`record SpellLoadoutView(long Id, string Name, IReadOnlyList<string> Spells, bool IsActive)`;
`HeroSpellLoadoutRepository.ListAsync(long heroId, CancellationToken ct) : Task<IReadOnlyList<SpellLoadoutView>>`;
`CreateAsync(long heroId, string name, IReadOnlyList<string> spells, CancellationToken ct) : Task<LoadoutResult>`;
`RenameAsync(long loadoutId, string name, ct)`, `SetSpellsAsync(long loadoutId, IReadOnlyList<string> spells, ct)`,
`DeleteAsync(long loadoutId, ct)`, `ActivateAsync(long loadoutId, ct)`, `DeactivateAsync(long heroId, ct)` — each
returning `LoadoutResult`, where `record LoadoutResult(long? Id, string? Error)` (Error non-null = refused, with the
constant message; RLS denial → a "not allowed" message, look-only → rethrow `LookOnlyException` like other writes).

- [ ] Tests (as `dnd_app`): every limit; unknown spell refused naming it; case-insensitive match stores the sheet's
  spelling; owner writes OK; DM/co-DM/player/viewer of the campaign refused at the database (call the repository as
  them); viewers and members can list; practice hero hidden from others; activate switches the single active one;
  archived campaign refused; cascade on hero delete; announce called after a campaign hero write, not for practice.
- [ ] Implement; run `dotnet test --filter "FullyQualifiedName~SpellLoadout"`; commit
  `feat(heroes): spell loadouts table and repository (roadmap 41)`.

### Task 2: Hero page panel

**Files:** `CompanionUI/Components/SpellLoadoutsPanel.razor` (+ rules class if logic grows), `HeroDetail.razor`
(place the panel by the spell list; pass the hero id, the latest `SpellsKnown`, whether the viewer may write), the
spell chips (`SpellChips`) gain an optional set of prepared spell names to mark; CLAUDE.md line; tests
`DndMcpAICsharpFun.Tests/Components/SpellLoadoutsPanelTests.cs`.

**Interfaces — Consumes:** Task 1's repository and `SpellLoadoutView`.

- [ ] bUnit tests: owner creates a loadout from ticked spells, activates it, the chips mark those spells; a second
  activation moves the mark; rename/delete; refusal message shown (e.g. 11th loadout); a viewer sees loadouts and marks
  but no controls; a spell no longer known is shown struck through and not marked; a name being typed survives a live
  reload.
- [ ] Implement; compact, no page scroll (the hero page's inner panels scroll).
- [ ] Run the component tests and lint CLAUDE.md; commit `feat(ui): spell loadouts on the hero page (roadmap 41)`.
