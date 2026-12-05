# Design

## Context

`EntityRetrievalService.SearchAsync` sets each hit's text by its search position (first or named: 3000 characters;
first three: wide; the rest: 240). `search_entities` then reorders (edition preference, feature sections,
counterparts). A hit that moves up keeps the short text it was given lower down.

## Decisions

1. **Owner pick (2026-12-05): option B.** After the edition ordering, when a non-Lore hit's normalised name equals the
   normalised query, it moves to just before the first Lore hit with the same normalised name (only if it is behind
   one). Several such entries keep their relative order. Nothing else moves.
2. The moved entry's text becomes its entry text, cut to the named budget (3000 characters, the same as a first-ranked
   named hit), fetched by id the way feature sections fetch entries. Its lore offer line still appears.
3. Only exact names: "basilisk" moves the Basilisk stat block; "basilisk eyes" moves nothing.
4. The other-edition counterpart logic and feature sections are unchanged and run first.

## Risks

- A lore question naming a creature ("tell me about the basilisk") now gets the stat block first. The persona's lore
  line sends the model to `get_entity(includeLore: true)`, and the offer line names the lore.
