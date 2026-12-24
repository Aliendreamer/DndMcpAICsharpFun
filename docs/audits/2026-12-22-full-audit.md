# Full audit — 2026-12-22

A full audit of backend and frontend, run in the night of 21 to 22 December 2026, from commit `05f2ceb4`. Six reviewers read the
code by area, the findings were checked, then fixed in batches with a failing test first where a test was possible.
The design-pattern proposal that belongs to it is in
[2026-12-22-design-pattern-proposal.md](2026-12-22-design-pattern-proposal.md).

Not in scope: the Python book extractor (`Tools/BookExtractor`), the 5etools data and the infrastructure in `scriptsRepo`.

## Result

| | Findings |
| --- | --- |
| Reported by the six reviews (A to F) | 80 |
| Found while checking and testing (G) | 15 |
| **Total** | **95** |
| Fixed (three of them with a question left open) | 76 |
| Waiting for a decision | 15 |
| Rejected or no action needed | 4 |

Tests at the end: 6,857 of 6,857 C# tests and 39 of 39 JavaScript tests pass, the build has no warnings. At the start it was
6,752 of 6,753. The app was rebuilt from commit `fa6278b7` and checked in the browser: 19 pages at desktop and phone width, with no
errors, no sideways scrolling and none of the false "nothing here" flashes.

## Worst problems, now fixed

- **E5: a long history entry was saved empty.** Text of about 19,000 characters broke the page's connection, and the save that followed
  stored nothing. Reproduced live before the fix; after it, 19,000 Latin and 19,000 Cyrillic characters both saved whole.
- **C1: a Battle Master was never asked for maneuvers.** The code now asks. The book data still has to be filled in, see "Your steps".
- **C2: the Eldritch Invocation list stopped at 20** of 54 (2014) and 28 (2024).
- **D1, D2: a restart during ingestion** left a book on "Processing" for good, and a re-ingest deleted the old text before the new text existed.
- **G13: the admin key could be guessed without limit** on `/metrics` and on unknown `/admin` addresses. Now 120 wrong tries a minute
  per address, then refused.
- **A1: a made-up `X-Forwarded-For` header** got around every limit per address.
- **G9: about eleven page loads in half a minute** were enough for "too many requests". Forty pages in under a minute now load without one.

## Decisions

**Answered by the owner on 2026-12-24** and built in the openspec change `audit-decisions`. The suggestions below were taken, except:

- **A3:** the notes stay visible in "View as".
- **E3** and **F8:** nothing changes, as suggested.
- **B8:** over the High budget the rating stays "High" and says by how much XP it is over.
- **D11:** the settings deleted are `Qdrant:ApiKey` and `Reranker:TopN`; Qdrant has no key.
- **G2** was fixed before, in `25cb8edd`: such a book is found by the key made from its name.

The questions as they were asked:

### Rules and access

| Id | Question | Suggestion |
| --- | --- | --- |
| A3 | "View as" shows the admin the viewed user's private notes, although the rule says admins never read notes. | Hide the Notes tab in a view, and enforce it in the database |
| A4 | Taking away someone's admin role does not reach a tab they already have open. | Yes, end it within a minute, as disabling does |
| A6 | With the admin key, the eval routes can act as any user, and no notice is left. | Allow only the `eval` user |
| E3 | Players see the list of another hero's old sheets but cannot open them. The dead buttons are gone. Should they be able to? | Keep it closed |
| D3 | Deleting a book that was uploaded twice removes the search data of both. | Refuse the same file at upload |

### Game rules

| Id | Question | Suggestion |
| --- | --- | --- |
| C4 | Armour class, speed and initiative ignore some features (Defense style, Draconic armour, Monk speed, Alert) and cannot be corrected by hand. | Count these four, and allow a manual correction |
| C12 | At level 19 (2024) only an Epic Boon can be picked; the book also allows another feat. | Allow both |
| B8 | 2024 encounters: the book says to spend up to the budget. We rate a fight "High" only from the High budget upwards. | Follow the book; ratings will change |

### Behaviour

| Id | Question | Suggestion |
| --- | --- | --- |
| B5 | Saving a private note tells every open page of the campaign that someone wrote one (never what). | Tell only the writer |
| E10 | Two DMs editing the same history entry: the last save wins, silently. | Show the same notice as on heroes |
| F8 | "Hit" and "Heal" count twice on a double click. "Next turn" is fixed. | Leave: quick repeated hits are useful |
| F12 | Deleting a log entry, removing a campaign's encounter copy, and changing the admin role happen on one click. | Ask first for all three |
| F14, B10 | The campaign log and the review list are always read whole. | Show the newest 50, with "Show older" |
| D8, D10 | A failed re-index after a review, and books waiting in the queue at a restart, are only visible in the log or not at all. | Show both on Admin ▸ Books |
| D11 | Several settings are read by nothing, among them `Qdrant:ApiKey`. | Delete them, unless Qdrant gets a key |
| G2 | "Elemental Evil Player's Companion" (163 text blocks) and "Magic Items by Rarity" (14) have no source key, so a search limited to chosen books never finds them. | Give both a key |

