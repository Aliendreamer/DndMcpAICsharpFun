# canonical-name-normalizer Specification

## Purpose
TBD - created by archiving change canonical-name-normalizer-csharp. Update Purpose after archive.

## Requirements

### Requirement: D&D title-case algorithm

The title-case conversion (`EntityNameNormalizer`) SHALL:

- Capitalize the first letter of every word except articles and prepositions (`of, the, a, an, in, on, at, to, and, or, but, for, nor`) unless the word starts the name.
- Capitalize the first letter after a hyphen.
- Correct apostrophe-S: `'S` → `'s` (e.g., `TASHA'S` → `Tasha's`).
- Preserve a curated allowlist of D&D acronyms in their canonical casing (`NPC, NPCs, PC, PCs, DM, GP, SP, CP, PP, EP, XP, HP, AC, DC, CR, AoE, D&D`): a word matching the allowlist case-insensitively SHALL be emitted in its allowlist casing rather than lowercased.

#### Scenario: Small word lowercased

- **WHEN** converting `"CIRCLE OF SPORES"`
- **THEN** the result SHALL be `"Circle of Spores"` (not `"Circle Of Spores"`)

#### Scenario: First word is a small word

- **WHEN** converting `"OF MICE AND MEN"`
- **THEN** the result SHALL be `"Of Mice and Men"` (first word capitalized regardless)

#### Scenario: Apostrophe corrected

- **WHEN** converting `"TASHA'S CAULDRON"`
- **THEN** the result SHALL be `"Tasha's Cauldron"` (not `"Tasha'S Cauldron"`)

#### Scenario: Acronym preserved

- **WHEN** converting `"750 GP ART OBJECTS"`
- **THEN** the result SHALL be `"750 GP Art Objects"` (not `"750 Gp Art Objects"`)

### Requirement: Python script and tests removed

The file `scripts/normalize_canonical_names.py` and `tests/test_normalize_names.py` SHALL be deleted. The project SHALL have no Python runtime dependency.

#### Scenario: No Python files remain

- **WHEN** the implementation is complete
- **THEN** `scripts/normalize_canonical_names.py` SHALL NOT exist in the repository
- **AND** `tests/test_normalize_names.py` SHALL NOT exist in the repository
