# Design

## Context

See proposal.md. `EntitySearchMonsterSource.FindAsync` passes the theme as `Keyword`, a Qdrant payload filter on
`keywords`, which monsters never carry. Hits come from `SearchDiagnosticAsync` with raw `Fields` JSON (`type` is a
string or `{type, tags[]}`). `LevelUpEngine` builds `StepChoice`s (keys like `"spells"`, applied into
`SpellsKnown`); `LevelUpPlanner` (chat/MCP) builds `OpenChoice`s that `LevelUpAdviceService` fills with options. The
Library uses a FusionCache named `library` (key `list`, 1 h). `BookJobTracker.Ended` already fires on job end;
`BookListCache` subscribes to it.

## Goals / Non-Goals

**Goals:** themes that work; the Arcanum pick in both level-up paths; a Library that is current.
**Non-Goals:** populating monster keywords in the corpus; fuzzy/semantic theme synonyms ("goblins" plural works by
contains; "orcs" → "orc" is not handled beyond contains); Mystic Arcanum spell use tracking (1/long rest).

## Decisions

1. **Theme filter app-side.** Search with `QueryText = theme`, `Keyword = null`, CR/edition filters, `TopK` larger
   (`CandidateLimit * 4`, capped by the store), then keep hits whose name, type or tags contain the trimmed theme
   (ordinal-ignore-case). Also accept a trailing-"s" plural by trimming one "s" when the theme is longer than 3 chars.
   Empty result → generator returns no monsters with note `No monsters match "<theme>" at this level.`
   Alternative (semantic ranking only, no filter) rejected: unrelated monsters would pass as themed.
2. **Mystic Arcanum** key `"mysticArcanum"`, `OpenChoiceKind.Spells`, count 1, options = warlock spells of the arcanum
   level (`Opts(ChoiceListKind.Spell, level)`), `Taken = SpellsKnown`, applied like `"spells"`. Level map 11→6, 13→7,
   15→8, 17→9 as a small static table (`MysticArcanum.SpellLevelAt(classLevel)`), used by both engine and planner.
   The planner adds `OpenChoice(OpenChoiceKind.Spells, "Mystic Arcanum: one 6th-level spell", [])` and the advice
   service fills it with that level's warlock spells (not the highest-slot level).
3. **Library cache**: a singleton subscriber clears the `library` cache key `list` on `BookJobTracker.Ended`; book
   registration and deletion end with a job end or call the same clear directly (whichever path lacks `Ended`).

## Risks / Trade-offs

- [Contains matching is loose ("elf" matches "shelf"-like names)] → acceptable for a theme hint; names/types/tags only.
- [Bigger candidate search] → one Qdrant query with a payload filter; cheap.
