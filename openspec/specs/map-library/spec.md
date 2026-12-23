# map-library Specification

## Purpose
Every user's own collection of maps, uploaded or drawn, which campaigns link to.

## Requirements

### Requirement: Every user keeps an own map library

The sidebar SHALL have an entry "Maps" that opens the signed-in user's own maps, newest first. There the user SHALL be able to upload, draw, rename
and delete maps. Nobody else, admins included, SHALL see a library or change a map in it. A library SHALL hold at most 200 maps.

#### Scenario: Someone else's map

- **WHEN** a user opens the picture address of a map in another user's library
- **THEN** the answer is the same "not found" as for a map that does not exist

#### Scenario: Before there is a campaign

- **WHEN** a user without a campaign uploads a map
- **THEN** it is in their library

### Requirement: The library says where a map is used

Each map SHALL show the campaigns it is linked to. Deleting a linked map SHALL first name these campaigns, and then remove the map from all of them.

#### Scenario: Deleting a map that is on a table

- **WHEN** the user confirms deleting a map that lies on the table of "Bastion Test"
- **THEN** the question had named "Bastion Test", and open Game tables no longer show the map

#### Scenario: New name

- **WHEN** the user renames a map that two campaigns use
- **THEN** both campaigns show the new name
