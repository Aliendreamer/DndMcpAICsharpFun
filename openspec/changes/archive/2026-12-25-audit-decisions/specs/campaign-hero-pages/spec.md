## MODIFIED Requirements

### Requirement: The campaign page puts the party first

The campaign page SHALL show the campaign's name, setting, rules year at the top, with a link to the Game table for those who do not start sessions, followed by
tabs for Party, Notes, Maps, Players and Settings & books, each shown and enabled by the caller's role: Players for the
Owner (edits) and Co-DMs (read), Settings & books for the Owner only, and no write action for a Viewer or in an archived
campaign, which shows the banner "Archived — its DM's account was removed." The Party tab SHALL be open when the page
loads. A warning that no rulebooks are selected SHALL be visible on every tab.

#### Scenario: Opening a campaign

- **WHEN** the owner opens a campaign
- **THEN** its heroes are shown, and the book list is not

#### Scenario: Changing settings

- **WHEN** the owner opens Settings & books and changes the setting, edition or a book
- **THEN** the change is saved as before and the header shows the new setting and rules year
