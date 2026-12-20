# Tasks

## 1. Wire the server

- [ ] 1.1 Add the `langfuse` HTTP server to `.mcp.json` with `"Authorization": "Basic ${LANGFUSE_MCP_AUTH}"`; verify the
  JSON parses (`python3 -m json.tool .mcp.json`) and `git grep -n "pk-lf-\|sk-lf-"` finds no key in tracked files
- [ ] 1.2 Give the owner the `~/.zshrc` line; verify in a new shell that `echo $LANGFUSE_MCP_AUTH | base64 -d` starts
  with `pk-lf-` (owner runs it; nothing is printed into the transcript beyond that prefix check)

## 2. Permissions

- [ ] 2.1 Check Claude Code's permission rule syntax for MCP tool prefixes, show the owner the exact
  `.claude/settings.json` diff, and edit it only after approval; verify the file parses

## 3. Docs and skills

- [ ] 3.1 CLAUDE.md Observability: one line on the Langfuse MCP (`.mcp.json` entry, `LANGFUSE_MCP_AUTH`, restart);
  verify `pnpm lint:md` reports 0 errors
- [ ] 3.2 `.claude/skills/langfuse/SOURCE.md`: how the MCP is wired here and which reads v4 `events_only` refuses;
  verify by reading it back
- [ ] 3.3 `model-eval` skill: Langfuse check uses `listScores` (`traceId` array) / `listObservations` first, app-log
  POST codes as the fallback; verify by reading it back

## 4. Live check

- [ ] 4.1 After the owner restarts Claude: `/mcp` shows `langfuse` connected; `getHealth` succeeds; `listScores` for a
  run-91 trace returns `passed` and `outcome`; a read tool runs without a prompt and a write tool asks

## Workflow follow-up

- Commit, `openspec archive langfuse-mcp-claude-code -y`, skill-optimizer, refresh the roadmap (38 done; add the
  dataset-runs-as-experiments item).
