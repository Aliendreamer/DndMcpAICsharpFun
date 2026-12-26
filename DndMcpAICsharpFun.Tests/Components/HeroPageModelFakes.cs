using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Features.Resolution;

using Microsoft.Extensions.Logging;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The people, heroes and sheets the hero page model's tests are told in.</summary>
internal static class HeroPageData
{
    public const long Owner = 1, CoDm = 2, Player = 3, Viewer = 4;
    public const long CampaignId = 7, HeroId = 40, OtherHeroId = 41;

    public static CampaignAccessInfo AccessFor(long userId, bool archived = false) => new(
        CampaignId, Owner,
        userId switch { Owner => CampaignRole.Owner, CoDm => CampaignRole.CoDm, Player => CampaignRole.Player, _ => CampaignRole.Viewer },
        IsAdmin: false, IsPublic: false, archived, DndVersion.Edition2014, UsesBastions: false, IsMember: true);

    public static HeroSnapshot Sheet(long id, long heroId = HeroId) =>
        new(id, heroId, 1, "", 1, DateTime.UnixEpoch, new CharacterSheet());

    public static Hero HeroOf(long id, long owner, long? campaign, long? sheet = null) =>
        new(id, campaign, $"Hero {id}", DateTime.UnixEpoch)
        {
            UserId = owner,
            LatestSnapshot = Sheet(sheet ?? 100 + id, id),
        };

    public static HeroRead Read(long id, long owner, CampaignAccessInfo? access, string? campaignName = "World", long? sheet = null) =>
        new(HeroOf(id, owner, CampaignId, sheet), DndVersion.Edition2014, access, [], null, [], campaignName);

    public static HeroRead Practice(long id, long owner) =>
        new(HeroOf(id, owner, null), DndVersion.Edition2024, null, [], null, [], null);
}

internal sealed class FakeHeroPageSource : IHeroPageSource
{
    /// <summary>What a read of each hero answers; a hero not listed is not found.</summary>
    public Dictionary<long, Task<HeroRead?>> Reads { get; } = [];

    /// <summary>What a read of each old sheet answers; one not listed is not found.</summary>
    public Dictionary<long, Task<HeroSnapshot?>> OldSheets { get; } = [];

    /// <summary>What a read of the reader's access answers.</summary>
    public CampaignAccessInfo? Access { get; set; }

    /// <summary>The reads of access and hero, in the order they were asked for.</summary>
    public List<string> Calls { get; } = [];

    public ICampaignDetailSource Campaigns { get; } = Substitute.For<ICampaignDetailSource>();

    public Task<HeroRead?> ReadAsync(long heroId, long userId, CancellationToken ct)
    {
        Calls.Add("hero");
        return Reads.GetValueOrDefault(heroId) ?? Task.FromResult<HeroRead?>(null);
    }

    public Task<CampaignAccessInfo?> AccessAsync(long campaignId, long userId, CancellationToken ct)
    {
        Calls.Add("access");
        return Task.FromResult(Access);
    }

    public Task<HeroSnapshot?> SnapshotAsync(long snapshotId, long userId, CancellationToken ct) =>
        OldSheets.GetValueOrDefault(snapshotId) ?? Task.FromResult<HeroSnapshot?>(null);

    /// <summary>What a lookup of each spell answers; one not listed is not in the books.</summary>
    public Dictionary<string, Task<SpellInfo?>> Spells { get; } = [];

    public Task<SpellInfo?> SpellAsync(string name, DndVersion edition, CancellationToken ct) =>
        Spells.GetValueOrDefault(name) ?? Task.FromResult<SpellInfo?>(null);

    public HeroMovePicker MovePicker(long userId, DndVersion edition) => new(Campaigns, userId, edition);

    public HeroCopyForm CopyForm(long userId) => new(Campaigns, userId);

    // ----- the editor and saving

    public ILanguageCatalog Languages { get; } = new FakeLanguages();

    public Task<Func<string, MulticlassRules.MulticlassInfo?>> ClassRules { get; set; } =
        Task.FromResult<Func<string, MulticlassRules.MulticlassInfo?>>(_ => null);

