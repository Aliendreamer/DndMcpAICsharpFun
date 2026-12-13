## MODIFIED Requirements

### Requirement: The fill runs automatically after extraction and cannot silently decay

The field-fill SHALL run automatically when `extract-programmatic` completes for a book with a 5etools source
key, merging into the same canonical extraction just wrote. Because the 5etools data and the allowlist are
fixed, a re-run of `extract-programmatic` that regenerates the canonical SHALL be followed by the fill
re-deriving the identical result, so the structured fields are never durably lost.

#### Scenario: A forced re-extract does not drop the fill

- **WHEN** `extract-programmatic` regenerates a book's canonical
- **THEN** the auto-run fill SHALL re-add the same allowlisted structured fields, leaving the book's canonical structurally equivalent to before the re-run
