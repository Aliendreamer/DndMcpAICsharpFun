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

1. ✅ SHIPPED 2026-12-02 (`chat-source-pages`: source chips per answer, saved with it, BookPagePanel reader via /books/{key}/pages/{page}/image + /books/{key}/pdf). F2 book titles also fixed (9033fc96). Original note: SOURCE PAGE LINKS IN THE CHAT UI (owner idea, 2026-11-28): under each answer, show the book pages the tool results came from as quick links (open the book/page image) so a user can check the answer fast. Results already carry book + printed page (F6); search_dnd results lack them (F2). Needs: collect cited entities/blocks per turn, page-image or PDF viewer route, UI chips. Brainstorm first.

2. APP REDESIGN (owner, started 2026-12-10): keep OUR theme (no new colours), sidebar layout. Three parts:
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

3. LATER — TRY THE NEW QWEN AS CHAT MODEL (owner, 2026-12-11): mistral (`ministral-3-text:8b`) stays for now; a newer
    Qwen should fit the owner's 8 GB card. Check the exact model and size first, then compare with the full-chain eval
    (dev-flow chat-model gate); ask the owner before the GPU run.

4. ✅ DONE (archived `2026-12-12-popular-builds` + `2026-12-15-hero-from-build`; owner confirmed 2026-12-20) — FLAVOUR BUILDS FROM ONLINE (owner, 2026-12-11): themed character builds found on the web, e.g. a
    swashbuckler. Owner wants (a) a BASE LIST of such builds to start from, and (b) a SYNC that finds new ones later.
    2026-12-11 owner: wants this plus ONE news page, but "we don't want to make the app too heavy". GPU busy (owner
    is training a model): no chat, eval or extraction runs until the owner says so.
    Not scoped; brainstorm first (sources and their terms of use, 2014 vs 2024, how often the sync runs and whether the
    owner approves new builds, how it joins recommend_build/search_web). NEXT UP (owner "yes" 2026-12-11).
    News page ✅ DONE 2026-12-11 (archived `news-page`): `/news` reads dndbeyond.com/posts.rss on open, FusionCache 3 h,
    last good list kept in memory only (lost on restart). Tags are keyword guesses (WoW posts tagged "New book").
    2026-12-12 BRAINSTORM (owner): becomes a "Popular builds" page — list with info, source URL, progression TABLE
    (notable levels only) + "how it works"; filter by class, edition AND tags (multiple free tags, e.g. "video game"
    + "BG3"; other D&D-based RPGs like earlier BG games too). Admin adds/edits by hand. NO SYNC (option 2
    "suggestions from the news feed" maybe later; full auto-sync rejected as overstretch). Starting list ~12 2014 +
    ~7 2024 incl. BG3-popular builds (tabletop-legal versions with a note on game differences) — owner OK'd list.
    Popular builds ✅ BUILT 2026-12-12 (openspec `popular-builds`, commits 3a8a3e60..9d0643e9): `/builds` page, 19 seeded
    builds from `Data/popular-builds.json`, admin add/edit/delete; seeded slugs remembered in `SeededBuildSlugs` so
    admin deletes/renames stick (owner) — NEVER change a slug in the file. Left: chat/recommend_build don't use builds;
    sources are approximate for a few builds; Kalashtar (ERLW) named in Bear-barian. Archived 2026-12-12.

5. LATER — PRACTICE HEROES OUTSIDE CAMPAIGNS (owner, 2026-12-12): build a hero with no campaign, as an experiment,
    and take it to level 10 / 16 / 20 "to see how it looks". Today heroes live under a campaign
    (`/campaigns/{cid}/heroes/{id}`, snapshots, Level-up planner tab). Natural link: "try this build" from /builds.
    Not scoped; brainstorm first. Also open from the same day: extend all 19 builds' tables to level 20 (proposed);
    News sources ✅ BUILT 2026-12-12 (openspec `news-sources`): D&D Beyond + EN World + Wargamer bands on a one-screen
    /news; Polygon (blocks bots) and Bell of Lost Souls (mostly Warhammer) removed by owner. Builds tables run to level
    20 ✅; a stacked /builds layout was tried and REVERTED (owner: side-by-side is clearer). Archive both pending "commit".

