# Live-validating the web authority referee (T3) — HISTORICAL (LLM extraction REMOVED 2026-12-13)

The web authority referee only ran inside the LLM extraction orchestrator (`EntityExtractionOrchestrator`, keyless no-match residual). That orchestrator and the `extract-entities` route were removed on 2026-12-13 (openspec change `remove-legacy-llm-extraction`), so the step-by-step live procedure (override compose, keyless bookmarked PDF copies, per-100 checkpoint monitoring, `EntitiesExtracted` terminal status) no longer applies and was dropped. Those statuses no longer exist either.

## Lessons that still apply
- SearXNG is an aggregator we host; its upstream engines (wikidata/DDG) return `403 suspended` under rapid load, so rapid query bursts get fewer results and bias any verifier toward "not found". Throttle or retry when calling `search_web`-style paths in bulk.
- `AuthoritativeDomains` was tuned from a live probe: 5e.tools / 5esrd.com / fandom appear; dndbeyond / roll20 are bot-blocked.
- Name-variant mismatch (plural "Tortles" vs index "Tortle") causes false misses; normalise/singularise before matching.
- A git-crypt'd `Config/appsettings*.json` key is masked in the sandbox; inject `Admin__ApiKey` through env (compose override) when driving admin routes, then remove the override and recreate the app.

Related: `mem:operations/running_the_stack`, `mem:companion_roadmap`.
