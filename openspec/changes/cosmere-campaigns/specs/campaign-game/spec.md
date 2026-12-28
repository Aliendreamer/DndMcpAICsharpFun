# campaign-game

## ADDED Requirements

### Requirement: A campaign belongs to one game

A new campaign SHALL ask for its game, D&D or Cosmere, before anything else, and the game SHALL NOT change afterwards. Campaigns made
before this change SHALL be D&D campaigns with everything they had.

#### Scenario: A campaign from before

- **WHEN** the Owner of an older campaign opens it after the update
- **THEN** its edition, books, heroes and tabs are as before

#### Scenario: Changing the game

- **WHEN** anything tries to change the game of a campaign
- **THEN** the database refuses it

### Requirement: A Cosmere campaign has a world, an era where the world has eras, and books

A Cosmere campaign SHALL have exactly one world. A Mistborn campaign SHALL also have an era. The DM SHALL choose its books among the
Cosmere books of the Library, those of its world first and those of other worlds apart. It SHALL have no edition.

#### Scenario: A new Stormlight campaign

- **WHEN** a DM picks Cosmere and Stormlight
- **THEN** the Stormlight Handbook and the Stormlight World Guide are ticked, and no era is asked

#### Scenario: A book of another world

- **WHEN** the DM of a Stormlight campaign ticks the Mistborn Handbook under "Other worlds"
- **THEN** the campaign keeps both, and its world stays Stormlight

#### Scenario: A world added later

- **WHEN** a third world is added to the app
- **THEN** it can be picked for a campaign without a change to the page

### Requirement: An adventure stays hidden from a DM who is no admin

The book list of a campaign SHALL name an adventure only to an admin, and SHALL NOT lose one that an admin ticked.

#### Scenario: A DM saves the books

- **WHEN** a DM who is no admin opens the settings of a campaign in which an adventure is ticked and saves another book
- **THEN** the page did not name the adventure, and it is still ticked for an admin

### Requirement: The shared parts work in every game

Members, invites, sessions, history, notes, maps, the log, attendance, the campaign's day, public campaigns and archiving SHALL work in a
Cosmere campaign with the same rights as in a D&D campaign.

#### Scenario: A session

- **WHEN** the DM of a Cosmere campaign starts a session and a player joins
- **THEN** both see it, and the DM's history entry is filed in it

#### Scenario: A story with a fight

- **WHEN** a DM pastes a story with a fight into a Cosmere campaign
- **THEN** the preview names the fight as not possible here, and nothing of it is saved silently

### Requirement: D&D parts stay out of a Cosmere campaign

A Cosmere campaign SHALL NOT take a D&D hero, an encounter, a Bastion or a D&D fight, neither by a page nor past it, and SHALL NOT show
their tabs.

#### Scenario: Moving a D&D hero in

- **WHEN** a player looks for a campaign to move a D&D hero to
- **THEN** no Cosmere campaign is offered, and a move past the page is refused by the database

#### Scenario: A D&D tool

- **WHEN** a D&D tool of the chat or of an outside program is given a Cosmere campaign
- **THEN** it says that this is a Cosmere campaign, and never answers with an edition's rules

### Requirement: The game can be seen

The campaign lists and the campaign's page SHALL name the game, and the link to the chat SHALL open the tab of that game.

#### Scenario: From the campaign to the chat

- **WHEN** a player opens the chat from a Cosmere campaign
- **THEN** the Cosmere tab is open
