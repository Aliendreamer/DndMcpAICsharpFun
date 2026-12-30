using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <summary>What the hero page changes of a sheet between two levels. Attributes, ranks and talents aren't here: a level
/// gives them.</summary>
/// <param name="Reached">The names of the powers whose goal is reached.</param>
public sealed record SheetEdit(
    string Purpose, string Obstacle, IReadOnlyList<CosmereGoal> Goals, string Connections, string Notes,
    IReadOnlyList<CosmereItem> Equipment, string? Form, int Ideals, IReadOnlyList<string> Reached,
    IReadOnlyDictionary<CosmereNumber, int> Adjustments)
{
    public static SheetEdit Of(CosmereSheet sheet) => new(
        sheet.Purpose, sheet.Obstacle, sheet.Goals, sheet.Connections, sheet.Notes, sheet.Equipment, sheet.Form, sheet.Ideals,
        [.. sheet.Powers.Where(p => p.Full).Select(p => p.Name)], sheet.Adjustments);
}

/// <param name="Problems">Why nothing was saved; empty when it was.</param>
public sealed record HeroSaved(IReadOnlyList<string> Problems)
{
    public static readonly HeroSaved Done = new([]);
}

/// <summary>What the hero page's changes do to a sheet and to what the hero has. Pure.</summary>
public static class HeroEditRules
{
    public const int LongestText = 4000;
    public const int LongestLine = 200;
    public const int MostGoals = 30;
    public const int MostItems = 200;
    public const int MostOfAnItem = 9999;
    public const int MostByHand = 99;
    public const int MostMarked = 30;
    public const decimal MostMoney = 9_999_999m;

    /// <summary>The powers that wait for a goal, or reached it.</summary>
    public static IReadOnlyList<CosmerePower> Powers(CosmereSheet sheet, HeroRulebook book, int? era)
    {
        var gains = CosmereSheetRules.Active(sheet, book.Rules).SelectMany(e => e.Powers ?? []).ToList();
        return
        [
            .. gains.SelectMany(g => g.Of
                    .Where(p => g.FullAtOnce?.Contains(p) != true && SheetCheck.InEra(book, p, era))
                    .Where(p => g.Choose is null || sheet.Powers.Any(own => own.Name == p)))
                .Distinct().Select(p => new CosmerePower(p, sheet.Powers.Any(own => own.Name == p && own.Full))),
        ];
    }

    /// <summary>The sheet with the edit in it, and what is wrong with the edit. What was wrong before is not named again,
    /// or a hero a book prints differently could never be saved.</summary>
    public static (CosmereSheet Sheet, IReadOnlyList<string> Problems) Apply(CosmereSheet sheet, SheetEdit edit, HeroRulebook book, int? era)
    {
        var after = sheet with
        {
            Purpose = edit.Purpose.Trim(),
            Obstacle = edit.Obstacle.Trim(),
            Goals = [.. edit.Goals.Select(g => g with { Text = g.Text.Trim() }).Where(g => g.Text.Length > 0)],
            Connections = edit.Connections.Trim(),
            Notes = edit.Notes.Trim(),
            Equipment = [.. edit.Equipment.Select(i => i with { Name = i.Name.Trim() })],
            Form = string.IsNullOrEmpty(edit.Form) ? null : edit.Form,
            Ideals = edit.Ideals,
            Adjustments = edit.Adjustments.Where(a => a.Value != 0).ToDictionary(),
        };
        after = after with { Powers = Reached(after, edit.Reached, book, era) };

        List<string> problems = [];
        problems.AddRange(StoryProblems(after));
        if (after.Equipment.Count > MostItems) problems.Add($"There can be {MostItems} items at most.");
        if (after.Equipment.Any(i => i.Name.Length is 0 or > LongestLine)) problems.Add("Each item needs a name, and not a very long one.");
        if (after.Equipment.Any(i => i.Quantity is < 1 or > MostOfAnItem)) problems.Add($"Of each item there are 1 to {MostOfAnItem}.");
        if (after.Equipment.Any(i => i.RecordId is { } id && !book.Records.ContainsKey(id))) problems.Add("One item isn't in the book.");
        if (after.Equipment.Count(i => i.Worn && IsArmor(i, book)) > 1) problems.Add("Only one suit of armor can be worn.");
        if (after.Adjustments.Values.Any(a => Math.Abs(a) > MostByHand)) problems.Add($"A number can be changed by {MostByHand} at most.");
        if (edit.Reached.Except(after.Powers.Where(p => p.Full).Select(p => p.Name)).Any()) problems.Add("The hero doesn't have this power.");
        problems.AddRange(SheetCheck.Of(after, book, era).Problems.Except(SheetCheck.Of(sheet, book, era).Problems));
        return (after, problems);
    }

