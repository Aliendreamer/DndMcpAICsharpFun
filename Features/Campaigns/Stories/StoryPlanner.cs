using System.Globalization;

using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories;

/// <summary>A hero a story may name; <paramref name="OwnerPlays"/>: its player still plays in the campaign.</summary>
public sealed record StoryHero(long Id, long UserId, string Name, bool OwnerPlays);

/// <summary><paramref name="OpenSessionDate"/> is the day of the session that takes what happens now, if any.</summary>
public sealed record StoryContext(DateOnly Today, IReadOnlyList<StoryHero> Heroes, DateOnly? OpenSessionDate);

public enum StoryLineState { Ready, Asks, NotSaved }

/// <summary>One block as the preview shows it. <paramref name="Problem"/> says why it asks or is not saved.</summary>
public sealed record StoryLine(int Line, StoryTag Tag, StoryLineState State, string Text, string? Problem);

public sealed record StoryRoll(long HeroId, string Hero, string Label, int Total);

/// <summary>A history entry, note or roll to be made.</summary>
public sealed record StoryEntry(StoryTag Tag, string Title, string Body, StoryRoll? Roll);

/// <summary><paramref name="Today"/> is the day of whoever pasted the story, which is not always the server's.</summary>
public sealed record StoryPlan(DateOnly Today, DateOnly? Date, string Title, bool IntoOpenSession,
    IReadOnlyList<long> HeroIds, IReadOnlyList<StoryEntry> Entries, IReadOnlyList<StoryLine> Lines)
{
    public bool CanSave => Date is not null && Lines.All(l => l.State != StoryLineState.Asks);
}

/// <summary>Says what a story would make: names are matched and limits checked, nothing is guessed or dropped.</summary>
public static class StoryPlanner
{
    public const int TextMax = 50_000;

    private const string NoSession = "Start with a #session line: the date as year-month-day, then a title.";
    private const string SecondSession = "A story has one #session line.";
    private const string NoDate = "Give the date as year-month-day, like 2026-12-20.";
    private const string FutureDate = "That date is in the future.";
    public const string TooLong = "Keep the story to 50,000 characters.";
    private const string TextWouldBeLost = "The text under this line would be lost: put it under #history or #note.";
    private const string UnknownTag = "Unknown tag.";
    private const string NoTotal = "End the line with the total.";
    private const string NoHero = "Start the line with a hero's name.";
    private const string WordsTooLong = "Keep the words of a roll to 100 characters.";
    private const string NotYet = "Not saved yet.";
    private const string BeforeTags = "Text above the first tag is not saved.";
    private const string ChosenAtTable = "Into the open session: who is there is chosen on the Game table.";

    private static string Unknown(string name) => $"No hero is named {name}.";

    private static string Shared(string name) => $"More than one hero is named {name}.";

    private static string Left(string name) => $"{name}'s player no longer plays in the campaign.";

    public static StoryPlan Plan(Story story, StoryContext context, bool newSession)
    {
        var sessions = story.Blocks.Where(b => b.Tag == StoryTag.Session).ToList();
        var head = sessions.Count > 0 ? StoryParser.ReadSession(sessions[0].Head) : new SessionHead(null, "");
        var into = !newSession && head.Date is { } day && day == context.OpenSessionDate;
        var heroIds = new List<long>();
        var entries = new List<StoryEntry>();
        var lines = new List<StoryLine>();

        if (story.Before.Length > 0)
            lines.Add(new StoryLine(1, StoryTag.Unknown, StoryLineState.NotSaved, story.Before, BeforeTags));
        if (sessions.Count == 0)
            lines.Add(new StoryLine(1, StoryTag.Session, StoryLineState.Asks, "", NoSession));
        if (story.Before.Length + story.Blocks.Sum(b => b.Head.Length + b.Body.Length) > TextMax)
            lines.Add(new StoryLine(1, StoryTag.Unknown, StoryLineState.Asks, "", TooLong));

        foreach (var block in story.Blocks)
        {
            lines.Add(block.Tag switch
            {
                StoryTag.Session when block != sessions[0] => Asks(block, SecondSession),
                StoryTag.Session => Session(block, head, context.Today),
                StoryTag.With when into => Line(block, StoryLineState.NotSaved, WithBody(block), ChosenAtTable),
                StoryTag.With => With(block, context.Heroes, heroIds),
                StoryTag.History => Written(block, HistoryRepository.Validate(block.Head, block.Body), entries),
                StoryTag.Note => Written(block, NoteRepository.Validate(block.Head, block.Body), entries),
                StoryTag.Roll => Roll(block, context.Heroes, entries),
                StoryTag.Unknown => Asks(block, UnknownTag),
                _ => Line(block, StoryLineState.NotSaved, WithBody(block), NotYet),
            });
        }

        return new StoryPlan(
            context.Today, head.Date, head.Title, into, heroIds.Distinct().ToList(), entries, lines);
    }

