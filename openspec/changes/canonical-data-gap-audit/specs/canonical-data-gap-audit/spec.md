## ADDED Requirements

### Requirement: A field-by-field gap report against the other projects

A `Tools/` console SHALL compare `books/canonical` entities against the Foundry, Aurora and MPMB sources of the matching edition, field by field within each
entity type, and emit a report classifying each field as already held, added by a source (we are empty), or disagreeing. The report SHALL group by type and
field with a count, the source, and a short sample, so the owner can decide a whole field at once. It SHALL NOT change any entity.

#### Scenario: A field we are missing

- **WHEN** a source has a value for a field that our matching entities leave empty
- **THEN** the report lists that type and field as added-by-source, with the source, the count and a sample

#### Scenario: Read-only

- **WHEN** the console runs
- **THEN** `books/canonical` is unchanged and the report is the only output

#### Scenario: Unmatched entities

- **WHEN** a source entity has no name match in our corpus for its edition
- **THEN** it is listed as unmatched, not force-matched into a field gap

### Requirement: Each source's licence is recorded

The report SHALL record each source's licence beside its data: Foundry (CC-BY-4.0, credit required), Aurora (no licence stated), MPMB (per its repo). A gap
drawn from a source SHALL carry that source's licence so a use decision carries it too.

#### Scenario: Credit-required source

- **WHEN** a gap is drawn from Foundry content
- **THEN** the report marks it CC-BY-4.0 and notes that using it requires credit

#### Scenario: Unlicensed source

- **WHEN** a gap is drawn from Aurora
- **THEN** the report marks it as no licence stated, so the owner can weigh the risk

### Requirement: The comparison is repeatable

The console SHALL take the scratch source paths and the types and fields to compare as arguments, so a later run against updated sources is one command. It
SHALL NOT clone or commit source data into the repository itself.

#### Scenario: Re-run

- **WHEN** a source is updated and the console is run again with the same arguments
- **THEN** it produces a fresh gap report without any change to the repository's source data
