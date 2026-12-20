> **Revision (owner, 2026-12-20):** the env var / `~/.zshrc` steps below were replaced by a `headersHelper` in
> `.mcp.json` that reads `config.conf` directly. Steps that mention `LANGFUSE_MCP_AUTH` are superseded.

# Langfuse MCP for Claude Code Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Claude Code sessions in this repo get the self-hosted Langfuse MCP tools (`mcp__langfuse__*`) with no key in
any committed file; reads run without a prompt, writes prompt.

**Architecture:** A committed `.mcp.json` HTTP entry whose `headersHelper` builds the Basic-auth header from devinfra
`config.conf` on each connect (owner revision 2026-12-20: no shell env var). Permission prefix rules allow read verbs
only. Docs and two skills explain it.

**Tech Stack:** Claude Code `.mcp.json` / `settings.json`, Langfuse MCP server (`/api/public/mcp`, v0.4.0-unstable),
markdownlint via pnpm.

**Spec:** `openspec/changes/langfuse-mcp-claude-code/design.md` (and `proposal.md`; `skip_specs: true`).

## Global Constraints

- MCP URL exactly `http://langfuse.pcc.localhost/api/public/mcp`; server name exactly `langfuse`.
- Auth comes from a `headersHelper` reading `~/projects/scriptsRepo/docker/config.conf`; no `pk-lf-`/`sk-lf-` value in any tracked file.
- Never print a key or the full header into the transcript; verify by prefix only.
- `.claude/settings.json` is write-protected in the sandbox and needs the owner's approval of the exact diff before the
  edit (memory: edit settings directly, ask first; do not use the update-config skill).
- Markdown edits to `CLAUDE.md` must pass `pnpm lint:md` with `0 error(s)`.
- Claude Code docs (code.claude.com/docs/en/permissions.md): allow rules `mcp__<server>__<prefix>*` are supported;
  unanchored `mcp__*` approves nothing. Unset `${VAR}` in `.mcp.json` is sent literally (server fails auth, others fine).
- Commit straight to `main`; end commit messages with the Co-Authored-By line.

## Review Focus

- Env var unset when Claude starts → only `langfuse` fails; `claude mcp list` shows a missing-variable warning. Pinned
  by the CLAUDE.md line telling how to set it (Task 2) and the live check (Task 3).
- A write tool whose name starts with an allowed verb (e.g. a future `getAndDelete…`) → still prompts only if not
  matched; the allow list uses read verbs only (`list`, `get`, `query`, `render`, `load`), checked in Task 1.
- `config.conf` order of keys changes (secret before public) → the derived header is wrong; the shell line selects each
  key by name, not by order (Task 1).
- `.mcp.json` becomes invalid JSON → every project MCP server is lost; Task 1 parses it.
- Run-91 traces deleted by the 30-day cleanup before the live check → use any trace id from the latest `EvalCaseResults`
  (Task 3).

---

### Task 1: Wire the server and permissions

**Files:**

- Modify: `.mcp.json` (add `langfuse` beside `postgres`)
- Modify: `.claude/settings.json` (`permissions.allow`, after owner approval)

**Interfaces:**

- Produces: MCP server name `langfuse` (tools appear as `mcp__langfuse__<tool>`); env var `LANGFUSE_MCP_AUTH`.

- [ ] **Step 1: Add the server to `.mcp.json`**

```json
"langfuse": {
  "type": "http",
  "url": "http://langfuse.pcc.localhost/api/public/mcp",
  "headers": { "Authorization": "Basic ${LANGFUSE_MCP_AUTH}" }
}
```

- [ ] **Step 2: Verify**

Run: `python3 -m json.tool .mcp.json >/dev/null && echo ok; git grep -n -E "pk-lf-[A-Za-z0-9]|sk-lf-[A-Za-z0-9]" || echo "no keys"`
Expected: `ok` and `no keys`.

- [ ] **Step 3: Give the owner the shell line (order-independent)**

```bash
export LANGFUSE_MCP_AUTH=$(c=~/projects/scriptsRepo/docker/config.conf; printf '%s:%s' "$(sed -n 's/^LANGFUSE_PUBLIC_KEY=//p' $c)" "$(sed -n 's/^LANGFUSE_SECRET_KEY=//p' $c)" | base64 -w0)
```

Owner check in a new shell: `echo $LANGFUSE_MCP_AUTH | base64 -d | cut -c1-6` prints `pk-lf-`.

- [ ] **Step 4: Show the owner the settings diff, then edit after approval**

Add to `permissions.allow`: `mcp__langfuse__list*`, `mcp__langfuse__get*`, `mcp__langfuse__query*`,
`mcp__langfuse__render*`, `mcp__langfuse__load*`. Verify: `python3 -m json.tool .claude/settings.json >/dev/null`.
Check the current tool list has no write tool starting with those verbs (`getAndX`/`listAndX` style).

- [ ] **Step 5: Commit** `.mcp.json` (and `.claude/settings.json` if edited): `chore(mcp): Langfuse MCP server for Claude Code`.

### Task 2: Docs and skills

**Files:**

- Modify: `CLAUDE.md` (Observability section, after the Langfuse table row)
- Modify: `.claude/skills/langfuse/SOURCE.md`
- Modify: `.claude/skills/model-eval/SKILL.md` (section "In-app run (Admin ▸ Eval) and its Langfuse check")

**Interfaces:**

- Consumes: server name `langfuse`, env var `LANGFUSE_MCP_AUTH`, the shell line from Task 1 Step 3.

- [ ] **Step 1: CLAUDE.md** — one paragraph: Claude Code reads Langfuse through the `langfuse` server in `.mcp.json`;
  export `LANGFUSE_MCP_AUTH` (base64 `public:secret` from devinfra `config.conf`) before starting Claude; reads are
  allowed, writes prompt; v4 `events_only` refuses dataset-run tools (use `listExperiments`).
- [ ] **Step 2: SOURCE.md** — same wiring in 3–5 lines, plus works/refused list: works `listScores` (`traceId` array),
  `listObservations`, `getObservation`, `getDataset`, `listDatasetItems`, `listExperiments` (needs `fromStartTime`);
  refused `listDatasetRuns`, `getDatasetRun`.
- [ ] **Step 3: model-eval** — in the Langfuse check, make the MCP the first way (`listScores` with
  `traceId: ["<id>"]` shows `passed` and `outcome`; `listObservations` shows the trace's steps), and mark the curl /
  app-log POST-code check as the fallback when `langfuse` isn't connected.
- [ ] **Step 4: Lint** — `pnpm lint:md:fix && pnpm lint:md` → `0 error(s)`.
- [ ] **Step 5: Commit** the three files: `docs(langfuse): Langfuse MCP in CLAUDE.md and skills`.

### Task 3: Live check (after the owner restarts Claude with the env var)

- [ ] **Step 1:** `/mcp` (owner) or `claude mcp list` shows `langfuse` connected with no missing-variable warning.
- [ ] **Step 2:** call `mcp__langfuse__getHealth` → OK.
- [ ] **Step 3:** take a trace id from the latest run
  (`select "TraceId" from "EvalCaseResults" where "RunId"=(select max("Id") from "EvalRuns") limit 1` in DB `dnd` on
  `devinfra-postgres-1`), call `mcp__langfuse__listScores` with `traceId: [id]` → `passed` and `outcome` present, no
  permission prompt.
- [ ] **Step 4:** confirm a write tool would prompt (permission check only; cancel it — no data written).
- [ ] **Step 5:** tick `tasks.md`, commit.
