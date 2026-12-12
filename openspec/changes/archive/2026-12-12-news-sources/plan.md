# News from several sites Implementation Plan

> **For agentic workers:** superpowers:subagent-driven-development. Read `design.md` and `specs/` beside this file.

**Goal:** `/news` shows one band per news site on a page that fits the screen.

**Spec:** `openspec/changes/news-sources/specs/news-page/spec.md`, `design.md`.

## Global Constraints

- Work on `main`; stage by file name; never `Config/*`, `.vscode/*`, `.claude/*`, `.playwright-mcp/*`; do not push.
- Tracked code is read and edited through Serena only (literal mode, no regex backreferences). Never `git stash`.
- App code never reads the clock directly (`TimeProvider`). Outgoing HTTP only via the `dnd-news` factory client with
  `.AddDndResilience(...)`. Caching is FusionCache.
- Warnings are errors; new `.cs` files end without a trailing newline; tests pass `TestContext.Current.CancellationToken`.
- UI: theme tokens only; every class has a self-sufficient rule in `wwwroot/app.css`; the window never scrolls;
  phone breakpoint `max-width: 820px`. No GPU, no chat/eval runs.

## Review Focus

- One feed hangs or 404s: others still show; that source is named in the note; no exception.
- An item linking to another domain (e.g. a Wargamer item linking to `example.com`): dropped.
- Bell of Lost Souls titles with `&#038;` (`D&#038;D`): decoded before the D&D filter.
- An Atom feed (`<feed><entry>`): parsed, not silently empty.
- 390 px: headline text never overflows sideways; no half-cut headline.

### Task 1: Sources, parser, service

**Files:** `Features/News/NewsSource.cs` (new: `record NewsSource(string Name, string FeedUrl, string SiteUrl, string
Host, string? TitleFilter)` + `static IReadOnlyList<NewsSource> Defaults` with the five sources from design.md),
`Features/News/NewsFeedParser.cs` (`Parse(string xml, NewsSource source)`: host check against `source.Host`, title
filter, Atom support), `Features/News/NewsItem.cs` (`record SourceNews(NewsSource Source, IReadOnlyList<NewsItem>
Items, bool Stale)`), `Features/News/NewsService.cs` (`INewsService.GetAllAsync(CancellationToken)` →
`IReadOnlyList<SourceNews>` in source order, sources read in parallel, cache key `news:feed:<Name>`; remove the old
single-feed `GetAsync` and its callers), `Extensions/NewsExtensions.cs` (sources from `News:Sources` or defaults; drop
`News:FeedUrl`). Tests in `DndMcpAICsharpFun.Tests/News/` (update existing ones).

- [ ] Failing tests: parse with a source whose host is `www.enworld.org` keeps its links and drops a
  `www.dndbeyond.com` one; BoLS filter keeps "D&#038;D: Trying To Make Healing Paladins A Thing", drops "Warhammer 40K:
  The Warbringer Battle Titan"; an Atom sample yields items with title, link (`link@href`), date (`updated` or
  `published`); service with a stub handler: one source 500s with nothing cached → its `SourceNews` has no items and
  `Stale` true, others fine; parallel calls → one request per source.
- [ ] Implement; build; run `--filter-class "*News*"`; commit `feat(news): read several news sites`.

### Task 2: Banded one-screen page

**Files:** `CompanionUI/Pages/News.razor`, `wwwroot/app.css`.

- Head: `h1` "News", muted line "D&D news from around the web". Under it, when sources have no items: muted
  "Polygon can't be reached right now." (names joined with ", ").
- Bands in source order, only for sources with items; equal-height rows filling the page; each band: source name
  (link to `SiteUrl`, new tab) and its headlines (tag chip, headline link, date `d MMM`), one line each with ellipsis;
  a headline that does not fit the band's height is hidden whole (overflow hidden on a list of fixed-height lines).
  Stale band: small muted "not refreshed" next to the name.
- Window never scrolls at 1280×800 and 390×844.
- [ ] Implement, build 0 warnings, `FullyQualifiedName!~Persistence` green, commit `feat(news): one band per site`.

### Task 3: Check (controller)

Full tests, rebuild, browser check at 1280 and 390 px.
