# Design: news from several sites

## Approaches

1. **One cache entry per source, read on open (picked).** Same light model as today; one slow or dead site does not
   hold up or blank the others.
2. A background job polling all feeds into the database: heavier, and the owner wants the app light.
3. One combined, date-sorted list: loses which site a headline came from, and the owner asked for one band per site.

## Decisions

- `record NewsSource(string Name, string FeedUrl, string SiteUrl, string Host, string? TitleFilter)`; defaults in code,
  overridable by config `News:Sources` (array). Defaults:
  - D&D Beyond: `https://www.dndbeyond.com/posts.rss`, site `https://www.dndbeyond.com/posts`, host `www.dndbeyond.com`
  - EN World: `https://www.enworld.org/ewr-porta/index.rss`, site `https://www.enworld.org/`, host `www.enworld.org`
  - Wargamer: `https://www.wargamer.com/dnd/feed`, site `https://www.wargamer.com/dnd`, host `www.wargamer.com`
  - Bell of Lost Souls: `https://www.belloflostsouls.net/feed`, site `https://www.belloflostsouls.net/`, host
    `www.belloflostsouls.net`, title filter: contains "D&D" or "Dungeons" (case-insensitive, after entity decoding)
  - Polygon: `https://www.polygon.com/rss/tabletop-games/index.xml`, site `https://www.polygon.com/tabletop-games`,
    host `www.polygon.com`
- The old `News:FeedUrl` setting is dropped (D&D Beyond is the first default source).
- Parser: host check uses the source's host instead of the fixed D&D Beyond host; RSS 2.0 as today, plus Atom
  `entry`/`link@href`/`updated` if a feed is Atom (Polygon may be). At most 20 items per source; tags as today.
- Service: `Task<IReadOnlyList<SourceNews>> GetAllAsync(ct)` reading all sources in parallel; FusionCache key
  `news:feed:<name>`, 3 h, fail-safe as today; `record SourceNews(NewsSource Source, IReadOnlyList<NewsItem> Items,
  bool Stale)`.
- Page: `.news-page` fills `.main-content` height; bands in a CSS grid with equal rows (`grid-template-rows:
  repeat(n, minmax(0, 1fr))`), each band `overflow: hidden`; headlines laid out so a headline that does not fit is
  hidden whole (e.g. column flex-wrap into hidden overflow columns, or each headline a fixed-height line clamped to one
  line with ellipsis). Summaries are dropped from the page (no room); headline + date + tag only. Phone: same bands,
  fewer headlines.
- Missing sources: muted note under the head "X, Y can't be reached right now."
