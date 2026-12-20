## ADDED Requirements

### Requirement: Only real subclasses are offered

The subclass choice SHALL list only entries stored as subclasses. Optional features that a book prints as variants of
an existing subclass SHALL NOT be offered as subclasses.

#### Scenario: Ranger archetype

- **WHEN** a 2014 Ranger plans level 3
- **THEN** the archetype choice does not include "Beast Master Companions"

### Requirement: Planning needs no embedding model for exact lookups

The level-up plan SHALL find the advanced class and the hero's current subclass by exact name and edition without an
embedding search. Its option listings SHALL be cached for at most one hour, and the cache SHALL be cleared when a
book is registered, deleted or finishes a job.

#### Scenario: Cold embedding model

- **WHEN** the embedding model is not loaded and a level-up plan is asked for
- **THEN** finding the class and subclass does not call the embedding model

#### Scenario: Book changes

- **WHEN** a book is registered after options were cached
- **THEN** the next plan reads the listings again
