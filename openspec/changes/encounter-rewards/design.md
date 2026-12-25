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
| Coins per band | the band's dice (e.g. `2d6 × 10` gp); an individual table has its own |
| Gems / art per band | a count-dice and a gp tier, with a name list to pick from |
| Magic items per band | how many from which table, by a d100 row in `hoard` |
| The rolled item itself | the table's entries resolve to a `MagicItem` entity by name and edition; an entry we do not hold is kept as a name |
| Coins on a hero | `HeroStates`, `HeroStep.AddCoins` |
| Giving a magic item | `app_hero_give` / `HeroGiftRepository`, already role- and fight-checked |

## Approaches

Considered three places for the reward to live:

1. **Rolled fresh at the fight's end only.** Simplest, but the DM cannot see or plan the reward while building, and a reroll before the fight is impossible.
   Rejected: the owner wants the reward created with the encounter.
2. **Reward on the encounter, rolled at creation, given once the fight has ended.** The reward is part of the encounter data, editable while building, and
   copied into the campaign with the encounter. Chosen — it matches the owner's "each encounter has its reward".
3. **A separate reward library, linked to encounters.** More moving parts, another owner-only store and its RLS, with no gain over (2). Rejected as
   over-built.

## Decisions

Corrected on 2026-12-25 after checking the first version against the code and both Dungeon Master's Guides.

1. **Two kinds of reward, as in the books.** *Individual treasure* is what each monster carries: coins only, by that monster's own challenge rating, rolled once
   per monster line and multiplied by its count. A *hoard* has coins, valuables and magic items, by the challenge rating of the monster that leads (the
   highest one). The DM picks the kind; a new encounter starts with individual treasure, because the 2024 book aims at about one hoard per session. The
   party's level is never used.
2. **The tables are a list `treasureTables` in `books/canonical/dmg14.json` and `dmg24.json`**, like `magicItemGuide`, and reach Postgres through "Rebuild rule
   tables". A script gathers them once from `5etools/loot.json` and they are checked against the printed text. The app never reads `loot.json`. The dragon
   hoards of Fizban's are left out.
3. **2024 hoards name no table**: each item's rarity is rolled by the hoard's band, then the item from a theme (Arcana, Armaments, Implements, Relics). The DM
   may pick the theme; "Any" rolls one evenly for each item. 2024 hoards have no separate gemstones or art objects.
4. **A row of an item table gives one name or several of which one is picked** (a name is repeated when the book gives it more faces of the die). (Owner,
   2026-12-25) The name "Give magic item" uses comes first ("+1 leather armor" is our "Leather +1"), else the item is given under its printed name; the app may
   then not know its weight or bonuses. "+N Weapon" and "+N Armor" are open: the DM picks the exact item before giving.
5. **Pure rules** (`TreasureRules`); the server rolls.
6. **Storage.** `Reward` (jsonb) on both tables. Null means never made (rows from before this change: the page offers to roll one), an empty reward means "No
   reward". The page's draft carries the reward the DM saw, so saving never rolls again. The campaign's copy also has `RewardGivenAt`.
7. **The campaign's copy stays closed to direct updates** (its update policy is system only). Its reward is changed by one checked `SECURITY DEFINER` function:
   Owner or Co-DM, live campaign, not given yet, and no fight of this encounter running.
8. **Given after the fight has ended, never in the end review**: until the fight is over its heroes are locked. When a fight ended with "Defeated" and the
   encounter has a reward that was not given, the Fight area shows a reward card. The campaign's Encounters tab offers the same card, so closing the page
   loses nothing. Both ask the database, so it makes no difference which DM ended the fight or whether the page was reloaded.
9. **A give is all or nothing**, in one transaction: mark it given, add the coins, add the items, write the log. Any refusal (a dead hero, a hero in a new
   fight, a sheet that can't be read or that changed) undoes everything and names the hero. Two DMs pressing at once give once.
10. **Who gets what.** Offered are the heroes of that fight who are active now. Each kind of coin is split evenly, and left-over pieces go one each to the
    first heroes; the DM can change the numbers, and what is handed out can't exceed the reward. Items left without a hero are named in the log as not
    handed out. Gemstones and art objects are listed with their worth and not moved.
11. **The story.** One new `Reward` log entry names the encounter, each hero's coins and the valuables; each item is a `Gift` entry that names the encounter
    (none for a gift in roleplay). The session trigger files them. Every reader of the log sees what a hero received, players too; the hero's purse and
    total stay hidden as before.
12. **Secret gifts.** (Owner, 2026-12-25: players see what each hero received, "but we can explicitly hide item only for dm and hero".) The equipment line and the
    gift's log entry carry the mark. A hidden log entry is read today by the DMs only, so a secret gift also names the hero whose owner may read it, checked by
    row-level security. A secret item never joins an open line of the same name, and the saved version's name is neutral. The sheet is filtered in one
    place before another person's page gets it, like the coins; the database itself still gives a whole sheet to everyone who may see the hero. A roll with a
    secret weapon doesn't name it. Numbers that follow from the item (armour class, a bonus on a roll) stay as they are: the
    DM is told so next to the tick box.
13. **A guide, not a gate**: no amount or rarity is refused.

## Risks

- A book row that names something we don't hold: a test lists every unmatched name, so a new gap is seen.
- Changing monsters after rolling leaves the old reward: the page says so and offers to roll again; it never replaces an edited reward by itself.
