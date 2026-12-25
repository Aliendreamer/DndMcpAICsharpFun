# canonical-data-gap-audit Specification

## Purpose
A read-only console tool compares our book data with other projects' data, field by field, and reports what we may be missing; nothing is filled automatically.

## Requirements

### Requirement: A field-by-field gap report against other projects

A `Tools/` console SHALL compare `books/canonical` entities against the Foundry, Aurora and both MPMB sources, matching by entity type, name and edition, and
emit a report that says per source, type and field how often we hold the same value, a different value, or nothing. It SHALL NOT change any entity.

#### Scenario: A field we are missing

- **WHEN** a source has a value for a mapped field that our matching entity leaves empty
- **THEN** the report lists that type and field as added by that source, with the count and a sample

#### Scenario: Read-only

- **WHEN** the console runs
- **THEN** `books/canonical` and the source files are unchanged and the report is the only output

#### Scenario: Unmatched or ambiguous entities

- **WHEN** a source entity has no match, or more than one, in our corpus for its edition
- **THEN** it is listed as unmatched or ambiguous and produces no field gap

#### Scenario: Not a gap

- **WHEN** our entity is declined, the field was removed by a review, or the value is held in a file list or under another field
- **THEN** the report does not offer it as added

### Requirement: Licences recorded and only facts shown

The report SHALL record each source's licence: Foundry content CC-BY-4.0 with credit required, Aurora none stated, safety-orange none stated, the MPMB record
sheet GPL-3.0. For Aurora and both MPMB sources it SHALL show only entity names and scalar facts. The console SHALL NOT execute any source file.

#### Scenario: Credit-required source

- **WHEN** a gap is drawn from Foundry content
- **THEN** the report marks it CC-BY-4.0 and says that using it requires credit

#### Scenario: Text in an unlicensed or GPL source

- **WHEN** a value from Aurora or an MPMB source is prose
- **THEN** the report does not quote it

#### Scenario: Code in a JavaScript source

- **WHEN** a JavaScript source holds a function or another non-literal value
- **THEN** the console skips and counts it without running it

### Requirement: The comparison is repeatable

The console SHALL take the source folders and the types and fields to compare as arguments. It SHALL NOT download, clone or commit source data.

#### Scenario: Re-run

- **WHEN** the operator updates a source folder and runs the console again with the same arguments
- **THEN** it writes a fresh report

#### Scenario: Missing source folder

- **WHEN** a given folder is missing or yields no entry
- **THEN** the console fails with the reason and writes no report

### Requirement: What is not compared is said

The report SHALL state that feature use counts and prose are not compared, and count per source the keys and values it read but did not compare.

#### Scenario: An unmapped key

- **WHEN** a source entry has a key the reader does not map
- **THEN** the report counts it under read but not compared
