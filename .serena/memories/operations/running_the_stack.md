# Running the stack (live) and verifying ingestion/retrieval

`docker-compose.yml` builds and runs **only the app** (single host: API + MCP server + Blazor UI).
All infrastructure (Postgres, Qdrant, Ollama, SearXNG) is the EXTERNAL shared
**devinfra** stack (`~/projects/scriptsRepo/docker`, network `devinfra`). Bring that up first:
`devinfra up proxy postgres postgres-ext-init dnd-app-role-init qdrant ollama keycloak-db-init keycloak mailpit searxng`
(add `obs` for traces/metrics, `tools` for pgAdmin).

## Infra prerequisites

| Service | Container | Notes |
| --- | --- | --- |
| Postgres | `devinfra-postgres-1` | superuser `pcc`; app role **`dnd`** + database **`dnd`** |
| Qdrant | `devinfra-qdrant-1` | **not published to host** (internal network only) |
| Ollama | `devinfra-ollama-1` | needs `mxbai-embed-large` + the chat model (qwen3:8b is only an alternative; the LLM extraction that once needed it was removed 2026-12-13) |
| MinerU | (being removed from devinfra) | not required; "Ingest blocks" needs roadmap 16 |
| SearXNG | `devinfra-searxng-1` | web search |

Checks:

```bash
docker network ls | grep devinfra
docker exec devinfra-postgres-1 psql -U pcc -tAc \
  "SELECT rolname FROM pg_roles WHERE rolname='dnd'; SELECT datname FROM pg_database WHERE datname='dnd';"
docker exec devinfra-ollama-1 ollama list | grep -E "mxbai|qwen3"
```

## Run the app (2026-07-24 — keys now live in git-crypt appsettings, NOT env)

`Admin__ApiKey` / `Mcp__ApiKey` / `McpClient__ApiKey` come from the **git-crypt `Config/appsettings.{env}.json`**
(dev = `appsettings.Development.json`), NOT from env. Both `docker-compose.yml` (dev) and
`docker-compose.prod.yml` DELIBERATELY do **no env injection** of these keys (their comments say so) —
injecting an UNSET `${ADMIN_API_KEY}` would override the appsettings value to an empty string and crash
startup on `WebApplicationExtensions.ValidateStartupConfiguration` ("Admin:ApiKey must be configured").

**Correct local run — plain, explicit dev file, NO key env vars:**

```bash
docker compose -f docker-compose.yml up -d --build app
```

- **Do NOT** pass `ADMIN_API_KEY=...` / `MCP_API_KEY=...` on the command line — that's the retired
  deployment-hardening approach; it either injects a FAKE key (a bogus `Admin__ApiKey=devXXXdev` ends up
  baked in the container env, overriding the real appsettings key) or, when unset, nullifies it → crash.
  Verify the container is clean: `docker inspect dndmcpaicsharpfun-app-1 --format '{{range .Config.Env}}{{println .}}{{end}}' | grep -i admin__apikey` should return NOTHING (key comes from appsettings).
- **Always use `-f docker-compose.yml`** for local dev. A bare `docker compose ...` (no `-f`) was observed
  to emit `warning: ADMIN_API_KEY variable is not set. Defaulting to a blank string` and crash the app on
  startup — the explicit `-f docker-compose.yml` build+recreate came up healthy from appsettings. (Root
  mechanism of the phantom `${ADMIN_API_KEY}` interpolation on the bare command was never fully pinned;
  the reliable workaround is the explicit `-f`.)
- `--build` recreates the container so code changes take effect (image otherwise lags `main`). Startup
  applies EF migrations to `dnd` + seeds a `test` user (login `test`/`test`). App = `http://localhost:5101`;
  `/health` -> `Healthy`. **A container recreate DROPS the auth cookie — re-login in the browser after every rebuild.**
- **Driving the chat with Playwright (2026-12-02):** the chat is at `/` (not `/chat`). The dev login form comes
  pre-filled with `test`/`test`; just click "Sign In". Right after load, `fill` + Enter did not send (the Blazor
  circuit was not ready), so type into the "Ask about D&D rules…" box and click **Send**. The first answer after a
  rebuild can take 2–4 min while the model loads. Source chips: `.source-chip`; reader panel: `.with-reader`.
