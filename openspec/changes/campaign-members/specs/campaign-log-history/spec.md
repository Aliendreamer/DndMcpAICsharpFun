## MODIFIED Requirements

### Requirement: Campaign log is ownership-scoped

The `CampaignLogRepository` SHALL scope every read and command by `CampaignId` and the caller's campaign role
(`CampaignAccess`, enforced again by row-level security). `GetByCampaignAsync` SHALL return the campaign's entries,
most recent first, to every reader of the campaign (Owner, Co-DM, Player, Viewer, admin), except that hidden entries
SHALL be returned only to the Owner, Co-DMs and admins. The Owner and Co-DMs MAY add any entry; a Player MAY add only
their own, never hidden, dice-roll entries; a Viewer SHALL add nothing. `RevealAsync` and `DeleteAsync` SHALL affect an
entry only when the caller is the campaign's Owner or a Co-DM and the entry belongs to the given campaign; otherwise no
row SHALL change and its contents SHALL NOT be returned or modified. Nothing SHALL change in an archived campaign.

#### Scenario: Only the caller's entries are returned

- **WHEN** `GetByCampaignAsync(campaignId, userId)` is called by a member who is not Owner or Co-DM
- **THEN** it SHALL return only that campaign's entries that are not hidden, ordered newest-first, and none from other campaigns

#### Scenario: Another user's entry cannot be revealed or deleted

- **WHEN** `RevealAsync` or `DeleteAsync` is called by a user who is not the campaign's Owner or a Co-DM
- **THEN** no row SHALL be changed and the entry SHALL remain unchanged

### Requirement: Campaign timeline shows entries with hidden/reveal

The campaign **play (table) page** SHALL show the campaign log newest-first, rendering roll entries
(label, breakdown, total), encounter entries (label, difficulty, monsters), and combat entries
(label, combat name, round count). Hidden entries SHALL be shown to the Owner and Co-DMs with a hidden indicator
and a reveal action that clears the hidden flag. The Owner and Co-DMs SHALL be able to delete an entry; Players and
Viewers SHALL see no reveal or delete actions.

#### Scenario: Revealing a hidden entry clears its hidden flag

- **WHEN** the Owner or a Co-DM clicks reveal on a hidden entry
- **THEN** the entry's `Hidden` flag SHALL become false and it SHALL render as a normal (non-hidden) entry

#### Scenario: Deleting an entry removes it from the log

- **WHEN** the Owner or a Co-DM deletes an entry
- **THEN** it SHALL no longer appear in the campaign log
