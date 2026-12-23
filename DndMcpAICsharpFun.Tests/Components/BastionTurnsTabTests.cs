using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Bastions;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Turns tab over the real service: Take turn, Spend and Give.</summary>
[Collection("postgres")]
public sealed class BastionTurnsTabTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private GatedDbFactory _db = null!;
    private BastionPageWorld _world = null!;
    private int _mutated;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        _world = await BastionPageWorld.SeedAsync(pg, Ct);
        await _world.StockAsync(pg, Ct);
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private async Task<IRenderedComponent<BastionTurnsTab>> RenderAsync()
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var service = BastionPageWorld.Service(pg, _db);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(service);
        var ctx = (await service.LoadAsync(_world.Bastion, _world.User, Ct))!;
        var cut = _ctx.Render<BastionTurnsTab>(p => p
            .Add(c => c.Ctx, ctx)
            .Add(c => c.UserId, _world.User)
            .Add(c => c.CanAct, true)
            .Add(c => c.OnMutated, () => _mutated++));
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("No turns yet."), Wait);
        return cut;
    }

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<BastionTurnsTab> cut, string text) =>
        cut.FindAll("button").Single(b => b.TextContent.Trim() == text);

    private static string[] Errors(IRenderedComponent<BastionTurnsTab> cut) => [.. cut.FindAll("p.error").Select(e => e.TextContent)];

    private static string[] Statuses(IRenderedComponent<BastionTurnsTab> cut) => [.. cut.FindAll("p[role=status]").Select(e => e.TextContent)];

    private static void Spend(IRenderedComponent<BastionTurnsTab> cut, int gp) =>
        cut.Do(() => cut.Find("input[aria-label='GP to spend from the Stores']").Change(gp.ToString()));

    private static void Give(IRenderedComponent<BastionTurnsTab> cut, long hero) =>
        cut.Do(() => cut.Find("select[aria-label='Give Potion to']").Change(hero.ToString()));

    private async Task PressTwiceAsync(IRenderedComponent<BastionTurnsTab> cut, string button)
    {
        var before = _db.Calls;
        var gate = _db.Hold();
        cut.Do(() => Button(cut, button).Click());
        cut.WaitForAssertion(() => Button(cut, button).HasAttribute("disabled").Should().BeTrue(), Wait);
        cut.Do(() => Button(cut, button).Click());
        await cut.InvokeAsync(() => { });
        _db.Calls.Should().Be(before + 1);
        _db.Before = null;
        gate.SetResult();
    }

    [Fact]
    public async Task A_second_press_of_Take_turn_takes_one_turn()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = await RenderAsync();

        await PressTwiceAsync(cut, "Take turn");

        cut.WaitForAssertion(() => cut.FindAll(".bastion-turn").Should().ContainSingle(), Wait);
        Errors(cut).Should().BeEmpty();
        _mutated.Should().Be(1);
    }

    [Fact]
    public async Task A_turn_on_a_stale_page_shows_the_stale_text_and_Reload()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = await RenderAsync();
        await TouchAsync();

        cut.Do(() => Button(cut, "Take turn").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().Equal(BastionRepository.StaleMessage), Wait);
        Button(cut, "Reload").Should().NotBeNull();
        Button(cut, "Take turn").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_failed_turn_shows_the_sentence_and_unlocks()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = await RenderAsync();
        _db.Fail();

        cut.Do(() => Button(cut, "Take turn").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().Equal("The turn couldn't be taken. Try again."), Wait);
        Button(cut, "Take turn").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_second_press_of_Spend_spends_once()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = await RenderAsync();
        Spend(cut, 100);

        await PressTwiceAsync(cut, "Spend");

        cut.WaitForAssertion(() => Statuses(cut).Should().Equal("Spent 100 GP from the Stores."), Wait);
        (await _world.RowAsync(pg, Ct)).StoreGold.Should().Be(400);
    }

    [Fact]
    public async Task A_refused_spend_keeps_the_amount_and_the_next_one_replaces_the_line()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = await RenderAsync();
        Spend(cut, 900);

        cut.Do(() => Button(cut, "Spend").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().ContainSingle(), Wait);
        cut.Find("input[aria-label='GP to spend from the Stores']").GetAttribute("value").Should().Be("900");
        Spend(cut, 100);
        cut.Do(() => Button(cut, "Spend").Click());
        cut.WaitForAssertion(() => Statuses(cut).Should().Equal("Spent 100 GP from the Stores."), Wait);
        Errors(cut).Should().BeEmpty();
    }

    [Fact]
    public async Task A_failed_spend_shows_the_sentence_and_unlocks()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = await RenderAsync();
        Spend(cut, 100);
        _db.Fail();

        cut.Do(() => Button(cut, "Spend").Click());

        cut.WaitForAssertion(() => Errors(cut).Should().Equal("That didn't work. Try again."), Wait);
        Button(cut, "Spend").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task Starting_another_action_removes_the_message_of_the_one_before()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = await RenderAsync();
        cut.Do(() => Button(cut, "Maintain").Click());
        cut.WaitForAssertion(() => cut.Find("input[type=checkbox]"), Wait);
        cut.Do(() => cut.Find("input[type=checkbox]").Change(false));
        cut.Do(() => Button(cut, "Take turn").Click());
        cut.WaitForAssertion(() => Errors(cut).Should().Equal("The event roll must be a number from 1 to 100."), Wait);
        Spend(cut, 100);

        cut.Do(() => Button(cut, "Spend").Click());

        cut.WaitForAssertion(() => Statuses(cut).Should().Equal("Spent 100 GP from the Stores."), Wait);
        Errors(cut).Should().BeEmpty();
    }

    [Fact]
    public async Task An_item_chosen_while_a_spend_runs_is_given_after_it()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        var cut = await RenderAsync();
        Spend(cut, 100);
        var gate = _db.Hold();
        cut.Do(() => Button(cut, "Spend").Click());
        cut.WaitForAssertion(() => Button(cut, "Spend").HasAttribute("disabled").Should().BeTrue(), Wait);

        Give(cut, _world.Hero);
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => Statuses(cut).Should().Equal("Gave 1 × Potion to Vex."), Wait);
        var row = await _world.RowAsync(pg, Ct);
        row.StoreGold.Should().Be(400);
        row.Stores.Should().ContainSingle().Which.Quantity.Should().Be(1);
    }

    // Someone else saves the Bastion, so the page's version is old.
    private async Task TouchAsync()
    {
        using var system = pg.Session.EnterSystemMode("test");
        await using var db = new TestDb(pg).CreateDbContext();
        var row = await db.Bastions.SingleAsync(b => b.Id == _world.Bastion, Ct);
        row.Name = "Changed";
        await db.SaveChangesAsync(Ct);
    }
}
