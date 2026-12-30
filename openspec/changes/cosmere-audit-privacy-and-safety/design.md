# Design

## Context

See proposal.md. A record's id is made from the book's words, and a parse error's message quotes the file.

## Goals / Non-Goals

**Goals:** the five fixes, each the smallest that holds.

**Non-Goals:** recognising a magazine by its file; changing the D&D reader's messages.

## Decisions

- **Logs:** drop the record id and the exception object; keep the book's slug and the error's type. The reader's job error for a Cosmere
  book is the type and the file and line where it was raised; a D&D book keeps its message. A hash of the id was the alternative, and
  nobody would look one up.
- **Magazine title:** registration refuses a Cosmere title whose slug contains `chasmfiend` and is not one of the two known slugs, and
  names them, unless the whole book is added as an adventure (then all of it is hidden anyway). Recognising the file by its hash would break with every new printing.
- **Catalog:** only a file that can't be parsed is remembered as empty. Any other failure returns nothing and remembers nothing.
- **Purge:** the three types go into `GlobalEntityTypes`; the rows already leave with their campaign.

## Risks / Trade-offs

- [A broken database is asked again at each question] → it is one query per book, and the chat already needs the database.
- [Less to read in a log] → the slug, type and line are enough to reproduce on the file.
