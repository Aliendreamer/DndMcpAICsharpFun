# The chat answers Cosmere questions too

## Why

The four main Cosmere books are read and checked, but the chat can't use them: its search holds only D&D books, its tools are made for
D&D, and its persona says "You are a D&D 5e companion". This change teaches the one chat we have a second system (roadmap 68).

Owner, 2026-12-27: one persona. The basic persona stays the same; the system goes along with each prompt, and the part for that system
is added. The tools are per system, so the app always knows what may be called. The chat page gets a tab per system, each with its own
conversation; more systems (Daggerheart, for example) can follow later.

## What Changes

- **A tab per system on the chat page**, "D&D" and "Cosmere". Each tab has its own conversation, and its system goes with every message.
- **The persona is put together:** the basic text, plus the part of the tab's system.
- **Tools per system.** With D&D the chat has the tools of today. With Cosmere it has three of its own: search, one whole entry, and
  a full list of a kind. A tool of the other system is not offered and can't be called.
- **A search for the Cosmere books**, in a store of its own, filled from the checked entries with the admins' corrections.
- **Answers link to the book's page**, as D&D answers do.
- **A Cosmere set on Admin > Eval** with the 40 questions that are ready.

## Capabilities

### New Capabilities

- `chat-systems`: a tab and a conversation per system, and what the chat adds and offers for it.
- `cosmere-search`: the store and the tools for the Cosmere books.

### Modified Capabilities

- `full-chain-eval`: a question belongs to a system, and there is a Cosmere set.

## Non-goals

- Campaigns, heroes, dice and fights for Cosmere (A1 to A4). A Cosmere campaign will set the system by itself later.
- Tools that calculate (level-up, encounters) for Cosmere.
- The Cosmere tools for outside programs (`/mcp`).
- Cards with a Cosmere entry's numbers under an answer.
- The adventures and the smaller books.

## Impact

- **App:** the chat service, the chat page, the persona files, a new folder `Features/Cosmere/Search`, the Books tab, the Review page's
  save, Admin > Eval, the help page.
- **Database:** the system on each saved message and on the conversation notes; everything saved so far counts as D&D.
- **Search:** a new Qdrant collection. The two D&D collections are not touched.
- **D&D answers:** the model gets the same text and the same tools as today, letter for letter, and a test holds that.
- **GPU:** filling the search and each run of the 40 questions take minutes. Both wait for the owner's yes.
