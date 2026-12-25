# What the heroes got and spent, from a story

## Why

A pasted story makes the session, its history, notes and rolls (roadmap 50, part 1), but the hit points lost, the slots
spent, the experience and the treasure still have to be typed into every hero by hand. Treasure for the whole party has no
place at all.

## What Changes

- **Five more tags are saved:** `#hp`, `#spent`, `#use`, `#xp` and `#treasure`.
- **The preview shows each change of a hero** with the value before and after, and a tick to leave it out. The tick is off
  when the hero changed on or after the story's day.
- **A party stash**, one per campaign: coins and items that belong to nobody yet. Members read it; the Owner and Co-DMs put
  in, take out and hand out.
- **The log tells** experience, treasure and what happens to the stash.
- Still all or nothing: the session, its entries and every ticked change are saved together, or nothing is.

Not in this part: fights by round (part 3), charges of magic items, changes of heroes who are not active.

## Capabilities

### New Capabilities

- `story-hero-changes`: changing heroes from a pasted story.
- `party-stash`: coins and items that belong to the party.

### Modified Capabilities

None.

## Impact

- **Database:** one migration: two stash tables, one checked function that adds items and experience to a hero.
- **Code:** `Features/Campaigns/Stories`, `Features/Campaigns/Stash` (new), the Sessions and Party tabs, the campaign log.
- **No change** to HTTP endpoints, the chat, the books or the graphics card.
