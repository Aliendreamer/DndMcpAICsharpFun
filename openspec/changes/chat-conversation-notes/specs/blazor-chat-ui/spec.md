## MODIFIED Requirements

### Requirement: User can permanently clear a conversation
The system SHALL provide a "Clear conversation" control that, after explicit confirmation, permanently deletes the signed-in user's persisted chat turns and conversation notes for the active conversation scope (campaign/hero) and clears the on-screen thread. Cleared history and notes SHALL NOT replay on subsequent page loads, and the next prompt SHALL start without notes.

#### Scenario: User confirms clearing
- **WHEN** the user activates "Clear conversation" and confirms the dialog
- **THEN** the user's `ChatTurn` rows and notes for the active scope are deleted, the on-screen thread is emptied, and reloading the page shows no replayed history

#### Scenario: User cancels clearing
- **WHEN** the user activates "Clear conversation" and cancels the dialog
- **THEN** no rows are deleted and the thread is unchanged

#### Scenario: Delete is scoped to the active conversation
- **WHEN** the user clears a conversation scoped to one campaign
- **THEN** chat turns and notes belonging to the user's other conversation scopes are not deleted

#### Scenario: Notes being written during a clear are discarded
- **WHEN** the user clears the conversation while notes are still being written
- **THEN** those notes are not stored and the next prompt starts without notes
