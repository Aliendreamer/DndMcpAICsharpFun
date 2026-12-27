# chat-systems

## ADDED Requirements

### Requirement: Each message has a system

The player SHALL choose the system of a message, D&D or Cosmere, on the chat page. The choice SHALL be saved with the message and its
answer. The app SHALL NOT work the system out from the words of a message. Messages saved before this change SHALL count as D&D.

#### Scenario: A question that fits both games

- **WHEN** a player has chosen Cosmere and asks how a long rest works
- **THEN** the answer comes from the Cosmere books

#### Scenario: Coming back to the chat

- **WHEN** a player's newest message was a Cosmere one and the player opens the chat again
- **THEN** Cosmere is chosen

#### Scenario: A new player

- **WHEN** a player without saved messages opens the chat
- **THEN** D&D is chosen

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

### Requirement: Systems do not mix in one conversation

The page SHALL show one conversation with the messages of every system. The model SHALL get only the messages and notes of the current
system, and right after a switch also the player's last question.

#### Scenario: And in Cosmere

- **WHEN** a player asked in D&D how a long rest works, switches to Cosmere and writes "And in Cosmere?"
- **THEN** the model gets the question about the long rest, and not the D&D answer

#### Scenario: Clearing

- **WHEN** a player clears the conversation
- **THEN** the messages and notes of every system are deleted

#### Scenario: Level-up from the chat

- **WHEN** a player lets the app read the picks for a D&D hero from the chat
- **THEN** no Cosmere message is read
