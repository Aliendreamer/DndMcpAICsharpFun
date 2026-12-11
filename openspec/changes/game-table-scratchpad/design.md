# Design: game table and Scratchpad

## Context

Approved mock-up: https://claude.ai/artifact/DYSWa7fZEeubLXGYk4MiRL (owner, 2026-12-11). Our theme, no new colours.

## Goals / Non-Goals

**Goals:** the fight first; everything reachable with no page scroll on a normal screen; works at 1280 and 390 px.

**Non-goals:** shared tables for several players, automatic attacks, the Review page.

## Approaches

1. **Fight beside tabbed tools (picked).** Fight always in view; one click between tools.
2. **One column, fight on top.** Simplest, but the dice fall below the screen in a big fight.
3. **Tabs for everything.** Same on every screen, but hides the fight while rolling.

## Decisions

Items marked **(call)** are Claude's own, made where the mock-up says nothing.

- All four panels stay mounted and CSS shows the open one, so a half-built encounter and recent rolls survive a tab
  change, and the log can always be refreshed. The breakpoint is 820 px, as elsewhere.
- **Initiative stays editable in the row (call).** The mock-up put it behind "⋯", but heroes join with none, so every
  fight starts by typing it.
- "⋯" holds max HP, conditions, moving a tie, and removing. Active conditions stay visible in the row.
- **Add to the fight** starts a fight when none runs, named after the theme or "New fight" **(call)**. The button then
  reads "Added", until the next build, so a double press adds nothing.
- "Roll monster HP" moves to the encounter result, next to "Add to the fight" **(call)**.
- The campaign decides the rules year on the table, so the two year pickers there go. The Scratchpad keeps its own.
- Copies are numbered (`Goblin 1`, `Goblin 2`), continuing after ones already in the fight; a lone monster stays plain.
- A monster's armor class travels on `MonsterRef` but is left out of its JSON, so the chat tool output is unchanged.
- "Next turn" scrolls the acting fighter into view **(call)**.

## Risks

- Page tests do not render, so layout is checked in a browser with a sample campaign that is deleted afterwards.
