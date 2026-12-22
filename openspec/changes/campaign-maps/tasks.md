# Tasks

## 1. Storage

- [ ] 1.1 devinfra: SeaweedFS in profiles `dnd` and `llmtrace`, a `dnd-maps` bucket, a key that reaches only that bucket, README and `test-profiles.sh`.
  Verify: `devinfra up dnd` starts it without Langfuse; Langfuse still works; the new key cannot read the `langfuse` bucket.
- [ ] 1.2 `CampaignMaps` table, row-level security, index and check constraint (design 2, 3). Verify: tests as `dnd_app` for each role, public, admin, archived.
- [ ] 1.3 `MapImages` (design 5). Verify: tests for each format, wrong content, each limit, removed GPS data, transparent PNG.
- [ ] 1.4 `IMapImageStore` on S3 (design 4, 15). Verify: tests against a SeaweedFS Testcontainer.
- [ ] 1.5 `MapRepository` and `MapService`: add, rename, delete, show, on table, list (design 6, 8, 9). Verify: tests for the order of writes, a refused row, two
  DMs at once, the 100 limit, look-only, announcements.
- [ ] 1.6 Image route with rate limit, `.http` and Insomnia files (design 7). Verify: tests for 200, 304, 404 for hidden, signed out.
- [ ] 1.7 Daily cleanup (design 6). Verify: tests for an orphan, a young object, and no deletion when a read fails.

## 2. Maps page

- [ ] 2.1 `CampaignMaps.razor` with list, upload, rename, delete with a question, both switches, large view, live updates; "Maps" button; the public sentence
  (design 1, 17). Verify: component tests per role.
- [ ] 2.2 Layout. Verify: screenshots at 1280 and 390 px; the page does not scroll, only the list.

## 3. Game table

- [ ] 3.1 Fight and Map tabs, map panel, the DM's strip, the mark on the tab (design 16). Verify: component tests; typed text survives a new map.
- [ ] 3.2 Layout. Verify: screenshots at 1280 and 390 px for DM, player and viewer.

## 4. Try the image model (stop for the owner)

- [ ] 4.1 devinfra: ComfyUI container in profile `image`, model download (design 10). Ask before the download. Verify: one picture through its API.
- [ ] 4.2 Ask before using the graphics card, then draw ten sample maps of different types; note time and memory. **The owner decides whether group 5 is built.**

## 5. Generating

- [ ] 5.1 `GpuTurn` and the handler on the Ollama clients (design 12). Verify: tests for waiting, a running answer, failure, stop and time limit.
- [ ] 5.2 ComfyUI client, workflow file, `MapPrompt`, `MapGenerator` (design 11, 13, 14). Verify: tests with a fake server for success, error, stop, second
  request, eval running; the description is in no log line.
- [ ] 5.3 Prompt with choices, cost line, Stop, Keep, Try again, Discard on the Maps page. Verify: component tests.

## 6. Finish

- [ ] 6.1 CLAUDE.md: maps, storage, the card. Verify: `pnpm lint:md` 0 errors.
- [ ] 6.2 Full test suite and build without warnings. Verify: `dotnet test` summary.
- [ ] 6.3 Rebuild the app and check in the browser with a DM and a player: upload, show, hide, on table, draw a map while the chat is asked. Verify: app log
  has no errors.
