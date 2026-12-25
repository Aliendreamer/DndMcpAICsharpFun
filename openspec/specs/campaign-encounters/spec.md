# campaign-encounters Specification

## Purpose
The encounters a campaign keeps: adding them on the campaign page, whether each was defeated, and starting a fight from one.

## Requirements

### Requirement: The campaign page lists the encounters added to it

The campaign page SHALL have an Encounters tab for the Owner and Co-DMs only. It SHALL list only the encounters added to this campaign, each with its name,
rating, monsters and state. In a live campaign they SHALL be able to add one of their own saved encounters and to remove one; in an archived campaign the
list SHALL be read only. Players, viewers and public visitors SHALL NOT see the tab or any of its content.

"Add from my encounters" SHALL show the user's own encounters as a list under a search box, a page at a time, each with its own "Add". The search SHALL
match the name and the theme, and an environment dropdown with the encounter builder's choices SHALL narrow the list to one environment. The list SHALL stay open after an add and mark the encounters the campaign already has.

#### Scenario: Searching by environment

- **WHEN** the DM picks "Forest" in the picker's environment dropdown
- **THEN** the list shows the encounters made for the forest, also when their name does not say so

#### Scenario: Adding an encounter

- **WHEN** the DM picks "Bridge ambush" from their own encounters in the tab
- **THEN** it is in the list as "Not used", and a Co-DM with the tab open sees it without a reload

#### Scenario: A player

- **WHEN** a player opens the campaign page, also with a link to the tab
- **THEN** there is no Encounters tab

### Requirement: An encounter is not used or defeated

Each encounter SHALL be shown as "Not used" until a fight started from it is ended as defeated, and as "Defeated" after that. The end-of-fight review SHALL
ask with a tick box, ticked when every monster is at 0 HP or no longer in the fight. The Owner and Co-DMs SHALL be able to set a defeated encounter back
to not used.

#### Scenario: All monsters are down

- **WHEN** the DM ends a fight in which every monster has 0 HP and approves the review as it is
- **THEN** its encounter is "Defeated"

#### Scenario: The party fled

- **WHEN** the DM ends a fight with monsters still standing and leaves the box empty
- **THEN** its encounter is "Not used" and can be started again

#### Scenario: Removing a defeated encounter

- **WHEN** the DM removes an encounter that was fought
- **THEN** the ended fight and its log entry stay

### Requirement: A fight starts from one encounter

With no fight running, the Fight area SHALL show the Owner and Co-DMs the campaign's encounters that are not defeated, each with "Start fight", and the
choice to hide the monsters from players. Starting SHALL put the encounter's monsters and the party into a new fight with the
encounter's name, all of it or nothing. The party SHALL be the active heroes in the open session; without an open session it SHALL be all active heroes of the campaign.
The Fight area SHALL name the heroes who will join.

#### Scenario: Start fight

- **WHEN** the DM presses "Start fight" on an encounter with 4 goblins and 1 ogre with 3 heroes in the session
- **THEN** one fight with 8 fighters is running

#### Scenario: Hidden monsters

- **WHEN** the DM starts an encounter with "Hidden" ticked
- **THEN** players see neither its monsters nor its name

#### Scenario: Another DM was faster

- **WHEN** a Co-DM started a fight a moment earlier
- **THEN** the second start adds nothing, and the page says that a fight is already running

#### Scenario: A large encounter

- **WHEN** the DM starts an encounter with 30 goblins
- **THEN** all 30 and the party are in the fight within the time limit

#### Scenario: A player is away

- **WHEN** 3 of the campaign's 4 heroes are in the session and the DM starts an encounter
- **THEN** those 3 are in the fight and the fourth is not

#### Scenario: Nobody joined yet

- **WHEN** a session is open and no hero is in it
- **THEN** the Fight area says that no hero has joined yet, and the DM can still start the fight

#### Scenario: No session

- **WHEN** no session is open and the DM starts an encounter
- **THEN** all active heroes of the campaign are in the fight, and no dead or former one

### Requirement: One fight is one encounter

A running fight SHALL NOT offer to add another encounter: more monsters are the next encounter, and its heroes SHALL start with the hit points they have
now. A fight SHALL start only from an encounter of the campaign; there SHALL be no way to start an empty one. With no encounter left to start, the Game
table SHALL say so and link to the Encounters tab.

#### Scenario: The next encounter

- **WHEN** a hero ends a fight with 12 of 38 HP and the DM starts the next encounter
- **THEN** the hero is in it with 12 HP

#### Scenario: Nothing to start

- **WHEN** no fight runs and the campaign has no encounter that is not defeated
- **THEN** the Game table says "No encounter to start." with a link to the Encounters tab, and offers no other way to start a fight

#### Scenario: Someone unplanned joins

- **WHEN** a fight runs and the DM adds "Angry guard" by hand with "+ Someone else"
- **THEN** the guard is in the running fight

### Requirement: Removing an encounter asks first

Removing an encounter from a campaign SHALL ask to confirm, naming it.

#### Scenario: Cancel

- **WHEN** the DM presses Remove and then Cancel
- **THEN** the encounter stays in the campaign

### Requirement: A campaign encounter carries its reward

A campaign's encounter copy SHALL carry the reward it was added with, independent of the saved encounter it came from. Removing the campaign copy SHALL
remove its reward. The reward SHALL be visible and editable only to the Owner and Co-DMs, as the copy itself is.

#### Scenario: Reward on the copy

- **WHEN** an encounter with a reward is added to a campaign and the source saved encounter is later deleted
- **THEN** the campaign copy still has its reward

#### Scenario: Removing the copy

- **WHEN** a Co-DM removes a campaign encounter
- **THEN** its reward is removed with it
