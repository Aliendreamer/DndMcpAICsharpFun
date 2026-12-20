# D&D Companion — Roadmap (HISTORICAL, compacted 2026-12-20)

This file is historical. The LIVE roadmap is `roadmap_later.md`. The full old text is in git history.
Archive names are under `openspec/changes/archive/`.

## Shipped (feature, one line, archive)

- Foundation: extraction + retrieval, 5etools backfill, Object type, `/no_think` extraction (803da7b), character-fact-resolution (`CharacterResolutionService`, `resolve_character_feature`).
- Character level-up advice, `plan_level_up`, HeroDetail card (2026-07-11-character-level-up-advice).
- Character build recommender, `recommend_build` (2026-07-12-character-build-recommender).
- Character build critique, `critique_build` (2026-07-12-character-build-critique).
- Encounter design, rate and build, swarms (2026-07-12-encounter-swarms).
- 5etools field fill: extraction owns entities, 5etools patches only missing structured fields (2026-07-12-fivetools-field-fill).
- Setting-aware lore, `ask_setting_lore` (2026-07-13-setting-aware-lore).
- Rules adjudication, `ask_rules`, multi-hop (2026-07-13-rules-adjudication, -rules-adjudication-multihop, 2026-07-15-robust-multihop-ask-rules).
- NPC generation and NPC party generation (2026-07-13-npc-generation, 2026-07-14-npc-party-generation).
- Session prep, `prep_session` (2026-07-13-session-prep).
- Downtime advisor and crafting calculator (2026-07-13-downtime-advisor, 2026-07-13-crafting-calculator).
- Table play: dice roller, campaign log with hidden/reveal, combat tracker, fight fidelity, condition durations, tie reorder, scratch surface (2026-07-11-combat-fight-fidelity, -combat-condition-durations, -combat-tie-reorder, -scratch-surface).
- Visual design system (2026-07-10-visual-design-system).
- Chat quality: tool binding fixes, model-eval harness, persona tuning, think-on reasoning (2026-07-14-chat-tool-binding-fixes, -model-eval-harness, 2026-07-15-companion-persona-tuning, -chat-think-on-reasoning).
- Stable book-key retrieval (2026-07-14-stable-book-key-retrieval).
- Project tables from 5etools, class and subclass feature resolvers (2026-07-20-project-tables-from-5etools, -resolve-class-and-subclass-features).
- Extraction filters and recovery: degenerate tables, race filters, structured armor and AC, automatic decline recovery, resolution features (2026-07-24-*).
- Campaign edition and book allowlist, two-canon model: mechanics by edition, lore edition-portable (2026-07-31-campaign-edition-and-book-allowlist).
- Programmatic extraction, no LLM, `Tools/BookExtractor` (2026-11-05-programmatic-extraction-phase1, 2026-11-06-programmatic-extraction-phase2a).
- Corpus growth to 19 books (SCAG, MTF, MPMM, EEPC, VRGR, FTD, BGG, EGW, SCC, GGR, TCE registered; registry drift fixed).
- Spikes rejected: markitdown, Unlimited-OCR (no-go on 8 GB). Local-model upgrade was ruled out 2026-07-16; roadmap_later 3 and 7 now reopen it.
- Everything after 2026-11 (users, campaigns, Keycloak, Akka fight, Langfuse, Bastions, redesign) is tracked in `roadmap_later.md` and `CLAUDE.md`.

## Open items

Moved to roadmap_later.md as items 41–43 (2026-12-20); the rest were already done or obsolete (reranking exists: CrossEncoderReranker; cloud backend dropped by the owner).
