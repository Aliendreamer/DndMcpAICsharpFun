# story-without-tags Specification

## Purpose
Turning a story without tags into the tagged text with the chat model, for the DM to check before anything is saved.

## Requirements

### Requirement: The model puts the tags in

The Owner and Co-DMs of a live campaign SHALL be able to have a plain text sorted into the tags of a story. The result SHALL
be shown for correction, and nothing SHALL be saved by it.

#### Scenario: A plain evening

- **WHEN** a DM pastes a text without tags and presses "Find the tags"
- **THEN** the box holds the same text with tags, and the preview works on it

#### Scenario: Back again

- **WHEN** the DM presses "Back to my text"
- **THEN** the box holds the text as it was pasted

### Requirement: The words stay the DM's

Every paragraph of the pasted text SHALL be in the result exactly once, unchanged and in the same order.

#### Scenario: The model forgets a paragraph

- **WHEN** the model's answer leaves out paragraph 4
- **THEN** paragraph 4 is in the result at its place, as a private note

#### Scenario: The model answers nonsense

- **WHEN** the answer can't be read
- **THEN** the text becomes one private note and the page says so

### Requirement: No invented facts

A line for a roll, hit points, something spent, experience or treasure SHALL be made only when its hero and its number or
item stand in the paragraph it comes from. A date SHALL come only from the text.

#### Scenario: An invented roll

- **WHEN** the model reports a roll of 18 and the paragraph has no 18
- **THEN** no roll line is made and the page says that something was not clear

#### Scenario: A roll in a private paragraph

- **WHEN** a paragraph becomes a private note and holds a roll
- **THEN** no roll line is made from it and the page says that something was left out

#### Scenario: A hero named only in a private paragraph

- **WHEN** a hero stands only in a paragraph that becomes a private note
- **THEN** the hero is not in the `#with` line

#### Scenario: No date

- **WHEN** the text names no date
- **THEN** the preview asks for one

### Requirement: The text leaves no trace

The story SHALL NOT be logged, stored or recorded in traces while the model reads it.

#### Scenario: Recording is on

- **WHEN** the app records the chat's prompts
- **THEN** the story is still not recorded
