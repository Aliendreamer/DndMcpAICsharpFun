## TOP PRIORITY (owner 2026-12-05) — dotnet/extensions adoption, step by step

Source repo: https://github.com/dotnet/extensions (src/Libraries). Owner reviewed it as 7 tables and wants to "move step by step".
Caching = **FusionCache** (owner uses it everywhere), never HybridCache.

**DONE 2026-12-06 — Table 1, Microsoft.Extensions.AI** (archived `openspec/changes/archive/2026-12-06-meai-adoption`): .NET 11 + C# 15 unions/runtime async, OTel chat/tool/embedding traces to Tempo, MEAI logging, FusionCache query-embedding cache, ConfigureOptions, structured output, EditionPinning/backstop as delegating clients, all held-back packages upgraded (MCP SDK 2.4.1 stateless, Tokenizers 3.0 + accent fix, xunit v3/MTP, FA 8, NSubstitute 6, MS CodeCoverage). Reducer trial: NOT adopted (24/30 facts vs our notes 30/30). Old line: Table 1, Microsoft.Extensions.AI** (openspec change `meai-adoption`, see item 36 below; spec = openspec/changes/meai-adoption (phases 0-6, owner checkpoint after each)): upgrade first (owner: "update to 11"),
then #2 UseOpenTelemetry (chat+embeddings → traces to the PCC OTel collector/Tempo; app exports metrics only today),
#3 UseLogging, #4 caching (embeddings via FusionCache), #5 ConfigureOptions, #6 structured output, #8 chat reducer vs our
conversation notes, #11 delegating clients (rebuild named-entity backstop / edition pinning). Deferred: #9 semantic model
routing + #10 failover (need a 2nd model, item 35), #12 voice/realtime (item 34).

**DONE 2026-12-06 — Table 4 Reliability** (archived `openspec/changes/archive/2026-12-06-http-resilience`, spec
`outbound-call-resilience`): every HTTP client via `AddDndResilience` (2 retries 200 ms ×2 jitter, cap 5 s, never on
timeout; breaker 50%/5/30 s/30 s; per-try timeouts kept, no total); MCP cooldown → breaker; `"ollama-ingest"` client
isolates ingest/extraction; extraction retry + Qdrant startup on Polly pipelines (extraction now retries exceptions
too); Qdrant via gRPC's own RetryPolicy (3 attempts on Unavailable, Debug retry log); Polly metrics `<client>-dnd`;
chat timeout shows the banner. `Http.Diagnostics` not adopted.

**DONE 2026-12-06 — Table 5 Telemetry/compliance** (archived `openspec/changes/archive/2026-12-06-log-masking`):
Microsoft `Compliance.Redaction` / `Telemetry` / `ExceptionSummarization` → **no — Serilog everywhere**. Instead
`Serilog.Enrichers.Sensitive` 2.1.0 globally (`LogMasking.WithDndMasking`, `***MASKED***`): email + credit card
defaults (IBAN default REMOVED — it masked hex cache-key hashes), `dndmcp_` keys, `Password/Pwd/PSW=` values,
props `ApiKey/AdminApiKey/McpApiKey/Password/Token`. No IP masking; exception text not masked (accepted gap).

**DONE 2026-12-06 — Table 6 Health** (archived `openspec/changes/archive/2026-12-06-health-endpoints`): `/health` liveness
only; `/ready` + `/health/ready` check postgres/qdrant (Unhealthy 503) + ollama (Degraded 200), 3 s timeout, JSON body
without exception text; Docker probes `/ready`; OTel skips `/ready`. Microsoft `HealthChecks.Common`/`Probes`/
`ResourceUtilization` NOT adopted (single host on Compose; Grafana covers resources). Open: `/ready` is unauthenticated
and opens a Postgres connection per call — revisit with the prod compose.

**DONE 2026-12-06 — Table 2 AI evaluation** (archived `openspec/changes/archive/2026-12-06-eval-reporting`): Reporting
11.0.1 + `aieval` tool; `ModelEval --mode trend` maps saved JSON reports to an HTML trend report per set
(`Tools/ModelEval/reports/aieval/<set>/report.html`, git-ignored, rebuildable; run-full.sh records every run). NOT
adopted (owner): Quality LLM judge (no strong local judge on 8 GB GPU, no paid cloud), NLP BLEU/F1 (needs reference
answers), Safety/Azure. Judge (Groundedness over saved tool results) can plug in later if a judge model appears.

**DONE 2026-12-06 — Table 7 small utilities** (archived `openspec/changes/archive/2026-12-06-test-helpers-clock`): one
injected `TimeProvider` for all app time + `ClockGuardTests` (no direct clock reads, no `TimeProvider.System` outside
the registration); repositories stamp on save; `FakeTimeProvider` + `FakeLogger` in tests (`CapturingLogger` deleted).
Hosting.Testing tried and dropped (no test gained; owner OK). `Options.Contextual` still "maybe later";
AsyncState/AmbientMetadata/AutoActivation/ObjectPool/HeaderParsing = no.
**dotnet/extensions tables FINISHED** (1, 2, 4, 5, 6, 7 done; 3 rejected). Remaining later items below.

**RESUME HERE (session paused 2026-12-07 for a restart).** Owner: "do these two one by one":
1. ✅ **DONE 2026-12-07 — FluentAssertions → AwesomeAssertions 9.6.0** (commit 0a1998a0, archived
   `openspec/changes/archive/2026-12-07-awesome-assertions-swap`, spec `central-build-configuration` updated). No
   fallout at all: namespace swap only (+ using re-sort by dotnet format); build 0/0, full suite 3197/3197.
2. ✅ **DONE 2026-12-08 — Keycloak sign-in** (archived `openspec/changes/archive/2026-12-08-keycloak-sign-in`): local
   login removed; realm `Dnd` in PCC (`harness/keycloak/Dnd-realm.json`), `dnd-admin` role, users keyed by subject,
   fresh-start migration; `/mcp` takes keys first, then Keycloak bearer tokens, + protected-resource metadata. Live:
   web sign-in/logout/admin all good; scripted MCP OAuth client works (offline_access realm fix 1e1e95ee / PCC e18df83).
   Claude Code CAN'T finish the OAuth: it refuses a non-https token endpoint (only localhost exempt) → stays on
   personal keys. Live accounts test/test (dnd-admin), player/player.

3. ✅ **DONE 2026-12-08 — MCP clients sign in through Keycloak** (archived
   `openspec/changes/archive/2026-12-08-keycloak-localhost-issuer`). Owner REJECTED https/mkcert for dev ("no need for
   https"; https waits until deployment). Instead the `Dnd` realm's public address is `http://localhost:8180` (realm
   `frontendUrl` + Traefik `:8180` entrypoint, PCC 5da3450); the app calls Keycloak through `Keycloak__BackchannelUrl`.
   `offline_access` is a realm DEFAULT scope (PCC d6bb09c) so MCP sign-ins survive web logout (30 days unused).
   Live: Claude Code login + search_dnd, Claude Desktop (owner confirmed), web, personal keys.

**NEXT:** nothing queued from this thread — ask the owner (later items below; https for Keycloak = with the prod compose).

**Later items, in order:**
- **Later (owner 2026-12-05): MCP OAuth via the existing Keycloak** — MCP SDK 2.x has hardened OAuth (RFC 9207 issuer
  check, PKCE S256 required, step-up scopes). Owner already runs Keycloak; idea: MCP clients authenticate with Keycloak
  OAuth instead of (or next to) personal `dndmcp_` keys. Deferred; do after meai-adoption phase 7.2 (SDK 2.x) lands.
- **Table 3 Documents/ingestion:** NO — DataIngestion duplicates our MinerU pipeline, MarkItDown rejected (spike
  2026-07-25), DocumentExtraction is an experimental wrapper, VectorData would replace working Qdrant code for no gain.

## FIRST PLACE — chat follow-ups after chat-tool-reach (owner, 2026-11-25)

State: 29/34 (85%) on the questions the fixes were made from (was 10/34). Judge the next steps on the 50 reference + 50 cross-check questions (never tune on the cross-check half).

