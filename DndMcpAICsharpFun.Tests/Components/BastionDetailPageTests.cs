using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using BastionPage = DndMcpAICsharpFun.CompanionUI.Pages.Bastions.BastionDetail;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>One Bastion's page over the real service: Save, Delete, the link buttons and the campaign select.</summary>
[Collection("postgres")]
public sealed class BastionDetailPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private GatedDbFactory _db = null!;
    private BastionPageWorld _world = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        _world = await BastionPageWorld.SeedAsync(pg, Ct);
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<BastionPage> Render()
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("mira");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, _world.User.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(BastionPageWorld.Service(pg, _db));
        _ctx.Services.AddSingleton(pg.Gate);
        _ctx.Services.GetRequiredService<NavigationManager>().NavigateTo($"bastions/{_world.Bastion}?edit=True");
        var cut = _ctx.Render<BastionPage>(p => p.Add(c => c.Id, _world.Bastion));
        cut.WaitForAssertion(() => cut.Find("select[aria-label='Hero to link'] option[value='" + _world.Hero + "']"), Wait);
        return cut;
    }

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<BastionPage> cut, string text) =>
        cut.FindAll("button").Single(b => b.TextContent.Trim() == text);

    private static string[] Errors(IRenderedComponent<BastionPage> cut) => [.. cut.FindAll("p.error").Select(e => e.TextContent)];

    private async Task<int> LinksAsync()
    {
        using var _ = pg.Session.EnterSystemMode("test");
        await using var db = new TestDb(pg).CreateDbContext();
        return await db.BastionHeroes.CountAsync(Ct);
    }

    private static void ChooseHero(IRenderedComponent<BastionPage> cut, long hero) =>
        cut.Do(() => cut.Find("select[aria-label='Hero to link']").Change(hero.ToString()));

    // Holds the database, presses the button twice and lets go: only one context may have been asked for while held.
    private async Task PressTwiceAsync(IRenderedComponent<BastionPage> cut, Func<AngleSharp.Dom.IElement> button)
    {
        var before = _db.Calls;
        var gate = _db.Hold();
        button().Click();
        cut.WaitForAssertion(() => button().HasAttribute("disabled").Should().BeTrue(), Wait);
        button().Click();
        await cut.InvokeAsync(() => { });
        _db.Calls.Should().Be(before + 1);
        _db.Before = null;
        gate.SetResult();
    }

    [Fact]
    public async Task A_second_press_of_Save_saves_once()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = Render();
        cut.Do(() => cut.Find(".hero-toolbar input").Change("Tower"));

        await PressTwiceAsync(cut, () => Button(cut, "Save Bastion"));

        cut.WaitForAssertion(() => cut.Find("h1").TextContent.Should().Be("Tower"), Wait);
        (await _world.RowAsync(pg, Ct)).History.Should().ContainSingle();
    }

    [Fact]
    public void A_refused_save_says_why_and_unlocks_and_a_working_copy_edit_removes_it()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = Render();
        cut.Do(() => cut.Find(".hero-toolbar input").Change(""));

        cut.Do(() => Button(cut, "Save Bastion").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().Equal("The Bastion needs a name."), Wait);
        Button(cut, "Save Bastion").HasAttribute("disabled").Should().BeFalse();
        cut.Do(() => cut.Find("select").Change("7"));
        cut.WaitForAssertion(() => Errors(cut).Should().BeEmpty(), Wait);
    }

    [Fact]
    public void A_failed_save_keeps_the_typed_name_and_unlocks()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = Render();
        cut.Do(() => cut.Find(".hero-toolbar input").Change("Tower"));
        _db.Fail();

        cut.Do(() => Button(cut, "Save Bastion").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().Equal("The Bastion couldn't be saved. Try again."), Wait);
        cut.Find(".hero-toolbar input").GetAttribute("value").Should().Be("Tower");
        Button(cut, "Save Bastion").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_second_press_of_Link_links_once()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = Render();
        ChooseHero(cut, _world.Hero);

        await PressTwiceAsync(cut, () => Button(cut, "Link hero"));

        cut.WaitForAssertion(() => cut.FindAll("a").Select(a => a.TextContent).Should().Contain("Vex"), Wait);
        Errors(cut).Should().BeEmpty();
        (await LinksAsync()).Should().Be(1);
    }

    [Fact]
    public void A_failed_link_shows_the_sentence_and_unlocks()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = Render();
        ChooseHero(cut, _world.Hero);
        _db.Fail();

        cut.Do(() => Button(cut, "Link hero").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().Equal("That didn't work. Try again."), Wait);
        Button(cut, "Link hero").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_campaign_chosen_while_a_link_runs_is_saved_after_it()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = Render();
        ChooseHero(cut, _world.Hero);
        var gate = _db.Hold();
        cut.Do(() => Button(cut, "Link hero").Click());
        cut.WaitForAssertion(() => Button(cut, "Link hero").HasAttribute("disabled").Should().BeTrue(), Wait);

        cut.Do(() => cut.FindAll("select").Single(s => s.TextContent.Contains("Phandalin")).Change(_world.Campaign.ToString()));
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.Find("p.hero-subline").TextContent.Should().Contain("1 hero(es) linked · Phandalin"), Wait);
        (await _world.RowAsync(pg, Ct)).CampaignId.Should().Be(_world.Campaign);
        (await LinksAsync()).Should().Be(1);
        Errors(cut).Should().BeEmpty();
    }

    [Fact]
    public async Task A_second_press_of_Delete_deletes_once_and_leaves_the_page()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = Render();
        _ctx.Services.GetRequiredService<NavigationManager>().NavigateTo($"bastions/{_world.Bastion}");
        cut.Render(p => p.Add(c => c.Id, _world.Bastion));
        cut.WaitForAssertion(() => Button(cut, "Delete Bastion"), Wait);
        cut.Do(() => Button(cut, "Delete Bastion").Click());
        cut.WaitForAssertion(() => cut.Find(".hero-delete-confirm"), Wait);

        await PressTwiceAsync(cut, () => cut.Find(".hero-delete-confirm .btn--danger"));

        cut.WaitForAssertion(() => _ctx.Services.GetRequiredService<NavigationManager>().Uri.Should().EndWith("/bastions"), Wait);
    }

    [Fact]
    public void A_failed_delete_shows_the_sentence_and_unlocks()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = Render();
        _ctx.Services.GetRequiredService<NavigationManager>().NavigateTo($"bastions/{_world.Bastion}");
        cut.Render(p => p.Add(c => c.Id, _world.Bastion));
        cut.WaitForAssertion(() => Button(cut, "Delete Bastion"), Wait);
        cut.Do(() => Button(cut, "Delete Bastion").Click());
        cut.WaitForAssertion(() => cut.Find(".hero-delete-confirm"), Wait);
        _db.Fail();

        cut.Do(() => cut.Find(".hero-delete-confirm .btn--danger").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().Equal("The Bastion couldn't be deleted. Try again."), Wait);
        cut.Find(".hero-delete-confirm .btn--danger").HasAttribute("disabled").Should().BeFalse();
    }
}
