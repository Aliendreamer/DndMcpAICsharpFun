# Cold-model timeouts (LLM extraction path REMOVED 2026-12-13)

The LLM entity-extraction path (`extract-entities`, `OllamaEntityExtractionClient`, `ExtractionRetryPolicy`) was removed on 2026-12-13 (openspec change `remove-legacy-llm-extraction`). Entity extraction is programmatic now (`Features/Ingestion/Programmatic/`); there is no `extract-entities` route and no per-candidate LLM call.

**Lesson that still applies (chat, not extraction):** a local 8B model that is NOT loaded (`ollama ps` empty; Ollama unloads after its keep_alive, ~5 min idle) pays a cold load (~10-30s into VRAM) plus the first generation. Any HTTP client in front of it with the .NET default 100s timeout can cancel that first call. The chat client uses `Ollama:ChatTimeoutSeconds` (default 600) for this reason. Pre-warm with `docker exec personalcommandcenter-ollama-1 ollama run <model> "say ok"` (the ollama container has no curl/wget) and confirm `ollama ps` shows 100% GPU before a timed run (eval, chat check).

See [[companion_roadmap]].
