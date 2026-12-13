# Proposal: practice heroes and step-by-step level-up

## Why

The owner wants to try a hero outside any campaign and take it to level 10, 16 or 20 to see how it looks. Today every
hero belongs to a campaign and the sheet is typed in by hand; the app can resolve features and slots per class level
but nothing chains that from level 1 to 20 with the real choices (feats, ability increases, spells, subclass), nor
handles multiclassing step by step.

## What Changes

- Heroes may exist without a campaign ("practice heroes"), shown in a Practice group, movable into a same-edition
  campaign.
- Level-1 creation screen (name, edition, species, background, first class, ability scores by standard array, point
  buy or manual).
- A deterministic level-up engine (no LLM): per level, the due choices with corpus options and sources; everything else
  derived (HP, proficiency, slots, features, proficiencies, ability totals, spell DC/attack).
- Step-by-step level-up to a target level, for practice and campaign heroes (existing heroes start from a frozen
  baseline).
- Multiclass: class per level with prerequisite checks, change/add/remove a class with replay and a list of dropped
  choices.
- Summary: headline facts, strengths/weak spots, matching popular build, "Ask the companion" play guide.
- Delivered in four stages, each usable alone.

## Capabilities

### New Capabilities

- `practice-heroes`: heroes without a campaign, level-1 creation, the level-up engine, step-by-step level-up,
  multiclass edits, and the end summary.

### Modified Capabilities

None (campaign hero pages gain the step-by-step Level up through the new capability's requirements).

## Impact

- `Domain/Hero.cs` (`CampaignId` nullable), `Domain/CharacterSheet.cs` (`LevelHistory`, base scores, baseline), EF
  migration.
- New `Features/LevelUp/` engine; reuses `EntityOptionProvider`, `SpellAccess`, `MulticlassSpellcasting`,
  `CharacterResolutionService`, multiclass prerequisite checks, `PopularBuildService`.
- `CompanionUI/Pages/Heroes.razor`, new creation/level-up components, `HeroDetail.razor` Level up tab.