    public Task<IReadOnlyList<CitedOption>> SpellOptions { get; set; } = Task.FromResult<IReadOnlyList<CitedOption>>([]);
    public Task<IReadOnlyList<CatalogItem>> Catalog { get; set; } = Task.FromResult<IReadOnlyList<CatalogItem>>([]);
    public Task<ReplayResult>? Replay { get; set; }
    public Task<string?> AttuneError { get; set; } = Task.FromResult<string?>(null);

    /// <summary>What recomputing a sheet makes of it; unchanged when not set.</summary>
    public Func<CharacterSheet, CharacterSheet> Recompute { get; set; } = sheet => sheet;

    /// <summary>What a save of a sheet answers.</summary>
    public Task Save { get; set; } = Task.CompletedTask;

    public List<(long HeroId, int Session, string Label, CharacterSheet Sheet)> Saves { get; } = [];

    /// <summary>The hero and its history as read on their own, after a save or a level.</summary>
    public Dictionary<long, Task<Hero?>> HeroesNow { get; } = [];
    public IReadOnlyList<HeroSnapshotMeta> History { get; set; } = [];

    public Task<Func<string, MulticlassRules.MulticlassInfo?>> ClassRulesAsync(
        IReadOnlyList<string> classes, DndVersion edition, CancellationToken ct) => ClassRules;

    public Task<IReadOnlyList<CitedOption>> SpellOptionsAsync(
        ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) => SpellOptions;

    public Task<IReadOnlyList<CatalogItem>> CatalogAsync(DndVersion edition, CancellationToken ct) => Catalog;

