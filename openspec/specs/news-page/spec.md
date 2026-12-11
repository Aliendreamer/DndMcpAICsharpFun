# news-page Specification

## Purpose
TBD - created by archiving change news-page. Update Purpose after archive.

## Requirements

### Requirement: News page shows official D&D headlines

The system SHALL provide an authorized `/news` page, linked from the sidebar, listing at most 20 items from the
configured D&D Beyond feed, newest first, each with headline, date, a plain-text summary and a tag of News, Playtest or
New book, linking to the article on D&D Beyond in a new tab. Only `www.dndbeyond.com` links SHALL be shown.

#### Scenario: A playtest post

- **WHEN** the feed has an item titled "Designer Insights from Unearthed Arcana: Underdark Options 3"
- **THEN** it is shown with the tag Playtest and a link to its D&D Beyond article

### Requirement: The feed stays light and survives outages

The feed SHALL be read only when the page needs it and kept in memory for 3 hours. When a read fails, the page SHALL
show the last good list with a note, or a message when there is none, and SHALL NOT throw.

#### Scenario: D&D Beyond is down

- **WHEN** a read fails after an earlier one succeeded
- **THEN** the earlier items are shown with a note that the news could not be refreshed
