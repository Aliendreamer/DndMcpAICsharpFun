# Chat Formatting and Entry Cards Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Show chat answers as formatted text, with up to three small cards that open, filled from the stored books.

**Architecture:** `ChatMarkdown` turns an answer into safe HTML. `ChatCards.Pick` reads the turn's tool results and
saves entry ids on the turn. When the chat shows a turn, `ChatCardLoader` fetches those entries and `EntryCardBuilder`
turns each into an `EntryCard` that `EntryCardView.razor` draws.

**Tech Stack:** .NET 11, Blazor Server, EF Core/Postgres, Qdrant (existing retrieval service), Markdig (new).

**Spec:** `openspec/changes/chat-answer-cards/design.md`, `specs/chat-answer-cards/spec.md`, `specs/blazor-chat-ui/spec.md`

## Global Constraints

- Work on `main`. Commit by file name, never `git add -A`. Never stage `Config/*`, `.vscode/*`, `.claude/*`,
  `.playwright-mcp/*`. Never run `git stash` / `git stash pop`. Commit trailer:
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- Read and edit tracked project files with Serena only; no sed, python, Bash or built-in Edit/Write edits.
- Warnings are errors. New `.cs` files end without a trailing newline. Test async calls pass
  `TestContext.Current.CancellationToken`. AwesomeAssertions, NSubstitute, xunit v3.
- No change to the AI model, persona, tools or prompts. No new HTTP route.
- Cards only for `EntityType` Monster, Spell, MagicItem, Item, Weapon, Armor; three at most.
- Card values come only from the stored entry; a missing value is left out, never guessed.
- Raw HTML in an answer is shown as text; images are not loaded; only `http`, `https` and in-app (`/...`) links work;
  outside links open in a new tab. The player's own messages stay plain text.
- Existing theme variables only (`--ink --surface --surface-2 --border --arcane --ember --hp --heal --muted --text`);
  no new colours. The window never scrolls.

## Review Focus

1. Very deeply nested Markdown (Markdig throws past its depth limit): the answer still shows, as plain text (Task 1).
2. A link that browsers normalise into an outside or script one (`//evil`, `/\evil`, `java&#10;script:`): inactive (Task 1).
3. "Goblin Boss" named while both Goblin and Goblin Boss were looked up: only Goblin Boss gets a card (Task 2).
4. `list_entities` results, whose entries sit under `rows` with names such as `[2014] Goblin`: still matched (Task 2).
5. One broken entry among three, or a slow entry store: the other cards and the chat still show (Task 3).

---

### Task 1: Formatted answers

**Files:**

- Modify: `Directory.Packages.props`, `DndMcpAICsharpFun.csproj` (Markdig, latest stable)
- Create: `Features/Chat/ChatMarkdown.cs`, `CompanionUI/Components/MarkdownText.razor`
- Modify: `CompanionUI/Pages/Chat.razor`, `wwwroot/app.css`
- Test: `DndMcpAICsharpFun.Tests/Chat/ChatMarkdownTests.cs`

**Interfaces:**

- Produces: `public static class ChatMarkdown { public static string ToHtml(string? markdown); }`

- [ ] **Step 1: Failing tests** on `ChatMarkdown.ToHtml`:

| Test | Input | Assertion |
| --- | --- | --- |
| Bold_and_list | `"**Goblin**\n\n- a\n- b"` | contains `<strong>Goblin</strong>`, `<li>a</li>`; no `**` |
| Heading | `"## Traits"` | contains `<h2` and `Traits` |
| Table | `"\| A \| B \|\n\|---\|---\|\n\| 1 \| 2 \|"` (real pipes) | contains `<table>`, `<td>1</td>` |
| Single_newline_stays_a_line_break | `"a\nb"` | contains `<br` |
| Raw_html_is_text | `"<script>alert(1)</script>"`, `"x <img src=x onerror=y> z"` | no `<script`, no `<img`; contains `&lt;` |
| Image_is_not_loaded | `"![a map](https://x.test/i.png)"`, also reference style | no `<img`, no `x.test`; contains `a map` |
| Unsafe_link_is_inactive (theory) | `[t](u)` for u = `javascript:alert(1)`, `JaVaScRiPt:alert(1)`, `javascript&#58;alert(1)`, `java&#10;script:x`, `data:text/html,x`, `vbscript:x`, `//evil.test`, `/\evil.test`, `/&#9;/evil.test`, `mailto:a@b.c`; plus `<javascript:alert(1)>`, `<a@b.c>` and reference style `[t][r]\n\n[r]: javascript:x` | no `<a `, text `t` (or the autolink text) still present |
| Outside_link_opens_in_new_tab | `[t](https://x.test/a)` and bare `<https://x.test>` | `href="https://x.test`, `target="_blank"`, `rel="noopener noreferrer"` |
| In_app_link | `[t](/library)` | `href="/library"`, no `target` |
| Too_deep_is_plain_text | 2,000 × `>` then `<b>x` | does not throw; contains `&lt;b&gt;x` |
| Empty | `null`, `""` | `""` |