6. LATER — SCRATCHPAD ENCOUNTER RESULT IS TOO THIN (owner, 2026-12-12, screenshot of /scratch): "Build" for 4 heroes
    level 5, Medium, 2024 shows only one line — "Medium · Total XP 4100 · Adjusted XP 4100 / Monsters: 1× Mammoth,
    1× Giant Shark" — an odd mix (a shark on land, no theme), no monster cards/stats, no reroll/swap, no way to take it
    to a fight or campaign, and the right panel leaves most of the screen empty. Known related gap: Theme is an exact
    monster keyword ("goblin" found nothing for a level 3 party). Owner: "we should improve this later". Not scoped;
    brainstorm first (what a good result shows; environment/theme coherence; cards like chat-answer-cards; reroll).

7. LATER — TRY Qwen4-35B-A3B AS THE LOCAL CHAT MODEL (owner, 2026-12-12): a post claims it runs with its full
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

8. ✅ DONE 2026-12-13 (archived `openspec/changes/archive/2026-12-13-bastions`: Bastion planner + campaign Bastion turns, `Features/Bastions/`, dmg24 basic facilities from 5etools). Original: BASTIONS (owner, 2026-12-12): https://rpgbot.net/2024-dnd/bastions/ — the 2024 DMG Bastion rules
    (a hero's base from level 5: special facilities by level, hirelings, Bastion turns and orders). Use the RPGBOT guide
    as a learning source (see 21) for which facilities are strong and why. The facilities are already structured data in
    the corpus (BastionFacility entities, dmg24). Not scoped yet — brainstorm first; possible shape: a Bastion tab on a
    2024 hero (facilities allowed at its level, picks, orders per turn) or a chat tool. Link with practice heroes (5).
    WHAT WE KNOW (checked 2026-12-12): dmg24 canonical has all 29 XDMG special facilities with structured fields
    (level, prerequisite, space, hirelings, orders, entries) + the rules as Lore (Gaining a Bastion, Bastion Turns,
    Facility Space, Basic Facilities, Hirelings, Orders, Bastion Events, Fall of a Bastion, Bastion Tracker…).
    GAPS vs 5etools bastions.json (53): the 6 XDMG BASIC facilities are not entities (only prose); `facilityType`
    (basic/special) not filled; 8 FRHoF + 10 EFA facilities missing because those books aren't in the corpus (see 22).
    Fix path when this starts: fill facilityType + add the 6 basic facilities from 5etools (owner rule: JSON is base).

9. LATER — DESIGN-PATTERN REVIEW (owner, 2026-12-13): check which design patterns the codebase actually uses (data
    sources + FusionCache, pure engines over cached data, repositories via IDbContextFactory, Blazor page/component
    split, hand-added JSON + fill-fields) and whether they are applied consistently across features (LevelUp,
    Bastions, CharacterAdvice, Encounters…). Refactor later only where it pays off. Not scoped — brainstorm first.

10. ✅ DONE 2026-12-14 (3 changes archived; follow-up 17 done 2026-12-19). USER ADMINISTRATION (owner, 2026-12-13): admins (realm role `dnd-admin`) need to manage users from the app —
create, disable and delete users (today accounts are created in Keycloak's admin console, not in the app). Likely via
the Keycloak admin REST API with a service account; also decide what happens to a deleted user's campaigns/heroes/
Bastions/keys. Ties in with 19 campaign members. Own openspec change; start with a brainstorm.
ALSO (owner, same day): figure out WHAT ADMINS CAN DO in the app overall — there is no admin area in the UI today (book
admin like register/ingest/render-pages/fill-fields/project-structured exists only as /admin HTTP endpoints, the Review
page is the only admin-ish screen). Decide the admin area's scope: users (above), books (register, ingest, re-embed,
render pages, status), eval runs, etc. Brainstorm this together with user administration.

STATUS 2026-12-13: split into 3 changes. (1) remove-legacy-llm-extraction — DONE, archived. (2) admin-area-and-users —
DONE, archived 2026-12-14 (Users / Books=/admin/library / Review / Maintenance tabs; soft delete + purge after 6 months;
Keycloak service account on dnd-web; Mailpit in the PCC stack now, Resend later; paged lists Users 15 / Books 50 + ETag
on GET /admin/books). Follow-up = 17 profile policy + Keycloak theme. (3) eval-tab — DONE, archived 2026-12-14: public /quality page (tiles, run-order
chart vs 90% goal, paged run table, failed questions) + Admin ▸ Eval (start/cancel one run at a time, import JSON reports);
runs in Postgres EvalRuns/EvalCaseResults; runner core shared in Features/Eval/Runner. Live check: core run 3/3 then
cancelled, stored Cancelled. Parked minors: two weak tests (case-file independence, unique-violation catch); an imported
run with infra errors can set the imported "full" size. ALL 3 ADMIN-SPLIT CHANGES DONE.

11. ✅ DONE 2026-12-19 (archived `view-as-user`: look-only app cookie as the user, DB read-only, notice to the user, live-checked). "VIEW AS USER" (owner, 2026-12-13): admin sees the app exactly as a chosen user does, LOOK-ONLY (no writes), with a
banner "Viewing as <user> — Exit" and every use logged. Own change, AFTER 19 campaign members (little to view before
that). Acting as the user (writes) was explicitly not chosen.

12. ✅ DONE 2026-12-15 (archived `hero-from-build`; off-build picks need a confirm, the hero shows on/off build).
Original note: HERO FROM A BUILD + DRIFT REMINDERS (owner, 2026-12-13): create a hero directly from a popular/recommended build
(Builds page → "Create hero from this build"), the hero remembers its build; when the hero levels up in a way that
starts to differ from the build's plan (class/subclass/feat/ASI/spell choices), show a reminder ("your build planned X
at level N"). Owner said "forcing reminders" — clarify in the brainstorm how pushy (banner, level-up dialog warning,
or blocking). Own change; brainstorm first.

