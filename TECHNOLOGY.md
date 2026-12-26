# Technology

What the app is built with, why, and which containers it uses. Versions are in `Directory.Packages.props`,
`global.json` and the compose files.

## Who talks to whom

```mermaid
flowchart TB
    Browser -->|HTTP, Blazor circuit, SignalR| App
    MCP[MCP clients] -->|/mcp| App
    App -->|its own /mcp, over loopback| App
    App --> Keycloak --> Mailpit
    App --> Postgres[(PostgreSQL)]
    App --> Qdrant[(Qdrant)]
    App --> Ollama
    App --> Extractor[Book extractor]
    App --> SeaweedFS[(SeaweedFS)]
    App --> ComfyUI
    App --> SearXNG
    App --> Collector[OTel collector]
    Collector --> Tempo
    Collector --> Langfuse
    Prometheus --> Collector
    Grafana --> Prometheus
    Grafana --> Tempo
```

## The application

| Technology | What it does here and why |
| --- | --- |
| .NET 11, ASP.NET Core | One host on port 5101 serves the API, the MCP server and the UI: one thing to build and run |
| Blazor Server | The whole UI in C#, rendered by the server, next to the rules it uses |
| SignalR | Our own hub (`/hubs/live`) tells open pages that something changed. Messages carry ids and a kind, never content; each page reads again with its user's rights. The design chose a hub of our own so that clients other than Blazor pages can use it |
| Akka.NET with SQL persistence | Each running fight is one actor: one change at a time, no database read for every open page. Each change is journaled in Postgres before it is confirmed, so a restart does not lose a fight |
| Security headers, rate limiting | `NetEscapades.AspNetCore.SecurityHeaders` and ASP.NET Core rate limiting protect the public surface |

The actors and the live groups are in memory and there is no cluster, so only one copy of the app may run.

## Data

**PostgreSQL with EF Core** (Npgsql) holds every table through one context. Row-level security decides which rows
each user may read or change, so the database is the source of truth and a page cannot forget the rule. There are
two logins: the owner runs migrations, and the app connects as `dnd_app`, which cannot bypass row-level security.
The app refuses to start if that login has too many rights. The database replaced an earlier SQLite file.

**Qdrant** holds two collections: `dnd_blocks` (pieces of book text) and `dnd_entities` (typed records such as
monsters and spells). Search over the text combines meaning (dense vectors) with exact words (BM25 sparse vectors),
because exact names rank poorly by meaning alone. Dense vectors are quantized to save memory and rescored.

A **cross-encoder reranker** (`ms-marco-MiniLM-L-6-v2`, run on the CPU with ONNX Runtime and
`Microsoft.ML.Tokenizers`) orders the search results more precisely. The app downloads the model on first start and
keeps it in a volume.

**SeaweedFS** stores map pictures through its S3 interface (`AWSSDK.S3`). Pictures are never in the database.
`SkiaSharp` decodes every upload and writes it again as WebP, without hidden data such as a photo's location.

**Book files** in `books/canonical/*.json` are the source of truth for entities and rule numbers. They can be
corrected by hand. The rule is that no number is guessed: a number the books do not give is named as unknown.

## The models

| Technology | What it does here and why |
| --- | --- |
| Ollama | Runs the models locally. No external API key is needed |
| `ministral-3-text:8b` | The default chat model, built by `Tools/ModelEval/chat-model`. It leaves out the vision part of the full model, which would not fit an 8 GB graphics card |
| `mxbai-embed-large` | Turns text into vectors for search (input is cut at 2000 characters) |
| `Microsoft.Extensions.AI`, `OllamaSharp` | One chat and embedding interface, with tool calls |
| Provider switch | `ChatModel:Provider` is `Ollama` (default) or `OpenAI`, which means any OpenAI-compatible server. Embeddings and ingestion stay on Ollama |

**MCP C# SDK** (`ModelContextProtocol`) provides the server at `/mcp`, so the protocol is not written by hand.
The chat is itself an MCP client of that server, so the chat and outside programs use the same tools.

## Sign-in

**Keycloak** is the only sign-in (OpenID Connect for the web, access tokens for MCP). It owns accounts and roles,
so the app stores no passwords. Personal MCP keys exist beside it.

## Book extractor

`Tools/BookExtractor` is a Python service (FastAPI, PyMuPDF, RapidOCR, ONNX Runtime) that turns rulebook PDFs into
text and records. It knows the column layout of the books, so multi-column pages come out in reading order. It uses
rules and no language model, because a small model cannot be trusted to produce data. It runs on the CPU. `PdfPig`
reads the PDF bookmarks inside the app.

## Other parts

| Technology | What it does here and why |
| --- | --- |
| ComfyUI | Draws maps with Z-Image-Turbo. It shares the graphics card with Ollama, so the app unloads the chat models first |
| SearXNG | Web search for the chat and MCP, only when asked, limited to configured sites |
| Mailpit | Catches the sign-in mail in development |
| FusionCache | Caches embeddings, book data, the library and news |
| Microsoft.Extensions.Http.Resilience | Time limits and retries for calls to other services |
| Markdig | Renders chat answers |
| Serilog | Structured logs, with masking of sensitive data |
| NJsonSchema | Generates the JSON schemas of the book files |
| git-crypt | Keeps configuration, secrets and book data encrypted in a public repository |
| OpenSpec | Proposals, designs and specs for changes, in `openspec/` |

