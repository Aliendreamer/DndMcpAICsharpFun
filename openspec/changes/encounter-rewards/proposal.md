## Why

An encounter today is only its monsters and a difficulty. When the party wins, the DM hands out treasure by hand, with nothing to say what a fight of
that challenge is worth. The books give a treasure for a fight's challenge band, and 5etools `loot.json` already holds every treasure table for both
editions (individual treasure and hoards by challenge band, gemstones, art objects, and the magic-item tables). The owner wants each encounter to carry
its reward: rolled from those tables, created together with the encounter, editable, and handed out at the fight's end.

## What Changes

- A new **encounter reward**: coins, gemstones, art objects and magic items, rolled from the edition's treasure tables for the encounter's challenge band.
- The reward **belongs to the encounter**. Building or saving an encounter also rolls a reward and shows it, editable; "No reward" is allowed. It is stored
  on the saved encounter and copied with it into a campaign.
- Magic items are rolled as **links to our `MagicItem` entities** of the right table and rarity; an item a table names that we do not have is listed by its
  printed name, never invented.
- The DM can **reroll** the whole reward (server dice) while it has not been given.
- At the **fight's end review** (one encounter is one fight) the reward is shown with a one-click **"Give to party"**: coins split across the active party
  (editable), each magic item assigned to a hero by the DM, reusing `HeroStep.AddCoins` and the "Give magic item" path. Gemstones and art objects are listed
  with their total value for the DM to divide; nothing is forced, and nothing is refused on value.
- **The give is recorded in the campaign's story**, so who got what from where is never lost. Each hero's reward coins become a new log entry, and each magic
  item a gift entry, every one naming the encounter it came from; a magic item given in roleplay (the existing "Give magic item") stays logged too. All of it
  files into the open session and shows in the session journal. (Fights already drop a combat breadcrumb and gifts already log; the gaps this fills are coins,
  not logged today, and the "from which encounter" provenance.)
- No table, price or amount is in code: the treasure tables reach Postgres from `5etools/loot.json` through "Rebuild rule tables", like the item weights and
  starting equipment; the magic items come from our entities.

## Capabilities

### New Capabilities

- `encounter-rewards`: the reward on an encounter — what it contains, where its numbers come from, how it is rolled, edited, stored and rerolled, and how it
  is given at the fight's end.

### Modified Capabilities

- `campaign-encounters`: a campaign's encounter copy carries its reward; removing the copy removes the reward, and the end review marks a reward as given.
- `scratch-surface`: building or saving a scratch/saved encounter also rolls and keeps its reward.
- `campaign-log-history`: reward coins given to a hero are logged (new), and a magic-item gift records which encounter it came from; both file into the open
  session and show in the session journal.

## Impact

A treasure-table rule source read from `5etools/loot.json` into a `TreasureTables` table through "Rebuild rule tables"; a reward JSON column on
`SavedEncounters` and `CampaignEncounters` (one migration); pure `TreasureRules` + a `TreasureReward` model; the Encounter builder (reward preview and edit);
the fight end review (reward panel and one-click give) reusing coins and the magic-item gift path; a new `Reward` campaign-log kind for coins given and an
encounter name on the gift log, both read by the session journal. No change to the chat, to search, or to saved heroes' sheets.
