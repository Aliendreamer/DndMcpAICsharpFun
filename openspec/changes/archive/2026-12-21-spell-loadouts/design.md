## Context

Owner pre-approved designs for this run ("designs ok", 2026-12-21). These are the coordinator's calls.

## Decisions

- **Storage:** a table, not the sheet. Switching loadouts is frequent and must not create a snapshot per switch.
  `HeroSpellLoadouts(Id, HeroId FK cascade, Name varchar(60), Spells jsonb text array, IsActive bool, CreatedAt)`,
  unique `(HeroId, Name)`, at most one active per hero (partial unique index).
- **Limits:** at most 10 loadouts per hero; at most 100 spells per loadout; name 1–60 characters, trimmed, unique per
  hero (case-insensitive).
- **Who:** only the hero's owner writes (create, rename, set spells, delete, activate, deactivate). Everyone who can
  see the hero (same read rule as the hero's snapshots) sees the loadouts and the prepared marks. RLS enforces both;
  `CampaignAccess` mirrors it so the page hides the controls. Archived (frozen) campaigns: read-only. A look-only
  (view-as) session refuses writes like every other write.
- **Spells:** a loadout may only hold spells in the hero's latest `SpellsKnown` at save time (checked in the
  repository/service, case-insensitive, stored with the sheet's spelling). A spell later removed from the sheet stays
  in the loadout but is shown struck through and not marked prepared.
- **No prepared-count limit** is enforced (the formula differs by class, edition and feature); the panel shows the
  count only.
- **Live:** writes announce `CampaignChanged` for the hero's campaign (practice heroes: nothing to announce). The panel
  never replaces a name being typed (`EditNotice`).
- **Export/import:** not included in hero JSON (they are table data, not sheet data).
