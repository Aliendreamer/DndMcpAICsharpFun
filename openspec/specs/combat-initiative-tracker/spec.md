# combat-initiative-tracker Specification

## Purpose
Fights in a campaign: fighters, initiative, turns, conditions and the end review.

## Requirements

### Requirement: Persisted combat and combatant model

The system SHALL persist combats in two relational tables. A `Combat` SHALL carry a `CampaignId`, a
`UserId`, a `Name`, an `Edition` (`Y2014` or `Y2024`), a `Status` (`Active` or `Ended`), a `Round`
(starting at 1), a `CurrentTurnIndex`, a `CreatedAt`, and a nullable `EndedAt`. A `Combatant` SHALL
carry a foreign key to its `Combat`, a nullable `HeroId` (set when drafted from a party hero), a
`Name`, an `IsPlayer` flag, a nullable `InitiativeRoll`, an `InitiativeModifier`, a `MaxHp`, a
`CurrentHp`, a nullable `Ac`, a set of conditions serialized as JSON, and an `AddedOrder` insertion
sequence. Deleting a `Combat` SHALL cascade-delete its combatants; deleting a `Campaign` SHALL
cascade-delete its combats. The schema SHALL be created by an additive EF migration applied at
startup.

#### Scenario: A combat with combatants round-trips through storage

- **WHEN** a combat is started and combatants are added, then the combat is read back
- **THEN** the combat and all its combatants SHALL be returned with their persisted fields intact

#### Scenario: Deleting a combat removes its combatants

- **WHEN** a combat is deleted
- **THEN** all of its combatants SHALL be removed and none SHALL remain orphaned

#### Scenario: Deleting a campaign removes its combats

- **WHEN** a campaign with combats is deleted
- **THEN** all of that campaign's combats and their combatants SHALL be removed

### Requirement: Combat persistence is ownership-scoped

