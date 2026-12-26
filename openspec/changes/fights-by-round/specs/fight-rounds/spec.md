# fight-rounds

## ADDED Requirements

### Requirement: The table keeps the rounds

A fight on the Game table SHALL keep, for each round, hits and heals with their amount, conditions gained and lost, falls,
deaths, death saves, and fighters who came or left, with the fighter whose turn it was. A restart of the app SHALL NOT lose
them.

#### Scenario: A hit is taken back

- **WHEN** the DM hits Goblin 1 for 7 and undoes it
- **THEN** the round has no line about that hit

#### Scenario: A restart in the middle

- **WHEN** the app restarts during round 3
- **THEN** the lines of rounds 1 to 3 are still there

### Requirement: What everyone reads holds no secret

After the fight, everyone who can read the campaign's log SHALL be able to read its rounds there and in the session's
journal, without numbers on monsters, without fighters that are or were hidden at that moment, and with the names players
see. During the fight only the Owner and Co-DMs SHALL read the rounds.

#### Scenario: A monster is hit

- **WHEN** Goblin 1 was hit for 7
- **THEN** a player reads that Goblin 1 was hit, and the DM reads 7

#### Scenario: A hidden fighter

- **WHEN** an assassin was hidden in round 1 and revealed in round 2
- **THEN** players read nothing about it in round 1, not even that it was somebody's turn

### Requirement: A fight from a story

A pasted story SHALL be able to hold fights with fighters and rounds. What is read as a hit, a heal, a miss or a fall SHALL
name a fighter of that fight; a name that fits none or several SHALL ask. Other words SHALL be kept as text.

#### Scenario: Three goblins

- **WHEN** the fight has `Goblin x3` and a line says `Mira hits Goblin for 7`
- **THEN** the line asks which goblin

#### Scenario: Text with a number

- **WHEN** a round says "The ogre has 12 hit points left"
- **THEN** the preview marks it "DM only", and players never read it

### Requirement: A pasted fight changes the heroes' hit points

The rounds SHALL change the hit points of each hero in the order of the text, shown before and after with one tick for each
hero and fight, by the rules of the other changes of a story.

#### Scenario: Hits and a heal

- **WHEN** Thorn has 20 of 30 hit points, is hit for 5 and healed for 3
- **THEN** the preview shows 20 to 18 with one tick, and unticking it leaves Thorn at 20

### Requirement: A pasted fight is marked

A fight from a story SHALL have the badge "From a story" wherever it is listed, and SHALL belong to the story's session.

#### Scenario: In the journal

- **WHEN** a story with a fight is saved
- **THEN** the session's journal has the fight with its rounds and the badge
