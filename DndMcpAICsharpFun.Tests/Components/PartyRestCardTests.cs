using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The "Party rest" card over the real rest service and row-level security.</summary>
[Collection("postgres")]
public sealed class PartyRestCardTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static TimeSpan Wait => TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly Combat.Live.RecordingAnnouncer _live = new();
    private GatedDbFactory _db = null!;
    private long _campaign;
    private int _changed;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        _campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton(new RestRepository(
            _db, Classes(), new FixedFeatureUses(), new CryptoRandomSource(), TimeProvider.System, _live));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    internal static IClassDataSource Classes()
    {
        var source = Substitute.For<IClassDataSource>();
        source.GetClassAsync(Arg.Any<string>(), Arg.Any<DndVersion>(), Arg.Any<CancellationToken>())
            .Returns(call => call.ArgAt<string>(0) == "Artificer"
                ? null
                : new ClassData(call.ArgAt<string>(0), call.ArgAt<DndVersion>(1),
                    new ClassFields(new HitDice(1, 8), null, null, null, null, null, null), []));
        return source;
    }

    private async Task<long> HeroAsync(string name, int hp = 10)
    {
        var sheet = ComponentWorld.PlainSheet();
        (sheet.MaxHitPoints, sheet.CurrentHitPoints) = (30, hp);
        return await ComponentWorld.HeroAsync(pg, _campaign, PlayerId, name, sheet);
    }

    private async Task<List<Hero>> HeroesAsync()
    {
        await using var db = pg.NewContext();
        var heroes = await db.Heroes.AsNoTracking().Where(h => h.CampaignId == _campaign).OrderBy(h => h.Id).ToListAsync(Ct);
        foreach (var hero in heroes)
            hero.State = await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == hero.Id, Ct);
        return heroes;
    }

    private async Task<IRenderedComponent<PartyRestCard>> RenderAsync()
    {
        var heroes = await HeroesAsync();
        return _ctx.Render<PartyRestCard>(p => p
            .Add(c => c.CampaignId, _campaign)
            .Add(c => c.Heroes, heroes)
            .Add(c => c.Changed, () => { _changed++; }));
    }

    /// <summary>What the page does on a live change: it reads the heroes and hands them to the card.</summary>
    private async Task ReloadAsync(IRenderedComponent<PartyRestCard> cut)
    {
        var heroes = await HeroesAsync();
        cut.Render(p => p.Add(c => c.Heroes, heroes));
    }

    private static void Press(IRenderedComponent<PartyRestCard> cut, string text) =>
        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == text).Click());

    private static void Tick(IRenderedComponent<PartyRestCard> cut, string name, bool on) =>
        cut.Do(() => cut.FindAll("label.rest-check").Single(l => l.TextContent.Trim() == name)
            .QuerySelector("input")!.Change(on));

    private static (string Name, bool Ticked)[] Ticks(IRenderedComponent<PartyRestCard> cut) =>
        [.. cut.FindAll("label.rest-check")
            .Select(l => (l.TextContent.Trim(), l.QuerySelector("input")!.HasAttribute("checked")))];

    private static bool Locked(IRenderedComponent<PartyRestCard> cut, string text) =>
        cut.FindAll("button").Single(b => b.TextContent.Trim() == text).HasAttribute("disabled");

    private static string[] Lines(IRenderedComponent<PartyRestCard> cut) =>
        [.. cut.FindAll("[role=status], [role=alert]").Select(e => e.TextContent.Trim())];

    private static string[] OpenLines(IRenderedComponent<PartyRestCard> cut) =>
        [.. cut.FindAll(".party-rest-open li").Select(e => e.TextContent.Trim())];

    private static string[] Preview(IRenderedComponent<PartyRestCard> cut) =>
        [.. cut.FindAll(".party-rest-preview li").Select(e => e.TextContent.Trim())];

    private static string[] Gold(IRenderedComponent<PartyRestCard> cut) =>
        [.. cut.FindAll("button.btn--primary").Select(b => b.TextContent.Trim())];

    private async Task SetStateAsync(long hero, Action<HeroState> change)
    {
        await using var db = pg.NewContext();
        var row = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == hero, Ct);
        change(row);
        await db.SaveChangesAsync(Ct);
    }

    private async Task<int> HpAsync(long hero) => (await pg.HeroStateAsync(hero)).CurrentHp;

    private async Task<int> EntriesAsync()
    {
        await using var db = pg.NewContext();
        return await db.CampaignLogEntries.CountAsync(e => e.Kind == CampaignLogKind.Rest, Ct);
    }

    [Fact]
    public async Task Opening_the_card_ticks_every_hero_and_changes_nothing()
    {
        var alda = await HeroAsync("Alda");
        await HeroAsync("Bren");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();

        Press(cut, "Party rest");

        Ticks(cut).Should().Equal(("Alda", true), ("Bren", true));
        (await HpAsync(alda)).Should().Be(10);
        _changed.Should().Be(0);

        Press(cut, "Cancel");

        cut.FindAll("label.rest-check").Should().BeEmpty();
    }

    [Fact]
    public async Task With_no_hero_ticked_both_rests_are_locked()
    {
        await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");

        Tick(cut, "Alda", false);

        Locked(cut, "Short rest").Should().BeTrue();
        Locked(cut, "Long rest").Should().BeTrue();
    }

    [Fact]
    public async Task A_long_rest_asks_once_more_and_names_who_rested_and_who_did_not()
    {
        var alda = await HeroAsync("Alda");
        await HeroAsync("Bren");
        await HeroAsync("Cole", hp: 0);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");

        Press(cut, "Long rest");

        cut.Markup.Should().Contain("Take a long rest with 3 heroes?");
        (await HpAsync(alda)).Should().Be(10);
        cut.WaitForAssertion(() => Preview(cut).Should().HaveCount(3), Wait);

        Press(cut, "Take the long rest");

        cut.WaitForAssertion(
            () => Lines(cut).Should().Equal("Rested: Alda, Bren. Not rested: Cole (0 HP)."), Wait);
        cut.FindAll("label.rest-check").Should().BeEmpty("the form closes");
        (await HpAsync(alda)).Should().Be(30);
        _changed.Should().Be(1);
    }

    [Fact]
    public async Task Cancelling_the_question_keeps_the_form_and_an_unticked_hero_stays_out()
    {
        var alda = await HeroAsync("Alda");
        var bren = await HeroAsync("Bren");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");
        Tick(cut, "Bren", false);
        Press(cut, "Long rest");
        cut.Markup.Should().Contain("Take a long rest with 1 hero?");

        Press(cut, "Cancel");

        Ticks(cut).Should().Equal(("Alda", true), ("Bren", false));
        (await HpAsync(alda)).Should().Be(10);

        Press(cut, "Long rest");
        cut.WaitForAssertion(() => Preview(cut).Should().HaveCount(1), Wait);
        Press(cut, "Take the long rest");

        cut.WaitForAssertion(() => Lines(cut).Should().Equal("Rested: Alda."), Wait);
        (await HpAsync(bren)).Should().Be(10);
    }

    [Fact]
    public async Task A_short_rest_opens_for_the_ticked_heroes_and_is_finished_for_everyone()
    {
        await HeroAsync("Alda");
        await HeroAsync("Bren");
        var cole = await HeroAsync("Cole");
        await using (var db = pg.NewContext())
        {
            var row = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == cole, Ct);
            row.Exhaustion = 6; // dead; at 0 HP alone a 2014 hero may still take a short rest
            await db.SaveChangesAsync(Ct);
        }

        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");

        Press(cut, "Short rest");
        cut.WaitForAssertion(() => _changed.Should().Be(1), Wait);
        await ReloadAsync(cut);

        cut.WaitForAssertion(() => OpenLines(cut).Should().Equal("Alda", "Bren"), Wait);
        Lines(cut).Should().Equal("Short rest open:", "Not rested: Cole (exhaustion 6).");
        Gold(cut).Should().Equal("Finish for everyone");

        Press(cut, "Finish for everyone");
        cut.WaitForAssertion(() => _changed.Should().Be(2), Wait);
        await ReloadAsync(cut);

        cut.WaitForAssertion(() => Lines(cut).Should().Equal("Rested: Alda, Bren."), Wait);
        OpenLines(cut).Should().BeEmpty();
        cut.FindAll("button").Select(b => b.TextContent.Trim()).Should().Equal("Party rest");
    }

    [Fact]
    public async Task The_long_question_lists_what_each_ticked_hero_gets_back()
    {
        var alda = await HeroAsync("Alda");
        await HeroAsync("Bren", hp: 30);
        await HeroAsync("Cole", hp: 0);
        await HeroAsync("Dara");
        await SetStateAsync(alda, s => s.Exhaustion = 1);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");
        Tick(cut, "Dara", false);

        Press(cut, "Long rest");

        cut.WaitForAssertion(() => Preview(cut).Should().Equal(
            "Alda: +20 HP, 1 level of exhaustion", "Bren: nothing to give back", "Cole: 0 HP, no rest"), Wait);
        cut.Markup.Should().Contain("They count as having eaten and drunk.");
        Gold(cut).Should().Equal("Take the long rest");

        Tick(cut, "Alda", false);

        cut.WaitForAssertion(() => Preview(cut).Should().HaveCount(2), Wait);
        cut.Markup.Should().NotContain("eaten and drunk");
    }

    [Fact]
    public async Task A_hero_that_changed_since_it_was_listed_is_left_out_and_the_others_rest()
    {
        var alda = await HeroAsync("Alda");
        var bren = await HeroAsync("Bren");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");
        Press(cut, "Long rest");
        cut.WaitForAssertion(() => Preview(cut).Should().HaveCount(2), Wait);
        await SetStateAsync(bren, s => (s.CurrentHp, s.UpdatedAt) = (5, s.UpdatedAt.AddSeconds(1)));

        Press(cut, "Take the long rest");

        cut.WaitForAssertion(
            () => Lines(cut).Should().Equal("Rested: Alda. Not rested: Bren (changed meanwhile)."), Wait);
        (await HpAsync(alda)).Should().Be(30);
        (await HpAsync(bren)).Should().Be(5);
    }

    [Fact]
    public async Task A_reload_lists_the_new_values_and_keeps_the_question()
    {
        var alda = await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");
        Press(cut, "Long rest");
        cut.WaitForAssertion(() => Preview(cut).Should().Equal("Alda: +20 HP"), Wait);
        await SetStateAsync(alda, s => (s.CurrentHp, s.UpdatedAt) = (5, s.UpdatedAt.AddSeconds(1)));

        await ReloadAsync(cut);

        cut.WaitForAssertion(() => Preview(cut).Should().Equal("Alda: +25 HP"), Wait);
        Press(cut, "Take the long rest");
        cut.WaitForAssertion(() => Lines(cut).Should().Equal("Rested: Alda."), Wait);
    }

    [Fact]
    public async Task An_open_rest_is_listed_with_what_finishing_gives()
    {
        var sheet = ComponentWorld.PlainSheet();
        (sheet.MaxHitPoints, sheet.CurrentHitPoints) = (30, 10);
        sheet.Classes = [new ClassLevel { Class = "Warlock", Level = 1 }];
        sheet.SpellSlots = [1, 0, 0, 0, 0, 0, 0, 0, 0];
        var alda = await ComponentWorld.HeroAsync(pg, _campaign, PlayerId, "Alda", sheet);
        var bren = await HeroAsync("Bren");
        await SetStateAsync(alda, s => (s.UsedPactSlots, s.ShortRest) = (1, new(DateTime.UtcNow, [], null)));
        await SetStateAsync(bren, s => s.ShortRest = new(DateTime.UtcNow, [], null));
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = await RenderAsync();

        cut.WaitForAssertion(
            () => OpenLines(cut).Should().Equal("Alda: 1 warlock slot when finished", "Bren"), Wait);
    }

    [Fact]
    public async Task A_hero_with_spent_dice_of_an_unknown_Hit_Die_is_named_in_the_result()
    {
        var sheet = ComponentWorld.PlainSheet();
        (sheet.MaxHitPoints, sheet.CurrentHitPoints) = (30, 10);
        sheet.Classes = [new ClassLevel { Class = "Artificer", Level = 2 }];
        var alda = await ComponentWorld.HeroAsync(pg, _campaign, PlayerId, "Alda", sheet);
        await SetStateAsync(alda, s => s.SpentHitDice = new() { [8] = 1 });
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");
        Press(cut, "Long rest");
        cut.WaitForAssertion(() => Preview(cut).Should().HaveCount(1), Wait);

        Press(cut, "Take the long rest");

        cut.WaitForAssertion(
            () => Lines(cut).Should().Equal("Rested: Alda.", "Hit Dice unknown: Alda (Artificer)."), Wait);
    }

    [Fact]
    public async Task Finishing_rests_that_are_gone_says_so()
    {
        var alda = await HeroAsync("Alda");
        await using (var db = pg.NewContext())
        {
            var row = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == alda, Ct);
            row.ShortRest = new OpenShortRest(DateTime.UtcNow, [], null);
            await db.SaveChangesAsync(Ct);
        }

        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        await using (var db = pg.NewContext())
        {
            var row = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == alda, Ct);
            row.ShortRest = null;
            await db.SaveChangesAsync(Ct);
        }

        Press(cut, "Finish for everyone");

        cut.WaitForAssertion(() => Lines(cut).Should().Contain("No short rest was finished."), Wait);
    }

    [Fact]
    public async Task A_refused_call_says_who_and_why()
    {
        await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(PlayerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");
        Press(cut, "Short rest");

        cut.WaitForAssertion(() => Lines(cut).Should().Equal("Not rested: Alda (not allowed)."), Wait);
    }

    private async Task StartFightAsync()
    {
        await using var db = pg.NewContext();
        db.Combats.Add(new DndMcpAICsharpFun.Features.Combat.Combat
        {
            CampaignId = _campaign, UserId = OwnerId, Name = "Ambush",
            Status = DndMcpAICsharpFun.Features.Combat.CombatStatus.Active, CreatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task During_a_fight_the_card_says_so_and_offers_no_rest()
    {
        await HeroAsync("Alda");
        await StartFightAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();

        Press(cut, "Party rest");

        cut.WaitForAssertion(() =>
        {
            Lines(cut).Should().Equal("No rest during a fight.");
            Locked(cut, "Short rest").Should().BeTrue();
            Locked(cut, "Long rest").Should().BeTrue();
        }, Wait);
    }

    [Fact]
    public async Task A_fight_that_starts_while_the_long_question_is_open_locks_it_on_the_next_reload()
    {
        var alda = await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");
        Press(cut, "Long rest");
        cut.WaitForAssertion(() => Locked(cut, "Take the long rest").Should().BeFalse(), Wait);

        await StartFightAsync();
        await ReloadAsync(cut);

        cut.WaitForAssertion(() =>
        {
            Lines(cut).Should().Equal("No rest during a fight.");
            Locked(cut, "Take the long rest").Should().BeTrue();
        }, Wait);
        (await HpAsync(alda)).Should().Be(10);
    }

    [Fact]
    public async Task A_second_press_while_the_rest_runs_does_nothing()
    {
        await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");
        Press(cut, "Long rest");
        cut.WaitForAssertion(() => Preview(cut).Should().HaveCount(1), Wait);
        var gate = _db.Hold();

        Press(cut, "Take the long rest");
        cut.WaitForAssertion(() => Locked(cut, "Take the long rest").Should().BeTrue(), Wait);
        var calls = _db.Calls;
        Press(cut, "Take the long rest");

        _db.Calls.Should().Be(calls);
        gate.SetResult();
        cut.WaitForAssertion(() => Lines(cut).Should().Equal("Rested: Alda."), Wait);
        (await EntriesAsync()).Should().Be(1);
        _changed.Should().Be(1);
    }

    [Fact]
    public async Task A_failed_call_says_so_and_keeps_the_form()
    {
        await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");
        _db.Fail();

        Press(cut, "Short rest");

        cut.WaitForAssertion(() => Lines(cut).Should().Equal("That couldn't be saved. Try again."), Wait);
        Ticks(cut).Should().Equal(("Alda", true));
        Locked(cut, "Short rest").Should().BeFalse();
    }

    [Fact]
    public async Task A_reload_keeps_the_ticks_and_the_question_ticks_new_heroes_and_drops_gone_ones()
    {
        await HeroAsync("Alda");
        await HeroAsync("Bren");
        var cole = await HeroAsync("Cole");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Party rest");
        Tick(cut, "Bren", false);
        Press(cut, "Long rest");

        await HeroAsync("Dara");
        await using (var db = pg.NewContext())
            await db.Heroes.Where(h => h.Id == cole).ExecuteDeleteAsync(Ct);
        await ReloadAsync(cut);

        Ticks(cut).Should().Equal(("Alda", true), ("Bren", false), ("Dara", true));
        cut.Markup.Should().Contain("Take a long rest with 2 heroes?");
    }
}
