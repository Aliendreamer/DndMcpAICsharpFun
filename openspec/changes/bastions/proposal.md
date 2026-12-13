# Proposal: Bastions

## Why

The 2024 DMG Bastion rules (a character's base from level 5) are in the corpus only as prose plus 29 special
facility entities. The owner wants a Bastion planner that works out options, bonuses and price, and the ability to run
a Bastion at the table in campaigns that use Bastions. A party can combine Bastions.

## What Changes

- dmg24 canonical JSON gains, from 5etools: the 6 basic facilities, `facilityType`, structured prerequisites, space,
  per-facility order options, and the tables for basic-facility prices, special-facility acquisition, magic-item
  crafting cost/time and Bastion Events.
- New Bastion records owned by the user, linked to zero or more 2024 heroes and at most one campaign.
- A deterministic Bastion engine (slots, qualification, prices, totals, order options, turn resolution).
- Bastions list and detail pages (Facilities, Summary, Turns, History), a campaign "uses Bastions" tick box, and
  Stores with "Give to hero".

## Impact

- New tables and migration; `Campaign` gains a flag.
- New `Features/Bastions/` code and Blazor pages; sidebar entry.
- No HTTP endpoints, no language model.
