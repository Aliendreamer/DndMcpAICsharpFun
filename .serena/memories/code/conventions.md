# Code conventions the owner set

CLAUDE.md and the `dev-flow` skill (`conventions.md`, `refactor-gates.md`, `ui-gates.md`) hold the rest.

- No magic strings for domain kinds (`case "fightingstyle":`): define an enum, parse the text once where data enters, switch on the enum, render from one `Label()` helper. Put this in every implementer brief. Open-ended data values (item names, rarity rows) stay strings but compare through one helper.
- Caching is FusionCache (the owner uses it in every project), also as the layer behind Microsoft.Extensions.AI caching. Never offer HybridCache or a hand-made IMemoryCache as the main option.
- Never create `Properties/launchSettings.json`: the deployment is Docker, settings are in `Config/`, compose sets `ASPNETCORE_ENVIRONMENT`. For a local run set that variable in the shell.
- All settings and secrets are in `Config/appsettings*.json` (git-crypt); no `.env`, compose injects nothing. One section per feature with all its keys, in `appsettings.json` unless an environment really differs (the owner edits the files by hand).
- `appsettings.json` and `appsettings.Development.json` may be read and edited; their values never go into output, commits, logs, memories or outside requests. `appsettings.Production.json` is never read. Check encryption with `git-crypt status Config/` or the blob's `GITCRYPT` marker, never by printing content.
- Missing or wrong entity data is fixed in `books/canonical/*.json` from the local `5etools/` data (fill what is missing, check the diff, commit): no hand table in code, no re-extraction or re-ingest for it. Reason: the canonical JSON is the base, and code tables do not survive a Qdrant rebuild. To show it live, at most a cheap Qdrant payload update, asked first. How: `book-ingestion` skill, `mem:extraction/canonical_repair`.
- Pages: no page scrollbar on a desktop (only inner lists scroll); compact screens scroll as one. See CLAUDE.md "Phone screens". A regression seen before was `min-height` on `body`; check `documentElement.scrollHeight <= innerHeight` on the changed pages.
- The repo is public and `.serena/memories` is committed unencrypted: security reports and open holes stay out of it.
- Left undone on purpose after the 2026-12-25 reviews: the double page load (C4) and the random-value tests (C5).

## .NET skills (decided 2026-12-25, roadmap 56)

Both plugin sets stay on: Microsoft (`dotnet/skills`) and community `dotnet-skills@aaron-dotnet-skills`.

- Go to the community ones where Microsoft has no match: Akka.NET (best practices, hosting actors, testing, `akka-net-specialist`), concurrency (`csharp-concurrency-patterns`, `dotnet-concurrency-specialist`), unions and closed hierarchies, testcontainers, Playwright for Blazor and its CI caching, DocFX (`docfx-specialist`).
- Where they overlap (EF Core and database; performance), use both and discuss which advice is better for the case.
- Kept but rarely needed: `aot-trimming` (the host is reflection-heavy), `csharp-unsafe-code`.
- Not for this stack: `aspire-*`, SDK container publishing, R3, Roslyn generators, marketplace publishing, MJML and e-mail snapshots (mail is Keycloak's).
