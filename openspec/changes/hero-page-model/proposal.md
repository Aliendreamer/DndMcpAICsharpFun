# Proposal

## Why

`HeroDetail.razor` is 1605 lines and asks for 15 services. What the page may show and do is decided between the markup,
so testing one rule means building the whole page. Three audit bugs were rules of this kind: a player was offered old
sheets that could not open (E3), `?edit=true` opened the editor for someone who may not edit (E13), and a slow answer put
one spell's text under another spell's name (E16). They are fixed, but the next one would hide in the same place. The rule
for who may edit is even written twice, once for loading the page and once for live updates.

This is pattern 4 (Facade) of `docs/audits/2026-12-22-design-pattern-proposal.md`, which advises doing it when the hero
page has to change anyway.

## What Changes

- A plain class holds the page's state and decisions: loading, rights, tabs, old sheets, live updates, the spell popup,
  editing and saving, the build link and the review. The page keeps the markup and the navigation.
- The page asks for that model instead of 13 services.
- One way to read a hero and one rule for who may edit, instead of two each.
- Nothing changes for the user.

Out of scope: `HeroCreate`, `LevelUpWizard` and `EncounterPanel`, which may follow if this proves its worth; new hero page features.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `campaign-hero-pages`: adds what the hero page guarantees about rights, late answers and unsaved edits. The page
  already behaves this way, but no spec said so.

## Impact

- New: `CompanionUI/Pages/Campaigns/HeroPageModel.cs`, `HeroPageSource.cs`, model tests.
- Changed: `HeroDetail.razor`, the registration of the source, `HeroPageTests` set-up.
- No database, HTTP endpoint, MCP tool or prompt change. No GPU run needed.
