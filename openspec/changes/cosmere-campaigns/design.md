# Design

## Context

Looked at on 2026-12-28.

- `Campaign.Edition` can't be empty and falls back to 2014. About 60 places in the code read a campaign's or a hero's edition, and four
  database functions compare them (`app_hero_change`, `app_hero_put_active`, `app_hero_usable`, `app_release_hero`).
- Members, sessions, history, notes, maps, the log, attendance and live updates never ask for the edition.
- A campaign's books are keys of `BookCatalog`, which holds D&D books only, and a Cosmere book must stay out of it.
- The Cosmere books have a world on their row (`CosmereWorld`), and Mistborn entries of one era only have that era (1 or 2) in their record.

## Decisions

### 1. One kind of campaign, with the game inside it

| Way | For | Against |
| --- | --- | --- |
| **One table, the game decides the rules (chosen)** | members, sessions, notes, maps and access rules are used as they are | every D&D place must ask for the game |
| A second kind of campaign with its own tables | D&D code is not touched | all of the shared parts, and their access rules, exist twice |
| Cosmere as a third "edition" | the smallest change | a Cosmere campaign passes as D&D wherever a place asks "2024 or not" |

The owner decided on 2026-12-26 for one app in which a campaign first chooses its game.

### 2. The rules are a union

`Campaign.Rules` is a `CampaignRules`, either `DndRules` (edition, books, Bastions, Encumbrance) or `CosmereRules` (world, era, books). It
is made from the row's columns.

- `Campaigns.Game` says which. Rows from before are `Dnd`.
- `Edition` may be empty in the database and in C#. The compiler then names every place that takes an edition for granted, since warnings
  are errors here. A place that falls back to 2014 by itself is what we must not have.
- A check in the database keeps the row whole: a D&D campaign has an edition and no world; a Cosmere campaign has a world and no
  edition, Bastions or Encumbrance.
- The game never changes: no repository method changes it, and a trigger refuses it.

### 3. World, era and books

- The worlds come from `CosmereWorlds.OfOne`, so a new world appears by itself.
- The era is asked only for a world whose books have eras. Which world has which eras is one small list beside `CosmereWorlds`; Mistborn
  has 1 and 2. It can be changed in the Settings tab, as can the world while no hero is in the campaign.
- The books are kept by their slug in a column of their own, `CosmereBooks`, checked against the registered Cosmere books. A new campaign
  starts with its world's handbook and world guide. Books of its world stand first, those of other worlds under "Other worlds".
- An adventure is offered to admins only, through `CosmereAdventures.VisibleTo`. When someone who may not see it opens the settings, the
  page shows no trace of it, and a save keeps it: the save carries what was ticked and unticked, not the whole list.

### 4. What is D&D only is refused in the database

Encounter copies, Bastion links, fights and today's heroes can't enter a Cosmere campaign. One trigger function, `app_dnd_campaign_only`,
stands on these tables and refuses with a constraint name that the writes turn into a sentence. The pages don't offer these things in the
first place. A2 and A4 replace the parts that then exist for Cosmere too.

### 5. The pages

- "D&D Campaigns" stays at `/campaigns`; "Cosmere Campaigns" is at `/cosmere/campaigns`, with everything below it. Both are the same
  page components, which take the game from the address. A campaign opened under the other game's address goes to its own, so the menu
  always marks the right entry, and no old link breaks.
- "+ New Campaign" makes a campaign of the page's game, with that game's fields. Lists, public campaigns and invites are the game's too.
- A Cosmere campaign's tabs: Party, Sessions, History, Notes, Maps, Players, Settings & books. No Encounters, no Bastions.
- The Game table of a Cosmere campaign has the map and the log. Fight, dice and hero come with A3 and A4.
- "+ From a story" stays, for history, notes and sessions. Tags that change heroes or fights are named in the preview as not possible here.
- What a game shows is decided in the pages' models (`CampaignDetailModel`, `CampaignTableModel`), beside what a role shows.

### 6. The chat and the tools

- D&D tools that take a campaign ask `McpEditionRules`, `ToolEditions` and the encounter, lore and session services. For a Cosmere
  campaign each of them answers "This is a Cosmere campaign; ask in the Cosmere tab."

## Risks

- **A D&D place that forgets the game.** The empty edition makes it an error when compiling; the trigger stops it at the latest.
- **Existing campaigns.** The migration only adds columns and sets `Dnd`. The database is backed up first, and a test runs the migration
  over a campaign with heroes, a fight and a Bastion.
