# Design

## Decisions

1. **Formula stats (5etools shapes).** `hp` may be `{"special": "<printed text>"}` (no average) and an `ac` item may be
   `{"special": "<printed text>"}`. The renderer prints `HP <special>` / `AC <special>`. Consumers that need numbers
   (encounter math) skip a monster whose HP or AC has no number; summons have no CR and are already outside encounter
   pools, which the implementer confirms.
2. **Data.** Overrides on `fields.hp` and `fields.ac` for every TCE monster whose printed HP or AC line holds a
   formula, value = the printed line text after "Hit Points"/"Armor Class" up to the next field, unchanged words.
   Applied with a TCE re-ingest (served text changes). Other books: the implementer lists any other monster whose
   printed HP/AC line is a formula; the controller decides.
3. **Backstop lore.** When the backstop adds an entity that has `relatedLore` and the question reads as a lore
   question, it fetches it with `includeLore: true`. A lore question: the user's words hold one of a small fixed list
   (`lore`, `history`, `behaviour`/`behavior`, `ecology`, `society`, `culture`, `tell me about`, `what is * like`,
   `what do * want`, `where do * live`). The list is a constant with tests.
4. **Offer line on prose tools.** `search_dnd` results that are entity hits (`search_lore` returns prose only) carry the same
   "Lore available" line `search_entities` uses, with one batched lore fetch.
