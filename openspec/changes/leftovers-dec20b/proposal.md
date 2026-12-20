# Proposal

## Why

Four parked leftovers, checked on 2026-12-20, and the owner asked to fix them:

- A book's entry search lists rows that look identical. 745 rows across 18 books share a name and type with another
  row. Most are separate sections on different pages, such as "Regional Effects" 7 times in the Monster Manual.
- Tasha's "Beast Master Companions" is stored as a Ranger subclass. It is the optional Primal Companion feature for the
  Beast Master, so a level-3 Ranger is offered a ninth archetype that does not exist.
- The level-up planner is slow. Ranger 2→3 took 13.8 s cold: 8.4 s went to Ollama loading the embedding model for a
  class search, and about 4 s went to reading large listings. A warm call took 4.0 s, about 3 s of it listings.
- Monsters in a `build_encounter` answer get no chat cards. The card picker reads only top-level results, and the
  encounter nests its monsters in groups.

## What Changes

- Each entry search row shows its page.
- Book corrections (`<slug>.overrides.json`) can change an entry's `type`. Tasha's Beast Master Companions becomes a
  Rule. It stays readable and searchable, and it leaves the subclass lists.
- The level-up planner finds the class and the current subclass by exact name through the payload listing, with no
  embedding. Its option listings are cached per query for an hour and cleared when books change.
- The chat card picker reads the monsters in a built encounter.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `book-library`: entry search rows show the page.
- `entity-verification-review`: an override can change an entry's type.
- `character-level-up-advice`: only real subclasses are offered, and planning needs no embedding model.
- `chat-answer-cards`: encounter monsters can get cards.

## Impact

- `CompanionUI/Pages/Library/ReaderContents.razor`
- `Features/Ingestion/Programmatic/OverrideMerger.cs` and `books/canonical/tce.overrides.json`, plus one apply of the
  TCE overrides, which re-embeds one entry
- `Features/CharacterAdvice/LevelUpAdviceService.cs` and `EntityOptionProvider.cs`, with a cache cleared through
  `IBookListInvalidator`
- `Features/Chat/ChatCards.cs`
- No HTTP route changes.
