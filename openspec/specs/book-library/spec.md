# book-library Specification

## Purpose
The Library: the list of readable books and the reader that shows their original pages.

## Requirements

### Requirement: Library lists every readable book

The app SHALL offer signed-in users a Library page listing every catalog book that has a stored PDF, each with its
cover (the first page of its PDF) and title. Books SHALL be grouped as 2024 rules, 2014 rules and worlds (setting
books). A book without a stored PDF SHALL NOT be listed. A book that was loaded once SHALL stay listed when a later
reload fails; a book whose only load failed SHALL NOT be listed.

#### Scenario: A failed reload keeps the book

- **WHEN** "Ingest text" fails for a book that was loaded before
- **THEN** the Library still shows it, and Admin ▸ Books says what failed

#### Scenario: Books are grouped with covers

- **WHEN** a signed-in user opens the Library
- **THEN** each registered book appears once, in one of the three groups, with its cover and title

#### Scenario: A book without a PDF is left out

- **WHEN** a catalog book has no stored PDF
- **THEN** the Library does not show it

### Requirement: Books open in a reader showing original pages

Choosing a book SHALL open a reader inside the app showing the book's original pages, from its first PDF page to its
last, covers and unnumbered front pages included. On a wide screen the reader SHALL show two facing pages, with the
cover alone; on a narrow screen it SHALL show one. A page that cannot be loaded SHALL show a message in its place
without breaking the reader. The browser window SHALL NOT scroll.

#### Scenario: Two pages on a wide screen

- **WHEN** a user reads a book on a desktop-width screen
- **THEN** two facing pages are shown side by side

#### Scenario: One page on a phone

- **WHEN** a user reads a book at phone width
- **THEN** one page is shown and the window does not scroll sideways

#### Scenario: Unnumbered front pages are reachable

- **WHEN** a user steps back from a book's first numbered page
- **THEN** the pages before it are shown, back to the cover

#### Scenario: Page fails to load

- **WHEN** a page image cannot be produced
- **THEN** a "page not available" message is shown in its place and the user can still turn pages

### Requirement: Turning pages and zooming

The reader SHALL turn pages with next and previous buttons, with the left and right arrow keys, and by entering a
printed page number. Arrow keys SHALL NOT turn pages while the user types in a field. Turning SHALL stop at the first
and last page, and an entered number outside the book SHALL leave the page unchanged and say so. The reader SHALL load
the pages after the current ones in advance. The user SHALL be able to zoom in and out; a zoomed page SHALL scroll
inside the reader.

#### Scenario: Arrow keys turn pages

- **WHEN** the user presses the right arrow key outside a field
- **THEN** the next pages are shown

#### Scenario: Typing does not turn pages

- **WHEN** the user presses an arrow key inside the entry search box
- **THEN** the pages do not change

#### Scenario: Jump to a printed page

- **WHEN** the user enters 249 in the Monster Manual's page box
- **THEN** the reader shows the page printed 249

#### Scenario: Page number outside the book

- **WHEN** the user enters 9999
- **THEN** the page stays the same and the reader says that page is not in this book

#### Scenario: Last page

- **WHEN** the last page is shown
- **THEN** turning forward does nothing

### Requirement: Reading position is remembered

The app SHALL remember, per user and book, the page last read, and SHALL reopen that book there. A link that names a
page SHALL open that page instead. A book never opened before SHALL open at its cover.

#### Scenario: Reopening a book

- **WHEN** a user left a book at page 120 and opens it again from the Library, on any device
- **THEN** the reader shows page 120

#### Scenario: Positions are private to each user

- **WHEN** two users read the same book
- **THEN** each reopens it at their own page

### Requirement: Contents and entry search

The reader SHALL offer a contents panel with the book's chapters and a search over the names of that book's accepted
entries, showing each entry's name and type. Choosing a chapter or entry SHALL show its page. A book with no known
chapters SHALL show the entry search alone. The panel SHALL be collapsible, and SHALL start collapsed on a narrow
screen.

#### Scenario: Jump to an entry

- **WHEN** the user searches "owlbear" in the Monster Manual and chooses the monster Owlbear
- **THEN** the reader shows the page with the owlbear

#### Scenario: Jump to a chapter

- **WHEN** the user chooses a chapter
- **THEN** the reader shows the chapter's first page

#### Scenario: Book without chapters

- **WHEN** a book has no known chapter list
- **THEN** the panel shows the entry search and no chapter list

#### Scenario: No match

- **WHEN** no entry name matches the search
- **THEN** the panel says nothing was found

### Requirement: Signed-in page images at screen size

The app SHALL serve any page of a book by its position in the PDF, as a compressed image sized for reading or for a
cover, only to signed-in users, identifying the book by its catalog key and never by a file path. An unknown book, a
book with no stored PDF, a page outside the book or an unknown size SHALL return 404. Reading at a normal pace SHALL
NOT use up the user's request allowance for the rest of the app.

#### Scenario: Reading-size image

- **WHEN** a signed-in user requests a page at reading size
- **THEN** the response is a JPEG image of that page at least 1,400 pixels wide

#### Scenario: Not found

- **WHEN** a signed-in user requests an unknown book, page 9999, or an unknown size
- **THEN** the response is 404

#### Scenario: Not signed in

- **WHEN** a request has no signed-in user
- **THEN** no image is returned

#### Scenario: Reading does not block the app

- **WHEN** a user turns a two-page spread every two seconds for a minute
- **THEN** no page request is rejected for rate, and the user's other requests keep their own allowance

### Requirement: Library follows registered and removed books at once

The Library's book list SHALL reflect a book registration, a book deletion or the end of a book job on the next load
of the Library page, without waiting for any cache to expire.

#### Scenario: New book appears

- **WHEN** an admin registers a catalog book's PDF
- **THEN** the next Library load lists that book

#### Scenario: Deleted book disappears

- **WHEN** an admin deletes a book
- **THEN** the next Library load no longer lists it

### Requirement: Entry search rows show their page

Each row in a book's entry search SHALL show the entry's page number after its name and type, so entries with the same
name and type can be told apart.

#### Scenario: Same heading on different pages

- **WHEN** the user searches "regional effects" in the Monster Manual
- **THEN** each "Regional Effects" row shows a different page number
