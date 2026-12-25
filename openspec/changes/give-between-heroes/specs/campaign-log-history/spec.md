# campaign-log-history

## ADDED Requirements

### Requirement: What heroes give each other is logged

Each finished gift between heroes SHALL write one log entry with the giving hero, the receiving hero, and the item with
its number or the coins. It SHALL be written together with the gift or not at all, belong to the open session if there is
one, and stay readable after a hero is renamed, leaves or is deleted. The entry of a secret item SHALL be read only by
the receiving hero's owner, the Owner, Co-DMs and admins until it is revealed.

#### Scenario: An open gift

- **WHEN** Mira gives Tom 3 potions of healing during a session
- **THEN** the log and the session's journal say that Mira gave Tom 3 potions of healing

#### Scenario: A secret gift

- **WHEN** a secret item is given
- **THEN** the other players' log shows nothing, not even that there is an entry
