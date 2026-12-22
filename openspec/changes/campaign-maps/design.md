# Design

## Context

See proposal.md for why. What exists: row-level security per campaign role, live updates by campaign part, `CampaignWriter` for writes and
`UiAction` for buttons. What does not: storing pictures, reading or shrinking pictures, and anything that takes the graphics card away from
Ollama. The card has 8 GB. The chosen model (Z-Image-Turbo, Apache 2.0) is 6.2 GB compressed, so it cannot share the card with the chat model.

## Goals / Non-Goals

**Goals:** a hidden map cannot reach a player by any path; uploading works without the image server; a failed or abandoned drawing always
gives the card back to chat.

**Non-Goals:** see "Out of scope" in proposal.md. Also: keeping the original file, versions of a map, sorting or folders.

## Decisions

1. **Own page instead of a tab.** The prompt, the list and a large picture do not fit one screen inside the campaign page's tabs.
2. **Table `CampaignMaps`**: `Id`, `CampaignId` (cascade), `Name` (120), `ImageKey` (guid), `Bytes`, `Width`, `Height`, `Source` (`Uploaded`,
   `Generated`), `ShownToPlayers`, `OnTable`, `CreatedByUserId` (set null), `CreatedAt`, `UpdatedAt`. A partial unique index allows one `OnTable` per
   campaign; a check constraint says `OnTable` implies `ShownToPlayers`. The description of a generated map is not stored, because it
   could give secrets away.
3. **Row-level security.** Read: Owner and Co-DM every row; any other role, and admins, only `ShownToPlayers` rows. Write: Owner and Co-DM of a
   campaign that is not archived. An admin who plays in a campaign is thereby not shown its secrets.
4. **Pictures in SeaweedFS** behind `IMapImageStore` (save, open, delete, list), built on `AWSSDK.S3` with path-style addresses. Two objects per map:
   `{campaignId}/{imageKey}/full` and `/thumb`. An object is never changed. Browsers never talk to SeaweedFS.
   *Alternatives:* bytes in Postgres (refused by the owner); a Docker volume (SeaweedFS is already used in the owner's other projects).
5. **Every picture is decoded and written again as WebP** with SkiaSharp (MIT): full size and a 480 px thumbnail. This removes hidden data such as
   GPS positions and anything that is not a picture. Accepted: PNG, JPEG, WebP by content, not by name; 10 MB; at most 12,000 px a side and
   40 megapixels, read from the header before decoding. One picture is decoded at a time.
6. **Order of writes.** Save: objects first, then the row; if the row is refused, the objects are deleted. Delete: the row first, then the objects.
   A daily job in system mode removes objects older than seven days that no row names. It also covers deleted campaigns and purged users.
   If the rows or the list cannot be read, it removes nothing.
7. **Image route** `GET /campaigns/{campaignId}/maps/{mapId}/image?size=full|thumb`, signed in, with its own rate limit. It reads the row as the user;
   no row is 404. `Cache-Control: private, no-cache` with an ETag: the browser asks each time, so a map hidden again is gone at once, and an
   unchanged picture costs only a 304.
8. **"On table"** runs in one transaction through `CampaignWriter`: take the old one off, put this one on and show it to players. Unticking
   "Players" also takes it off the table. Every write announces `CampaignPart.Maps` without an id.
9. **Limits:** 100 maps per campaign, counted under a lock on the campaign so two uploads cannot pass it together. The page lists 24 at a time.
10. **ComfyUI draws the picture**, in a devinfra container built from a pinned ComfyUI version on the official PyTorch image, without extra nodes.
    Its API has no password and can run whole workflows, so it gets no host port and no Traefik route.
11. **The app sends a fixed workflow** kept as a JSON file in the repo; only prompt, seed, width and height change. `MapPrompt` (pure) builds the text from
    the description (500 characters) and the choices, and always asks for a view from above without words, labels or grid. Shapes: square
    1024×1024, wide 1216×832, tall 832×1216.
12. **Sharing the card: `GpuTurn`**, one per app. A drawing closes it, unloads every Ollama model (`keep_alive: 0`; a running answer ends first), waits
    until Ollama reports none, draws, tells ComfyUI to unload (`POST /free`) and opens it again. Opening is in `finally`. A handler on the three
    Ollama HTTP clients makes new requests wait while it is closed, but only those that load a model: the health check asks Ollama too and must not fail for three
    minutes. The whole drawing has a limit of three minutes. Afterwards ComfyUI also forgets the prompt (`POST /history`) and its preview files.
    *Alternative:* no coordination; rejected because Ollama would move the chat model to the CPU or the drawing would run out of memory.
13. **One drawing at a time in the whole app.** A second one is refused with a sentence, and so is one during an eval run, whose results it would change.
14. **The finished picture stays in memory** of the open page until Keep, Try again or Discard. Keep takes the same path as an upload. Leaving the page
    stops the drawing (`POST /interrupt`) and forgets the picture.
15. **Config:** one object, `MapGeneration` (`ServiceUrl`, `Bucket`, `AccessKey`, `SecretKey`, `BaseUrl`, `TimeoutSeconds`), in appsettings (owner's choice). An empty
    `BaseUrl` hides the prompt. If storage is empty or down, the page says maps are not available and the rest of the app works.
16. **Game table.** The main area holds Fight and Map. Wide: two tabs above it, beside the unchanged tools. At 820 px or narrower: one row of tabs
    with Map after Fight. A map put on the table marks the Map tab and never switches anyone's tab, so a half-typed number is not lost. The picture fits
    the area; "Full size" lets it scroll inside. The DM gets the campaign's maps as a strip with "On table" boxes.
17. **Public campaigns:** the sentence that asks before making a campaign public also names the shown maps.

## Risks / Trade-offs

- [The model draws rooms and walls that do not fit together] → ten sample maps are shown to the owner before the generating part is built. If
  they are not good enough, the change ends with uploading.
- [An answer waits up to three minutes behind a drawing] → the page says so to the DM; other people only see a slow answer.
- [Chat through an OpenAI-compatible server on the same card is not unloaded] → the drawing fails with a sentence; the setting's comment says so.
- [The cleanup removes pictures after an old database backup is restored] → seven days, and the bucket belongs to one database only.
- [A very large picture fills memory] → size limits before decoding, one at a time.

## Migration Plan

1. devinfra: SeaweedFS in both profiles, bucket and key; Langfuse keeps its data and key.
2. App: migration adds the table; no existing data changes. Rolling back drops the table; the pictures stay in the bucket.
3. The image server comes last and only if the sample maps are accepted.

## Open Questions

None. The owner accepted the ten sample maps on 2026-12-22 (about 10 seconds each once loaded, 53 seconds for the first, 7.7 GB at most), so
group 5 is built.
