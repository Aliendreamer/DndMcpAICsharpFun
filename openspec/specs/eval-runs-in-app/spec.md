# eval-runs-in-app Specification

## Purpose
Starting, tracking and cancelling a chat-quality eval run from the Admin ▸ Eval tab.

## Requirements

### Requirement: Admin starts a run with a GPU warning

The Admin ▸ Eval tab SHALL let an admin start a run of one set (reference, crosscheck or core) after a confirmation that
warns the run uses the GPU heavily and states the estimated duration. The run SHALL use the same chat turn as
`/admin/eval/turn`, in-process, as the eval user, with web search off.

#### Scenario: Start a reference run

- **WHEN** an admin picks reference, clicks Start and confirms the warning
- **THEN** a run starts in the background and the tab shows its progress

#### Scenario: Cancel the warning

- **WHEN** the admin dismisses the confirmation
- **THEN** no run starts

### Requirement: One run at a time with live progress

The app SHALL run at most one eval at a time; starting while one runs SHALL be refused with a readable message. While a
run is active the tab SHALL show the question number out of the total and the passes so far, updating live, and keep
showing it after navigating away and back.

#### Scenario: Second start refused

- **WHEN** a run is active and an admin clicks Start again
- **THEN** the tab says a run is already in progress and nothing new starts

### Requirement: Cancel and interrupted runs

An admin SHALL be able to cancel the active run; the run SHALL be stored as cancelled with the results so far. A run
still marked running when the app starts SHALL be marked interrupted.

#### Scenario: Cancel mid-run

- **WHEN** an admin cancels a run after 10 of 50 questions
- **THEN** the run is stored as cancelled with 10 question results

### Requirement: Start refuses without cases

Starting SHALL be refused with the missing path when the configured cases folder or the set's case file is missing.

#### Scenario: Cases folder missing

- **WHEN** the cases folder is not mounted and an admin clicks Start
- **THEN** the tab says the cases file was not found and names the path
