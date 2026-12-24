# live-fight-view Specification

## Purpose
TBD - created by archiving change live-fight-view. Update Purpose after archive.

## Requirements

### Requirement: Players and viewers see the running fight live

The Game table SHALL show the running fight of a campaign that is not archived to every user who may see the campaign.
Players and viewers SHALL see the fight's name, the round, the turn order with initiative, whose turn it is, conditions
with their rounds, and the current and maximum HP of heroes and other player-style fighters. A saved change SHALL appear on
open pages without a reload and without polling. Text a user is typing SHALL NOT be replaced.

#### Scenario: The DM passes the turn

- **WHEN** the DM presses "Next turn" while a player has the Game table open
- **THEN** the player's page marks the next fighter without a reload

#### Scenario: Someone outside a private campaign

- **WHEN** a user who is not a member asks for the fight of a private campaign
- **THEN** they receive nothing about it

### Requirement: Monster numbers stay with the DM

Players and viewers SHALL receive a monster's condition of health only as Unhurt (full HP), Hurt (above half), Bloodied
(half or less) or Down (0), and SHALL NOT receive its HP or armor class. When the DM turns on "show players everything" for
the fight, they SHALL receive both. A monster without a maximum HP SHALL show no state.

#### Scenario: Half of the hit points

- **WHEN** a monster has 10 of 20 HP and "show players everything" is off
- **THEN** a player receives "Bloodied" and no number

#### Scenario: Show everything

- **WHEN** the DM turns "show players everything" on
- **THEN** open player pages show the monster's HP and armor class

### Requirement: The DM can give a fighter another name for players

The DM SHALL be able to set a name for players on any fighter, when adding it or later, and to clear it. While it is set,
players and viewers SHALL receive only that name, also with "show players everything" on.

#### Scenario: A disguised monster

- **WHEN** a Doppelganger has the name for players "Cloaked figure"
- **THEN** players see "Cloaked figure" and the DM sees both names

### Requirement: The fight's own name is public

Players and viewers SHALL see the name of the running fight, and the end-of-fight log repeats it. The list where the
DM starts an encounter SHALL say that players see the name. A fight started
by adding a built encounter SHALL be named "New fight" when the encounter is added hidden from players, and after the
encounter's theme otherwise; no later step SHALL bring a hidden encounter's theme back as the name.

#### Scenario: A hidden encounter

- **WHEN** no fight runs and the DM adds a built encounter with the theme "doppelganger" hidden from players
- **THEN** the fight is named "New fight" and players see no trace of the theme

### Requirement: Hidden fighters are not given away

The DM SHALL be able to hide a fighter and reveal it. Players and viewers SHALL receive neither a hidden fighter nor a
count that includes it, also with "show players everything" on. On a hidden fighter's turn they SHALL see "The DM is
acting".

#### Scenario: An ambusher's turn

- **WHEN** the turn passes to a hidden fighter
- **THEN** players see "The DM is acting" and no new fighter

### Requirement: A player runs their own hero in the fight

A user with the Player role SHALL be able to set initiative, hit or heal, and end the turn for a fighter linked to a hero
they own in the running fight. HP SHALL stay between 0 and the maximum. Initiative SHALL be theirs to set while it is empty
or until the first turn of the fight has been passed. Ending a turn SHALL work only while it is that fighter's turn in that
round. Any other such request SHALL be refused and change nothing.

#### Scenario: End my turn pressed twice

- **WHEN** a player presses "End my turn" twice quickly
- **THEN** the turn passes once

#### Scenario: Another player's hero

- **WHEN** a player tries to hit, heal or set initiative for a monster or another player's hero
- **THEN** it is refused and nothing changes

#### Scenario: A viewer

- **WHEN** a viewer opens the running fight
- **THEN** they see no buttons, and any change sent as them is refused

### Requirement: Changes to one fight are applied one at a time

All changes to a running fight SHALL be applied in order, each on the result of the one before it, and SHALL be stored durably
before they are confirmed. After a restart the fight SHALL continue from the last confirmed change. The fight tables SHALL
follow in the background and SHALL be up to date before the fight is ended. A change made
elsewhere, such as a hero leaving the campaign, SHALL show in the next read.

#### Scenario: The DM and a player act at once

- **WHEN** the DM hits a hero for 5 while its player heals it for 3
- **THEN** both changes count

#### Scenario: Ending right after a hit

- **WHEN** the DM hits a fighter and ends the fight at once
- **THEN** the ended fight's saved rows include that hit

#### Scenario: Restart during a fight

- **WHEN** the app restarts during a fight
- **THEN** the same fighters, HP, round and turn are shown

