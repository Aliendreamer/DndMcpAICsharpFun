using System.Text.Json;
using System.Text.RegularExpressions;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The encounter panel (Scratchpad and Game table): environment, monster cards and Reroll, over a fake monster source.</summary>
[Collection("postgres")]
public sealed class EncounterPanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly BunitContext _ctx = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private static MonsterRef Mon(string name, double cr, int xp, int ac, int hp, params string[] environments) =>
        new(name.ToLowerInvariant(), name, cr, xp, 0, hp, null, ac, environments);

    private sealed class RecordingSource : IEncounterMonsterSource
    {
        public List<(DndVersion Edition, string? Theme)> Calls { get; } = [];

        /// <summary>What the source returns; tests swap it to give a later build different monsters.</summary>
        public IReadOnlyList<MonsterRef> Pool { get; set; } = All;

        private static readonly IReadOnlyList<MonsterRef> All =
        [
            Mon("Goblin", 0.25, 50, 15, 7, "forest"),
            Mon("Wolf", 0.25, 50, 13, 11, "forest"),
            Mon("Dire Wolf", 1, 200, 14, 37, "forest"),
            Mon("Scorpion", 0.25, 50, 11, 5, "desert"),
            Mon("Mummy", 3, 700, 11, 58, "desert"),
            Mon("Jackal", 0.125, 25, 12, 3, "desert"),
        ];

        public Task<IReadOnlyList<MonsterRef>> ListAllAsync(DndVersion ed, CancellationToken ct) => Task.FromResult(Pool);

        public Task<IReadOnlyList<MonsterRef>> FindAsync(
            DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null)
        {
            lock (Calls) Calls.Add((ed, theme));
            return Task.FromResult(Pool);
        }
    }

    private sealed class MonsterStore : IEntityRetrievalService
    {
        public int Loads;

        /// <summary>Makes the first lookup find nothing, like a failed or timed-out load.</summary>
        public bool FailFirst { get; set; }

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct)
        {
            if (Interlocked.Increment(ref Loads) == 1 && FailFirst)
                return Task.FromResult<EntityFullResult?>(null);
            using var doc = JsonDocument.Parse("""{"size":["S"],"type":"humanoid","ac":[15],"hp":{"average":7,"formula":"2d6"},"cr":"1/4"}""");
            var envelope = new EntityEnvelope(id, EntityType.Monster, "Goblin", "MM", "Edition2024", 1,
                new FirstAppearance("MM", "Edition2024", 1), [], [], "", doc.RootElement.Clone());
            return Task.FromResult<EntityFullResult?>(new EntityFullResult(envelope));
        }

        public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);

        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntitySearchResult>>([]);

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
            Task.FromResult(new EntitySetResult(0, 0, []));

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntityDiagnosticResult>>([]);
    }

    /// <summary>The advisor's model: tests set <see cref="Answer"/> to what it should say.</summary>
    internal sealed class ScriptedChat : IChatClient
    {
        public string Answer { get; set; } = "";
        public int Calls;
        /// <summary>When set, the model answers only once this completes.</summary>
        public TaskCompletionSource? Gate { get; set; }

        public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Interlocked.Increment(ref Calls);
            if (Gate is { } gate) await gate.Task;
            return new ChatResponse(new ChatMessage(ChatRole.Assistant, Answer));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    private readonly ScriptedChat Chat = new();

    private (RecordingSource Source, MonsterStore Store) Setup(IDbContextFactory<AppDbContext>? logDb = null)
    {
        var source = new RecordingSource();
        var store = new MonsterStore();
        var assessor = new EncounterAssessor();
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new EncounterDesignService(
            assessor, new EncounterGenerator(source, assessor), null!, null!, store));
        _ctx.Services.AddSingleton(new MonsterCatalog(source, new ZiggyCreatures.Caching.Fusion.FusionCache(new ZiggyCreatures.Caching.Fusion.FusionCacheOptions())));
        _ctx.Services.AddSingleton(new EncounterAdvisor(Chat));
        _ctx.Services.AddSingleton(Encounters.PartyTests.ServiceFor(pg));
        _ctx.Services.AddSingleton(new CampaignLogRepository(logDb ?? new TestDb(pg), TimeProvider.System, pg.Gate, null, pg.Session));
        _ctx.Services.AddSingleton(new ChatCardLoader(store, NullLogger<ChatCardLoader>.Instance));
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader(new MonsterStore(), Microsoft.Extensions.Logging.Abstractions.NullLogger<DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader>.Instance));
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Dice.IRandomSource>(new DndMcpAICsharpFun.Features.Dice.CryptoRandomSource());
        return (source, store);
    }

    private IRenderedComponent<EncounterPanel> Render(
        long campaign = 0, Func<BuiltEncounter, bool, bool, Task<bool>>? add = null) =>
        _ctx.Render<EncounterPanel>(p =>
        {
            p.Add(c => c.CampaignId, campaign);
            p.Add(c => c.UserId, OwnerId);
            p.Add(c => c.PartyLevels, [5, 5, 5, 5]);
            p.Add(c => c.Edition, DndVersion.Edition2024);
            if (add is not null) p.Add(c => c.AddToFight, add);
        });

    private static void Build(IRenderedComponent<EncounterPanel> cut)
    {
        cut.Do(() => cut.Find("button.encounter-fill").Click());
        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster").Should().NotBeEmpty(), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void A_page_can_put_actions_under_a_built_encounter()
    {
        Setup();
        DndMcpAICsharpFun.CompanionUI.Live.EncounterPanelState? seen = null;
        var cut = _ctx.Render<EncounterPanel>(p => p
            .Add(c => c.UserId, OwnerId).Add(c => c.PartyLevels, [5, 5, 5, 5]).Add(c => c.Edition, DndVersion.Edition2024)
            .Add(c => c.Actions, (DndMcpAICsharpFun.CompanionUI.Live.EncounterPanelState state) =>
                (Microsoft.AspNetCore.Components.RenderFragment)(b => { seen = state; b.AddMarkupContent(0, "<i class='extra'>x</i>"); })));
        cut.FindAll(".extra").Should().BeEmpty("nothing is built yet");

        Build(cut);

        cut.Find(".encounter-actions .extra");
        seen!.Edition.Should().Be(DndVersion.Edition2024);
        seen.Target.Should().Be(Difficulty.Medium);
        seen.ToDraft("N").Monsters.Sum(m => m.Count).Should().Be(seen.Built.Assessment.Monsters.Count);
    }

    [Fact]
    public async Task A_saved_encounter_loads_back_as_the_result()
    {
        Setup();
        var cut = Render();
        var saved = new SavedEncounterView(
            7, "Ambush", DndVersion.Edition2024, [new EncounterMonster("goblin", "Goblin", 3, 0.25, 50, 0, 7, null, 15)],
            Difficulty.Deadly, Difficulty.Hard, 150, 300, "desert", "raiders", [4, 4], DateTime.UtcNow, DateTime.UtcNow, []);

        await cut.InvokeAsync(() => cut.Instance.LoadAsync(saved));

        // The rating is the live one for the party shown (four level 5s in 2024: 150 XP is below Easy), not the saved one.
        cut.Find(".encounter-result").TextContent.Should().Contain("Total XP 150").And.Contain("Trivial");
        cut.Find(".encounter-monster-line").TextContent.Should().Contain("Goblin");
        cut.Find("input.enc-count-input").GetAttribute("value").Should().Be("3");
        cut.Find(".encounter-environment-used").TextContent.Should().Contain("Desert");
        cut.Find("select.encounter-environment").GetAttribute("value").Should().Be("desert");
    }

    private static SavedEncounterView Goblins(int count) => new(
        7, "Ambush", DndVersion.Edition2024, [new EncounterMonster("goblin", "Goblin", count, 0.25, 50, 0, 7, null, 15)],
        Difficulty.Medium, Difficulty.Medium, 50, 50, null, null, [5, 5, 5, 5], DateTime.UtcNow, DateTime.UtcNow, []);

    [Fact]
    public async Task The_fight_estimate_shows_under_the_rating_and_follows_the_monsters()
    {
        Setup();
        var cut = Render();
        await cut.InvokeAsync(() => cut.Instance.LoadAsync(Goblins(1)));

        cut.WaitForAssertion(() => cut.Find(".encounter-estimate").TextContent.Should().Contain("Fight estimate (rough)"));
        var before = cut.Find(".encounter-estimate-verdict").TextContent;
        cut.Find(".encounter-estimate-verdict").TextContent.Should().Contain("Party wins");
        cut.Find(".encounter-estimate-risk").TextContent.Should().Contain("Most at risk");
        cut.Find(".encounter-estimate-notes").TextContent.Should().Contain("quick party");

        for (var i = 0; i < 29; i++) cut.Find("button.enc-count-up").Click();

        cut.WaitForAssertion(() => cut.Find(".encounter-estimate-verdict").TextContent.Should().NotBe(before));
    }

    [Fact]
    public async Task Simulate_one_fight_shows_a_round_by_round_log_and_a_result_that_goes_when_the_monsters_change()
    {
        Setup();
        var cut = Render();
        await cut.InvokeAsync(() => cut.Instance.LoadAsync(Goblins(2)));
        cut.WaitForAssertion(() => cut.Find("button.encounter-simulate"));
        cut.FindAll(".encounter-sim-log").Should().BeEmpty();

        cut.Do(() => cut.Find("button.encounter-simulate").Click());

        cut.Find(".encounter-sim-summary").TextContent.Should().MatchRegex("wins in round|Still going");
        cut.FindAll(".encounter-sim-log").Should().BeEmpty("the rounds open in a popup");
        cut.Do(() => cut.Find("button.encounter-sim-open").Click());
        cut.Find(".sim-dialog .sim-init li").Should().NotBeNull();
        cut.FindAll(".sim-dialog .sim-table tbody tr").Should().NotBeEmpty();
        cut.Do(() => cut.Find(".sim-dialog .spell-close").Click());
        cut.FindAll(".sim-dialog").Should().BeEmpty();
        cut.Find("button.encounter-simulate").TextContent.Should().Contain("Simulate again");

        cut.Do(() => cut.Find("button.enc-count-up").Click());

        cut.FindAll("button.encounter-sim-open").Should().BeEmpty("the monsters changed since it was played");
    }

    private static string[] MonsterNames(IRenderedComponent<EncounterPanel> cut) =>
        [.. cut.FindAll(".encounter-monster-line").Select(l => Regex.Replace(l.TextContent.Trim(), @" · CR.*$", ""))];

    [Fact]
    public void A_fill_shows_one_row_per_monster_with_cr_ac_and_hp()
    {
        Setup();
        var cut = Render();

        Build(cut);

        var lines = cut.FindAll(".encounter-monster-line").Select(l => l.TextContent.Trim()).ToList();
        lines.Should().OnlyHaveUniqueItems();
        lines.Should().OnlyContain(l => Regex.IsMatch(l, @"^.+ · CR [\d/.]+ · AC \d+ · HP \d+$"));
        lines.Count.Should().Be(MonsterNames(cut).Distinct().Count());
    }

    [Fact]
    public void A_goblin_card_line_shows_count_cr_ac_and_hp()
    {
        var (source, _) = Setup();
        source.Pool = [Mon("Goblin", 0.25, 50, 15, 7, "forest")];
        var cut = Render();

        Build(cut);

        cut.FindAll(".encounter-monster-line").Select(l => l.TextContent.Trim()).Should()
            .ContainSingle().Which.Should().MatchRegex(@"^Goblin · CR 1/4 · AC 15 · HP 7$");
    }

    [Fact]
    public void The_chosen_environment_reaches_the_builder_and_is_named_in_the_result()
    {
        Setup();
        var cut = Render();

        cut.Do(() => cut.Find("select.encounter-environment").Change("desert"));
        Build(cut);

        cut.Find(".encounter-environment-used").TextContent.Should().Contain("Desert");
        MonsterNames(cut).Should().OnlyContain(n => n == "Scorpion" || n == "Mummy" || n == "Jackal");
    }

    [Fact]
    public void Fill_again_builds_again_with_the_same_inputs_and_keeps_the_environment()
    {
        var (source, _) = Setup();
        var cut = Render();
        cut.Find("button.encounter-fill").TextContent.Trim().Should().Be("Fill for me");

        cut.Do(() => cut.Find("select.encounter-environment").Change("forest"));
        cut.Do(() => cut.Find("select.encounter-theme").Change("wild"));
        Build(cut);
        source.Calls.Should().HaveCount(1);
        MonsterNames(cut).Should().NotContain("Ogre");

        // Only the second build can produce an Ogre.
        source.Pool = [Mon("Ogre", 2, 450, 11, 59, "forest")];
        cut.Do(() => cut.Find("button.encounter-fill").Click());

        cut.WaitForAssertion(() =>
        {
            source.Calls.Should().HaveCount(2);
            cut.Find("button.encounter-fill").HasAttribute("disabled").Should().BeFalse();
            MonsterNames(cut).Should().Equal("Ogre");
        }, TimeSpan.FromSeconds(10));
        source.Calls.Distinct().Should().ContainSingle().Which.Should().Be((DndVersion.Edition2024, "wild"));
        cut.Find(".encounter-environment-used").TextContent.Should().Contain("Forest");
    }

    [Fact]
    public void Fill_again_resets_the_added_state_for_the_new_result()
    {
        var (source, _) = Setup();
        var cut = Render(add: (_, _, _) => Task.FromResult(true));
        Build(cut);

        cut.Do(() => cut.Find("button.encounter-add-btn").Click());
        cut.WaitForAssertion(() => cut.Find("button.encounter-add-btn").TextContent.Trim().Should().Be("Added"), TimeSpan.FromSeconds(10));

        cut.Do(() => cut.Find("button.encounter-fill").Click());

        cut.WaitForAssertion(() =>
        {
            source.Calls.Should().HaveCount(2);
            cut.Find("button.encounter-add-btn").TextContent.Trim().Should().Be("Add to the fight");
        }, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task Fill_again_resets_the_saved_state_for_the_new_result()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var (source, _) = Setup();
        var cut = Render(campaign);
        Build(cut);

        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == "Save to log").Click());
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Saved to the log."), TimeSpan.FromSeconds(10));

        cut.Do(() => cut.Find("button.encounter-fill").Click());

        cut.WaitForAssertion(() =>
        {
            source.Calls.Should().HaveCount(2);
            cut.Markup.Should().NotContain("Saved to the log.");
            cut.FindAll("button").Should().Contain(b => b.TextContent.Trim() == "Save to log");
        }, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void Opening_a_card_shows_the_full_stat_block_loaded_once()
    {
        var (_, store) = Setup();
        var cut = Render();
        cut.Do(() => cut.Find("select.encounter-environment").Change("forest"));
        Build(cut);
        store.Loads.Should().Be(0);

        cut.Do(() => cut.FindAll(".encounter-monster-head").First().Click());
        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster .entry-card-body").Should().ContainSingle(), TimeSpan.FromSeconds(10));
        cut.Do(() => cut.FindAll(".encounter-monster-head").First().Click());
        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster .entry-card").Should().BeEmpty(), TimeSpan.FromSeconds(10));
        cut.Do(() => cut.FindAll(".encounter-monster-head").First().Click());
        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster .entry-card-body").Should().ContainSingle(), TimeSpan.FromSeconds(10));

        store.Loads.Should().Be(1);
    }

    [Fact]
    public void A_failed_card_load_is_tried_again_when_the_row_is_reopened()
    {
        var (_, store) = Setup();
        store.FailFirst = true;
        var cut = Render();
        cut.Do(() => cut.Find("select.encounter-environment").Change("forest"));
        Build(cut);

        cut.Do(() => cut.FindAll(".encounter-monster-head").First().Click());
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("No stat block found"), TimeSpan.FromSeconds(10));
        cut.Do(() => cut.FindAll(".encounter-monster-head").First().Click()); // close
        cut.Do(() => cut.FindAll(".encounter-monster-head").First().Click()); // open again: loads again

        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster .entry-card-body").Should().ContainSingle(), TimeSpan.FromSeconds(10));
        store.Loads.Should().Be(2);
    }

    // ---- manual picker, chosen list, live rating, advisor ----

    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private static void OpenPicker(IRenderedComponent<EncounterPanel> cut)
    {
        // The list is always shown; wait for the catalog to load.
        cut.WaitForAssertion(() => cut.FindAll(".monster-option").Should().NotBeEmpty(), Wait);
    }

    private static string[] Options(IRenderedComponent<EncounterPanel> cut) =>
        [.. cut.FindAll(".monster-option").Select(o => o.TextContent.Trim())];

    private static void PickByName(IRenderedComponent<EncounterPanel> cut, string name)
    {
        OpenPicker(cut);
        cut.Do(() => cut.FindAll(".monster-option").Single(o => o.TextContent.StartsWith(name + " ·")).Click());
    }

    private static string Count(IRenderedComponent<EncounterPanel> cut, int row = 0) =>
        cut.FindAll("input.enc-count-input")[row].GetAttribute("value")!;

    [Fact]
    public void The_picker_lists_the_monsters_that_match_the_filters_sorted_by_cr_then_name()
    {
        Setup();
        var cut = Render();

        OpenPicker(cut);

        Options(cut).Should().Equal(
            "Jackal · CR 1/8 · XP 25 · AC 12 · HP 3",
            "Goblin · CR 1/4 · XP 50 · AC 15 · HP 7",
            "Scorpion · CR 1/4 · XP 50 · AC 11 · HP 5",
            "Wolf · CR 1/4 · XP 50 · AC 13 · HP 11",
            "Dire Wolf · CR 1 · XP 200 · AC 14 · HP 37",
            "Mummy · CR 3 · XP 700 · AC 11 · HP 58");

        cut.Do(() => cut.Find("select.encounter-environment").Change("desert"));
        Options(cut).Select(o => o.Split(" ·")[0]).Should().Equal("Jackal", "Scorpion", "Mummy");

        cut.Do(() => cut.Find("select.encounter-cr-min").Change("0.25"));
        Options(cut).Select(o => o.Split(" ·")[0]).Should().Equal("Scorpion", "Mummy");

        cut.Do(() => cut.Find("select.encounter-cr-max").Change("0.5"));
        Options(cut).Select(o => o.Split(" ·")[0]).Should().Equal("Scorpion");
    }

    [Fact]
    public void The_environment_choices_are_the_ones_the_data_has()
    {
        Setup();
        var cut = Render();
        cut.WaitForAssertion(() =>
            cut.FindAll("select.encounter-environment option").Select(o => o.GetAttribute("value")).Should().Equal("", "desert", "forest"), Wait);
    }

    [Fact]
    public void Typing_narrows_the_list_by_name()
    {
        Setup();
        var cut = Render();
        OpenPicker(cut);

        cut.Do(() => cut.Find("input.monster-picker-input").Input("wolf"));

        Options(cut).Select(o => o.Split(" ·")[0]).Should().Equal("Wolf", "Dire Wolf");
        cut.Do(() => cut.Find("input.monster-picker-input").Input("zzz"));
        cut.Find(".monster-picker-empty").TextContent.Should().Contain("No monster matches");
    }

    [Fact]
    public void Clear_empties_the_list_and_keeps_the_filters()
    {
        Setup();
        var cut = Render();
        cut.Find("button.encounter-clear").HasAttribute("disabled").Should().BeTrue();
        cut.WaitForAssertion(() => cut.FindAll(".monster-option").Should().NotBeEmpty(), Wait);
        cut.Do(() => cut.Find("select.encounter-environment").Change("desert"));
        PickByName(cut, "Jackal");
        PickByName(cut, "Mummy");
        cut.FindAll(".encounter-monster-line").Should().HaveCount(2);

        cut.Do(() => cut.Find("button.encounter-clear").Click());

        cut.FindAll(".encounter-monster-line").Should().BeEmpty();
        cut.Find(".encounter-empty").Should().NotBeNull();
        cut.Find("select.encounter-environment").GetAttribute("value").Should().Be("desert");
        cut.Find("button.encounter-clear").HasAttribute("disabled").Should().BeTrue();
    }

    [Fact]
    public void The_monster_list_works_from_the_keyboard()
    {
        Setup();
        var cut = Render();
        OpenPicker(cut);
        var input = cut.Find("input.monster-picker-input");

        input.KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        cut.Find(".monster-option.active").TextContent.Should().StartWith("Goblin");
        input.KeyDown(new KeyboardEventArgs { Key = "ArrowUp" });
        cut.Find(".monster-option.active").TextContent.Should().StartWith("Jackal");
        input.KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        input.KeyDown(new KeyboardEventArgs { Key = "Enter" });

        cut.Find(".encounter-monster-line").TextContent.Should().StartWith("Goblin");
        cut.FindAll(".monster-option").Should().HaveCount(6, "the list stays open after a pick");

        cut.Do(() => cut.Find("input.monster-picker-input").Input("wolf"));
        cut.FindAll(".monster-option").Should().HaveCount(2);
        cut.Find("input.monster-picker-input").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        cut.FindAll(".monster-option").Should().HaveCount(6, "Esc clears the filter");
    }

    [Fact]
    public void Adding_removing_and_counting_monsters_updates_the_rating()
    {
        Setup();
        var cut = Render();
        cut.Find(".encounter-empty");

        PickByName(cut, "Mummy");

        // Four level 5 heroes, 2024: Easy starts at 2000, Medium at 3000, High at 4400. One mummy is 700.
        cut.Find(".encounter-rating-line").TextContent.Should().Contain("Trivial").And.Contain("Total XP 700").And.Contain("Adjusted XP 700");
        cut.Find(".encounter-thresholds").TextContent.Should().Contain("Easy 2000").And.Contain("Medium 3000").And.Contain("Hard 4400");
        cut.Find("button.enc-count-down").HasAttribute("disabled").Should().BeTrue("the count stops at 1; the cross removes");

        cut.Do(() => cut.Find("input.enc-count-input").Change("3"));
        cut.Find(".encounter-rating-line").TextContent.Should().Contain("Easy").And.Contain("Total XP 2100");
        cut.Find(".encounter-room").TextContent.Should().Be("+900 XP to Medium");
        cut.Find(".enc-xp").TextContent.Should().Be("2100 XP");

        cut.Do(() => cut.Find("button.enc-count-up").Click());
        Count(cut).Should().Be("4");
        cut.Do(() => cut.Find("button.enc-count-down").Click());
        cut.Do(() => cut.Find("button.enc-count-down").Click());
        Count(cut).Should().Be("2");
        cut.Find(".encounter-room").TextContent.Should().Be("+1600 XP to Medium");

        PickByName(cut, "Goblin");
        cut.FindAll(".encounter-monster").Should().HaveCount(2);
        PickByName(cut, "Mummy");
        Count(cut).Should().Be("3", "picking a monster already in the list adds one");

        cut.Do(() => cut.FindAll("button.enc-remove")[0].Click());
        cut.FindAll(".encounter-monster").Should().ContainSingle();
        cut.Do(() => cut.FindAll("button.enc-remove")[0].Click());
        cut.Find(".encounter-empty");
        cut.FindAll(".encounter-rating").Should().BeEmpty();
    }

    [Theory]
    [InlineData("0", "1")]
    [InlineData("-4", "1")]
    [InlineData("abc", "1")]
    [InlineData("7", "7")]
    [InlineData("9999", "50")]
    public void A_typed_count_is_kept_within_one_and_the_most(string typed, string expected)
    {
        Setup();
        var cut = Render();
        PickByName(cut, "Goblin");

        cut.Do(() => cut.Find("input.enc-count-input").Change(typed));

        Count(cut).Should().Be(expected);
    }

    [Fact]
    public void Fill_puts_a_list_you_can_edit()
    {
        Setup();
        var cut = Render();
        Build(cut);
        var before = cut.FindAll(".encounter-monster").Count;

        cut.Do(() => cut.FindAll("button.enc-count-up")[0].Click());
        cut.Find(".encounter-rating").TextContent.Should().Contain("Total XP");
        cut.Do(() => cut.FindAll("button.enc-remove")[0].Click());

        cut.FindAll(".encounter-monster").Count.Should().Be(before - 1);
    }

    [Fact]
    public void The_game_table_style_panel_without_a_party_still_lists_and_totals()
    {
        Setup();
        var cut = _ctx.Render<EncounterPanel>(p => p.Add(c => c.UserId, OwnerId).Add(c => c.Edition, DndVersion.Edition2024));

        PickByName(cut, "Dire Wolf");

        cut.Find(".encounter-rating-line").TextContent.Should().Contain("Total XP 200");
        cut.Markup.Should().Contain("rate the encounter");
        cut.FindAll(".enc-advisor button.enc-comment").Single().HasAttribute("disabled").Should().BeTrue();
        cut.FindAll(".enc-advisor button.enc-suggest").Single().HasAttribute("disabled").Should().BeTrue("no party, nothing to rate for");
    }

    [Fact]
    public void Comment_shows_the_models_note()
    {
        Setup();
        Chat.Answer = "The mummy's rot is rough on a level 5 party.";
        var cut = Render();
        PickByName(cut, "Mummy");

        cut.Do(() => cut.Find("button.enc-comment").Click());

        cut.WaitForAssertion(() => cut.Find(".enc-comment-text").TextContent.Should().Be("The mummy's rot is rough on a level 5 party."), Wait);
        Chat.Calls.Should().Be(1);
        cut.FindAll(".enc-advisor-busy").Should().BeEmpty();
    }

    [Fact]
    public void Suggest_shows_rated_proposals_and_apply_changes_the_list()
    {
        Setup();
        Chat.Answer = """
            {"proposals":[
              {"title":"Heavier","note":"Two more mummies.","changes":[{"op":"add","monster":"Mummy","count":2}]},
              {"title":"Pack","note":"Wolves.","changes":[{"op":"add","monster":"Wolf","count":6},{"op":"add","monster":"Imaginary","count":1}]}
            ]}
            """;
        var cut = Render();
        PickByName(cut, "Mummy");
        cut.Do(() => cut.Find("input.enc-request").Input("make it harder"));

        cut.Do(() => cut.Find("button.enc-suggest").Click());

        cut.WaitForAssertion(() => cut.FindAll(".enc-proposal").Should().HaveCount(2), Wait);
        var first = cut.FindAll(".enc-proposal")[0];
        // The model's +2 Mummy alone is Easy; the app sets the counts so the proposal lands on the Medium target.
        first.TextContent.Should().Contain("Heavier").And.Contain("+2 Mummy").And.Contain("counts set by the app to reach Medium")
            .And.Contain("Medium · Adjusted XP 3500");
        cut.FindAll(".enc-proposal")[1].TextContent.Should().Contain("+6 Wolf").And.NotContain("Imaginary");

        cut.Do(() => cut.FindAll("button.enc-apply")[0].Click());

        cut.Find(".encounter-rating-line").TextContent.Should().Contain("Medium").And.Contain("Adjusted XP 3500");
        cut.FindAll(".enc-proposal").Should().BeEmpty("the list changed, so the old proposals are gone");
    }

    [Fact]
    public void Suggest_aims_at_its_own_dropdown_not_the_target_select()
    {
        Setup();
        Chat.Answer = """{"proposals":[{"title":"Heavier","note":"More mummies.","changes":[{"op":"add","monster":"Mummy","count":1}]}]}""";
        var cut = Render();
        PickByName(cut, "Mummy");
        cut.Do(() => cut.Find("select.enc-aim-select").Change(Difficulty.Hard.ToString()));

        cut.Do(() => cut.Find("button.enc-suggest").Click());

        cut.WaitForAssertion(() => cut.Find(".enc-proposal").TextContent.Should().Contain("counts set by the app to reach Hard"), Wait);
        cut.Find("select.encounter-target").GetAttribute("value").Should().Be(Difficulty.Medium.ToString(), "the Target select is untouched");
    }

    [Fact]
    public void A_late_advisor_answer_is_dropped_when_the_list_changed_meanwhile()
    {
        Setup();
        Chat.Answer = """{"proposals":[{"title":"Heavier","note":"More mummies.","changes":[{"op":"add","monster":"Mummy","count":1}]}]}""";
        Chat.Gate = new TaskCompletionSource();
        var cut = Render();
        PickByName(cut, "Mummy");
        cut.Do(() => cut.Find("button.enc-suggest").Click());
        cut.WaitForAssertion(() => Chat.Calls.Should().Be(1), Wait);

        PickByName(cut, "Wolf");
        Chat.Gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".enc-advisor-busy").Should().BeEmpty(), Wait);
        cut.FindAll(".enc-proposal").Should().BeEmpty("they were built from the list without the wolf");
    }

    [Fact]
    public async Task A_second_click_while_the_encounter_is_saving_writes_one_log_entry()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var gated = new GatedDbFactory(new TestDb(pg));
        Setup(logDb: gated);
        var cut = Render(campaign);
        Build(cut);
        var gate = gated.Hold();

        var first = SaveButton(cut).ClickAsync(new());
        var second = SaveButton(cut).ClickAsync(new());
        gate.SetResult();
        await Task.WhenAll(first, second);

        await using var db = pg.NewContext();
        (await db.CampaignLogEntries.CountAsync(e => e.CampaignId == campaign, Xunit.TestContext.Current.CancellationToken)).Should().Be(1);
    }

    private static AngleSharp.Dom.IElement SaveButton(IRenderedComponent<EncounterPanel> cut) =>
        cut.FindAll("button").Single(b => b.TextContent.Trim() == "Save to log");

    private static AngleSharp.Dom.IElement AddButton(IRenderedComponent<EncounterPanel> cut) => cut.Find("button.encounter-add-btn");

    [Fact]
    public async Task A_second_press_while_adding_to_the_fight_adds_once()
    {
        Setup();
        var gate = new TaskCompletionSource<bool>();
        var calls = 0;
        var cut = Render(add: (_, _, _) => { calls++; return gate.Task; });
        Build(cut);

        var first = AddButton(cut).ClickAsync(new());
        var second = AddButton(cut).ClickAsync(new());
        await cut.InvokeAsync(() => { });
        calls.Should().Be(1);
        AddButton(cut).HasAttribute("disabled").Should().BeTrue();
        gate.SetResult(true);
        await Task.WhenAll(first, second);

        AddButton(cut).TextContent.Trim().Should().Be("Added");
    }

    [Theory]
    [InlineData(false, "Could not add it to the fight. Try again.")]
    [InlineData(true, "the table is gone")]
    public async Task A_failed_add_to_the_fight_is_said_and_the_button_is_free_again(bool throws, string said)
    {
        Setup();
        var cut = Render(add: (_, _, _) =>
            throws ? Task.FromException<bool>(new InvalidOperationException("the table is gone")) : Task.FromResult(false));
        Build(cut);

        await AddButton(cut).ClickAsync(new());

        cut.Find("p.error[role=alert]").TextContent.Should().Be(said);
        AddButton(cut).HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_failed_save_is_said_and_the_button_saves_again()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var gated = new GatedDbFactory(new TestDb(pg));
        Setup(logDb: gated);
        var saved = 0;
        var cut = Render(campaign);
        cut.Render(p => p.Add(c => c.OnSaved, () => saved++));
        Build(cut);
        gated.Fail();

        await SaveButton(cut).ClickAsync(new());

        cut.Find("p.error[role=alert]").TextContent.Should().Be("db down");
        SaveButton(cut).HasAttribute("disabled").Should().BeFalse();
        saved.Should().Be(0);

        gated.Before = null;
        await SaveButton(cut).ClickAsync(new());

        cut.Markup.Should().Contain("Saved to the log.");
        cut.FindAll("p.error").Should().BeEmpty();
        saved.Should().Be(1);
    }

    [Fact]
    public async Task A_list_changed_while_it_is_being_added_can_be_added_again()
    {
        Setup();
        var gate = new TaskCompletionSource<bool>();
        var cut = Render(add: (_, _, _) => gate.Task);
        Build(cut);

        var adding = AddButton(cut).ClickAsync(new());
        await cut.Find("button.enc-count-up").ClickAsync(new());
        gate.SetResult(true);
        await adding;

        AddButton(cut).TextContent.Trim().Should().Be("Add to the fight", "the list shown is not the one that was added");
        AddButton(cut).HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_log_that_cannot_be_read_again_after_the_save_does_not_offer_a_second_save()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        Setup();
        var cut = Render(campaign);
        cut.Render(p => p.Add(c => c.OnSaved, () => throw new InvalidOperationException("log down")));
        Build(cut);

        await SaveButton(cut).ClickAsync(new());

        cut.Markup.Should().Contain("Saved to the log.");
        cut.FindAll("button").Should().NotContain(b => b.TextContent.Trim() == "Save to log");
        cut.Find("p.error[role=alert]").TextContent.Should().Be("The encounter is saved, but the log couldn't be read again. Reload the page.");
    }

    [Fact]
    public async Task The_encounter_can_be_saved_while_it_is_being_added_to_the_fight()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        Setup();
        var gate = new TaskCompletionSource<bool>();
        var cut = Render(campaign, add: (_, _, _) => gate.Task);
        Build(cut);

        var adding = AddButton(cut).ClickAsync(new());
        await SaveButton(cut).ClickAsync(new());

        cut.Markup.Should().Contain("Saved to the log.");
        gate.SetResult(true);
        await adding;
    }

    [Fact]
    public void Fill_with_real_heroes_and_none_picked_asks_for_a_hero()
    {
        Setup();
        var cut = _ctx.Render<EncounterPanel>(p => p
            .Add(c => c.UserId, OwnerId).Add(c => c.PartyLevels, []).Add(c => c.PartyEntries, [])
            .Add(c => c.Edition, DndVersion.Edition2024));

        cut.Do(() => cut.Find("button.encounter-fill").Click());

        cut.WaitForAssertion(() => cut.Find("p.error").TextContent.Should().Be("Pick at least one hero."), Wait);
    }

    [Fact]
    public async Task A_party_change_is_read_again_and_keeps_the_built_list()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        Setup();
        var cut = _ctx.Render<EncounterPanel>(p => p
            .Add(c => c.CampaignId, campaign).Add(c => c.UserId, OwnerId).Add(c => c.Edition, DndVersion.Edition2014));
        PickByName(cut, "Mummy");
        cut.FindAll(".party-line").Should().NotContain(l => l.TextContent.Contains("Vex"));

        await ComponentWorld.HeroAsync(pg, campaign, OwnerId, "Vex", ComponentWorld.PlainSheet());
        await cut.InvokeAsync(() => cut.Instance.ReloadPartyAsync());

        cut.FindAll(".party-line").Should().Contain(l => l.TextContent.Contains("Vex") && l.TextContent.Contains("Rogue 5"));
        cut.FindAll(".encounter-monster").Should().ContainSingle();
    }

    [Fact]
    public void Opening_the_simulated_fight_moves_the_focus_into_it()
    {
        Setup();
        var cut = Render();
        PickByName(cut, "Mummy");
        cut.WaitForAssertion(() => cut.Find("button.encounter-simulate"), Wait);
        cut.Do(() => cut.Find("button.encounter-simulate").Click());

        cut.Do(() => cut.Find("button.encounter-sim-open").Click());

        cut.WaitForAssertion(() => _ctx.JSInterop.VerifyFocusAsyncInvoke(), Wait);
    }

    [Fact]
    public void Unusable_model_output_shows_a_friendly_message()
    {
        Setup();
        Chat.Answer = "Sorry, I would rather chat.";
        var cut = Render();
        PickByName(cut, "Mummy");

        cut.Do(() => cut.Find("button.enc-suggest").Click());

        cut.WaitForAssertion(() => cut.Find(".enc-advisor-error").TextContent.Should().Be(EncounterAdvisor.Unreadable), Wait);
        cut.FindAll(".enc-proposal").Should().BeEmpty();
    }
}
