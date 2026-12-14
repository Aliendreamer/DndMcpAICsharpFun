## MODIFIED Requirements

### Requirement: Level-up planning is authorized by the calling user's identity

The level-up advice service SHALL authorize by the calling user's identity: it SHALL only plan for a hero
snapshot the caller may use — their own hero, or any hero in a campaign where they are the Owner or a Co-DM — resolved
from the trusted session, and SHALL reject a request for any other snapshot rather than leak or act on it.

#### Scenario: Planning another user's hero is rejected

- **WHEN** the service is asked to plan a hero snapshot owned by a different user that is not in a campaign where the caller is Owner or Co-DM
- **THEN** it SHALL throw rather than return that hero's plan
