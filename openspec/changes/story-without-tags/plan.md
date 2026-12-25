# Story Without Tags Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development, task by task.

**Goal:** A plain text becomes a tagged story that the DM reviews; the words stay the DM's.

**Architecture:** Pure code cuts the text and builds the result; the model only answers with paragraph numbers and facts, which
are checked against the text. **Spec:** `design.md` and `specs/` beside this file decide when this plan is unclear.

**Order:** one agent, Tasks 1 and 2, at the same time as Task 3 of `story-hero-changes`. It does not touch `StoryPlanner`,
`StoryRepository` or `StoryParser`; in `StoryPanel.razor` it adds one component line.

## Global Constraints

Those of `openspec/changes/story-hero-changes/plan.md`. Also: no call of the real model in a test or by an agent.

## Review Focus

- A text of one paragraph of 20,000 characters: cut at line ends or sentences, still complete and in order.
- `\r\n`, blank lines and a line that starts with `#1` come back as they were (D5 aside).
- Two heroes, one called "Red" and one "Mira the Red": the longest whole name wins.
- A number inside another one ("17" in "170") is not that number.
- Cancel or leaving the page stops the request; a late answer changes nothing.

### Task 1: Sorting

**Files:** create `Features/Campaigns/Stories/Tagging/StoryPieces.cs`, `StoryAnswer.cs`, `StoryTagger.cs`,
`StoryTaggingService.cs`; modify `Extensions/ChatExtensions.cs` (a client of its own with recorded text off); tests
`Campaign/StoryTaggerTests.cs`, `Campaign/StoryTaggingServiceTests.cs` (a fake `IChatClient`).

```csharp
public sealed record StoryPiece(int First, IReadOnlyList<string> Paragraphs);
public static class StoryPieces { public const int PieceMax = 6_000; public static IReadOnlyList<StoryPiece> Cut(string text); }
public enum StoryPart { History, Note }
public sealed record AnswerPart(StoryPart Kind, string Title, int From, int To);
public sealed record AnswerFact(int Paragraph, StoryTag Kind, string? Hero, int? Number, string? Words);
public sealed record StoryAnswer(string? Title, IReadOnlyList<AnswerPart> Parts, IReadOnlyList<AnswerFact> Facts); // Read: null when unreadable
public sealed record TaggedStory(string Text, int Unclear, int Unreadable);
public static class StoryTagger { public static TaggedStory Build(IReadOnlyList<(StoryPiece Piece, StoryAnswer? Answer)> answers, IReadOnlyList<string> heroes); }
public enum TaggingResult { Done, NotAllowed, TooMany, TooSlow, Unavailable }
public sealed class StoryTaggingService
{
    public Task<(TaggingResult Result, TaggedStory? Story)> TagAsync(long userId, long campaignId, string text, IProgress<(int Part, int Of)>? progress, CancellationToken ct);
}
```

The lines it writes are exactly those of D1 in `story-hero-changes/design.md`.

- [ ] Tests: whatever the answer, all paragraphs once and in order (a table of bad answers); facts kept and dropped; date and
  names; the result reads back through `StoryParser` with the expected tags; who may; the limit; cancel; the client records no
  text while `AiSensitiveData` is on.
- [ ] Commit `feat(story): sort a plain story into tags`.

### Task 2: Page

**Files:** create `CompanionUI/Components/StoryTagPanel.razor`; modify `StoryPanel.razor` (one line), `SessionText.cs`; test
`Components/StoryTagPanelTests.cs`.

- [ ] Tests: shown only without tags; the result lands in the box and "Back to my text" undoes it; text typed meanwhile is
  never replaced.
- [ ] Commit `feat(story): find the tags on the Sessions tab`.

### Task 3: Finish (coordinator)

- [ ] With `story-hero-changes`.
