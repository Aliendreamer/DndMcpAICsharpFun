# Design

## Context

- `EncounterAdvisor` shows the pattern: one small prompt on the app's `IChatClient`, no tools, no persona, JSON back, never
  logged. The chat's client records prompts in traces when `OpenTelemetry:AiSensitiveData` is on.
- The model is small (8B, 16k tokens of context). It invents and drops things when it has to rewrite text.

## Decisions

**D1. The model points, the app writes.** `StoryPieces` cuts the text into numbered paragraphs. The model answers with JSON:
parts (`history` or `note`, a title, from and to paragraph) and facts (paragraph, kind, hero, amount, words). `StoryTagger`
builds the tagged text from the original paragraphs. No sentence of the model gets into the story, except titles.

**D2. Nothing is lost, and what is unclear stays private.** Every paragraph ends up in exactly one part, in the order of the
text. Backward ranges are cut to fit; where a note and a history part overlap, the note wins. Paragraphs that the model forgot
become a `#note` of their own at their place, and so does a whole piece whose answer can't be read: everyone reads `#history`,
only the DM reads a `#note`. The page says that some paragraphs were not sorted.

**D3. A fact must stand in its paragraph.** `#roll`, `#hp`, `#spent`, `#use`, `#xp` and `#treasure` lines are made only when
the hero is one of the campaign's and named in that paragraph (or, for `#xp` and party treasure, nobody is needed), and the
number or the item's name stands there. Otherwise the fact is dropped and counted: "3 things were not clear". So is a fact
of a paragraph that is a `#note`, because everyone reads rolls, experience and treasure in the log. A line from a
fact stands right after its part. `#xp` is always `#xp 300`, so the preview asks for "each" or "shared" unless the text says it.

**D4. The date is not guessed.** Only a date written as year-month-day in the text is used. Otherwise the line is
`#session` with the title only and the preview asks for the date. `#with` names the campaign's heroes that the text names.
Both are taken from `#history` paragraphs only, and a title of the model is used only when no paragraph of its piece is a
`#note`, because everyone who can open the campaign reads them.

**D5. A `#` of the text itself** at the start of a line would become a tag, so a space is put before it.

**D6. When it is offered.** The button shows when the text has no known tag. The result replaces the text; "Back to my text"
brings the original back until the DM types or saves. Nothing is saved by it.

**D7. Size and time.** Pieces of at most 6,000 characters, cut between paragraphs, one after another, with "part 2 of 5" and a
Cancel button; at most 2 minutes for a piece. One run counts as one message of the chat's limit per user. While a map is
drawn it waits like the chat.

**D8. No trace of the text.** The tagger has its own client without recorded prompts, whatever the setting says. Errors are
logged by type only. The story and the hero names are given to the model as data in blocks of their own, only the names that
stand in the piece are sent, and what comes back is only numbers, titles and names that are checked.

**D9. Who.** The same people as the story itself: the Owner and Co-DMs of a live campaign, asked on the server.

## Risks

- A secret of the DM may land in `#history`, which everyone reads. The page says so beside the result, and paragraphs the
  model is unsure about become `#note`.
- The quality depends on the small model; a few real stories decide whether the prompt is good enough (asks the owner before
  using the graphics card).
