# session-attendance Specification

## Purpose
Who joined tonight's session of a campaign and with which heroes, who of them is online, and what follows from it: the avatars on the
Game table and the heroes a fight takes.

## Requirements

### Requirement: Players join a session

While a session is open, the campaign page and the Game table SHALL ask each Player who has not answered to "Join" or to say "Not today". A player SHALL
join with their active hero, or without one when they have none. "Join" SHALL stay available after "Not today". A session that counts as forgotten SHALL NOT
be offered.

#### Scenario: Entering the campaign

- **WHEN** a player opens the campaign while session 4 is open
- **THEN** the page says that session 4 is running and offers "Join" and "Not today"

#### Scenario: Changing one's mind

- **WHEN** a player said "Not today" and presses "Join" an hour later
- **THEN** they are in the session with their active hero

#### Scenario: Two heroes

- **WHEN** a player with an active and a former hero joins
- **THEN** the active one is in the session and the page asked nothing about the other

#### Scenario: Forgotten session

- **WHEN** last week's session was never ended and a player opens the campaign
- **THEN** they are not asked to join it

#### Scenario: Viewer

- **WHEN** a viewer opens the campaign during a session
- **THEN** they are not asked and can't join

### Requirement: A person plays in one campaign at a time

Joining a session SHALL end the person's place in open sessions of other campaigns. Every session SHALL start with nobody in it but the DM who runs it.

#### Scenario: Second campaign of the evening

- **WHEN** a player who joined campaign A joins the session of campaign B
- **THEN** campaign A shows them as not in its session, without a reload

#### Scenario: Next session

- **WHEN** a session ends and the DM runs the next one
- **THEN** the players are asked again

### Requirement: The DM joins by running the session

The Owner or Co-DM who presses "Start session" SHALL be in the session together with their own active hero of that campaign, if they have one.

#### Scenario: A DM with a hero

- **WHEN** the Owner has one hero in the campaign and runs a session
- **THEN** the Owner and that hero are in the session

### Requirement: The DM decides who is not in the session

The Owner and Co-DMs SHALL be able to take a player or one hero out of the session and to put them in. Nobody else SHALL be able to do so for another
person. A player taken out SHALL NOT be able to join again until the DM puts them in.
The Owner or a Co-DM who was taken out SHALL be offered "Join", because they may put anybody in.

#### Scenario: A player without a device

- **WHEN** the DM puts in a player who never opened the app
- **THEN** the player's active hero is in the session and the player is shown as offline

#### Scenario: Taken out

- **WHEN** the DM takes a player out and the player opens the campaign
- **THEN** the page says that the DM marked them as not in this session, and offers no "Join"

#### Scenario: Another player tries

- **WHEN** a Player asks the server to take someone else out
- **THEN** it is refused and nothing changes

#### Scenario: The DM was taken out

- **WHEN** the Owner took themselves out of the session and opens the campaign
- **THEN** the page offers "Join", and pressing it puts them in the session

### Requirement: The Game table shows who is there

While a session is open, the Game table SHALL show an avatar for each DM who joined or was taken out and each Player of the campaign, with the names of the heroes in the
session. The dot SHALL be green for a person who joined and has a page of the campaign open, and grey for one who joined and has none. Players who are not
in the session SHALL be shown as such. Only members and admins SHALL see this. Changes SHALL appear without a reload.

#### Scenario: Connection lost

- **WHEN** a player who joined closes the browser
- **THEN** their dot turns grey and they and their hero stay in the session

#### Scenario: Page reload

- **WHEN** a player reloads the page
- **THEN** their dot does not turn grey for the others

#### Scenario: An admin looks as a user

- **WHEN** an admin views the app as a player who is not there
- **THEN** the player is not shown as online

#### Scenario: Public campaign

- **WHEN** someone who is no member watches a public campaign's Game table
- **THEN** they see no avatars and no names of players

### Requirement: Being offline never takes a hero out

Only a player's own answer, joining another campaign, the DM, or the end of the session SHALL change who is in it. A hero or member who leaves the campaign
SHALL leave its session. None of these SHALL remove a fighter from a running fight, except where leaving the campaign already does so.

#### Scenario: Taken out during a fight

- **WHEN** the DM takes a player out while their hero is fighting
- **THEN** the hero stays in this fight and is not in the next one
