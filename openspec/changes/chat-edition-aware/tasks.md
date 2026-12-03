## 1. Edition resolver and model note

- [ ] 1.1 `ChatEdition.Resolve` over player messages (newest naming one wins; years, 5.5e, core-book keys/names; supplements ignored; default 2014) with unit tests for every spec scenario
- [ ] 1.2 `ChatEdition.Note(edition)` system message added to every model request of a turn in `DndChatService.RunTurnAsync`; tests that a 2014 and a 2024 conversation carry the matching note

## 2. Edition tags and edition-preferring search

- [ ] 2.1 Edition tag (`[2014]`/`[2024]`) on `search_entities`, `search_lore`, `search_dnd`, `get_entity` text and `list_entities` names; edition from the hit's edition or its book in the catalog; tests
- [ ] 2.2 Pure `EditionOrder.Prefer` (non-Lore hits of the preferred edition first, stable, Lore positions kept) with tests, including the Flurry of Blows ordering
- [ ] 2.3 Optional `edition` parameter on `search_entities`, `search_lore`, `search_dnd` (fetch `topK + 6`, prefer, trim to `topK`); no parameter → order unchanged; tests

## 3. The chat supplies its edition

- [ ] 3.1 Per-turn wrapper overwriting `edition` on those three tools with the chat's edition, used for model calls, thought-call reruns, no-tool lookups and `RunToolAsync`; tests that a model-passed edition is replaced
- [ ] 3.2 Backstop prefers the chat's edition among tied matches (edition via `ChatOptions.AdditionalProperties["dnd.edition"]`); tests
- [ ] 3.3 `AskWhichBookAsync` leaves out other-edition versions; tests for the "only the two editions differ" scenario and the existing shadar-kai scenario

## 4. Campaign and rules tools

- [ ] 4.1 rate_encounter, build_encounter and prep_session chat tools use the caller's campaign edition, the chat's edition without one; tests for a 2024 campaign and no campaign
- [ ] 4.2 ask_rules searches the chat edition's core rulebooks (PHB+DMG / XPHB+XDMG) and tags its passages; tests

## 5. Eval and live check

- [ ] 5.1 New reference eval cases for edition handling (2014 default with a 2024 difference, the same asked "in 2024", a lore question), `check_cases.py` green
- [ ] 5.2 Full .NET suite green; rebuild the app; reference ≥55/59 on the original 59 cases and cross-check ≥47/53; record results (owner approval for the GPU runs)
