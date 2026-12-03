# Proposal

## Why

Two gaps left after chat-edition-aware and class-feature-lookup (eval 2026-12-03):
- In a 2014 chat, "two-weapon fighting" makes the named-entity backstop add the 2024 Two-Weapon Fighting feat: the
  2014 match is a rule section, which the backstop skips, and it falls through to the other edition's feat.
- 2024 classes reach the model with their printed table as bare rows ("6 +3 Aura of Protection"), so per-level values
  (Sneak Attack dice, Rages) are unreadable. `ClassTables` swaps the printed table for named lines from 5etools only when
  rows read "1st +2 … 20th +6" and the title is "The <Class>"; 2024 prints "1 +2 … 20 +6" under "<Class> Features".

## What Changes

- The backstop adds no entry of the other edition when the chat's edition has an entry of that name (of any type).
- `ClassTables.Relabel` also recognises the 2024 row form ("1 +2" … "20 +6") and title ("<Class> Features"), so 2024
  classes carry the named "Level N:" lines from the 5etools XPHB class data.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `chat-edition`: backstop edition rule (ADDED requirement).
- `class-feature-lookup`: 2024 class tables as named level lines (ADDED requirement).

## Impact

`Features/Chat/NamedEntityBackstopChatClient.cs` (+ lookup data it needs), `Features/Retrieval/Entities/ClassTables.cs`.
No data, schema or route changes.
