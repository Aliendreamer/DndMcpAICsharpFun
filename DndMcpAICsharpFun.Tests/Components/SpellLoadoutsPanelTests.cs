using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The spell loadouts panel over the real repository and row-level security.</summary>
[Collection("postgres")]
public sealed class SpellLoadoutsPanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static readonly string[] Known = ["Fireball", "Shield", "Bless"];

    private readonly BunitContext _ctx = new();
    private IReadOnlyList<string> _active = [];

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private HeroSpellLoadoutRepository Repo() => new(new TestDb(pg), TimeProvider.System, new RecordingAnnouncer());

    private async Task<long> HeroAsync()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var sheet = new CharacterSheet { SpellsKnown = [.. Known] };
        return await ComponentWorld.HeroAsync(pg, c, PlayerId, "Mira", sheet);
    }

    private IRenderedComponent<SpellLoadoutsPanel> Render(long hero, bool canWrite, IReadOnlyList<string>? known = null)
    {
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(Repo());
        _ctx.Services.AddSingleton(pg.Session);
        return _ctx.Render<SpellLoadoutsPanel>(p => p
            .Add(c => c.HeroId, hero)
            .Add(c => c.Known, known ?? Known)
            .Add(c => c.CanWrite, canWrite)
            .Add(c => c.OnActiveChanged, Microsoft.AspNetCore.Components.EventCallback.Factory.Create<IReadOnlyList<string>>(this, s => _active = s)));
    }

    private static void Create(IRenderedComponent<SpellLoadoutsPanel> cut, string name, params string[] spells)
    {
        cut.WaitForAssertion(() => cut.Find("button:contains('New loadout')").HasAttribute("disabled").Should().BeFalse(), TimeSpan.FromSeconds(10));
        cut.Do(() => cut.Find("button:contains('New loadout')").Click());
        Retry(cut, () => cut.Find("input[type=text]").Input(name));
        foreach (var s in spells)
            Retry(cut, () => cut.FindAll("label.loadout-pick").Single(l => l.TextContent.Trim() == s).QuerySelector("input")!.Change(true));
        Retry(cut, () => cut.Find("div.loadout-editor-actions button").Click());
    }

    // The panel re-renders after each of its own reads; an element found before one is stale, so the action is tried again.
    private static void Retry(IRenderedComponent<SpellLoadoutsPanel> cut, Action act) =>
        cut.WaitForAssertion(act, TimeSpan.FromSeconds(10));

    private static string[] Names(IRenderedComponent<SpellLoadoutsPanel> cut) =>
        [.. cut.FindAll("span.loadout-name").Select(n => n.TextContent)];

    [Fact]
    public async Task Owner_creates_a_loadout_from_ticked_spells_and_activates_it()
    {
        var hero = await HeroAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var cut = Render(hero, canWrite: true);

        Create(cut, "Dungeon", "Fireball", "Bless");
        cut.WaitForAssertion(() => Names(cut).Should().Equal("Dungeon"), TimeSpan.FromSeconds(10));
        cut.Find("li.loadout-row .loadout-spells").TextContent.Should().Contain("Fireball").And.Contain("Bless");
        _active.Should().BeEmpty();

        cut.Do(() => cut.Find("button[aria-label='Use Dungeon']").Click());
        cut.WaitForAssertion(() => cut.FindAll("span.loadout-active").Should().ContainSingle(), TimeSpan.FromSeconds(10));
        _active.Should().BeEquivalentTo("Fireball", "Bless");
    }

    [Fact]
    public async Task No_loadouts_yet_is_not_said_before_they_have_been_read()
    {
        var hero = await HeroAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var db = new GatedDbFactory(new TestDb(pg));
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HeroSpellLoadoutRepository(db, TimeProvider.System, new RecordingAnnouncer()));
        _ctx.Services.AddSingleton(pg.Session);

        var gate = db.Hold();
        var cut = _ctx.Render<SpellLoadoutsPanel>(p => p.Add(c => c.HeroId, hero).Add(c => c.Known, Known).Add(c => c.CanWrite, true));
        cut.Markup.Should().NotContain(SpellLoadoutsPanelRules.NoneText);

        db.Before = null;
        gate.SetResult();
        cut.WaitForAssertion(() => cut.Markup.Should().Contain(SpellLoadoutsPanelRules.NoneText), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_second_activation_moves_the_mark()
    {
        var hero = await HeroAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var cut = Render(hero, canWrite: true);
        Create(cut, "One", "Fireball");
        cut.WaitForAssertion(() => Names(cut).Should().Equal("One"), TimeSpan.FromSeconds(10));
        Create(cut, "Two", "Shield");
        cut.WaitForAssertion(() => Names(cut).Should().Equal("One", "Two"), TimeSpan.FromSeconds(10));

        cut.Do(() => cut.Find("button[aria-label='Use One']").Click());
        cut.WaitForAssertion(() => _active.Should().BeEquivalentTo("Fireball"), TimeSpan.FromSeconds(10));
        cut.Do(() => cut.Find("button[aria-label='Use Two']").Click());

        cut.WaitForAssertion(() => _active.Should().BeEquivalentTo("Shield"), TimeSpan.FromSeconds(10));
        cut.FindAll("span.loadout-active").Should().ContainSingle();
        (await Repo().ListAsync(hero, Ct)).Count(l => l.IsActive).Should().Be(1);
    }

    [Fact]
    public async Task Owner_renames_and_deletes()
    {
        var hero = await HeroAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        await Repo().CreateAsync(hero, "Old", ["Bless"], Ct);
        var cut = Render(hero, canWrite: true);

        cut.WaitForAssertion(() => cut.Find("button[aria-label='Edit Old']"), TimeSpan.FromSeconds(10));
        Retry(cut, () => cut.Find("button[aria-label='Edit Old']").Click());
        Retry(cut, () => cut.Find("input[type=text]").Input("New"));
        Retry(cut, () => cut.Find("div.loadout-editor-actions button").Click());
        cut.WaitForAssertion(() => Names(cut).Should().Equal("New"), TimeSpan.FromSeconds(10));

        cut.Do(() => cut.Find("button[aria-label='Delete New']").Click());
        cut.WaitForAssertion(() => cut.FindAll("li.loadout-row").Should().BeEmpty(), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_refusal_is_shown()
    {
        var hero = await HeroAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        for (var i = 0; i < HeroSpellLoadoutRepository.MaxLoadoutsPerHero; i++)
            (await Repo().CreateAsync(hero, $"L{i}", [], Ct)).Error.Should().BeNull();
        var cut = Render(hero, canWrite: true);

        Create(cut, "Eleventh", "Bless");

        cut.WaitForAssertion(() => cut.Find("p.error").TextContent.Should().Be(HeroSpellLoadoutRepository.TooManyLoadouts),
            TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_viewer_sees_loadouts_but_no_controls()
    {
        var hero = await HeroAsync();
        using (pg.Session.RunAsUser(PlayerId))
        {
            var made = await Repo().CreateAsync(hero, "Dungeon", ["Fireball"], Ct);
            await Repo().ActivateAsync(made.Id!.Value, Ct);
        }

        using var _ = pg.Session.RunAsUser(ViewerId);
        var cut = Render(hero, canWrite: false);

        cut.WaitForAssertion(() => Names(cut).Should().Equal("Dungeon"), TimeSpan.FromSeconds(10));
        cut.FindAll("span.loadout-active").Should().ContainSingle();
        _active.Should().BeEquivalentTo("Fireball");
        cut.FindAll("button").Should().BeEmpty();
    }

    [Fact]
    public async Task A_spell_no_longer_known_is_struck_through()
    {
        var hero = await HeroAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        await Repo().CreateAsync(hero, "Dungeon", ["Fireball", "Bless"], Ct);

        var cut = Render(hero, canWrite: false, known: ["Bless"]);

        cut.WaitForAssertion(() => cut.FindAll("s.loadout-spell--gone").Select(s => s.TextContent).Should().Equal("Fireball"), TimeSpan.FromSeconds(10));
        cut.FindAll("span.loadout-spell").Select(s => s.TextContent).Should().Equal("Bless");
    }

    [Fact]
    public async Task A_name_being_typed_survives_a_live_reload()
    {
        var hero = await HeroAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var cut = Render(hero, canWrite: true);
        cut.WaitForAssertion(() => cut.Find("button:contains('New loadout')").HasAttribute("disabled").Should().BeFalse(), TimeSpan.FromSeconds(10));
        Retry(cut, () => cut.Find("button:contains('New loadout')").Click());
        Retry(cut, () => cut.Find("input[type=text]").Input("Half typed"));
        await Repo().CreateAsync(hero, "From elsewhere", [], Ct);

        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        Names(cut).Should().Equal("From elsewhere");
        cut.Find("input[type=text]").GetAttribute("value").Should().Be("Half typed");
    }

    private IRenderedComponent<SpellLoadoutsPanel> RenderGated(GatedDbFactory db, long hero, Action? onLookOnly = null)
    {
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HeroSpellLoadoutRepository(db, TimeProvider.System, new RecordingAnnouncer()));
        _ctx.Services.AddSingleton(pg.Session);
        return _ctx.Render<SpellLoadoutsPanel>(p => p
            .Add(c => c.HeroId, hero)
            .Add(c => c.Known, Known)
            .Add(c => c.CanWrite, true)
            .Add(c => c.OnLookOnly, Microsoft.AspNetCore.Components.EventCallback.Factory.Create(this, onLookOnly ?? (() => { }))));
    }

    [Fact]
    public async Task A_second_press_while_saving_a_loadout_saves_once()
    {
        var hero = await HeroAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var db = new GatedDbFactory(new TestDb(pg));
        var cut = RenderGated(db, hero);
        cut.WaitForAssertion(() => cut.Markup.Should().Contain(SpellLoadoutsPanelRules.NoneText), TimeSpan.FromSeconds(10));
        Retry(cut, () => cut.Find("button:contains('New loadout')").Click());
        Retry(cut, () => cut.Find("input[type=text]").Input("Dungeon"));

        var calls = db.Calls;
        var gate = db.Hold();
        cut.Do(() => cut.Find("div.loadout-editor-actions button").Click());
        cut.Do(() => cut.Find("div.loadout-editor-actions button").Click());
        await cut.InvokeAsync(() => { }); // a click can still be queued behind a render
        (db.Calls - calls).Should().Be(1);
        cut.Find("div.loadout-editor-actions button").HasAttribute("disabled").Should().BeTrue();

        db.Before = null;
        gate.SetResult();
        cut.WaitForAssertion(() => Names(cut).Should().Equal("Dungeon"), TimeSpan.FromSeconds(10));
        cut.FindAll("p.error").Should().BeEmpty();
    }

    [Fact]
    public async Task A_failed_change_says_so_until_the_editor_is_opened()
    {
        var hero = await HeroAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        await Repo().CreateAsync(hero, "Dungeon", ["Bless"], Ct);
        var db = new GatedDbFactory(new TestDb(pg));
        var cut = RenderGated(db, hero);
        cut.WaitForAssertion(() => Names(cut).Should().Equal("Dungeon"), TimeSpan.FromSeconds(10));

        // Only the write fails; the read after it works.
        db.Before = () =>
        {
            db.Before = null;
            throw new InvalidOperationException("db down");
        };
        Retry(cut, () => cut.Find("button[aria-label='Delete Dungeon']").Click());

        cut.WaitForAssertion(() => cut.Find("p.error[role=alert]").TextContent.Should().Be(SpellLoadoutsPanelRules.FailedText), TimeSpan.FromSeconds(10));
        cut.WaitForAssertion(() => cut.Find("button[aria-label='Delete Dungeon']").HasAttribute("disabled").Should().BeFalse(), TimeSpan.FromSeconds(10));
        Names(cut).Should().Equal("Dungeon");

        Retry(cut, () => cut.Find("button:contains('New loadout')").Click());
        cut.FindAll("p.error").Should().BeEmpty();
    }

    [Fact]
    public async Task A_change_in_a_look_only_view_asks_the_page_for_its_bar()
    {
        var hero = await HeroAsync();
        using (pg.Session.RunAsUser(PlayerId))
            await Repo().CreateAsync(hero, "Dungeon", ["Bless"], Ct);
        using var _ = pg.Session.RunAsUser(PlayerId, readOnly: true);
        var looked = 0;
        var cut = RenderGated(new GatedDbFactory(new TestDb(pg)), hero, () => looked++);
        cut.WaitForAssertion(() => Names(cut).Should().Equal("Dungeon"), TimeSpan.FromSeconds(10));

        Retry(cut, () => cut.Find("button[aria-label='Delete Dungeon']").Click());

        cut.WaitForAssertion(() => looked.Should().Be(1), TimeSpan.FromSeconds(10));
        cut.FindAll("p.error").Should().BeEmpty();
        Names(cut).Should().Equal("Dungeon");
    }

    [Fact]
    public void Chips_mark_the_prepared_spells()
    {
        var cut = _ctx.Render<SpellChips>(p => p
            .Add(c => c.Spells, [.. Known])
            .Add(c => c.ReadOnly, true)
            .Add(c => c.Prepared, new[] { "fireball" }));

        cut.FindAll(".chip--marked").Select(c => c.TextContent.Trim()).Should().Equal("Fireball");
    }
}

public sealed class LoadoutPageRulesTests
{
    [Fact]
    public void Panel_gets_the_latest_sheets_spells_and_no_write_on_an_old_snapshot()
    {
        var latest = new CharacterSheet { SpellsKnown = ["Fireball", "Shield"] };
        CompanionUI.Pages.Campaigns.HeroPageRules.LoadoutKnownSpells(latest).Should().Equal("Fireball", "Shield");
        CompanionUI.Pages.Campaigns.HeroPageRules.LoadoutKnownSpells(null).Should().BeEmpty();
        CompanionUI.Pages.Campaigns.HeroPageRules.CanWriteLoadouts(true, false).Should().BeTrue();
        CompanionUI.Pages.Campaigns.HeroPageRules.CanWriteLoadouts(true, true).Should().BeFalse();
        CompanionUI.Pages.Campaigns.HeroPageRules.CanWriteLoadouts(false, false).Should().BeFalse();
    }
}