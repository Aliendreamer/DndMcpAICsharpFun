# DndMcpAICsharpFun

A D&D AI **companion agent** backed by an ASP.NET Core Web API on .NET 11. The end goal is a phone-app assistant that **plans, recommends, and designs** — not just retrieves text — across three conversation classes:

1. **Character planning & progression** — full level-by-level builds (e.g. *"plan a swashbuckler rogue"*, *"scale this hero to level 15 with options"*, *"feats for cleric/fighter multiclass after level 10"*). Requires per-level class/subclass features, ASI/feat slots, multiclass rules, spell scaling, equipment progression.
2. **DM-side encounter & world design** — encounter math plus monster selection by descriptive criteria (e.g. *"3 amphibian monsters for a level-5 party"*). Requires monster structured data (CR, type, keywords) plus encounter-budget procedures.
3. **Setting-aware lore lookup with ranking** — e.g. *"Eberron gods by influence, good/neutral only"*. Requires source/setting tags on entities and judgment-based ranking by the agent.
4. **Provenance & publication history** — e.g. *"which book introduced the artificer"*, *"what did Tasha's add to the ranger"*, *"is this 2014 or 2024 only"*. Requires first-appearance metadata on every entity plus per-book "what this book added" summaries.

The current repository is the **data and retrieval backbone** for that companion. It ingests D&D rulebook PDFs, embeds their content via [Ollama](https://ollama.ai) into a [Qdrant](https://qdrant.tech) vector store, and exposes semantic search over HTTP — a foundation that an MCP server, structured-extraction layer, and rule-procedure tools will eventually plug into so an AI agent can reason over the corpus to answer the queries above.

PDFs are read by our own **book extractor** (`Tools/BookExtractor`, a Python service that runs beside the app on the CPU). It knows the column layout of the rulebooks, so multi-column books like the PHB come out in the right reading order. There is no LLM call during ingestion — only an embedding call per chunk.

## Screenshots

![DM's Game table in a running fight with hit points, a hidden spy, conditions and a failed death save](UI/15-game-table-dm.png)

![Hero page with hit points, Hit Dice, exhaustion, the Poisoned condition and feature uses](UI/08-hero-conditions.png)

![Encounter builder showing monsters, a Medium rating, a rough fight estimate and a gold reward](UI/07-encounter-builder.png)

More pictures, with a short note on each, are in the [screenshot gallery](UI/README.md).

## Roadmap toward the companion agent

What exists today is **flat retrieval over book content**. Reaching the companion-agent goal needs additional layers:

- **Tier-3 structured extraction** — per-content-type entity records with full progression data (Class.featuresByLevel, Subclass progression, Spell scaling, Monster CR/type/keywords, Background skill profs, Race traits, Feats with prereqs, Magic Item rarity tiers). Produced per book by the programmatic extractor into a checked-in canonical JSON artifact.
- **Rule procedures** — encounter XP budgets, multiclass prerequisites, spell-slot tables, ability score generation. Some as code (deterministic math), some as curated reference text the agent reasons over.
- **Setting / source tagging** — tag entities by setting (Eberron, Forgotten Realms, etc.) so queries like "Eberron gods" filter correctly.
- **MCP server** — expose retrieval, structured queries, and rule procedures as MCP tools an agent can call. HTTP transport for mobile-app and bot consumers.

Each layer is its own design pass via the openspec workflow.

## Help in the app

`/help` (**Help** in the menu) explains the app by task for every signed-in user, with one more part for admins. Each part is a Razor file in `CompanionUI/Pages/Help/`.

## MCP access and personal keys

Create and revoke personal keys on the `/mcp-access` page (nav "MCP access"). A key looks like `dndmcp_...`, is shown once, and goes in the `X-Mcp-Api-Key` header to `http://localhost:5101/mcp`; it acts as its user. The shared `Mcp:ApiKey` still sees the six lookup tools (`search_dnd`, `search_entities`, `list_entities`, `get_entity`, `search_lore`, `search_web`); a personal key sees those plus the chat's 14 companion tools (20 in all).

`edition` is exactly the string `"2014"` or `"2024"`. It is required on the core-book tools (a `campaignId` you run or play in, or a `heroSnapshotId`'s campaign, can supply it) and optional on `ask_setting_lore`, `search_lore`, `get_entity`, `search_web` and `plan_downtime` (2014-only sources); an explicit `edition` always wins over the campaign's, which only fills a missing one; a missing or invalid value returns a tool error. Revoking a key takes effect on the next request, even mid-session. Examples are in `DndMcpAICsharpFun.http`.

## Architecture

```text
┌──────────────────────────────────────────────────────────────────┐
│                        Docker Compose Stack                      │
│                                                                  │
│   ┌──────────────────────────────────────────────────────────┐   │
│   │           ASP.NET Core app  :5101  (single host)         │   │
│   │   API + MCP server (/mcp) + Blazor UI (auth/campaigns/    │   │
│   │   heroes/chat) — all in one process                      │   │
│   │                                                          │   │
│   │   Admin API          Ingestion Pipeline    Retrieval     │   │
│   │   /admin/books   →   IngestionQueueWorker → /retrieval   │   │
│   │   (register,         (block extract,         /search     │   │
│   │    list, delete,      embed, upsert)                     │   │
│   │    ingest-blocks)                                        │   │
│   └──────┬───────────────┬───────────────┬───────────────────┘   │
│          │               │               │                       │
│   ┌──────▼─────┐  ┌──────▼─────┐  ┌──────▼─────┐  ┌─────────┐    │
│   │    book    │  │   Ollama   │  │   Qdrant   │  │Postgres │    │
│   │ extractor  │  │   :11434   │  │   :6333    │  │  :5432  │    │
│   │ (PDF text) │  │ (embed)    │  │ (vectors)  │  │ (state) │    │
│   └────────────┘  └────────────┘  └────────────┘  └─────────┘    │
│                                                                  │
│   Observability                                                  │
│   Prometheus :9090   →   Grafana :3000                           │
│   pgAdmin :8080          Qdrant UI :6333/dashboard               │
└──────────────────────────────────────────────────────────────────┘
```

**Ingestion flow** (single-stage, no LLM):

1. `POST /admin/books/register` — multipart upload, streams the PDF straight to disk under a server-generated GUID name, persists an `IngestionRecord` (status `Pending`).
2. `POST /admin/books/{id}/ingest-blocks` — enqueues background work that:
   - Reads the PDF's bookmark tree (via PdfPig) for section/category metadata.
   - Asks the book extractor for the text (a job that is polled until it ends) and gets back blocks in the right reading order.
   - Filters out fragments (<40 chars) and pure-numeric tables.
   - Embeds each block's text via Ollama (default model `mxbai-embed-large`, inputs truncated to 2000 chars).
   - Upserts into the Qdrant `dnd_blocks` collection with full metadata payload.
   - Marks the record `JsonIngested` with the final block count.

**Retrieval flow:**

`GET /retrieval/search?q=...` → query embedded by Ollama → Qdrant nearest-neighbour search against `dnd_blocks` → top-K results returned with text, score, and metadata (source book, page, section, category, book type, edition).

**Why bookmarks for sections?** Modern D&D PDFs have an embedded outline tree that maps `(section title, start page)` for every chapter and subsection. We walk it recursively (with parent-context propagation, so MM monster names like `"Aboleth"` inherit `Monster` category from their parent `"Monsters (A-Z)"`), giving us reliable section boundaries without any LLM cost.

## Prerequisites

| Tool | Version | Purpose |
| --- | --- | --- |
| [Docker](https://docs.docker.com/get-docker/) | 27+ | Container runtime |
| [docker compose](https://docs.docker.com/compose/) | v2 (CLI plugin) | Stack orchestration |
| [git-crypt](https://github.com/AGWA/git-crypt) | any | Decrypt config files |
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/11.0) | 11.0 | Local development without Docker |
| [Node.js](https://nodejs.org/) | 24+ | openspec CLI |
| [git](https://git-scm.com/) | any | Version control |

## Claude Code Setup

This project uses [Claude Code](https://claude.ai/code) with a specific set of plugins for AI-assisted development.

### 1. Install Claude Code CLI

Follow the [official installation guide](https://claude.ai/code).

### 2. Install openspec CLI

openspec manages specs and change proposals in `openspec/`.

```bash
npm install -g openspec
```

### 3. Add the dotnet-agent-skills marketplace

Add this to your `~/.claude/settings.json` under `extraKnownMarketplaces`:

```json
"extraKnownMarketplaces": {
  "dotnet-agent-skills": {
    "source": {
      "source": "github",
      "repo": "dotnet/skills"
    }
  }
}
```

### 4. Install user-scoped plugins

Run these once — they apply to all your projects:

```text
/plugin install superpowers@claude-plugins-official
/plugin install serena@claude-plugins-official
```

### 5. Install project-scoped plugins

Run these inside the repository root:

```text
/plugin install csharp-lsp@claude-plugins-official
/plugin install dotnet-ai@dotnet-agent-skills
/plugin install dotnet@dotnet-agent-skills
/plugin install dotnet-aspnet@dotnet-agent-skills
/plugin install dotnet-data@dotnet-agent-skills
/plugin install dotnet-diag@dotnet-agent-skills
/plugin install dotnet-msbuild@dotnet-agent-skills
/plugin install dotnet-nuget@dotnet-agent-skills
/plugin install dotnet-template-engine@dotnet-agent-skills
/plugin install dotnet-test@dotnet-agent-skills
/plugin install dotnet-upgrade@dotnet-agent-skills
```

### 6. Install the C# language server

The `csharp-lsp` plugin requires `csharp-ls` to be installed and on your PATH:

```bash
dotnet tool install --global csharp-ls
```

Verify it is available:

```bash
csharp-ls --version
```

Claude Code will automatically connect to it when you open `.cs` files, providing diagnostics, go-to-definition, and inline error reporting.

## Running Locally

### 1. Unlock encrypted config

Config files are encrypted with [git-crypt](https://github.com/AGWA/git-crypt). Unlock them before running the stack:

```bash
git-crypt unlock
```

This decrypts `Config/appsettings.Production.json` (which contains the admin API key and other production secrets).

### Keycloak sign-in

Sign-in is the Keycloak realm `Dnd` in the devinfra stack (`~/projects/scriptsRepo/docker`):

1. Bring up the devinfra stack: `devinfra up proxy postgres postgres-ext-init dnd-app-role-init seaweedfs seaweedfs-init qdrant ollama keycloak-db-init keycloak mailpit searxng` (add `obs` for traces and metrics, `tools` for pgAdmin). The realm imports from `docker/keycloak/Dnd-realm.json` (login and email theme `dnd`; an account has a username and an email only); the `Dnd` realm's public address is `http://localhost:8180/realms/Dnd` (admin console at `http://keycloak.pcc.localhost`); in Docker the app reaches it through `Keycloak:BackchannelUrl`. On a brand-new stack, run `dnd-app-role-init` again after the app's first start (it creates the `dnd` database).
2. Create the first admin account in the Keycloak admin console (realm `Dnd`, realm role `dnd-admin`); after that, create and manage accounts in the app under **Admin ▸ Users**. On a realm imported before the app's user administration existed, run `docker/keycloak/apply-dnd-realm.sh` in `~/projects/scriptsRepo` once (it enables the `dnd-web` service account and points the realm's mail at Mailpit).

   Anyone who reaches the sign-in page can make an account there (**Create account**). The email must be confirmed before the first sign-in (the mail goes to Mailpit), a password needs at least 10 characters, and a new account has no admin rights. On a realm imported before this, run the script above again.

3. Set `Keycloak:ClientSecret` in `Config/appsettings.Development.json` and set the same value as the secret of the `dnd-web` client in the realm. Every setting lives in `Config/appsettings*.json` (git-crypt); there is no `.env`.

### Ollama models

The app uses the Ollama of the devinfra stack. It needs two models there, once:

- `mxbai-embed-large` for search: `docker exec devinfra-ollama-1 ollama pull mxbai-embed-large`
- `ministral-3-text:8b` for the chat: it is built, not pulled, with `Tools/ModelEval/chat-model/create-ministral-3-text.sh`

No external API key is required. The chat model is `Ollama:ChatModel` in `Config/appsettings*.json`; `qwen3:8b` works too.

### Web search sites (SearXNG)

The chat's web search (only when you ask for one) asks SearXNG once per site listed in `SearXNG:AllowedDomains` and merges the results by rank; nothing from those pages is stored. Entries are trimmed, lower-cased and stripped of `www.`, scheme and path. An empty list runs one unscoped query. Example: `"AllowedDomains": ["rpgbot.net", "dndbeyond.com"]` (or `SearXNG__AllowedDomains__0=rpgbot.net`).

### 2. Start the stack

```bash
./start.sh Development   # loads Config/appsettings.Development.json
./start.sh Production    # loads Config/appsettings.Production.json
```

Development uses `docker-compose.yml` (books in `./books`), Production uses `docker-compose.prod.yml` (books in the volume `books_data`); both run in the background and take the same port, so only one runs at a time. The app will be available at `http://localhost:5101` once all health checks pass. For the commands below, add `-f docker-compose.prod.yml` after `docker compose` in production.

The bottom of every page shows the version (`Version` in `Directory.Build.props`) and the commit the image was built from. `start.sh` passes the commit; a plain `docker compose up --build` shows only the number unless `GIT_REV` is set.

Each compose file runs the app and the book extractor; Postgres, Qdrant, Ollama and Keycloak come from the devinfra stack, which must be up first. The first build takes a few minutes.

To follow logs:

```bash
docker compose logs -f app
docker compose logs -f book-extractor    # watch a book being read
```

To stop:

```bash
docker compose down
```

## API Reference

All endpoints are on `http://localhost:5101`.

### Health

| Method | Path | Description |
| --- | --- | --- |
| `GET` | `/health` | Liveness (process only) |
| `GET` | `/ready` | Readiness (Postgres + Qdrant + Ollama; JSON) |

### Admin area

Admins (realm role `dnd-admin`) get an **Admin** link in the sidebar with four tabs. The pages use your Keycloak sign-in, not the admin API key; the `/admin/...` HTTP routes below stay for scripts.

- **Users** (`/admin/users`) — create accounts (Keycloak emails a set-password link; in dev the mail lands in Mailpit at `http://mailpit.pcc.localhost`), disable/enable, send a reset email or set a temporary password, grant or remove admin, delete (soft: blocked at once, data kept, purged 6 months later) and restore.
- **Books** (`/admin/library`) — every registered book with live state and last outcome; per-book ingest, extract, apply overrides, fill fields, re-embed, sync related lore, rebuild rule tables, render pages, coverage and delete (type the name to confirm); register a PDF; render all pages.
- **Review** (`/admin/review`) — the entity review queue (`/review` redirects here).
- **Maintenance** (`/admin/maintenance`) — one-off whole-index actions (BM25 stats, duplicates, source-key backfill, canonical validation, 5etools import, registry reconcile), one at a time.

### Quality and eval runs

Admins only: **Admin ▸ Eval** (`/admin/eval`) shows the history (the old `/quality` address redirects there; players see no eval scores): tiles with the latest full-size completed run per set, a chart by run order with a 90% goal line and per-set markers, a run table (20 per page, partial runs badged) and the failed questions of the selected run. Above it are the run controls: start a reference, crosscheck or core run after a GPU warning (one at a time, with live progress and Cancel) and **Import reports**. App runs use 1 run per question and the app's configured chat model. Runs are stored in Postgres (`EvalRuns`, `EvalCaseResults`); the old JSON reports are imported once at startup when no runs exist (idempotent by file name). Imported core reports include generated questions, so they do not show on the chart. The runner lives in `Features/Eval/Runner` and is shared with the unchanged console tool `Tools/ModelEval`; compose mounts `./Tools/ModelEval:/app/eval:ro`, and the `Eval` config section sets `CasesDir` and `ReportsDir`.

### Heroes that follow a build

A hero can follow one curated build of its edition: pick it on **New practice hero** (or **Make a hero from this build** on `/builds`), or **Link a build** on the hero page after a compare step. Each build row may list allowed subclasses and ASI/feat entries (`feat:War Caster`, `CHA+2`, or a split written with a bar, `CHA+1|CON+1`; first = default), validated against the edition's options; the level-up wizard pre-fills them, shows the row's text, and asks to confirm an off-build class, subclass or ASI/feat. Hero cards and the hero page show **On build** or **Off build since level N**, always computed from the build's current version (`BuildDrift`, `BuildFollowService` in `Features/PopularBuilds`). The seeder fills the curated builds' picks once per build (`SeededBuildSlugs.PicksSeededAt`); admin edits are never overwritten.

### Campaign members

The person who creates a campaign is its **Owner (DM)**. On the campaign's **Players** tab the Owner invites another user by their exact email and picks a role: **Co-DM**, **Player** or **Viewer** (20 invite attempts an hour). The invite appears on the invitee's **Campaigns ▸ Invites** tab to accept or decline. Players bring their own heroes and Bastions with **+ Add hero** / **+ Add Bastion** (or **Create a new hero** with the campaign pre-selected); they edit only their own, while the Owner and Co-DM run fights and Bastion turns. Each hero page has a **Now** panel for damage, healing, temporary HP, spell slots, Hit Dice and exhaustion; the hero's player, the Owner and the Co-DMs can change it. **Copy to campaign** on the hero page makes a new, fully rested hero from any saved version of your hero in another campaign of the same edition; the original stays as it is. **Short rest** and **Long rest** at the end of the Now panel follow the 2014 or 2024 rules and list what comes back before anything changes; in a short rest the player rolls Hit Dice one at a time. The Owner and Co-DMs can call a rest for the whole party on the Game table while no fight runs, and every finished rest is a line in the session's journal. When a fight ends, the HP the Owner or Co-DM approves is saved on every hero in it. **History** holds the story so far: the Owner and Co-DMs write the entries and everyone who can open the campaign reads them. **Notes** are private: only their writer sees them, and Viewers have none. A campaign can be made **public**: every signed-in user then finds it in their **Campaigns** list, after their own, and can read its party, history and the maps shown to players. A chip on each campaign says **Public** or **Private**. Members may leave; the Owner can remove members and change roles. When an owner's account is purged, a campaign with other members is **archived** and frozen; admins can delete it after a year. Access is enforced in Postgres with row-level security (the app connects as the `dnd_app` login with the same Postgres password it already has).

### One active hero per player

Everybody plays one hero at a time in a campaign, the DM included. The first hero joins at once. To play another one, press **Change hero** on the **Party** tab: the Owner or a Co-DM allows or refuses it there, and the hero played before moves to **Former heroes**. Heroes can change during a session, but not during a fight.

The Owner and Co-DMs can mark a hero **dead** on the hero page or the Game table's **Hero** tab, at any time outside a fight. A hero who ends a fight at 0 HP is marked dead by itself, unless it is stable; the end review says so before you confirm. After a death the player brings a new hero without asking. **Mark alive** brings the hero back with at least 1 HP, as a former hero if the player already has a new one. A dead hero's sheet stays readable, but it can't be healed, rest or spend anything.

### Sessions

The **Sessions** tab of a campaign is its journal. When the Owner or a Co-DM presses **▶ Start session** there, a session starts and the Game table opens (while one is open the button reads **▶ Continue session**); **End session** at the top of the table closes it. While it is open, history entries, notes, rolls, fights and encounters added to the fight from the campaign's list are filed in it, and pressing a session lists them in the order they happened, with a link to each. Everyone sees only what they could see anyway: notes are their writer's, encounters the Owner's and Co-DMs', hidden rolls stay hidden.

A session nothing happened in for 12 hours is taken as forgotten: it takes nothing more, and the next **Start session** ends it where it stopped and starts a new one. The Owner and Co-DMs can add a past session, rename and delete sessions (entries stay where they are), and move a history entry to another session with the **Session** select; a note's writer can do the same for the note. Entries from before sessions existed belong to none.

#### A session from its story

With **+ From a story** on the Sessions tab, the Owner and Co-DMs paste a session that is already written down. A line that starts with a tag begins a block:

```text
#session 2026-12-20 The mill at night
#with Mira, Thorn
#history The old mill
The party found the miller tied up.
#note The miller lied
He has the cellar key.
#roll Mira Perception 17
```

The preview shows what will be made, and what is unclear or not saved, before anything is stored; then all of it is saved, or nothing. `#history` is read by everyone who can open the campaign, `#note` only by whoever pasted it. A story of today goes into today's open session, any other makes a session of its own, with the badge **From a story**; pasted rolls carry the badge too. The same text is saved a second time only when that is ticked.

What the heroes got and spent goes into the same text, one thing per line:

| Line | What it does |
| --- | --- |
| `#hp Mira -7`, `#hp Mira +5`, `#hp Mira 12` | loses 7, regains 5, has 12 now |
| `#spent Mira slot 1 x2`, `#spent Mira pact x1`, `#spent Mira hit die d8 x2` | spell slots, Pact Magic slots and Hit Dice |
| `#use Mira Rage x2` | uses of a feature or of an own counter |
| `#xp each 300`, `#xp shared 1200`, `#xp Mira 300` | experience for everyone who was there, divided among them, or for one hero |
| `#treasure Mira: 50 gp, Potion of Healing x2, Cursed Ring (secret)` | coins and items for one hero |
| `#treasure party: 120 gp, Rope x2` | coins and items for the party's stash |

The preview shows each change with the value before and after, and a tick to leave it out. The tick starts off when the hero was changed on or after the day of the story, and when the books don't know an item. A change that can't be made, such as a slot the hero no longer has, says why and is left out. Charges of magic items are spent on the hero page.

A fight goes into the text with its rounds:

```text
#fight Goblins at the mill
#fighters Mira, Thorn, Goblin x2, Assassin (hidden)
#round 1
Mira hits Goblin 1 for 7, Goblin 2 hits Thorn for 5
#round 2
Goblin 1 down
The others flee through the window.
#end The miller is free
```

`A hits B for N`, `A heals B N`, `A misses B` and `B down` are read, with commas between them; other words are kept as text. Each hero gets one tick for the hit points of the whole fight. What names a hidden fighter, or holds a number, is marked **DM only** in the preview, and players never read it. The help page in the app lists all tags.

**Find the tags** puts the tags into a plain text with the chat's model. The words stay yours: the model only says which paragraphs belong together and what it found in them, and a hero, number or item that does not stand in the paragraph is left out. What it could not sort, and what it calls a secret, becomes a private `#note`. It can miss a secret, so check the result, correct it, or go **Back to my text**; nothing is saved before **Save**.

#### The party's stash

The **Party** tab shows the stash: coins and items that belong to nobody yet. Every member sees it, someone who only watches a public campaign does not. The Owner and Co-DMs put things in, take them out and hand them to an active hero who is not in a fight; the log tells each of these to the members.

### Maps

Every user keeps their own maps on the **Maps** page: upload pictures (PNG, JPEG or WebP, up to 10 MB each, at most 200 maps), rename and delete them. Nobody else sees your library, not even an admin. Each map names the campaigns that use it, and deleting it takes it out of all of them.

The **Maps** tab of a campaign lists the maps linked to it. The Owner and Co-DMs add maps from their own library with **+ Add map** (at most 100 in a campaign) and take them out with **Remove**, which leaves the map in its owner's library. A new map is hidden in that campaign. **Visible** shows it to everyone who can open the campaign; until then only the Owner and Co-DMs can see it, not even an admin. **On table** puts one map on the **Map** tab of the Game table, where everyone at the table sees it, and also makes it visible. A new map there marks the Map tab and never switches the tab you have open. A member who leaves, is removed or becomes a Viewer takes their maps out of the campaign.

On the **Maps** page you can also have a map drawn: describe it, pick type, place, light and shape, and press **Create**. The drawn map is saved to your library only with **Keep**; **Try again** draws another one from the same choices. This needs the image server of the devinfra stack (`devinfra up image`; `MapGeneration:BaseUrl` in appsettings) and the graphics card: the chat model is unloaded, and chat answers wait until the map is done, usually about a minute. Drawn maps are good for atmosphere; for exact rooms and distances, upload a map.

The app saves its own copy of each picture as WebP, without hidden data such as where a photo was taken. Pictures are kept in SeaweedFS (part of the devinfra stack; section `MapGeneration` in appsettings), not in the database. Without it the rest of the app works, and the Maps page and tab say that maps are not available.

### Live updates

Open pages follow what other people save, without a reload: the campaign page, the Game table (dice box, rolls and fight tracker), hero pages, Bastion pages and the pending-invite number in the menu. If someone changes a hero or Bastion you are editing, your edits stay and the page offers "Load the new version" or "Keep editing". If you lose access to a campaign, its page closes and says why. A page that was offline, or open during an app restart, catches up by itself.

The browser connects to the SignalR hub `/hubs/live` with your normal sign-in. Messages only say what kind of thing changed; each page then reads it with its own user's rights. This works with one running copy of the app.

### On a phone

Every page also works on a phone, upright or sideways. The sidebar is behind the **Menu** button at the top. The page scrolls as one, buttons and fields are large enough for a finger, and wide tables become cards. On the hero page the rarely used actions are behind **More**.

### The dice box

The **Dice** tab of the Game table holds one dice box that everybody at the table shares, including viewers of a public campaign. When anyone rolls, the dice tumble in on every open page within about a second, land on the faces the server rolled, and the total shows. The box shows the newest roll; a page opened later shows it landed, without the animation. If another tab is open, the Dice tab shows the newest total as a small badge. Players and DMs have a picker: tap a die size to add one (or type a count, 0 to 100, at most 100 dice in all; sizes can be mixed), pick **Advantage** or **Disadvantage** (only with exactly one d20), choose what the roll is **For**, and press **Roll**. A player rolls for one of their own heroes in this campaign, and the app adds the bonus from the hero sheet and shows it as its own part ("d20 12 + 5 = 17"); when it cannot work a bonus out it says "bonus unknown" and rolls without one. A player without a hero there has only **Free roll**. The Owner and Co-DMs roll as **DM** with a free text (up to 100 characters). Viewers see the box and the history and have no picker. A result counts at once. Only the Owner and Co-DMs can press **Allow reroll** on a player's latest roll; that player then has exactly one **Reroll**, shown to everyone, and the DM may allow again. An allowance is kept in memory only: it is gone after an app restart or when the table has been idle for 30 minutes, and then **Reroll** answers "It isn't allowed any more." The **Rolls** list beside the box (newest first, scrolling inside its column) keeps each roll's final result and a "rerolled" mark; it survives restarts. A roll of more than 40 dice draws 40 and says "+N more"; the total counts all of them. Dice come from the server's cryptographic random source and a test checks every die size for fairness.

A hero's exhaustion counts in checks, attack rolls and saves with exactly one d20: in 2024 each level takes 2 off the total, in 2014 checks have disadvantage from level 1 and attack rolls and saves from level 3. The picker says so before the roll, and the result names it ("Exhaustion 2: -4").

### Starting equipment

**New hero** has an **Equipment** part. Take the books' package of the class and the background and pick what it leaves open, or start with gold: in 2014 the server rolls the class's gold once, in 2024 the books give a fixed amount. With money you can buy ordinary items at the book's price; you can't spend more than you have, and the rest becomes the hero's coins. The best armour the hero is trained with is put on. **Decide later** makes the hero without equipment. Extra gold for a hero that starts at a higher level is up to the DM.

### Magic items from the DM

The Owner and Co-DMs have **Give magic item** on the page of an active hero. It shows how many magic items the books suggest for the hero's level, as a guide only, and a list to search. The item is added to the hero's equipment, not attuned, and the campaign log names it. A hero in a fight gets nothing until the fight is over.

With **Only for the DM and this hero** the item is secret: other players and viewers see it neither on the hero page nor in the log or the session journal, and a roll with it says only "Weapon attack". Numbers it changes, such as armour class, still show. The DMs or the hero's player can press **Reveal** later. If the hero has left the campaign, **Reveal** in the log opens only the log entry.

### Giving items and coins

A player can give an item or coins from their active hero to any other active hero of the campaign with **Give to…** on the hero page. The Owner and Co-DMs can do it for any living hero, and only they can hand out a dead hero's things. The other player isn't asked. You choose how many pieces; worn armour, a shield in use and attuned items have to be taken off first, and nothing changes hands while either hero is in a fight. The campaign log and the session journal say who gave what to whom. A secret item stays secret on the way, and only its new owner and the DMs see it.

If someone gives your hero an item while you are editing it, saving keeps the item. If you changed the items too, the page asks you to reload the hero first.

### Item charges

A magic item with a number of charges printed in the books has a counter on the **Now** box and on the Game table's **Hero** tab, one for each copy. The hero's player, the Owner and Co-DMs spend and give back charges, also while the hero is in a fight, on the Game table. When the last charge is spent and the books have a rule for it, the app rolls the d20 and shows the face and the book's words; a destroyed item stays in the equipment until you remove it. A long rest is the next dawn and gives back what the book says. When you give away some of several copies that differ, you pick which. Only the first 20 copies of an item are counted. The counters of a secret item are shown only to those who see the item. An admin runs **Rebuild rule tables** after the books change.

### Encounter rewards

The **Encounter builder** rolls a reward from the treasure tables of the campaign's edition: what the monsters carry, a hoard, or no reward. You can roll again, pick a theme for a 2024 hoard, change the coins, take things out and add an item. A reward you changed is never replaced by itself. It is saved with the encounter and goes with it into a campaign, where the Owner and Co-DMs can still change it on the **Encounters** tab, except while a fight of that encounter runs.

After the fight, **Give to party** hands it out in one step: coins per hero and a hero for each item. An open item such as "+1 Weapon" asks for the exact one first. Gemstones and art objects are listed with their worth for you to divide yourselves. A reward can be given once. The campaign log says which encounter it came from, what each hero got and what was not handed out; secret items are left out.

### Weight and coins

Each item of a hero's equipment has a quantity, a weight and a **Carried** tick box. The hero page adds up what the hero carries, with its coins (50 weigh a pound), and shows the limit: 15 pounds for each point of Strength, twice that with a trait such as a Goliath's. Over the limit the speed is at most 5 feet; nothing is refused. Items without a known weight are named, and you can type a weight yourself. The coins are on the **Now** box and on the Game table's **Hero** tab; the hero's player, the Owner and Co-DMs change them, viewers can read them, and the other players see neither the coins nor the total weight. In a 2014 campaign the Owner can switch on the variant **Encumbrance**: heroes are slower above 5 times their Strength in pounds, and above 10 times they also roll Strength, Dexterity and Constitution with disadvantage.

### Conditions

The Owner and Co-DMs set a hero's conditions (Poisoned, Grappled, Prone and so on) with **+ Condition**: on the hero page's **Now** box or the Game table's **Hero** tab outside a fight, and on the fighter while a fight runs. Players see them but can't change them. The app applies what it can: advantage and disadvantage, saves that fail by themselves, and speed. What depends on things the app doesn't know, such as distance, is shown as a reminder. The conditions also show on the hero cards. When a fight ends, the review asks which ones each hero keeps.

### Simulate

On your own hero's page, the **Simulate** tab lets you try rolls with any conditions and exhaustion level. It says what the roll would be ("d20 + 2 - 4 with disadvantage: Poisoned and Exhaustion 2") and rolls it. Nothing is saved: the hero stays as it is, and the campaign's log has no entry.

### The Hero tab

The **Hero** tab of the Game table is where slots, warlock slots, feature uses, Hit Dice and exhaustion are spent and given back while playing, with or without a fight. Players see their own heroes; the Owner and Co-DMs see every hero of the campaign. While no fight runs, the Owner and Co-DMs have **Party rest** (short or long) above the encounters in the **Fight** area. Viewers don't have the tab. Hit points are changed in the fight, and on the hero page while the hero is in no fight.

### The running fight

While the Owner or a Co-DM runs a fight on the **Game table**, every member of the campaign sees it, and so do people watching a public campaign. Everyone sees the round, the turn order and the conditions. Heroes show their real hit points. Monsters show only **Unhurt**, **Hurt**, **Bloodied** or **Down**. When a hidden fighter has the turn, players read "The DM is acting". Changes reach every open page within about a second.

A player can, for their own hero only, enter the initiative (until the first turn has passed), hit or heal the hero, and press **End my turn** on that hero's turn. Viewers see the same fight without buttons.

**A hero in a fight is locked.** From the moment it joins until the fight ends (or the DM takes it out), nobody can change it from outside the fight, the DM included: no edit of the sheet or its equipment, no level-up, no coins, own counters or spell loadouts, no item from a Bastion, and it can't be deleted. Hit points, conditions, slots, Hit Dice, exhaustion and feature uses change on the Game table only. An editor that was open keeps its text, and you can save after the fight. The campaign's edition and the **Encumbrance** switch wait too.

A hero at 0 HP gets a **Death save** button on their turn, once a turn. The server rolls and counts: 10 or more is a success, a 1 counts as two failures, and a 20 brings the hero back with 1 HP. Damage at 0 HP adds a failure. For a critical hit the DM adds the second one with **+1 failure**, and can correct both counts. Three successes make the hero **stable**.

A hero brings its temporary hit points into the fight. Damage takes them first, and the end of the fight saves what is left. The DM can give a hero more, and a player their own hero; the larger number counts. A hero's exhaustion shows on its line, and the DM sets the level (0 to 6) under **+ Condition**. In 2014 a hero has half its maximum hit points from level 4, in the fight too, unless the DM typed another maximum.

The DM decides what players learn:

- **Name for players** shows a name of the DM's choice instead of the stat block's name. It can be set when a fighter is added.
- **Hide from players** removes a fighter from the players' view; **Show to players** brings it back.
- **Show players everything** also shows monsters' HP and AC. Names and hidden fighters stay as set.
- **Hidden** when adding a fighter, and **Add hidden from players** for a built encounter, start them hidden, so players learn nothing before **Show to players** is pressed.

The entry written to the campaign log when a fight ends holds none of the secret numbers, names or fighters.

**Rounds.** The table keeps what happens in each round: hits, heals, conditions, falls, death saves, and who came or left. During the fight only the Owner and Co-DMs see it, under **Rounds**; **Undo** takes its line back too. After the fight, everyone who reads the log opens the rounds there or in the session's journal, without monster numbers and hidden fighters. A fight keeps up to 500 lines.

The fight runs in [Akka.NET](https://getakka.net) actors inside the app. Each change is stored in Postgres before it is confirmed, so a restart does not lose a running fight. This also needs one running copy of the app.

### Admin — Book Management

Requires header `X-Admin-Api-Key: <admin key>`.

| Method | Path | Description |
| --- | --- | --- |
| `POST` | `/admin/books/register` | Upload a PDF and save it as `Pending`. Streams multipart body straight to disk; returns 202. Form fields: `file` (PDF), `version` (`Edition2014` or `Edition2024`), `displayName`, optional `bookType` (`Core` / `Supplement` / `Adventure` / `Setting` / `Unknown`, default `Unknown`), optional `fivetoolsSourceKey` (e.g. `MPMM` — see source key guidance below). Does **not** start ingestion — call `/ingest-blocks` next. Response always includes `suggestedSources` with fuzzy-matched 5etools candidates. |
| `GET` | `/admin/books` | List all registered books with status, displayName, version, bookType, and chunk count. |
| `POST` | `/admin/books/{id}/ingest-blocks` | Enqueue reading the PDF with the book extractor + embedding + Qdrant upsert. Returns 202; work runs in the background queue. The same call re-runs the pipeline cleanly (deletes prior points by hash). |
| `DELETE` | `/admin/books/{id}` | Remove the book: deletes Qdrant points by hash, deletes the PDF from disk, deletes the database record. Returns 409 if the book is currently `Processing`. |

### Retrieval

| Method | Path | Description |
| --- | --- | --- |
| `GET` | `/retrieval/search` | Semantic search over `dnd_blocks`. Query params: `q` (required), `version`, `category`, `sourceBook`, `bookType`, `topK` (default 5, capped at `Retrieval:MaxTopK`). |
| `GET` | `/admin/retrieval/search` | Same as above but returns `RetrievalDiagnosticResult` including the Qdrant point ID and exact score. Requires admin key. |

**`version` values:** `Edition2014`, `Edition2024`.

**`category` values:** `Spell`, `Monster`, `Class`, `Race`, `Background`, `Item`, `Rule`, `Combat`, `Adventuring`, `Condition`, `God`, `Plane`, `Treasure`, `Encounter`, `Trap`, `Trait`, `Lore`, `Unknown`.

**`bookType` values:** `Core` (PHB/MM/DMG of any edition), `Supplement` (Volo's, Tasha's, Xanathar's, etc.), `Adventure` (Curse of Strahd, Tomb of Annihilation, etc.), `Setting` (Eberron, Wildemount, SCAG, etc.), `Unknown` (default).

Filters compose. For example, `?q=fireball&category=Spell&bookType=Core&version=Edition2014` returns only 5e Core-rulebook spell blocks containing fireball-related content.

### Metrics

| Method | Path | Description |
| --- | --- | --- |
| `GET` | `/metrics` | Prometheus text format metrics. Requires header `X-Admin-Api-Key`. `OpenTelemetry:Enabled: false` turns it off. |

## Code Documentation

[docs/api](docs/api/README.md) describes every public type of the app. It is generated from the comments in the code, so don't edit it: change the comment, then run

```bash
Tools/ApiDocs/generate.sh   # about a minute
```

and commit `docs/api`. A comment that refers to a type that is gone stops the script and leaves the pages as they were. Larger decisions are in [docs/adr](docs/adr/README.md).

## How Books Are Tagged

### 5etools source key — match first, invent last

Before registering any official WotC book, call `GET /admin/5etools/sources` to look up its 5etools source key. Pass that key as `fivetoolsSourceKey` when registering.

**Why it matters:**

- Entity IDs are slugged from the source key, so they match what `POST /admin/5etools/import` produces (e.g. `mpmm.monster.yuan-ti-anathema` instead of a display-name-derived slug).
- Edition (`Edition2014` / `Edition2024`) is derived from the registry's `publishedYear` rather than what you type in `version`.
- `traitTags` → `keywords`, SRD flags, and other 5etools metadata flow in automatically on import.
- Without the key, entities extracted from a PDF and entities ingested from 5etools stay siloed — their IDs won't match.

**If the book is not in 5etools** (homebrew, third-party, unofficial): omit `fivetoolsSourceKey`. The system generates IDs from `displayName` — perfectly fine, just not 5etools-aligned.

**Not sure of the key?** The `POST /admin/books/register` response always includes `suggestedSources` — a ranked list of fuzzy name-matches from `books.json`. Check those before registering again.

### `version` and `bookType`

Set these to make filtering useful. Suggested mapping:

| Book | `fivetoolsSourceKey` | `version` | `bookType` |
| --- | --- | --- | --- |
| Player's Handbook 2014 | `PHB` | `Edition2014` | `Core` |
| Player's Handbook 2024 | `XPHB` | `Edition2024` | `Core` |
| Monster Manual 2014 | `MM` | `Edition2014` | `Core` |
| Monster Manual 2025 | `XMM` | `Edition2024` | `Core` |
| Dungeon Master's Guide 2014 | `DMG` | `Edition2014` | `Core` |
| Dungeon Master's Guide 2024 | `XDMG` | `Edition2024` | `Core` |
| Volo's Guide to Monsters | `VGM` | `Edition2014` | `Supplement` |
| Xanathar's Guide to Everything | `XGE` | `Edition2014` | `Supplement` |
| Tasha's Cauldron of Everything | `TCE` | `Edition2014` | `Supplement` |
| Mordenkainen Presents: Monsters of the Multiverse | `MPMM` | `Edition2014` | `Supplement` |
| Curse of Strahd, Tomb of Annihilation, etc. | *(check sources)* | `Edition2014` | `Adventure` |
| Eberron: Rising from the Last War, Wildemount, SCAG | *(check sources)* | `Edition2014` | `Setting` |

Mental shortcut: `version` describes the rules edition the book was published for. `bookType` describes its role — Core = the canonical three, Supplement = adds rules content, Adventure = a story module, Setting = world/lore. When a `fivetoolsSourceKey` is supplied, `version`/`edition` is overridden by the registry anyway.

## Ingestion Notes

- **The book extractor runs on the CPU** and does one job at a time; while it is busy, a second job is refused with a message. Pages without a text layer go through its own OCR once and are kept in its cache. Only the embedding step uses the graphics card.
- **Re-ingestion is idempotent** — calling `/ingest-blocks` again deletes the prior points (by file hash + global index) before upserting new ones. Safe to re-run after re-ingestion or to re-tag with a different `bookType`.
- **Bookmark requirement** — books without an embedded bookmark/outline tree fail with a clear error. Almost every modern WotC PDF has bookmarks; pirated/scanned versions sometimes don't. If a book lacks bookmarks, switch source.
- **Embedding truncation** — block text is pre-truncated to 2000 chars before embedding to fit `mxbai-embed-large`'s 512-token context. The full untruncated text is still stored in the Qdrant payload, so retrieval results show the complete block — only the embedding signal for very long blocks is approximate.

## Observability

Observability lives in the shared **devinfra** stack (Prometheus, Grafana, Tempo, OTel collector; start it with the `obs` profile), not in this repo. Bring that stack up first; its UIs are exposed through Traefik at `*.pcc.localhost`:

| Service | URL | Description |
| --- | --- | --- |
| Grafana | <http://grafana.pcc.localhost> | Dashboards, this app's .NET, Qdrant and Ollama boards included |
| Prometheus | <http://prometheus.pcc.localhost> | Metrics store (scrapes the app via the OTel collector) |
| pgAdmin | <http://pgadmin.pcc.localhost> | Browse and query the Postgres tables (incl. `IngestionRecords`) |
| Qdrant UI | <http://qdrant.pcc.localhost/dashboard> | Browse vector collections and run test queries |

Grafana admin access in the infra stack is set via `GRAFANA_ADMIN_PASSWORD`. See `~/projects/scriptsRepo/docker/README.md` for stack configuration.

## Credits

How often a hero's features can be used, and what a rest gives back, was compared with the item data of the [Foundry VTT dnd5e system](https://github.com/foundryvtt/dnd5e) (System Reference Document content, [CC-BY-4.0](https://creativecommons.org/licenses/by/4.0/)). Only the numbers were compared; each entry quotes the sentence of the book it comes from. The weights of about 160 items that the books print without one come from the same data.