The `CombatRepository` SHALL scope every read and command by `CampaignId` and the caller's campaign role
(`CampaignAccess`, enforced again by row-level security), and combat-targeted commands additionally by the combat
`Id`. Reads SHALL return a campaign's combats only to its Owner, its Co-DMs and admins. `StartAsync`,
`AddCombatantAsync` and `EndAsync` SHALL affect a combat only when the caller is the campaign's Owner or a
Co-DM, the combat belongs to the given campaign and the campaign is not archived; otherwise no row SHALL change and its
contents SHALL NOT be returned or modified. The repository no longer has `UpdateCombatantAsync`, `RemoveCombatantAsync` or
`AdvanceTurnAsync`: while a fight runs, every change to HP, initiative, conditions, order, removal and turn goes through the
fight actor of `live-fight-view` (checked by `FightService` against the caller's campaign role) and reaches the tables
through the actor's background sync (`SyncFightAsync`). Players and viewers SHALL reach a running fight only through the
masked view and the player actions of `live-fight-view`; the fight tables SHALL stay closed to them.

#### Scenario: Only the caller's combats are returned

- **WHEN** `GetByIdAsync(combatId, campaignId, userId)` or `GetHistoryAsync(campaignId, userId)` is called
- **THEN** it SHALL return that campaign's combats when the caller is its Owner or a Co-DM, and none otherwise

#### Scenario: Another user's combat cannot be mutated

- **WHEN** any command is called by a user who is not the campaign's Owner or a Co-DM, or against a combat of another campaign
- **THEN** no row SHALL be changed and the combat SHALL remain unchanged

### Requirement: At most one active combat per campaign

The system SHALL allow at most one combat with `Status` `Active` per campaign at a time.
`StartAsync` SHALL create a new active combat only when the campaign has no active combat; otherwise
it SHALL reject the request and SHALL NOT create a second active combat.

#### Scenario: Starting a combat when none is active

- **WHEN** `StartAsync` is called for a campaign with no active combat
- **THEN** a new `Active` combat SHALL be created with `Round` 1

#### Scenario: Starting a second combat is rejected

- **WHEN** `StartAsync` is called for a campaign that already has an active combat
- **THEN** the request SHALL be rejected and no second active combat SHALL be created

### Requirement: Ended combats are retained as history

When a combat ends, its record and combatants SHALL be retained. `GetHistoryAsync` SHALL return the
campaign's ended combats newest-first. The active combat (if any) SHALL be excluded from the history
listing.

#### Scenario: Ended combats are listed newest-first

- **WHEN** two combats have been ended and `GetHistoryAsync(campaignId, userId)` is called
- **THEN** it SHALL return both ended combats ordered by end time, newest first

### Requirement: Combatant drafting from party, encounter, and manual sources

`CombatService` SHALL draft combatants into a combat from three sources. From the campaign's party
heroes it SHALL create player combatants with `IsPlayer` true, `HeroId` set, and `Name`, `MaxHp`,
`CurrentHp`, and `Ac` taken from each hero's latest snapshot sheet, leaving `InitiativeRoll` unset.
From a built encounter's monsters it SHALL create monster combatants with `IsPlayer` false,
`InitiativeRoll` auto-rolled, and `MaxHp`/`CurrentHp` set to the **average** of the monster's stat block, or to 0
(DM-editable) when it has none. Monster hit points SHALL NOT be rolled. It SHALL also support
manual add of a single combatant that is either player-style (initiative entered manually) or
monster-style (initiative auto-rolled).

#### Scenario: Drafting the party links heroes and leaves initiative unset

- **WHEN** the party is drafted into a combat
- **THEN** each party hero SHALL become a player combatant with its `HeroId`, HP, and AC from the latest sheet, and its `InitiativeRoll` SHALL be unset

#### Scenario: Drafting encounter monsters auto-rolls initiative

- **WHEN** monsters from a built encounter are drafted into a combat
- **THEN** each monster SHALL become a combatant with `IsPlayer` false and an `InitiativeRoll` produced by the dice roller

#### Scenario: Drafting a monster uses the book-average HP

- **WHEN** a monster with an average HP in its stat block is drafted
- **THEN** its `MaxHp` and `CurrentHp` SHALL be set to that average

### Requirement: Initiative ordering and turn advancement

The combat SHALL order combatants by `InitiativeRoll` descending, then `InitiativeModifier`
descending, then player-before-monster, then `AddedOrder` ascending; combatants without an
`InitiativeRoll` SHALL sort last. Monster initiative SHALL be auto-rolled as `d20 + InitiativeModifier`
using the injected `IRandomSource`, with `InitiativeModifier` defaulting to 0 and remaining
DM-editable. The current turn SHALL be tracked by combatant identity (`CurrentTurnCombatantId`, null
before the first advance meaning the top of the order is current). Advancing the turn SHALL move the
current turn to the next combatant in order, wrapping to the first and incrementing `Round` when it
passes the end. Advancing, ending a player's turn and removing the current combatant SHALL pass over
monsters at 0 HP (with a maximum HP above 0); a player at 0 HP SHALL keep their turn, and when no
combatant takes a turn the marker SHALL move one place. When advancing rolls the round over (increments `Round`), every combatant's timed
conditions SHALL decrement by 1 and any that reach 0 SHALL be removed; indefinite conditions SHALL NOT
change. Removing the combatant whose turn it currently is SHALL re-anchor the current turn to the next
combatant in order (wrapping to the first if it was last, which starts a new round exactly as advancing
does, and clearing the current turn when it was the last remaining combatant), so the turn marker never points at a removed combatant. The DM SHALL be
able to manually reorder combatants the sort treats as tied — those equal on `InitiativeRoll`,
`InitiativeModifier`, and side (player-before-monster) — by swapping their `AddedOrder`; such a reorder
SHALL NOT change the relative order of combatants the sort can already distinguish, SHALL be a no-op
when the combatant has no tied neighbor in the requested direction, and SHALL NOT change the current
turn.

#### Scenario: Advancing past the last combatant wraps and bumps the round

- **WHEN** the turn is advanced while the current turn is on the last combatant in order
- **THEN** the current turn SHALL wrap to the first combatant and `Round` SHALL increment by 1

#### Scenario: A dead monster gets no turn

- **WHEN** the turn is advanced and the next combatant in order is a monster at 0 HP
- **THEN** the current turn SHALL move to the first combatant after it that is not a monster at 0 HP, and passing the end of the order on the way SHALL increment `Round` by 1

#### Scenario: A player at 0 HP keeps their turn

- **WHEN** the turn is advanced and the next combatant in order is a player at 0 HP
- **THEN** the current turn SHALL be that player's

#### Scenario: Monster initiative is auto-rolled over the injected RNG

- **WHEN** a monster combatant is drafted with a seeded `IRandomSource`
- **THEN** its `InitiativeRoll` SHALL equal the seeded `d20 + InitiativeModifier` result deterministically

#### Scenario: Removing the current combatant moves the turn to the next in order

- **WHEN** the combatant whose turn it currently is is removed while one after it in order takes a turn
- **THEN** the current turn SHALL become the next combatant in order (not the top), and `Round` SHALL NOT change

#### Scenario: Removing the current combatant at the end of the order starts a new round

- **WHEN** the combatant whose turn it currently is is removed and nobody after it in order takes a turn
- **THEN** the current turn SHALL go to the first combatant who takes one, `Round` SHALL increment by 1, and the timed conditions of the others SHALL tick once

#### Scenario: Removing the last remaining combatant clears the current turn

- **WHEN** the only remaining combatant (the current one) is removed
- **THEN** the current turn SHALL be cleared (no combatant is current)

#### Scenario: A round rollover ticks and expires timed conditions

- **WHEN** advancing rolls the round over and combatants hold timed conditions
- **THEN** each timed condition's rounds-remaining SHALL decrement by 1, any reaching 0 SHALL be removed, and indefinite conditions SHALL be unchanged

#### Scenario: Advancing within a round does not tick conditions

- **WHEN** the turn advances without rolling the round over
- **THEN** no condition's rounds-remaining SHALL change

#### Scenario: Reordering swaps two tied combatants

- **WHEN** the DM moves one of two combatants that are tied (equal initiative roll, modifier, and side) toward the other
- **THEN** the two SHALL swap places in the order, and the current turn SHALL be unchanged

#### Scenario: Reordering against a non-tied neighbor is a no-op

- **WHEN** the DM moves a combatant toward a neighbor that the sort can already distinguish (e.g. a different initiative roll)
- **THEN** the order SHALL be unchanged

### Requirement: Combatants carry a multi-select set of D&D conditions

A combatant SHALL be able to hold zero or more conditions drawn from a fixed enum of the 15 standard
D&D conditions (Blinded, Charmed, Deafened, Frightened, Grappled, Incapacitated, Invisible,
Paralyzed, Petrified, Poisoned, Prone, Restrained, Stunned, Unconscious, Exhaustion). The condition
set SHALL be edition-independent and SHALL persist as part of the combatant record. Each held
condition SHALL optionally carry a rounds-remaining count; a condition with no count SHALL be
indefinite (persisting until removed). Durations SHALL be per-condition and per-combatant — each held
condition on each combatant carries its own independent count.

#### Scenario: A combatant's conditions round-trip through storage

- **WHEN** a combatant is saved with two conditions set and then read back
- **THEN** both conditions SHALL be present and no others

#### Scenario: A timed condition round-trips with its rounds-remaining

- **WHEN** a combatant is saved with one condition timed (a rounds-remaining count) and one indefinite
- **THEN** on read-back the timed condition SHALL carry its count and the indefinite condition SHALL carry none

#### Scenario: Older records without durations read as indefinite

- **WHEN** a combatant record stored in the previous conditions format (no durations) is read back
- **THEN** its conditions SHALL be present as indefinite (no rounds-remaining), unchanged in membership

### Requirement: Per-campaign play page hosts the table-play tools

The system SHALL provide an authorized play page at `/campaigns/{id}/table` that resolves the
signed-in user from the `NameIdentifier` claim, gates access by the caller's campaign role (redirecting when
the caller cannot see the campaign), and hosts the dice roller, campaign log, and the
initiative tracker together for the Owner and Co-DMs. A Player SHALL see the players' fight
view, the dice roller and the campaign log; a Viewer SHALL see the players' fight view and the campaign log. The campaign detail page SHALL link to it and SHALL NOT embed those
table-play tools itself.

