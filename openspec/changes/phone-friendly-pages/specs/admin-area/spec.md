## MODIFIED Requirements

### Requirement: Admin pages fit one screen

On a desktop, admin pages SHALL follow the app's no-page-scroll rule: the window does not scroll; only a long list inside a tab scrolls. On a
phone layout (see `phone-layout`) the admin page SHALL scroll as one below the top bar, and the Users and Books lists SHALL show one card per
row with every value labelled.

#### Scenario: Long user list

- **WHEN** the Users tab lists more users than fit on a desktop screen
- **THEN** only the list scrolls, not the page

#### Scenario: Users on a phone

- **WHEN** an admin opens the Users tab at 390 pixels wide
- **THEN** each user is a card with whole words, and every action is inside the screen
