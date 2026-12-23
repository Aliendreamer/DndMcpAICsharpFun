# map-generation Specification

## Purpose
Drawing a map from a description on the user's Maps page, sharing one graphics card with the chat model, and keeping the result only on request.

## Requirements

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

### Requirement: The page says what drawing costs

Before Create is pressed the page SHALL say that the chat model leaves the graphics card and that chat answers wait until the map is done.
While drawing, the page SHALL say so and offer to stop.

#### Scenario: Stop

- **WHEN** the DM stops a drawing
- **THEN** no picture appears and chat answers again

### Requirement: The graphics card always goes back to chat

A chat answer that is already being written SHALL finish before a drawing starts. Chat questions asked during a drawing SHALL be answered after it. After a
drawing that succeeds, fails, is stopped or takes longer than three minutes, chat SHALL work again without help.

#### Scenario: Question during a drawing

- **WHEN** a user asks the chat a question while a map is drawn
- **THEN** the answer comes after the drawing, without an error

#### Scenario: The image server stops in the middle

- **WHEN** the image server stops during a drawing
- **THEN** the page says that the map could not be made, and the next chat question is answered

### Requirement: One drawing at a time

The app SHALL make one map at a time and SHALL refuse another with a sentence. It SHALL also refuse one while a chat-quality eval runs.

#### Scenario: Second DM

- **WHEN** a DM presses Create while another campaign's map is drawn
- **THEN** the page says that another map is being made and to try again in a minute