## Your steps

1. **Battle Master maneuvers (uses the GPU).** On Admin ▸ Books, run "Fill fields" and then re-embed the entities for the 2014 and
   2024 Player's Handbooks and Xanathar's Guide. Commit the changed book files afterwards.
2. **Longer keys.** `Admin:ApiKey` and `Mcp:ApiKey` have nine characters. Use long random ones; `McpClient:ApiKey` must equal `Mcp:ApiKey`.
3. **Production settings,** which I may not read:
   - If they set `SearXNG:Url`, it must start with `http://` or `https://`, or the app now refuses to start.
   - Behind a TLS proxy, set `ForwardedHeaders:KnownProxies` to the proxy's address, or the sign-in link is built with `http`.

## Everything that was found

"Decision" means it is listed above. Where both appear, the clear part is fixed and the question is open.

### A. Security and access

| Id | Severity | Finding | Outcome |
| --- | --- | --- | --- |
| A1 | medium | A client could fake its address with `X-Forwarded-For` | `c8b64088` |
| A2 | medium | Limits per user never applied, because they ran before sign-in | `731cb8ec` |
| A3 | medium | "View as" shows private notes | Decision |
| A4 | medium | Removing the admin role does not reach open tabs | Decision |
| A5 | low | Viewing a disabled account dropped the live connection every minute | `30d9e1ce`, `8e6c813e` |
| A6 | low | Eval routes act as any user | Decision |
| A7 | cleanup | A path without an owner check, used only by tests | `6138a430` |

### B. Campaign backend

| Id | Severity | Finding | Outcome |
| --- | --- | --- | --- |
| B1 | medium | Saving an unchanged spell loadout said "You cannot change this" | `b8a03984` |
| B2 | medium | A hero at level 0 broke encounter building for the whole party | `b8a03984` |
| B3 | low | A NUL character in an imported hero crashed the import | `b8a03984` |
| B4 | low | A NUL character in a fight stopped the fight from being saved | `b8a03984` |
| B5 | low | Private writes are announced to the whole campaign | Decision |
| B6 | low | "Delete Bastion" in an archived campaign does nothing | Rejected: the button is already hidden there |
| B7 | low | The 2014 multiplier lacked its lowest and highest step | `82f7bc24` |
| B8 | low | 2024 budgets are read as a floor | Decision |
| B9 | low | Heroes joined a fight with initiative modifier 0 | `82f7bc24` |
| B10 | low | The campaign log is always read whole | Decision |
| B11 | low | One query per Bastion and per campaign | `01cc970a` |
| B12 | cleanup | Methods used only by tests | `fc488218` |

### C. Game rules

| Id | Severity | Finding | Outcome |
| --- | --- | --- | --- |
| C1 | high | Battle Masters are never asked for maneuvers | `7b5f262a`, plus your step 1 |
| C2 | high | The invocation list is cut at 20 | `7b5f262a` |
| C3 | medium | A class missing from the books silently lost its levels on a save | `b85bb5a8` |
| C4 | medium | Armour class, speed and initiative ignore some features | Decision |
| C5 | medium | Level 20 features did not raise ability scores | `b85bb5a8` |
| C6 | medium | The same style, maneuver or invocation could be picked twice | `7b5f262a` |
| C7 | medium | Session prep gave no setting lore for 2024 campaigns | `c2ebe2f2` |
| C8 | medium | Eldritch Knight and Arcane Trickster were said not to cast | `c2ebe2f2` |
| C9 | medium | The build review reported false errors | `c2ebe2f2` |
| C10 | low | Tough counted only some levels of an imported hero | `b85bb5a8` |
| C11 | low | Attunement was fixed at 3 | `b85bb5a8` |
| C12 | low | Level 19 allows only Epic Boons | Decision |
| C13 | low | The Artificer had no saving throws | `c2ebe2f2` |
| C14 | low | Copies of the title-case rule behaved differently | `6138a430` |
| C15 | cleanup | Dead code | `6138a430` |

### D. Chat, search and ingestion

| Id | Severity | Finding | Outcome |
| --- | --- | --- | --- |
| D1 | high | A book stayed on "Processing" after a restart | `3eb3b5bf` |
| D2 | medium | A re-ingest deleted the old text first | `3eb3b5bf` |
| D3 | medium | Deleting a duplicate removes the original's data | Decision |
| D4 | medium | A broken reranker download stopped the app from starting | `3eb3b5bf` |
| D5 | medium | Two writers of a book file could lose a review | `6b46a81e` |
| D6 | low | Conversation notes skipped a message after a reload | `79faad81` |
| D7 | low | Some entity changes did not clear the caches | `6b46a81e` |
| D8 | low | A failed re-index is only logged | Decision |
| D9 | low | The web search address had no `http://` and was not checked | `79faad81`, `aa88d14e` |
| D10 | low | Waiting ingestion work is lost on a restart | Decision |
| D11 | cleanup | Settings that nothing reads | Decision |
| D12 | cleanup | Dead code | `03eedbf0` |

### E. Pages

