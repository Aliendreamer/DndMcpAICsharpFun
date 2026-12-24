# Spec Delta

## MODIFIED Requirements

### Requirement: Per-campaign play page hosts the table-play tools

The system SHALL provide an authorized play page at `/campaigns/{id}/table` that resolves the
signed-in user from the `NameIdentifier` claim, gates access by the caller's campaign role (redirecting when
the caller cannot see the campaign), and hosts the dice roller, campaign log, and the
initiative tracker together for the Owner and Co-DMs. A Player SHALL see the players' fight
view, the dice roller and the campaign log; a Viewer SHALL see the players' fight view and the campaign log. The campaign detail page SHALL link to it and SHALL NOT embed those
table-play tools itself.

#### Scenario: The owner reaches the play page

- **WHEN** the campaign owner or a Co-DM navigates to `/campaigns/{id}/table`
- **THEN** the page SHALL render the dice roller, campaign log, and initiative tracker

#### Scenario: A non-owner is redirected

- **WHEN** a user who cannot see the campaign (not a member of a private campaign) navigates to its play page
- **THEN** access SHALL be denied by redirect and no combat data SHALL be shown
