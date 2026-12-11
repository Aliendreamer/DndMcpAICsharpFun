# News page Implementation Plan

> **For agentic workers:** superpowers:subagent-driven-development. Read `design.md` and `specs/` beside this file.

**Goal:** a light `/news` page of official D&D headlines.

## Global Constraints

- Work on `main`; stage by file name; never `Config/*`, `.vscode/*`, `.claude/*`, `.playwright-mcp/*`; do not push.
- Tracked files are read and edited through Serena only. Never `git stash` / `git stash pop`.
- App code never reads the clock directly; inject `TimeProvider` (`ClockGuardTests`).
- Outgoing HTTP only through a factory client with `.AddDndResilience(...)`. Caching is FusionCache.
- Warnings are errors; new `.cs` files end without a trailing newline; tests pass
  `TestContext.Current.CancellationToken`. A new `Add*` extension also goes in
  `FullContainerScopeValidationTests.BuildServiceCollection`.
- UI: existing theme tokens only; every class has a self-sufficient rule in `wwwroot/app.css`; the window never
  scrolls (only `.main-content` / inner lists); phone breakpoint `max-width: 820px`.
- No GPU use and no chat/eval runs (the owner's GPU is busy).

## Review Focus

- Feed down on first open: page shows a message, no exception, no endless spinner.
- Malformed XML, missing title/link/pubDate, HTML or entities in the summary, a non-dndbeyond link.
- Two users opening the page at once: one feed read (FusionCache factory).
- Very long headline at 390 px: wraps, no sideways scroll.

### Task 1: Feed reader

**Files:** new `Features/News/NewsItem.cs` (`record NewsItem(string Title, Uri Link, DateTimeOffset? Published,
string Summary, NewsTag Tag)`, `enum NewsTag { News, Playtest, NewBook }`), `Features/News/NewsFeedParser.cs`
(`static IReadOnlyList<NewsItem> Parse(string xml)`, `static NewsTag TagFor(string title, string summary)`),
`Features/News/NewsService.cs` (`Task<NewsResult> GetAsync(CancellationToken)`; `record NewsResult(IReadOnlyList<NewsItem>
Items, bool Stale)`), `Extensions/NewsExtensions.cs` (`AddNews(IConfiguration)`), `Program.cs`, the scope test.
Tests in `DndMcpAICsharpFun.Tests/News/`.

- [ ] Failing tests first: parse a saved sample (two items like the live feed, one with `&lt;p&gt;…&amp;amp;` summary,
  one non-dndbeyond link → dropped, one without title → dropped); summary is plain text ≤ 240 chars; http link becomes
  https; newest first, at most 20; malformed XML → empty list, no throw; `TagFor` cases from design.md.
- [ ] `NewsService` with a stub `HttpMessageHandler`: success returns items with `Stale` false; a later failure returns the
  last items with `Stale` true; failure with nothing cached returns empty with `Stale` true; two parallel calls → one
  request.
- [ ] Implement per design.md; build, run `~News`, format touched files, commit `feat(news): read the D&D Beyond feed`.

### Task 2: Page

**Files:** new `CompanionUI/Pages/News.razor` (`@page "/news"`, `[Authorize]`, InteractiveServer, no prerender),
`CompanionUI/Layout/MainLayout.razor` (sidebar "News" link with an icon in the style of the others, after Library),
`wwwroot/app.css`.

- Head: `h1` "News", muted line "Official D&D news from D&D Beyond".
- List: cards (`news-item`) with tag chip, date (`d MMM yyyy`), headline as the link (`target="_blank" rel="noopener
  noreferrer"`), summary. Loading: muted "Loading news…". Stale with items: muted note "Couldn't refresh the news just
  now; showing the last list." No items: "The news can't be reached right now. Try again later."
- The list scrolls inside the page; the window never scrolls.
- [ ] Implement, build 0 warnings, run `FullyQualifiedName!~Persistence`, commit `feat(news): news page`.

### Task 3: Check (controller)

Full tests, rebuild, browser check at 1280 and 390 px.
