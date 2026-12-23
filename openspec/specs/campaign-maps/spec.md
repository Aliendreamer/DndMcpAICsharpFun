# campaign-maps Specification

## Purpose
The maps linked to a campaign: who adds and removes them, what players and viewers see, and the one map on the Game table.

## Requirements

### Requirement: A map stays hidden until the DM shows it

Players, viewers, readers of a public campaign and admins who do not run the campaign SHALL see only maps marked "Visible" in that campaign: in
lists, by the picture's address and in live updates. A map SHALL be hidden when it is added. The mark SHALL count for one campaign only.

#### Scenario: Hidden map by its address

- **WHEN** a player opens the picture's address of a hidden map
- **THEN** the answer is the same "not found" as for a map that does not exist

#### Scenario: Shown

- **WHEN** the DM ticks "Visible" on a map while a player has the Maps tab open
- **THEN** the map appears there within two seconds without a reload

#### Scenario: Hidden again

- **WHEN** the DM unticks "Visible"
- **THEN** the map disappears from players' pages, and its address answers "not found" even if their browser showed it before

#### Scenario: Two campaigns

- **WHEN** a map is visible in one campaign and linked but hidden in another
- **THEN** the players of the second campaign do not see it

### Requirement: One map lies on the table

The DM SHALL be able to put one map on the table, on the Maps tab or on the Game table. Putting it there SHALL also show it to players and take the
one before off the table. Hiding or deleting the map SHALL take it off.

#### Scenario: Change of map

- **WHEN** "Old crypt" is on the table and the DM ticks "On table" on "Harbour"
- **THEN** only "Harbour" is on the table and every open Game table shows it

#### Scenario: Two DMs at once

- **WHEN** the Owner and a Co-DM put different maps on the table at the same moment
- **THEN** exactly one map is on the table

### Requirement: Only safe pictures are kept

An upload SHALL be accepted only when its content is a PNG, JPEG or WebP picture of at most 10 MB, 12,000 pixels a side and 40 megapixels. Data hidden
in the file, such as where a photo was taken, SHALL NOT be kept. A refused upload SHALL say why and keep the typed name.

#### Scenario: Not a picture

- **WHEN** a text file named `map.png` is uploaded
- **THEN** it is refused with a sentence and nothing is stored

#### Scenario: Photo with a position

- **WHEN** a JPEG that holds GPS data is uploaded
- **THEN** the stored picture holds none

### Requirement: Pictures are kept outside the database

Pictures SHALL be kept in the object store and only their description in the database. Pictures that no map names any more SHALL be removed within
eight days. When the store cannot be reached, the pages with maps SHALL say so and the rest of the app SHALL keep working.

#### Scenario: Deleted campaign

- **WHEN** a campaign with maps is deleted
- **THEN** the maps and their pictures are still in their owners' libraries

#### Scenario: Deleted map

- **WHEN** a map is deleted from its library
- **THEN** its pictures are gone from the store within eight days

#### Scenario: Store is down

- **WHEN** the store does not answer
- **THEN** the library and the Maps tab say that maps are not available now, and the campaign page and the fight work

### Requirement: An admin viewing as a user changes no maps

While an admin views as a user, uploads, drawings and switches SHALL be refused with the look-only line, and nothing SHALL be written to the store.

#### Scenario: Upload while viewing

- **WHEN** an admin who views as a DM uploads a map
- **THEN** the look-only line appears and the store holds no new picture

### Requirement: The DM links maps to the campaign

The campaign's Maps tab SHALL list the maps linked to the campaign, newest link first, and SHALL open a map large when it is pressed. The Owner and
Co-DMs SHALL be able to add maps from their own library and to remove linked maps while the campaign is not archived. Nobody else SHALL be able to.
Removing SHALL leave the map in its owner's library. A campaign SHALL hold at most 100 maps, and the same map only once.

#### Scenario: Add from the library

- **WHEN** a Co-DM adds "Old crypt" from their library
- **THEN** it is first in the list, not visible to players and not on the table

#### Scenario: Someone else's map

- **WHEN** a Co-DM tries to add a map of another user in any way
- **THEN** it is refused and nothing changes

#### Scenario: A player tries to write

- **WHEN** a player sends an add, remove or switch in any way
- **THEN** it is refused and nothing changes

#### Scenario: A Co-DM leaves

- **WHEN** a Co-DM who added two of their maps leaves the campaign or is removed
- **THEN** these maps are no longer in the campaign and are still in that person's library

#### Scenario: Archived campaign

- **WHEN** a campaign is archived
- **THEN** its maps can be seen as before and not changed