- [ ] **Step 2:** Run `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~ChatMarkdownTests"`; expect failure.
- [ ] **Step 3: Implement.** Markdig pipeline: `DisableHtml()`, pipe tables, soft line break as hard break; nothing
  else. Parse, then walk the document: image links become their alt text; a `LinkInline`/`AutolinkInline` is kept only
  when the URL (dynamic URL first) is absolute `http`/`https`, or starts with a single `/`, and holds no backslash and no
  character at or below U+0020; anything else becomes its text. Outside links get the two attributes. Any Markdig
  exception returns the HTML-encoded text.
- [ ] **Step 4:** `MarkdownText.razor`: `[Parameter] string Text`; computes the `MarkupString` in `OnParametersSet` only
  when `Text` changed (the chat re-renders on every key press). In `Chat.razor` an assistant bubble is
  `<div class="bubble md"><MarkdownText Text="@msg.Text" /></div>`; a user bubble is unchanged.
- [ ] **Step 5: Style** `.bubble.md` in `app.css`: `white-space: normal`; headings in the body font, at most
  `var(--fs-lg)`, weight 700; first/last child without outer margin; tight paragraphs and lists; table bordered with
  `var(--border)`, header row `var(--surface-2)`, `display: block; overflow-x: auto; max-width: 100%`; `pre`
  `overflow-x: auto` on `var(--ink)`; `code` in `var(--font-data)`; links `var(--arcane)`.
- [ ] **Step 6:** Tests pass; `dotnet build` 0 warnings; `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes --include <files>`.
- [ ] **Step 7:** Commit `feat(chat): show answers as formatted text`.

### Task 2: Picking and saving cards

**Files:**

- Create: `Features/Chat/ChatCards.cs`
- Modify: `Features/Chat/ChatTurnTrace.cs`, `Features/Chat/DndChatService.cs`, `Domain/ChatTurn.cs`,
  `Infrastructure/Persistence/AppDbContext.cs`
- Create: migration `ChatTurnCards` (with snapshot)
- Test: `DndMcpAICsharpFun.Tests/Chat/ChatCardsTests.cs`, `ChatRepositoryTests.cs`, `DndChatServiceTests.cs`

**Interfaces:**

- Produces: `public static class ChatCards` with `const string CardsKey = "cards"`,
  `const int MaxCards = 3`, `IReadOnlyList<string> Of(ChatMessage m)` and
  `IReadOnlyList<string> Pick(string? answer, IReadOnlyList<ToolCallTrace> toolCalls, DndVersion edition)`, plus
  `static bool HasCard(EntityType type)`.
- `ChatTurnResult` gains a last optional parameter `IReadOnlyList<string>? Cards = null`; `ChatTurn` gains
  `List<string>? Cards`.

