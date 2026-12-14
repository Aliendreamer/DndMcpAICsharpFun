# admin-maintenance Specification

## Purpose
The Maintenance tab: whole-index one-off operations an admin runs rarely, each with a confirmation and a visible
result.

## Requirements

### Requirement: Maintenance actions run from the tab

The Maintenance tab SHALL offer one button each for: rebuild BM25 statistics, list and compact duplicate entities,
backfill block source keys, validate canonical files, import 5etools data, and reconcile the book registry. Each SHALL
ask for confirmation, run the same service the matching `/admin` route uses, and show its result (or error) on the
page. Only one maintenance action SHALL run at a time.

#### Scenario: Run a maintenance action

- **WHEN** an admin confirms "Rebuild BM25 statistics"
- **THEN** the rebuild runs and the tab shows its result when it finishes

#### Scenario: Cancelled confirmation

- **WHEN** an admin clicks an action and cancels the confirmation
- **THEN** nothing runs

#### Scenario: Failure is shown

- **WHEN** a maintenance action throws
- **THEN** the tab shows the error message and the button becomes usable again