    /// <summary>What is wrong with the texts and goals a player types; asked by an edit and by a new hero.</summary>
    public static IEnumerable<string> StoryProblems(CosmereSheet sheet)
    {
        if (new[] { sheet.Purpose, sheet.Obstacle, sheet.Connections, sheet.Notes }.Any(t => t.Length > LongestText))
            yield return $"A text can have {LongestText} characters at most.";
        if (sheet.Goals.Count > MostGoals || sheet.Goals.Any(g => g.Text.Length > LongestLine || g.Marks is < 0 or > CosmereGoal.Reached))
            yield return $"There can be {MostGoals} goals at most, each {LongestLine} characters long and with 0 to {CosmereGoal.Reached} marks.";
    }

    public static bool IsArmor(CosmereItem item, HeroRulebook book) =>
        item.RecordId is { } id && book.Records.GetValueOrDefault(id)?.Kind == HeroRecords.Armor;

    /// <summary>What the hero has, kept within what it can have at most.</summary>
    public static HeroValues Within(HeroValues values, WorkedSheet worked)
    {
        int Most(CosmereNumber number, int now) => Math.Clamp(now, 0, worked.Numbers[number].Amount ?? now);
        return values with
        {
            Health = Most(CosmereNumber.Health, values.Health),
            Focus = Most(CosmereNumber.Focus, values.Focus),
            Investiture = Most(CosmereNumber.Investiture, values.Investiture),
            Money = Math.Clamp(values.Money, 0m, MostMoney),
        };
    }

    // A chosen power stays with its mark changed; one of those a talent gives all of is kept only once its goal is reached.
    private static IReadOnlyList<CosmerePower> Reached(CosmereSheet sheet, IReadOnlyList<string> reached, HeroRulebook book, int? era)
    {
        var own = sheet.Powers.Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        var chosen = CosmereSheetRules.Active(sheet, book.Rules).SelectMany(e => e.Powers ?? [])
            .Where(g => g.Choose is not null).SelectMany(g => g.Of).ToHashSet(StringComparer.Ordinal);
        var waiting = Powers(sheet, book, era).Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        return
        [
            .. sheet.Powers.Where(p => chosen.Contains(p.Name) || !waiting.Contains(p.Name) || reached.Contains(p.Name))
                .Select(p => waiting.Contains(p.Name) ? p with { Full = reached.Contains(p.Name) } : p),
            .. waiting.Where(p => !own.Contains(p) && reached.Contains(p)).Select(p => new CosmerePower(p, true)),
        ];
    }
}

/// <summary>Saves what the hero page changes, checked again here.</summary>
public sealed class HeroDesk(CosmereHeroes books, CosmereHeroRepository heroes)
{
    public const string EditLabel = "Edited";
    public const string PlanLabel = "Build plan";
    public const string Gone = "This hero can't be changed by you, or it is gone.";
    public const string Unreadable = "This hero's sheet can't be read, so nothing is saved over it.";
    public const string NotEnough = "The hero doesn't have that much money.";

    public async Task<HeroSaved> EditAsync(long heroId, long basedOn, SheetEdit edit, CancellationToken ct)
    {
        if (await heroes.GetAsync(heroId, ct) is not { } hero) return new([Gone]);
        if (hero.Version.Sheet.Unreadable) return new([Unreadable]);
        if (hero.Version.Id != basedOn) throw new HeroChangedException();
        if (await books.RulebookAsync(hero.Hero.World!.Value, ct) is not { } book) return new([CosmereHeroes.NoBook]);

        var (sheet, problems) = HeroEditRules.Apply(hero.Version.Sheet, edit, book, hero.Hero.Era);
        if (problems.Count > 0) return new(problems);
        return await heroes.SaveAsync(heroId, basedOn, sheet, EditLabel, Values(hero.Version.Sheet, sheet, book), ct)
            ? HeroSaved.Done : new([Gone]);
    }

    /// <summary>The Owner's or a Co-DM's correction of someone else's hero, by the rules of an edit, with its entry in the
    /// History.</summary>
    /// <param name="day">The DM's own day, the entry's date.</param>
    public async Task<HeroSaved> CorrectAsync(long heroId, long basedOn, SheetEdit edit, string reason, DateOnly day, CancellationToken ct)
    {
        if (await heroes.GetAsync(heroId, ct) is not { } hero) return new([Gone]);
        if (hero.Version.Id != basedOn) return new([CorrectionMessages.Of(CorrectionResult.Stale)!]);
        if (hero.Version.Sheet.Unreadable) return new([Unreadable]);
        // They may not see the hero's secret items any more, so what they send lacks them.
        if (hero.Version.Sheet.Filtered) return new([CorrectionMessages.Of(CorrectionResult.NotAllowed)!]);
        if (await books.RulebookAsync(hero.Hero.World!.Value, ct) is not { } book) return new([CosmereHeroes.NoBook]);

        var old = hero.Version.Sheet;
        var (sheet, problems) = HeroEditRules.Apply(old, edit, book, hero.Hero.Era);
        if (problems.Count > 0) return new(problems);
        var result = await heroes.CorrectAsync(
            hero.Hero, basedOn, sheet, Values(old, sheet, book), CosmereChanges.Texts(old, sheet, book, reason), day, ct);
        return CorrectionMessages.Of(result) is { } refusal ? new([refusal]) : HeroSaved.Done;
    }

