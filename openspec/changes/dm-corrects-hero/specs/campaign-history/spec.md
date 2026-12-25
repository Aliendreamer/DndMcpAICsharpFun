# campaign-history

## ADDED Requirements

### Requirement: Automatic entries can't be changed

The History SHALL also show automatic entries, marked as such, among the written ones by date. Nobody SHALL be able to add, edit or delete one by hand; they SHALL be
removed only with the campaign. Everyone who reads the History SHALL read them. Who caused one SHALL be shown to members only.

#### Scenario: The Owner looks at a correction

- **WHEN** the Owner opens the History with a correction in it
- **THEN** the entry has no edit and no delete button, and a direct update or delete on the app's database role changes nothing

#### Scenario: A reader of a public campaign

- **WHEN** a signed-in user who is not a member reads the History
- **THEN** they see the correction without the name of who made it

#### Scenario: The hero is gone

- **WHEN** a corrected hero is deleted
- **THEN** the entry stays with the hero's name in it