- To hit ADMIN routes (`X-Admin-Api-Key` header) you need the real key from `appsettings.Development.json`,
  which is git-crypt-masked in the sandbox — read it via a `docker exec` into the running container's config
  or from the decrypted working copy outside the sandbox; do NOT invent one.
- All `docker`/`curl localhost:5101` commands need the agent sandbox DISABLED (docker socket + network).

## GOTCHA — non-root container + bind-mount ownership (broke canonical writes 2026-07-03; `extract-entities` below is the removed LLM route, the ownership lesson still holds for canonical writers)

The container runs **non-root as `app` (uid 1654)** (COR-12 hardening). The `./books` and `./data`
bind-mounts keep their HOST ownership at runtime (the Dockerfile's `chown /books` is overlaid by the
mount), so if the host dirs aren't owned/writable by uid 1654, any FILE write fails —
`extract-entities` died at the 100-candidate checkpoint with `Access to the path
'/books/canonical/mm14.progress.json.tmp'`. Fix (host-side; a throwaway ROOT container avoids needing
host sudo):

```bash
docker run --rm -v "$(pwd)/books:/books" alpine sh -c 'chown -R 1654:1654 /books && chmod -R u+rwX /books'
```

After this, `books/` on the host is owned by uid 1654 → to edit canonical files from the host, `docker cp`
or chown back. **This is a real gap in the deployment-infra change** — the compose/entrypoint should
ensure the bind-mounts are app-writable (or document the chown). Block ingestion did NOT hit this (writes
to Postgres/Qdrant, not files); only file-writing paths (extract-entities, canonical writers) do.

## Verify ingestion + retrieval

`ingest-blocks` is FAST (cached MinerU conversion + GPU embed, ~minutes). The old `extract-entities`
LLM path (~hours) was removed 2026-12-13; entities now come from programmatic extraction. For BM25/retrieval
checks, use blocks.

```bash
AK=<generated ADMIN_API_KEY>
curl -s -H "X-Admin-Api-Key: $AK" http://localhost:5101/admin/books      # status 4=JsonIngested, 1=Processing
curl -s -X POST -H "X-Admin-Api-Key: $AK" http://localhost:5101/admin/books/2/ingest-blocks  # 202; also updates Bm25*Stats
docker exec devinfra-postgres-1 psql -U pcc -d dnd -tAc \
  'SELECT count(*) FROM "Bm25TermStats"; SELECT "DocumentCount" FROM "Bm25CorpusStats" WHERE "Id"=1;'  # PHB ~10965 terms / 5243 docs
curl -s 'http://localhost:5101/retrieval/search?q=fireball&topK=3'        # varied scores = hybrid working
```

Monster recall (mm-monster-recall change): `GET /admin/books/{id}/monster-recall` diffs canonical monsters
vs the 5etools roster (source-filtered) → {present,missing,extra,grounded,backfilled};
`POST /admin/books/{id}/backfill-monsters` gap-fills the residual from 5etools. Same pattern as
`backfill-spells`.

Notes: the book `error` field can be STALE from a prior run until the current run finishes — trust
`status` + `docker logs dndmcpaicsharpfun-app-1 --since 3m`. Qdrant is not host-published; inspect via
the app's `/retrieval/*` endpoints, or publish `127.0.0.1:6333:6333` on the qdrant service.

## BM25 corpus consistency

Sparse vectors are baked into Qdrant at ingest time using the corpus-global stats AS THEY ARE THEN. The
stats grow as books are added, so for full consistency re-ingest ALL books, then re-ingest earlier ones
once more after the last lands. `POST /admin/retrieval/bm25/rebuild-stats` recomputes the global
aggregates from the per-book contribution rows (recovery net; does NOT re-vectorize Qdrant). As of
2026-07-02 only PHB (id=2) + MM (id=1) blocks ingested; DMG pending.

Related: `mem:project_companion_roadmap` (audit remediation Item 7), `mem:extraction/mm_recall_root_cause`,
the dev-flow skill (the EnableRetryOnFailure transaction gotcha caught during the live run).
