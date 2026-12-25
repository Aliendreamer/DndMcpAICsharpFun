# One active hero per player

## Why

A player can bring any number of heroes into a campaign, and all of them join fights, rests and sessions. At the owner's table a player plays one hero at a
time. A hero can also die, and the app has no way to say so: at 0 hit points it is just at 0.

Owner, 2026-12-25: "only 1 active char per campaing per player"; "allow dms to allow players to add character or change them or if 1 character died to add
new"; the rule holds for the DM too; "any dm or co dm … should be able to mark it live or not, as if died it can be resurected, if hero ends fight with 0 hp
we automatically make it dead"; changing during a session "yes but not in fight".

## What Changes

- A hero in a campaign is **active**, **former** or **dead**. Each person, the Owner and Co-DMs too, has at most one active hero in a campaign.
- Only active heroes take part: session, fight, party rest, table rolls, and what the app counts as the party.
- "+ Add hero" shows only while the person's place is free: they never had a hero there, or the last one died.
- "Change hero": the player picks another of their heroes or makes one, the DM allows or refuses. The Owner and Co-DMs change their own without asking.
- The Owner and Co-DMs mark a hero dead or alive, for example after a fall outside a fight. A fight that ends with a hero at 0 hit points marks it dead by itself.
- Dead and former heroes stay in the campaign, on the Party tab under "Former heroes", with sheet and versions.
- Outside a fight the DMs can mark a hero dead or alive at any point. In a running fight neither that nor a change of hero is possible; its end decides.

## Capabilities

### New Capabilities

- `active-hero`: the one active hero, asking for a change, dead and alive, former heroes.

### Modified Capabilities

- `campaign-members`: bringing a hero needs a free place; taking out the active hero does not free it.
- `session-attendance`: joining is with the active hero, not with a choice of several.
- `hero-rests`: a party rest offers active heroes; a dead hero can't rest.
- `combat-initiative-tracker`: the end review says who will be dead, and the end marks them.
- `campaign-encounters`: the party of a fight is active heroes only.
- `table-dice-box`: a player rolls for their active hero.
- `practice-heroes`: a copy goes only where the place is free.

## Impact

- Database: a status on `Heroes`, a table for the open requests, functions that check the caller, one unique index. Existing heroes become active; where a
  person has several in one campaign, the one saved last stays active and the others become former (today nobody has).
- Party tab, hero page, "+ Add hero", the copy form, the join bar, the fight's end review.
- Not part of this: death saves, conditions such as poisoned on the hero (roadmap 54), automatic history entries (roadmap 51).
