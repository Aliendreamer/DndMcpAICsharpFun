# Tasks

## 1. Tighter naming

- [ ] 1.1 Add an optional `oneWordHeadings = true` parameter to `NamedEntityLookup.FindAsync`; `false` skips the capitalised-word heading branch (`ByHeadingWord`) and keeps whole names (`ByName`, `ByWordName`) and phrase holders. Tests in `NamedEntityLookupTests`: with `false`, a capitalised word that only heads a paragraph in another entry finds nothing; a phrase holder ("Devour Intellect") is still found. Verify: `dotnet test --filter NamedEntityLookupTests`.
- [ ] 1.2 `NamedEntityBackstopChatClient.TopNamedIds`: take the top-rank tier first; return empty when every id in that tier is rule/lore (no fall-through). The AddDndChat delegate calls `FindAsync(q, null, ct, oneWordHeadings: false)`. Tests: `[rule a 1019, class b 19]` → empty; `[monster b 1008, monster c 1008]` → [b, c]. Verify: full `dotnet test DndMcpAICsharpFun.slnx` and `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes`.

## 2. Eval

- [ ] 2.1 Rebuild the app and run the ministral reference set: expect ≥ 54/59, far fewer `Backstop added` lines (Lamordia and Intellect Devourer still added), and run time back toward 9–11 min. Verify: report committed.
