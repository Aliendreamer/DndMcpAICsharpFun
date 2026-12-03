# Proposal

## Why

Class and subclass features (Flurry of Blows, Aura of Protection, Divine Smite) have no entry of their own: they are
headed sections inside a class or subclass text of up to 15,000 characters. The chat misses them. The model searches
them as Spells or a made-up "Class Feature" type, entity search shows the class cut to an unrelated part, and the
named-entity backstop either adds a subclass that only mentions the feature (the 2014 heading form "Flurry of
Blows⏎Immediately…" is not recognised as a heading) or the whole 13,000-character class, in which the 8B model loses
the rule. Reference eval cases flurry-of-blows, aura-of-protection and smite-undead fail this way.

## What Changes

- A feature section is found inside an entry's text when the feature name heads a line in any of the printed forms:
  alone on its line before a capitalised line (2014), followed by ". " or ":" (2024 inline), or after "Level N: "
  (2024 class tables of features). The section runs to the next such heading, capped.
- `get_entity` takes an optional `section` (a feature name) and returns only that section of the entry.
- The named-entity backstop recognises all heading forms, prefers the entry that heads the feature over entries that
  mention it, and adds only that feature's section.
- `search_entities`: when the query names a feature headed inside a Class or Subclass result, that result's text is
  the feature's section and it ranks first; a model-guessed `type` that hides every such entry is dropped, as book,
  keyword, CR and level guesses already are.

## Capabilities

### New Capabilities

- `class-feature-lookup`: finding a class or subclass feature by name inside its entry, for search, lookup and the
  backstop.

### Modified Capabilities

(none — the backstop and search tools gain behavior recorded under the new capability)

## Impact

- `Features/Retrieval/Entities/NamedEntityLookup.cs`, a new feature-section helper, `Features/Mcp/DndMcpTools.cs`
  (`get_entity`, `search_entities`), `Features/Chat/NamedEntityBackstopChatClient.cs`.
- No data, schema, database or HTTP route changes.
