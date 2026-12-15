# hero-languages Specification

## Purpose
Say which languages a hero knows and may pick, using the language lists, species and backgrounds in the indexed books for the hero's edition.

## Requirements

### Requirement: Creation fills the languages the origin grants

When a hero is created, the app SHALL add to its languages every language the chosen species and background grant by
name. Grants that let the player choose SHALL NOT be filled. Existing heroes SHALL NOT be changed.

#### Scenario: An Aarakocra acolyte

- **WHEN** a player creates a hero whose species grants Common and Auran by name and whose background grants two
  languages of choice
- **THEN** the new hero's languages are Common and Auran

### Requirement: Languages are picked from the book list

The hero sheet's Languages tab SHALL offer the edition's book languages from `5etools/languages.json` as its options and
SHALL NOT accept a value outside that list.

#### Scenario: Adding a language

- **WHEN** a player opens the Languages tab of a 2014 hero
- **THEN** a pick list of the 2014 book languages is shown and there is no free-text entry
