# Proposal

## Why

Langfuse now holds a trace, scores and a dataset entry for every chat and eval question (roadmap 15), but a Claude Code
session can't read them: the browser isn't signed in, and the v4 public REST API refuses trace and score reads in
`events_only` mode. Langfuse's own MCP server answers those reads (`listScores` returned run 91's scores when REST
refused them), so wiring it into Claude Code lets a session check eval results and debug a chat answer directly
(roadmap 38).

## What Changes

- `.mcp.json` (committed) gains an HTTP MCP server `langfuse` at `http://langfuse.pcc.localhost/api/public/mcp`. Its
  `Authorization: Basic ${LANGFUSE_MCP_AUTH}` header is expanded from the environment, so no key is committed.
- The owner adds one `~/.zshrc` line that builds `LANGFUSE_MCP_AUTH` from devinfra's `docker/config.conf`, which stays
  the only place the keys are written down.
- `.claude/settings.json` lets the Langfuse MCP's read tools run without a prompt. Write and delete tools still prompt.
- Docs: a CLAUDE.md Observability line, a wiring note in the `langfuse` skill's `SOURCE.md`, and the `model-eval` skill
  checks eval scores through the MCP first, with the app-log check as the fallback.

## Capabilities

### New Capabilities

None. This is developer tooling and docs (`skip_specs: true`).

### Modified Capabilities

None.

## Impact

- Files: `.mcp.json`, `.claude/settings.json`, `CLAUDE.md`, `.claude/skills/langfuse/SOURCE.md`,
  `.claude/skills/model-eval/SKILL.md`.
- No app code, HTTP endpoints, packages or migrations change.
- Needs devinfra `obs` + `llmtrace` running, and a Claude Code restart after the env var is set.
- Out of scope: the app's eval dataset runs don't show up as v4 experiments (`listExperiments` is empty for
  2026-12-20). That is an app change for a separate roadmap item.
