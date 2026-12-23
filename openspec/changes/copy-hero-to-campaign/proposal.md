# Proposal

## Why

A hero is in one campaign only. A player who wants to play the same character in a second campaign has to export the file, import it and move the new
hero in, and gets the used-up hit points and slots of the first campaign with it.

## What Changes

- **"Copy to campaign" on the hero page**, for the hero's owner: pick the campaign, a saved version (the newest is preselected) and a name.
- **The copy starts fresh**: full hit points, all slots and Hit Dice, no exhaustion. It is the character, not its current state.
- The original hero is not changed, and the two heroes have nothing to do with each other afterwards.

Out of scope: copying another member's hero, changing the edition, keeping two copies in step.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `practice-heroes`: a hero can be copied into a campaign.

## Impact

- `HeroRepository.CopyToCampaignAsync`, the hero page and its model. No migration: row-level security already lets a member add an own hero.
