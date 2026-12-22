## MODIFIED Requirements

### Requirement: The DM describes a map and gets a picture

Where an image server is set up, the map library SHALL let the user describe a map in up to 500 characters and choose its type, place, light and
shape. The picture SHALL show the scene from above and SHALL be asked for without words, labels or grid. Without an image server the page
SHALL offer uploading only.

#### Scenario: Draw a dungeon

- **WHEN** the user writes "flooded crypt with a broken altar", picks Dungeon and Torchlight and presses Create
- **THEN** a picture appears with Keep, Try again and Discard

#### Scenario: No image server

- **WHEN** no image server is set up
- **THEN** the page shows no prompt, and uploading works

### Requirement: Nothing is saved before the DM keeps it

A drawn picture SHALL be saved only on Keep, as a map in the user's own library that no campaign uses yet. Try again SHALL draw a different picture
from the same choices. Discard, or leaving the page, SHALL forget it. The description SHALL NOT be stored or logged.

#### Scenario: Discard

- **WHEN** the user presses Discard
- **THEN** the list and the store are unchanged, and the description is still in its field
