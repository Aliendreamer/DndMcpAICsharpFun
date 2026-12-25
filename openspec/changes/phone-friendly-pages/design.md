## Context

`wwwroot/app.css` has one stylesheet for every page. Phone rules sit under `max-width: 820px` (some under 900 or 480). `body` is exactly the
window's height and never scrolls; `.main-content` scrolls; most pages then fill `.main-content` with `flex: 1 1 0; min-height: 0`, so only an
inner list scrolls. That is right on a desktop and is the cause of the worst phone problems.

Measured with a script on an emulated phone (390x844, 360x640, 844x390, and 390x400 as a stand-in for an open keyboard), signed in as an admin.
It is not a real phone: no real keyboard, no iOS zoom, no thumbs.

| Where | Measured |
| --- | --- |
| Hero sheet, visible area of the list | 341 px at 390x844, 137 and 22 px at 360x640, 55 and 0 px at 844x390, 0 px at 390x400 |
| Game table, fight list, phone on its side | 9 px for 781 px of content |
| Admin Users list | about 139 px at 390x844, 0 px at 360x640 and 844x390 |
| Admin Books | name column one letter wide; 20 rows of buttons 32 px wide and up to 164 px high |
| Top bar | 102 px high; 11 icon links of 29x36; "Change password" and "MCP access" share one icon |
| Number arrows | 24x14; 12x19 on a fighter's initiative |
| Typed fields | 13.5 px (chat 15 px) |
| Other small targets | "End session" 77x20, info "i" 16x16, source chips 93x20, breadcrumbs 14 px high, tabs 35 px |
| Main action far down | encounter "Save" at 2244 px; new hero "Create hero" at 1971 px of 3029 |

## Goals / Non-Goals

Goals: every page usable on a phone, play first (Game table, hero page, dice, rests); shared rules rather than page-by-page fixes.
Non-goals: a mobile app, offline use, gestures such as swipe, a new look, the sign-in address for phones on the network.

## Decisions

### 1. One compact-screen query

`@media (max-width: 820px), (max-height: 500px)` for layout; `@media (pointer: coarse)` for sizes. Every existing `max-width: 820px` block moves
to the first one (CSS has no variables in media queries, so a short comment at the top of `app.css` names it; the last task checks by hand that no
other layout width was added). The `min-width: 821px` blocks get the matching `and (min-height: 501px)`.

### 2. The page scrolls as one

On a compact screen the fit-to-screen containers (`.hero-detail`, `.sheet-columns`, `.tab-grid`, `.sim-layout`, `.levelup-wizard`,
`.hero-create-layout`, `.builds-layout`, `.builds-list`, `.scratch-*`, `.campaign-maps`, `.admin-page`, `.admin-body`, `.quality-page`,
`.campaign-detail` tabs) become `flex: none; overflow: visible; max-height: none`. `.main-content` is then the one scroller and the tab row is
`position: sticky`. Kept as they are: chat messages, the book reader, and pickers with hundreds of rows (monsters, items, spells), which keep a
list of half the screen, but at least 200 px, under their search box. This also lets the browser bring a focused field above the keyboard.

Alternative rejected: keep fit-to-screen and shrink every header. It still leaves nothing on a phone on its side.

### 3. Game table and hero page

Game table: breadcrumbs hidden, title, session name, "End session" and the avatars in one wrapping line; the fight's title and "Next turn" in one
row. In portrait the fighter list stays the scroller (it works: 372 px at 390x844, 191 px at 360x640 before this change, more after). When the
screen is low, the page scrolls and the tab row and "Next turn" stick. The Dice tool keeps the felt no higher than 140 px so the die buttons and
"Roll" are in one screen.

Hero page: Edit stays; "Delete hero", "Copy to campaign", "Move to campaign", "Give magic item", "Mark dead" and "Link a build" go into one
"More" button that shows and hides them (not `<details>`: closed, it would hide them on the desktop too), so the tabs and "Now" start in the first screen.

### 4. Sizes

Under `pointer: coarse`: `.btn`, `button`, `.page-tab`, `select`, text inputs, checkbox and radio labels, `summary`, `.pick-row`,
`.source-chip`, log delete buttons and the dots and steps of "Now" get `min-height: 44px; min-width: 44px`. Where the look must stay small (the
info "i", chips, breadcrumbs) the hit area grows with padding or a `::after`, not the drawing. Number fields put the arrows side by side,
44 px each (`.num-field`, `.num-arrows`, `NumberArrows.razor` unchanged). `--fs-xs` and `--fs-sm` are raised to 14 and 15 px inside the compact
query, and inputs, selects and textareas get 16 px.

### 5. Menu

In `MainLayout.razor` the compact top bar holds only a "Menu" button (icon and word) and the app's name; there is no
horizontal menu. "Menu" opens the **sidebar**: the desktop's menu, the same pages by name one below the other in the same order, sliding in from the left over the page, with the user's name,
"Change password" and "Logout" at its end. It closes on a tap beside it, on Escape, on its close button and after going to a page. While it is
open the page behind it takes no taps and no keyboard focus; closing it gives the focus back to "Menu". It is the one list of pages for both
layouts, so a new page is added once. With reduced motion it appears without sliding. This removes the two-row bar (about 50 px back) and the
identical icons.

### 6. Admin lists

`AdminUsers.razor` and `AdminBooks.razor` cells get `data-label`; in the compact query the table rows are drawn as cards (label and value,
buttons wrapping). Other admin tabs only take the shared rules. Eval's run table may scroll sideways inside its own box.

### 7. Hover

`title` text that carries information ("Show players everything", "Played by ...", the eval badges) is also visible text or an `InfoTip`.
`InfoTip` opens on focus as well as `:focus-visible`, so a tap shows it.

## What a program can check again

Browser tests (roadmap 57) could run these over the routes at the four sizes; this change does not specify them.

- No element is wider than the screen; `.main-content` never scrolls sideways.
- No scroll area shows less than 200 px (or less than its content when that is smaller).
- No scroll area sits inside another, except the listed pickers.
- Every control is 44x44 on a touch screen; every typed field 16 px; no text under 14 px.
- Every button and link has a name.
- "Next turn", "Roll", "Damage"/"Heal" are inside the first screen.

## Risks

- Raising sizes makes pages longer; the sticky tabs and the hero page's "More" offset that.
- Moving the 820 px blocks touches many rules; the desktop pages need one look afterwards at 1280 px.
- Player and viewer screens were not checked (one account); check them with a second user when building.
- Real keyboard and iPhone behaviour stay unproven until someone uses a real phone.

## Decided by the owner (2026-12-25)

- On a phone the whole page scrolls; desktop pages still fit one screen.
- The menu: a sidebar with every page, "to make navigation easier", "not horizontal". No row of links or icons at the top.
- Bigger controls and text on phones and touch screens; the desktop stays as it is.
- Users and Books as one card per row.
