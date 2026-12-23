using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using BastionsPage = DndMcpAICsharpFun.CompanionUI.Pages.Bastions.Bastions;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Bastions page over the real service: the Create button of the new Bastion form.</summary>
[Collection("postgres")]
public sealed class BastionsPageTests(PostgresFixture pg) : IAsyncLifetime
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

    private BastionService Service(IDbContextFactory<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext> db) => new(
        new BastionRepository(db, TimeProvider.System, pg.Gate), new HeroRepository(db, TimeProvider.System, pg.Gate),
        new CampaignRepository(db, TimeProvider.System, pg.Gate), Substitute.For<IBastionDataSource>(), TimeProvider.System,
        new CryptoRandomSource());

    private IRenderedComponent<BastionsPage> Render()
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("mira");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, _user.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(Service(_db));
        var cut = _ctx.Render<BastionsPage>();
        cut.WaitForAssertion(() => cut.Find(".heroes-page").TextContent.Should().Contain("No Bastions yet."), Wait);
        cut.Do(() => cut.Find("button:contains('New Bastion')").Click());
        cut.WaitForAssertion(() => cut.Find(".save-prompt"), Wait);
        return cut;
    }

    private static AngleSharp.Dom.IElement Create(IRenderedComponent<BastionsPage> cut) => cut.Find(".save-prompt .btn--primary");
    private static void Name(IRenderedComponent<BastionsPage> cut, string name) => cut.Do(() => cut.Find(".save-prompt input").Input(name));
    private static string Error(IRenderedComponent<BastionsPage> cut) => cut.Find(".save-prompt p.error").TextContent;
    private string Uri => _ctx.Services.GetRequiredService<NavigationManager>().Uri;

    private async Task<int> BastionsAsync()
    {
        using var _ = pg.Session.EnterSystemMode("test");
        await using var db = new TestDb(pg).CreateDbContext();
        return await db.Bastions.CountAsync(Ct);
    }

    [Fact]
    public async Task A_second_press_creates_one_Bastion_and_opens_it()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        Name(cut, "Keep");
        var before = _db.Calls;
        var gate = _db.Hold();

        cut.Do(() => Create(cut).Click());
        cut.WaitForAssertion(() => Create(cut).HasAttribute("disabled").Should().BeTrue(), Wait);
        cut.Do(() => Create(cut).Click());
        await cut.InvokeAsync(() => { });
        _db.Calls.Should().Be(before + 1);
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => Uri.Should().Contain("/bastions/").And.EndWith("?edit=True"), Wait);
        (await BastionsAsync()).Should().Be(1);
    }

    [Fact]
    public void A_blank_name_is_refused_and_cancel_removes_the_line()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();

        cut.Do(() => Create(cut).Click());

        cut.WaitForAssertion(() => Error(cut).Should().Be(BastionService.ValidateName("")), Wait);
        Create(cut).HasAttribute("disabled").Should().BeFalse();
        cut.Do(() => cut.Find(".save-prompt .btn--ghost").Click());
        cut.WaitForAssertion(() => cut.FindAll(".save-prompt").Should().BeEmpty(), Wait);
        cut.Do(() => cut.Find("button:contains('New Bastion')").Click());
        cut.WaitForAssertion(() => cut.Find(".save-prompt"), Wait);
        cut.FindAll(".save-prompt p.error").Should().BeEmpty();
    }

    [Fact]
    public void A_failed_create_keeps_the_name_and_unlocks()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        Name(cut, "Keep");
        _db.Fail();

        cut.Do(() => Create(cut).Click());

        cut.WaitForAssertion(() => Error(cut).Should().Be("The Bastion couldn't be created. Try again."), Wait);
        cut.Find(".save-prompt input").GetAttribute("value").Should().Be("Keep");
        Create(cut).HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public void A_create_while_only_looking_shows_the_look_only_line()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        Name(cut, "Keep");
        _db.Before = () => Task.FromException(new LookOnlyException());

        cut.Do(() => Create(cut).Click());

        cut.WaitForAssertion(() => Error(cut).Should().Be(LookOnlyException.Text), Wait);
    }
}
