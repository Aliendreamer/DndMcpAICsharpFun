## ADDED Requirements

### Requirement: Builds page lists popular builds with filters

The system SHALL provide an authorized `/builds` page, linked from the sidebar, listing popular builds by name with
edition, classes and tags, filterable by edition (`2014`/`2024`), class (a build matches every class it uses) and tag.
Choosing a build SHALL show its summary, source link (opening in a new tab), progression table (character level,
class and class level, gains or picks) and "how it works".

#### Scenario: Filtering by class finds multiclass builds

- **WHEN** the user filters by Warlock
- **THEN** both the Sorlock (Sorcerer + Warlock) and the Hexadin (Paladin + Warlock) are listed

#### Scenario: Every starting build reaches level 20

- **WHEN** any build from the starting list is shown
- **THEN** its progression table's last row is character level 20

#### Scenario: Filtering by tag

- **WHEN** the user filters by the tag `BG3`
- **THEN** only builds tagged `BG3` are listed

### Requirement: Builds page fits one screen, stacked vertically

The builds page SHALL be laid out vertically and fit the window height: filters, then the builds as compact cards in a
short band, then the chosen build filling the remaining height. The page SHALL NOT scroll; the band and the detail
scroll inside themselves when their content is longer.

#### Scenario: A long build on a laptop screen

- **WHEN** the user picks a build with a 14-row table at 1280×800
- **THEN** the window does not scroll and the build's detail scrolls inside its own area

### Requirement: Admins manage builds

The system SHALL let users with the `dnd-admin` role add, edit and delete builds from the page, with every field
editable and progression rows added or removed; delete SHALL ask for confirmation. Other users SHALL NOT see these
controls, and the service SHALL refuse writes from non-admins. A build SHALL have a unique short name, an edition of
exactly `2014` or `2024`, at least one class, and a source URL that is an absolute `http` or `https` link.

#### Scenario: A bad source link is refused

- **WHEN** an admin saves a build whose source URL is `javascript:alert(1)`
- **THEN** the build is not saved and the form shows why

### Requirement: Starting list is seeded without overwriting

On startup the system SHALL add every build from `Data/popular-builds.json` whose short name it has never seeded
before, and SHALL record each seeded short name. It SHALL NOT change builds already present, and SHALL NOT re-add a
seeded build that an admin deleted or whose short name an admin changed.

#### Scenario: An admin edited a seeded build

- **WHEN** an admin has changed the Sorlock's summary and the app restarts
- **THEN** the Sorlock keeps the admin's summary

#### Scenario: An admin deleted a seeded build

- **WHEN** an admin has deleted the Polearm Sentinel and the app restarts
- **THEN** the Polearm Sentinel is not added again
