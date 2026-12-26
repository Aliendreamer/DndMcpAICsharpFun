using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;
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

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        _campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton(new RestRepository(
            _db, Classes(), new FixedFeatureUses(), new CryptoRandomSource(), TimeProvider.System, _live,
            bonuses: new Bonuses(), bastions: new Bastions.BastionBonusWorld.Data()));
        _ctx.Services.AddSingleton(new AttendanceRepository(new TestDb(pg), _live));
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Campaigns.Days.CampaignDayRepository(new TestDb(pg), _live));
        _ctx.Services.AddSingleton(new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate, _live));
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

    private async Task<IRenderedComponent<PartyRestCard>> RenderAsync(long user = OwnerId)
    {
        var cut = _ctx.Render<PartyRestCard>(p => p
            .Add(c => c.CampaignId, _campaign)
            .Add(c => c.UserId, user));
        await ReloadAsync(cut);
        return cut;
    }

    /// <summary>What the page does on a live change.</summary>
    private static Task ReloadAsync(IRenderedComponent<PartyRestCard> cut) =>
        cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

    // The form opens once the session has been asked for, so what is pressed or ticked is waited for.
    private static void Press(IRenderedComponent<PartyRestCard> cut, string text)
    {
        cut.WaitForAssertion(() => cut.FindAll("button").Should().Contain(b => b.TextContent.Trim() == text), Wait);
        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == text).Click());
    }

    private static void Tick(IRenderedComponent<PartyRestCard> cut, string name, bool on)
    {
        cut.WaitForAssertion(() => cut.FindAll("label.rest-check").Should().Contain(l => l.TextContent.Trim() == name), Wait);
        cut.Do(() => cut.FindAll("label.rest-check").Single(l => l.TextContent.Trim() == name)
            .QuerySelector("input")!.Change(on));
    }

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
    public async Task A_long_rest_asks_once_more_and_names_who_rested_and_who_did_not()
    {
        var alda = await HeroAsync("Alda");
        await HeroAsync("Bren");
        await HeroAsync("Cole", hp: 0);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Long rest");

        cut.WaitForAssertion(() => Preview(cut).Should().HaveCount(3), Wait);
        cut.Markup.Should().Contain("Take a long rest with 3 heroes?");
        (await HpAsync(alda)).Should().Be(10);

        Press(cut, "Take the long rest");

        cut.WaitForAssertion(
            () => Lines(cut).Should().Equal("Rested: Alda, Bren. Not rested: Cole (0 HP)."), Wait);
        cut.FindAll("label.rest-check").Should().BeEmpty("the form closes");
        (await HpAsync(alda)).Should().Be(30);
    }

    [Fact]
    public async Task With_a_session_open_only_the_heroes_in_it_are_ticked_at_first()
    {
        var alda = await HeroAsync("Alda");
        await HeroAsync("Bren");
        await using (var db = pg.NewContext())
        {
            // A person in a session is a user row.
            foreach (var id in new[] { OwnerId, PlayerId })
                if (!await db.Users.AnyAsync(u => u.Id == id, Ct)) db.Users.Add(new User(id, $"user{id}"));
            await db.SaveChangesAsync(Ct);
        }

        using var user = pg.Session.RunAsUser(OwnerId);
        var session = await new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate, _live)
            .RunAsync(OwnerId, _campaign, Ct);
        (await new AttendanceRepository(new TestDb(pg), _live).SetHeroAsync(_campaign, session!.Id, alda, true, Ct))
            .Should().Be(AttendanceResult.Saved);

        var cut = await RenderAsync();
        Press(cut, "Long rest");

        cut.WaitForAssertion(() => Ticks(cut).Should().Equal(("Alda", true), ("Bren", false)), Wait);
        Tick(cut, "Bren", true);
        await ReloadAsync(cut);
        Ticks(cut).Should().Equal(("Alda", true), ("Bren", true));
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
        Press(cut, "Short rest");
        Press(cut, "Start the short rest");

        cut.WaitForAssertion(() => OpenLines(cut).Should().Equal("Alda", "Bren"), Wait);
        Lines(cut).Should().Equal("Not rested: Cole (exhaustion 6).", "Short rest open:");
        Gold(cut).Should().Equal("Finish for everyone");

        Press(cut, "Finish for everyone");

        cut.WaitForAssertion(() => Lines(cut).Should().Equal("Rested: Alda, Bren."), Wait);
        OpenLines(cut).Should().BeEmpty();
        Gold(cut).Should().BeEmpty();
    }

    [Fact]
    public async Task A_hero_that_changed_since_it_was_listed_is_left_out_and_the_others_rest()
    {
        var alda = await HeroAsync("Alda");
        var bren = await HeroAsync("Bren");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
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
    public async Task A_hero_with_spent_dice_of_an_unknown_Hit_Die_is_named_in_the_result()
    {
        var sheet = ComponentWorld.PlainSheet();
        (sheet.MaxHitPoints, sheet.CurrentHitPoints) = (30, 10);
        sheet.Classes = [new ClassLevel { Class = "Artificer", Level = 2 }];
        var alda = await ComponentWorld.HeroAsync(pg, _campaign, PlayerId, "Alda", sheet);
        await SetStateAsync(alda, s => s.SpentHitDice = new() { [8] = 1 });
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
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
        var cut = await RenderAsync(PlayerId);
        Press(cut, "Short rest");
        Press(cut, "Start the short rest");

        cut.WaitForAssertion(() => Lines(cut).Should().Equal("Not rested: Alda (not allowed)."), Wait);
    }

    private sealed class Bonuses : IBastionBonusSource
    {
        private static readonly BastionBonusBook Book = new(
        [
            new BastionBonus("Hall", "charm", "Charm", BonusWhen.LongRest, null, 7, 1,
                new BonusEffect(BonusEffectKind.Spell, Spell: "Bless"), false, false, "Charm"),
            new BastionBonus("Hall", "calm", "Calm", BonusWhen.ShortRest, null, 7, 1,
                new BonusEffect(BonusEffectKind.Text), false, false, "Calm"),
        ]);

        public Task<BastionBonusBook> GetAsync(CancellationToken ct) => Task.FromResult(Book);
    }

    private async Task BastionAsync(long hero)
    {
        await using var db = pg.NewContext();
        await db.Campaigns.Where(c => c.Id == _campaign).ExecuteUpdateAsync(
            s => s.SetProperty(c => c.Edition, DndVersion.Edition2024).SetProperty(c => c.UsesBastions, true), Ct);
        var bastion = new Bastion
        {
            CampaignId = _campaign,
            UserId = PlayerId,
            Name = "Keep",
            Layout = new BastionLayout { Special = [new SpecialPick("Hall", hero, FacilitySpace.Roomy)] },
        };
        db.Bastions.Add(bastion);
        await db.SaveChangesAsync(Ct);
        db.BastionHeroes.Add(new BastionHero(bastion.Id, hero));
        await db.SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task Each_hero_with_a_Bastion_that_gives_something_has_its_own_tick()
    {
        var alda = await HeroAsync("Alda");
        var bren = await HeroAsync("Bren");
        await BastionAsync(alda);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        var there = $"Alda: {RestTexts.InBastionText}";

        Press(cut, "Long rest");
        cut.WaitForAssertion(() => Preview(cut).Should().HaveCount(2), Wait);
        Ticks(cut).Should().Equal(("Alda", true), ("Bren", true), (there, false));
        Tick(cut, there, true);
        Preview(cut)[0].Should().Contain("Charm");
        Press(cut, "Take the long rest");
        cut.WaitForAssertion(() => Lines(cut).Should().Equal("Rested: Alda, Bren."), Wait);
        (await pg.HeroStateAsync(alda)).Boons.Select(b => b.Key).Should().Equal("charm");

        Press(cut, "Short rest");
        Press(cut, "Start the short rest");
        cut.WaitForAssertion(() => Ticks(cut).Should().Equal((there, false)), Wait);
        Tick(cut, there, true);
        Press(cut, "Finish for everyone");

        cut.WaitForAssertion(() => Lines(cut).Should().Equal("Rested: Alda, Bren."), Wait);
        (await pg.HeroStateAsync(alda)).Boons.Select(b => b.Key).Should().Equal("charm", "calm");
        (await pg.HeroStateAsync(bren)).Boons.Should().BeEmpty();
    }

    private async Task StartFightAsync()
    {
        await using var db = pg.NewContext();
        db.Combats.Add(new DndMcpAICsharpFun.Features.Combat.Combat
        {
            CampaignId = _campaign,
            UserId = OwnerId,
            Name = "Ambush",
            Status = DndMcpAICsharpFun.Features.Combat.CombatStatus.Active,
            CreatedAt = DateTime.UtcNow,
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

        Press(cut, "Long rest");

        cut.WaitForAssertion(() =>
        {
            Lines(cut).Should().Equal("No rest during a fight.");
            Locked(cut, "Take the long rest").Should().BeTrue();
        }, Wait);
        Press(cut, "Short rest");
        cut.WaitForAssertion(() => Locked(cut, "Start the short rest").Should().BeTrue(), Wait);
    }

    [Fact]
    public async Task A_second_press_while_the_rest_runs_does_nothing()
    {
        await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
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
    }

    [Fact]
    public async Task A_failed_call_says_so_and_keeps_the_form()
    {
        await HeroAsync("Alda");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Long rest");
        cut.WaitForAssertion(() => Preview(cut).Should().HaveCount(1), Wait);
        Press(cut, "Short rest");
        cut.WaitForAssertion(() => cut.FindAll("button").Should().Contain(b => b.TextContent.Trim() == "Start the short rest"), Wait);
        _db.Fail();

        Press(cut, "Start the short rest");

        cut.WaitForAssertion(() => cut.Find(".error").TextContent.Trim().Should().Be("That couldn't be saved. Try again."), Wait);
        Ticks(cut).Should().Equal(("Alda", true));
        cut.WaitForAssertion(() => Locked(cut, "Start the short rest").Should().BeFalse(), Wait);
    }

    [Fact]
    public async Task A_reload_keeps_the_ticks_and_the_question_ticks_new_heroes_and_drops_gone_ones()
    {
        await HeroAsync("Alda");
        await HeroAsync("Bren");
        var cole = await HeroAsync("Cole");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = await RenderAsync();
        Press(cut, "Short rest");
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