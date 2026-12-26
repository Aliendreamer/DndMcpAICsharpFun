# accessible-pages

## ADDED Requirements

### Requirement: Pages meet WCAG level AA as far as axe can tell

Every page a signed-in user can open SHALL show no fault of WCAG 2.2 levels A and AA in axe.

#### Scenario: The check

- **WHEN** the accessibility class of the browser tests is run
- **THEN** it opens each page with data on it and fails with the page, the rule and the element of each fault

### Requirement: The keyboard is enough

The menu, the tabs, dialogs and the buttons that save SHALL be usable by keyboard alone, with the focus visible.

#### Scenario: A dialog

- **WHEN** a dialog is opened and closed by keyboard
- **THEN** the focus goes into it and comes back to the button that opened it
