## MODIFIED Requirements

### Requirement: News page shows official D&D headlines

The system SHALL provide an authorized `/news` page, linked from the sidebar, with one band per configured news source
(by default D&D Beyond, EN World, Wargamer, Bell of Lost Souls, Polygon), in that order. Each band SHALL show the
source name linking to its news page and its latest headlines, newest first, each with headline, date and a tag of
News, Playtest or New book, opening the article in a new tab. A link SHALL be shown only when its host is the source's
own domain. The page SHALL fit the window height and SHALL NOT scroll; headlines that do not fit SHALL be hidden whole,
never cut. A source with a title filter SHALL show only items whose title matches it.

#### Scenario: A playtest post

- **WHEN** the D&D Beyond feed has an item titled "Designer Insights from Unearthed Arcana: Underdark Options 3"
- **THEN** it is shown in the D&D Beyond band with the tag Playtest and a link to its D&D Beyond article

#### Scenario: Warhammer posts are left out

- **WHEN** the Bell of Lost Souls feed has "Warhammer 40K: The Warbringer Battle Titan" and "D&D: Trying To Make Healing
  Paladins A Thing"
- **THEN** only the D&D post is shown in its band

### Requirement: The feed stays light and survives outages

Each source SHALL be read only when the page needs it and kept in memory for 3 hours, independently of the others.
When a read fails, its band SHALL show the last good list; a source with nothing to show SHALL be left out and named in
a short muted note. The page SHALL NOT throw when any or all sources fail.

#### Scenario: One site is down

- **WHEN** Polygon cannot be reached and has never been read
- **THEN** the other bands are shown and a note says Polygon can't be reached right now

#### Scenario: D&D Beyond is down

- **WHEN** a D&D Beyond read fails after an earlier one succeeded
- **THEN** the D&D Beyond band shows the earlier items
