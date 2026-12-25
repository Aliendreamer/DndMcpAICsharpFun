# campaign-log-history Specification

## Purpose
The campaign log: one timeline of rolls, encounters and fights, and who sees which entry.

## Requirements

### Requirement: Campaign log entry persisted as a unified timeline row

The system SHALL persist campaign log entries in a single table as `CampaignLogEntry` with a
`CampaignId`, a `UserId`, a `Kind` of `Roll`, `Encounter`, or `Combat`, an optional `Label`, a
`Hidden` flag, a `CreatedAt` timestamp, and a JSON payload. The roll payload SHALL capture the
expression, breakdown, total, dice, kept dice, and mode; the encounter payload SHALL capture the
difficulty, XP, party levels, monsters, and note; the combat payload SHALL capture the combat name,
edition, round count, and combatant summary. The schema SHALL be created by an EF migration applied
at startup.

#### Scenario: A roll entry round-trips through storage

- **WHEN** a roll is saved and then read back
- **THEN** its payload SHALL deserialize to the same expression, breakdown, total, and dice

#### Scenario: An encounter entry round-trips through storage

- **WHEN** an encounter is saved and then read back
- **THEN** its payload SHALL deserialize to the same difficulty, monsters, and XP

#### Scenario: A combat entry round-trips through storage

- **WHEN** a combat breadcrumb is saved and then read back
- **THEN** its payload SHALL deserialize to the same combat name, round count, and combatant summary

### Requirement: Campaign log is ownership-scoped

The `CampaignLogRepository` SHALL scope every read and command by `CampaignId` and the caller's campaign role
(`CampaignAccess`, enforced again by row-level security). `GetByCampaignAsync` SHALL return the campaign's entries,
most recent first, to every reader of the campaign (Owner, Co-DM, Player, Viewer, admin), except that hidden entries
SHALL be returned only to the Owner, Co-DMs and admins. The Owner and Co-DMs MAY add any entry; a Player MAY add only
their own, never hidden, dice-roll entries; a Viewer SHALL add nothing. `RevealAsync` and `DeleteAsync` SHALL affect an
entry only when the caller is the campaign's Owner or a Co-DM and the entry belongs to the given campaign; otherwise no
row SHALL change and its contents SHALL NOT be returned or modified. Nothing SHALL change in an archived campaign.

#### Scenario: Only the caller's entries are returned

- **WHEN** `GetByCampaignAsync(campaignId, userId)` is called by a member who is not Owner or Co-DM
- **THEN** it SHALL return only that campaign's entries that are not hidden, ordered newest-first, and none from other campaigns

#### Scenario: Another user's entry cannot be revealed or deleted

- **WHEN** `RevealAsync` or `DeleteAsync` is called by a user who is not the campaign's Owner or a Co-DM
- **THEN** no row SHALL be changed and the entry SHALL remain unchanged

### Requirement: Every dice roll is auto-logged with its label

Every roll made in the Game table's dice box SHALL be persisted as one `Roll` log entry of that campaign, saved
revealed, recording who rolled, what it was for (its label), the dice, the bonus and the final result. A reroll SHALL
replace the entry's result and mark it rerolled; it SHALL NOT add an entry, and earlier results SHALL NOT be kept. No
roll SHALL be silently dropped from the log.

#### Scenario: Rolling persists a labelled roll entry

- **WHEN** a player rolls Deception in the dice box
- **THEN** a `Roll` entry SHALL be persisted for that campaign with the label "Deception" and the roll's result, and
  SHALL be visible in the campaign log

#### Scenario: Rolls are logged even without a label

- **WHEN** a player makes a free roll with no purpose
- **THEN** a `Roll` entry SHALL still be persisted, labelled as a free roll

#### Scenario: A reroll keeps one entry

- **WHEN** a roll is rerolled twice
- **THEN** the log holds one entry for it with the last result and the rerolled mark

### Requirement: Encounters are saved to the log explicitly, optionally hidden

