# ui-save-actions Specification

## Purpose
How every button that saves behaves while it works, when the save is refused, when it fails and while an admin is only
viewing, so that no page forgets one of these cases.

## Requirements

### Requirement: A second press does nothing while the first is running

While a save started by a button is running, pressing that button again SHALL NOT start a second save, and the button
SHALL be disabled. The button SHALL work again when the save has ended, whatever its outcome.

#### Scenario: Double click on Add

- **WHEN** the DM double-clicks "Add" on a new history entry
- **THEN** exactly one entry is stored

#### Scenario: Double click on Delete

- **WHEN** the DM double-clicks the confirmation of deleting a history entry, or a player that of a note
- **THEN** one delete runs and no error is shown

#### Scenario: Unlocked after a failure

- **WHEN** a save fails
- **THEN** the button can be pressed again

### Requirement: A typed or chosen value is never dropped because another save is running

A field, select or tick box that saves on its own, such as a fighter's hit points or a campaign's books, SHALL be saved
even when another change on the same panel is still running.

#### Scenario: Two quick book ticks

- **WHEN** the Owner ticks one book and at once another
- **THEN** both are saved

#### Scenario: Two quick hit point changes

- **WHEN** the DM changes one fighter's hit points and at once another's
- **THEN** both changes are saved

### Requirement: The message shown belongs to the last action

Starting an action SHALL remove the message of the one before. After the action, the page SHALL show its refusal or
failure, or nothing or its success line when it saved.

#### Scenario: Success after an error

- **WHEN** adding a note fails and the player tries again with success
- **THEN** the earlier error is gone

### Requirement: Refusal, look-only and failure are told apart

A refused save SHALL show the reason. A save refused because an admin is only viewing SHALL show the look-only line. An
unexpected failure SHALL show a plain sentence and be written to the log without any text the user typed.

#### Scenario: Refused by a rule

- **WHEN** a player saves a spell loadout under a name they already use
- **THEN** the page says the name is taken and no failure is logged

#### Scenario: Admin viewing a user

- **WHEN** an admin in a look-only view presses a button that saves
- **THEN** nothing is saved and the look-only line is shown

#### Scenario: Unexpected failure

- **WHEN** the database cannot be reached during a save
- **THEN** the page shows a plain sentence, stays usable, and the failure is in the log

### Requirement: What was typed stays when a save does not succeed

When a save is refused or fails, the open form SHALL stay open with everything that was typed.

#### Scenario: Refused note

- **WHEN** adding a note is refused
- **THEN** the form still holds the title and text

#### Scenario: Refused invite

- **WHEN** an invite is refused because no user has that email
- **THEN** the email stays in the field so it can be corrected

### Requirement: New buttons that save use the shared behaviour

A test SHALL fail when a UI file gets its own hand-written version of this behaviour. The files that still have one SHALL be listed
in that test, and the list SHALL only get shorter.

#### Scenario: A new copy

- **WHEN** a component is added with its own busy flag around a save
- **THEN** the test fails and names the file

#### Scenario: A file was converted

- **WHEN** a listed file no longer has a hand-written version but is still on the list
- **THEN** the test fails until the entry is removed
