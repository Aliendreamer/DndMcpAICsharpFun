# Design

## Context

- `.mcp.json` is committed and already holds the `postgres` server.
- The self-hosted Langfuse MCP server (`/api/public/mcp`, server version 0.4.0-unstable) is stateless streamable HTTP
  with project Basic auth (public key : secret key). It offers about 110 tools.
- Under Langfuse v4 `events_only`:
  - Works: `listScores` (its `traceId` filter takes an array), `listObservations`, `getObservation`, `getDataset`,
    `listDatasetItems` and `listExperiments` (which needs `fromStartTime`).
  - Refused: `listDatasetRuns` and `getDatasetRun` ("use the experiments tools").
- The project keys live in `~/projects/scriptsRepo/docker/config.conf` (`LANGFUSE_PUBLIC_KEY` / `LANGFUSE_SECRET_KEY`)
  and in this repo's git-ignored `.env`.

## Goals / Non-Goals

**Goals:** a session in this repo gets `mcp__langfuse__*` tools when the env var is set, with no secret in any committed
file. Reads don't prompt; writes do.

**Non-Goals:**

- Langfuse docs MCP.
- An org-level key.
- Making dataset runs visible as experiments.
- Any change to the `langfuse` skill's upstream text (`SKILL.md`).

## Decisions

- **Committed `.mcp.json` + a `headersHelper` that reads devinfra `config.conf` (owner, 2026-12-20).** The owner
  first picked an env var expanded in a static header (option 1), then chose to skip the shell line: "just read it from
  the scripts repo, it is development; prod comes later". Claude Code runs the helper on each connect (10 s timeout,
  only after the project trust dialog) and uses its stdout JSON as headers. It picks each key by name, so key order
  in the file doesn't matter.
  - Considered: `${LANGFUSE_MCP_AUTH}` from `~/.zshrc` (an extra manual step), `claude mcp add --scope local` (not
    reproducible from the repo).
- **Permission allow-list by tool-name prefix:**
  - Allowed: `mcp__langfuse__list*`, `get*`, `query*`, `render*`, `load*`.
  - Not allowed (still prompt): create, update, upsert, batch, delete, attach, detach, set, run, test, convert, save,
    add and submit tools.
  - Claude Code supports `mcp__<server>__<prefix>*` allow rules (code.claude.com/docs/en/permissions.md). The diff is
    shown to the owner before editing.
- **model-eval:** prefer `listScores` with `traceId: [..]` and `listObservations` for the eval check, and keep the
  app-log POST-code check for when the MCP isn't connected.

## Risks / Trade-offs

- [`config.conf` missing or moved → empty keys → `langfuse` fails auth] → Visible in `/mcp`; other servers unaffected.
  The path is dev-only by the owner's choice; prod needs its own key handling.
- [Server is "unstable" and tool names may change] → The skill and model-eval tell sessions to discover tools at the
  start; the prefix allow-list survives renames within the same verbs.
- [Key rotation in devinfra] → The helper re-reads `config.conf` on every connect.

## Migration Plan

Additive. Roll back by removing the `langfuse` entry and the allow rules.
