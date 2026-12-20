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

## Open items not yet in roadmap_later

Verified by searching roadmap_later (only the MoE chat-model idea is there, items 3 and 7).

- Cloud reasoning backend (hybrid, optional): GLM-5.2 via z.ai/Together/OpenRouter only if a local MoE is too weak for recommendation turns; decide all-local vs hybrid by testing on real rules tasks.
- Local MoE via llama-server (`--cpu-moe`, turbo3 KV): Gemma-4-26B-A4B or Qwen3-30B-A3B; plain `qwen3:30b-a3b` in Ollama was too slow on 8 GB. Related to roadmap 3 and 7.
- Ideas from Arcane Forge (arcane-forge.net), not brainstormed. Lead pick is 1+2 as one brainstorm:
  1. buff and rider toggles on the hero sheet (Bless, Hex, Smite) with live to-hit and damage;
  2. concentration and condition tracking (warn that casting X drops concentration on Y);
  3. spell loadouts per hero;
  4. hero JSON export and import;
  5. Discord roll webhook (low priority). Skip the homebrew workshop.
- Retrieval reranking and section-scoping as the next retrieval lever (grounding ceiling of the 8B model).
- Session prep chat-driven invocation: qwen3 unreliable on the 4-parameter `prep_session` tool call (args fail binding).
- NPC v2: setting-aware names and hooks via `ask_setting_lore`.
- DMG Object residuals: tighten `StatBlockScanner` / `IsObjectStatBlock` (hand-correctable).
- Level-up minors: clamp HP gain to 1 (very low CON); show `DipValidity` failed-prerequisite reason.
- Deferred changes `table-name-from-heading` (homebrew-only, moot for official books) and the homebrew table junk filter.
- Known extraction residue: GGR has 4 magic-item stat-line names bypassing the name gate; Sea Elf, Aarakocra, Kenku stay Monster (reprints).
- Live-host smokes never run: reground endpoint (`?judge=true`), dedup endpoints, encounter build-then-rate chat, level-up chat recommendation.
- Minor UX: removing the current combatant leaves no highlight until the next advance.
- Possibly resolved, status unknown: SCAG Chapter 4 (classes) extraction botch investigation (2026-07-16); later programmatic extraction replaced that path.