| Id | Severity | Finding | Outcome |
| --- | --- | --- | --- |
| E1 | medium | The new-hero page refused the campaign before checking it | `6b816133` |
| E2 | medium | "No campaigns yet" flashed on every visit | `cbc82e76` |
| E3 | medium | Players were offered old sheets and a review that could not open | `c91245aa`, and Decision |
| E4 | medium | Public campaigns still promised "shared notes" | `cbc82e76` |
| E5 | high | A long history entry was saved empty | `84fa302a` |
| E6 | low | A second click could create a second row | `58d660f0`, `cbc82e76`, `c91245aa` |
| E7 | low | Controls kept a value that was not saved | `cbc82e76` |
| E8 | low | "Show older" and a live update could mix | `58d660f0` |
| E9 | low | Contradicting messages on the History tab; typed text lost on a tab switch | `58d660f0`, `3d95d9dd` |
| E10 | low | The last save of a history entry wins | Decision |
| E11 | low | "Today" was the server's date | `58d660f0` |
| E12 | low | An old error stayed; a refused note lost its text | `cbc82e76` |
| E13 | low | `?edit=true` opened the editor without the right to edit | `c91245aa` |
| E14 | low | Two more false "nothing here" lines | `cbc82e76`, `a84d4843` |
| E15 | low | A double "Next" led to an empty page | `cbc82e76` |
| E16 | low | A slow spell lookup could show under another spell | `c91245aa` |
| E17 | low | The level-up planner kept old options | `a84d4843` |
| E18 | low | Fields and icon buttons without a name for screen readers | `99a3be27`, `6b816133`, `a84d4843` |
| E19 | cleanup | A dead property and copied markup | `cbc82e76`; buttons still use a few different style classes |

### F. Shared components, admin pages and styles

| Id | Severity | Finding | Outcome |
| --- | --- | --- | --- |
| F1 | medium | The arrows on a fight's amount blocked live updates | `e6a29cf5` |
| F2 | medium | Enter in the chat could leave the sent text in the box | `87ed0639` |
| F3 | medium | The table's encounter panel kept the first party it read | `3f85de02` |
| F4 | medium | Fast clicks in the review could show another entry's page | `002865fb` |
| F5 | medium | No visible keyboard focus on many buttons | `184f5221` |
| F6 | low | Every tab was called "D&D Companion" | `87ed0639` |
| F7 | low | Table and encounter panels flashed "nothing here" | `1296b53e` |
| F8 | low | A second "Next turn" skipped a fighter | `e6a29cf5`, and Decision |
| F9 | low | A late advisor answer landed on a changed encounter | `3f85de02` |
| F10 | low | "Save to log" could write twice | `3f85de02` |
| F11 | low | A wrong error when no hero was picked | `3f85de02` |
| F12 | low | Some destructive actions take one click | Decision |
| F13 | low | Dialogs without keyboard support | `3f85de02`, `002865fb` |
| F14 | low | Lists without a limit | Decision |
| F15 | cleanup | Dead styles, a dead layout, unused parameters | `89035ac4` |

### G. Found while checking

| Id | Finding | Outcome |
| --- | --- | --- |
| G1 | One request was missing from the Insomnia file | `96594fd8` |
| G2 | A startup warning gave the wrong reason | `b9a96750`, and Decision |
| G3 | A database warning about ordering | No action: harmless |
| G4 | A task was ticked before the full suite had passed | Corrected |
| G5 | JavaScript tests and package safety check | No problem found |
| G6 | Same as F6, seen live | `87ed0639` |
| G7 | No favicon | `87ed0639` |
| G8 | The History tab scrolled the whole page | `58d660f0`, `b034a184` |
| G9 | Page loads ran into the request limit | `731cb8ec` |
| G10 | The encounter builder was too wide for a phone | `89035ac4` |
| G11 | The Library scrolls | Rejected: its specification says so |
| G12 | A dice test failed now and then | `b465398c` |
| G13 | Unlimited guessing of the admin key | `d5ddf0fe`, `fa6278b7` |
| G14 | The new History tab had broken the hero page's history grid | `b034a184` |
| G15 | The Members tab had the same layout problem as G8 | `b034a184` |

## Known limits that stay

- Arcane Shots, Runes and Elemental Disciplines are not asked for: the books on file give no list of options to read.
- A level 20 ability increase that was typed in by hand before may now count twice.
- Tough on an imported hero adds nothing for levels gained later.
- Someone guessing keys from your own address can also lock you out, for a minute at most.
- An open edit of an existing history entry is still lost when you switch tabs. The form for a new entry keeps its text.
- The names the chat uses to recognise creatures and spells refresh every 30 minutes, not at once after a book change.

## What was not covered

- Code read only partly: the text renderers and mappers of the 5etools import, the news client's size limits, and `docker-compose.prod`.
- Keycloak's realm settings and `appsettings.Production.json`, which I may not read.
- Answer quality of the chat: that needs an eval on the GPU. No prompt was changed, but the rule answers of three tools were (C7, C8, C9).
- Not seen live, only in tests or by reading: a party change reaching another user's open encounter panel (F3), and a real chat answer after
  the Enter fix (F2).
