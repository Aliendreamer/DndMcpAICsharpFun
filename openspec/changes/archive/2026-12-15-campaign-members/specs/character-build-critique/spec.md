## MODIFIED Requirements

### Requirement: Ownership-gated build-critique returns grounded findings

The system SHALL, for a hero snapshot the calling user may use — their own hero, or any hero in a campaign where they
are the Owner or a Co-DM — compute a build-critique as a set of deterministic findings — each anchored to a concrete
fact about the character's actual sheet and, where relevant, a real cited rule entity — and return them as a findings
package the assistant frames into a critique. It SHALL authorize by the calling user's identity: it SHALL resolve only
such a snapshot and SHALL reject a request for any other snapshot rather than act on it. The assistant's
critique SHALL be anchored to the returned findings and SHALL NOT free-judge the build.

#### Scenario: Critiquing another user's hero is rejected

- **WHEN** the service is asked to critique a hero snapshot owned by a different user that is not in a campaign where the caller is Owner or Co-DM
- **THEN** it SHALL throw rather than return that hero's critique

#### Scenario: A clean build yields no findings

- **WHEN** the critique runs on a fully-recorded, consistent build
- **THEN** no findings SHALL be produced (the critique does not invent problems)
