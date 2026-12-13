## REMOVED Requirements

### Requirement: Flag unknown extra entities for review
**Reason**: POST /admin/books/{id}/flag-unknown-entities is removed.
**Migration**: Read the `extraUnknown` list from entity-recall and resolve entities on the Review page.

### Requirement: DMG is re-extracted fresh and brought to recall parity
**Reason**: It relied on extract-entities, backfill-entities and flag-unknown-entities, which are removed.
**Migration**: Use POST /admin/books/{id}/extract-programmatic, then entity-recall and canonical validate.

## MODIFIED Requirements

### Requirement: Type-parameterized 5etools recall check

The system SHALL provide `GET /admin/books/{id}/entity-recall?type={type}` that, for a book with a
`FivetoolsSourceKey`, diffs the book's canonical entities of the requested type against the book's
source-filtered 5etools roster for that type, and reports `present`, `missing`, `extra`, and the
`grounded` vs `backfilled` counts of existing entities. Supported `type` values are `Monster`, `Spell`,
`MagicItem`, and `God`. A book with no `FivetoolsSourceKey` MUST yield an empty no-op result.

#### Scenario: Recall reports gaps for the requested type

- **WHEN** `entity-recall?type=MagicItem` runs for the DMG and the 5etools `DMG` magic-item roster
  contains an item missing from `dmg14.json`
- **THEN** that item name is reported under `missing`, and the response includes the `present`,
  `grounded`, and `backfilled` counts for MagicItem entities

#### Scenario: Unsupported type is rejected

- **WHEN** a recall request is made with `type=Plane` (or any type outside the supported set)
- **THEN** the endpoint returns HTTP 400 and performs no work

#### Scenario: Homebrew book is a no-op

- **WHEN** the book has no `FivetoolsSourceKey`
- **THEN** the recall check reports nothing

### Requirement: Type-generic gap-only backfill via per-type providers

The system SHALL provide per-type 5etools backfill providers that expose a book's authoritative 5etools roster
for a type (Monster, Spell, MagicItem, God and the other supported types) and project each roster entry to the
canonical `*Fields` shape for its type (Monster/Spell preserving the existing projection; MagicItem to
`MagicItemFields`, God to `GodFields`), marked `dataSource: "5etools-backfill"`. These providers SHALL be used
as a service by the recall check, the coverage report, the `FivetoolsCoverage` health check and canonical
validation. No HTTP route SHALL append provider output to a canonical file (`POST /admin/books/{id}/backfill-entities`
is removed). Any materialization of provider output MUST be gap-only (never overwrite or duplicate an existing
canonical entity) and a previously extracted entity that also exists in the roster MUST NOT be replaced by a
5etools-sourced one.

#### Scenario: Missing roster entity is backfilled

- **WHEN** the DMG canonical is missing a MagicItem that exists in the 5etools `DMG` roster
- **THEN** the MagicItem provider projects it as a `MagicItemFields` entity marked `dataSource:"5etools-backfill"`, and the recall check reports it under `missing`

#### Scenario: Backfill is gap-only and idempotent

- **WHEN** every roster spell is already present in the canonical
- **THEN** the Spell provider contributes no gaps and no duplicates are created

#### Scenario: Grounded entity is preserved

- **WHEN** an entity was already extracted from the PDF and also exists in the roster
- **THEN** it is never replaced by a 5etools-sourced one

#### Scenario: The backfill route is gone

- **WHEN** `POST /admin/books/{id}/backfill-entities` is requested, with or without `type`
- **THEN** the application returns HTTP 404

### Requirement: Templated +N magic-item variants are expanded into the MagicItem roster

The MagicItem roster SHALL include, in addition to the concrete `items.json` magic items, the templated
variants generated from `magicvariants.json`: for each `magicvariant`, the base items matching its `requires`
predicates (and not its `excludes`) produce a synthetic magic item named `namePrefix + baseName + nameSuffix`,
carrying the variant's `inherits` source, rarity, attunement, and `entries` with `{=placeholder}` tokens
substituted from the inherited scalar fields. Each synthetic item MUST carry `source` = its `inherits.source`
so the recall check filters and categorizes it like any other roster item. Projected variants MUST be marked
`dataSource:"5etools-backfill"`.

#### Scenario: A missing +N weapon is matched and backfilled

- **WHEN** the DMG canonical is missing "+1 Longsword" and the `+1 Weapon` variant (source DMG) applies to the
  Longsword base item
- **THEN** the recall check counts "+1 Longsword" in the DMG roster, and the MagicItem provider projects it as a MagicItem
  (rarity uncommon, `{=bonusWeapon}` rendered as "+1" in its Description) marked `dataSource:"5etools-backfill"`

#### Scenario: An extracted +N item is categorized as known, not unknown

- **WHEN** the extraction produced a "+2 Shield" entity and a matching variant exists in 5etools (under any source)
- **THEN** the recall check reports it under `extraOtherSource` (or present, if the book's own source), never
  `extraUnknown`
