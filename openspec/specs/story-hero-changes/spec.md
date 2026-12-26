# story-hero-changes Specification

## Purpose
What heroes got and spent in a pasted story: read by plain code, shown before and after, and saved together.

## Requirements

### Requirement: Tags for what heroes got and spent

A pasted story SHALL be able to change heroes with `#hp`, `#spent`, `#use`, `#xp` and `#treasure`, read by plain code. What
can't be read SHALL ask for a correction and never be guessed.

#### Scenario: Hit points

- **WHEN** Mira has 20 of 30 hit points and the story says `#hp Mira -7` and later `#hp Mira +2`
- **THEN** the preview shows 20 to 13 and 13 to 15, and saving leaves her at 15

#### Scenario: Experience that does not say how

- **WHEN** the story says `#xp 300`
- **THEN** the line asks whether each hero gets it or it is shared

#### Scenario: Shared experience

- **WHEN** three heroes were there and the story says `#xp shared 1000`
- **THEN** each of them gets 333

### Requirement: Limits are those of the hero

A change SHALL follow the rules of the hero page. One that can't be made SHALL be listed with its reason and SHALL NOT stop
the rest of the story.

#### Scenario: No slot left

- **WHEN** the story spends two level 1 slots and the hero has one
- **THEN** that line is not saved and says why, and the others are saved

#### Scenario: A hero in a fight

- **WHEN** the hero is a fighter in a running fight
- **THEN** none of its changes is saved and the preview says so

### Requirement: The DM decides about each change

Each change of a hero SHALL have a tick with the value before and after. The tick SHALL be off when the hero changed on or
after the story's day.

#### Scenario: An old story

- **WHEN** a story of 20 December is pasted and Mira was changed on 21 December
- **THEN** her changes are unticked and the preview says that she changed since

#### Scenario: One hero left out

- **WHEN** the DM unticks Thorn's share of `#xp shared 1000`
- **THEN** Thorn gets nothing and the others still get 333

### Requirement: Saved as shown, together

The session, its entries and the ticked changes SHALL be saved in one step or not at all, and only when every touched hero is
still as the preview showed it.

#### Scenario: The hero changed after the preview

- **WHEN** a player spends a slot between the preview and the save
- **THEN** nothing is saved and the DM is asked to look at the new preview

#### Scenario: Pressed twice

- **WHEN** the save is sent twice
- **THEN** the changes are made once

### Requirement: Treasure from a story

`#treasure` SHALL give coins and items to a named active hero or to the party's stash. A name the books do not know SHALL be
kept as written and start unticked. An item marked `(secret)` SHALL be seen only by the hero's owner, the Owner, the Co-DMs
and admins.

#### Scenario: A secret item

- **WHEN** a story gives Mira a `Cursed Ring (secret)`
- **THEN** other players see neither the item nor a log entry or label that hints at it

### Requirement: The log tells who got what

Experience and treasure from a story SHALL appear in the log and the journal of the story's session, with the badge "From a
story".

#### Scenario: A past session

- **WHEN** a story of a past day is saved while another session is open
- **THEN** its entries are in the past session and not in the open one
