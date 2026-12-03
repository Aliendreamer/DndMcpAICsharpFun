# Design

## Context

Class/subclass entries hold their features as headed sections (phb14 Monk is 13,129 chars; Flurry of Blows at 8,530).
`NamedEntityLookup.FindAsync` ranks a text phrase match `phrase.Length + 1` when `Heading(phrase)` matches, but that
regex misses the 2014 form "Flurry of Blows\nImmediately" (it needs ". "/":" or a space before the next capital), so
Monk ties with Way of the Open Hand. The backstop (`NamedEntityBackstopChatClient`, maxChars 14,000) then adds a whole
entry through `get_entity`. `search_entities` returns the vector-chosen part as the snippet, and its guessed-filter
fallback covers book/keyword/CR/level but not `type`. Reference eval: flurry-of-blows, aura-of-protection,
smite-undead fail on this (2026-12-03 runs).

## Goals / Non-Goals

Goals: the model reads the right feature's text when the question names a class/subclass feature; no data changes.
Non-goals: a new ClassFeature entity type (rejected: schema, renderer, ingestion and re-index for the same effect);
persona-only wording (rejected: the model already ignores type hints); features of races, feats or monsters (the
helper is generic, but search changes are limited to Class and Subclass results).

## Decisions

- **D1 `FeatureSections` (Features/Entities/CanonicalText/FeatureSections.cs)**, pure:
  `bool Heads(string text, string name)`, `string? Section(string text, string name, int maxChars = 1500)`.
  A heading line: optional `Level \d+:\s*`, then the name (words joined by `\W+`, case-insensitive), then one of
  `\n` + capital letter, `[.:] ` + capital, or ` ` + capital+lowercase (lost line break). Must start a line (`^`,
  multiline) — except the lost-break form already used by `NamedEntityLookup` ("…modifier Flurry of Blows
  Immediately"), which stays allowed mid-line only when followed by a capital word. The section ends at the next line
  that is a heading of ANY name: a line whose first 1–5 words are capitalised (of/the/and/a/to/in/on/for/with allowed
  between) and which ends there before `\n` + capital, or continues `[.:] ` + capital, or is `Level \d+:`; capped at
  `maxChars` on a sentence end when possible.
- **D2 `NamedEntityLookup`** uses `FeatureSections.Heads` for its heading bonus (replacing the private `Heading`
  regex). New `FindMatchesAsync(query, sourceBook, ct, oneWordHeadings)` returns
  `IReadOnlyList<NamedMatch>` with `record NamedMatch(string Id, int Rank, string? Heading)` — `Heading` = the phrase
  (in the entry's own spelling is not needed; the normal-form phrase is fine) when the match came from a heading in the
  entry's text, null for a name match or a mere mention. `FindAsync` keeps its signature and delegates.
- **D3 `get_entity(id, part, section)`**: `section` (string?) → `FeatureSections.Section(canonicalText, section)`;
  returns `{id, name, sourceBook, book, page, edition, section, canonicalText}` with the edition tag; falls back to the
  whole entry when null. `part` and `section` together: `section` wins.
- **D4 Backstop** consumes matches (the injected delegate changes from ids to `NamedMatch` list; wiring in
  `Extensions/ChatExtensions.cs`). Tie order: rank, then chat edition (existing `PreferEdition`). When the chosen match
  has `Heading`, it calls `get_entity` with `section` = that heading; the trace records `{id, section}`.
- **D5 `search_entities`**: after the search (and edition preference), for Class/Subclass hits among the returned ones,
  fetch the entry (`GetByIdAsync`) and check `Phrases(query)` (2–5 words, from NamedEntityLookup, made internal→public
  helper if needed) with `FeatureSections.Heads`; hits that head one get `text` = tagged section and move to the front
  (stable, chat edition first among them). The guessed-filter fallback adds `type`: when `type` was given and no
  result is named by the query nor heads a query phrase, search without `type` (other guesses kept as today) and use
  it when it has such a result.
- **D6 Measure**: unit tests on real text excerpts (phb14 Monk/Paladin, phb24 Monk/Paladin, a subclass mention);
  reference eval cases flurry-of-blows, aura-of-protection, smite-undead, edition.flurry-2014 via `--manual`, then both
  full sets. Cross-check is score-only.

## Risks

- Heading detection false positives cut a section early → cap and tests on real excerpts; the whole entry remains
  reachable without `section`.
- Extra `GetByIdAsync` calls per search (≤ topK Class/Subclass hits) → cheap point lookups.