#### Scenario: The owner reaches the play page

- **WHEN** the campaign owner or a Co-DM navigates to `/campaigns/{id}/table`
- **THEN** the page SHALL render the dice roller, campaign log, and initiative tracker

#### Scenario: A non-owner is redirected

- **WHEN** a user who cannot see the campaign (not a member of a private campaign) navigates to its play page
- **THEN** access SHALL be denied by redirect and no combat data SHALL be shown

### Requirement: Active combat rehydrates after reload

Because combat state is persisted, the initiative tracker SHALL rehydrate the campaign's active
combat from storage on load, so a page reload or a dropped Blazor circuit SHALL NOT lose an
in-progress fight. Rendering of combatant data SHALL be null-safe and SHALL NOT throw out of the
Blazor render loop on partial or empty data.

#### Scenario: Reloading restores the in-progress combat

- **WHEN** the play page is reloaded while a combat is active
- **THEN** the initiative tracker SHALL show the same combatants, round, and current turn from storage

### Requirement: Party and monsters join cleanly

Adding the party SHALL add the heroes in the open session, or all heroes of the campaign without one, and SHALL skip heroes already in the fight. A hero
who comes into the session while a fight runs SHALL be added to it without a press by the DM. Monsters sharing a name SHALL be numbered, continuing after
copies already in the fight, and SHALL carry their stat block's armor class when it has one.

