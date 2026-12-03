# extraction-dmg-2025 Specification

## Purpose
TBD - created by archiving change extractor-dmg-2025. Update Purpose after archive.

## Requirements

### Requirement: 2024 section headings

The extractor SHALL set the heading level of lore and rule sections in 2024 books from the 2024 heading styles, so that
a subsection becomes part of its parent section or its own entry as the book prints it, and the `entry-level` check
does not flag headings that are set as the book's styles intend.

#### Scenario: Dungeon room subsections

- **WHEN** the 2024 Dungeon Master's Guide page with "Guard Posts", "Living Quarters", "Shrines" and "Vaults" is read
- **THEN** those headings are placed at the same level as each other under their parent, and none is flagged
  `entry-level`

### Requirement: 2024 Dungeon Master's Guide bar

The programmatic extraction of the 2024 Dungeon Master's Guide SHALL:

- find every printed magic item (the 5etools `XDMG` roster minus the variants the book prints as one item);
- find the 29 special bastion facilities;
- flag fewer entities for review than the 2014 section reader does on the same book (656), with no flag caused by a
  table header, a sidebar title or a "(Levels N-M)" subtitle read as a possible heading;
- keep every printed line held by some entity, apart from running heads, page numbers, art credits and labels.

#### Scenario: Flags before review

- **WHEN** the 2024 Dungeon Master's Guide is extracted programmatically
- **THEN** fewer than 656 entities need review, and none is flagged because of a table header, sidebar title or
  level-range subtitle line

### Requirement: Other books unchanged

The 2024 section reader and the facility layout SHALL NOT change the extraction of any 2014 book. The 2024 Player's
Handbook and Monster Manual SHALL change only in which sections are flagged for review or where a section's heading
level is corrected, without losing any held line.

#### Scenario: 2014 books

- **WHEN** the fingerprint check runs over the 2014 books
- **THEN** no 2014 book's fingerprint changes
