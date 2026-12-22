using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.LevelUp;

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
