# A story without tags

## Why

DMs write their evenings down as plain text, not with tags. Putting the tags in by hand is the work the paste was meant to
save (roadmap 50, part 4).

## What Changes

- **"Find the tags"** in "+ From a story": the chat's model sorts a plain text into the tags.
- **The words stay the DM's.** The model only says which paragraphs belong together and points at numbers; the app puts the
  tags around the original text, so nothing is rewritten, invented or lost.
- **The DM reviews** the tagged text and can correct it or go back to the own one. Then the same preview and save follow.

## Capabilities

### New Capabilities

- `story-without-tags`: turning a plain text into a tagged story with the model.

### Modified Capabilities

None.

## Impact

- **Code:** `Features/Campaigns/Stories/Tagging` (new), one component in the story panel, a chat client that records no text.
- **Graphics card:** one short request per 6,000 characters. **No change** to the database, HTTP endpoints or chat tools.