#### Scenario: A journal that cannot be deserialized

- **WHEN** a stored event has an unknown version or a broken payload
- **THEN** the fight starts again from its rows and the journal is replaced

#### Scenario: A journal that cannot be read just now

- **WHEN** reading the journal fails for any other reason (a dropped connection, a timeout, an open circuit breaker)
- **THEN** the journal stays untouched, the waiting request is answered with a failure, and the fight recovers again from
  the journal on the next message, without a restart loop

### Requirement: A change nobody waits for is not applied

Every request that changes a fight SHALL carry one deadline, the moment its caller stops waiting, and the actors SHALL drop a
message whose deadline has passed before deciding or writing anything, also when it leaves a queue or a stash.

#### Scenario: Three hits that timed out

- **WHEN** the table write is slow, three hits each report no answer, and the database recovers
- **THEN** none of the three hits is applied

#### Scenario: What expires

- **WHEN** a start, add party, add monsters, add fighter, change or end is sent
- **THEN** it carries the request's deadline (5 seconds after the request began), while reads and the fight's own internal
  messages, such as a hero leaving, never expire

#### Scenario: The caller is told

- **WHEN** a caller gives up
- **THEN** the DM's tracker and the player's panel say "No answer yet. Check the fight before trying again." and read the
  fight again, other failures keep their text, and logs hold ids and message kinds only

### Requirement: The fight tracks concentration

A fighter SHALL hold at most one concentration spell, set by the DM or co-DM, or by a player for their own hero's fighter; it SHALL end at 0 HP or when the fighter becomes incapacitated, and the tracker SHALL show the save DC after damage.

#### Scenario: A second spell replaces the first after asking

- **WHEN** the DM sets "Haste" on a fighter concentrating on "Bless"
- **THEN** the page asks "Casting Haste ends concentration on Bless" and, on yes, the fighter holds only Haste

#### Scenario: Damage shows the save DC

- **WHEN** the DM applies 24 damage to a concentrating fighter
- **THEN** the row shows "Concentration save DC 12"

#### Scenario: Concentration ends at 0 HP

- **WHEN** a concentrating fighter drops to 0 HP or gains Stunned
- **THEN** the fighter holds no concentration

#### Scenario: A monster's concentration stays secret

- **WHEN** a player views a fight where a monster concentrates
- **THEN** the player's view shows no concentration for that monster

### Requirement: Temporary hit points count in a fight

A hero's fighter SHALL bring the hero's temporary hit points into the fight. Damage SHALL take them first, and the end of the fight SHALL save what is left.
The concentration save SHALL be worked out from the whole damage. A fight that was running before this change SHALL go on.

#### Scenario: Hit with temporary hit points

- **WHEN** a hero with 20 hit points and 5 temporary is hit for 24
- **THEN** it has 1 hit point and none temporary, and a concentration save shows DC 12

#### Scenario: Fight from before

- **WHEN** the app restarts with a fight saved before this change
- **THEN** the fight is there with no temporary hit points

### Requirement: Temporary hit points can be gained in a fight

The Owner and Co-DMs SHALL be able to give temporary hit points to any hero's fighter, and a player to their own. The larger of the old and new number SHALL
count. A fighter without a hero SHALL NOT have any. Players SHALL see them where they see the fighter's hit points.

#### Scenario: Smaller number

- **WHEN** a hero with 8 temporary hit points is given 5
- **THEN** it still has 8

#### Scenario: Undo

- **WHEN** the DM hits a hero with 5 temporary and 20 hit points for 7 and presses Undo
- **THEN** it has 5 temporary and 20 hit points again

### Requirement: Players spend from the Game table

A player SHALL be able to spend and give back spell slots, warlock slots and feature uses of their own hero on the Game table, with or without a running
fight. The Owner and Co-DMs SHALL be able to do so for every hero of the campaign.

#### Scenario: Slot during a fight

- **WHEN** a player spends a level 2 slot during their turn
- **THEN** the hero page shows it as used, and the DM sees it without a reload

#### Scenario: A viewer

- **WHEN** a Viewer opens the Game table
- **THEN** there is nothing to spend, and a request sent as them is refused

### Requirement: The DM rests the party from the Game table

While no fight runs, the Owner and Co-DMs SHALL have "Party rest" with "Short rest" and "Long rest" in the Game table's Fight area. The campaign page SHALL NOT offer it. During a fight it SHALL NOT be offered, and a request SHALL be refused.

#### Scenario: Fight starts

- **WHEN** a fight starts while the DM has "Party rest" open
- **THEN** it is gone from the Game table and nobody has rested