## Observability

The app sends **OpenTelemetry** data to a collector. Metrics go to **Prometheus** and **Grafana**, traces to
**Tempo**. The app also has a `/metrics` endpoint guarded by the admin key. `OpenTelemetry:Enabled: false` turns
it off.

### Langfuse: reading what the chat did

A wrong chat answer has many possible causes: the wrong tool, a bad search, or the right page read wrongly.
**Langfuse** shows which one it was. It runs in the devinfra stack, so the data stays on your machine.

- **One trace per question.** It holds every model call, tool call, embedding and lookup the app made for that
  question, with times and token counts.
- **Links from the app.** Admins see a trace link under a chat answer and at each eval result. Nobody else sees them.
- **Eval runs.** Each question set is a dataset and each run is an experiment. Every graded case sends a `passed`
  score and an `outcome` score, so two models or two prompts can be compared case by case.
- **Privacy.** A trace names a user only by an internal number. Questions, answers and tool results are recorded only
  when `OpenTelemetry:AiSensitiveData` is on; it is off by default. A pasted story and the conversation read for a
  level-up are never recorded.
- **Clean-up.** A daily job deletes traces older than 30 days (`Langfuse:RetentionDays`).
- **From Claude Code.** `.mcp.json` has a `langfuse` server, so Claude Code can read traces and scores while a
  problem is being looked at.

Langfuse is optional: `Langfuse:Enabled: false` switches off its API use, and the chat works without it.

## Testing

| Tool | Use |
| --- | --- |
| xunit v3 on Microsoft.Testing.Platform | The test runner |
| AwesomeAssertions, NSubstitute | Assertions and fakes |
| Testcontainers (Postgres, Keycloak, Qdrant) | Real services, so row-level security is really tested. There is no SQLite |
| bUnit | Blazor components |
| Playwright with axe | Browser tests for sign-in and accessibility (WCAG A and AA), run by hand |
| `node --test` | The live update scripts |
| `Microsoft.Extensions.AI.Evaluation` and `Tools/ModelEval` | Chat answer quality |
| markdownlint | These documents |

## Containers

"This repo" means `docker-compose.yml` (development) and `docker-compose.prod.yml` (production). "devinfra" is a
shared Docker stack on the `devinfra` network, kept outside this repository. Only the services this app uses are
listed.

| Name | Image | What it does for the app | From | Needed |
| --- | --- | --- | --- | --- |
| `app` | built from `Dockerfile` | UI, API and MCP server | This repo | Yes |
| `book-extractor` | built from `Tools/BookExtractor` | Reads book PDFs | This repo | Yes (started with the app; used when adding books) |
| `proxy` | `traefik` | `*.pcc.localhost` addresses and Keycloak's port 8180 | devinfra | Yes |
| `postgres` | built on `postgres` | Database of the app, Keycloak and Langfuse | devinfra | Yes |
| `postgres-ext-init` | `postgres` | Adds database extensions, then exits | devinfra | Yes |
| `dnd-app-role-init` | `postgres` | Creates the `dnd_app` login, then exits | devinfra | Yes |
| `qdrant` | `qdrant/qdrant` | Search index | devinfra | Yes |
| `ollama` | `ollama/ollama` | Chat and embedding models, on the GPU | devinfra | Yes |
| `keycloak`, `keycloak-db-init` | `keycloak/keycloak`, `postgres` | Sign-in | devinfra | Yes |
| `mailpit` | `axllent/mailpit` | Account mail | devinfra | For new accounts in development |
| `seaweedfs`, `seaweedfs-init` | `chrislusf/seaweedfs` | Map pictures; also Langfuse events | devinfra | Optional (maps) |
| `comfyui`, `comfyui-models` | built by devinfra | Draws maps | devinfra, `image` group | Optional |
| `searxng` | `searxng/searxng` | Web search | devinfra | Optional |
| `otel-collector` | `otel/opentelemetry-collector-contrib` | Receives traces and metrics | devinfra, `obs` or `llmtrace` | Optional |
| `prometheus`, `grafana`, `tempo` | `prom/prometheus`, `grafana/grafana`, `grafana/tempo` | Metrics, dashboards, traces | devinfra, `obs` | Optional |
| `langfuse-web`, `langfuse-worker`, `langfuse-db-init` | `langfuse/langfuse`, `langfuse/langfuse-worker`, `postgres` | Chat traces and eval scores | devinfra, `llmtrace` | Optional |
| `clickhouse`, `redis` | `clickhouse/clickhouse-server`, `redis` | Storage and queue of Langfuse | devinfra | With Langfuse |
| `pgadmin` | `dpage/pgadmin4` | Browse the database | devinfra, `tools` | Optional |
| `postgres-mcp` | `crystaldba/postgres-mcp` | Database queries for Claude Code | devinfra, `tools` | Optional |

The app also mounts an external Docker volume, `shared_onnx_models`, for the reranker model in development.
