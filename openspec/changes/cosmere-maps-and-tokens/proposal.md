# The Cosmere maps, tokens and cards

## Why

The last part of "all the Cosmere books". Beside the books there are battle maps, sheets of round tokens, art and cards. The app has a map
library, and a campaign can put a map on its Game table, so the maps can be used at once. The library takes one picture at a time, and most
of the big Mistborn Legacy maps are larger than it allows.

## What Changes

- **45 battle maps**, made ready as pictures the library takes: 19 of Mistborn Legacy, 18 of Stonewalkers, 4 of Bridge Nine, 2 of Stormlight
  Scenarios and 2 of Speak the Words. The owner uploads them into their own library; nobody else sees one before it is made visible in a campaign.
- **Several pictures at once** on the Maps page, for everyone: choose many files, each becomes a map named after its file.
- **Tokens and art in the Library**, to look at and to print from: seven files, not read and not in the search.
- **The cards stay out:** what they say is in the Handbook already.

## Capabilities

### Modified Capabilities

- `map-library`: uploading several pictures at once.

## Non-goals

- Tokens that can be moved on a map: the app has nothing like it yet, for D&D neither. That is a feature of its own.
- Pictures beside the chat's answers.
- The files for 3D printing, and second copies of files.
- Merging `cosmere` into `main`.

## Impact

- **App:** the Maps page and its help; no migration, no new address.
- **Files:** the ready maps are in `CosmereRpg/`, which git ignores. No picture and no map's name goes into a commit, a test or a log.
