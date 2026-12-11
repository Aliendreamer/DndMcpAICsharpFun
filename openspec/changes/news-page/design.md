# Design: news page

## Approaches

1. **Read on open, cache 3 h (picked).** No storage, no job; at most 8 feed reads a day.
2. Timed job saving items to the database: heavier for no gain.
3. A sidebar link to D&D Beyond: lightest, but nothing to skim in the app.

Wizards' company news page was left out: it covers all their games, has no feed, and would mean scraping HTML.

## Decisions

- Named `HttpClient` `"dnd-news"` with `AddDndResilience(10 s)`; feed URL from config `News:FeedUrl`, default as above.
- FusionCache named cache `"news"`: 3 h duration, fail-safe on (the last good list survives a failed read for up to
  7 days), a failed read retried after 15 minutes at most.
- Parse with `System.ServiceModel.Syndication`? No: plain `XDocument` over RSS 2.0 `item` (title, link, description,
  pubDate) to avoid a new package. Description is HTML: strip tags, decode entities, cap at 240 characters.
- Links: only `http(s)://www.dndbeyond.com/...` links are shown (upgraded to https); others are dropped, so a bad feed
  cannot place an arbitrary link in the app.
- Tag: title contains "Unearthed Arcana" or "playtest" (any case) → Playtest; title or summary contains "release",
  "available now", "preorder", "pre-order" or "out now" → New book; otherwise News.
- At most 20 items, newest first.
