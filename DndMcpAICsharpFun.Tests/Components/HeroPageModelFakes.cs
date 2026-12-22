using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;

using Microsoft.Extensions.Logging;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Components;

internal sealed class FakeHeroPageSource : IHeroPageSource
{
    /// <summary>What a read of each hero answers; a hero not listed is not found.</summary>
    public Dictionary<long, Task<HeroRead?>> Reads { get; } = [];

    /// <summary>What a read of each old sheet answers; one not listed is not found.</summary>
    public Dictionary<long, Task<HeroSnapshot?>> OldSheets { get; } = [];

    public ICampaignDetailSource Campaigns { get; } = Substitute.For<ICampaignDetailSource>();

    public Task<HeroRead?> ReadAsync(long heroId, long userId, CancellationToken ct) =>
        Reads.GetValueOrDefault(heroId) ?? Task.FromResult<HeroRead?>(null);

    public Task<CampaignAccessInfo?> AccessAsync(long campaignId, long userId, CancellationToken ct) =>
        Task.FromResult<CampaignAccessInfo?>(null);

    public Task<HeroSnapshot?> SnapshotAsync(long snapshotId, long userId, CancellationToken ct) =>
        OldSheets.GetValueOrDefault(snapshotId) ?? Task.FromResult<HeroSnapshot?>(null);

    public HeroMovePicker MovePicker(long userId, DndVersion edition) => new(Campaigns, userId, edition);
}

internal sealed class ListLogger : ILogger
{
    public List<(LogLevel Level, Exception? Error, string Text)> Entries { get; } = [];

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
        Entries.Add((logLevel, exception, formatter(state, exception)));
}
