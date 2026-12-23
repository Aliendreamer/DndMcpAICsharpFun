using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using CampaignsPage = DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.Campaigns;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Campaigns page over the real repository: the Create button of the new campaign form.</summary>
[Collection("postgres")]
public sealed class CampaignsListPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private GatedDbFactory _db = null!;
    private long _user;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        _user = await new UserRepository(new TestDb(pg), TimeProvider.System).CreateAsync("mira", Ct);
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<CampaignsPage> Render()
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("mira");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, _user.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(TimeProvider.System);
        _ctx.Services.AddSingleton(new CampaignRepository(_db, TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(new CampaignMemberService(_db, pg.Gate, new RecordingAnnouncer()));
        var cut = _ctx.Render<CampaignsPage>();
        cut.WaitForAssertion(() => cut.Find(".campaigns-body p.muted").TextContent.Should().Contain("No campaigns yet"), Wait);
        cut.Do(() => cut.Find("button:contains('New Campaign')").Click());
        cut.WaitForAssertion(() => cut.Find(".create-form"), Wait);
        return cut;
    }

    private async Task<int> CampaignsAsync()
    {
        using var _ = pg.Session.EnterSystemMode("test");
        await using var db = new TestDb(pg).CreateDbContext();
        return await db.Campaigns.CountAsync(Ct);
    }

    private static AngleSharp.Dom.IElement Create(IRenderedComponent<CampaignsPage> cut) => cut.Find(".create-form .btn-primary");
    private static void Name(IRenderedComponent<CampaignsPage> cut, string name) => cut.Do(() => cut.Find(".create-form input").Change(name));
    private static string Error(IRenderedComponent<CampaignsPage> cut) => cut.Find(".create-form p.error").TextContent;

    [Fact]
    public async Task A_second_press_creates_one_campaign_and_the_form_closes()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        Name(cut, "Strahd");
        var before = _db.Calls;
        var gate = _db.Hold();

        cut.Do(() => Create(cut).Click());
        cut.WaitForAssertion(() => Create(cut).HasAttribute("disabled").Should().BeTrue(), Wait);
        cut.Do(() => Create(cut).Click());
        await cut.InvokeAsync(() => { });
        _db.Calls.Should().Be(before + 1);
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".campaign-card").Should().ContainSingle(), Wait);
        cut.FindAll(".create-form").Should().BeEmpty();
        (await CampaignsAsync()).Should().Be(1);
    }

    [Fact]
    public void A_blank_name_is_refused_and_cancel_removes_the_line()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();

        cut.Do(() => Create(cut).Click());

        cut.WaitForAssertion(() => Error(cut).Should().Be("Name is required."), Wait);
        cut.Do(() => cut.Find(".create-form button:contains('Cancel')").Click());
        cut.WaitForAssertion(() => cut.FindAll(".create-form").Should().BeEmpty(), Wait);
        cut.Do(() => cut.Find("button:contains('New Campaign')").Click());
        cut.WaitForAssertion(() => cut.Find(".create-form"), Wait);
        cut.FindAll(".create-form p.error").Should().BeEmpty();
    }

    [Fact]
    public void A_failed_create_keeps_what_was_typed_and_unlocks()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        Name(cut, "Strahd");
        _db.Fail();

        cut.Do(() => Create(cut).Click());

        cut.WaitForAssertion(() => Error(cut).Should().Be("The campaign couldn't be created. Try again."), Wait);
        cut.Find(".create-form input").GetAttribute("value").Should().Be("Strahd");
        Create(cut).HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_second_accept_answers_once_and_the_buttons_are_locked_meanwhile()
    {
        var owner = await new UserRepository(new TestDb(pg), TimeProvider.System).CreateAsync("dm", Ct);
        var campaign = await pg.CampaignAsync(owner, "Strahd");
        await pg.MemberAsync(campaign, _user, CampaignRole.Player, MembershipStatus.Invited);
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        cut.Do(() => cut.Find(".create-form button:contains('Cancel')").Click());
        cut.Do(() => cut.Find(".page-tab[data-name='Invites']").Click());
        cut.WaitForAssertion(() => cut.Find(".campaign-card-actions .btn-primary"), Wait);
        var before = _db.Calls;
        var gate = _db.Hold();
        AngleSharp.Dom.IElement Accept() => cut.Find(".campaign-card-actions .btn-primary");

        var first = Accept().ClickAsync(new());
        var second = Accept().ClickAsync(new());
        await cut.InvokeAsync(() => { });
        _db.Calls.Should().Be(before + 1);
        cut.FindAll(".campaign-card-actions button").Should().OnlyContain(b => b.HasAttribute("disabled"));
        _db.Before = null;
        gate.SetResult();
        await Task.WhenAll(first, second);

        cut.Markup.Should().NotContain(CampaignsPageModel.InviteGoneNotice).And.Contain("No pending invites.");
    }

    [Fact]
    public void A_create_while_only_looking_shows_the_look_only_line()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        Name(cut, "Strahd");
        _db.Before = () => Task.FromException(new LookOnlyException());

        cut.Do(() => Create(cut).Click());

        cut.WaitForAssertion(() => Error(cut).Should().Be(LookOnlyException.Text), Wait);
    }
}
