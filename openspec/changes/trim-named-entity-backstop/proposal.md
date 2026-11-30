# Proposal

## Why

The named-entity backstop fired in 16 of 59 reference questions, and 11 of those additions were unrelated entries:
Wand of Smiles four times, Will of the Talon, Ioun Stone, Scaled Ornament, Circle of Spores, the goblin race and the
Fighter class. Each came from a single capitalised word in the question ("What", "With", "Does", "Eberron", "Strength")
matching a one-word paragraph heading inside that entry, or from falling through to a weaker match after the question's
strongest match (a rule section) was skipped. The extra text cost time (reference 9 → 16 min) without helping answers.

## What Changes

- The backstop no longer treats a single word that only heads a paragraph inside another entry as naming that entry;
  whole names and multi-word names still count.
- When the question's strongest match is a rule or lore section, nothing is added (no fall-through to weaker matches).
- The model's own `search_entities` lookup is unchanged.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `chat-named-entity-backstop`: tighter definition of what the player's question names.

## Impact

- `Features/Retrieval/Entities/NamedEntityLookup.cs` (an option to leave out one-word heading matches),
  `Features/Chat/NamedEntityBackstopChatClient.cs` (`TopNamedIds`), `Extensions/ChatExtensions.cs` (delegate).
