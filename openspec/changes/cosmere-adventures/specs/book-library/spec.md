# book-library

## ADDED Requirements

### Requirement: Only admins see an adventure

The Library SHALL show an adventure only to an admin. For everyone else the book SHALL be as if it were not there: not in the list, not by its
address, and none of its page pictures. The adventure pages of a magazine SHALL be hidden in the same way, while its other pages stay.

#### Scenario: A player looks at the Library

- **WHEN** a player who is no admin opens the Library
- **THEN** no adventure is in the list

#### Scenario: A direct address

- **WHEN** a player opens the address of an adventure, of one of its page pictures or of its cover
- **THEN** the answer is the same as for a book that does not exist

#### Scenario: An admin looks at a user's account

- **WHEN** an admin uses "View as" for a user
- **THEN** no adventure is shown, also none whose pictures the browser showed before

#### Scenario: The adventure in a magazine

- **WHEN** a player reads the second Chasmfiend magazine
- **THEN** the four pages of its adventure say that they are not available, its contents do not lead there, and every other page is shown
