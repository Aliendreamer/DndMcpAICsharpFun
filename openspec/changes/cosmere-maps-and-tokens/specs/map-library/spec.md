# map-library Specification

## ADDED Requirements

### Requirement: Several pictures can be uploaded at once

The Maps page SHALL take up to 50 pictures at a time. With one picture the user SHALL be able to type its name; with several, each map SHALL be
named after its file. A picture that is refused SHALL NOT stop the others, and the page SHALL name it with the reason.

#### Scenario: Three pictures, one too large

- **WHEN** a user uploads three pictures and the second is over the size limit
- **THEN** the first and the third are in the library under the names of their files, and the page names the second and says why it was refused

#### Scenario: The library gets full

- **WHEN** a user with 199 maps uploads three pictures
- **THEN** one of them is in the library, and the page says that the library is full and which two are missing
