# A session from its story

## Why

An evening played away from the app is lost to the campaign's journal unless the DM makes the session and types every
history entry, note and roll by hand. The DM should paste one text and get the session from it (roadmap 50, part 1).

## What Changes

- **"+ From a story"** on the Sessions tab, for the Owner and Co-DMs: paste a text with tags, see what will be made, save.
- **Tags read by plain code:** `#session`, `#with`, `#history`, `#note`, `#roll`. No model.
- **A preview** lists every part of the text as ready, asking for a correction, or not saved yet. Nothing is guessed or
  dropped silently.
- **All or nothing:** one save makes the session and everything in it, or nothing.
- **Who was there** can be stored for a past session (today only the open session can).
- **A badge "From a story"** on a session made this way and on each typed-in roll, seen by everyone who can open the campaign.
- **The same text twice** is refused unless the DM ticks "again".

Not in this part (see design, "Later"): hit points, spells, uses, experience, treasure and the party stash, fights and
rounds, and a story without tags.

## Capabilities

### New Capabilities

- `session-from-story`: making a session from a pasted text, and marking what came from one.

### Modified Capabilities

None.

## Impact

- **Database:** one migration: a mark on sessions, the list of pasted texts, one checked function for who was there.
- **Code:** `Features/Campaigns/Stories` (new), the Sessions tab and journal, the campaign log and the dice history.
- **No change** to HTTP endpoints, the chat, the books or the graphics card.
