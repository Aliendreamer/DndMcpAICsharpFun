# Give items and coins to another hero

## Why

Heroes hand things to each other all the time: a potion, ten gold, a found sword. Today one player deletes the item by
hand and the other types it in. Nothing in the log tells it, and a secret item loses its mark on the way.

## What Changes

- **"Give to…" on the hero page**, on each line of the equipment and beside the coins: pick a hero, and for a line of
  more than one also how many.
- **Who may give:** a player from their own active hero to any other active hero of the campaign; the Owner and Co-DMs
  from any hero of the campaign to any active one. The other player is not asked first.
- **All or nothing:** the item or the coins leave one hero and reach the other in one step, with one log entry that says
  who gave what to whom.
- **A secret item stays secret:** afterwards its new owner and the DMs see it, and its log entry is as hidden as the item.
- **Not in a fight:** nothing is given while either hero is in a running fight.
- **Worn armour, a shield in use and an attuned item** must be taken off first, because the hero's numbers follow from them.

Not part of it: trading with a confirmation of both sides, a shared party purse (roadmap 50), giving to a monster or an
NPC, practice heroes, giving on the Game table during a fight.

## Capabilities

### New Capabilities

- `hero-hand-over`: giving an item or coins from one hero of a campaign to another.

### Modified Capabilities

- `campaign-log-history`: a new kind of entry for what heroes give each other.

## Impact

- **Database:** one migration with two checked functions, one for an item and one for coins. No new table.
- **Code:** `Features/Campaigns/Gifts` (repository and answers), the hero page model and page, the campaign log and the
  session journal.
- **No change** to HTTP endpoints, the chat, the books or the graphics card.