- [ ] **Step 1: Failing tests** for `Pick`. Entry JSON carries `id`, `name`, `type`, `sourceBook`, `edition`:
  - `Named_monster_only`: Goblin + Hobgoblin looked up, answer "The Goblin hides." gives only the goblin id.
  - `Nothing_named_or_looked_up_gives_none`: no fallback; also empty calls, an errored call, plain-text result, null answer.
  - `Other_types_give_none`: Class, Lore, missing `type`, missing `id`.
  - `One_word_name_needs_a_capital`: spell Light: "a bright light" none; "Cast Light." one; `**Light**` one.
  - `Longer_name_matches_whatever_the_case`: Magic Missile in "magic missile".
  - `Part_of_a_word_is_not_a_name`: "Goblins" and "Hobgoblin" do not name Goblin.
  - `Part_of_a_longer_looked_up_name_does_not_count`: Goblin + Goblin Boss, "The Goblin Boss leads." gives only the boss;
    "The Goblin Boss leads each Goblin." gives both, boss first.
  - `First_three_in_answer_order`: five named in an order unlike the lookup order.
  - `Chats_edition_wins_for_one_name`: 2014 copy first, 2024 copy second: Edition2024 picks the second, Edition2014 the
    first; only a 2024 copy under Edition2014 still gets a card.
  - `Reads_list_entities_rows`: `{"rows":[{…,"name":"[2014] Goblin"}]}`; and a single `get_entity` object.
  - `Apostrophes_match`: "Melf's Acid Arrow" in an answer that writes a curly apostrophe.
- [ ] **Step 2:** Run the filter `~ChatCardsTests`; expect failure.
- [ ] **Step 3: Implement.** Parse results as `ChatSources.Pick` does (array, object, object with `rows`), strip a leading
  `[2014] `/`[2024] ` from names. Find names as whole words in the original answer, apostrophes folded, any
  punctuation or markdown marks between a name's words allowed as in `NamedEntityLookup.Normal`; a one-word name must
  start with a capital in the answer. A mention lying inside a longer looked-up name's mention does not count. Order by
  first counted mention. Edition of an entry: `EditionOrder.Parse(edition) ?? BookCatalog.EditionOf(sourceBook)`.
- [ ] **Step 4: Save.** `ChatTurns.Cards` as nullable `jsonb`, mapped like `Sources`. `RunTurnAsync` fills
  `Cards: ChatCards.Pick(text, toolCalls, edition)`; `SendAsync`/`PersistAsync`/`LoadHistoryAsync` carry cards exactly as
  they carry sources. Migration: `Up` adds one column to `ChatTurns`, `Down` drops it, nothing else.
- [ ] **Step 5: Tests** beside their `Sources` twins: `Cards_round_trip`, `Old_turn_has_null_cards` (repository, real
  Postgres); in `DndChatServiceTests` one turn whose tool result names an entry ends with the id on the assistant message,
  and one `LoadHistoryAsync` that restores it.
- [ ] **Step 6:** Filters `~ChatCardsTests|~ChatRepositoryTests|~DndChatServiceTests` pass; build, format clean.
- [ ] **Step 7:** Commit `feat(chat): pick and save the entries an answer shows cards for`.

### Task 3: Stored entry to card

**Files:**

- Create: `Features/Chat/EntryCard.cs` (records), `Features/Chat/EntryCardBuilder.cs`, `Features/Chat/ChatCardLoader.cs`
- Modify: `Features/Entities/CanonicalText/MonsterCanonicalTextRenderer.cs` (helpers to `internal` only, where reused),
  the file defining `AddDndChat` (register `ChatCardLoader`, scoped)
- Test: `DndMcpAICsharpFun.Tests/Chat/EntryCardBuilderTests.cs`, `ChatCardLoaderTests.cs`

**Interfaces:**

- Consumes: `ChatSource(string Book, int Page)`, `ChatCards.HasCard`, `IEntityRetrievalService.GetByIdsAsync`.
- Produces:

```csharp
public sealed record CardFact(string Label, string Value);
public sealed record CardAbility(string Label, int Score, string Modifier);   // "STR", 8, "-1"; "+0"
public sealed record CardBlock(string? Name, string Text);
public sealed record CardSection(string? Title, IReadOnlyList<CardBlock> Blocks);
public sealed record EntryCard(
    string Id, string Name, string Kind,
    IReadOnlyList<CardFact> Facts,       // small card, at most 3
    IReadOnlyList<CardAbility> Abilities, // monsters only
    IReadOnlyList<CardFact> Details,     // open card
    IReadOnlyList<CardSection> Sections, // open card
    ChatSource? Source);                 // page link; null when the book or printed page is unknown

public static class EntryCardBuilder { public static EntryCard? Build(EntityEnvelope e); } // null: no card for the type
public sealed class ChatCardLoader(IEntityRetrievalService entities, ILogger<ChatCardLoader> logger)
{ public Task<IReadOnlyDictionary<string, EntryCard>> LoadAsync(IReadOnlyCollection<string> ids, CancellationToken ct); }
```

