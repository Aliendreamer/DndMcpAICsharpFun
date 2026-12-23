# Proposal

## Why

The app has no short or long rest. After a fight the player has to work out by hand what comes back, and the two editions differ. Second of four changes;
needs `hero-current-state`.

## What Changes

- **Short rest** on the hero page: roll Hit Dice one at a time, then finish. Warlock slots come back.
- **Long rest**: hit points, spell slots, Hit Dice and one level of exhaustion come back, by the rules of the hero's edition.
- **The page shows what will come back before anything changes.**
- **A party rest**: the Owner or a Co-DM calls it for the heroes they tick. Each player rolls their own Hit Dice.
- **In the journal**: a rest in a campaign is an entry in the open session.

Out of scope: features such as Rage or Arcane Recovery (`hero-feature-uses`), the Game table (`rests-at-the-table`), house rules such as gritty realism,
a game clock.

## Capabilities

### New Capabilities

- `hero-rests`: short and long rests for one hero or the party, in both editions.

### Modified Capabilities

- `campaign-sessions`: rests are in the journal.

## Impact

- New: `RestRules` (pure), `RestService`, an open short rest per hero, the log kind `Rest`, the rest dialog, "Party rest" on the campaign page.
- Changed: the "Now" panel, the campaign page, the journal and the log texts.
