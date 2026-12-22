# Generating Maps Implementation Plan (task groups 4 to 6)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan task-by-task. Steps use checkbox
> (`- [ ]`) syntax for tracking.

**Goal:** the DM describes a map, ComfyUI draws it on the shared graphics card, and nothing is saved until Keep.

**Architecture:** `MapGenerator` (singleton) runs one drawing: close `GpuTurn`, unload Ollama, send the fixed workflow to ComfyUI, fetch the picture, unload
ComfyUI, open `GpuTurn`. A handler on the three Ollama clients holds back model-loading requests while the turn is closed. The Maps page shows the
prompt and, as the first card of the list, the drawing in progress or the drawn picture.

**Tech Stack:** .NET 11, `IHttpClientFactory`, SkiaSharp (`MapImages`), Blazor Server, bUnit, xunit v3, AwesomeAssertions, `FakeTimeProvider`.

**Spec:** `specs/map-generation/spec.md`, `design.md` decisions 10 to 15. The owner accepted the sample maps on 2026-12-22 ("they are perfect for what we want").

## Global Constraints

- The description is never stored and never in a log line, an exception text or a trace tag. Map names and picture keys are never logged either.
- Description: 1 to 500 characters after trimming. Shapes: square 1024×1024, wide 1216×832, tall 832×1216.
- A whole drawing is limited to 180 seconds (`MapGeneration:TimeoutSeconds`). Whatever happens, the turn opens again.
- Section `MapGeneration`: `BaseUrl`, `TimeoutSeconds`. Empty `BaseUrl` = no prompt on the page. No secret is needed.
- `/health` and `/ready` use the Ollama client: only these paths wait: `/api/chat`, `/api/generate`, `/api/embed`, `/api/embeddings`, and `/v1/*`.
- Rules in CLAUDE.md: `UiAction` for buttons that save, `CampaignWriter`/`IMapService` for writes, enums instead of magic strings, pages never scroll.
- Never print or commit values from `Config/`. `Config/appsettings.json` has an uncommitted edit of the owner: don't touch or stage it.
- No test uses the real graphics card, Ollama or ComfyUI.

## Review Focus

- A chat request that passed the gate just before it closed reloads the model after the unload → unloading repeats until `/api/ps` is empty.
- The page is closed during the drawing → ComfyUI is interrupted, its memory freed, and chat works.
- ComfyUI is configured but not running → refused with a sentence **before** any chat model is unloaded.
- Stop is pressed while the drawing still waits for a chat answer → it ends at once and nothing was sent to ComfyUI.
- Co-DM loses the role between Create and Keep → Keep is refused, and the picture stays on the page.

---

### Task 1: devinfra keeps no pictures (coordinator, `~/projects/scriptsRepo`)

- [ ] ComfyUI writes each preview picture to `/work/temp` and removes it only at start. Add an entrypoint script that deletes files there older than 10 minutes,
  every minute, and starts `main.py` with the same flags by `exec`.
- [ ] README: `devinfra up image` is needed for drawing maps in the D&D app; idle it holds about 200 MB of the card.
- [ ] `test-profiles.sh` passes; on the processor only (`--cpu`), an old file in `/work/temp` is gone after the first minute. Commit there, not pushed.

### Task 2: the graphics card's turn

**Files:** create `Infrastructure/Ollama/GpuTurn.cs`, `Infrastructure/Ollama/GpuTurnHandler.cs`, `Infrastructure/Ollama/OllamaModels.cs`; modify
`Extensions/ServiceCollectionExtensions.cs` (clients `ollama`, ingest) and `Extensions/ChatExtensions.cs` (chat client, only when its provider is Ollama);
tests in `DndMcpAICsharpFun.Tests/Infrastructure/Ollama/`.

**Interfaces, produces:**

```csharp
/// One per app. Many requests share it; a drawing has it alone.
public sealed class GpuTurn
{
    /// Waits while a drawing has the card. Dispose when the answer's headers are there.
    public ValueTask<IDisposable> EnterAsync(CancellationToken ct);
    /// Holds back new requests at once, then waits for those already sent. Cancelled: opens again and throws.
    public Task<IDisposable> CloseAsync(CancellationToken ct);
}
public interface IOllamaModels { Task UnloadAllAsync(CancellationToken ct); }
```

- `EnterAsync` is held only for `SendAsync` of the inner handlers, not for the body: a streamed answer that has begun is protected by Ollama itself, which
  unloads a model only when its running answers have ended. Say this in a comment.
- `GpuTurnHandler` is registered **before** `AddDndResilience`, so waiting is outside retry, breaker and per-try timeout.
- `OllamaModels` uses its own named client `gpu-turn` without `GpuTurnHandler`. Loop: `GET /api/ps`; none → done; else `POST /api/generate`
  `{"model": name, "keep_alive": 0}` for each, wait 500 ms (`TimeProvider`), again.

