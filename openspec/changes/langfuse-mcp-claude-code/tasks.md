# Tasks

## 1. Wire the server

- [x] 1.1 Add the `langfuse` HTTP server to `.mcp.json` with a `headersHelper` that reads devinfra `config.conf`;
  verify the JSON parses, `git grep -n "pk-lf-\|sk-lf-"` finds no key in tracked files, and the helper's header gets
  200 from `getHealth` (only the `Basic`/`pk-lf-` prefixes printed)

## 2. Permissions

- [x] 2.1 Check Claude Code's permission rule syntax for MCP tool prefixes, show the owner the exact
  `.claude/settings.json` diff, and edit it only after approval; verify the file parses

## 3. Docs and skills

- [x] 3.1 CLAUDE.md Observability: one line on the Langfuse MCP (`.mcp.json` entry, `headersHelper` reading `config.conf`, trust dialog);
  verify `pnpm lint:md` reports 0 errors
- [x] 3.2 `.claude/skills/langfuse/SOURCE.md`: how the MCP is wired here and which reads v4 `events_only` refuses;
  verify by reading it back
- [x] 3.3 `model-eval` skill: Langfuse check uses `listScores` (`traceId` array) / `listObservations` first, app-log
  POST codes as the fallback; verify by reading it back

## 4. Live check

- [ ] 4.1 After the owner restarts Claude: `/mcp` shows `langfuse` connected; `getHealth` succeeds; `listScores` for a
  run-91 trace returns `passed` and `outcome`; a read tool runs without a prompt and a write tool asks

## Workflow follow-up

- Commit, `openspec archive langfuse-mcp-claude-code -y`, skill-optimizer, refresh the roadmap (38 done; add the
  dataset-runs-as-experiments item).
