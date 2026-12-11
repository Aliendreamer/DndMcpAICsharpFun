# Chat source pages

## MODIFIED Requirements

### Requirement: Page reader panel beside the chat

Clicking a source link SHALL open a reader panel beside the chat showing the printed page as an image. The panel SHALL
offer previous page, next page, close, "Read in book" and "Open book" controls. The browser window SHALL NOT scroll;
only the panel content may scroll. Closing the panel SHALL return the chat to full width.

#### Scenario: Open and step pages

- **WHEN** a player clicks "PHB p. 228" and then "next"
- **THEN** the panel shows the printed page 228, then page 229, while the chat stays visible

#### Scenario: Read in book

- **WHEN** the player clicks "Read in book" in the panel showing PHB page 229
- **THEN** the app's reader opens the Player's Handbook at page 229

#### Scenario: Open the whole book

- **WHEN** the player clicks "Open book" in the panel showing PHB page 229
- **THEN** a new browser tab opens the Player's Handbook PDF at that page
