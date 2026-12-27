# chat-systems

## ADDED Requirements

### Requirement: The chat has a tab per system

The chat page SHALL have a tab for each system, D&D and Cosmere, and a message SHALL belong to the system of the tab it is sent in. The
app SHALL NOT work the system out from the words of a message. Messages saved before this change SHALL be in the D&D tab.

#### Scenario: A question that fits both games

- **WHEN** a player asks in the Cosmere tab how a long rest works
- **THEN** the answer comes from the Cosmere books

#### Scenario: Coming back to the chat

- **WHEN** a player's newest message is in the Cosmere tab and the player opens the chat again
- **THEN** the Cosmere tab is open

#### Scenario: A new player

- **WHEN** a player without saved messages opens the chat
- **THEN** the D&D tab is open

#### Scenario: A link from a D&D page

- **WHEN** a player presses "Talk it over in the chat" on a D&D hero's level-up
- **THEN** the D&D tab opens with the prepared text

### Requirement: One persona with a part per system

The chat SHALL have one basic persona, and SHALL add to it only the part of the message's system. The rules of the basic persona SHALL
hold for every system.

#### Scenario: A Cosmere message

- **WHEN** a player sends a Cosmere message
- **THEN** the model gets the basic persona with the Cosmere part, and nothing of the D&D part

#### Scenario: A D&D message

- **WHEN** a player sends a D&D message
- **THEN** the model gets the same persona text as before this change

### Requirement: Tools belong to a system

The chat SHALL offer the model only the tools of the message's system, and the web search when the player ticked it. A call to a tool of
another system SHALL NOT run. The tools offered for D&D SHALL be the same, in the same order, as before this change.

#### Scenario: Cosmere tools

- **WHEN** a player sends a Cosmere message
- **THEN** only the Cosmere tools are offered, and no tool that reads D&D books, heroes or campaigns

#### Scenario: The second try

- **WHEN** the model answers a Cosmere question without a tool and the app looks it up itself
- **THEN** the app searches the Cosmere books

### Requirement: Each tab has its own conversation

Each tab SHALL show only its own messages, and the model SHALL get only the messages and notes of that tab.

#### Scenario: Changing the tab

- **WHEN** a player who talked in the D&D tab opens the Cosmere tab
- **THEN** no D&D message is shown there, and a question asked there reaches the model without any

#### Scenario: Changing the tab during an answer

- **WHEN** a player asks in the Cosmere tab and opens the D&D tab before the answer is there
- **THEN** the answer appears in the Cosmere tab, and not in the D&D tab

#### Scenario: Clearing

- **WHEN** a player clears the conversation of one tab
- **THEN** only the messages and notes of that tab are deleted

#### Scenario: Level-up from the chat

- **WHEN** a player lets the app read the picks for a D&D hero from the chat
- **THEN** no Cosmere message is read
