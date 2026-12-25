# Gotchas that look like failures (or hide one)

Running the stack: `mem:operations/running_the_stack`. Eval and Langfuse: `model-eval` skill.

## Sandbox

- GPU checks fail inside the sandbox (`nvidia-smi` "GPU access blocked", `/dev/dxg` missing) though the GPU works: run `nvidia-smi` and `docker exec devinfra-ollama-1 ollama ps` outside it before concluding anything. The dxgkrnl `-22` dmesg line and the WSL driver version split are normal.
- `dotnet build`/`test` have failed in the sandbox on git-crypt `Config/` files it may not read; rerun outside. Testcontainers need the Docker socket anyway.
- `openspec archive` prints a long `edge.openspec.dev` telemetry stack trace (blocked network) but works: check `openspec/changes/archive/` and `openspec/specs/`.
- `git status` in the sandbox can show `Config/*` files as modified or deleted: a mask. Never stage, commit or stash them.

## Build and code tools

- The language server reports false CS0246/CS1061 errors on test files (it misses global usings). Trust only `dotnet build`/`test`.
- Serena `replace_content` in regex mode has written a literal `\n` into `.cs` files: use literal mode. `replace_symbol_body` on a test can drop `[Fact]`/`[Theory]` (xUnit1013 then fails the build): look after editing tests.
- A primary-constructor parameter that only a later task uses fails with CS9113: add it in the task that first uses it.
- `docker build` NuGet restore can time out over the bridge network (60 s idle on large packages): `DOCKER_BUILDKIT=1 docker build --network=host -t dndmcpaicsharpfun-app .`, then `docker compose up -d --no-build app`.

## Running app and data

- The app image can lag `main`: a host `dotnet build` does not change the container. Old behaviour live = rebuild (`docker compose -f docker-compose.yml up -d --build app`). `Config/` is mounted, so a setting needs only a restart.
- `IngestionRecords.Status` can stay orphaned (e.g. `EntitiesExtracting` after a restart): set it back to `JsonIngested` with SQL and trigger again.
- Canonical files belong to uid 1654; how to write them is in the `book-ingestion` skill.
- The app exits at startup if Qdrant is down (`QdrantCollectionInitializer` retries, then throws); Ollama down only degrades `/ready`.
- Qdrant payload keys are snake_case (`data_source`, `source_book`, `fields_json`, `canonical_text`; the entity id string is `id`, the point id is a GUID). A filter on `dataSource` silently matches nothing. Qdrant is not published to the host: reach it from inside the app container.
- The devinfra Qdrant is shared with another project of the owner: check that project's client before upgrading the server (1.20.4 on 2026-12-25).
- The postgres MCP server points at another database: the app's tables are in `dnd` on `devinfra-postgres-1` (`docker exec ... psql`). That is a test database (2026-12-25).
- A git-ignored `docker-compose.override.yml` that injects `Admin__ApiKey` with an unset variable blanks the key and the app restart-loops with "Admin:ApiKey must be configured": look for such a file first.
