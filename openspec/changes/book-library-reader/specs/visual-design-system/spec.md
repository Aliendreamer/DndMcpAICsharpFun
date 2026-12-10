# Visual design system

## ADDED Requirements

### Requirement: One matching icon set

Navigation icons SHALL come from one matching line-icon set served by the app itself, and SHALL take their colour from
the theme. Emoji SHALL NOT be used as navigation icons. Icons SHALL be hidden from screen readers where a text label
is present.

#### Scenario: Sidebar icons match

- **WHEN** the sidebar is shown
- **THEN** every entry has an icon of the same style, and the active entry's icon takes the ember colour with its label

#### Scenario: Icons work offline

- **WHEN** the app is served with no internet access
- **THEN** the icons still render