REFERENCE RUN 2026-11-25 (report reports/reference/20261125-135104): 11/50 (22%), 35/150 runs, 0 blank, 3 infra (180 s eval-client timeout). 82 runs answered with no tool call (44 of 51 rules runs) and mostly invented the rule: F1. 29 runs searched but the tool text lacked the fact: F0. By category: lore 5/5, not-found 2/2, monster 3/7, rules 1/17, spell 0/8, class 0/7, item 0/4. Cross-check NOT run yet (run-full.sh stopped on exit 1; fixed). `--set all` takes about 2 hours at 3 runs (50 questions took 63 min).
BUILT 2026-11-25 (OpenSpec chat-grounded-answers, deployed, reference re-run below): F0 and F1 below, srd/srd52 arguments removed (0 entities carry the flags), eval timeout 300 s. Without the model, 44 of 48 reference questions now get their fact into the lookup text (left: long Sorcerer text misses Metamagic, Intellect Devourer not found by description, Niv-Mizzet row wrong, 30 miles in a table).
REFERENCE RE-RUN 2026-11-25 (report reports/reference/20261125-175636): 44/50 (88%), 129/150 runs, 0 blank, 85 runs searched by the app, 2 infra (300 s timeouts; both cases still pass 2/3). class 5/7, item 4/4, lore 4/5, monster 6/7, not-found 2/2, rules 15/17, spell 8/8. Left: exhaustion-4 (adds levels 5-6; scorer also rejects the correct 'maximum HP is halved', and one accepted run was wrong), fast-travel and barbarian-17 (facts sit in tables), metamagic-cost (long Sorcerer text), intellect-devourer (found, but the cut text misses Devour Intellect), lightning-rail (Orien right, says Mark of Handling). Cross-check still NOT run; it decides whether 88% generalizes.
GOAL MET 2026-11-26 (short persona, commits 617fe868 + 4e2f76b5): the long persona suppressed tool calls (direct Ollama probe, 8 reference questions: old 3/8, none 7/8, short 6-8/8; misses wrote the <tool_call> inside thinking, which Ollama drops, so the app lookup stays as the safety net). Reference 42/50 (84%; class 6/7, item 2/4, lore 4/5, monster 5/7, not-found 2/2, rules 15/17, spell 8/8; app searched 45 of 150 runs, was 85; 3 timeouts). CROSS-CHECK FIRST RUN 42/50 (84%; class 6/7, item 1/4, lore 4/5, monster 6/7, not-found 2/2, rules 15/17, spell 8/8; app searched 33). Item is weakest on both. DONE 2026-11-26 (cbe23239): the chat runs <tool_call> blocks written in the thinking (ThoughtToolCalls) before its generic lookup; search_entities type=Item now matches Item/MagicItem/Weapon/Armor (the model asked Item and got a mundane Staff). Item category 4/4 on both sets, 12/12 runs each. FULL RE-RUN 2026-11-26: reference 41/50 (82%, 1 timeout; app searched 49), cross-check 42/50 (84%; spell 6/8 flagged). Items gained, other categories swung by 1-2 cases: noise. Reference: 31 cases 3/3, 10 at 2/3, 2 at 1/3, 7 at 0/3 (exhaustion-4, long-jump, fast-travel, barbarian-17, metamagic-cost, intellect-devourer, shadar-kai). 12 borderline cases decide the score run to run.
F6 (pages BUILT, deployed and checked 2026-11-25: 13 of 13 cited pages right in a 17-question rules smoke (15/17); extra claims open). Cause: no page in results, stored pages are PDF pages (PHB +1, FTD +2, DMG 0...), and the persona example itself said "p. 72". Original note: WRONG PAGE NUMBERS AND EXTRA CLAIMS (found in the re-run): the score only checks key facts. Of 66 page numbers cited, 9 were within 1 page of the question's evidence entity (Advantage 'p. 72', Concentration 'p. 212'); search_entities results carry no page, so most look invented. Also extra wrong claims around a right answer (troll and dragon turtle as Beasts under Polymorph). Pass page in results or forbid page citations.
F0 (built). FULL TEXT FROM search_entities: EntityRetrievalService.SearchAsync cuts each snippet to 240 characters and qwen3 almost never follows with get_entity (1 of 37 search_entities runs); it then fills the gap from memory (Power Word Kill "no limit", Shadow Blade "1d6 force"). Return enough text for the top/exact-name hit (watch num_ctx 8192). Not all 29 are cut text: some are misses (tarrasque not found once, bag of holding once).
F1 (built: the chat runs search_entities + ask_rules itself and asks again). FORCE A SEARCH (owner: "seems interesting"): when the model answers a game question with no tool call, the app makes it search and answer again. 13 of the 19 failed runs on 2026-11-25 (class facts, Dodge, half cover) had no tool call. Ollama has no tool_choice; needs a design (re-prompt vs the app searching itself and adding the result).
F2. FULL BOOK NAMES in tool results: results carry codes (EGW, MTF, MPMM) and the model invents titles for them ("Eternal Ghoulwind"). Map with BookCatalog; search_dnd results carry no book or page at all.
F3. SMALLER FIXES: steer one named monster away from list_entities (it returned Roper for Giant Octopus and Shrieker); always show AC and HP for NPC parties.
F5. DATA: PHB Great Weapon Master text reads "take a 5 penalty" (the minus sign is lost); check other feats/rules for lost minus signs (Sharpshooter reads -5 correctly).
F4. SCORING: accept "doesn't appear in" / "does not appear in" in the not-found cases.

## Owner-requested LATER items (added 2026-11-08). Not started; pick up after the current extraction review work.

1. ✅ DONE 2026-12-02 — chat source chips per answer, saved with it, BookPagePanel page reader; book titles fixed (archive: chat-source-pages)

2. ✅ DONE (closed 2026-12-21; all three parts and leftovers shipped) — APP REDESIGN (owner, started 2026-12-10): keep OUR theme (no new colours), sidebar layout. Three parts:
    (1) ✅ DONE 2026-12-11 library + in-app book reader (archived `book-library-reader`). (2) ✅ DONE
    2026-12-11 formatted answers + monster/spell/item cards (archived `chat-answer-cards`; live with real questions).
    Parked: ✅ 2026-12-20 cards for monsters inside build_encounter results (`leftovers-dec20b`); scan errors in book text show on cards (2014
    Goblin Shortbow). (3) Campaign + Hero pages ✅ DONE 2026-12-11 (archived `campaign-hero-pages`, with the chat
    scroll and phone input fixes). Game table + Scratchpad ✅ DONE 2026-12-11 (archived `game-table-scratchpad`: fight first, tabbed
    dice/encounter/log, one-tap dice, add-to-fight on request, party once, numbered copies, monster AC, campaign
    edition). ✅ 2026-12-20 encounter theme matches name/type/tags by words (`small-leftovers-dec20`).
    Review page: owner said it was fine; only fixed 2026-12-11 (7927d20e): click the page image for full size, no
    sideways scroll on a phone. **REDESIGN FINISHED. NEXT: nothing queued — ask the owner.**
    Detour ✅ DONE 2026-12-11 (archived `level-up-spell-lists`): level-up and build advice offer only spells the class
    can learn; the subclass is asked for once, from the full list. ✅ 2026-12-20 planner speed: exact lookups without embedding + cached options, 13.8 s → 0.4 s (`leftovers-dec20b`; the feat choice still ranks with one embedding);
    ✅ 2026-12-20 duplicate feats (fixed 12-11/12) and Warlock Mystic Arcanum pick (`small-leftovers-dec20`);
    ✅ 2026-12-20 "Beast Master Companions" is now a Rule via a new `type` override (`leftovers-dec20b`).
    Small leftovers of (1): ✅ 2026-12-20 entry search rows show their page (`leftovers-dec20b`); ✅ 2026-12-20 a new book shows in the library at once (`small-leftovers-dec20`).

3. ✅ DONE 2026-12-21 — tried `qwen3.5:9b` (q4_K_M 6.6 GB; 15% spills to CPU at 16k context; newest Qwen with a ~8B size on Ollama). Reference 67/71 in ~28 min vs ministral 65/71 in ~18; cross-check 51/53 in ~20 min vs ministral 51/53 in ~10. Same quality within noise, half the speed: ministral stays. Reports `20261221-003651`, `20261221-005700` (qwen), `20261221-010716` (ministral cross-check).

4. ✅ DONE 2026-12-15 — popular flavour builds base list, builds page with admin edit, hero created from a build (archive: 2026-12-12-popular-builds, 2026-12-15-hero-from-build). Left: chat/recommend_build don't use builds.

5. ✅ DONE (found closed 2026-12-21: shipped as archived `2026-12-13-practice-heroes` + `2026-12-15-hero-from-build`; /heroes, /heroes/new, practice level-up) — PRACTICE HEROES OUTSIDE CAMPAIGNS (owner, 2026-12-12): build a hero with no campaign, as an experiment,
    and take it to level 10 / 16 / 20 "to see how it looks". Today heroes live under a campaign
    (`/campaigns/{cid}/heroes/{id}`, snapshots, Level-up planner tab). Natural link: "try this build" from /builds.
    Not scoped; brainstorm first. Also open from the same day: extend all 19 builds' tables to level 20 (proposed);
    News sources ✅ BUILT 2026-12-12 (openspec `news-sources`): D&D Beyond + EN World + Wargamer bands on a one-screen
    /news; Polygon (blocks bots) and Bell of Lost Souls (mostly Warhammer) removed by owner. Builds tables run to level
    20 ✅; a stacked /builds layout was tried and REVERTED (owner: side-by-side is clearer). Archive both pending "commit".

6. ✅ DONE 2026-12-21 (archived `2026-12-21-scratch-encounter-result`) — monsters carry 5etools environments; the encounter panel (Scratchpad + Game table) keeps one terrain, has an Environment choice, compact monster cards (expand → full card) and Reroll; chat build_encounter unchanged. Was: SCRATCHPAD ENCOUNTER RESULT IS TOO THIN (owner, 2026-12-12, screenshot of /scratch): "Build" for 4 heroes
    level 5, Medium, 2024 shows only one line — "Medium · Total XP 4100 · Adjusted XP 4100 / Monsters: 1× Mammoth,
    1× Giant Shark" — an odd mix (a shark on land, no theme), no monster cards/stats, no reroll/swap, no way to take it
    to a fight or campaign, and the right panel leaves most of the screen empty. Known related gap: Theme is an exact
    monster keyword ("goblin" found nothing for a level 3 party). Owner: "we should improve this later". Not scoped;
    brainstorm first (what a good result shows; environment/theme coherence; cards like chat-answer-cards; reroll).