**Tests (names say the assertion):**

- [ ] `Requests_run_side_by_side_while_the_turn_is_open`
- [ ] `A_request_made_while_a_drawing_has_the_card_waits_and_then_runs`
- [ ] `Closing_waits_for_a_request_already_sent_and_holds_back_a_new_one`
- [ ] `A_cancelled_close_opens_the_turn_again`, `A_cancelled_waiting_request_throws_and_leaves_no_trace` (a later close and enter still work)
- [ ] `Only_paths_that_load_a_model_wait` (theory: the five kinds wait; `/api/tags`, `/api/ps`, `/api/version` pass)
- [ ] `Unloading_repeats_until_none_is_loaded` (fake: two models, then one that came back, then none)
- [ ] Wiring, from the real service collection: each of the three clients waits; the chat client of provider `OpenAI` does not; a wait of 700 s does not count
  as a try's timeout.
- [ ] Red, implement, green, `dotnet build` without warnings, commit `feat(maps): a drawing and the chat take turns on the graphics card`.

### Task 3: drawing

**Files:** create `Features/Maps/Generation/{MapGenerationOptions,MapRequest,MapPrompt,ComfyUiClient,MapGenerator}.cs`,
`Features/Maps/Generation/z-image-turbo.json` (embedded resource); modify `Extensions/MapExtensions.cs`, `Features/Maps/MapService.cs`; tests in
`DndMcpAICsharpFun.Tests/Maps/Generation/`.

**Interfaces, consumes:** `GpuTurn.CloseAsync`, `IOllamaModels.UnloadAllAsync`, `MapImages.ReadAsync`. **Produces:**

```csharp
public enum MapKind { Dungeon, Cave, Building, Outdoors, Town, Region, Ship }
public enum MapPlace { Underground, Forest, Mountains, Coast, OpenSea, Desert, Swamp, Snow, City }
public enum MapLight { Daylight, Torchlight, Lamplight, Moonlight, Dim }
public enum MapShape { Square, Wide, Tall }
public sealed record MapRequest(string Description, MapKind Kind, MapPlace Place, MapLight Light, MapShape Shape);

public sealed record MapNotDrawn(string Reason);
public readonly union MapDrawing(MapPicture, MapNotDrawn);

public interface IMapGenerator
{
    bool Configured { get; }
    /// Never throws for a failed or stopped drawing; throws LookOnlyException in a look-only view.
    Task<MapDrawing> DrawAsync(long userId, long campaignId, MapRequest request, CancellationToken ct);
}
// IMapService gains: why this user cannot add a map now (role, archived, 100 limit, look-only), without a name.
Task<string?> WhyNotAddAsync(long userId, long campaignId, CancellationToken ct);
```

**Sentences** (constants on `MapGenerator`): `Describe the map first.` / `Keep the description to 500 characters.` / `Another map is being made. Try again in a minute.` /
`A chat-quality eval is running. Try again when it is done.` / `The image server is not running, so no map can be made.` /
`The map could not be made. Try again.` / `The map took too long. Try again.` / `Stopped.`

**`MapPrompt.Build(MapRequest) → string`** (pure). The sample run's sentence, which the owner accepted, with one addition per kind:

```text
Top-down fantasy tabletop role-playing battle map, seen straight from above, orthographic, no perspective. {kind}. {description}. {place}. {light}.
{addition} Clear walls, floors and paths, readable at a glance, hand-painted style. No words, no letters, no labels, no grid lines, no people.
```

Additions: Town `Medieval town with wooden carts and market stalls.`; Ship `Plan of the open deck, masts seen from above, sails furled.`; Building
`Medieval furniture and a brick hearth.`; others none. Labels: Dungeon `Dungeon map`, Cave `Cave map`, Building `Building floor plan`, Outdoors `Outdoor map`,
Town `Town map`, Region `Region map`, Ship `Ship deck plan`. A final full stop of the description is not doubled; line breaks become spaces.

**Workflow file:** the ten nodes of `/tmp/claude-1000/s/295157919590/scratchpad/maps10/draw.py` with the same settings; the client changes only the text
(27), seed (3), width and height (13), by JSON node, never by string replacement.

**`ComfyUiClient`** (named client `comfyui`, no resilience handler, no body logging): `IsUpAsync` (`GET /queue`, 5 s), `QueueAsync` (`POST /prompt`),
`WaitAsync` (`GET /history/{id}` every 500 ms: `success` → image name, `error` → failure), `ReadAsync` (`GET /view`, at most 10 MB), `StopAsync`
(`POST /queue {"delete":[id]}` and `POST /interrupt {"prompt_id":id}`), `ForgetAsync` (`POST /history {"delete":[id]}`), `FreeAsync` (`POST /free`, then
`GET /system_stats` until `vram_free` is within 512 MB of what it was before the drawing, at most 10 s).