    public Task<ReplayResult> ReplayAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct) =>
        Replay ?? Task.FromResult(new ReplayResult(sheet, [], [], []));

    public Task<string?> AttuneErrorAsync(CharacterSheet sheet, string item, DndVersion edition, CancellationToken ct) =>
        AttuneError;

    public Task<CharacterSheet> RecomputeAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        Calls.Add("recompute");
        return Task.FromResult(Recompute(sheet));
    }

    /// <summary>The version each save says its editor was opened from.</summary>
    public List<long> EditedFrom { get; } = [];

    public DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView? Session { get; set; }
    public List<(long Seen, CharacterSheet Sheet, HpCorrection Hp, string Reason)> Corrections { get; } = [];
    public CorrectionResult CorrectResult { get; set; } = CorrectionResult.Changed;

    public Task<DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView?> OpenSessionAsync(
        long campaignId, CancellationToken ct) => Task.FromResult(Session);

    public Task<int?> DayAsync(long campaignId, CancellationToken ct) => Task.FromResult<int?>(1);

    public Task<DndMcpAICsharpFun.Features.Campaigns.Sessions.EndResult> EndSessionAsync(
        long campaignId, long sessionId, int daysPassed, int expectedDay, CancellationToken ct)
    {
        Session = null;
        return Task.FromResult(DndMcpAICsharpFun.Features.Campaigns.Sessions.EndResult.Ended);
    }

    public Task<CorrectionResult> CorrectAsync(
        long heroId, long seen, CharacterSheet sheet, HpCorrection hp, string reason, DateOnly day, CancellationToken ct)
    {
        Corrections.Add((seen, sheet, hp, reason));
        return Task.FromResult(CorrectResult);
    }

    public Task SaveSheetAsync(
        long userId, long heroId, int sessionNumber, string sessionLabel, CharacterSheet sheet, long editedFrom)
    {
        EditedFrom.Add(editedFrom);
        Calls.Add("save");
        Saves.Add((heroId, sessionNumber, sessionLabel, sheet));
        return Save;
    }

    /// <summary>What a repair answers.</summary>
    public Task<SheetRepair?> Repair { get; set; } = Task.FromResult<SheetRepair?>(null);

    public List<long> Repairs { get; } = [];

    public Task<SheetRepair?> RepairSheetAsync(long userId, long heroId)
    {
        Repairs.Add(heroId);
        return Repair;
    }

    public Task<Hero?> HeroAsync(long heroId, long userId)
    {
        Calls.Add("reread");
        return HeroesNow.GetValueOrDefault(heroId) ?? Task.FromResult<Hero?>(null);
    }

    public Task<IReadOnlyList<HeroSnapshotMeta>> SnapshotsAsync(long heroId, long userId)
    {
        Calls.Add("snapshots");
        return Task.FromResult(History);
    }

    // ----- the other buttons

    public HeroBuildStatus? Build { get; set; }

    /// <summary>What unlinking a build and deleting a hero answer.</summary>
    public Task Unlink { get; set; } = Task.CompletedTask;
    public Task Delete { get; set; } = Task.CompletedTask;

    public HeroDeleteResult DeleteResult { get; set; } = HeroDeleteResult.Done;

    public List<long> Unlinks { get; } = [];
    public List<long> Deletes { get; } = [];

    public Task<BuildCritique>? Critique { get; set; }

    public Task<HeroBuildStatus?> BuildStatusAsync(long heroId, long userId) => Task.FromResult(Build);

    public Task UnlinkBuildAsync(long heroId, long userId)
    {
        Unlinks.Add(heroId);
        return Unlink;
    }

    public async Task<HeroDeleteResult> DeleteAsync(long heroId, long userId)
    {
        Deletes.Add(heroId);
        await Delete;
        return DeleteResult;
    }

    public Task<BuildCritique> CritiqueAsync(long snapshotId, long userId, CancellationToken ct) =>
        Critique ?? Task.FromResult(new BuildCritique(snapshotId, [], []));

    // ----- the current state

    /// <summary>What a read of each hero's state answers; one not listed has none. Counted apart from <see cref="Calls"/>.</summary>
    public Dictionary<long, Task<HeroNowRead?>> Nows { get; } = [];
    public int NowReads { get; private set; }

    /// <summary>What a step answers; taken steps are saved by default.</summary>
    public Task<HeroStepResult> Step { get; set; } = Task.FromResult(new HeroStepResult(null, StepRefusal.None));
    public List<(long HeroId, HeroStep Step)> Steps { get; } = [];

    public Task<HeroNowRead?> NowAsync(long heroId, long userId, CancellationToken ct)
    {
        NowReads++;
        return Nows.GetValueOrDefault(heroId) ?? Task.FromResult<HeroNowRead?>(null);
    }

    public Task<HeroStepResult> StepAsync(long heroId, HeroStep step, CancellationToken ct)
    {
        Steps.Add((heroId, step));
        return Step;
    }

    // ----- dead or alive

    public bool FightRuns { get; set; }

    /// <summary>What marking answers; a mark is taken by default.</summary>
    public HeroChangeResult MarkResult { get; set; } = HeroChangeResult.Changed;
    public List<(long HeroId, bool Alive)> Marks { get; } = [];

    public Task<bool> FightRunsAsync(long campaignId, long userId) => Task.FromResult(FightRuns);

    public Task<HeroChangeResult> MarkAsync(long campaignId, long heroId, bool alive, CancellationToken ct)
    {
        Marks.Add((heroId, alive));
        return Task.FromResult(MarkResult);
    }

    // ----- magic items

    /// <summary>What a gift answers; given by default.</summary>
    public GiftResult GiftResult { get; set; } = GiftResult.Given;
    public List<(long HeroId, string Item, bool Secret)> Gifts { get; } = [];
    public List<(long HeroId, string Item)> Reveals { get; } = [];

    public Task<GiftResult> RevealAsync(long heroId, string item, CancellationToken ct)
    {
        Reveals.Add((heroId, item));
        return Task.FromResult(GiftResult);
    }

    public Task<GiftRead> GiftsAsync(DndVersion edition, int level, CancellationToken ct) =>
        Task.FromResult(new GiftRead([new GiftItem("Cloak of Protection", "Wondrous Item", "Uncommon")], "guide"));

    public Task<GiftResult> GiveAsync(long heroId, string item, bool secret, CancellationToken ct)
    {
        Gifts.Add((heroId, item, secret));
        return Task.FromResult(GiftResult);
    }

    // ----- giving between heroes

    /// <summary>The other heroes of the party.</summary>
    public IReadOnlyList<HandOverTaker> Takers { get; set; } = [new(HeroPageData.OtherHeroId, "Tom")];

    /// <summary>What a hand-over answers; given by default.</summary>
    public Task<HandOverResult> HandOver { get; set; } = Task.FromResult(HandOverResult.Given);
    public List<(long Giver, long Taker, long Seen, EquipmentLine Line, int Quantity)> HandedItems { get; } = [];
    public List<(long Giver, long Taker, Coin Coin, int Amount)> HandedCoins { get; } = [];

    public Task<IReadOnlyList<HandOverTaker>> TakersAsync(long heroId, long campaignId, long userId, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<HandOverTaker>>([.. Takers.Where(t => t.Id != heroId)]);

    public List<IReadOnlyList<int>?> HandedCopies { get; } = [];

    public Task<HandOverResult> HandOverItemAsync(
        long giver, long taker, long seen, EquipmentLine line, int quantity, IReadOnlyList<int>? copies,
        CancellationToken ct)
    {
        HandedItems.Add((giver, taker, seen, line, quantity));
        HandedCopies.Add(copies);
        return HandOver;
    }

    public Task<HandOverResult> HandOverCoinsAsync(long giver, long taker, Coin coin, int amount, CancellationToken ct)
    {
        HandedCoins.Add((giver, taker, coin, amount));
        return HandOver;
    }

    // ----- rests

    /// <summary>What a read of the rest answers, by the food box; none when not set.</summary>
    public Func<LongRestOptions, HeroRestRead?> Rest { get; set; } = _ => null;

    /// <summary>What a rest call answers; taken by default.</summary>
    public Task<RestResult> Rested { get; set; } = Task.FromResult(new RestResult(null, RestRefusal.None));

    /// <summary>The rest calls, one line each.</summary>
    public List<string> RestCalls { get; } = [];
    public List<(LongRestOptions Options, DateTime Stamp)> LongRests { get; } = [];

    public Task<HeroRestRead?> RestAsync(long heroId, LongRestOptions options, CancellationToken ct) =>
        Task.FromResult(Rest(options));

    public Task<RestResult> StartShortRestAsync(long heroId, CancellationToken ct) => Call($"start {heroId}");
    public Task<RestResult> RollHitDieAsync(long heroId, int size, CancellationToken ct) => Call($"roll {heroId} d{size}");
    public List<ShortRestOptions> Finishes { get; } = [];
    public Task<RestResult> FinishShortRestAsync(long heroId, ShortRestOptions options, CancellationToken ct)
    {
        Finishes.Add(options);
        return Call($"finish {heroId}");
    }
    public Task<RestResult> CancelShortRestAsync(long heroId, CancellationToken ct) => Call($"cancel {heroId}");

    public Task<RestResult> LongRestAsync(long heroId, LongRestOptions options, DateTime seenStamp, CancellationToken ct)
    {
        LongRests.Add((options, seenStamp));
        return Call($"long {heroId}");
    }

    private Task<RestResult> Call(string line)
    {
        RestCalls.Add(line);
        return Rested;
    }
}

