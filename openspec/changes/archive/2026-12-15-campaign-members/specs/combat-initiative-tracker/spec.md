## MODIFIED Requirements

### Requirement: Combat persistence is ownership-scoped

The `CombatRepository` SHALL scope every read and command by `CampaignId` and the caller's campaign role
(`CampaignAccess`, enforced again by row-level security), and combat-targeted commands additionally by the combat
`Id`. Reads SHALL return a campaign's combats only to its Owner, its Co-DMs and admins. `AddCombatantAsync`,
`UpdateCombatantAsync`, `RemoveCombatantAsync`, `AdvanceTurnAsync`, `EndAsync`, and `DeleteAsync` SHALL affect a combat
only when the caller is the campaign's Owner or a Co-DM, the combat belongs to the given campaign and the campaign is
not archived; otherwise no row SHALL change and its contents SHALL NOT be returned or modified.

#### Scenario: Only the caller's combats are returned

- **WHEN** `GetActiveAsync(campaignId, userId)` or `GetHistoryAsync(campaignId, userId)` is called
- **THEN** it SHALL return that campaign's combats when the caller is its Owner or a Co-DM, and none otherwise

#### Scenario: Another user's combat cannot be mutated

- **WHEN** any command is called by a user who is not the campaign's Owner or a Co-DM, or against a combat of another campaign
- **THEN** no row SHALL be changed and the combat SHALL remain unchanged

### Requirement: Per-campaign play page hosts the table-play tools

The system SHALL provide an authorized play page at `/campaigns/{id}/table` that resolves the
signed-in user from the `NameIdentifier` claim, gates access by the caller's campaign role (redirecting when
the caller cannot see the campaign), and hosts the dice roller, encounter panel, campaign log, and the
initiative tracker together for the Owner and Co-DMs. A Player SHALL see the dice roller and the campaign log; a
Viewer SHALL see only the campaign log. The campaign detail page SHALL link to it and SHALL NOT embed those
table-play tools itself.

#### Scenario: The owner reaches the play page

- **WHEN** the campaign owner or a Co-DM navigates to `/campaigns/{id}/table`
- **THEN** the page SHALL render the dice roller, encounter panel, campaign log, and initiative tracker

#### Scenario: A non-owner is redirected

- **WHEN** a user who cannot see the campaign (not a member of a private campaign) navigates to its play page
- **THEN** access SHALL be denied by redirect and no combat data SHALL be shown

## ADDED Requirements

### Requirement: The DM's end-of-fight HP is saved on every hero in the fight

Ending a fight SHALL save the HP the Owner or Co-DM approved onto every hero in it, other players' heroes included. The
save SHALL go through the database function `app_save_fight_hp`, which SHALL refuse callers other than the campaign's
Owner or Co-DM, ended fights, archived campaigns and heroes no longer in the campaign, and SHALL change only the hero's
current hit points in a new snapshot. A hero whose HP could not be saved SHALL be named on the page.

#### Scenario: The DM ends a fight with another player's hero in it

- **WHEN** the Owner or a Co-DM approves 3 HP for a player's hero and ends the fight
- **THEN** the hero's latest snapshot SHALL have 3 current hit points and be otherwise unchanged

#### Scenario: Others cannot set a hero's fight HP

- **WHEN** a Player, a Viewer or a non-member calls the save for a combatant
- **THEN** it SHALL be refused and no snapshot SHALL be added
