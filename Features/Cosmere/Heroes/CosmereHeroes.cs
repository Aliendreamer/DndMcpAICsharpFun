using System.Collections.Concurrent;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Dice;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <summary>Section <c>CosmereHeroes</c>.</summary>
public sealed class CosmereHeroOptions
{
    /// <summary>Where the handbooks' rules lists are.</summary>
    public string RulesDirectory { get; set; } = "Config/cosmere";
}

/// <param name="HeroId">Null when nothing was saved.</param>
/// <param name="Problems">Why not, for the page.</param>
public sealed record HeroMade(long? HeroId, IReadOnlyList<string> Problems);

/// <summary>Makes Cosmere heroes from the choices of a page or from a hero a book prints. What it saves is checked again here.</summary>
public sealed partial class CosmereHeroes(
    ICosmereCatalog catalog, CosmereHeroRepository heroes, IRandomSource random, IOptions<CosmereHeroOptions> options,
    ILogger<CosmereHeroes> logger)
{
    public const string NoBook = "The handbook of this world isn't in the app, or it can't be read.";
    public const string NoName = "The hero needs a name.";
    public const string NotFound = "This hero isn't in the books any more.";
    public const int LongestName = 80;

    private readonly ConcurrentDictionary<CosmereWorld, HeroRules?> _rules = new();

    /// <summary>The world's handbook as heroes need it; null when it isn't there or can't be read.</summary>
    public async Task<HeroRulebook?> RulebookAsync(CosmereWorld world, CancellationToken ct)
    {
        if (_rules.GetOrAdd(world, Read) is not { } rules) return null;
        var handbook = world.CoreBooks()[0];
        var records = (await catalog.AllAsync(ct)).Where(e => e.Slug == handbook).Select(e => e.Record).ToList();
        if (records.Count == 0) return null;
        try
        {
            return HeroRulebook.Of(rules, records);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException or KeyNotFoundException)
        {
            LogUnreadable(logger, handbook, ex.GetType().Name);
            return null;
        }
    }

    /// <summary>The heroes the world's books print, by name.</summary>
    public async Task<IReadOnlyList<CosmereRecord>> ReadyMadeAsync(CosmereWorld world, CancellationToken ct) =>
    [
        .. (await catalog.AllAsync(ct))
            .Where(e => e.Record.Kind == HeroRecords.ReadyMade && e.World == world.ToString())
            .Select(e => e.Record).OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase),
    ];

    /// <summary>Makes a hero of level 1 in no campaign, with what its kit gives.</summary>
    public async Task<HeroMade> CreateAsync(
        long userId, string name, CosmereWorld world, int? era, CosmereSheet sheet, CancellationToken ct)
    {
        if (Refused(name, world, era) is { } refusal) return refusal;
        if (await RulebookAsync(world, ct) is not { } book) return new(null, [NoBook]);

        sheet = sheet with { Level = 1, Ideals = 0, Adjustments = new Dictionary<CosmereNumber, int>() };
        var answer = SheetCheck.Of(sheet, book, era);
        List<string> problems = [.. answer.Problems, .. answer.Open, .. HeroEditRules.StoryProblems(sheet)];
        if (sheet.Equipment.Any(i => i.RecordId is null || book.Records.GetValueOrDefault(i.RecordId)?.Kind != HeroRecords.Weapon))
            problems.Add("Only weapons are chosen with a kit.");
        var money = 0m;
        if (book.Records.GetValueOrDefault(sheet.Kit ?? "") is { Kind: HeroRecords.Kit } kit)
        {
            var content = StartingKits.Read(kit, book, era);
            sheet = sheet with { Equipment = [.. sheet.Equipment, .. content.Items] };
            if (content.Money is { } dice) money = dice.Times * Enumerable.Range(0, dice.Dice).Sum(_ => random.Next(1, dice.Sides + 1));
        }
        else
        {
            problems.Add("Choose a starting kit.");
        }

        return problems.Count > 0 ? new(null, problems) : await SaveAsync(userId, name, world, era, sheet, book, money, ct);
    }

    /// <summary>Makes the user's own hero from one a book prints; the printed one stays as it is.</summary>
    public async Task<HeroMade> CreateFromAsync(
        long userId, string recordId, string name, CosmereWorld world, int? era, CancellationToken ct)
    {
        if (Refused(name, world, era) is { } refusal) return refusal;
        if (await RulebookAsync(world, ct) is not { } book) return new(null, [NoBook]);
        if ((await ReadyMadeAsync(world, ct)).FirstOrDefault(r => r.Id == recordId) is not { } record) return new(null, [NotFound]);
        var printed = ReadyMadeHeroes.Read(record, book);
        return await SaveAsync(userId, name, world, era, printed.Sheet, book, printed.Money, ct);
    }

    /// <summary>Copies a saved version of the user's own hero into another campaign of its world and era: a new hero with
    /// that sheet, everything full and the money of now. The original stays as it is.</summary>
    public async Task<HeroMade> CopyAsync(long userId, long heroId, long versionId, long campaignId, string name, CancellationToken ct)
    {
        if (await heroes.GetAsync(heroId, ct) is not { } hero || hero.Hero.UserId != userId
            || (await heroes.VersionsAsync(heroId, ct)).FirstOrDefault(v => v.Id == versionId) is not { } version)
            return new(null, [HeroDesk.Gone]);
        if (Refused(name, hero.Hero.World!.Value, hero.Hero.Era) is { } refusal) return refusal;
        if (version.Sheet.Unreadable) return new(null, ["That version can't be read. Pick another one."]);
        if (await RulebookAsync(hero.Hero.World.Value, ct) is not { } book) return new(null, [NoBook]);

        var made = await heroes.CopyAsync(
            hero.Hero, campaignId, name.Trim(), version.Sheet, Full(version.Sheet, book, hero.State.Money), ct);
        return made.Refusal switch
        {
            HeroCopyRefusal.None => new(made.HeroId, []),
            HeroCopyRefusal.PlaceTaken =>
                new(null, ["You can't add a hero there now: you have one, or the DM has to allow the next one."]),
            HeroCopyRefusal.EditionMismatch => new(null, ["That campaign is of another world or era."]),
            _ => new(null, ["That campaign can't take a hero from you."]),
        };
    }

    private static HeroValues Full(CosmereSheet sheet, HeroRulebook book, decimal money)
    {
        var numbers = CosmereSheetRules.Work(sheet, book).Numbers;
        int Most(CosmereNumber number) => numbers[number].Amount ?? 0;
        return new(Most(CosmereNumber.Health), Most(CosmereNumber.Focus), Most(CosmereNumber.Investiture), money);
    }

    private static HeroMade? Refused(string name, CosmereWorld world, int? era)
    {
        if (string.IsNullOrWhiteSpace(name)) return new(null, [NoName]);
        if (name.Trim().Length > LongestName) return new(null, [$"The name can have {LongestName} characters at most."]);
        return CosmereCampaigns.Problem(world, era) is { } problem ? new(null, [problem]) : null;
    }

    private async Task<HeroMade> SaveAsync(
        long userId, string name, CosmereWorld world, int? era, CosmereSheet sheet, HeroRulebook book, decimal money, CancellationToken ct) =>
        new(await heroes.CreateAsync(userId, name.Trim(), world, era, sheet, Full(sheet, book, money), ct), []);

    private HeroRules? Read(CosmereWorld world)
    {
        var slug = world.CoreBooks()[0];
        try
        {
            var file = Path.Combine(options.Value.RulesDirectory, slug + ".hero-rules.json");
            return JsonSerializer.Deserialize<HeroRules>(File.ReadAllBytes(file), CosmereJson.Options);
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // The type only: a parse error quotes the file.
            LogUnreadable(logger, slug, ex.GetType().Name);
            return null;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The hero rules of {Slug} can't be read ({Error})")]
    private static partial void LogUnreadable(ILogger logger, string slug, string error);
}