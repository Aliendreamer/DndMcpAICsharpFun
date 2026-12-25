## 1. Treasure-table data

- [ ] 1.1 Read `5etools/loot.json` for both editions; define a `TreasureTables` rule table (bands, coins dice, gem/art tiers and names, magic-item table rows) and its loader with a loud guard for a band/table it cannot read; "Rebuild rule tables" fills it. Test the loader against the real file (every band present, each row notes its origin).
- [ ] 1.2 Resolve a magic-item-table entry to a `MagicItem` entity by name and edition; keep an unresolved entry by its printed name. Test resolution over a sample of real table entries, including at least one that must stay unresolved.

## 2. Reward model and rolling

- [ ] 2.1 `TreasureReward` model (coins by kind, gem lines, art lines, magic-item lines with optional entity id, a given marker) and its JSON shape; round-trips with the sheet/encounter JSON.
- [ ] 2.2 `TreasureRules` (pure): roll a reward from an edition, a challenge band and the loaded tables with injected dice; edit operations (change amount, add/remove line, swap item); the even coin split with remainder-to-first. Tests first, over a table of bands within an `AssertionScope`; a missing band/table is named, not guessed.

## 3. Storage on encounters

- [ ] 3.1 `RewardJson` column on `SavedEncounters` and `CampaignEncounters` (one migration, JSON). Copying a saved encounter into a campaign copies the reward; removing the campaign copy removes it. RLS unchanged (owner-only saved, DM-only campaign copy).
- [ ] 3.2 Repository writes: roll on save/build, edit, reroll (refused once given), mark given. Announce `CampaignPart.Encounters` after commit through `CampaignWriter`. Tests for refuse-once-given and the announce.

## 4. Encounter builder (Scratchpad)

- [ ] 4.1 Reward panel beside the monster cards: show the rolled reward, edit each line, reroll; saved with the encounter. Preview rolls against the typed party's band and edition.

## 5. Fight end review

- [ ] 5.1 Reward panel in the end review (DM only): coins split across the fight's heroes (editable), assign each magic item to a hero, list gems/art with their total. "Give to party" gives coins via `HeroStep.AddCoins` and items via the gift path (one log entry each), then marks the reward given. Players never see the reward; a hidden encounter hides it.
- [ ] 5.2 Already-given and partial-give behaviour; a later fight of the same encounter shows it given and offers no second give. Page tests: DM sees and gives, players never see, second press ignored (`UiAction`).
- [ ] 5.3 Record the give in the story: a new `Reward` `CampaignLogKind` for coins (encounter + per-hero amounts, gems/art noted), an encounter name on `GiftLogPayload` (`FromEncounter`, null for roleplay), and the `Reward` kind in `SessionJournal`. Entries file into the open session. Tests: coins now logged (they were not before), gift names its encounter, roleplay gift has none, all appear in the journal.

## 6. Finish

- [ ] 6.1 README and CLAUDE.md note the encounter reward; live check in the browser at desktop and phone width (build a hero and an encounter to test); owner told the app is live.
- [ ] 6.2 Update `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` if any endpoint changed; whole suite; `pnpm lint:md`; commit; archive.