7. LATER — TRY Qwen4-35B-A3B AS THE LOCAL CHAT MODEL (also: llama-server `--cpu-moe` + turbo3 KV route, Gemma-4-26B-A4B / Qwen3-30B-A3B; plain Ollama qwen3:30b-a3b was too slow on 8 GB) (owner, 2026-12-12): a post claims it runs with its full
    1M-token context on one RTX 3060 (12 GB VRAM, 16 GB RAM) — an MoE with ~3B active params. Owner's card has 8 GB
    VRAM shared with the display/games (see memory: warn before GPU runs), so check fit (quant, offload, context
    actually needed ~32-64k) before any run. Measure with the model-eval skill against the qwen3:8b pins (reference
    65/71, cross-check 51/53) — this is the "local model upgrade" lever on the companion roadmap. Unverified claim; try.
    OWNER 2026-12-19: we may need to switch the RUNTIME, not just the model — to Strata or Basalt (owner-named; not yet
    identified, a web search found nothing by those names: get links from the owner before the brainstorm). People do
    "insane things" with Qwen's MoE models (few active params, experts offloaded to RAM/SSD), which Ollama may not
    allow. So the brainstorm covers: which runtime (Ollama vs Strata vs Basalt vs plain llama.cpp with expert
    offload), whether it speaks the API the chat uses (MEAI IChatClient over Ollama today; an OpenAI-compatible endpoint
    would need a client swap), tool-calling support, compose/PCC wiring, and GPU fit on the 8 GB shared card. Same eval
    gate as above; warn before any GPU run.
    RECON 2026-12-21 (web search, unverified self-reported numbers; owner to confirm which ones they meant):
    GPU here = RTX 5070 Laptop (Blackwell), 8 GB. Candidates: (a) Strata — https://stratallm.org/ , MIT, MoE expert
    offload across VRAM/RAM/NVMe with expert prefetch, claims 12-18 tok/s on a 125B MoE; (b) Basalt for Blackwell —
    https://hoangyell.com/basalt-blackwell-inference-explained/ (repo jesdga95/basalt): hot experts in VRAM, cold in
    pinned RAM then SSD — matches this card; (c) Basalt by goodmai — https://github.com/goodmai/basalt — Mac/MLX only,
    NOT usable here. Open questions for the brainstorm: does (a)/(b) expose an OpenAI-compatible API with tool calls
    (the chat uses MEAI IChatClient over Ollama), does it run in Docker on WSL2 with the CUDA toolkit we have, and which
    Qwen MoE fits 8 GB VRAM + RAM.
    OWNER 2026-12-21: try Strata (stratallm.org); GPU run allowed now. TRIED 2026-12-21: image ghcr.io/niko1221/strata:latest-cuda13 (engine 0.1.84; 0.2.20-cuda13 fails on 8 GB: 'not enough VRAM'), Qwen3.6-35B-A3B UD-Q4_K_XL, 16k context, KV q4_0, no draft layer, no vision: loads (7.3 GB VRAM), OpenAI tool calls work, but ~13 tok/s and a 4.9k-token prompt took 69 s and spent all 300 tokens thinking; the app talks only Ollama (needs an OpenAI client), and Strata fills the GPU so Ollama embeddings can't share it. No eval run. RETRIED same day with Strata's own build Qwen4-35B-A3B 'Compact' (FAMILY=qwen4-35b-a3b MODEL=Compact, 15.3 GB, image latest-cuda13, 16k ctx, vision off): 5,864-token prompt read in 3.2 s (1,853 tok/s), 26-46 tok/s answers, Fireball tool call 2.3 s, 7.4 GB VRAM (3.4 GB expert cache on the card). The GGUF route was wrong (0 experts on the card, prompts on 6 CPU threads). OWNER 2026-12-21: do it, as the LAST change; the chat model must be TRANSPARENT (a setting picks Ollama or an OpenAI-compatible server such as Strata, no code change to switch). Then the reference eval on Strata vs ministral. ✅ DONE 2026-12-21: ChatModel:Provider switch (5c87952b) + ChatModel:ReasoningEffort (56bed238). Reference eval on Strata Qwen4 Compact (reasoning none, untuned persona): 65/71 = ministral baseline 65/71, 20 min; class 14/18 (−3). App back on ministral; container `strata` stopped (volume strata-data kept). Owner decides whether to adopt / try smaller builds.
    TRIED 2026-12-26 (Ollama now 0.40.26; ministral re-checked on it: 63/71, 45 tok/s, no change). Three new models, all dropped, files deleted with the owner's yes: (a) MiniCPM5-15B Q4 (40 tok/s, 6.2 GB VRAM): grader 9/10, really 7/10, wrong rules; (b) LFM2.5-8B-A1B (130 tok/s): 7/10, prints its thinking into the answer; (c) community Qwen4-25B-A3B Q4_K_XL through Ollama's own llama-server with `--moe-cache-fit` (experts in RAM, thinking off): 30 tok/s, 10/10 on the small set, then 22 of the 25 it answered in the full set against ministral's 23 on the same 25. It filled the PC's RAM (46 of 47 GB in WSL, swap full, PC unusable), so the run was stopped. RULE: an MoE with experts in RAM costs the owner's PC about 24 GB; ask first, with that number, and set a limit. Also seen: a question that names a spell but asks a rule ("concentrating on Haste, 34 damage, what DC?") was answered wrongly by ministral and Qwen4: both read only the spell and missed the concentration rule.

8. ✅ DONE 2026-12-13 — Bastion planner and campaign Bastion turns, dmg24 basic facilities from 5etools (archive: openspec/changes/archive/2026-12-13-bastions)

9. ✅ DONE 2026-12-21 — design-pattern review: `docs/audits/2026-12-21-design-patterns.md`. Fixed the bugs it found (stale Bastion/weapon caches + class re-warm after a book change, hero+snapshot in one transaction, fight start reads only 23505 as a lost race); ranked items 2–9 stay in the doc for when that code is next touched.
10. ✅ DONE 2026-12-14 — admin area, Keycloak user admin (soft delete, 6-month purge), Admin ▸ Eval tab (archive: remove-legacy-llm-extraction, admin-area-and-users, eval-tab). Parked minors: two weak tests; imported run with infra errors can set the imported "full" size.

11. ✅ DONE 2026-12-19 — admin look-only view as a user: cookie principal, DB read-only, notice to the user (archive: view-as-user)

12. ✅ DONE 2026-12-15 — hero from a build with drift reminders; off-build picks need a confirm (archive: hero-from-build)

13. ✅ DONE 2026-12-20 — SignalR live pages, live fight view (Akka actors), dice box, live book job progress (archive: live-campaign-pages, live-fight-view, table-dice-box, live-book-job-progress)

14. ✅ DONE 2026-12-21 — table state for roll bonuses: Aura of Protection (per-hero aura state on the Game table, RLS, live) and Dueling ("One weapon in hand" tick box); archived `2026-12-21-table-aura-and-dueling`. Cloak/Ring of Protection and Slippery Mind were done 2026-12-19.
15. ✅ DONE 2026-12-20 — self-hosted Langfuse: trace per chat/eval turn, Open trace links, eval scores, datasets, 30-day cleanup (archive: openspec/changes/archive/2026-12-20-langfuse-chat-traces)

16. ✅ DONE 2026-12-20 — prose blocks from the book extractor's blocks job; MinerU and its cache removed; other 18 books keep MinerU chunks until re-ingested (see 37) (archive: blocks-from-book-extractor)

17. ✅ DONE 2026-12-19 — realm profile username+email, dnd Keycloak theme, Change password link, app also at dnd.pcc.localhost (archive: 2026-12-19-keycloak-profile-theme-devinfra, dnd-app-on-traefik)

18. RUN SESSION PAGE + CAMPAIGN HANDLING REDESIGN: CLOSED by owner 2026-12-25 ("we can close this one we did a lot of job").
The campaign/session redesign was covered across many changes: 19 campaign members (roles/invites/RLS), 53 session attendance
(who is online + "not participating", start session), the Sessions tab/journal, the Game table layout, party rest in the session,
history/notes tabs, and the many run-session/Game-table UI fixes through 2026-12-25. No separate brainstorm needed.
(original: owner wanted to redesign the "Run session" page and overall campaign handling, 2026-12-13.)

19. ✅ DONE 2026-12-15 — campaign members: Co-DM/Player/Viewer roles, invite by exact email, Postgres RLS (archive: campaign-members)

20. ✅ DONE 2026-12-13 — library pages pre-rendered once, auto-render on register; 5,093 pages cached (archive: library-page-prerender)

21. ✅ DONE 2026-12-21 — web search asks SearXNG once per site in `SearXNG:AllowedDomains` (appsettings; owner adds rpgbot.net, dndbeyond.com, …), merged round-robin; nothing stored; search_web still only on request (4693644e). Was: LEARNING SOURCES (owner, 2026-12-12): add sites like https://rpgbot.net/2024-dnd/2024-dnd-meta/ and
    D&D Beyond as sources the app learns from (meta, builds, optimisation advice). Not scoped; brainstorm first
    (terms of use, what is stored — links/summaries vs text, how it reaches chat/search).
    OWNER 2026-12-21: live web search only — store nothing; search_web looks rpgbot / D&D Beyond up when asked.

