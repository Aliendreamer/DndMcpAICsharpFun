# hero-corrections

## ADDED Requirements

### Requirement: The DMs correct the heroes of others

The Owner and Co-DMs of a live campaign SHALL be able to correct the whole sheet and the current and temporary hit points of every hero in the campaign that is
not their own. Nobody else SHALL be offered a correction, and the database SHALL refuse one.

#### Scenario: A wrong item

- **WHEN** the Owner corrects a player's hero by removing a Shield, and saves
- **THEN** the hero has a new version without it, and its armour class is worked out again

#### Scenario: Not a DM

- **WHEN** a Player, a Viewer or an admin who is not in the campaign tries to correct a hero, through a page or a direct call on the app's database role
- **THEN** nothing changes

#### Scenario: Their own hero

- **WHEN** the Owner opens their own hero
- **THEN** the normal "Edit" is shown, and saving writes no history entry

### Requirement: A Co-DM corrects the Owner's hero, too

A Co-DM's change of the Owner's sheet SHALL be a correction like any other. The normal editor SHALL be offered to the hero's owner only.

#### Scenario: Co-DM and the Owner's hero

- **WHEN** a Co-DM changes the Strength of the Owner's hero
- **THEN** the change is in the campaign's History

### Requirement: Only outside a session and a fight

A correction SHALL be refused while the campaign has an open session or a running fight. The page SHALL name the open session and offer to end it.

#### Scenario: A session is open

- **WHEN** the DM opens a player's hero while Session 4 is open
- **THEN** the page says that corrections wait for the end of Session 4 and offers "End session"

#### Scenario: A session starts while the editor is open

- **WHEN** a Co-DM starts a session while the Owner is correcting a hero, and the Owner saves
- **THEN** nothing is saved, the Owner is told why, and what they typed stays

### Requirement: Every correction is in the history

A saved correction SHALL add one automatic entry to the campaign's History, together with the change or not at all. It SHALL name the hero, every changed value
with what it was before and is after, and the reason when one was given. A correction that changes nothing SHALL save nothing and SHALL say so.

#### Scenario: Before and after

- **WHEN** the DM changes Strength from 15 to 16 and current hit points from 9 to 14, with the reason "typed on the wrong hero"
- **THEN** the entry shows both values before and after, and the reason

#### Scenario: Nothing changed

- **WHEN** the DM saves without a change
- **THEN** there is no new version and no entry

### Requirement: A secret item stays secret

What a correction changes about a secret item SHALL NOT be in the entry everyone reads. When the hero has a secret item before or after the correction, that entry SHALL hold only values no item can move; every other changed value SHALL be in a separate entry that
only the hero's owner, the campaign's Owner and Co-DMs and admins can read. When the hero has a secret item before or after the correction, the reason that was typed
SHALL be only in such an entry, and the entry everyone reads SHALL look as if no reason was typed. The page SHALL say beforehand who will read the reason.

#### Scenario: A secret ring is taken off the list

- **WHEN** the DM removes a secret ring, adds a language and changes Strength from 15 to 16, with a reason
- **THEN** another player reads only the new language, without the reason, and the hero's owner also reads the entry with the ring, Strength and the reason

#### Scenario: The reason speaks of a ring that did not change

- **WHEN** the hero has a secret ring and the DM adds only an open item, with a reason that names the ring
- **THEN** another player reads only the new item, and the reason is in an entry only the hero's owner, the DMs and admins read

#### Scenario: Only a secret item changed

- **WHEN** the correction changes nothing but a secret item
- **THEN** another player sees no new entry

### Requirement: A correction never overwrites a newer version

A correction SHALL be saved only over the version the DM opened. When the hero was saved in between, nothing SHALL be saved and the DM SHALL be told; what was typed
SHALL stay.

#### Scenario: The player saved first

- **WHEN** the player saves the hero while the DM is correcting it, and the DM saves
- **THEN** the player's version stays the newest

#### Scenario: The player's editor was open

- **WHEN** the DM corrects a hero while the player is editing it, and the player saves
- **THEN** nothing is saved, the player is told the DM corrected the hero, and what was typed stays

### Requirement: Play is not a correction

Damage, healing, slots, Hit Dice, exhaustion, feature uses and rests SHALL stay as they are and SHALL write no correction entry.

#### Scenario: Damage on the "Now" panel

- **WHEN** the DM presses "Damage" for a player's hero
- **THEN** the hit points change and the History has no new entry