13. ✅ DONE (all parts: live pages, live fight view, dice box, live book job progress, browser click-through; last part 2026-12-20). Original: REAL-TIME INFO VIA SIGNALR (owner, 2026-12-14): the app needs live updates, not reload-to-see. Use SignalR
(a hub on the single host) for: campaign invites/role changes/removals reaching the invitee at once; campaign changes
(party, notes, log, Bastion turns) appearing for every member on open pages; the part-2 live Game table (initiative,
HP, dice); admin job progress (book actions, eval runs) without polling. Blazor Server already rides SignalR, so this is
an app-level event hub + per-campaign groups; access to a group goes through CampaignAccess (members only, public
campaigns read-only). Depends on campaign-members. Brainstorm first; likely folds into or precedes the part-2 live table.

13 STATUS 2026-12-17: 3 parts. Part 1 live pages ✅ DONE, archived `live-campaign-pages`. Part 2 = players' live fight
view ✅ DONE 2026-12-18, archived `live-fight-view` (Akka.NET: one table actor per campaign, a persistent fight actor
while a fight runs, rows synced in the background; no new SQL functions; live browser check still owed). Part 3 = rolls
that need the DM's OK: NEXT. Live admin job progress is in none of the parts.
13 UPDATE 2026-12-19: part 3 ✅ DONE, archived `table-dice-box` (shared dice box, DM-allowed rerolls, live-checked).
LEFT (checked 2026-12-19): (a) ✅ DONE 2026-12-20 (`live-book-job-progress`: server-held Render all, 30 s watch, every Books page follows, no double start; extract/ingest-text numbers; browser-checked) live BOOK job progress — eval already pushes via Eval.Changed to every admin; Admin ▸ Books
"Render all" polls every 2 s only on the starting page, ingest/extract statuses need a reload; (b) ✅ DONE 2026-12-19 browser click-through of the live
fight view: start/add/hit/show-all/end all reach the player live; hidden fighter absent, monster HP shown as
Unhurt/Bloodied, players-only name used, numbers only with "Show players everything".

14. TABLE STATE FOR ROLL BONUSES (owner, 2026-12-19): the dice box says "bonus unknown" (never guess) when a hero has
a modifier that depends on things the app does not track. Add that state so these count properly:
- Aura of Protection (Paladin 6): +CHA mod to saves for the paladin and allies within 10 ft (30 ft at 18) — needs
  who stands near whom (positions or a DM/player "in aura" toggle on the Game table / fight).
- Dueling fighting style: +2 melee damage only with one weapon in one hand and nothing in the other — needs what each
  hand holds (wielded/off-hand/shield state on the hero).
- ✅ DONE 2026-12-19: Cloak / Ring of Protection (any item's `bonusSavingThrow`, looked up at roll time, attuned only
  when it needs it) and Slippery Mind (Wis; 2024 Wis+Cha). Luckstone has its +1 only in prose (no `bonusSavingThrow`
  in the canonical JSON) — fix in books/canonical if wanted.
Code: `Features/Dice/RollBonuses.cs` (`UncountedSaveFeatures`, `Dueling`). Already counted: Archery, Diamond
Soul/Disciplined Survivor, Resilient (from level history), save items, Slippery Mind. Remaining two need new table
state — brainstorm first.

