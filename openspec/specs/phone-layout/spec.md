# phone-layout Specification

## Purpose
How every page behaves on a phone, upright or sideways: one menu, one scrolling page, sizes for a finger, and the rarely used actions out of the way.

## Requirements

### Requirement: A phone on its side is a phone

A screen 820 px wide or narrower, or 500 px high or lower, SHALL get the phone layout on every page.

#### Scenario: Turned sideways

- **WHEN** a page is opened at 844 by 390 pixels
- **THEN** it has the phone layout and no sidebar column

### Requirement: Content is never squeezed away

On a phone layout a page SHALL scroll as one below the top bar, and the window itself SHALL NOT scroll. An inner area SHALL scroll on its own
only in the chat, the book reader, the Game table's fight list on an upright phone and a picker of a long list, and SHALL then show at least
200 px or its whole content.

#### Scenario: Hero sheet on a small phone

- **WHEN** a hero is opened at 360 by 640 pixels
- **THEN** scrolling the page moves the header away and the sheet uses the whole height

#### Scenario: Typing with the keyboard open

- **WHEN** a field is focused and only 400 px of height are left
- **THEN** the field and the button that uses it can both be scrolled into view

### Requirement: The Game table is playable on a phone

At 390 by 844 and 360 by 640 the table's tabs, "Next turn" and the current fighter's name SHALL be in the first screen. At 844 by 390 every
fighter and every control of a running fight SHALL be reachable by scrolling the page, with the tabs staying in view. The dice buttons and
"Roll" SHALL fit one screen on an upright phone.

#### Scenario: Running fight on its side

- **WHEN** a DM runs a fight at 844 by 390 pixels
- **THEN** a whole fighter with its Hit and Heal can be seen at once

### Requirement: The hero page starts with the hero

On a phone layout the hero page SHALL keep its rarely used actions behind one "More" control, and the tabs and the start of the chosen tab
SHALL be in the first screen at 390 by 844.

#### Scenario: Taking damage

- **WHEN** a player opens the hero page on a phone
- **THEN** the hit points and "Damage" are visible without scrolling

### Requirement: Controls can be hit with a finger

On a touch screen every button, link that stands alone, tab, select, field, tick box with its label and number arrow SHALL have a touch area of
at least 44 by 44 px. A desktop with a mouse SHALL look as before.

#### Scenario: Initiative arrows

- **WHEN** a DM changes a fighter's initiative on a phone
- **THEN** each arrow is at least 44 by 44 px

### Requirement: Text can be read and typed without zooming

On a phone layout no text SHALL be under 14 px, and every field a person types or picks in SHALL use at least 16 px.

#### Scenario: Focusing a field

- **WHEN** a field is focused on a phone
- **THEN** its text is at least 16 px

### Requirement: Every destination is named

On a phone layout the top bar SHALL hold only a "Menu" button and the app's name, and no row of links. "Menu" SHALL open a sidebar that lists
every page the user may open by name, one below the other, then the signed-in user, "Change password" and "Logout". The sidebar SHALL close on
a tap beside it, on Escape, on its close button and after going to a page. While it is open, the page behind it SHALL NOT take taps or focus.

#### Scenario: Finding Maps

- **WHEN** a user opens "Menu" on a phone and taps "Maps"
- **THEN** the maps page opens and the sidebar is closed

#### Scenario: Closing without choosing

- **WHEN** the user taps beside the open sidebar or presses Escape
- **THEN** it closes, the page is as it was, and "Menu" has the focus again

#### Scenario: Not an admin

- **WHEN** a user without the admin role opens the sidebar
- **THEN** "Admin" is not listed

### Requirement: Nothing is only on hover

Information a user needs SHALL be readable by tapping or as visible text.

#### Scenario: How a number is worked out

- **WHEN** a user taps the "i" beside a number
- **THEN** the explanation is shown
