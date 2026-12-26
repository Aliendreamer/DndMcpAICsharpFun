# DndMcpAICsharpFun

A web app for playing Dungeons & Dragons, 2014 and 2024 rules. It keeps your campaigns, heroes, fights and maps.
It has a chat that looks things up in the rulebooks and shows the page it used.
It also offers these tools to other AI programs through MCP (Model Context Protocol).

It is one ASP.NET Core app on .NET 11. The models run on your own machine with [Ollama](https://ollama.com).

## Who it is for

- **Players** keep their heroes, level them up, roll dice and follow a fight from a laptop or a phone.
- **Dungeon Masters** run campaigns, sessions, encounters, fights, rewards and maps.
- **Developers** can read how a single .NET app does RAG, MCP, Blazor, row-level security and actors.

The rulebooks are not part of the public content. Books, configuration and reference data in this repository
are encrypted.

## Screenshots

![DM's Game table in a running fight with hit points, a hidden spy and a hero at 0 hit points about to make a death save](UI/15-game-table-dm.png)

![Hero page with hit points, Hit Dice, exhaustion, the Poisoned condition and feature uses](UI/08-hero-conditions.png)

![Encounter builder showing monsters, a Moderate rating, a rough fight estimate and a gold reward](UI/07-encounter-builder.png)

The pictures use an invented campaign. More of them are in the [screenshot gallery](UI/README.md).

## Main features

- Chat about rules, spells, monsters and your hero, with sources.
- A library to read the registered books.
- Campaigns with roles: Owner, Co-DM, Player and Viewer. The Owner invites people by their email address.
- Sessions, history, private notes and a party stash. A session can be made from a written story.
- Heroes: creation with starting equipment, level-up, builds, rests, conditions, items and coins.
- A shared Game table: the running fight, dice, death saves and round logs, live on every screen.
- An encounter builder with difficulty rating and treasure.
- Maps you upload or have drawn, and Bastions (2024 rules).
- Admin pages for users, books, review and chat-quality tests.
- Every chat answer can be followed step by step in [Langfuse](TECHNOLOGY.md#langfuse-reading-what-the-chat-did):
  model calls, tools, searches and scores.

[PROJECT.md](PROJECT.md) describes each of these and the known limits. Inside the app, **Help** explains them by task.

## Architecture

```mermaid
flowchart LR
    B[Browser] -->|Blazor and SignalR| A[App on port 5101<br/>UI, API, MCP server]
    C[MCP clients] -->|/mcp| A
    A -->|sign-in| K[Keycloak]
    A -->|data, running fights| P[(PostgreSQL)]
    A -->|search| Q[(Qdrant)]
    A -->|chat and embeddings| O[Ollama]
    A -->|PDF text| E[Book extractor]
    A -->|map pictures| S[(SeaweedFS)]
    A -.->|chat traces, eval scores| L[Langfuse]
    A -.->|optional| X[SearXNG, ComfyUI]
```

The app and the book extractor are in this repository. The other services come from a shared Docker stack
called devinfra, kept outside this repository. [TECHNOLOGY.md](TECHNOLOGY.md) says what each part is and why it
is there.

## Run it

You need Docker with Compose, git, git-crypt, the devinfra stack and, for work outside Docker, the .NET 11 SDK.
The full steps are in [docs/setup.md](docs/setup.md). In short:

1. Unlock the encrypted files with the key: `git-crypt unlock`. Without the key you must supply your own
   configuration and books.
2. Start the devinfra services, including Keycloak.
3. Set the Keycloak client secret in `Config/appsettings.Development.json` and create the first admin.
4. Get the two Ollama models: pull `mxbai-embed-large`, and build the chat model with
   `Tools/ModelEval/chat-model/create-ministral-3-text.sh`.
5. Once, create the shared model volume: `docker volume create shared_onnx_models`.
6. Start the app:

```bash
./start.sh Development
```

Open <http://localhost:5101>.

## Tests

The tests start real Postgres and Keycloak containers, so Docker must be running.

```bash
dotnet test --project DndMcpAICsharpFun.Tests
node --test DndMcpAICsharpFun.Tests/Live/Js/
```

Browser tests (Chromium, sign-in and accessibility checks) start their own copy of the app and are run by hand:

```bash
dotnet run --project DndMcpAICsharpFun.BrowserTests
```

## MCP access

The MCP server is at `http://localhost:5101/mcp`. It accepts:

- a personal key from the **MCP access** page, sent as `X-Mcp-Api-Key`. It acts as you and sees 20 tools.
- a Keycloak access token. With Claude Code:
  `claude mcp add --transport http dnd http://localhost:5101/mcp`, then `/mcp` to sign in.
- the shared service key from the configuration, which sees the six lookup tools only.

Tools for the core books need `edition` set to `"2014"` or `"2024"`, unless a campaign or hero in the call
supplies it.

## More to read

- [PROJECT.md](PROJECT.md): what you can do with the app
- [TECHNOLOGY.md](TECHNOLOGY.md): technologies, reasons and containers
- [docs/setup.md](docs/setup.md): setup, operation and development tools
- [docs/books.md](docs/books.md): adding and tagging books
- [UI/README.md](UI/README.md): screenshot gallery
- [DndMcpAICsharpFun.http](DndMcpAICsharpFun.http): every HTTP endpoint with an example
- [docs/adr](docs/adr/README.md): architecture decisions
- [docs/api](docs/api/README.md): generated code documentation

## Licence

[PolyForm Noncommercial License 1.0.0](LICENSE).

## Credits

How often a hero's features can be used, and what a rest gives back, was compared with the item data of the
[Foundry VTT dnd5e system](https://github.com/foundryvtt/dnd5e) (System Reference Document content,
[CC-BY-4.0](https://creativecommons.org/licenses/by/4.0/)). Only the numbers were compared; each entry quotes the
sentence of the book it comes from. The weights of about 160 items that the books print without one come from the
same data.
