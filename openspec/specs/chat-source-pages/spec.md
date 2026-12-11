# chat-source-pages Specification

## Purpose
Let a player check a chat answer against the printed book: the answer shows the book pages it came from, and the app
opens those pages beside the chat or as the full PDF.

## Requirements

### Requirement: Answers show source page links chosen by the app

The chat SHALL show, under each answer, links to the book pages of that turn's lookup results, chosen by the app without
a model call. A result is eligible only when it carries a book and a printed page. When one or more eligible results'
names appear in the answer as whole words (case-insensitive), the links SHALL be exactly those results; otherwise the
links SHALL be the first three eligible results in lookup order. Links with the same book and page SHALL appear once.
Each link SHALL read the book's short name and the printed page (for example "PHB p. 228").

#### Scenario: Named entry is linked

- **WHEN** the lookups returned Counterspell (PHB p. 228) and Dispel Magic (PHB p. 234) and the answer names only
  Counterspell
- **THEN** the answer shows one link, "PHB p. 228"

#### Scenario: Nothing named falls back to the first three

- **WHEN** the lookups returned five eligible results and the answer names none of them
- **THEN** the answer shows links for the first three results

#### Scenario: No page, no link

- **WHEN** a result has no book or no printed page, or the turn made no lookup
- **THEN** that result gets no link, and an answer with no eligible results shows no links

### Requirement: Source links survive a reload

The chat SHALL save an answer's source links with the answer and show them again when the conversation history is
loaded. Answers saved before this change SHALL load with no links.

#### Scenario: Reloaded history keeps links

- **WHEN** a player reloads the chat page after an answer that showed "PHB p. 228"
- **THEN** that answer shows "PHB p. 228" again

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

### Requirement: Signed-in page image and book PDF routes

The app SHALL serve a book page image and a book's PDF only to signed-in users, identifying the book by its catalog key
and never by a file path. An unknown book, a book with no stored PDF, or a page outside the book SHALL return 404. A
request without a signed-in user SHALL be rejected.

#### Scenario: Signed-in page image

- **WHEN** a signed-in user requests page 229 of book PHB
- **THEN** the response is an image of that page

#### Scenario: Unknown book or page

- **WHEN** a signed-in user requests book "NOPE", or page 9999 of PHB
- **THEN** the response is 404

#### Scenario: Not signed in

- **WHEN** a request for a page image or a PDF has no signed-in user
- **THEN** no image or PDF is returned
