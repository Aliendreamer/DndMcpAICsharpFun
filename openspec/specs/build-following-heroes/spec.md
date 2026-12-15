# build-following-heroes Specification

## Purpose
Lets a player keep a hero on a curated build: the hero is linked to the build, level-ups are pre-filled from it,
off-build picks need confirmation, and the hero shows whether it is still on build.

## Requirements

### Requirement: A hero follows at most one build of its edition

The system SHALL let the owner of a hero link it to one curated build whose edition equals the hero's edition, at
creation or later, and SHALL let the owner unlink it at any time. Linking, unlinking, editing or deleting a build
SHALL NOT change any level of the hero. Deleting a build SHALL unlink every hero that followed it.

#### Scenario: Create a hero from a build

- **WHEN** a player opens "Make a hero from this build" on the 2014 Sorlock
- **THEN** the new hero is a 2014 hero that cannot switch edition while the build is chosen, its level-1 class is
  pre-selected as Sorcerer, and after saving it follows the Sorlock

#### Scenario: Only same-edition builds can be linked

- **WHEN** a player links a 2024 hero
- **THEN** only 2024 builds are offered

#### Scenario: A deleted build unlinks its heroes

- **WHEN** an admin deletes a build that two heroes follow
- **THEN** both heroes keep all their levels and show no build

### Requirement: Linking an existing hero compares its levels first

Before linking a hero that already has levels, the system SHALL compare those levels with the build and show either
that they match or the lowest level that is off build, and SHALL link only when the player confirms.

#### Scenario: A level-4 hero that left the build at level 3

- **WHEN** a player links a level-4 hero whose level 3 class differs from the build's
- **THEN** the app shows "Off build since level 3" with Link and Cancel, and nothing is linked until Link is chosen

### Requirement: Level-ups of a linked hero are pre-filled from the build

For a linked hero, the level-up wizard SHALL show the build's row for the new character level (class and its text)
and SHALL pre-select the build's class and, when the level offers them, the first allowed subclass and the first
allowed ASI/feat. Every pre-filled pick SHALL stay changeable. When the build has no row for that level, the wizard
SHALL say the build has no guidance for it and pre-fill nothing. Suggestions SHALL continue by character level after
the hero has gone off build.

#### Scenario: An ASI level of the Sorlock

- **WHEN** a Sorlock hero levels to 6 and the build allows "War Caster" first
- **THEN** the class Sorcerer and the feat War Caster are pre-selected and the build's text is shown

#### Scenario: A level the build skips

- **WHEN** a linked hero levels to a level the build has no row for
- **THEN** the wizard says the build has no guidance for this level and pre-selects nothing from it

### Requirement: Off-build picks need confirmation

When the player saves a level whose class, subclass or ASI/feat is not allowed by the build's row for that level, the
system SHALL show each difference and offer to keep the player's choice, which saves the level, or to use the build's
picks, which switches them back without saving.

#### Scenario: Taking Fighter where the build says Warlock

- **WHEN** a linked hero saves level 4 as Fighter and the build says Warlock
- **THEN** a confirmation lists "Build: Warlock — you chose: Fighter"; "Keep my choice" saves the level and "Use the
  build's pick" returns to the wizard with Warlock selected

### Requirement: How a pick matches the build

A plain ability-increase entry SHALL count as matched when the hero took an ability increase (not a feat) that raises
every ability the entry names, whatever the split. A feat entry SHALL match by feat name only. A missing or blank
choice SHALL count as unknown, not off build.

#### Scenario: A split increase matches a +2 entry

- **WHEN** the build allows `CHA+2` and the hero takes +1 CHA and +1 CON
- **THEN** the level is on build and no confirmation is shown

### Requirement: Heroes show whether they are on build

Hero cards and the hero page SHALL show "On build: <name>" for a linked hero with no off-build level, "Off build since
level N" for the lowest off-build level otherwise, always computed from the build's current version and the hero's
current levels. A linked hero whose edition no longer matches its build SHALL show that the build is for the other
edition, with Unlink, and SHALL get no pre-fill or checks.

#### Scenario: A build is edited after a level was saved

- **WHEN** an admin changes a build so that a hero's saved level 5 is now off build
- **THEN** the hero shows "Off build since level 5" and its levels are unchanged

### Requirement: A build states the minimum ability scores it needs

The app SHALL work out, for every build, the minimum ability scores a hero needs to take every class in the build's
progression, from the edition's multiclass rules for those classes. A build with one class SHALL need none. The Builds
page, the new-hero form and the Link a build panel SHALL show them as "Needs ..." text.

#### Scenario: Sorlock needs Charisma
- **WHEN** a user opens the Sorlock (Sorcerer then Warlock)
- **THEN** the page shows it needs Charisma 13

#### Scenario: A one-class build
- **WHEN** a build's progression has only Fighter levels
- **THEN** it shows no minimum scores

#### Scenario: An either-or requirement
- **WHEN** a build adds Fighter levels to another class
- **THEN** the text reads "Strength 13 or Dexterity 13" for Fighter

### Requirement: A hero is not made from a build it can't follow

Creating a hero from a build SHALL be refused while the hero's level-1 scores, origin increases included, miss any of
the build's minimum scores. The form SHALL name each missing score with the class that needs it and the hero's current
value. Linking an existing hero SHALL show the minimum scores but SHALL NOT be refused for them.

#### Scenario: Charisma too low for a Sorlock
- **WHEN** a player makes a Sorlock with Charisma 10
- **THEN** Create is refused with "Sorlock takes Warlock at level 4, which needs Charisma 13; you have Charisma 10"

#### Scenario: The build's ability order places the standard array
- **WHEN** a player picks the Sorlock and keeps the standard array
- **THEN** the array is placed by the build's ability order with Charisma 15, and Create is allowed