**Order in `DrawAsync`:** `WhyNotAddAsync` → description → eval running (`Func<bool>`) → one at a time (`SemaphoreSlim`, no waiting) → `IsUpAsync` → close the turn →
unload Ollama → queue, wait, read → always: stop if unfinished, forget, free (own 15 s limit, never the caller's token, each step's failure logged by type
only) → open the turn → `MapImages.ReadAsync` outside the turn.

**Tests** (fake HTTP servers for Ollama and ComfyUI that record calls in order; real `GpuTurn`):

- [ ] `A_drawing_unloads_chat_draws_frees_the_card_and_opens_the_turn` (order of calls; result has the shape's size)
- [ ] `Each_choice_reaches_the_workflow_and_each_drawing_has_its_own_seed`
- [ ] `An_error_from_the_image_server_…`, `The_image_server_dying_in_the_middle_…`, `A_drawing_over_the_limit_…`, `A_stopped_drawing_…`: right sentence, turn open,
  a waiting chat request runs
- [ ] `Stopped_while_waiting_for_a_chat_answer_sends_nothing_to_the_image_server`
- [ ] `An_image_server_that_is_down_leaves_the_chat_model_loaded`
- [ ] `A_second_drawing_is_refused`, `None_during_an_eval`, `A_player_a_viewer_an_archived_campaign_and_a_full_one_are_refused_before_anything_is_unloaded`,
  `A_look_only_view_throws`
- [ ] `The_description_is_in_no_log_line` (capture all levels, also for the error cases and `HttpClient`'s own logging)
- [ ] `MapPrompt` theory per kind; empty, blank and 501 characters refused.
- [ ] Red, implement, green, commit `feat(maps): maps drawn by the image model`.

### Task 4: the prompt on the Maps page

**Files:** create `CompanionUI/Components/MapDrawPanel.razor`, `CompanionUI/Pages/Campaigns/MapDrawModel.cs`; modify `CampaignMaps.razor`,
`CampaignMapsModel.cs`, `wwwroot` css; tests in `DndMcpAICsharpFun.Tests/Components/`.

**Interfaces, consumes:** `IMapGenerator`, `IMapService.KeepAsync`.

- Shown when `CanWrite && StorageConfigured && Generator.Configured`; above the upload form. One text field (500), four selects (defaults Dungeon, Underground,
  Torchlight, Square), **Create**, and the line `Making a map unloads the chat model: chat answers wait about a minute until it is done.`
- While drawing: first card of the list, `Making the map… Chat answers wait until it is done.` and **Stop**. Create is disabled; upload, ticks and rename still work.
- Drawn: the same card with the picture (`data:image/webp;base64,…`; opens large like the others), a Name field prefilled with the kind's label, never with
  words of the description, and **Keep**, **Try again**, **Discard**. Keep calls `KeepAsync`; refused → the picture stays. Try again uses the choices the picture
  was made with. After Keep or Discard the description is still in its field.
- Leaving the page cancels. A lost role removes the panel and forgets the picture. A live reload never touches any of it.
- Drawing is not a save, but uses `UiAction` for the lock, message and look-only line.

**Tests:**

- [ ] shown to Owner and Co-DM only; hidden without an image server, without storage, when archived; uploading still there
- [ ] Create → drawing card with Stop → picture card; a second press is ignored; Stop cancels the token and shows no picture
- [ ] Keep saves once with the typed name and `Generated`, reloads the list, removes the card; refused → sentence and card stay
- [ ] Try again draws again with the same choices though the field was changed since; Discard saves nothing, description stays
- [ ] Dispose cancels; a role lost by a live change cancels and removes the card; another map's live change keeps card, name and description
- [ ] Layout at 1280×800 and 390×844: only `.map-list` scrolls (checked live in task 5)
- [ ] Red, implement, green, commit `feat(maps): describe a map and keep the picture`.

### Task 5: finish (coordinator)

- [ ] `MapGeneration` with `http://comfyui:8188` in `Config/appsettings.Development.json`; tell the owner the object for Production.
- [ ] CLAUDE.md (Maps: generating, `GpuTurn`; rule: a new client or path that loads an Ollama model goes through `GpuTurnHandler`), README; markdown lint 0 errors.
- [ ] Full suite in parallel parts, build without warnings, rebuild the app.
- [ ] **Ask the owner before using the graphics card.** Then in the browser: draw, try again, stop, keep, discard; ask the chat during a drawing; after it
  `ollama ps` says 100% GPU for the chat model; `/health` stays healthy; one town and one ship to judge the additions; screenshots at both sizes.
- [ ] Tick `tasks.md`, archive the change.