    private static StoryLine Line(StoryBlock block, StoryLineState state, string text, string? problem) =>
        new(block.Line, block.Tag, state, text, problem);

    private static StoryLine Asks(StoryBlock block, string problem) =>
        Line(block, StoryLineState.Asks, WithBody(block), problem);

    private static string WithBody(StoryBlock block) =>
        block.Body.Length == 0 ? block.Head : $"{block.Head}\n{block.Body}";

    private static StoryLine Session(StoryBlock block, SessionHead head, DateOnly today)
    {
        var problem = head.Date is null ? NoDate
            : head.Date > today ? FutureDate
            : SessionRepository.Validate(head.Title) ?? (block.Body.Length > 0 ? TextWouldBeLost : null);
        return problem is null ? Line(block, StoryLineState.Ready, block.Head, null) : Asks(block, problem);
    }

    private static StoryLine With(StoryBlock block, IReadOnlyList<StoryHero> heroes, List<long> picked)
    {
        var problems = new List<string>();
        foreach (var name in StoryParser.ReadNames(block.Head))
        {
            var named = heroes.Where(h => string.Equals(h.Name.Trim(), name, StringComparison.OrdinalIgnoreCase)).ToList();
            if (named.Count == 0) problems.Add(Unknown(name));
            else if (named.Count > 1) problems.Add(Shared(name));
            else if (!named[0].OwnerPlays) problems.Add(Left(named[0].Name));
            else picked.Add(named[0].Id);
        }

        if (block.Body.Length > 0) problems.Add(TextWouldBeLost);
        return problems.Count == 0
            ? Line(block, StoryLineState.Ready, block.Head, null)
            : Asks(block, string.Join(" ", problems));
    }

    /// <summary>A history entry or a note: the head is its title, the rest its text.</summary>
    private static StoryLine Written(StoryBlock block, string? problem, List<StoryEntry> entries)
    {
        if (problem is not null) return Asks(block, problem);
        entries.Add(new StoryEntry(block.Tag, block.Head, block.Body, null));
        return Line(block, StoryLineState.Ready, WithBody(block), null);
    }

    private static StoryLine Roll(StoryBlock block, IReadOnlyList<StoryHero> heroes, List<StoryEntry> entries)
    {
        var (subject, total) = StoryParser.ReadRoll(block.Head);
        if (total is not { } rolled) return Asks(block, NoTotal);

        // The longest name the line starts with, as a whole word: "Mira the Red Stealth" is not Mira's.
        var named = heroes
            .Select(h => (Hero: h, Name: h.Name.Trim()))
            .Where(h => h.Name.Length > 0 && subject.StartsWith(h.Name, StringComparison.OrdinalIgnoreCase)
                && (subject.Length == h.Name.Length || char.IsWhiteSpace(subject[h.Name.Length])))
            .GroupBy(h => h.Name.Length)
            .MaxBy(g => g.Key)
            ?.ToList();
        if (named is null) return Asks(block, NoHero);
        var (hero, name) = named[0];
        if (named.Count > 1) return Asks(block, Shared(name));

        var label = subject[name.Length..].Trim();
        if (label.Length > RollService.MaxPurposeLength) return Asks(block, WordsTooLong);
        if (block.Body.Length > 0) return Asks(block, TextWouldBeLost);

        entries.Add(new StoryEntry(StoryTag.Roll, label, "", new StoryRoll(hero.Id, name, label, rolled)));
        var text = string.Join(" · ", new[] { name, label, rolled.ToString(CultureInfo.InvariantCulture) }
            .Where(part => part.Length > 0));
        return Line(block, StoryLineState.Ready, text, null);
    }
}