The system SHALL provide a **play (table) page** panel to build an encounter (difficulty, edition,
optional theme; party from the campaign's heroes) and SHALL persist an `Encounter` log entry only on
an explicit save action. The save SHALL allow marking the entry hidden and adding a label. A built
encounter SHALL NOT be persisted until the user saves it.

#### Scenario: Building does not persist; saving does

- **WHEN** the user builds an encounter but does not click save
- **THEN** no `Encounter` entry SHALL be persisted

#### Scenario: Saving a hidden encounter

- **WHEN** the user builds an encounter and saves it with the hidden option set
- **THEN** an `Encounter` entry SHALL be persisted with `Hidden` true and its assessed difficulty + monsters in the payload

### Requirement: Campaign timeline shows entries with hidden/reveal

The campaign **play (table) page** SHALL show the campaign log newest-first, rendering roll entries
(label, breakdown, total), encounter entries (label, difficulty, monsters), and combat entries
(label, combat name, round count). It SHALL show the newest 50 entries the reader may see, with "Show older" for the next 50. Hidden entries SHALL be shown to the Owner and Co-DMs with a hidden indicator
and a reveal action that clears the hidden flag. The Owner and Co-DMs SHALL be able to delete an entry after confirming; Players and
Viewers SHALL see no reveal or delete actions.

#### Scenario: Revealing a hidden entry clears its hidden flag

- **WHEN** the Owner or a Co-DM clicks reveal on a hidden entry
- **THEN** the entry's `Hidden` flag SHALL become false and it SHALL render as a normal (non-hidden) entry

#### Scenario: Deleting an entry removes it from the log

- **WHEN** the Owner or a Co-DM deletes an entry and confirms
- **THEN** it SHALL no longer appear in the campaign log

#### Scenario: Older entries on request

- **WHEN** a campaign has 120 entries and the reader presses "Show older" once
- **THEN** the 100 newest are shown, and a live update keeps showing that many

### Requirement: Ending a combat drops a combat breadcrumb entry

When a combat is ended, the system SHALL persist a `Combat`-kind `CampaignLogEntry` for that campaign
summarizing the fight (combat name, round count, combatant summary), so the timeline records that the
fight happened. The breadcrumb SHALL be saved revealed (not hidden) and SHALL be ownership-scoped like
every other log entry. Because every member can read it, the combatant summary SHALL use the names for players, SHALL
leave out fighters still hidden, and SHALL hold no monster HP.

#### Scenario: Ending a combat records a breadcrumb

- **WHEN** a combat is ended for a campaign
- **THEN** a `Combat` log entry SHALL be persisted for that campaign and SHALL appear in the campaign log

#### Scenario: A fight with secrets ends

- **WHEN** a fight ends with a renamed monster and a fighter that was never revealed
- **THEN** the entry holds the name for players, no monster HP, and neither the hidden fighter nor a count including it

### Requirement: A built encounter joins the fight on request

Building an encounter on the Game table SHALL NOT change the fight. Its monsters SHALL join only when the user adds
them, once per build, starting a fight if none is running. The campaign's edition SHALL be used.

#### Scenario: Building twice

- **WHEN** an encounter is built twice during a fight and not added
- **THEN** the fight is unchanged

#### Scenario: No fight running

- **WHEN** a built encounter is added while no fight is running
- **THEN** a fight starts with those monsters, in the campaign's edition

### Requirement: Reward coins are logged

Coins given to a hero from an encounter reward SHALL be recorded as a campaign log entry (a `Reward` kind) naming the encounter, the hero and the amount.
The encounter is named as its newest ended fight was named, so a fight started hidden ("New fight") keeps the encounter's name out of the log and the journal;
the same holds for the magic-item gift entries of a reward.
Gemstones and art objects divided by the DM MAY be noted on the same entry. The entry SHALL file into the open session and show in the session journal.

#### Scenario: Coins logged

- **WHEN** 100 gp is given to Aria from "Goblin Ambush"
- **THEN** a Reward log entry records Aria, 100 gp and "Goblin Ambush", and it appears in the open session's journal

#### Scenario: A hidden encounter

- **WHEN** the reward of an encounter whose fight was started hidden is given
- **THEN** neither the Reward entry nor the gift entries hold the encounter's name

#### Scenario: Coins were never logged before

- **WHEN** a reward give adds coins to the party
- **THEN** each hero's coins are in the campaign log, where before this change coin changes left no log entry

### Requirement: A magic-item gift records its source

A magic-item gift entry SHALL record which encounter it came from when it is given as a reward, and no encounter when it is given in roleplay. The existing
gift log and its session-journal entry SHALL otherwise be unchanged.

#### Scenario: Reward gift

- **WHEN** a Cloak of Protection is given to Aria from "Goblin Ambush"
- **THEN** the gift entry names Aria, the Cloak and "Goblin Ambush"

#### Scenario: Roleplay gift

- **WHEN** a Cloak of Protection is given to Aria with no reward
- **THEN** the gift entry names Aria and the Cloak with no encounter

### Requirement: What heroes give each other is logged

Each finished gift between heroes SHALL write one log entry with the giving hero, the receiving hero, and the item with
its number or the coins. It SHALL be written together with the gift or not at all, belong to the open session if there is
one, and stay readable after a hero is renamed, leaves or is deleted. The entry of a secret item SHALL be read only by
the receiving hero's owner, the Owner, Co-DMs and admins until it is revealed.

#### Scenario: An open gift

- **WHEN** Mira gives Tom 3 potions of healing during a session
- **THEN** the log and the session's journal say that Mira gave Tom 3 potions of healing

#### Scenario: A secret gift

- **WHEN** a secret item is given
- **THEN** the other players' log shows nothing, not even that there is an entry
