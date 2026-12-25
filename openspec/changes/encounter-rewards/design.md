# Design

## Context

An encounter is a set of monster lines with a rating (`EncounterDesignService`, `Features/Encounters`). The owner keeps encounters in a personal library
(`SavedEncounters`, owner-only, 200 each, 30 monster lines) built and loaded on the Scratchpad; a campaign keeps copies (`CampaignEncounters`, read and
removed by the Owner and Co-DMs). A fight starts from one campaign encounter (`FightService.StartEncounterAsync`), and one encounter is one fight; the
fight's end review already resolves HP, conditions and who died. Coins live on `HeroStates` (`HeroStep.AddCoins`/`TakeCoins`); a magic item is given to an
active hero through the checked function `app_hero_give` ("Give magic item", `HeroGiftRepository`). Magic items are entities: dmg14 has 275 and dmg24 348,
all with a rarity.

What was found (2026-12-25):

| Need | Where it is |
| --- | --- |
| Every treasure table, both editions | `5etools/loot.json`: `individual` and `hoard` by challenge band (0-4, 5-10, 11-16, 17+), `gems`, `artObjects`, `magicItems` (the 2014 Tables A-I and the 2024 tables by rarity/theme), `dragon` hoards, `dragonMundaneItems` |
| Coins per band | the band's `coins` dice in `loot.json` (e.g. `2d6 * 100` gp) |
| Gems / art per band | a count-dice and a gp tier, with a name list to pick from |
| Magic items per band | how many from which table, by a d100 row in `hoard` |
| The rolled item itself | the table's entries resolve to a `MagicItem` entity by name and edition; an entry we do not hold is kept as a name |
| Coins on a hero | `HeroStates`, `HeroStep.AddCoins` |
| Giving a magic item | `app_hero_give` / `HeroGiftRepository`, already role- and fight-checked |

## Approaches

Considered three places for the reward to live:

1. **Rolled fresh at the fight's end only.** Simplest, but the DM cannot see or plan the reward while building, and a reroll before the fight is impossible.
   Rejected: the owner wants the reward created with the encounter.
2. **Reward on the encounter, rolled at creation, given at the fight's end.** The reward is part of the encounter data, editable while building, copied into
   the campaign with the encounter, and surfaced at the end review. Chosen — it matches the owner's "each encounter has its reward".
3. **A separate reward library, linked to encounters.** More moving parts, another owner-only store and its RLS, with no gain over (2). Rejected as
   over-built.

## Decisions

1. **The reward is part of the encounter.** A `TreasureReward` (coins by kind, gem lines, art lines, magic-item lines) is stored as JSON on
   `SavedEncounters.RewardJson` and copied into `CampaignEncounters.RewardJson` when the encounter is added to a campaign, exactly as the monster lines are.
   "No reward" is an empty reward, not a null the UI must special-case.
2. **Numbers come from `loot.json`, never code.** A `TreasureTables` table is filled from `5etools/loot.json` through "Rebuild rule tables", like
   `ItemWeights` and `StartingEquipment`. Each row notes its origin. A band or table missing from the source is named on the page, never guessed.
3. **Rolling is a pure function.** `TreasureRules` (`Features/Encounters/Treasure`, pure) takes an edition, a challenge band and the loaded tables and the
   server's dice, and returns a `TreasureReward`. The band comes from the encounter's rating (the same CR math the builder already uses). The server rolls
   (`CryptoRandomSource`), never the client.
4. **Magic items resolve to entities.** A rolled magic-item-table entry is matched to a `MagicItem` entity of the campaign's edition by name; the reward line
   keeps the entity id when matched and the printed name when not (`Unresolved`), so a missing item is visible, not dropped or invented.
5. **Edition drives the tables.** 2014 reads the DMG tables, 2024 the XDMG tables, both from `loot.json`'s two sets. The encounter's edition is the
   campaign's (or the typed edition on the Scratchpad).
6. **Rolled at creation, editable, rerollable.** Building or saving an encounter rolls a reward once and shows it. The DM may edit every line (amounts, add
   or remove a line, swap an item) and may reroll the whole reward; a reroll replaces the stored reward. Editing and rerolling are refused once the reward
   has been given.
7. **Given at the fight's end, one click.** The end review shows the encounter's reward with "Give to party". Giving splits the coins across the heroes who
   are in the fight (an even split with the remainder to the first, editable before giving) through `HeroStep.AddCoins`, and adds each magic item to the hero
   the DM assigned it to through the gift path (`app_hero_give`); the campaign log keeps one entry per gift, as today. Gemstones and art objects are listed
   with their total gp for the DM to divide by hand; the app does not move them. The fight has ended, so no fight lock applies.
8. **Given once.** A reward that has been given is marked given on the `CampaignEncounter` (like "Defeated" is derived for a fight); the end review of a
   later fight of the same encounter shows it as already given and offers no second give. A partial give (some heroes, some items) still marks the reward
   given; the DM finishes the rest by hand, the same tools the hero page already has.
9. **Players never see a reward before it is given**, and a hidden encounter hides its reward too; the reward is DM-only data on the encounter, like the
   monster list a hidden encounter keeps from players.
10. **The reward is a guide, not a gate.** Nothing is refused on value or rarity; the DM may empty, lower, raise or swap any line, exactly as the magic-item
    gift guide refuses nothing.
11. **The give is written to the story.** The campaign already journals fights (a `Combat` breadcrumb → `JournalKind.Fight`) and magic-item gifts (a `Gift`
    entry → `JournalKind.Gift`), but coins are not logged and a gift does not say where it came from. So: giving reward coins writes one new `Reward` log
    entry naming the encounter and each hero's coin amounts; each reward magic item is given through the existing gift path, and its `GiftLogPayload` gains
    the encounter name (`FromEncounter`, null for a roleplay gift). The session trigger files these new rows into the open session, and `SessionJournal`
    renders the `Reward` kind, so who got what from where survives in the journal. Gems and art are not given, so they are mentioned in the `Reward` entry as
    treasure the DM divided, not as a hero's coins.

## Risks

- `loot.json`'s shape differs between the 2014 and 2024 table sets; the loader must read both and a band or table it cannot read is reported, not silently
  empty (loud guard, like an unknown item weight).
- Resolving a table entry to a `MagicItem` entity by name can miss on spelling; an unresolved line is kept by name and shown, so a miss is visible and
  correctable, never a dropped item.