#### Scenario: Party added twice

- **WHEN** the party is added to a fight twice
- **THEN** each hero is in the fight once

#### Scenario: Copies are numbered

- **WHEN** one Ogre and two Goblins join a fight, and later one more Goblin joins
- **THEN** they are named Ogre, Goblin 1, Goblin 2 and Goblin 3

#### Scenario: Late arrival

- **WHEN** a player joins the session during a fight
- **THEN** their hero is in the fight with its current hit points, and its initiative is still to be entered

#### Scenario: Joining twice

- **WHEN** a player whose hero is fighting says "Not today" and joins again
- **THEN** the hero is in the fight once

### Requirement: The DM's end-of-fight HP is saved on every hero in the fight

Ending a fight SHALL save the HP the Owner or Co-DM approved onto every hero in it, other players' heroes included. The
save SHALL go through the database function `app_save_fight_hp`, which SHALL refuse callers other than the campaign's
Owner or Co-DM, ended fights, archived campaigns and heroes no longer in the campaign, and SHALL change only the hero's
current hit points and temporary hit points, and SHALL mark a hero saved with 0 hit points dead (see `active-hero`)
unless it is stable (see `death-saves`). A hero whose HP could not be saved SHALL be named on the page.

#### Scenario: The DM ends a fight with another player's hero in it

- **WHEN** the Owner or a Co-DM approves 3 HP for a player's hero and ends the fight
- **THEN** the hero SHALL have 3 current hit points and be otherwise unchanged

#### Scenario: Others cannot set a hero's fight HP

- **WHEN** a Player, a Viewer or a non-member calls the save for a combatant
- **THEN** it SHALL be refused and nothing SHALL change

#### Scenario: A hero ends the fight at 0

- **WHEN** the DM approves 0 HP for a player's hero and ends the fight
- **THEN** the hero SHALL be dead, and its player can add a new hero

#### Scenario: A stable hero ends the fight at 0

- **WHEN** the DM approves 0 HP for a hero with three death save successes
- **THEN** the hero SHALL be alive with 0 current hit points

### Requirement: The DM approves the hit points at the end of a fight

Ending a combat SHALL open a review of each hero's hit points, editable by the DM, and SHALL write nothing until the DM approves. Approval SHALL set the
current hit points of each hero in the fight, SHALL NOT add a `HeroSnapshot`, and SHALL mark the combat `Ended`. The review SHALL say of
each hero at 0 hit points that it will be marked dead, or that it is stable and stays alive, and SHALL follow the number the DM types. Without a hero in the fight, the review
SHALL only ask whether to end it. It SHALL offer the conditions left on each hero to keep or clear (see `hero-conditions`).

#### Scenario: Ending a fight without heroes

- **WHEN** the DM presses "End fight" and no combatant has a `HeroId`
- **THEN** the page SHALL ask "End this fight?" with "End fight" and "Cancel", and show no HP review

#### Scenario: Approving saves the hit points

- **WHEN** the DM approves the end-combat review
- **THEN** each hero in the fight SHALL have the approved hit points, no hero SHALL have a new version, and the combat SHALL be `Ended`

#### Scenario: Cancelling writes nothing and keeps the combat active

- **WHEN** the DM cancels the end-combat review
- **THEN** no hero SHALL be changed and the combat SHALL remain `Active`

#### Scenario: A player combatant without a linked hero does not write back

- **WHEN** the end-combat review is approved and a player combatant has no `HeroId`
- **THEN** nothing SHALL be saved for that combatant

#### Scenario: The party won with one hero down

- **WHEN** the review shows a hero at 0 hit points and the DM types 1
- **THEN** the note that the hero will be marked dead goes away, and after the approval the hero is alive with 1 hit point
