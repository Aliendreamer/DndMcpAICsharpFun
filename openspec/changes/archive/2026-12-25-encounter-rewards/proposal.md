## Why

An encounter today is only its monsters and a difficulty. When the party wins, the DM hands out treasure by hand, with nothing to say what a fight of
that challenge is worth. The books give a treasure for a fight's challenge band, and 5etools `loot.json` already holds every treasure table for both
editions (individual treasure and hoards by challenge band, gemstones, art objects, and the magic-item tables). The owner wants each encounter to carry
its reward: rolled from those tables, created together with the encounter, editable, and handed out at the fight's end.

## What Changes

- A new **encounter reward** of one of the books' two kinds: individual treasure (coins, by each monster's challenge rating) or a hoard (coins, valuables and
  magic items, by the leading monster's challenge rating). The DM picks; a new encounter starts with individual treasure.
- The reward **belongs to the encounter**. Building or saving an encounter also rolls a reward and shows it, editable; "No reward" is allowed. It is stored
  on the saved encounter and copied with it into a campaign.
- Magic items are rolled as **links to our `MagicItem` entities** of the right table and rarity; an item a table names that we do not have is listed by its
  printed name, never invented.
- The DM can **reroll** the whole reward (server dice) while it has not been given.
- **Once the fight has ended** as defeated, a reward card offers "Give to party": coins split across the heroes of that fight (editable) and each magic item to
  the hero the DM picks, all of it or nothing. The Encounters tab offers it too. Gemstones and art objects are listed for the DM to divide.
- **The give is recorded in the campaign's story**, so who got what from where is never lost. Each hero's reward coins become a new log entry, and each magic
  item a gift entry, every one naming the encounter it came from; a magic item given in roleplay (the existing "Give magic item") stays logged too. All of it
  files into the open session and shows in the session journal. (Fights already drop a combat breadcrumb and gifts already log; the gaps this fills are coins,
  not logged today, and the "from which encounter" provenance.)
- **A gift can be secret**: marked "Only for the DM and this hero", the item is hidden from everyone else until the DM or the hero's owner reveals it. This works for
  a gift in roleplay too.
- No table, price or amount is in code: the treasure tables are a list in the two Dungeon Master's Guide book files and reach Postgres through "Rebuild rule
  tables", like the item weights and starting equipment.

## Capabilities

### New Capabilities

- `encounter-rewards`: the reward on an encounter — what it contains, where its numbers come from, how it is rolled, edited, stored and rerolled, and how it
  is given after the fight.

### Modified Capabilities

- `campaign-encounters`: a campaign's encounter copy carries its reward; removing the copy removes the reward, and a reward is given once.
- `scratch-surface`: building or saving a scratch/saved encounter also rolls and keeps its reward.
- `magic-item-gift`: a gift can be secret and revealed later.
- `campaign-log-history`: reward coins given to a hero are logged (new), and a magic-item gift records which encounter it came from; both file into the open
  session and show in the session journal.

## Impact

A list `treasureTables` in `dmg14.json` and `dmg24.json` with its table and "Rebuild rule tables"; a migration with the reward columns and two checked
functions; the Encounter builder, the Encounters tab and the Fight area; a new `Reward` log kind and an encounter name on the gift log. No change to the
chat or to search.
