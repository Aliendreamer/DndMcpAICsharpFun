# Proposal

## Why

Rage, Second Wind, Ki, Channel Divinity and most subclass features can be used a few times and come back on a rest. The app shows them as text only, so
the player keeps count on paper and a rest can't give them back. Third of four changes; needs `hero-current-state` and `hero-rests`.

## What Changes

- **The book files get a new field**: how often a feature can be used and what a short and a long rest give back, for both Player's Handbooks.
- **Counters on the hero page** for every such feature the hero has, with the right maximum for its level.
- **Rests give them back**, and features that change a rest work: Font of Inspiration, Arcane Recovery, Sorcerous Restoration, Song of Rest.
- **Own counters**: a player can add one by hand, for a homebrew feature or one the app doesn't know.
- **Where the books give no clear number, the page says so.** Nothing is guessed.

Out of scope: charges of magic items, the subclasses of Xanathar's, Tasha's and other books (the same field, filled later), what the chat says about a
hero, using a feature's effect.

## Capabilities

### New Capabilities

- `hero-feature-uses`: counters for limited features and how they come back.

## Impact

- New: the field `uses` on Class, Subclass, Race, Subrace and Feat entries and its schema; a collecting tool; table `HeroFeatureUses`; the counters.
- Changed: `phb14.json` and `phb24.json` (additions only), `RestRules`, the rest dialog, the "Now" panel, export and import.
- The books are embedded again only if the new field changes an entry's search text; it is planned not to, so no GPU run.
- README: credit for the Foundry data.