/// <summary>Common and Elvish are the books' languages.</summary>
internal sealed class FakeLanguages : ILanguageCatalog
{
    private static readonly string[] Listed = ["Common", "Elvish"];

    public IReadOnlyList<string> Names(DndVersion edition) => Listed;
    public IReadOnlyList<string> StandardNames(DndVersion edition) => Listed;
    public string? Canonical(DndVersion edition, string name) =>
        Listed.FirstOrDefault(l => string.Equals(l, name, StringComparison.OrdinalIgnoreCase));
}

internal sealed class FakeHeroPagePanels : IHeroPagePanels
{
    public bool PlanOpen { get; set; }
    public bool PlanSaving { get; set; }

    /// <summary>The sheets the planner was restarted with.</summary>
    public List<CharacterSheet> Restarts { get; } = [];

    public int LoadoutReloads { get; private set; }

    public Task RestartPlanAsync(CharacterSheet sheet)
    {
        Restarts.Add(sheet);
        return Task.CompletedTask;
    }

    public Task ReloadLoadoutsAsync()
    {
        LoadoutReloads++;
        return Task.CompletedTask;
    }
}

internal sealed class ListLogger : ILogger
{
    public List<(LogLevel Level, Exception? Error, string Text)> Entries { get; } = [];

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
        Entries.Add((logLevel, exception, formatter(state, exception)));
}