Values, all left out when the stored field is missing, null, empty or an unexpected shape:

| Type | Kind | Facts | Details, then sections |
| --- | --- | --- | --- |
| Monster | `Large beast` (size + type) | `AC` `11 (natural armor)`; `HP` `34 (4d10 + 12)`; `Speed` `40 ft., climb 30 ft.` | Alignment, Saving throws, Skills, Vulnerabilities, Resistances, Immunities, Condition immunities, Senses (with `passive Perception 13`), Languages, CR; sections Traits, Actions, Bonus actions, Reactions, Legendary actions, Spellcasting, Lair actions, Variants |
| Spell | `3rd-level Evocation`, `Evocation cantrip`, `1st-level Divination (ritual)` | `Casting time` `1 action`; `Range` `150 feet`; `Duration` `Concentration, up to 1 hour` | Components `V, S, M (a bit of bat fur)`, Classes; untitled text, `At higher levels` |
| MagicItem | stored type, first letter capital | `Rarity` `Rare`; `Attunement` `Required` or `Required by a wizard` | Charges, Recharge; untitled text, Variants |
| Weapon | `Simple weapon`, `Martial ranged weapon` (type `R`) | `Damage` `1d6 slashing` | Range `20/60 ft.`, Properties, Versatile `1d10` (dmg2), Reload, Cost, Weight; text |
| Armor | `Light armor` `LA`, `Medium armor` `MA`, `Heavy armor` `HA`, `Shield` `S` | `AC`: LA `11 + Dex`, MA `12 + Dex (max 2)`, HA `16`, S `+2` | Strength, Stealth `Disadvantage`, Cost, Weight; text |
| Item | from the code: `$A` Art object, `$G` Gemstone, `FD` Food and drink, `TG` Trade good, `INS` Instrument, `AT` Artisan's tools, `EXP` Explosive, `SCF` Spellcasting focus, `$C` Coin, `TAH` Tack and harness, `MNT` Mount, `T` Tools, `SHP`/`VEH` Vehicle, `GS` Gaming set, `A`/`AF` Ammunition, `G` Adventuring gear, `LA`/`MA`/`HA` Armor, `S` Shield, else Item; a `\|BOOK` suffix is dropped | `Cost` `5 gp`; `Weight` `2 lb.` | text |

- Cost is stored in copper: whole hundreds are gp, whole tens sp, else cp. Weight, cost and range numbers are invariant culture.
- Speed: walk first without a word, other modes with theirs; `canHover` adds `(hover)` after fly; a mode may be a number
  or `{number, condition}`. `cr` may be a string, a number or `{cr}`; `""` is missing.
- Spell time units: `bonus` is `bonus action`; a number above 1 makes the unit plural. Range: `point`+`feet`+60 is
  `60 feet`; `self`, `touch`, `sight`, `unlimited` capitalised; `cone`/`line`/`radius` etc. is `Self (15-foot cone)`;
  `special` is `Special`. Duration: `instant` Instantaneous; `permanent` `Until dispelled`, plus ` or triggered` when
  `ends` holds `trigger`; `special` Special; `upTo` `Up to 8 hours`. Schools use the existing letter map.
- Weapon codes, book suffix dropped: damage A acid, B bludgeoning, C cold, F fire, I poison, L lightning, N necrotic,
  O force, P piercing, R radiant, S slashing, T thunder, Y psychic; properties A Ammunition, AF Ammunition (firearm),
  BF Burst fire, F Finesse, H Heavy, L Light, LD Loading, R Reach, RLD Reload, S Special, T Thrown, V Versatile,
  2H Two-handed. An unknown code is left out.
- Text blocks: a string is one block; an object with a name is a block with that name; a list gives one block per item
  starting `• `; tags stripped with `RendererHelpers.StripTags`/`EntriesText`. A block named like its section drops the name.
- Monsters: deserialize `MonsterFields` the way the canonical text dispatcher does and reuse that renderer's helpers for
  damage groups, key/value lists and spellcasting (including its rule not to repeat spellcasting already printed).
- Source: `BookCatalog.ResolveKey(e.SourceBook)` and `BookCatalog.PrintedPage(e.SourceBook, e.Page)`.

