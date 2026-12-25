## MODIFIED Requirements

### Requirement: Global scratch page for off-campaign dice and encounters

The system SHALL provide an authorized page "Encounter builder" at `/encounter-builder` (also `/scratch`), reached from the sidebar, that lets the signed-in
user build encounters without opening a campaign. It SHALL NOT host dice, the initiative tracker or any combat or campaign-log surface. Dice off the table are on
the hero page's Simulate tab.

#### Scenario: The scratch page is reachable and campaign-free

- **WHEN** a signed-in user navigates to `/encounter-builder`
- **THEN** the page SHALL render the encounter builder without dice, and SHALL NOT require or reference any campaign

## REMOVED Requirements

### Requirement: Scratch dice rolls are ephemeral

**Reason**: The page has no dice any more.
**Migration**: The hero page's Simulate tab (`hero-simulate`) rolls without saving.

### Requirement: Scratchpad shows dice and encounter together

**Reason**: The page has no dice any more.
**Migration**: None; the encounter takes the whole width.
