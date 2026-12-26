# The campaign's days, and what a Bastion gives

## Why

Nothing in the app knows how much time passed in the game. A session has the date it was played, and each Bastion counts days
of its own, moved only by its turns. So nobody is told that a Bastion turn is due, and what a facility gives its hero for "7
days" is only text from the book (roadmap 67).

## What Changes

- **A campaign has a day**, "Day 12", in both editions. Only the Owner and Co-DMs move it.
- **The app suggests, the DM decides.** "End session" asks how many days passed, and after a long rest of the party the DM
  sees "+1 day". Nothing moves the day by itself.
- **A session knows its days**, and the journal shows "Days 12 to 15".
- **A Bastion turn is due** when its days have passed since the last one. The campaign and the Bastion's page say so.
- **The bonuses reach the hero.** A Charm, temporary hit points after a rest, advantage on saving throws, a trainer's
  benefit: the hero page lists what the hero has, from where, and how many days are left. The rest and the dice count them.

## Capabilities

### New Capabilities

- `campaign-days`: the day, who moves it, the suggestions, the days of a session.
- `bastion-bonuses`: what facilities give, when a hero gets it, how it is used and ends.

### Modified Capabilities

- `bastions`: a turn in a campaign follows the campaign's days.

## Non-goals

- What a Bastion event changes (lost hirelings, treasure) stays text for the DM.
- A calendar with months and holidays, the time of day, and days in a pasted story.
- Downtime outside a Bastion, and items that recharge "at dawn": they come back with a long rest, as today.

## Impact

- **Database:** one migration: columns on `Campaigns`, `CampaignSessions`, `Bastions` and `HeroStates`, a log kind, checked
  functions for the day.
- **Books:** a new list `bastionBonuses` in `dmg24.json`, loaded with "Rebuild rule tables".
- **Code:** `Features/Campaigns` (sessions, state, rests), `Features/Bastions`, `Features/Dice`, the hero page, the Game table.
- **No change** to endpoints, the chat or the graphics card.
