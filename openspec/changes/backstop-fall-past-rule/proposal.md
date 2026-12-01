# Proposal

## Why

The trim-named-entity-backstop change made the backstop add nothing when the question's strongest match is a rule or
lore section. Cross-check scores fell from 49 and 48 (no trim) to 47 and 46, with every drop in rules questions. After
the chapter-end item data fix (Wand of Smiles, Scaled Ornament, Will of the Talon trimmed to their own text), keeping
only the one-word-heading rule scored reference 55/59 in 8 min and cross-check 47/53: the same accuracy as before and
the fastest reference run.

## What Changes

- When the strongest match is a rule or lore section, the backstop again skips it and adds the strongest remaining
  named thing (fall-through restored).
- One-word paragraph headings still do not count as naming an entry (kept from the trim).

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `chat-named-entity-backstop`: rule or lore top matches are skipped, not a stop.

## Impact

- `Features/Chat/NamedEntityBackstopChatClient.cs` (`TopNamedIds`), its unit test.
