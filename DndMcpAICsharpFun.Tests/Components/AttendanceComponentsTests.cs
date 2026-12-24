using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>Joining a session on the pages, over the real repository and row-level security.</summary>
[Collection("postgres")]
public sealed class AttendanceComponentsTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static TimeSpan Wait => TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly SessionWorld _w = new(pg);
    private long _campaign;
    private long _aria;
    private long _brom;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        // The database itself says whether a session was forgotten.
        _w.Clock.SetUtcNow(TimeProvider.System.GetUtcNow());
        _campaign = await _w.CampaignAsync(isPublic: true);
        _aria = await ComponentWorld.HeroAsync(pg, _campaign, PlayerId, "Aria", null);
        _brom = await ComponentWorld.HeroAsync(pg, _campaign, CoDmId, "Brom", null);
        var db = new TestDb(pg);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton(new AttendanceRepository(db, _w.Live));
        _ctx.Services.AddSingleton(new CampaignPresence(
            new LiveConnections(), _w.Live, TimeProvider.System, NullLogger<CampaignPresence>.Instance));
        _ctx.Services.AddSingleton(new HeroRepository(db, TimeProvider.System, pg.Gate, _w.Live));
        _ctx.Services.AddSingleton(new EncounterLibraryRepository(db, TimeProvider.System, _w.Live));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private AttendanceRepository Repo => new(new TestDb(pg), _w.Live);

    private IRenderedComponent<JoinSession> Question(long user) =>
        _ctx.Render<JoinSession>(p => p
            .Add(c => c.CampaignId, _campaign).Add(c => c.UserId, user).Add(c => c.CanChange, true));

    private IRenderedComponent<AttendanceBar> Bar(bool canControl) =>
        _ctx.Render<AttendanceBar>(p => p.Add(c => c.CampaignId, _campaign).Add(c => c.CanControl, canControl));

    private Task<IReadOnlySet<long>?> InSessionAsync() =>
        _w.AsAsync(OwnerId, () => Repo.HeroIdsAsync(_campaign, Ct));

    private static bool[] Ticks(IRenderedComponent<JoinSession> cut) =>
        [.. cut.FindAll(".join-heroes input").Select(i => i.HasAttribute("checked"))];

    [Fact]
    public async Task A_player_joins_with_one_of_two_heroes_and_a_reload_keeps_the_ticks()
    {
        await using (var db = pg.NewContext())
        {
            db.Heroes.Add(new Hero(0, _campaign, "Cora", DateTime.UtcNow)
            {
                UserId = PlayerId, Standing = HeroStanding.Former,
            });
            await db.SaveChangesAsync(Ct);
        }

        await _w.RunAsync(_campaign);
        using var _ = pg.Session.RunAsUser(PlayerId);
        var cut = Question(PlayerId);
        cut.WaitForAssertion(() => Ticks(cut).Should().Equal(true, true), Wait);

        cut.Do(() => cut.FindAll(".join-heroes input")[1].Change(false));
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        Ticks(cut).Should().Equal(true, false);

        cut.Do(() => cut.Find("button.join-yes").Click());
        cut.WaitForAssertion(() => cut.FindAll("button.join-yes").Should().BeEmpty(), Wait);
        (await InSessionAsync()).Should().BeEquivalentTo([_aria]);

        // A joined player can leave again, and comes back with what they choose.
        cut.WaitForAssertion(() => cut.Find("button.join-no:not([disabled])"), Wait);
        cut.Do(() => cut.Find("button.join-no").Click());
        cut.WaitForAssertion(() =>
        {
            cut.FindAll("button.join-no").Should().BeEmpty();
            cut.Find("button.join-open:not([disabled])");
        }, Wait);
        (await InSessionAsync()).Should().BeEmpty();
        cut.Do(() => cut.Find("button.join-open").Click());
        cut.Do(() => cut.FindAll(".join-heroes input")[1].Change(false));
        cut.Do(() => cut.Find("button.join-yes").Click());
        cut.WaitForAssertion(() => cut.FindAll("button.join-yes").Should().BeEmpty(), Wait);
        (await InSessionAsync()).Should().BeEquivalentTo([_aria]);
    }

    [Fact]
    public async Task A_join_after_the_DM_took_the_player_out_says_so_and_offers_nothing_more()
    {
        var session = (await _w.RunAsync(_campaign)).Id;
        using var _ = pg.Session.RunAsUser(PlayerId);
        var cut = Question(PlayerId);
        cut.WaitForAssertion(() => cut.Find("button.join-yes"), Wait);
        await _w.AsAsync(OwnerId, () => Repo.SetPlayerAsync(_campaign, session, PlayerId, false, Ct));

        cut.Do(() => cut.Find("button.join-yes").Click());

        cut.WaitForAssertion(() =>
        {
            cut.Find(".join-session [role=alert]");
            cut.FindAll("button").Should().BeEmpty();
        }, Wait);
        (await InSessionAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task The_DM_switches_a_hero_and_takes_the_player_out()
    {
        await _w.RunAsync(_campaign);
        using var _ = pg.Session.RunAsUser(OwnerId);
        var cut = Bar(canControl: true);
        var player = $"li[data-user='{PlayerId}'] button.person";
        cut.WaitForAssertion(() => cut.Find(player), Wait);
        cut.Do(() => cut.Find(player).Click());

        cut.Do(() => cut.FindAll(".person-controls input")[0].Change(true));
        cut.WaitForAssertion(
            () => cut.FindAll(".person-controls input").Select(i => i.HasAttribute("checked")).Should().Equal(true),
            Wait);
        (await InSessionAsync()).Should().BeEquivalentTo([_aria]);

        cut.Do(() => cut.Find("button.person-toggle").Click());
        cut.WaitForAssertion(
            () => cut.FindAll(".person-controls input").Should().OnlyContain(i => !i.HasAttribute("checked")), Wait);
        (await InSessionAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Members_see_who_is_there_only_a_DM_gets_controls_and_a_public_watcher_sees_nothing()
    {
        await _w.RunAsync(_campaign);
        (long User, bool ReadOnly, bool CanControl, bool Sees, bool Asked, bool Controls)[] rows =
        [
            (PlayerId, false, false, true, true, false),
            (ViewerId, false, false, true, false, false),
            (StrangerId, false, false, false, false, false),
            (CoDmId, false, true, true, true, true),
            (CoDmId, true, true, true, false, false), // an admin who only looks
        ];

        foreach (var row in rows)
        {
            using var _ = pg.Session.RunAsUser(row.User, readOnly: row.ReadOnly);
            var bar = Bar(row.CanControl);
            var question = Question(row.User);
            var why = $"user {row.User}, look only {row.ReadOnly}";
            if (row.Sees) bar.WaitForAssertion(() => bar.Find(".attendance-line li"), Wait);
            if (row.Asked) question.WaitForAssertion(() => question.Find("button.join-yes"), Wait);
            // A read that is refused or empty draws nothing; give it the same time the others needed.
            await bar.InvokeAsync(() => bar.Instance.ReloadFromLiveAsync());
            await question.InvokeAsync(() => question.Instance.ReloadFromLiveAsync());

            bar.FindAll(".attendance-line li").Any().Should().Be(row.Sees, why);
            bar.FindAll("button.person").Any().Should().Be(row.Controls, why);
            question.FindAll("button").Any().Should().Be(row.Asked, why);
        }
    }

    [Fact]
    public async Task The_start_list_names_who_will_join()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var cut = _ctx.Render<EncounterStartList>(p => p
            .Add(c => c.CampaignId, _campaign).Add(c => c.UserId, OwnerId)
            .Add(c => c.Start, (_, _) => Task.FromResult(true)));
        cut.WaitForAssertion(() => Named(cut).Should().Contain("Aria").And.Contain("Brom"), Wait);

        var session = (await _w.RunAsync(_campaign)).Id;
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        cut.Find(".start-enc-nobody");

        await _w.AsAsync(CoDmId, () => Repo.JoinAsync(_campaign, session, [_brom], Ct));
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        Named(cut).Should().Contain("Brom").And.NotContain("Aria");
    }

    private static string Named(IRenderedComponent<EncounterStartList> cut) =>
        string.Concat(cut.FindAll(".start-enc-party").Select(e => e.TextContent));
}