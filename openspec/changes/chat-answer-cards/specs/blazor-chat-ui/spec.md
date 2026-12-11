## ADDED Requirements

### Requirement: Assistant answers are shown as formatted text

The chat SHALL show an assistant answer's Markdown as formatted headings, bold, lists, tables and links. Raw HTML in an
answer SHALL be shown as text, images SHALL NOT be loaded, and links other than `http`, `https` and in-app ones SHALL
NOT be active. Links outside the app SHALL open in a new tab. The player's own messages SHALL be shown as typed.

#### Scenario: Bold and lists

- **WHEN** an answer contains `**Goblin**` and lines starting with `- `
- **THEN** the chat shows bold text and a bulleted list, without the marks

#### Scenario: Unsafe content

- **WHEN** an answer contains a script tag, an image or a `javascript:` link
- **THEN** no script runs, no image is loaded and the link is not active

#### Scenario: Wide table

- **WHEN** an answer contains a table wider than its bubble
- **THEN** the table scrolls inside the bubble and the window does not scroll