15. ✅ DONE 2026-12-20 (archived `openspec/changes/archive/2026-12-20-langfuse-chat-traces`, spec
`langfuse-traces`): self-hosted Langfuse in devinfra (`obs` + `llmtrace`); one trace per chat question and eval turn;
admin "Open trace" links; eval scores, a dataset per set and a dataset run per in-app run; 30-day cleanup. Live check run 91 =
66/71. Follow-up = item 38. Original ask: LANGFUSE — LLM TRACE VIEWER (owner, 2026-12-19): add Langfuse, a recorder + web UI for LLM apps ("the browser's
Network tab, but for what the model was asked and what it did"). One trace per chat question, e.g.:
  Trace "Can a wizard cast Fireball as a bonus action?" 2.4s
  ├─ Qdrant search 0.1s → 5 chunks (PHB p.241, p.202 …)   ← which text it retrieved
  ├─ LLM call #1 (Ministral) 0.9s → tool call lookup_spell("Fireball")  (full prompt · output · tokens in/out)
  ├─ Tool lookup_spell 0.05s → {casting_time: "1 action", …}
  └─ LLM call #2 (Ministral) 1.3s → "No. Fireball takes an action …"
Starting point: the app already sends OTel GenAI traces (chat, tools, embeddings) to the PCC collector → Tempo
(meai-adoption, 2026-12-06), and Langfuse accepts OTLP, so this may be mostly a second collector exporter plus a
self-hosted Langfuse in the PCC stack (it needs its own Postgres/ClickHouse/Redis/S3-style store — check weight).
Brainstorm first: self-hosted vs cloud (privacy: prompts hold users' heroes/notes), whether to record full prompt
text (OTel sensitive-data switch), Qdrant retrieval spans (may need our own span), eval runs as traces/datasets,
retention. Own change.

16. ✅ DONE 2026-12-20 (openspec blocks-from-book-extractor): prose blocks come from the book extractor's blocks job; MinerU, its disk cache (19 files) and HtmlTableParser removed. XGE compared: 186 vs 146 pages, eval 65/71 both; other 18 books keep their MinerU-made chunks until re-ingested. Known gap: headings the reader misses (commas, very tall) leave text runs glued (e.g. XGE "Training" after a table). ORIGINAL: BLOCKS FROM THE BOOK-EXTRACTOR, RETIRE MINERU (owner, 2026-12-19): today MinerU's only job is the prose chunks
(`dnd_blocks`): Admin ▸ Books "Ingest blocks" → IngestionQueueWorker → BlockIngestionOrchestrator → MinerU (via
PdfConversionDiskCache, `books/conversion-cache/*.mineru.json`, 27 MB). Entities no longer touch it (Python
`Tools/BookExtractor`, no LLM; old MinerU+LLM entity pipeline removed in 8cd81960). The extractor already reads every
page (text layer or own OCR), orders two columns, knows headings by size, finds sidebars and tables, and measures
coverage; world types (Rule/Lore/Location/Plane/Faction/God) already carry prose into `dnd_entities`. Missing: a
"blocks" output (ordered lines grouped under headings, tables whole) and the C# block path calling it. Steps: add the
output → point block ingestion at it → re-ingest one book both ways + chat eval (rules/lore retrieval must not drop;
MinerU was kept in 2026-07 because markitdown lost on columns/tables) → then remove MinerU (converter, options, compose
service, config, cache). Brainstorm first; own change. Until then MinerU is live, not dead code.
13 BRAINSTORM 2026-12-15, OWNER DECIDED:
- Players get a read-only fight view: round, order, conditions, heroes' real HP, monsters' rough state only; plus a DM
  checkbox to show everything (monster HP/AC).
- Players handle their own hero in the fight: initiative, own HP, "End my turn". They never change a monster's HP.
- Rolls need the DM's decision: player picks spell/skill/attack, DM sees it live; choice becomes final when the player
  says so or the DM locks it; after the roll the DM says OK, allows a reroll, or sets a fixed result.
- The same roll approval works anywhere on the Game table, not only in fights; the DM can also ask a player for a check.
PROPOSED BY CLAUDE, shown to the owner, not objected to but not explicitly confirmed: hidden fighters (ambush) stay
hidden even with show-all; states Unhurt/Hurt/Bloodied/Down; viewers see what players see; others see "is casting..."
until decided; DM-set results marked in the log, original roll visible to that player + DM; the free dice roller stays
without approval; DM applies damage with a button; spell slots not spent automatically.

17. DONE 2026-12-19 (archived 2026-12-19-keycloak-profile-theme-devinfra): realm profile username+email (admin-only edit), dnd login/email theme, sidebar Change password (kc_action), app moved to devinfra (data copied), MinerU removed from devinfra. Follow-up DONE same day (archived dnd-app-on-traefik): app also at http://dnd.pcc.localhost via Traefik; set-password mail returns there. ORIGINAL: USER PROFILE POLICY + KEYCLOAK THEME (owner, 2026-12-14): own spec. Trigger: app-created users hit Keycloak
VERIFY_PROFILE (first/last name required) after setting their password. Decide what profile data we want, what is
required vs optional, what users may edit themselves (name, email, password, display name?) and where (app vs Keycloak
account console), what admins set at creation; then the Keycloak realm user-profile config to match; plus a custom
Keycloak login/account THEME matching the app's look (sign-in, set-password, reset, verify-profile, emails). Realm
changes live in devinfra (`~/projects/scriptsRepo/docker`: keycloak/Dnd-realm.json + apply-dnd-realm.sh, themes in keycloak-themes/dnd).
STATUS 2026-12-19: IN PROGRESS, openspec change keycloak-profile-theme-devinfra (change-password link done; theme + infra move being applied).

18. RUN SESSION PAGE + CAMPAIGN HANDLING REDESIGN (owner, 2026-12-13): owner wants to redesign the "▶ Run session" page
(opened from a campaign) and how campaigns are handled overall; owner will explain what bothers them after 20 is done.
Start with a full brainstorm (likely ties in with 19 campaign members).

19. ✅ DONE 2026-12-15 (archived `campaign-members`: roles Co-DM/Player/Viewer, invite by exact email, Postgres RLS;
the DM's end-of-fight HP is saved on every hero). Part 2 = the live game table, see 13. Same day also archived:
`merge-quality-into-admin-eval` (/quality folded into Admin ▸ Eval) and `book-languages`.
Original note: CAMPAIGN MEMBERS — PLAYERS JOIN A DM'S CAMPAIGN (owner, 2026-12-13; its OWN openspec change): today every campaign,
hero and Bastion belongs to one account and every page checks "is this yours?". Wanted: users connected to a campaign so
the campaign's dropdowns (Party heroes, Bastions tab "Add Bastion") list the members' heroes and Bastions. Needs: owner
(DM) + player members, invite/add (Keycloak username or invite link), access rules per page (what a player sees and may
change: party, notes, shared Bastion turns), players link their own hero/Bastion into the DM's campaign. The campaign
Bastions tab (built 2026-12-13, owner-only dropdowns) is designed to extend to members. Start with a full brainstorm.

20. ✅ DONE 2026-12-13 (archived `library-page-prerender`: 4,949 pages in 5m29s; auto-render on register; 5,093 cached on 2026-12-19). LIBRARY PAGES — RENDER ONCE, REUSE FOREVER (owner, 2026-12-13): the reader draws each page image from the PDF on first
open (~0.5–1 s a page; the extractor's /page-image runs them one after another, so a 4-page spread of unseen pages takes
~2 s) and caches the JPEG in the named volume `book_extractor_cache` (/cache, survives rebuilds; only 105 of ~5000 pages
cached on 2026-12-13). Owner: do it ONE time and reuse — no work on each start. Plan: a one-off admin job (e.g.
`POST /admin/books/{id}/render-pages`, or all books) that renders every missing page into the cache with a process pool
(12 cores, ≈5 min CPU, ≈2.5 GB), run once now and once when a new book is registered; plus render uncached pages in
parallel (process pool, not the GIL-bound thread pool). Measured: cached page 0.02 s, uncached 0.6–1.0 s (330 MB DMG24 PDF).

21. LATER — LEARNING SOURCES (owner, 2026-12-12): add sites like https://rpgbot.net/2024-dnd/2024-dnd-meta/ and
    D&D Beyond as sources the app learns from (meta, builds, optimisation advice). Not scoped; brainstorm first
    (terms of use, what is stored — links/summaries vs text, how it reaches chat/search).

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
23. UNREGISTERED PDFs IN books/ (owner, 2026-12-05): five PDFs sit in books/ but were never registered/ingested — Mythic Odysseys of Theros + Magic Items by Rarity (owner: "probably yes", likely worth registering + extracting; Theros 5etools key MOT), Player's Basic Rules + Dungeon Master's Basic Rules + System Reference Document (owner: "mostly noise" — overlap the PHB/DMG; decide, probably skip). Review each, then use the book-ingestion skill for the keepers. (Same day: 25 duplicate PDF copies + dead Marker caches deleted.)

24. Standalone desktop app — a separate desktop client (owner, 2026-11-08); brainstorm together with the mobile app (shared client? MAUI covers both).
25. Standalone mobile app — a separate mobile client for the companion (not just the responsive Blazor UI). Needs brainstorming: platform (.NET MAUI vs PWA vs native), offline needs, which features (chat, heroes, campaigns, review?), auth against this host.
26. MCP OAUTH + MCP EVENTS (owner, 2026-12-05; LATER, after the personal-key parity work): (i) replace/augment personal MCP keys with the MCP spec's OAuth authorization flow (client opens a browser login); (ii) "MCP events" — owner pointed at https://github.com/dotnet/extensions. A 2026-12-05 check found NO MCP-events feature in that repo's README/src top level (not exhaustive: Libraries/ + Microsoft.Extensions.AI not opened); the C# MCP SDK (modelcontextprotocol/csharp-sdk) has ModelContextProtocol.Extensions.Tasks (long-running tool calls with status polling) and an identity-assertion auth grant. Confirm with the owner what "events" means (server→client notifications? Tasks?) before designing.
27. ✅ SHIPPED 2026-12-05 as two changes (archived 2026-12-05-edition-aware-companion-tools + 2026-12-05-mcp-full-parity): every companion tool honours the edition (2024 NPCs/multiclass/slots/crafting/breath; class tables projected for phb14+phb24), and personal MCP keys (page /mcp-access, X-Mcp-Api-Key, revocable, session bound to the key) give an MCP caller all 20 chat tools with an explicit "2014"/"2024" edition (required on core-book tools; plan_downtime optional). Eval after: reference 63/71, cross-check 50/53. Next MCP work = 26. ORIGINAL NOTE — MCP enhancement — improve the MCP server/tools surface (/mcp). IN BRAINSTORM 2026-12-05: owner wants FULL PARITY ("it should do everything we can do") — expose all 14 chat-only companion tools over MCP; per-user identity via PERSONAL MCP KEYS (option A; OAuth deferred to 26). Needs brainstorming: which tools to add/change, external-client use (Claude Desktop etc.), auth, tool quality (= null optional params rule, routing).

28. ✅ DONE 2026-12-05 as a GUARD ONLY (owner dropped the full freeze: no Frozen flag, overrides files stay, review page unchanged): `extract-programmatic` returns 409 when books/canonical/<slug>.json exists unless ?force=true (archived `2026-12-05-extract-programmatic-reextract-guard`). "Frozen" = canonical file exists; all 19 books protected. Original note: "Finalize a book" step (owner, 2026-11-08): once a book is extracted AND its review (overrides + approvals) is finished, merge the overrides into the canonical file and treat that one file as final — no more re-extraction of that book, no second overrides file. Exact shape (separate step/file, how to lock a book against re-extract) to be discussed with the owner AFTER the review is done. Until then overrides live in books/canonical/<book>.overrides.json and must be committed.
   Owner rule: extraction is a ONE-TIME job per book — `extract-programmatic` runs only when the book has no canonical file yet; an existing (reviewed) book is never re-extracted. (Decide with owner whether any explicit escape hatch is allowed.)

29. ✅ DONE (confirmed 2026-12-20 from EvalRuns: latest full runs 2026-12-05 ministral-3-text:8b — reference 68/71 = 95.8%, cross-check 50/53 = 94.3%; both over 90). CHAT QUALITY GOAL: RAISED TO 90% on both sets (owner 2026-12-05, "keep our excellence"; FullModeRunner.GoalPercent=90). 2026-12-05: reference 63/71 (89%, just under), cross-check 50/53 (94%); remaining misses mostly 8B model reading → a better local model is the next lever. ORIGINAL: at least 80% of the full-chain eval cases pass (owner, 2026-11-25; start 10/34 = 29%). Run with `Tools/ModelEval/run-full.sh` (one command, GPU ~15-20 min for the core set; ask the owner before a run). DONE 2026-11-25: 50 reference + 50 cross-check questions (topics from Sage Advice, EN World, Sly Flourish, DM Dave, Tribality; facts from our books), `run-full.sh --set reference|crosscheck|all`.
   Next levers after chat-tool-reach: search_dnd must surface an exactly NAMED entity (misses seen: "Mastiff armor class", "Cat armor class", "Contingency school of magic"); search_dnd results carry no source book/page for citations; force a search when the model answers without one; spell text renders "Range: point" for Touch/Self (SpellCanonicalTextRenderer; needs a re-ingest).
30. ✅ DONE (by `2026-12-03-chat-edition-aware`, `2026-12-05-edition-aware-companion-tools` and siblings; checked 2026-12-20: 2024 indexed = 14,128 blocks + 3,719 entities; edition required as "2014"/"2024" on search + encounter tools) — EDITION FILTERS FOR 2024 (owner, 2026-11-25): every indexed book is 2014 (51,743 blocks, 11,754 entities), so the edition/version/category parameters were removed from the chat and MCP search tools (they only ever returned nothing). When the first 2024 book is added, bring edition filtering back: accept "2014"/"2024", reject anything else explicitly (Enum.TryParse accepts the bare number 2014 as a bogus enum value), and include encounters (rate/build_encounter are fixed to 2014 rules).

31. ✅ SHIPPED 2026-12-05 `entity-related-lore` (archived 2026-12-05-entity-related-lore): every non-Lore entity carries `relatedLore` (6594 entities, same book; exact → family (Monster only) → follow-on; cap 6; `lore-link-by-page` is ADVISORY, never blocks Accepted). Qdrant payload `related_lore`; `POST /admin/books/{id}/sync-related-lore` (payload only) + `apply-overrides?reingest=false` refresh links with no GPU. `get_entity(includeLore)` + "Lore available" offer line; lore pages are source chips. Eval lore 6/6. DEFERRED: (a) named-entity backstop never passes includeLore and the closing "answer from results" nudge discourages the follow-up call; (b) search_dnd/search_lore entity hits carry no lore offer; (c) batched lore fetch still pulls full payloads (no field selector); (d) weakest links: ftd category lore ("Ancient Dragons") on every dragon, ggr faction→Map/Adventures lore. RANKING GAP seen same day: `search_entities "basilisk"` ranked mm24 Lore "Basilisk" first in a 2014 chat. FIXED (owner option A, archived 2026-12-05-edition-ordered-lore): Lore slots ordered by the chat's edition. Case still fails: the same-named 2014 LORE now takes the first (wide-text) slot and the 2014 stat block gets a 248-char snippet without the DC. Option B then SHIPPED same day (archived 2026-12-05-named-entry-before-lore): an exact-named non-Lore entry moves ahead of same-named Lore with full text (3000). Reference lore+monster 16/16. Same day also done: GWM "-5 penalty" (canonicalText + fields.entries overrides; served text renders from entries), passive Perception for bulette/bag-jelly/young-emerald-dragon, mm24 last 8 review items (7 declined, githyanki sidebar approved) → 0 NeedsReview in all books. The "51 stat-block tails" were already waived after 5etools verification (2026-11-08).

32. ✅ DONE 2026-12-05 (archived 2026-12-05-small-leftovers-dec05): formula HP/AC served as printed (hp.special / ac[].special; 34 CR-less summons: tce 16, phb24 14, erlw 2, ftd 2 — "Steel Defender HP 2" bug); backstop fetches lore on lore questions (whole-word phrase list, LoreQuestions.cs); search_dnd entity hits carry the lore offer (search_lore is prose-only). Found NOT needed: stale OpportunityAttack test (already passing), PB-vs-CR (555 printed PBs all match; 2014 prints none).
33. ✅ SHIPPED 2026-12-05 (owner option a; archived 2026-12-05-level-up-without-hero): plan_level_up takes className+currentLevel(+subclass) without a hero (CON-less HP note, no dips without ability scores); an unknown/foreign hero id no longer throws (falls back to class+level with a note, or tells the model to retry); router: plan_level_up moved to the character-resolution group (the "my" signal sent level-up questions there and hid it). Live: rogue 2→3 answered via plan_level_up; the 8B still sometimes picks search/ask_rules for fighter 4→5 (answer right).
34. DEFERRED (owner 2026-12-05): VOICE — MEAI Realtime / speech-to-text / text-to-speech, "if we ever want to have voice in the app" (talk to the companion at the table). Realtime needs a model that supports live audio (cloud, e.g. OpenAI realtime); local Ollama does not.
35. DEFERRED (owner 2026-12-05, "put in roadmap, maybe in future"): Microsoft.Extensions.AI `SemanticRoutingChatClient` (pick a MODEL by example phrases: small model for easy questions, big for hard) and `FailoverChatClient` (try the next model when one fails). Both need a second chat model first.
36. DONE 2026-12-06 (meai-adoption archived; owner 2026-12-05 picked from MEAI table 1: #2 OpenTelemetry, #3 logging, #4 caching, #5 ConfigureOptions, #6 structured output, #8 chat reducer vs our notes, #11 delegating clients for backstop/edition pinning; step by step): dotnet/extensions parts — recommended UseOpenTelemetry on the chat client (Grafana traces/tokens) + Microsoft.Extensions.Http.Resilience for Ollama/Qdrant HttpClients; then upgrade Microsoft.Extensions.AI 9.7 → current and drop the unused Microsoft.Extensions.AI.Ollama preview package; maybe AI.Evaluation (needs a strong judge), HybridCache, Compliance.Redaction. No MCP-events feature in that repo.

Other open follow-ups at that time: ~~monster lore paragraph not attached to Monster entities~~ (done, item 31); ~~passive Perception~~ (done); ~~PB-vs-CR~~ (not needed); ~~stat-block end cutting~~ (waived after 5etools check); level-up coach without a hero (item 33); C# typed God/Faction/Location/Plane/Feat/Background records vs programmatic keys; ~~stale ManualCasesTests~~; ~~TCE monster field accuracy~~ (item 32); local chat-model upgrade (strongest lever for chat quality).

37. RE-INGEST ALL BOOKS' TEXT WITH THE BOOK EXTRACTOR (owner, 2026-12-20): after roadmap 16 only Xanathar's prose
chunks come from the extractor; the other 18 books still hold MinerU-made chunks. Run Admin ▸ Books "Ingest text" for
every book (one at a time — the extractor runs one job at a time; ~1-2 min CPU + a short GPU embedding each, so warn
the owner first), then a reference eval. Watch for books where the reader misses many headings (text runs glue).

38. ✅ DONE 2026-12-20 (archived `openspec/changes/archive/2026-12-20-langfuse-mcp-claude-code`): `.mcp.json` server
`langfuse` whose `headersHelper` reads the keys from devinfra `config.conf` on each connect (dev only, owner's call;
prod key handling later); read tools (list/get/query/render/load) allowed in `.claude/settings.json`, writes prompt.
Live: getHealth OK (Langfuse 4.101.0), listScores returns run-91 `passed`/`outcome`. Original ask: LANGFUSE MCP FOR
CLAUDE CODE (owner, 2026-12-20): configure the Langfuse skill (`.claude/skills/langfuse`,
installed 2026-12-20 from github.com/langfuse/skills) and add the self-hosted Langfuse MCP server
(`http://langfuse.pcc.localhost/api/public/mcp`, project `devinfra`, Basic auth with the project keys from devinfra
`docker/config.conf`) to Claude Code, so traces, scores and datasets can be read from a session. Decide where the keys
live (not in a committed file). Needs devinfra `obs` + `llmtrace` running.

39. ✅ DONE 2026-12-20 (archived `openspec/changes/archive/2026-12-20-eval-runs-as-experiments`): every eval turn with a
session is a v4 experiment through span attributes stamped by `TraceGroupingProcessor` (id = session, name
`<session> · <set> · <model>`, dataset id looked up by name with a 3 s timeout + FusionCache, item id = case id,
input/output/expected on the root); in-app scores on the item root observation; `dataset-run-items` call removed.
Live: console runs `eval-console-20261220-194714` / `-195410` listed by `listExperiments` with the dataset linked.
Follow-up = item 40. Original: EVAL RUNS AS LANGFUSE V4 EXPERIMENTS (found 2026-12-20 while doing 38): the app's eval sink
(`Features/Eval/LangfuseEvalSink.cs`) links each case to a dataset run `eval-<runId>` with `POST
/api/public/dataset-run-items` (200 OK), but devinfra Langfuse is v4 `events_only`: `listDatasetRuns`/`getDatasetRun`
are refused ("use the experiments tools") and `listExperiments` from 2026-12-20 returns nothing, so run 91 doesn't show
as an experiment. Find the v4 way to record an experiment run (Langfuse docs / `getV4MigrationData`), then change the
sink. Scores and dataset items already work.

40. ✅ DONE 2026-12-20: root cause = devinfra collector `tail_sampling/genai` decides 60 s after a trace's first span arrives and kept only traces with a `gen_ai.operation.name` span; the cold turn's first model span ended at 78 s (Tempo trace fcbce894…), so the trace was dropped. Fix in scriptsRepo `docker/otel/config.yaml` (uncommitted there, owner's tree): second policy `langfuse-labelled` keeps traces with `langfuse.session.id`/`langfuse.trace.name` on any span (the app stamps every turn span). Verified with synthetic OTLP traces: labelled 80 s trace arrived whole, unlabelled control dropped. Original: COLD-START TURN TRACE LOST (found 2026-12-20 during 39's live check): the first eval turn after an app restart
(96 s, model loading cold) never reached Langfuse — none of its spans (root, HTTP, embeddings) from 19:47–19:48:50,
while warm turns right after and a warm rerun (all ~17 s) arrived complete. Collector and Langfuse worker logged no
errors. Suspects: the OTel batch exporter/collector dropping or timing out a batch held during the long turn, or
Langfuse ingestion of a long-running root. Reproduce: restart the app, run 3 `--manual` cases, check
`listObservations` for the first turn's window.