22. 5ETOOLS BOOKS NOT IN THE CORPUS (owner list, 2026-12-06; sizes ≈ tokens of 5etools text):
    Forgotten Realms: Adventures in Faerûn (2025) 141k · The Book of Many Things 96k · Mythic Odysseys of Theros 91k (also
    a PDF in books/, see 23) · Volo's Guide to Monsters 88k · Forgotten Realms: Heroes of Faerûn (2025) 76k ·
    Acquisitions Incorporated 65k · Sigil and the Outlands 59k · Sage Advice Compendium 2014 + 2025 42k · Eberron: Forge
    of the Artificer (2025) 40k · Minsc and Boo's Journal of Villainy 26k · Netheril's Fall, Lorwyn, Astral Adventurer's
    Guide, 6 Plane Shift booklets and other small ones ~150k. Listed apart (non-game material, probably skip — confirm):
    3 cookbooks (Heroes' Feast ×2, Puncheons and Flagons), crochet patterns, the tarot deck, the Deck of Many Things card
    list. Not started; pick order with the owner, then the book-ingestion skill (always pass `fivetoolsSourceKey`).
    **OWNER IS LOOKING FOR THESE 5 PDFs (2026-12-10)** — no PDF in books/, so blocked until the owner adds them:
    (1) Forgotten Realms: Adventures in Faerûn (2025, `FRAiF`, 42 monsters); (2) Forgotten Realms: Heroes of Faerûn
    (2025, `FRHoF`); (3) Eberron: Forge of the Artificer (2025, `EFA`); (4) Volo's Guide to Monsters (2014, `VGM`, 143
    monsters, mostly reprinted in MPMM); (5) Mythic Odysseys of Theros (2014 rules, `MOT`, 51 monsters). The three 2025
    books use 2024 rules and may need new 2024 layouts plus `systems.SYSTEM_BY_SOURCE` entries.
    PARKED 2026-12-10: the owner couldn't find the official Theros book for free; wait until the owner brings a PDF.
    WARNING, two files in books/ are NOT the Theros book, do not register them (this also corrects item 23):
    mythic-odysseys-of-theros.pdf (9-page "Wrath of the Forsaken" handout, now also damaged) and A_Theros_Bestiary_*.pdf
    (268-page fan-made DMs Guild book, ~348 stat blocks, unofficial, no 5etools data).
    First check every new PDF is the real book (page count, contents).
23. ✅ DONE 2026-12-21 — Magic Items by Rarity registered (book 22, 2014, no 5etools key) and its text ingested (14 chunks); the other PDFs skipped by owner. Was: UNREGISTERED PDFs IN books/ (owner, 2026-12-05): five PDFs sit in books/ but were never registered/ingested — Mythic Odysseys of Theros + Magic Items by Rarity (owner: "probably yes", likely worth registering + extracting; Theros 5etools key MOT), Player's Basic Rules + Dungeon Master's Basic Rules + System Reference Document (owner: "mostly noise" — overlap the PHB/DMG; decide, probably skip). Review each, then use the book-ingestion skill for the keepers. (Same day: 25 duplicate PDF copies + dead Marker caches deleted.)
    OWNER 2026-12-21: register only Magic Items by Rarity; skip Basic Rules, SRD and both Theros files.

24. Standalone desktop app: PARKED (owner 2026-12-25, "we park they are not relevant"). Was: a separate desktop client (owner, 2026-11-08); brainstorm with the mobile app (shared MAUI client?).
    OWNER 2026-12-21: later (with 25).

25. Standalone mobile app: PARKED (owner 2026-12-25, "we park they are not relevant"). Was: a separate mobile client (not just the responsive Blazor UI); platform (MAUI vs PWA vs native), offline, features, auth. Note: 52 (mobile-friendly responsive) is separate and stays.
26. MCP OAUTH + MCP EVENTS (owner, 2026-12-05; LATER, after the personal-key parity work): (i) ✅ DONE as roadmap 3 (2026-12-08, MCP clients sign in through Keycloak, `/.well-known/oauth-protected-resource`); only (ii) is open — replace/augment personal MCP keys with the MCP spec's OAuth authorization flow (client opens a browser login); (ii) "MCP events" — owner pointed at https://github.com/dotnet/extensions. A 2026-12-05 check found NO MCP-events feature in that repo's README/src top level (not exhaustive: Libraries/ + Microsoft.Extensions.AI not opened); the C# MCP SDK (modelcontextprotocol/csharp-sdk) has ModelContextProtocol.Extensions.Tasks (long-running tool calls with status polling) and an identity-assertion auth grant. Confirm with the owner what "events" means (server→client notifications? Tasks?) before designing. RECON 2026-12-21: the likely match is the MCP Tasks extension (SEP-2663,
https://modelcontextprotocol.io/seps/2663-tasks-extension), C# package `ModelContextProtocol.Extensions.Tasks`
(`WithTasks()` on the server builder; tasks/get, tasks/update, tasks/cancel; server pushes `notifications/tasks`
status updates). Needs MCP protocol 2026-07-28 = C# SDK v2+. Fit here: long tools (session prep, encounter builds,
eval runs) could run as tasks with progress instead of blocking. Owner to confirm this is what "events" meant.
    OWNER 2026-12-21: (ii) = the MCP Tasks extension. WAIT until the C# SDK supports server push / progress (today polling only, no progress text). When built: in-memory task store (1 h retention, lost on restart), tasks for prep_session, build_encounter, recommend_build, plus NEW admin-only MCP tools for eval runs and book jobs.

27. ✅ DONE 2026-12-05 — every companion tool honours the edition; personal MCP keys give all 20 chat tools over MCP (archive: 2026-12-05-edition-aware-companion-tools, 2026-12-05-mcp-full-parity)

28. ✅ DONE 2026-12-05 — guard only: extract-programmatic returns 409 when the canonical file exists unless ?force=true (archive: 2026-12-05-extract-programmatic-reextract-guard)

29. ✅ DONE 2026-12-20 (confirmed from EvalRuns) — chat quality goal 90% met: reference 68/71 = 95.8%, cross-check 50/53 = 94.3% (no archive; eval work)
30. ✅ DONE 2026-12-05 — edition filters for 2024 back, "2014"/"2024" required on search and encounter tools (archive: 2026-12-03-chat-edition-aware, 2026-12-05-edition-aware-companion-tools)

31. ✅ DONE 2026-12-05 — every non-Lore entity carries relatedLore, get_entity(includeLore), named entry ranks before same-named Lore (archive: 2026-12-05-entity-related-lore, edition-ordered-lore, named-entry-before-lore). Left: backstop never passes includeLore; batched lore fetch pulls full payloads; weak ftd/ggr links.

32. ✅ DONE 2026-12-05 — formula HP/AC served as printed, backstop fetches lore on lore questions, search_dnd lore offer (archive: 2026-12-05-small-leftovers-dec05)
33. ✅ DONE 2026-12-05 — plan_level_up works from className+currentLevel without a hero; router fix (archive: 2026-12-05-level-up-without-hero)
34. DROPPED by owner 2026-12-21. Was: VOICE — MEAI Realtime / speech-to-text / text-to-speech, "if we ever want to have voice in the app" (talk to the companion at the table). Realtime needs a model that supports live audio (cloud, e.g. OpenAI realtime); local Ollama does not.
35. DROPPED by owner 2026-12-21 (chat already ~94%; no second model needed). Was: Microsoft.Extensions.AI `SemanticRoutingChatClient` (pick a MODEL by example phrases: small model for easy questions, big for hard) and `FailoverChatClient` (try the next model when one fails). Both need a second chat model first.
36. ✅ DONE 2026-12-06 — dotnet/extensions adoption (OTel, logging, FusionCache, options, structured output, delegating clients) (archive: 2026-12-06-meai-adoption). Left: C# typed God/Faction/Location/Plane/Feat/Background records vs programmatic keys; local chat-model upgrade (see 3, 7).

37. ✅ DONE 2026-12-21 — all 19 books' prose chunks now come from the book extractor (17 re-ingested tonight, ~1 min each). VRGR's bookmark pages didn't line up (6 chunks): the heading TOC is now used whenever bookmarks place under half the chunks (`adbba015`) → 1962. Reference eval after: 65/71, same as the two runs before.
38. ✅ DONE 2026-12-20 — `.mcp.json` langfuse server with headersHelper from devinfra config.conf; read tools allowed (archive: openspec/changes/archive/2026-12-20-langfuse-mcp-claude-code)

39. ✅ DONE 2026-12-20 — eval turns recorded as Langfuse v4 experiments via span attributes, scores on the item root (archive: openspec/changes/archive/2026-12-20-eval-runs-as-experiments)

40. ✅ DONE 2026-12-20 — cold-turn trace lost because collector tail sampling dropped it; new langfuse-labelled policy in scriptsRepo docker/otel/config.yaml (no archive)

## Moved from the old companion roadmap (owner, 2026-12-20)

41. ARCANE FORGE IDEAS (arcane-forge.net). (1)+(2) ✅ DONE 2026-12-21 (archive 2026-12-21-buffs-and-concentration): Bless/Bane/Hex/Hunter's Mark
tick boxes in the dice box (server-rolled, named in the result), and concentration per fighter in the running fight
(replace asks first, save DC after damage, ends at 0 HP/incapacitated; players see it on player fighters only). (4) ✅ DONE 2026-12-21 (archive 2026-12-21-hero-json-export-import): Export/Import JSON on /heroes; imports become practice
heroes, validated, without edit/level history. (3) ✅ DONE 2026-12-21 (archive 2026-12-21-spell-loadouts): named spell loadouts per hero (table + FORCE RLS,
owner writes), active one marked prepared on the hero page. Still open: (5) Discord roll webhook — DROPPED by owner 2026-12-21. Skip the homebrew workshop.
42. ✅ DONE 2026-12-21 — session prep from chat: ministral binds all 4 `prep_session` arguments; the router now offers the tool for "prep my next session" wording too (372877f7).
43. ✅ DONE 2026-12-21 — NPC v2: `generate_npc`/`generate_npc_party` take optional `setting`/`campaignId` and return cited setting passages (same access rule as `ask_setting_lore`; `9de9163f`, `a74d51af`). Live chat check pending (app on ministral).

