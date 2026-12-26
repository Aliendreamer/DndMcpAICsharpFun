# Setup and operation

How to run the app and work on it. The overview is in the [README](../README.md), the containers in
[TECHNOLOGY.md](../TECHNOLOGY.md#containers).

## Prerequisites

| Tool | Version | Purpose |
| --- | --- | --- |
| [Docker](https://docs.docker.com/get-docker/) | 27+ | Containers |
| [docker compose](https://docs.docker.com/compose/) | v2 | Runs the stack |
| [git](https://git-scm.com/) | any | Version control |
| [git-crypt](https://github.com/AGWA/git-crypt) | any | Decrypts the encrypted files |
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/11.0) | 11.0 | Development and tests |
| [Node.js](https://nodejs.org/) | 24+ | OpenSpec, markdownlint, script tests |

The devinfra stack reserves an NVIDIA GPU for Ollama. To run it on the CPU, remove the GPU setting from that
service.

## 1. Unlock the encrypted files

```bash
git-crypt unlock
```

This decrypts `Config/`, `books/`, `5etools/` and `.claude/`. Every setting and secret is in
`Config/appsettings.json` and `Config/appsettings.{Development,Production}.json`. There is no `.env`. The compose
files mount `./Config` read-only, so a change needs a restart, not a rebuild. `Mcp:ApiKey` and `McpClient:ApiKey`
must be equal, or the app does not start.

## 2. Start the shared services

In the devinfra stack:

```bash
devinfra up proxy postgres postgres-ext-init dnd-app-role-init seaweedfs seaweedfs-init \
  qdrant ollama keycloak-db-init keycloak mailpit searxng
```

Add `obs` for traces and metrics, `llmtrace` for Langfuse, `image` for drawn maps and `tools` for pgAdmin.
The shared Postgres needs a `dnd` role. On a new stack, run `devinfra up dnd-app-role-init` again after the app has
started once, because that first start creates the `dnd` database.

Create the shared model volume once. The development compose file does not create it:

```bash
docker volume create shared_onnx_models
```

## 3. Keycloak sign-in

The realm `Dnd` is imported on Keycloak's first start from `keycloak/Dnd-realm.json` in the devinfra folder. Its
public address is `http://localhost:8180/realms/Dnd`; the admin console is at `http://keycloak.pcc.localhost`.
In Docker the app reaches Keycloak through `Keycloak:BackchannelUrl`. An account has a username and an email.

1. Set `Keycloak:ClientSecret` in `Config/appsettings.Development.json` to the secret of the realm's `dnd-web`
   client. An empty value stops the app.
2. Create the first admin in the Keycloak console: realm `Dnd`, realm role `dnd-admin`, given directly and not
   through a group. After that, manage accounts in the app under **Admin > Users**.

Anyone who reaches the sign-in page can create an account. The email must be confirmed first (in development the
mail is at `http://mailpit.pcc.localhost`), a password needs at least 10 characters, and a new account has no admin
rights.

On a realm imported before these features, run `keycloak/apply-dnd-realm.sh` in the devinfra folder once. It is safe
to run again. If the Keycloak volume already holds the `Dnd` realm, the import skips it, so set the realm's
`frontendUrl` to `http://localhost:8180` by hand.

## 4. Models

Once, in the shared Ollama:

```bash
docker exec devinfra-ollama-1 ollama pull mxbai-embed-large
Tools/ModelEval/chat-model/create-ministral-3-text.sh
```

The second command downloads about 5 GB and builds `ministral-3-text:8b`. The chat model is set by
`Ollama:ChatModel`; `qwen3:8b` works too. To use an OpenAI-compatible server for the chat, set
`ChatModel:Provider` to `OpenAI` with `ChatModel:BaseUrl`, `Model` and `ApiKey`.

## 5. Start the app

```bash
./start.sh Development   # docker-compose.yml, books in ./books
./start.sh Production    # docker-compose.prod.yml, books in the volume books_data
```

Both run in the background on the same port, so only one runs at a time. The app is at `http://localhost:5101`
and `http://dnd.pcc.localhost` (MCP stays on `localhost:5101`). The first build takes a few minutes. For the
commands below, add `-f docker-compose.prod.yml` after `docker compose` in production.

```bash
docker compose logs -f app
docker compose logs -f book-extractor    # watch a book being read
docker compose down
```

The bottom of every page shows the version (`Version` in `Directory.Build.props`) and the commit of the image.
`start.sh` passes the commit; a plain `docker compose up --build` shows only the number unless `GIT_REV` is set.

`/health` says the process is alive and `/ready` says its dependencies answer.

For development without Docker the usual `dotnet build`, `run`, `watch run` and `test` apply.

## Web search sites

The chat searches the web only when asked. It asks SearXNG once per site in `SearXNG:AllowedDomains` and merges
the results by rank. Nothing from those pages is stored. Entries are trimmed, lower-cased and stripped of `www.`,
scheme and path. An empty list runs one search without a site limit.

```json
"AllowedDomains": ["rpgbot.net", "dndbeyond.com"]
```

The environment form `SearXNG__AllowedDomains__0=rpgbot.net` works too.

## Maps

Uploading maps needs SeaweedFS; the settings are in the `MapGeneration` section. Without it the rest of the app
works and the map pages say maps are not available. Drawing maps also needs `devinfra up image` and
`MapGeneration:BaseUrl`. A drawing usually takes about a minute and the chat waits meanwhile. The bucket
`dnd-maps` belongs to one database only, because the app removes pictures that no row names.

## Observability

The services are in devinfra, not in this repository. Traefik shows them at these addresses:

| Service | Address | Use |
| --- | --- | --- |
| Grafana | <http://grafana.pcc.localhost> | Dashboards, including .NET, Qdrant and Ollama |
| Prometheus | <http://prometheus.pcc.localhost> | Metrics, scraped through the collector |
| pgAdmin | <http://pgadmin.pcc.localhost> | Browse the Postgres tables |
| Qdrant | <http://qdrant.pcc.localhost/dashboard> | Browse the collections |
| Langfuse | <http://langfuse.pcc.localhost> | One trace per chat and eval question, kept 30 days |

`/metrics` needs the header `X-Admin-Api-Key`. The Grafana admin password is `GRAFANA_ADMIN_PASSWORD` in the
devinfra configuration; see that folder's README.

## Chat-quality eval

**Admin > Eval** (`/admin/eval`, admins only; `/quality` leads there) shows the history and starts or cancels runs.
A run uses one try per question and the configured chat model, one run at a time, and needs the GPU. Results are
in Postgres. Old JSON reports are imported at first start and on demand with **Import reports**. The console tool
`Tools/ModelEval` shares the runner.

## Claude Code setup

The project is developed with [Claude Code](https://claude.ai/code).

Install the Claude Code CLI. Then install OpenSpec, which manages `openspec/`:

```bash
npm install -g @fission-ai/openspec
```

Add the plugin marketplace to `~/.claude/settings.json`:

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

Install these plugins once for your user:

```text
/plugin install superpowers@claude-plugins-official
/plugin install serena@claude-plugins-official
```

Install these inside the repository:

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

Install the C# language server that `csharp-lsp` needs:

```bash
dotnet tool install --global csharp-ls
csharp-ls --version
```

Claude Code then gives diagnostics and go-to-definition for `.cs` files. `CLAUDE.md` holds the project rules.

## Documentation

[docs/api](api/README.md) describes every public type. It is generated from the comments in the code, so do not
edit it. Change the comment, then run this and commit `docs/api`:

```bash
Tools/ApiDocs/generate.sh   # about a minute
```

A comment that names a type that no longer exists stops the script and leaves the pages as they were.
Larger decisions are in [docs/adr](adr/README.md).

The help page in the app (`/help`) is one Razor file per part in `CompanionUI/Pages/Help/`. Change it in the same
commit as the feature.

Markdown files must pass `pnpm lint:md` with no errors (`pnpm install` once).
