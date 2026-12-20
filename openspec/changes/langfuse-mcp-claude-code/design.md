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

- **Committed `.mcp.json` + `${LANGFUSE_MCP_AUTH}` expansion (owner's pick, option 1).**
  - Considered: `claude mcp add --scope local`, which keeps the header in `~/.claude.json` but isn't reproducible from
    the repo.
  - Considered: a stdio wrapper script that reads `config.conf`, an extra moving part.
- **The env var holds the base64 `public:secret` pair**, not the two keys, because the header needs that exact value.
  The shell line picks each key by name from `config.conf` (order-independent); see plan.md Task 1 Step 3.
- **Permission allow-list by tool-name prefix:**
  - Allowed: `mcp__langfuse__list*`, `get*`, `query*`, `render*`, `load*`.
  - Not allowed (still prompt): create, update, upsert, batch, delete, attach, detach, set, run, test, convert, save,
    add and submit tools.
  - Claude Code supports `mcp__<server>__<prefix>*` allow rules (code.claude.com/docs/en/permissions.md). The diff is
    shown to the owner before editing.
- **model-eval:** prefer `listScores` with `traceId: [..]` and `listObservations` for the eval check, and keep the
  app-log POST-code check for when the MCP isn't connected.

## Risks / Trade-offs

- [Env var missing at Claude start → `langfuse` server fails to connect] → The CLAUDE.md line says how to set it; the
  failure is visible in `/mcp`, and other servers are unaffected.
- [Server is "unstable" and tool names may change] → The skill and model-eval tell sessions to discover tools at the
  start; the prefix allow-list survives renames within the same verbs.
- [Key rotation in devinfra] → The shell line re-reads `config.conf` on every new shell; restart Claude.

## Migration Plan

Additive. Roll back by removing the `langfuse` entry and the allow rules.