44. ✅ DONE 2026-12-21 — bUnit in the test stack; 41 component tests for DiceBox, AuraPanel, the fight tracker and player panel, the Game table and campaign members/invites, all through real services under RLS (`1b349ff9`, `c31c85e5`, `5f1af4b0`, `50ccf7e9`). Was: COMPONENT TESTS FOR THE BLAZOR PAGES (owner, 2026-12-20). The project has no component-test setup (no bUnit), so page
decisions — what a role sees, switches and buttons, refusal and look-only handling, live reloads keeping unsaved
edits — are only checked by hand in the browser. Add bUnit to the test stack (Directory.Packages.props +
Directory.Build.targets) and cover the pages with the most rules first: DiceBox (Dueling tick box), AuraPanel,
CampaignTable, the fight tracker, Campaign members/invites. Found during roadmap 14.
45. DONE 2026-12-25 (archived `2026-12-25-encounter-rewards`, live, suite 3577), with secret items for the DM and the hero's owner.
ENCOUNTER TREASURE / REWARDS (owner, 2026-12-21): the Encounter builder also gives the reward for an encounter,
reusing as much as possible. Found 2026-12-21, what exists: 5etools `5etools/loot.json` has every treasure table for
both editions (DMG + XDMG): individual treasure and hoards by challenge band (0-4, 5-10, 11-16, 17+), gemstones, art
objects, Magic Item Tables A-I (2014) and the 2024 tables by rarity/theme, plus FTD dragon hoards. In Qdrant the
DMG 2014 tables exist only as Lore TEXT (chat can find them), scattered under odd ids: Magic Item Tables B-I have
their own entries, but Table A and the hoard tables sit in `dmg14.lore.gp-pp`, `gp-pp-trimmed`, `potions-trimmed`,
the individual-treasure tables in `identifying-a-magic-item-trimmed`, and at least one row is lost (Hoard 11-16 jumps
from 07-09 to 11-12). Nothing is structured (StructuredTables: only PHB/XPHB class tables + 5 XDMG Bastion tables), so
rolling needs rows from 5etools loot.json; the Lore text stays for chat.
46. DONE 2026-12-25 (archived `2026-12-25-dmg14-treasure-tables`, book 3 re-embedded, suite 3580).
MAYBE (owner, 2026-12-21: "maybe we do it or not but to not forget") — CLEAN UP THE DMG 2014 TREASURE TABLE TEXT in
`books/canonical/dmg14.json`: one proper entry per table (Magic Item Table A, Treasure Hoard 0-4 / 5-10 / 11-16 / 17+,
Individual Treasure 0-4 / 5-10 / 11-16 / 17+) instead of text buried in `dmg14.lore.gp-pp`, `gp-pp-trimmed`,
`potions-trimmed` and `identifying-a-magic-item-trimmed`, and restore lost rows (Hoard 11-16 jumps from 07-09 to
11-12; check every table against the page images or 5etools loot.json). Use the book-ingestion skill (overrides +
loss guard, never strip text another entity doesn't hold). Helps chat answers about treasure; 45 doesn't need it.
Magic item entries are fine: dmg14 275 and dmg24 348 MagicItem entities, all with rarity. Reuse: the encounter's
CR band, the server dice (`CryptoRandomSource`), magic item entities for the rolled names (links to their entries),
the saved encounter (keep the reward with it), the advisor pattern (model may theme it, code rolls). The Magic
Items by Rarity book (22) is text only and badly read (columns merged, every chunk titled "Common Items Uncommon
Items"); the 5etools tables make it unnecessary for this.
47. SHORT AND LONG REST (owner, 2026-12-23: "put on the roadmap short long rest we dont handle this"). OWNER 2026-12-23:
build it BEFORE 1.0.0 (the release is postponed for it), as several specs ("multispec big change"), and cover how rests affect
heroes. DONE 2026-12-24: all four specs, `hero-current-state`, `hero-rests`, `hero-feature-uses` (counters only for the two Player's
Handbooks) and `rests-at-the-table`, are built and archived; the Game table layout (`game-table-layout`) too. What follows is what was found before the build. Every save of a hero adds a `HeroSnapshots` row, so spending a slot must not go through a snapshot.
Use counts as data: 5etools `class/foundry.json` has them for at most a quarter of the PHB/XPHB features that name a rest
(2014 classes: 1 of 27); class table columns give Rages, Ki/Focus, Sorcery Points, Channel Divinity. Found 2026-12-23, what exists: the hero sheet has
`CurrentHitPoints` (changed by hand in the hero editor or by the HP review when a fight ends) and `UsedSpellSlots` (shown
as left/total on the hero page, but nothing in the app changes it). Missing: any rest action, spent Hit Dice, temporary HP,
exhaustion on the sheet, and how often a feature was used (Second Wind, Rage, Channel Divinity …). To decide or watch:
warlock pact slots share the one `SpellSlots` array with normal slots, but come back on a short rest; the 2014 and 2024 rest
rules differ (rule entries `phb14.rule.short-rest`/`long-rest`, `phb24.rule.short-rest`/`long-rest`); which features come
back on which rest is mostly rules text, so check 5etools for structured data and never guess; who may rest whom (player
their own hero, DM the party); a rest during a running fight; a rest as an entry in the session journal. OWNER 2026-12-23: the
split into four specs is ok (current state, rests, feature uses, Game table); internet sources are allowed for the feature
uses. Checked: github.com/foundryvtt/dnd5e `packs/_source` (code MIT, items marked CC-BY-4.0, so credit is needed) has count
and recovery for 48 of 138 PHB/XPHB features that name a rest: 2014 classes 10/19, subclasses 5/26; 2024 classes 26/34,
subclasses 7/59 (SRD only). With the sources of 49 added, 123 of 138 have a recovery (99 in two or more sources; they agree on
the short rest in 93 of those 99, and the 6 others are "one use back on a short rest" details). The 15 left, and every number,
are checked against the rules text in our own books.
48. TRY `IDecisionClient`: PARKED 2026-12-25 (experimental, no client for Ollama yet, the model does not fit on the 8 GB card). Original note
(owner, 2026-12-23; link https://msft.it/6010xZiWs, article
https://devblogs.microsoft.com/dotnet/decisions-dotnet-preview/). Experimental API in Microsoft.Extensions.AI 11.1.0 (we are on
11.0.1; warning MEAI001): ask a decision model closed questions (yes/no, choice, score) and get a probability for every
allowed answer, so the app acts when the model is sure and asks when it isn't. Hosted (OpenAI/Azure, Microsoft Foundry) or
local: the article says llama.cpp and Ollama serve open decision models such as LiquidAI d1. Not started, not brainstormed.
Places to look at here: the chat's `QueryRouter` (which tools to offer), the "which book do you want?" question, and grading
answers in the eval. To check first: does our Ollama version serve such a model, and does it fit beside the chat model on
the 8 GB card; a change to the chat needs an eval run the owner agreed to. Related: 35 (dropped).
49. CHECK OTHER PROJECTS' DATA: DONE 2026-12-25 (archived). Our book files were compared with four other projects, as facts only; the mistakes
found were corrected in `books/canonical`, and the charges of magic items became 62.
50. A SESSION FROM ITS STORY. PART 1 LIVE 2026-12-26 (change session-from-story): session, history, notes and rolls from a tagged text, with a
preview and the badge "From a story". PARTS 2 AND 4 LIVE 2026-12-26 (changes story-hero-changes: hit points, spent things, uses, experience,
treasure, the party stash; story-without-tags: "Find the tags"), archived after the owner's look; part 4 was tried on the real model 2026-12-26: the first
instruction called every secret history, fixed the same day (the model lists secrets first; those stay private). Three fresh stories
2026-12-26: all 7 secrets private, 2 harmless paragraphs private too; it misses many facts (lost hit points, experience), which the DM types. PART 3 LIVE 2026-12-26 (change `fights-by-round`: rounds kept at the Game table, `#fight` in a story), waits for the
owner's look. Gifts, hand-over and rewards can no longer happen twice after a lost connection (live 2026-12-26). The owner's decisions are under "Later" in `openspec/changes/archive/2026-12-26-session-from-story/design.md`. The original request (owner, 2026-12-23: "if text is given with rounds story our model should be able to reproduce campaign
session, we will expect tags like fight round history rolls some template and we … should be able to create the objects"). The owner
confirmed the idea ("yes you got the idea"); not started, no spec yet, suggested after the rests (47). Idea: paste a text on the
Sessions tab; tags such as #session, #history, #fight, #fighters, #round, #roll, #note are read by plain code, a story without tags is
first turned into the template by the model (GPU); a preview marks what is unclear and can be corrected; Save creates everything in
one go or nothing. Suggested rules: Owner and Co-DMs only; notes private to whoever pastes; a pasted fight
adjusts the heroes' hit points (OWNER 2026-12-23: "we should adjust values for hp at least"; suggested: the preview shows each hero's
HP before and after, with a tick to leave one out, for example for an old session; spell slots and the rest are still open); treasure
found in the story goes to the heroes too (OWNER 2026-12-23: "this is what make it comple and treasures ect"; how is still open, see also
45). Found: a hero has an equipment list and experience points, but nowhere to keep gold, so coins need a new field; a pasted roll is marked "typed in"; names are matched to the campaign's heroes and our monsters, an unknown
one is asked, never guessed. Found 2026-12-23: sessions, history, notes and rolls have tables; a finished fight keeps only a summary
(name, number of rounds, fighters), so what happened in each round is new data; fights on the Game table could then keep it too.
OWNER 2026-12-23, "yes to all 4": (1) spell slots and Hit Dice change too, not only hit points; (2) treasure: asked "a hero named in
the story, or a shared party stash", read as both (a named hero gets it, the rest goes to a party stash, which is new; confirm when
discussing); (3) experience points are added too; (4) fights on the Game table keep each round too. Still to be discussed before a spec.
51. THE DM CORRECTS A HERO (owner, 2026-12-23: "dm should have right to edit hero if we mistakenly change health or items, but we will
write as event in the history of the campaign"). Not started, no spec yet. Found 2026-12-23: today nobody edits another player's hero
(`CampaignPermissions`, table Heroes: own heroes, and a Co-DM the Owner's); `hero-current-state` lets Owner and Co-DMs change hit points,
slots, Hit Dice and exhaustion of every hero in the campaign, but writes no event; items are on the sheet, so they need a new right.
The history holds only entries the DM writes, so an automatic event (who, which hero, what, before and after) is new.
OWNER 2026-12-23: the DM may correct the WHOLE sheet ("all, as errors happen"); an event is written only for a manual correction, and
corrections are possible only outside a session (read as: while the campaign has no open session). Damage, healing and spending during
play are not corrections and write no event. To settle in the spec: a session someone forgot to end blocks corrections, so the page
must say so and offer to end it. Used by 50 when a pasted story got something wrong.
OWNER 2026-12-26: go, as drafted in `dm-corrects-hero`; what a correction does to a secret item goes in a second entry only the hero's owner,
the DMs and admins read. LIVE since 2026-12-26 (looked at with three accounts); waits for the owner's look, then archive.
A hero levelled in the app has its ability scores and maximum HP worked out, so nobody types them, the DM included.
52. PHONE SCREENS: DONE 2026-12-26 (change phone-friendly-pages). The sidebar behind one "Menu" button, the page scrolls as one, sizes
for fingers, cards for the admin tables, "More" on the hero page. Closed by the owner; not seen on a real phone by us.
53. WHO IS ONLINE, AND "NOT PARTICIPATING": DONE 2026-12-24 (change session-attendance). Players join tonight's session with their heroes
or say "Not today"; the DM takes people and heroes out and puts them in; one campaign at a time; avatars with a green or grey dot on the
Game table; fights, "+ Party" and the party rest take the session's heroes; who joins late joins the running fight. Left for 50:
experience and treasure go only to the heroes in the session (`CampaignSessionPlayers` / `CampaignSessionHeroes` stay after it ends).
54. SHOW THE STATE OF A HERO: DONE 2026-12-25 (change hero-conditions). Conditions on the hero, set by the DMs in and outside a fight and
applied to rolls and speed; death saves counted in the fight, a stable hero stays alive; the hero page's Simulate tab; no dice on the
Encounter builder page.
55. WEIGHT OF EQUIPMENT AND COINS: DONE 2026-12-25 (change carried-weight). Quantity, weight and "carried" per item, coins, the limit and
what being over it does, the 2014 variant Encumbrance as the Owner's switch; another player never sees a hero's coins. Not built: Boots of
Striding and Springing ignoring the slowdown; containers, mounts, buying and selling.
56. TRY THE COMMUNITY .NET SKILLS: DONE 2026-12-25. Both plugin sets enabled; adoption decided and recorded in memory
`mem:code/conventions` (go-to: Akka set + specialist, concurrency + specialist, unions, testcontainers, playwright-blazor,
docfx; overlaps EF Core / performance = take BOTH Microsoft + community and discuss; mjml/verify-email, aot-trimming, csharp-unsafe-code
kept available but no near-term use; aspire-* and others skipped). Original note: This is about the tools Claude Code works with, not about the app. Found 2026-12-24: correct, all our .NET skills
come from Microsoft's `dotnet/skills` (10 plugins in `.claude/settings.json`). The community repo has 41 skills and 6 agents (MIT, 1,303
stars, last push 2026-12-23). What fits us and was not compared with the official ones yet: Akka.NET (best practices, hosting, testing,
and an Akka specialist agent; the running fight and the table rolls are Akka actors), EF Core and database performance, Testcontainers,
Playwright with Blazor, C# concurrency, OpenTelemetry, and "slopwatch" (finds shortcuts in generated code). Not for us: Aspire, MJML mails,
R3, AOT. To decide: the whole plugin or only the few that fit (each skill's description costs context in every session, and two
skills on one subject can contradict each other); read the chosen files before installing, and CLAUDE.md wins where they differ. DONE 2026-12-24: the whole plugin
is installed for this project (`dotnet-skills@aaron-dotnet-skills`).
57. BROWSER TESTS: DONE 2026-12-26 (change browser-tests). One sign-in test in a real browser (`DndMcpAICsharpFun.BrowserTests`, run by hand).
OWNER: the sign-in test is enough, no fight test with two users. It found that "Logout" and "Change password" did nothing (fixed).
58. SECURITY AUDIT AGAINST THE OWASP TOP 10: DONE 2026-12-25. Ran real attacks against the running dev app (backup first, no rows changed).
FIXED: no security headers -> NetEscapades.AspNetCore.SecurityHeaders (41c86ea7, Blazor-tuned CSP, HSTS https-only). PASS: injection,
access control, rate-limit, MCP+admin 401, secrets, open redirect, no sensitive files, OIDC PKCE, Keycloak password-grant off. OWNER-ACCEPTED
low-risk limit: the 8B chat model reveals its prompt / obeys injection under direct pressure despite persona hardening (88b73a28) — no secrets
in the prompt, tools read-only. ZAP alerts were Keycloak's (devinfra). Skills committed 6a99c255. Report kept OUTSIDE the public repo:
/tmp/.../scratchpad/owasp/REPORT.md (public repo names open holes). The original request text follows. OWNER 2026-12-25, both questions settled: REAL ATTACKS, not only reading ("real attacks"), and all three lists ("for api fe and
ai chat full deep against our stack"): the OWASP Top 10 for web applications (our pages), for APIs, and for LLM applications (the chat and
its tools). Look up the newest version of each first. Full depth against our own stack: the app, the MCP server, sign-in (Keycloak) and
the parts behind them (Postgres and its row-level security, Qdrant, Ollama, ComfyUI, SeaweedFS). Only our own dev copy, with temporary
accounts and campaigns that are deleted afterwards, never the owner's data, never a system on the internet. Result: each point of each
list with "fine", "fixed" or "needs a decision", and the proof for it, in `docs/audits/`. The audit of 2026-12-25 looked at security too,
but not point by point. Before it starts: a short plan for the owner's go, with what could disturb the running stack (a flood of requests,
the graphics card for the chat attacks) and when.
59. STARTING EQUIPMENT FOR A CERTAIN PRICE: DONE 2026-12-25 (cfb74d62, archived `starting-equipment`): package or gold on New hero, shop,
"Give magic item" for the Owner and Co-DMs with the books' guide. By decision: extra gold above level 1 is the DM's, no magic items in the shop.

60. GENERATE DOCUMENTATION: DONE 2026-12-25. `Tools/ApiDocs/generate.sh` writes `docs/api` from the code's comments; the owner runs it, nothing
is published.
61. GIVE ITEMS AND COINS TO ANOTHER HERO: DONE 2026-12-26 (archived give-between-heroes, closed by the owner).
62. CHARGES OF MAGIC ITEMS: DONE 2026-12-26 (archived magic-item-charges, closed by the owner). 160 items in ten books: the maximums, recharge rules and last-charge rolls come
from the book files, a rest gives charges back, a used item changes hands as used. Fourteen items have no clear number and get none.
64. ACCESSIBILITY (owner, 2026-12-26: "also start in parallel accessibility, js have axe"). Change `accessible-pages`: axe through
`Deque.AxeCore.Playwright` in the browser test project, then the fixes. LIVE 2026-12-26: 22 faults before, 0 after; keyboard focus stays
(`wwwroot/focus.js`). Left: inline questions don't close with Escape, no skip link, not every dialog tried. Waits for the owner's look.

65. HELP PAGE AND VERSION IN THE UI (owner, 2026-12-26). Change `help-and-version`. LIVE 2026-12-26 (`/help`,
version 0.9.0 + commit), waits for the owner's look.

66. CREATE AN ACCOUNT FROM THE SIGN-IN PAGE (owner, 2026-12-26: "right now you cant"). Change `create-own-account`: Keycloak's own form,
the email must be confirmed first because invites go by exact email. LIVE 2026-12-26, tried once from sign-in to app, waits for the owner's
look. Mail still goes to Mailpit, so people elsewhere need real mail first.

67. ✅ BUILT AND LIVE 2026-12-26 (OpenSpec `campaign-days-and-bastion-bonuses`, not archived: waits for the owner's look). BASTIONS: DAYS AND THE PERIODIC BONUSES (owner, 2026-12-26: "we have to handle days and the bonuses from bastions", "we have bastions
but not the periodic bonuses"). Not started, no spec yet. Checked in the code: a Bastion has its own `Day`, moved only by its turns; orders,
work that takes several turns, the event of a Maintain turn and the Stores exist. Missing: (a) a day of the campaign that rests, sessions
and Bastions share, so nothing knows that 7 days have passed; (b) what a facility gives its hero never reaches the hero, it is only text
from the book: Charms after a long rest in the Bastion (Arcane Study, Observatory, Reliquary, Sanctuary, Sanctum: 7 days or until used),
temporary hit points per long rest (Demiplane, Sanctum), Advantage on two saves for 7 days (Meditation Chamber), Training Area for 7 days,
benefits back per long rest (Sacristy, Workshop), Advantage on some checks (Archive); (c) an event's result is text, nothing is changed by it. The
numbers belong in the book file, like `featureUses`. OWNER 2026-12-26: "suggestion is fine but dm should control it": only the DM moves the
day, the app suggests. Spec written the same day: `campaign-days-and-bastion-bonuses`; not started, waits for the owner's go.

68. OTHER GAME SYSTEMS, COSMERE FIRST (owner, 2026-12-26: "we will handle not only dnd but cosmere and other later"). Not started: talk
first, then a spec. The app knows one system in two editions (`DndVersion`, about 170 files), so this needs a layer above the edition.
OWNER 2026-12-26: one app, not two. A campaign first chooses its game (D&D or Cosmere), then its books and settings. A Cosmere campaign has
one world (Stormlight or Mistborn) and the DM may tick books of the other. A SEPARATE SPEC FOR EACH PART, one at a time, slowly: nothing is
built before its spec is approved. The PDFs are in `CosmereRpg/` (git-ignored, not in the image; never commit them).
App: A1 game choice in a campaign (world, books, settings) · A2 heroes: sheet, talents, goals, level-up · A3 dice with the plot die, rests,
injuries · A4 fights, conversations, endeavors.
Books: B1 how a Cosmere book is read at all (clean text, action symbols, the shop's order number removed) · B2 Stormlight Handbook ·
B3 Stormlight World Guide · B4 Mistborn Handbook · B5 Mistborn World Guide · B6 adventures and smaller books (which ones: decide later).
BOOKS FIRST, starting with Mistborn: a trial extraction to see the problems, then the B1 spec.
OWNER 2026-12-28, books and chat done: "we want to have running campaign for cosmere, with its heroes builds etc, then we will merge": A1 to
A4 come BEFORE the merge into `main`. A1 (`cosmere-campaigns`) is DONE 2026-12-29 (two lists, world, era, books, sessions, history, notes, maps; heroes, dice and fights refused there until A2 to A4). UI decided by
the owner 2026-12-28: two menu entries "D&D Campaigns" and "Cosmere Campaigns"; Heroes keeps ONE route and one entry, split on the page into
D&D and Cosmere (A2). A2 (`cosmere-heroes`, plan approved) is DONE and in the app 2026-12-29: making a hero (also from a ready-made one), sheet,
talent trees, level-up, build plan, heroes in a campaign (join, requests, dead/alive, copy), the DM's gifts and corrections, handing over
items and money, secret items. Seen on desktop and phone; whole suite and browser tests not run.
A3 (`cosmere-dice-and-rests`) is DONE 2026-12-29: dice with the plot die, conditions, injuries, rests (one hero or the party), on the Game table and
the hero page. A4 (`cosmere-fights`, plan approved 2026-12-29)
is DONE and in the app 2026-12-30: preparing encounters, running a fight, attacks, conversations and endeavors (tab Scenes, DMs only). Seen on desktop
and phone. So A1 to A4 are all built. OPEN, only on the owner's word: the whole suite and the browser tests, then the merge into `main`.
WHERE WE ARE 2026-12-30 (paused for a restart). A full audit of the branch gave 20 findings plus 3 small ones, to fix before the merge, in
three OpenSpec changes, all built, reviewed and committed on `cosmere` (2026-12-30; `skills-lock.json` and the `herdr` skill folders in the
tree are the owner's, keep them out of commits). They add the migration `20261230120000_CosmereLeaveAndFight`: back up the database before
the app is rebuilt. In the agent's sandbox `Config/appsettings.Production.json` is masked, so `dotnet build` fails on copying it: compile
with `-t:Compile` and copy the DLLs from `obj/` into `bin/`.
Still to do (the owner said no to starting it now):
the map token findings on branch `try-map-tokens` (into `cosmere-maps-and-tokens`): a token jumps down on each drag
(`map-tokens.js`: `dy` must use the top edge), "Full size" also enlarges token pictures (`.table-map-view > img`), DM and players see unmoved
tokens in different places (hidden ones shift the order), `MapTokenLayer` catches no errors, the help page lacks tokens, size shared across
campaigns, small touch targets.
OWNER 2026-12-26: a separate reader per game, picked by the game; the game is an ENUM (`GameSystem`: `Dnd`, `Cosmere`). Proposed for A1: what
differs behind it in a campaign is a C# union (`CampaignRules` = `DndRules` or `CosmereRules`). B1 BUILT 2026-12-27 on branch `cosmere`
(change `cosmere-book-reader`, all tasks ticked; not live, not in `main`): the four main books are read in 10-20 s each (28 of
410,000 words missing), tables, talent trees, glossary and symbols checked on 20 pages of each book; uploads up to 247 MB and "Read the
book" tried in a second copy of the app on a closed network with its own database and search index (no more: the
owner wants the normal app and databases). Known limits: a paragraph over two pages stays two
blocks. The results of the four main books are in git, encrypted (`books/canonical/cosmere/`, owner 2026-12-27: "the pure
jsons yes. the books are too big"); the PDFs never. Book titles for the app: "Mistborn Handbook", "Mistborn World Guide",
"Stormlight Handbook", "Stormlight World Guide" (the title makes the file name). B2 BUILT 2026-12-27 on branch `cosmere` (change
`cosmere-handbook-records`, all tasks ticked; not live, not in `main`, not archived; waits for the owner's word): 2,007 records of the
Stormlight Handbook with all its questions answered, Library and Review pages tried in a second copy. OWNER 2026-12-27: the WHOLE rulebook as records, not only what a hero needs; the
deterministic way ("we can run it multiple times"); page pictures kept, "so we can read a page as we did for dnd".
OWNER 2026-12-27 (after B2): do NOT merge `cosmere` into `main` yet; go on with the other books, then add an evaluation harness for
Cosmere, "and maybe we need to adjust the persona etc". Both need Cosmere in the search and the chat first, which today's rule forbids
(its text is never in the search or the chat): a spec of its own, after the books.
B3 to B5 BUILT 2026-12-27 in one spec on branch `cosmere` (change `cosmere-other-books-records`, all tasks ticked; not live, not in `main`,
not archived; waits for the owner's word): records Stormlight Handbook 2,000, Stormlight World Guide 1,415, Mistborn Handbook 2,432, Mistborn
World Guide 1,563, no question open. 40 checked evaluation questions in `books/canonical/cosmere/questions.json` (encrypted).
CHAT `cosmere-chat` approved and BUILT 2026-12-27 on branch `cosmere` (reviewed, fixed, tried in a second copy with a stand-in model; not
live, not in `main`, not archived). Real runs 2026-12-27 (qwen3:8b, one run each, about 20 minutes; the four books' first fill 5 minutes): 28 of 40, then 36 of 40 after a
wrong guess of the model (kind, world, missing words, empty list) no longer hides an entry. OWNER 2026-12-27: `cosmere` is merged into
`main` once we are ready; no separate copy of the app is needed for that, the database is local. Then: probably ALL of the 17 books, "we
continue to work until all is done", so no merge before; go slowly, one step at a time. The 17 = the four big ones (done) + Stonewalkers, Bridge
Nine, The First Step, The First Step Solo, Speak the Words, Stormlight Scenarios, Mistborn Legacy, Welcome to Roshar, Welcome to Scadrial,
Starter Rules, Advanced Adversaries, Chasmfiend magazine 1 and 2; beside them GM tools, pregens, handouts, screens, maps and tokens (my count,
from the PDFs). Open: who may see an adventure (spoilers). When `cosmere` goes into `main`: delete `Config/personas/companion.md` (the live app still reads it)
and press "Put into the search" once per book. Owner: ONE persona: the basic text stays the same, the
system goes with each prompt and its part is added; tools are per system. One chat page with a TAB per system (D&D, Cosmere; others such
as Daggerheart later), each tab with its own conversation.
Stormlight checked too: same layout and symbol shapes (334 of 334), another style for talent names. The Stormlight copies in
`CosmereRpg/mistborn/` have the shop's order number on every page, those in `CosmereRpg/` don't: use the clean ones.
ORDER agreed with the owner 2026-12-27: 1 the six small books, 2 the Stormlight adventures, 3 Mistborn Legacy, 4 the extras (tokens, maps and
cards last of all). Step 1 BUILT 2026-12-27 on branch `cosmere` (change `cosmere-small-books`; not live, not in `main`): Starter Rules 406
records, Advanced Adversaries 51, Welcome to Roshar 71, Welcome to Scadrial 65, Chasmfiend 1 and 2 (game pages only) 8 and 9; no question
open; 52 evaluation questions. Run 2026-12-27 with all ten books: 48 of 52 (92%), 12 of 12 for the small books, 36 of 40 for the big ones as before. Missed:
`stormlight-handbook.food`, `.windrunner`, `mistborn-world-guide.inquisitor-stats` (all three twice) and `mistborn-handbook.tap-health`.
SINCE 2026-12-28 the NORMAL app runs from branch `cosmere` with all 16 books (ids 23 to 38; backup
`~/dnd-backups/dnd-before-cosmere-2026-12-28.dump`, old image `dndmcpaicsharpfun-app:before-cosmere`); no more copies. The old way, no longer used: `~/.cache/cosmere-trial/up.sh` (put the `books/canonical/cosmere` files into its
`books/canonical/cosmere` first; `t2.js` starts the run, `down.sh` removes it). When `nvidia-smi` crashes in WSL: `wsl --shutdown`.
OWNER 2026-12-27: only the ADMIN sees an adventure for now, in the Library and in the chat (later also the DM of a Cosmere campaign); the
same for "The Recruit" in Chasmfiend 2 (pages 18-21, today readable in the Library). Step 2 BUILT 2026-12-28 on branch `cosmere` (change
`cosmere-adventures`; not live, not in `main`): Stonewalkers 639 records, Bridge Nine 98, The First Step 154, The First Step Solo 169, Speak the
Words 38, Stormlight Scenarios 105; 64 evaluation questions. Run 2026-12-28 with all 16 books, read as an admin:
53 of 64 (old questions 45 of 52, before 48; adventures 8 of 12). Seen as an ordinary user: no adventure in Library, pictures or chat. Missed
newly: `starter-rules.own-character` (adventure entries took the places of the right one), `world-guide.defeated` (probably the same),
`obligator-tattoo` (the model searched with other words); of the new ones `ylt` (the name alone finds his texts, not his stat block),
`band-together` (the numbers stand in the part under it), `bridge-nine.expedition` and `solo.journaling` (searched too broadly). FIXED after it
(owner's yes, 2026-12-28). RUN 95 in the normal app: 57 of 64, the best so far (old questions 49 of 52, adventures 8 of 12, 11 minutes). Still
missed: `sel`, `oathgate` (other search words this time), `tap-health`, `ylt` (searched "Ylt Stonewalker" as a talent, so no name fitted), `solo.journaling`,
`solo.raise-the-stakes` (the entries of The First Step come instead of the solo edition's), `scenarios.maze-failure`. FIXED (owner's yes, 78a0a8f2, in the
normal app): the cause was the model's short search words; now the player's question is searched with them. Checked WITHOUT the graphics card by replaying
the recorded searches of runs 94 and 95 (`~/.cache/cosmere-trial/measure/run.sh real`, embeddings on the processor, about 3 minutes for 64): the right
entry is given for 55 and 55 (before 52 and 48), all seven found. Measure like this BEFORE asking for a run. MISTBORN LEGACY (book 17, change `cosmere-mistborn-legacy`)
is BUILT and in the normal app since 2026-12-28 (id 39, admins only, 1,074 records, no open question; three opponents' defenses stay as printed; backup
`dnd-before-mistborn-legacy-2026-12-28.dump`); the other 16 books and all 64 replayed searches came out the same. 68 questions now. Known and left: the
newspaper handout (PDF 253-254) stands under "Appendix D: Handouts" with its order mixed in places; "gilded-trio" is not found by the question's own words.
RUN 96: 64 of 64. RUN 97 (with Mistborn Legacy): 67 of 68; missed: who is in a group that has no entry of its own.
Fixed the same day (`CosmereNames.MembersOf`: an entry that says its subject is "one of" or "member of" the asked group comes along); in the replays of
runs 94, 95 and 97 no other question changed. Not asked again with the model yet. EXTRAS, selection agreed 2026-12-28: Library only,
DONE (ids 40-45, added and not read): GM screen and quick reference for everyone, three handouts and the time skip sheet for admins. NEXT, into the search
too: GM Rules Overview and the 12 ready-made heroes (Bridge Nine, Speak the Words) for everyone, the chapter summaries of the two GM tools (only
those pages; the rest repeats the books) for admins: BUILT and in the app 2026-12-28 (change `cosmere-extras-in-search`, ids 46-50, 49 records of
the kinds `hero`, `summary` and `rule`; backup `dnd-before-extras-2026-12-28.dump`; 73 questions now; the replays of runs 95 and 97 give every
old question what they gave before, and all five new ones their answer). Three heroes' values stay as printed (the owner's word, marked as checked), so no Cosmere record is open. Run 98 (2026-12-28): 70 of 73; two search misses mended after it (replays of 97 and 98: nothing worse), one question's check widened. Run 99 with these: 73 of 73.
MAPS, TOKENS, CARDS (change `cosmere-maps-and-tokens`, 2026-12-28): the Maps page takes up to 50 pictures at once; 45 battle maps (made in
`CosmereRpg/ready-maps/`) are in the owner's library (account "test"), put there with `MapService` by a one-off tool; seven files with tokens and art are in the Library only
(ids 51-57, admins only but 57); cards left out, the Handbook has their rules. Backup `dnd-before-maps-2026-12-28.dump`. Moving tokens on a
map is not part of it (told to the owner as a feature of its own, for D&D first; not asked for yet). Left out: second copies, Reference Handouts, 3D files, empty Metalborn sheets. Tokens, maps, cards last. The fixes before run 95: adventures get up to 2 places behind the six main ones (`defeated` was
crowded out before the ranking, `own-character` stood sixth), a name brings its stat block and parts, and "The Recruit" has 13 records (admins
only; its Heavy Shardbearer keeps its printed 16, the owner's word). Known and left: the text beside drawn plot dice is garbled (The First Step p27, Bridge Nine p39).
More worlds are coming (Elantris in 2028, owner 2026-12-27): never write code or text that counts on two worlds.
Known: one rules system for both worlds (same core and six heroic paths; magic, items and peoples differ).
TRIAL READ OF MISTBORN 2026-12-26 (7 text PDFs, PyMuPDF from the book-extractor image, nothing stored in the app): text layer good, no OCR;
fonts and sizes mean the same thing in every book (talent name = PlantinMTPro 13, body 9.5, sidebar LaskiSans 9.5). ACTION SYMBOLS come two
ways: characters of the font CosmereDingbats, and tiny vector drawings the text layer doesn't have; each drawing has its own shape (number of
path items + width/height) and handbook PDF page 140 prints the legend. 417 of 424 "Activation:" lines read that way, 7 not looked at yet.
Handbook: 372 talent entries (332 names; the book repeats some in several paths), prerequisites are in the text, so no need to read the drawn
trees. Stat blocks "Tier N Minion/Rival/Boss": World Guide 38, Legacy 44, GM Tools 108 (copies not compared). To solve: 52 of 288 two-column
pages may have a mixed reading order; tables without a frame aren't found and found ones lose spaces; hyphens at line ends; decorated titles
split into single letters. No shop order number in the Mistborn text (the Stormlight quick references have one). Not checked: Stormlight books.

69. RETURN FULL READY-MADE ADVENTURES (owner, 2026-12-28: "maybe we should be able to return full adventures there is many ready and for dnd that
are free"). OWNER, the same day: "we have the data and we can list it in the ui and we dont need ai for this but we can create encounters
from the adventure". So: a page that lists the adventures and shows one whole, NO AI, and encounters made from an adventure (the encounter
library exists). Not started, no spec: talk it over first. The data: `5etools/adventures.json` lists 98 D&D adventures (levels, date), all with
their text in `5etools/adventure/`; monsters are marked `{@creature …}`, so a section's monsters can be offered, with the number only where the
text says one (never guessed). Cosmere: seven adventures are read already, admins only for now. To settle: which of the 98 to show (all or only
the free ones), and who sees them, since players must not read the DM's text.

70. TRY Qwen4-35B-A3B UD-Q4_K_M ON BASALT, WITH DFLASH (owner, 2026-12-29, with a pasted post: "put this on the roadmap it seem we can tinker a lot,
[Mis]tral maybe too much but the ud q4_k_m can work"). Not started. Goes on from item 7, where the same model ran on Strata as "Compact" (26-46
tok/s, reference 65/71 = ministral). New here: Basalt as the runtime, the UD-Q4_K_M file, and DFlash. The post's numbers (someone else's, not
checked): one RTX 3080 10 GB, writing ~147 tok/s, code ~220, a 32K prompt at ~6,500 tok/s (4.6 s to the first token), ~23 GB of RAM; with RAM
limited to 16 GB and the experts read from the SSD still ~47 tok/s. OUR machine is smaller: RTX 5070 Laptop with 8 GB, shared with the embeddings,
drawing and games, and WSL has 47 GB of RAM. So: measure speed first, then the eval (`model-eval`) against ministral. RULE from item 7 holds: it
takes about 24 GB of RAM, so ask the owner first, with that number, and set a limit (the SSD route is worth a try for that). Check that Basalt has an
OpenAI-compatible API with tool calls (`ChatModel:Provider` = `OpenAI` is ready for it) and which Basalt it is (see the recon in item 7).
OWNER 2026-12-29: runs Qwen4-35B-A3B at 33 tok/s writing on a low-end PC with 6 GB of VRAM and 16 GB of DDR4. So the "about 24 GB of RAM" above is
not a property of the model: it came from ONE setup (Qwen4-25B Q4_K_XL through Ollama's llama-server, no limit set) and the post. It was never
decided against: it tied with ministral in the eval (65/71 each, class questions 3 worse) and the choice was left open. Next step: get the owner's
runtime, file and settings, run the same here with a RAM limit, then `model-eval` against ministral (warn before the GPU run).
Mistral 5 Nano 95B-A7B (Strata, ~42 GB of RAM, ~72 tok/s in the post) is probably too much for this PC: only if the first one goes well.

63. TAKE THE CHAT'S LEVEL-UP ADVICE OVER TO THE HERO (owner, 2026-12-26: "if i request help for leveling we can then pressing button back
receive it as leveling of the character, now we can chat about but not level up automatically based on the recommendation"). Not started, no
spec yet. Idea: ask for help with a level, talk it over in the chat, then one button brings the recommended picks back to the hero as a
level-up. Found 2026-12-26: the chat tool `plan_level_up` returns the real options and the model recommends in words only; the level-up page
has its own picks (`LevelUpEngine`, `LevelChoices`). Suggested: the picks come back filled in on the level-up page, checked by the same rules,
and the player looks and saves; the hit die stays rolled by the server; a pick the rules don't allow is left open and named. To settle in the
spec: where the button stands, whether several levels or a new class can come back at once.
OWNER 2026-12-26: go, the flow as imagined, and SEVERAL levels at once ("will be annoying if only 1 level"). Change `level-up-from-chat`: the
level-up page reads the conversation level by level, lists all levels, "Take these levels" stops at the first open choice. LIVE since 2026-12-26 (tried with the real model); waits for the owner's
look, then archive. A change to the reading prompt is tried on several talks and ten seeds: one right run proves nothing.