- [ ] **Step 1: Failing builder tests**, one or more real entries per type pasted from `books/canonical/*.json`
  (Brown Bear and Planetar for Monster incl. resist object, saves; Alter Self; Amulet of Health; Handaxe; Hide; Dynamite
  (stick)), asserting the values in the table exactly; a theory for each spell range/duration/time form, cost form, armor
  class and speed form above; `Missing_fields_are_left_out` (fields `{}` for every type: a card with the name, no facts, no
  throw); `Other_type_has_no_card`; `Wrong_shapes_do_not_throw` (each known field given as a number, string, object).
- [ ] **Step 2: Failing loader tests** with a substitute service: returns a card per found id; an absent id is absent; no ids
  makes no call; the service throwing gives an empty result and one warning log; a service that never answers gives up
  after 5 seconds (`TimeSpan Timeout { get; init; }` default 5 s, shortened in the test) with an empty result; one
  entry whose build throws leaves the others; cancelling `ct` throws `OperationCanceledException`.
- [ ] **Step 3:** Run filters `~EntryCardBuilderTests|~ChatCardLoaderTests`; expect failure. Implement. Run again; pass.
- [ ] **Step 4: Real data check (not committed).** A temporary test builds every Monster, Spell, MagicItem, Item, Weapon and
  Armor entity in `books/canonical/<slug>.json` (skip sidecars). Report per type: built, threw, and cards with no facts.
  Expect 0 thrown; explain any no-fact group. Delete the test.
- [ ] **Step 5:** Build, format clean; commit `feat(chat): build entry cards from stored entries`.

### Task 4: Cards in the chat

**Files:**

- Create: `CompanionUI/Components/EntryCardView.razor`
- Modify: `CompanionUI/Pages/Chat.razor`, `wwwroot/app.css`

**Interfaces:**

- Consumes: `ChatCards.Of(msg)`, `ChatCardLoader.LoadAsync`, `EntryCard`, `ChatSources.Label`.

- [ ] **Step 1: `EntryCardView.razor`**: parameters `EntryCard Card` (required) and `EventCallback<ChatSource> OnPage`.
  `<article class="entry-card [open]">` holding a full-width `<button type="button" class="entry-card-head"
  aria-expanded="true|false">` (name, kind, facts) and, beside it and not inside it, the page link
  `<button type="button" class="source-chip">` when `Source` is not null. Clicking the head toggles open. Open shows
  abilities (six-column grid), details and sections below. All text through normal Razor encoding, never `MarkupString`.
- [ ] **Step 2: `Chat.razor`**: inject `ChatCardLoader`; keep `Dictionary<string, EntryCard> _cards`. After history loads,
  render it first (`StateHasChanged`), then load the cards of all messages; after a successful `Send`, load the new
  message's. Under an assistant bubble draw `<div class="entry-cards">` with one
  `<EntryCardView @key="id" …>` per id of `ChatCards.Of(msg)` found in `_cards`, above the source chips. `OnPage` sets
  `_openSource`/`_openClicks` as a chip does. A cancelled load (page left) is swallowed.
- [ ] **Step 3: Style** in `app.css`, next to `.source-chips`: cards stack in a column, full width of `.message-col`;
  `--surface-2` with `--border` and a 3px `--arcane` left edge; name weight 700, kind muted, facts as label (muted) and value
  (`--font-data`); visible `:focus-visible` with `--ring`; a chevron that turns when open; abilities grid of six, three at
  390 px; section titles `--ember`; long words wrap. Rules must not depend on a parent for `display`.
- [ ] **Step 4:** Build, full non-persistence tests, format clean; commit `feat(chat): entry cards under answers`.

### Task 5: Whole-feature checks (controller)

- [ ] **Step 1:** Final review of the whole change, then its fixes.
- [ ] **Step 2:** Build, full test suite, format, security review of the Markdown output.
- [ ] **Step 3:** Rebuild `app`, sign in as `test`, seed one conversation without using the model (rows in `ChatTurns` with
  real ids, a table, a list, a script tag), and take screenshots at 1280 and 390 px: small, open, wide table, page panel,
  keyboard, window not scrolling, every class resolved. Stop Qdrant access is not needed: the store-down case is tested
  in Task 3. Remove the seeded rows with a scoped delete.
- [ ] **Step 4:** Ask the owner before real questions (graphics card); then one monster, one spell, one item, and "Read in book".
