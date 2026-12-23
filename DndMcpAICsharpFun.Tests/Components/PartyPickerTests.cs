using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The party picker and the always-visible advisor box of the Encounter builder.</summary>
[Collection("postgres")]
public sealed class PartyPickerTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);
    private readonly BunitContext _ctx = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<PartyPicker> RenderPicker(long user, List<PartySelection> seen)
    {
        _ctx.Services.AddSingleton(PartyTests.ServiceFor(pg));
        return _ctx.Render<PartyPicker>(p => p.Add(c => c.UserId, user)
            .Add(c => c.OnChanged, Microsoft.AspNetCore.Components.EventCallback.Factory.Create<PartySelection>(this, s => seen.Add(s))));
    }

    [Fact]
    public async Task A_quick_party_gives_that_many_heroes_of_one_level()
    {
        var seen = new List<PartySelection>();
        var cut = RenderPicker(OwnerId, seen);

        cut.Do(() => cut.Find("input.party-size").Input("3"));
        cut.Do(() => cut.Find("input.party-level").Input("7"));

        seen[^1].Levels.Should().Equal(7, 7, 7);
        seen[^1].Entries.Should().BeNull();
        await Task.CompletedTask;
    }

    [Fact]
    public void Number_inputs_are_wrapped_in_a_number_field_with_two_arrow_buttons()
    {
        var cut = RenderPicker(OwnerId, []);

        foreach (var sel in new[] { "input.party-size", "input.party-level" })
        {
            var wrap = cut.Find(sel).ParentElement!;
            wrap.ClassList.Should().Contain("num-field");
            var buttons = wrap.QuerySelectorAll(".num-arrows button");
            buttons.Select(b => b.GetAttribute("data-step")).Should().Equal("1", "-1");
            buttons.Should().OnlyContain(b => b.GetAttribute("type") == "button" && b.GetAttribute("tabindex") == "-1");
        }
    }

    [Fact]
    public async Task Real_heroes_are_added_as_chips_with_their_line_and_removed_again()
    {
        var c = await SeedCampaignAsync(pg, false, false);
        var brann = await ComponentWorld.HeroAsync(pg, c, PlayerId, "Brann", PartyTests.Fighter());
        await PartyTests.PracticeHeroAsync(pg, PlayerId, "Solo", PartyTests.Cleric());
        await PartyTests.PracticeHeroAsync(pg, StrangerId, "Secret", PartyTests.Fighter());
        using var user = pg.Session.RunAsUser(PlayerId);
        var seen = new List<PartySelection>();
        var cut = RenderPicker(PlayerId, seen);

        cut.Do(() => cut.Find("input.party-mode-real").Change(true));
        cut.WaitForAssertion(() => cut.Find("select.party-add-hero").Children.Select(o => o.TextContent.Trim()).Should()
            .BeEquivalentTo("Choose a hero…", "Brann — Fighter 5 (World)", "Solo — Cleric 3 (no campaign)"), Wait);
        cut.Do(() => cut.Find("select.party-add-hero").Change(brann.ToString()));

        cut.WaitForAssertion(() =>
        {
            cut.Find(".party-hero-line").TextContent.Should().Contain("AC 18").And.Contain("HP 44").And.Contain("Longsword: +6 to hit, 1d8+3");
            seen[^1].Levels.Should().Equal(5);
            seen[^1].Entries!.Single().Hero.Name.Should().Be("Brann");
        }, Wait);
        cut.Find("select.party-add-hero").Children.Select(o => o.TextContent.Trim()).Should().NotContain("Brann — Fighter 5 (World)");

        cut.Do(() => cut.Find(".party-bless").Change(true));
        cut.Do(() => cut.Find("input.party-concentrating").Change("Haste"));
        seen[^1].Entries!.Single().Should().Match<PartyEntry>(e => e.Blessed && e.Concentrating == "Haste");

        cut.Do(() => cut.Find(".party-hero .chip-x").Click());
        seen[^1].Levels.Should().BeEmpty();
        cut.Find(".party-empty");
    }

    [Fact]
    public async Task A_campaigns_heroes_are_added_all_at_once_and_a_stranger_gets_none()
    {
        var c = await SeedCampaignAsync(pg, false, false);
        await ComponentWorld.HeroAsync(pg, c, OwnerId, "Owner hero", PartyTests.Fighter(4));
        await ComponentWorld.HeroAsync(pg, c, PlayerId, "Player hero", PartyTests.Cleric());
        using var user = pg.Session.RunAsUser(PlayerId);
        var seen = new List<PartySelection>();
        var cut = RenderPicker(PlayerId, seen);

        cut.Do(() => cut.Find("input.party-mode-real").Change(true));
        cut.Do(() => cut.Find("select.party-add-campaign").Change(c.ToString()));

        cut.WaitForAssertion(() => seen[^1].Levels.Should().BeEquivalentTo([4, 3]), Wait);
        cut.FindAll(".party-hero").Should().HaveCount(2);
    }

    [Fact]
    public async Task Restoring_a_saved_party_keeps_the_readable_heroes_else_falls_back_to_the_levels()
    {
        var c = await SeedCampaignAsync(pg, false, false);
        var mine = await ComponentWorld.HeroAsync(pg, c, PlayerId, "Brann", PartyTests.Fighter());
        var secret = await PartyTests.PracticeHeroAsync(pg, StrangerId, "Secret", PartyTests.Fighter());
        using var user = pg.Session.RunAsUser(PlayerId);
        var seen = new List<PartySelection>();
        var cut = RenderPicker(PlayerId, seen);

        await cut.InvokeAsync(() => cut.Instance.RestoreAsync([5, 5], [mine, secret]));
        seen[^1].Entries!.Select(e => e.Hero.Name).Should().Equal("Brann");
        cut.Find(".party-message").TextContent.Should().Contain("no longer available");

        await cut.InvokeAsync(() => cut.Instance.RestoreAsync([6, 2, 2], [secret]));
        seen[^1].Entries.Should().BeNull();
        seen[^1].Levels.Should().Equal(6, 6, 6);
    }

    // ---- the panel: advisor box, theme dropdown, party in the prompt ----

    private sealed class Source(IReadOnlyList<MonsterRef> pool) : IEncounterMonsterSource
    {
        public Task<IReadOnlyList<MonsterRef>> ListAllAsync(DndVersion ed, CancellationToken ct) => Task.FromResult(pool);

        public Task<IReadOnlyList<MonsterRef>> FindAsync(
            DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null) =>
            Task.FromResult(pool);
    }

    private static MonsterRef Typed(string name, double cr, int xp, string type) =>
        new(name.ToLowerInvariant(), name, cr, xp, 0, 20, null, 12, ["forest"], type);

    private sealed class Capture(string answer) : IChatClient
    {
        public List<string> Prompts { get; } = [];

        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Prompts.Add(string.Join("\n", messages.Select(m => m.Text)));
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, answer)));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    private Capture RenderPanelServices()
    {
        IReadOnlyList<MonsterRef> pool = [Typed("Zombie", 0.25, 50, "undead"), Typed("Ghoul", 1, 200, "undead"), Typed("Wolf", 0.25, 50, "beast")];
        var source = new Source(pool);
        var assessor = new EncounterAssessor();
        var chat = new Capture("""{"proposals":[{"title":"Ambush","note":"n","changes":[{"op":"add","monster":"Ghoul","count":2}]}]}""");
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new EncounterDesignService(assessor, new EncounterGenerator(source, assessor), null!, null!, null!));
        _ctx.Services.AddSingleton(new MonsterCatalog(source, new ZiggyCreatures.Caching.Fusion.FusionCache(new ZiggyCreatures.Caching.Fusion.FusionCacheOptions())));
        _ctx.Services.AddSingleton(new EncounterAdvisor(chat));
        _ctx.Services.AddSingleton(new CampaignLogRepository(new TestDb(pg), TimeProvider.System, pg.Gate, null, pg.Session));
        _ctx.Services.AddSingleton(new ChatCardLoader(null!, NullLogger<ChatCardLoader>.Instance));
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader(null!, Microsoft.Extensions.Logging.Abstractions.NullLogger<DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader>.Instance));
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Dice.IRandomSource>(new DndMcpAICsharpFun.Features.Dice.CryptoRandomSource());
        _ctx.Services.AddSingleton(PartyTests.ServiceFor(pg));
        return chat;
    }

    [Fact]
    public void The_advisor_box_is_there_with_no_monsters_suggest_works_and_comment_waits_for_a_monster()
    {
        var chat = RenderPanelServices();
        var cut = _ctx.Render<EncounterPanel>(p => p.Add(c => c.UserId, OwnerId).Add(c => c.PartyLevels, [5, 5]).Add(c => c.Edition, DndVersion.Edition2014));

        cut.Find(".enc-advisor .enc-advisor-title").TextContent.Should().Be("Advisor");
        cut.Find("button.enc-comment").HasAttribute("disabled").Should().BeTrue();
        cut.Find("button.enc-suggest").HasAttribute("disabled").Should().BeFalse();

        cut.Do(() => cut.Find("input.enc-request").Input("deadly undead ambush"));
        cut.Do(() => cut.Find("button.enc-suggest").Click());

        cut.WaitForAssertion(() => cut.Find(".enc-proposal-changes").TextContent.Should().Contain("+2 Ghoul"), Wait);
        cut.Find(".enc-proposal-rating").TextContent.Should().Contain("Adjusted XP");
        cut.Do(() => cut.Find("button.enc-apply").Click());
        cut.FindAll(".encounter-monster-line").Single().TextContent.Should().Contain("Ghoul");
        cut.Find("button.enc-comment").HasAttribute("disabled").Should().BeFalse();
        chat.Prompts.Single().Should().Contain("Monsters: none yet").And.Contain("deadly undead ambush");
    }

    [Fact]
    public void The_theme_is_a_dropdown_of_the_types_in_the_data_and_filters_the_add_monster_list()
    {
        RenderPanelServices();
        var cut = _ctx.Render<EncounterPanel>(p => p.Add(c => c.UserId, OwnerId).Add(c => c.PartyLevels, [5, 5]).Add(c => c.Edition, DndVersion.Edition2014));

        cut.Find("select.encounter-theme").Children.Select(o => o.TextContent.Trim()).Should().Equal("Any", "Beast", "Undead");
        cut.Markup.Should().NotContain("(for Fill)");
        cut.Do(() => cut.Find("select.encounter-theme").Change("undead"));

        cut.FindAll(".monster-option").Select(o => o.TextContent.Split(" ·")[0]).Should().Equal("Zombie", "Ghoul");
    }

    [Fact]
    public void The_real_party_reaches_the_advisors_prompt()
    {
        var chat = RenderPanelServices();
        var hero = new PartyHero(1, "Brann", "Fighter", 5, 18, 44, "Longsword: +6 to hit, 1d8+3", "spell DC 14, spell attack +6", ["Ring of Protection"], null, DndVersion.Edition2014);
        var cut = _ctx.Render<EncounterPanel>(p => p.Add(c => c.UserId, OwnerId).Add(c => c.PartyLevels, [5])
            .Add(c => c.Edition, DndVersion.Edition2014).Add(c => c.PartyEntries, [new PartyEntry(hero, true, "Bless")]));

        cut.Do(() => cut.Find("button.enc-suggest").Click());

        cut.WaitForAssertion(() => chat.Prompts.Should().ContainSingle(), Wait);
        chat.Prompts[0].Should().Contain("Brann").And.Contain("AC 18").And.Contain("HP 44").And.Contain("Longsword: +6 to hit, 1d8+3")
            .And.Contain("spell DC 14").And.Contain("Ring of Protection").And.Contain("blessed").And.Contain("concentrating on Bless");
    }

    [Fact]
    public async Task The_game_table_panel_shows_the_campaigns_hero_lines_without_a_picker()
    {
        var c = await SeedCampaignAsync(pg, false, false);
        await ComponentWorld.HeroAsync(pg, c, OwnerId, "Brann", PartyTests.Fighter());
        using var user = pg.Session.RunAsUser(OwnerId);
        RenderPanelServices();
        var assessor = new EncounterAssessor();
        _ctx.Services.AddSingleton(new EncounterDesignService(
            assessor, new EncounterGenerator(new Source([]), assessor), new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate),
            new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate, pg.Session), null!));

        var cut = _ctx.Render<EncounterPanel>(p => p.Add(c2 => c2.UserId, OwnerId).Add(c2 => c2.CampaignId, c).Add(c2 => c2.Edition, DndVersion.Edition2014));

        cut.WaitForAssertion(() => cut.Find(".party-line").TextContent.Should().Contain("Brann").And.Contain("AC 18"), Wait);
        cut.FindAll(".party-picker").Should().BeEmpty();
    }
}
