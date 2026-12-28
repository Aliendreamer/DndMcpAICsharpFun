using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories;

/// <summary>A hero a story may name; <paramref name="OwnerPlays"/>: its player still plays in the campaign.</summary>
public sealed record StoryHero(long Id, long UserId, string Name, bool OwnerPlays);

/// <summary><paramref name="OpenSessionDate"/> is the day of the session that takes what happens now, if any.</summary>
public sealed record StoryContext(DateOnly Today, IReadOnlyList<StoryHero> Heroes, DateOnly? OpenSessionDate)
{
    /// <summary>What each hero is before the story; every hero a change can name.</summary>
    public IReadOnlyList<StoryHeroNow> Now { get; init; } = [];

    /// <summary>The heroes who joined the open session.</summary>
    public IReadOnlyCollection<long> Joined { get; init; } = [];

    /// <summary>Only what the DM touched, by the key of a change.</summary>
    public IReadOnlyDictionary<string, bool> Ticks { get; init; } = new Dictionary<string, bool>();

    public ItemNames Names { get; init; } = ItemNames.None;

    public GameSystem Game { get; init; } = GameSystem.Dnd;
}

/// <summary>What one line puts into the party's stash. <paramref name="After"/> says it in words.</summary>
public sealed record StoryStashRow(
    string Key, int Line, Coins Coins, IReadOnlyList<StoryItem> Items, string After, bool Ticked, string? Notice);

public enum StoryLineState { Ready, Asks, NotSaved }

/// <summary>One block as the preview shows it. <paramref name="Problem"/> says why it asks or is not saved.</summary>
public sealed record StoryLine(int Line, StoryTag Tag, StoryLineState State, string Text, string? Problem);

public sealed record StoryRoll(long HeroId, string Hero, string Label, int Total);

/// <summary>A history entry, note or roll to be made.</summary>
public sealed record StoryEntry(StoryTag Tag, string Title, string Body, StoryRoll? Roll, StoryFight? Fight = null);

