# Design: chat formatting and entry cards

## Context

See proposal.md for the why. What exists today:

- `Chat.razor` prints `msg.Text` as plain text in a `pre-wrap` bubble.
- `ChatSources.Pick` already reads the turn's tool results and keeps those the answer names; the picks are saved in
  the `ChatTurns.Sources` JSON column. Tool results also carry each entry's `id`, `name` and `type`.
- `IEntityRetrievalService.GetByIdsAsync` returns whole entries, fields included, in one request.
- Field shapes differ from some C# records: magic items carry `type`, `rarity`, `reqAttune` and `entries`, while
  `MagicItemFields` does not. Any field can be missing.

## Goals / Non-Goals

**Goals:** readable answers; numbers straight from the stored books; a chat that stays short.

**Non-Goals:** changing what the AI says or looks up; cards for classes, races, feats or rules; cards on old answers;
pictures of monsters; dice rolling from a card; streaming answers; correcting book text.

## Approaches

| Approach | Trade-off |
| --- | --- |
| **App picks from the turn's lookups (picked)** | Only things looked up and named; no AI change. No lookup, no card |
| The AI marks where a card goes | Could place cards inside the text; the 8B model would forget or invent them |
| Match every entry name against the text | Most cards; ordinary words such as "light" or "shield" bring wrong ones |

For size, the owner chose small cards that open on a click (2026-12-11) over full cards straight away.

## Decisions

Owner-approved 2026-12-11: formatted answers, cards filled by the app, small cards that open when clicked, page link.

Made by the designer, for the owner to check:

1. **Types with a card:** Monster, Spell, MagicItem, Item, Weapon and Armor.
2. **Which entries:** those the turn's lookups returned and the answer names as whole words. A one-word name must
   appear with a capital letter, so "a bright light" does not bring the Light spell. Unlike page links there is no
   "first three" fallback: nothing named means no card.
3. **Three cards at most**, in the order the answer names them. For one name in several books, only the copy of the
   chat's edition is used, else the first returned.
4. **Saved ids, live data.** `ChatTurns.Cards` (nullable `jsonb`) holds the ids. Details are fetched in one request
   when the chat opens, so a corrected entry shows corrected. A missing entry gets no card, and if the store is down
   the chat opens without cards.
5. **Small card:** name and kind, up to three facts, page link. Monster: AC, HP, speed. Spell: casting time, range,
   duration. Magic item: rarity and attunement. Weapon: damage. Armor: AC. Other item: cost and weight.
6. **Open card:** abilities with modifiers, saves, skills, defences, senses, languages, CR, then traits and actions
   for a monster; the remaining facts and full text for the rest. A missing field is left out, never guessed.
7. **Markdown by Markdig**, for assistant answers only. Raw HTML is shown as text, images are not loaded, and only
   `http`, `https` and in-app links work; outside links open in a new tab. What the player typed stays plain.
8. **Cards read the stored fields directly** rather than through records that do not match them.

## Risks / Trade-offs

- [Markdown comes from an AI that may quote web pages] → no raw HTML, no images, link schemes checked; tests with
  script, `javascript:` and image inputs; security review.
- [Scan errors in book text become visible, e.g. the 2014 Goblin's Shortbow ends in a stray art caption] → the page
  link allows a check; fixing the text is separate work.
- [An ordinary word matches an entry, e.g. a sentence starting with "Light"] → it must also have been looked up.
- [A wide table in a narrow bubble] → it scrolls inside the bubble, never the window.

## Migration Plan

1. Rebuild `app`; the migration adds one nullable column at startup.
2. Rollback: redeploy the previous image. The extra column is harmless.
