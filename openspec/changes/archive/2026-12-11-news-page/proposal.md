# Proposal: news page

## Why

The owner wants official D&D news in the app (announcements, Unearthed Arcana playtests, new books) without making
the app heavier (2026-12-11). The official D&D news site now redirects to D&D Beyond, whose public feed
`https://www.dndbeyond.com/posts.rss` carries all three.

## What Changes

- A `/news` page for signed-in users, in the sidebar: the latest items with headline, date, summary and a tag
  (News, Playtest, New book); each opens the article on D&D Beyond in a new tab.
- The feed is read when the page opens and kept in memory for 3 hours; if it fails the last list stays, with a note.

## Capabilities

### New Capabilities

- `news-page`: official D&D news headlines.

## Impact

- New: `Features/News/`, `CompanionUI/Pages/News.razor`, sidebar link, CSS.
- No database change, no background job, no HTTP route, no GPU, no chat change.
