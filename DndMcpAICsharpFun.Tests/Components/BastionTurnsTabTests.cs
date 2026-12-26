using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Bastions;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Bastions;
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
            .Add(c => c.IsDm, true) // the world's user owns the campaign, so a turn needs no due day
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
    public async Task An_offered_bonus_asks_for_the_hero_and_the_skill_and_the_turn_gives_it()
    {
        using var _ = pg.Session.RunAsUser(_world.User);
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var service = BastionPageWorld.Service(
            pg, _db, BastionBonusWorld.Facilities, new BastionBonusWorld.Source());
        var draft = (await service.LoadAsync(_world.Bastion, _world.User, Ct))!;
        draft.Draft.Layout.Special.Add(new SpecialPick("Gym", _world.Hero, FacilitySpace.Roomy));
        (await service.SaveAsync(draft, _world.User)).Should().BeNull();
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(service);
        var ctx = (await service.LoadAsync(_world.Bastion, _world.User, Ct))!;
        var cut = _ctx.Render<BastionTurnsTab>(p => p
            .Add(c => c.Ctx, ctx).Add(c => c.UserId, _world.User).Add(c => c.CanAct, true).Add(c => c.IsDm, true));
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("No turns yet."), Wait);

        cut.Do(() => cut.Find("select[aria-label='Order for Gym']").Change("0"));
        cut.Find("select[aria-label='Who gets the Gym bonus']").GetAttribute("value")
            .Should().Be(_world.Hero.ToString(), "the facility's hero is filled in");
        cut.Do(() => cut.Find("select[aria-label='Which bonus of Gym']").Change("gym-skills"));
        cut.Do(() => cut.Find("select[aria-label='Skill for Skills']").Change("Stealth"));
        cut.Do(() => Button(cut, "Take turn").Click());

        cut.WaitForAssertion(() => cut.FindAll(".bastion-turn").Should().ContainSingle(), Wait);
        Errors(cut).Should().BeEmpty();
        var boon = (await pg.HeroStateAsync(_world.Hero)).Boons.Should().ContainSingle().Subject;
        boon.Key.Should().Be("gym-skills");
        boon.Picks.Should().Equal("Stealth");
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