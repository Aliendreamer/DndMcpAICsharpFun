# monster-candidate-recovery Specification

## Purpose
TBD - created by archiving change mm-monster-recall. Update Purpose after archive.

## Requirements

### Requirement: 5etools monster recall check

The system SHALL provide a recall check that diffs a book's extracted canonical monsters against the
authoritative 5etools monster roster for that book's source, returning the precise set of missing and
extra monsters. The roster MUST be filtered by 5etools source (monsters are cross-source attributed),
and the check MUST report the grounded-vs-backfilled split.

#### Scenario: Missing monsters are reported against the roster

- **WHEN** the recall check runs for the Monster Manual
- **THEN** it returns the monsters present in the 5etools `MM`-source roster but absent from
  `mm14.json`, and the extra monsters present in the canonical but not the roster
