using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;
using static DndMcpAICsharpFun.Tests.Components.ComponentWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The aura switches on the Game table, rendered over the real repositories and row-level security.</summary>
[Collection("postgres")]
public sealed class AuraPanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly RecordingAnnouncer _live = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private GatedDbFactory? _gated;

    private HeroAuraRepository Auras() => new(_gated ?? (IDbContextFactory<AppDbContext>)new TestDb(pg), _live);

    private IRenderedComponent<AuraPanel> Render(long campaign, long user, CampaignRole role)
    {
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(Auras());
        _ctx.Services.AddSingleton(pg.Session);
        var cut = _ctx.Render<AuraPanel>(p => p
            .Add(c => c.CampaignId, campaign)
            .Add(c => c.UserId, user)
            .Add(c => c.Role, role));
        // The party is read asynchronously; every world here has at least one hero with a sheet.
        cut.WaitForAssertion(() => cut.FindAll("li.aura-row").Should().NotBeEmpty(), TimeSpan.FromSeconds(10));
        return cut;
    }

    private async Task<(long Campaign, long Paladin, long Own, long Other)> WorldAsync(bool archived = false)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: archived);
        var paladin = await HeroAsync(pg, c, CoDmId, "Sir Paul", PaladinSheet());
        var own = await HeroAsync(pg, c, PlayerId, "Mira", PlainSheet());
        var other = await HeroAsync(pg, c, OwnerId, "Brom", PlainSheet());
        return (c, paladin, own, other);
    }

    private static AngleSharp.Dom.IElement MiraSwitch(IRenderedComponent<AuraPanel> cut) =>
        cut.FindAll("li.aura-row").Single(r => r.QuerySelector(".aura-name")!.TextContent == "Mira").QuerySelector("input[type=checkbox]")!;

    private static string[] Switches(IRenderedComponent<AuraPanel> cut) =>
        [.. cut.FindAll("label.aura-switch").Select(l => l.TextContent.Trim())];

    private static string[] States(IRenderedComponent<AuraPanel> cut) =>
        [.. cut.FindAll("span.aura-state").Select(s => s.TextContent.Trim())];

    [Fact]
    public async Task Owner_sees_a_switch_for_every_hero_with_a_sheet()
    {
        var (c, _, _, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(OwnerId);

        var cut = Render(c, OwnerId, CampaignRole.Owner);

        cut.FindAll("li.aura-row").Should().HaveCount(3);
        var switches = Switches(cut);
        switches.Where(s => s == AuraPanelRules.InAuraText).Should().HaveCount(2);
        switches.Should().ContainSingle(s => s.StartsWith(AuraPanelRules.AuraOnText));
    }

    [Fact]
    public async Task A_paladin_whose_aura_was_switched_off_reads_aura_off()
    {
        var (c, paladin, _, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Auras().SetAsync(c, paladin, null, false, Ct)).Should().BeTrue();

        var cut = Render(c, OwnerId, CampaignRole.Owner);

        Switches(cut).Should().Contain(AuraPanelRules.AuraOffText);
    }

    [Fact]
    public async Task Viewer_sees_the_state_text_but_no_switches()
    {
        var (c, _, own, _) = await WorldAsync();
        using (pg.Session.RunAsUser(OwnerId))
            await Auras().SetAsync(c, own, true, null, Ct);
        using var _ = pg.Session.RunAsUser(ViewerId);

        var cut = Render(c, ViewerId, CampaignRole.Viewer);

        cut.FindAll("input[type=checkbox]").Should().BeEmpty();
        var states = States(cut);
        states.Should().Contain(s => s.StartsWith(AuraPanelRules.AuraOnText));
        states.Should().Contain(AuraPanelRules.InAuraText);
    }

    [Fact]
    public async Task Player_has_a_switch_only_for_their_own_hero()
    {
        var (c, _, _, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        var cut = Render(c, PlayerId, CampaignRole.Player);

        cut.FindAll("input[type=checkbox]").Should().ContainSingle();
        var own = cut.FindAll("li.aura-row").Single(r => r.QuerySelector(".aura-name")!.TextContent == "Mira");
        own.QuerySelector("input[type=checkbox]").Should().NotBeNull();
    }

    [Fact]
    public async Task Dm_toggling_in_aura_saves_it()
    {
        var (c, _, own, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, CampaignRole.Owner);

        cut.Do(() => MiraSwitch(cut).Change(true));

        // The panel is done when the switch is free again and shows the saved state.
        cut.WaitForAssertion(() =>
        {
            MiraSwitch(cut).HasAttribute("disabled").Should().BeFalse();
            MiraSwitch(cut).HasAttribute("checked").Should().BeTrue();
        }, TimeSpan.FromSeconds(10));
        (await Auras().ForCampaignAsync(c, Ct)).Should().ContainKey(own).WhoseValue.InAura.Should().BeTrue();
    }

    [Fact]
    public async Task A_refused_write_leaves_the_switch_on_the_saved_state_and_says_so()
    {
        var (c, _, own, _) = await WorldAsync(archived: true);
        using var _ = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, CampaignRole.Owner);

        cut.Do(() => MiraSwitch(cut).Change(true));

        // Done when the switch is free again and the refusal is told.
        cut.WaitForAssertion(() =>
        {
            MiraSwitch(cut).HasAttribute("disabled").Should().BeFalse();
            cut.Find("p.error").TextContent.Should().Be(AuraPanelRules.RefusedText);
        }, TimeSpan.FromSeconds(10));
        // bUnit re-reads the markup on every render, so it cannot show that the page makes a new element (the @key epoch)
        // to drop the clicked tick; that part is checked by hand in a browser. Here: the saved (unticked) state is shown.
        MiraSwitch(cut).HasAttribute("checked").Should().BeFalse();
        (await Auras().ForCampaignAsync(c, Ct)).Should().NotContainKey(own);
    }

    private static AngleSharp.Dom.IElement SwitchOf(IRenderedComponent<AuraPanel> cut, string hero) =>
        cut.FindAll("li.aura-row").Single(r => r.QuerySelector(".aura-name")!.TextContent == hero).QuerySelector("input[type=checkbox]")!;

    private static ChangeEventArgs Ticked => new() { Value = true };

    [Fact]
    public async Task A_second_tick_while_the_first_is_saving_waits_and_is_saved_too()
    {
        var (c, _, own, other) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(OwnerId);
        _gated = new GatedDbFactory(new TestDb(pg));
        var cut = Render(c, OwnerId, CampaignRole.Owner);
        var gate = _gated.Hold();

        // Found and ticked in one step each: the page may draw itself again in between.
        Task first = Task.CompletedTask, second = Task.CompletedTask;
        await cut.InvokeAsync(() => { first = SwitchOf(cut, "Mira").ChangeAsync(Ticked); });
        await cut.InvokeAsync(() => { second = SwitchOf(cut, "Brom").ChangeAsync(Ticked); });
        gate.SetResult();
        await Task.WhenAll(first, second);

        var saved = await Auras().ForCampaignAsync(c, Ct);
        saved.Should().ContainKey(own).WhoseValue.InAura.Should().BeTrue();
        saved.Should().ContainKey(other).WhoseValue.InAura.Should().BeTrue();
        _live.Campaigns.Should().Equal((c, CampaignPart.Party, own), (c, CampaignPart.Party, other));
    }

    [Fact]
    public async Task A_failed_write_says_so_and_frees_the_switches()
    {
        var (c, _, own, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(OwnerId);
        _gated = new GatedDbFactory(new TestDb(pg));
        var cut = Render(c, OwnerId, CampaignRole.Owner);
        _gated.Fail();

        await SwitchOf(cut, "Mira").ChangeAsync(Ticked);

        cut.Find("p.error[role=alert]").TextContent.Should().Be(AuraPanelRules.RefusedText);
        SwitchOf(cut, "Mira").HasAttribute("disabled").Should().BeFalse();
        _live.Campaigns.Should().BeEmpty();
        _gated.Before = null;
        (await Auras().ForCampaignAsync(c, Ct)).Should().NotContainKey(own);
    }

    [Fact]
    public async Task A_change_refused_while_only_looking_tells_the_page()
    {
        var (c, _, _, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(OwnerId, readOnly: true);
        var told = 0;
        var cut = Render(c, OwnerId, CampaignRole.Owner);
        cut.Render(p => p.Add(x => x.OnLookOnly, () => told++));

        await SwitchOf(cut, "Mira").ChangeAsync(Ticked);

        told.Should().Be(1);
        cut.FindAll("p.error").Should().BeEmpty();
        SwitchOf(cut, "Mira").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_hero_without_a_sheet_is_not_listed()
    {
        var (c, _, _, _) = await WorldAsync();
        await HeroAsync(pg, c, PlayerId, "Sheetless", null);
        using var _ = pg.Session.RunAsUser(OwnerId);

        var cut = Render(c, OwnerId, CampaignRole.Owner);

        cut.FindAll(".aura-name").Select(n => n.TextContent).Should().NotContain("Sheetless");
        cut.FindAll("li.aura-row").Should().HaveCount(3);
    }
}
