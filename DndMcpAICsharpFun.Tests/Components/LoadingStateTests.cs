using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>A list that could not be read says so, never that there is nothing.</summary>
[Collection("postgres")]
public sealed class LoadingStateTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private GatedDbFactory LibraryServices()
    {
        var gated = new GatedDbFactory(new TestDb(pg));
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new EncounterLibraryRepository(gated, TimeProvider.System, new TestDoubles.RecordingAnnouncer()));
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton(new MonsterCatalog(new CampaignPageTests.NoMonsters(), new ZiggyCreatures.Caching.Fusion.FusionCache(new ZiggyCreatures.Caching.Fusion.FusionCacheOptions())));
        return gated;
    }

    [Fact]
    public void My_encounters_says_so_when_it_could_not_be_read()
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        LibraryServices().Fail();

        var cut = _ctx.Render<EncounterLibraryPanel>(p => p.Add(c => c.UserId, OwnerId));

        cut.WaitForAssertion(() => cut.Find("p.error").TextContent.Should().Contain("couldn't be read"), Wait);
        cut.Markup.Should().NotContain(EncounterLibraryRules.LibraryEmpty);
    }

    private IRenderedComponent<CampaignEncountersPanel> RenderCampaignEncounters(long campaign)
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddSingleton(pg.Gate);
        return _ctx.Render<CampaignEncountersPanel>(p => p.Add(c => c.CampaignId, campaign).Add(c => c.UserId, OwnerId));
    }

    [Fact]
    public async Task The_campaigns_encounters_say_so_when_they_could_not_be_read()
    {
        var campaign = await pg.CampaignAsync(OwnerId, "Run");
        using var user = pg.Session.RunAsUser(OwnerId);
        LibraryServices().Fail();

        var cut = RenderCampaignEncounters(campaign);

        cut.WaitForAssertion(() => cut.Find("p.error").TextContent.Should().Contain("couldn't be read"), Wait);
        cut.Markup.Should().NotContain(EncounterLibraryRules.CampaignEmpty);
    }
}