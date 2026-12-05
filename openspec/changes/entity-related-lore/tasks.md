# Tasks

## 1. Data model and overrides

- [x] 1.1 Add optional `RelatedLore` to `EntityEnvelope` (omitted from JSON when null); regenerate the canonical schemas
- [x] 1.2 Support a `relatedLore` override root in `OverrideMerger` (get/set/drift, value = array of strings) with tests

## 2. Linker

- [x] 2.1 Build the linker (exact / family / follow-on tiers, same book, skip declined Lore, `lore-link-by-page` check)
  with tests on real canonical samples: mm14 doppelganger, black dragon family, a demon, an mm24 entry, a race and a god
- [x] 2.2 Run linking at the end of `OverrideMerger.Apply`; a `relatedLore` override replaces the computed list (test)

## 3. Index and serving

- [x] 3.1 Write `related_lore` to the entity payload on ingest; add a payload-only sync per book (no re-embed); keep
  `.http` and Insomnia in sync if a route is added
- [x] 3.2 `get_entity` gains `includeLore` and the "Lore available" line; entity search results carry the line;
  budget-capped, lore cut first; update the chat tool snapshot (diff limited to the new argument)
- [x] 3.3 Persona line for lore questions (edit `Config/personas/companion.md` on disk; owner commits, git-crypt)

## 4. Data and verification

- [x] 4.1 Apply-overrides for every book and commit the canonical files; spot-check 20 random links per monster book
- [x] 4.2 Rebuild the app, run the payload sync for every book, check `get_entity` with and without `includeLore` live
- [x] 4.3 Run a few reference lore cases with `--manual`; ask the owner before any full eval run
