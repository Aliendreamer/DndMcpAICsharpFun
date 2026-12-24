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

/// <summary>A panel says "Loading..." until its first read, never that there is nothing.</summary>
[Collection("postgres")]
public sealed class LoadingStateTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private FightHarness? _fight;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public async ValueTask DisposeAsync()
    {
        _ctx.Dispose(); // the page goes first, then the fight it talks to
        if (_fight is not null) await _fight.DisposeAsync();
    }

    private async Task<(FightHarness Fight, long Campaign)> SlowFightAsync()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var fight = _fight = await FightHarness.StartAsync(pg, campaign);
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(fight.Service);
        _ctx.Services.AddSingleton(fight.Rolls);
        _ctx.Services.AddSingleton(new CombatRepository(new TestDb(pg), TimeProvider.System, pg.Gate, null, pg.Session));
        _ctx.Services.AddSingleton(new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(new WeaponLookup(null!, null!));
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRepository(
            new TestDb(pg), PartyRestCardTests.Classes(), new TestDoubles.FixedFeatureUses(),
            new DndMcpAICsharpFun.Features.Dice.CryptoRandomSource(), TimeProvider.System));
        fight.Probe.SlowNext(_ => true);
        return (fight, campaign);
    }

    private static void SaysLoadingThen<T>(IRenderedComponent<T> cut, string emptyText) where T : Microsoft.AspNetCore.Components.IComponent
    {
        cut.Markup.Should().Contain("Loading...").And.NotContain(emptyText);
        cut.WaitForAssertion(() => cut.Markup.Should().Contain(emptyText).And.NotContain("Loading..."), Wait);
    }

    [Fact]
    public async Task The_fight_tracker_does_not_say_no_fight_before_it_has_read()
    {
        var (fight, campaign) = await SlowFightAsync();
        using var user = fight.AsUser(OwnerId);

        var cut = _ctx.Render<InitiativeTracker>(p => p.Add(c => c.CampaignId, campaign).Add(c => c.UserId, OwnerId));

        cut.FindAll(".fight-start").Should().BeEmpty();
        SaysLoadingThen(cut, "No fight running.");
    }

    [Fact]
    public async Task The_players_fight_panel_does_not_say_no_fight_before_it_has_read()
    {
        var (fight, campaign) = await SlowFightAsync();
        using var user = fight.AsUser(PlayerId);

        var cut = _ctx.Render<PlayerFightPanel>(p => p.Add(c => c.CampaignId, campaign).Add(c => c.UserId, PlayerId));

        SaysLoadingThen(cut, PlayerFightPanelRules.NoFightText);
    }

    [Fact]
    public async Task The_dice_box_does_not_say_no_rolls_before_it_has_read()
    {
        var (fight, campaign) = await SlowFightAsync();
        using var user = fight.AsUser(OwnerId);

        var cut = _ctx.Render<DiceBox>(p => p
            .Add(c => c.CampaignId, campaign).Add(c => c.UserId, OwnerId).Add(c => c.Role, CampaignRole.Owner));

        SaysLoadingThen(cut, "No rolls yet.");
    }

    [Fact]
    public async Task The_campaign_log_does_not_say_it_is_empty_before_it_has_read()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var gated = new GatedDbFactory(new TestDb(pg));
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new CampaignLogRepository(gated, TimeProvider.System, pg.Gate, null, pg.Session));
        var gate = gated.Hold();

        var cut = _ctx.Render<CampaignLog>(p => p.Add(c => c.CampaignId, campaign).Add(c => c.UserId, OwnerId));

        cut.Markup.Should().Contain("Loading...").And.NotContain("No log entries yet.");
        gate.SetResult();
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("No log entries yet."), Wait);
    }

    private GatedDbFactory LibraryServices()
    {
        var gated = new GatedDbFactory(new TestDb(pg));
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new EncounterLibraryRepository(gated, TimeProvider.System, new TestDoubles.RecordingAnnouncer()));
        _ctx.Services.AddSingleton(pg.Session);
        return gated;
    }

    [Fact]
    public void My_encounters_does_not_say_nothing_is_saved_before_it_has_read()
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        var gate = LibraryServices().Hold();

        var cut = _ctx.Render<EncounterLibraryPanel>(p => p.Add(c => c.UserId, OwnerId));

        cut.Markup.Should().Contain("Loading...").And.NotContain(EncounterLibraryRules.LibraryEmpty);
        gate.SetResult();
        cut.WaitForAssertion(() => cut.Markup.Should().Contain(EncounterLibraryRules.LibraryEmpty), Wait);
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
    public async Task The_campaigns_encounters_do_not_say_there_are_none_before_they_are_read()
    {
        var campaign = await pg.CampaignAsync(OwnerId, "Run");
        using var user = pg.Session.RunAsUser(OwnerId);
        var gate = LibraryServices().Hold();

        var cut = RenderCampaignEncounters(campaign);

        cut.Markup.Should().Contain("Loading...").And.NotContain(EncounterLibraryRules.CampaignEmpty);
        gate.SetResult();
        cut.WaitForAssertion(() => cut.Markup.Should().Contain(EncounterLibraryRules.CampaignEmpty), Wait);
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