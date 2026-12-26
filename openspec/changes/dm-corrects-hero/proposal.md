# The DM corrects a hero

## Why

Mistakes happen at the table: a wrong item, a wrong score, hit points typed on the wrong hero. Today only the player can put the sheet of a hero right. Only a
Co-DM can edit a hero that is not theirs, and only the Owner's, and nobody sees that it happened.

Owner, 2026-12-23: "dm should have right to edit hero if we mistakenly change health or items, but we will write as event in the history of the campaign";
the whole sheet, "as errors happen"; an event "only on manual corrections and they will be possible just outside of session". Owner, 2026-12-25: "51 ok".
Owner, 2026-12-26: go, with secret items kept out of what everyone reads.

## What Changes

- The Owner and Co-DMs get **Correct hero** on the page of every hero of their campaign that is not their own. It opens the normal editor for the whole sheet,
  with current and temporary hit points and an optional reason.
- Saving writes an automatic entry in the campaign's History: which hero, each value before and after, the reason, and who did it. Nobody edits or deletes it.
- What a correction does to a secret item goes in a second entry that only the hero's owner, the Owner and Co-DMs and admins read.
- Corrections are possible only while no session is open and no fight runs. An open session is named, with a button to end it.
- A Co-DM's silent "Edit" on the Owner's hero becomes a correction as well.
- Not changed: the player's own edits, and the "Now" panel (damage, healing, slots), which stays normal play and writes no entry.

## Capabilities

### New Capabilities

- `hero-corrections`: who may correct a hero, when, and what is written.

### Modified Capabilities

- `campaign-history`: automatic entries beside the DM-written ones; they can't be changed.

## Impact

- Database: a kind, a hero and a secret mark on `CampaignHistoryEntries`, one function that checks the caller and saves version, hit points and entry together.
- `HeroRepository`, the hero page's model and page, the History tab, the session journal (reads entries), the help page, CLAUDE.md.
- No chat tool, no endpoint, no graphics card.
