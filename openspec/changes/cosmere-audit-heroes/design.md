# Design

## Context

See proposal.md. The limits live in `HeroEditRules`; creating does not ask them.

## Goals / Non-Goals

**Goals:** the three fixes.

**Non-Goals:** repairing heroes already saved over a limit: an edit that shortens the text already works.

## Decisions

- **Limits:** creation asks the same check as an edit, not a copy of it.
- **Expertise kind:** a picker only when there is more than one kind; the model takes the picked kind.
- **Warning:** the D&D text (`HeroPlaceTexts.DeleteNeedsYesText`) and its condition: an active hero, in a campaign, reader is a player.

## Risks / Trade-offs

- [A hero already saved with a wrong kind] → the player edits it by hand.
