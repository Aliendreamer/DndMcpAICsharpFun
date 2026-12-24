## ADDED Requirements

### Requirement: A changed entry is not overwritten silently

When a History entry changed after the form was opened, saving SHALL write nothing and SHALL say so, with a choice to load the new version or to keep editing. What was
typed SHALL stay until the writer chooses. Saving after "keep editing" SHALL replace the entry.

#### Scenario: Two DMs edit one entry

- **WHEN** a Co-DM saves an entry that the Owner is editing, and the Owner presses Save
- **THEN** the Co-DM's text stays stored, the Owner's text stays in the form, and the notice is shown