/// <summary><paramref name="Today"/> is the day of whoever pasted the story, which is not always the server's.</summary>
public sealed record StoryPlan(DateOnly Today, DateOnly? Date, string Title, bool IntoOpenSession,
    IReadOnlyList<long> HeroIds, IReadOnlyList<StoryEntry> Entries, IReadOnlyList<StoryLine> Lines)
{
    public bool CanSave => Date is not null && Lines.All(l => l.State != StoryLineState.Asks);

    /// <summary>One change of one hero each, in the order of the text.</summary>
    public IReadOnlyList<StoryChangeRow> Changes { get; init; } = [];

    /// <summary>What the ticked changes leave each touched hero with, and what is added to it.</summary>
    public IReadOnlyList<StoryHeroResult> Results { get; init; } = [];

    public IReadOnlyList<StoryStashRow> Stash { get; init; } = [];

    /// <summary>The fights to be made, in the order of the text.</summary>
    public IReadOnlyList<StoryFight> Fights => [.. Entries.Select(e => e.Fight).OfType<StoryFight>()];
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
    private const string BeforeTags = "Text above the first tag is not saved.";
    private const string ChosenAtTable = "Into the open session: who is there is chosen on the Game table.";

    private static string Unknown(string name) => $"No hero is named {name}.";

    private static string Shared(string name) => $"More than one hero is named {name}.";

    private static string Left(string name) => $"{name}'s player no longer plays in the campaign.";

    private const string NoAmount = "End the line with 1 to 1,000,000 experience points.";
    private const string EachOrShared = "Say each or shared before the amount, or a hero's name.";
    private const string NobodyNamed = "Say who was there with a #with line.";
    private const string NobodyJoined = "Nobody has joined the open session.";
    private const string NoShare = "That is less than 1 experience point each.";
    private const string NoUse = "Say what was used after the name.";
    private const string OnlyWriting = "This campaign takes history and notes from a story, nothing about heroes or fights.";

    private static bool Takes(GameSystem game, StoryTag tag) => game == GameSystem.Dnd
        || tag is StoryTag.Session or StoryTag.History or StoryTag.Note or StoryTag.Unknown;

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

        // Before the rest: "#xp each" may stand above the line that says who was there.
        var withs = story.Blocks.Where(b => b.Tag == StoryTag.With && Takes(context.Game, b.Tag)).ToDictionary(b => b.Line, b => into
            ? Line(b, StoryLineState.NotSaved, WithBody(b), ChosenAtTable)
            : With(b, context.Heroes, heroIds));
        var there = into ? context.Joined.ToHashSet() : heroIds.ToHashSet();
        var found = new Found(
            context, context.Heroes.Where(h => there.Contains(h.Id)).ToList(), into ? NobodyJoined : NobodyNamed);

        var fights = StoryFights.Read(story, context.Heroes);

        foreach (var block in story.Blocks)
        {
            lines.Add(block.Tag switch
            {
                var tag when !Takes(context.Game, tag) =>
                    Line(block, StoryLineState.NotSaved, WithBody(block), OnlyWriting),
                StoryTag.Session when block != sessions[0] => Asks(block, SecondSession),
                StoryTag.Session => Session(block, head, context.Today),
                StoryTag.With => withs[block.Line],
                StoryTag.History => Written(block, HistoryRepository.Validate(block.Head, block.Body), entries),
                StoryTag.Note => Written(block, NoteRepository.Validate(block.Head, block.Body), entries),
                StoryTag.Roll => Roll(block, context.Heroes, entries),
                StoryTag.Hp => Changed(block, StoryHeads.Hp(block.Head), found),
                StoryTag.Spent => Changed(block, StoryHeads.Spent(block.Head), found),
                StoryTag.Use => Use(block, found),
                StoryTag.Xp => Xp(block, found),
                StoryTag.Treasure => Treasure(block, found),
                StoryTag.Fight or StoryTag.Fighters or StoryTag.Round or StoryTag.End =>
                    Fought(block, fights, entries, found),
                StoryTag.Unknown => Asks(block, UnknownTag),
                _ => throw new ArgumentOutOfRangeException(nameof(story), block.Tag, "Unknown tag."),
            });
        }

        var (rows, results) = StoryChanges.Work(
            found.Changes, context.Now, head.Date ?? context.Today, context.Ticks, context.Names);

        // A line none of whose changes can be made is not saved; its changes say why. A fight is saved all the same.
        var refused = rows.Where(r => r.Of.Change is not StoryChange.Fight).GroupBy(r => r.Of.Line).Where(g => g.All(r => r.Problem is not null))
            .Select(g => g.Key).ToHashSet();
        return new StoryPlan(
            context.Today, head.Date, head.Title, into, heroIds.Distinct().ToList(), entries,
            [.. lines.Select(l => refused.Contains(l.Line) && l.State == StoryLineState.Ready
                ? l with { State = StoryLineState.NotSaved }
                : l)])
        {
            Changes = rows,
            Results = results,
            Stash = found.Stash,
        };
    }

    /// <summary>What the lines about heroes and the stash collect. <paramref name="There"/>: who was there.</summary>
    private sealed record Found(StoryContext Context, IReadOnlyList<StoryHero> There, string NobodyThere)
    {
        public List<StoryHeroChange> Changes { get; } = [];

        public List<StoryStashRow> Stash { get; } = [];

        public void Add(StoryBlock block, long heroId, StoryChange change) =>
            Changes.Add(new StoryHeroChange($"{block.Line}:{heroId}", block.Line, heroId, change));
    }

    private static StoryLine Ready(StoryBlock block) => Line(block, StoryLineState.Ready, WithBody(block), null);

    /// <summary>A line of a fight. The #fight line makes the entry and holds its heroes' changes.</summary>
    private static StoryLine Fought(StoryBlock block, StoryFightsRead fights, List<StoryEntry> entries, Found found)
    {
        if (fights.Fights.FirstOrDefault(f => f.Line == block.Line) is { } fight)
        {
            entries.Add(new StoryEntry(StoryTag.Fight, fight.Name, "", null, fight));
            foreach (var hero in fight.HeroSteps)
                found.Add(block, hero.HeroId, new StoryChange.Fight(hero.Steps));
        }

        return fights.Problems.TryGetValue(block.Line, out var problem) ? Asks(block, problem) : Ready(block);
    }

    /// <summary>The hero of exactly that name, or why there is none.</summary>
    private static (StoryHero? Hero, string? Problem) Whole(string name, IReadOnlyList<StoryHero> heroes)
    {
        var named = heroes.Where(h => string.Equals(h.Name.Trim(), name, StringComparison.OrdinalIgnoreCase)).ToList();
        return named.Count switch
        {
            0 => (null, name.Length == 0 ? NoHero : Unknown(name)),
            1 => (named[0], null),
            _ => (null, Shared(name)),
        };
    }

    /// <summary>The hero whose name the line starts with, the longest one, and the words after it.</summary>
    private static (StoryHero? Hero, string After, string? Problem) Longest(
        string subject, IReadOnlyList<StoryHero> heroes)
    {
        // As a whole word: "Mira the Red Stealth" is not Mira's.
        var named = heroes
            .Select(h => (Hero: h, Name: h.Name.Trim()))
            .Where(h => h.Name.Length > 0 && subject.StartsWith(h.Name, StringComparison.OrdinalIgnoreCase)
                && (subject.Length == h.Name.Length || char.IsWhiteSpace(subject[h.Name.Length])))
            .GroupBy(h => h.Name.Length)
            .MaxBy(g => g.Key)
            ?.ToList();
        if (named is null) return (null, "", NoHero);
        var (hero, name) = named[0];
        return named.Count > 1 ? (null, "", Shared(name)) : (hero, subject[name.Length..].Trim(), null);
    }

    /// <summary>A tag whose head names one hero and one change.</summary>
    private static StoryLine Changed(
        StoryBlock block, (string Subject, StoryChange? Change, string? Problem) read, Found found)
    {
        if (read.Change is not { } change) return Asks(block, read.Problem!);
        var (hero, problem) = Whole(read.Subject, found.Context.Heroes);
        if (hero is null) return Asks(block, problem!);
        if (block.Body.Length > 0) return Asks(block, TextWouldBeLost);
        found.Add(block, hero.Id, change);
        return Ready(block);
    }

    private static StoryLine Use(StoryBlock block, Found found)
    {
        var (subject, change, problem) = StoryHeads.Use(block.Head);
        if (change is not StoryChange.Uses uses) return Asks(block, problem!);
        var (hero, rest, noHero) = Longest(subject, found.Context.Heroes);
        if (hero is null) return Asks(block, noHero!);
        if (rest.Length == 0) return Asks(block, NoUse);
        if (block.Body.Length > 0) return Asks(block, TextWouldBeLost);
        found.Add(block, hero.Id, uses with { Name = rest });
        return Ready(block);
    }

    private static StoryLine Xp(StoryBlock block, Found found)
    {
        var head = StoryHeads.Xp(block.Head);
        if (head.Amount is not { } amount) return Asks(block, NoAmount);
        if (block.Body.Length > 0) return Asks(block, TextWouldBeLost);

        if (head.To == XpTo.Hero)
        {
            var (hero, problem) = Whole(head.Subject, found.Context.Heroes);
            if (hero is null) return Asks(block, problem!);
            found.Add(block, hero.Id, new StoryChange.Experience(amount));
            return Ready(block);
        }

        if (head.To == XpTo.Unsaid) return Asks(block, EachOrShared);
        if (found.There.Count == 0) return Asks(block, found.NobodyThere);
        var each = head.To == XpTo.Shared ? StoryChanges.Share(amount, found.There.Count) : amount;
        if (each == 0) return Line(block, StoryLineState.NotSaved, WithBody(block), NoShare);
        foreach (var hero in found.There)
            found.Add(block, hero.Id, new StoryChange.Experience(each));
        return Ready(block);
    }

    private static StoryLine Treasure(StoryBlock block, Found found)
    {
        var read = StoryHeads.Treasure(block.Head, block.Body);
        if (read.Problem is not null) return Asks(block, read.Problem);

        var named = read.Items.Select(i => (Item: i, Book: StoryChanges.Named(i.Name, found.Context.Names))).ToList();
        var open = named.Select(n => n.Book.Problem).OfType<string>().ToList();
        if (open.Count > 0) return Asks(block, string.Join(" ", open));

        if (!read.Party)
        {
            var (hero, problem) = Whole(read.Subject, found.Context.Heroes);
            if (hero is null) return Asks(block, problem!);
            found.Add(block, hero.Id, new StoryChange.Treasure(read.Coins, read.Items));
            return Ready(block);
        }

        List<StoryItem> items = [.. named.Select(n => n.Item with { Name = n.Book.Name })];
        var unknown = named.Where(n => !n.Book.Known).Select(n => n.Book.Name).ToList();
        var key = $"{block.Line}:party";
        var coins = RewardLog.Text(read.Coins);
        var after = string.Join(", ", items
            .Select(i => i.Quantity > 1 ? $"{i.Name} x{i.Quantity}" : i.Name)
            .Prepend(coins)
            .Where(part => part.Length > 0));
        found.Stash.Add(new StoryStashRow(
            key, block.Line, read.Coins, items, after,
            found.Context.Ticks.TryGetValue(key, out var ticked) ? ticked : unknown.Count == 0,
            unknown.Count > 0 ? $"Not in the books: {string.Join(", ", unknown)}." : null));
        return Ready(block);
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

        var (hero, label, noHero) = Longest(subject, heroes);
        if (hero is null) return Asks(block, noHero!);
        var name = hero.Name.Trim();

        if (label.Length > RollService.MaxPurposeLength) return Asks(block, WordsTooLong);
        if (block.Body.Length > 0) return Asks(block, TextWouldBeLost);

        entries.Add(new StoryEntry(StoryTag.Roll, label, "", new StoryRoll(hero.Id, name, label, rolled)));
        var text = string.Join(" · ", new[] { name, label, rolled.ToString(CultureInfo.InvariantCulture) }
            .Where(part => part.Length > 0));
        return Line(block, StoryLineState.Ready, text, null);
    }
}