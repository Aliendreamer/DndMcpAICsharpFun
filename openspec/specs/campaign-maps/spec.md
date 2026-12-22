# campaign-maps Specification

## Purpose
TBD - created by archiving change campaign-maps. Update Purpose after archive.

## Requirements

### Requirement: The DM keeps the campaign's maps

The Owner and Co-DMs SHALL be able to upload, rename and delete maps on the campaign's Maps page while the campaign is not archived. Nobody else
SHALL be able to. The page SHALL list the newest maps first with a small picture, and SHALL open a map large when it is pressed.

#### Scenario: Upload

- **WHEN** a Co-DM uploads a 4 MB PNG and names it "Old crypt"
- **THEN** it is first in the list, not shown to players and not on the table

#### Scenario: A player tries to write

- **WHEN** a player sends an upload, rename, delete or switch in any way
- **THEN** it is refused and nothing changes

#### Scenario: Archived campaign

- **WHEN** a campaign is archived
- **THEN** its maps can be seen as before and not changed

### Requirement: A map stays hidden until the DM shows it

Players, viewers, readers of a public campaign and admins who do not run the campaign SHALL see only maps marked "Players": in lists, by the
picture's address and in live updates. A map SHALL be hidden when it is added.

#### Scenario: Hidden map by its address

- **WHEN** a player opens the picture's address of a hidden map
- **THEN** the answer is the same "not found" as for a map that does not exist

#### Scenario: Shown

- **WHEN** the DM ticks "Players" on a map while a player has the Maps page open
- **THEN** the map appears there within two seconds without a reload

#### Scenario: Hidden again

- **WHEN** the DM unticks "Players"
- **THEN** the map disappears from players' pages, and its address answers "not found" even if their browser showed it before

### Requirement: One map lies on the table

The DM SHALL be able to put one map on the table, on the Maps page or on the Game table. Putting it there SHALL also show it to players and take the
one before off the table. Hiding or deleting the map SHALL take it off.

#### Scenario: Change of map

- **WHEN** "Old crypt" is on the table and the DM ticks "On table" on "Harbour"
- **THEN** only "Harbour" is on the table and every open Game table shows it

#### Scenario: Two DMs at once

- **WHEN** the Owner and a Co-DM put different maps on the table at the same moment
- **THEN** exactly one map is on the table

### Requirement: Only safe pictures are kept

An upload SHALL be accepted only when its content is a PNG, JPEG or WebP picture of at most 10 MB, 12,000 pixels a side and 40 megapixels. Data hidden
in the file, such as where a photo was taken, SHALL NOT be kept. A campaign SHALL hold at most 100 maps. A refused upload SHALL say why and keep the
typed name.

#### Scenario: Not a picture

- **WHEN** a text file named `map.png` is uploaded
- **THEN** it is refused with a sentence and nothing is stored

#### Scenario: Photo with a position

- **WHEN** a JPEG that holds GPS data is uploaded
- **THEN** the stored picture holds none

### Requirement: Pictures are kept outside the database

Pictures SHALL be kept in the object store and only their description in the database. Pictures that no map names any more SHALL be removed within
eight days. When the store cannot be reached, the Maps page SHALL say so and the rest of the app SHALL keep working.

#### Scenario: Deleted campaign

- **WHEN** a campaign with maps is deleted
- **THEN** its pictures are gone from the store within eight days

#### Scenario: Store is down

- **WHEN** the store does not answer
- **THEN** the Maps page says that maps are not available now, and the campaign page and the fight work

### Requirement: An admin viewing as a user changes no maps

While an admin views as a user, uploads, drawings and switches SHALL be refused with the look-only line, and nothing SHALL be written to the store.

#### Scenario: Upload while viewing

- **WHEN** an admin who views as a DM uploads a map
- **THEN** the look-only line appears and the store holds no new picture