    // A goal reached raises what the hero has with its maximum; another form or a number set by hand only sets a new limit.
    private static Func<HeroValues, HeroValues> Values(CosmereSheet old, CosmereSheet sheet, HeroRulebook book)
    {
        var (before, reached, worked) = (CosmereSheetRules.Work(old, book),
            CosmereSheetRules.Work(old with { Powers = sheet.Powers, Ideals = sheet.Ideals }, book), CosmereSheetRules.Work(sheet, book));
        return v => HeroEditRules.Within(HeroLevels.Risen(v, before, reached), worked);
    }

    /// <summary>Takes the next level, everything chosen, or nothing.</summary>
    /// <exception cref="HeroChangedException">Someone saved another version since.</exception>
    public async Task<HeroSaved> LevelAsync(long heroId, long basedOn, LevelPicks picks, CancellationToken ct)
    {
        if (await heroes.GetAsync(heroId, ct) is not { } hero) return new([Gone]);
        if (hero.Version.Sheet.Unreadable) return new([Unreadable]);
        if (hero.Version.Id != basedOn) throw new HeroChangedException();
        if (await books.RulebookAsync(hero.Hero.World!.Value, ct) is not { } book) return new([CosmereHeroes.NoBook]);

        var plan = HeroLevels.Plan(hero.Version.Sheet, picks, book, hero.Hero.Era);
        if (!plan.Ready) return new([.. plan.Problems, .. plan.Open]);
        var (before, after) = (CosmereSheetRules.Work(hero.Version.Sheet, book), CosmereSheetRules.Work(plan.After, book));
        return await heroes.SaveAsync(
            heroId, basedOn, plan.After, $"Level {plan.After.Level}", v => HeroLevels.Risen(v, before, after), ct) ? HeroSaved.Done : new([Gone]);
    }

    /// <summary>Saves which talents the player wants later, the most wanted first.</summary>
    /// <exception cref="HeroChangedException">Someone saved another version since.</exception>
    public async Task<HeroSaved> MarkAsync(long heroId, long basedOn, IReadOnlyList<string> marked, CancellationToken ct)
    {
        if (await heroes.GetAsync(heroId, ct) is not { } hero) return new([Gone]);
        if (hero.Version.Sheet.Unreadable) return new([Unreadable]);
        if (hero.Version.Id != basedOn) throw new HeroChangedException();
        if (await books.RulebookAsync(hero.Hero.World!.Value, ct) is not { } book) return new([CosmereHeroes.NoBook]);

        marked = [.. marked.Distinct()];
        if (marked.Count > HeroEditRules.MostMarked) return new([$"{HeroEditRules.MostMarked} talents can be marked at most."]);
        if (marked.Any(id => book.Records.GetValueOrDefault(id)?.Kind != HeroRecords.Talent)) return new(["One talent isn't in the book."]);
        return await heroes.SaveAsync(heroId, basedOn, hero.Version.Sheet with { Marked = marked }, PlanLabel, v => v, ct) ? HeroSaved.Done : new([Gone]);
    }

    /// <summary>Adds to or takes from one value; it stops at 0 and at the most the hero can have.</summary>
    /// <returns>What the hero has then; null when the caller may not change it or the handbook is missing.</returns>
    public async Task<HeroValues?> ChangeAsync(long heroId, CosmereNumber number, int by, CancellationToken ct)
    {
        if (await heroes.GetAsync(heroId, ct) is not { Version.Sheet.Unreadable: false } hero
            || await books.RulebookAsync(hero.Hero.World!.Value, ct) is not { } book) return null;
        var worked = CosmereSheetRules.Work(hero.Version.Sheet, book);
        by = Math.Clamp(by, -MostAtOnce, MostAtOnce);
        return await heroes.ChangeAsync(heroId, v => HeroEditRules.Within(number switch
        {
            CosmereNumber.Health => v with { Health = v.Health + by },
            CosmereNumber.Focus => v with { Focus = v.Focus + by },
            CosmereNumber.Investiture => v with { Investiture = v.Investiture + by },
            _ => throw new ArgumentOutOfRangeException(nameof(number), number, "The hero doesn't use this one up."),
        }, worked), ct);
    }

    /// <summary>Adds money, or takes it when there is that much.</summary>
    public async Task<HeroSaved> MoneyAsync(long heroId, decimal by, CancellationToken ct)
    {
        by = Math.Round(Math.Clamp(by, -HeroEditRules.MostMoney, HeroEditRules.MostMoney), 2);
        var enough = true;
        var saved = await heroes.ChangeAsync(heroId, v =>
        {
            enough = v.Money + by >= 0;
            return enough ? v with { Money = Math.Min(v.Money + by, HeroEditRules.MostMoney) } : v;
        }, ct);
        return saved is null ? new([Gone]) : enough ? HeroSaved.Done : new([NotEnough]);
    }

    private const int MostAtOnce = 9999;
}