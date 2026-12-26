using System.Text.Json;
using System.Text.RegularExpressions;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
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

/// <summary>The Scratchpad's encounter panel: environment, monster cards and Reroll, over a fake monster source.</summary>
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

    private readonly FakeTreasure _treasure = new();

    private EncounterPanelState? _shown;

    /// <summary>A 2014 panel whose actions remember what they were handed.</summary>
    private IRenderedComponent<EncounterPanel> RenderForReward() =>
        _ctx.Render<EncounterPanel>(p => p
            .Add(c => c.UserId, OwnerId).Add(c => c.PartyLevels, [5, 5]).Add(c => c.Edition, DndVersion.Edition2014)
            .Add(c => c.Actions, state => _ => _shown = state));

    private static SavedEncounterView Kept(EncounterReward reward) => new(
        7, "Ambush", DndVersion.Edition2014, [new EncounterMonster("goblin", "Goblin", 2, 0.25, 50)],
        Difficulty.Medium, Difficulty.Medium, 100, 150, null, null, [5, 5], DateTime.UtcNow, DateTime.UtcNow, [], null, reward);

    [Fact]
    public async Task What_is_saved_is_the_reward_shown_and_an_edit_outlives_a_change_of_the_party()
    {
        Setup();
        var cut = RenderForReward();
        await cut.InvokeAsync(() => cut.Instance.LoadAsync(Kept(
            new EncounterReward(RewardKind.Individual, new Coins(Gold: 7), [], [], "2014:goblin*2"))));
        _shown!.ToDraft("x").Reward!.Coins.Gold.Should().Be(7, "the saved reward is shown, not rolled again");

        cut.Do(() => cut.Find("input.reward-coin-gold").Change("40"));
        cut.Render(p => p.Add(c => c.PartyLevels, [9]));

        cut.Find("input.reward-coin-gold").GetAttribute("value").Should().Be("40");
        _shown!.ToDraft("x").Reward!.Coins.Gold.Should().Be(40);
    }

    [Fact]
    public async Task While_a_reward_is_being_rolled_the_actions_learn_it_and_nothing_is_saved()
    {
        Setup();
        _ctx.Services.AddSingleton(new EncounterLibraryRepository(new TestDb(pg), TimeProvider.System));
        var cut = RenderForReward();
        await cut.InvokeAsync(() => cut.Instance.LoadAsync(Kept(EncounterReward.Empty)));
        var gate = _treasure.Gate = new TaskCompletionSource();

        cut.Do(() => cut.Find("select.reward-kind").Change(nameof(RewardKind.Hoard)));
        cut.WaitForAssertion(() => _shown!.RewardPending.Should().BeTrue(), Wait);
        gate.SetResult();

        cut.WaitForAssertion(() => _shown!.RewardPending.Should().BeFalse(), Wait);
        _shown!.ToDraft("x").Reward!.Coins.Gold.Should().Be(100);

        // And the save bar, told that a roll is running, saves nothing.
        var built = new BuiltEncounter(
            new EncounterAssessment(Difficulty.Easy, 50, 50, [], []), true, null, [5], null);
        var bar = _ctx.Render<EncounterSaveBar>(p => p
            .Add(c => c.State, new EncounterPanelState(
                built, Difficulty.Medium, DndVersion.Edition2014, null, RewardPending: true))
            .Add(c => c.UserId, OwnerId).Add(c => c.LoadedId, 7).Add(c => c.LoadedName, "Ambush"));

        bar.Find("button.enc-save-update").HasAttribute("disabled").Should().BeTrue("update while rolling");
        bar.Do(() => bar.Find("button.enc-save-open").Click());
        bar.Find("button.enc-save-ok").HasAttribute("disabled").Should().BeTrue("save as new while rolling");
    }

    [Fact]
    public async Task Nothing_of_an_edited_reward_is_left_after_Clear()
    {
        Setup();
        var cut = RenderForReward();
        await cut.InvokeAsync(() => cut.Instance.LoadAsync(Kept(
            new EncounterReward(RewardKind.Individual, new Coins(Gold: 7), [], [], "2014:goblin*2"))));
        cut.Do(() => cut.Find("input.reward-coin-gold").Change("40"));

        cut.Do(() => cut.Find("button.encounter-clear").Click());
        PickByName(cut, "Goblin");

        cut.WaitForAssertion(() => _shown!.ToDraft("x").Reward!.Coins.Gold.Should().Be(5), Wait);
        _shown!.Reward!.Edited.Should().BeFalse();
    }

    private (RecordingSource Source, MonsterStore Store) Setup()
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
        _ctx.Services.AddSingleton(new ChatCardLoader(store, NullLogger<ChatCardLoader>.Instance));
        _ctx.Services.AddSingleton(new DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader(new MonsterStore(), Microsoft.Extensions.Logging.Abstractions.NullLogger<DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader>.Instance));
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Dice.IRandomSource>(new DndMcpAICsharpFun.Features.Dice.CryptoRandomSource());
        _ctx.Services.AddSingleton<ITreasureSource>(_treasure);
        _ctx.Services.AddSingleton(FakeTreasure.Catalog());
        return (source, store);
    }

    private IRenderedComponent<EncounterPanel> Render() =>
        _ctx.Render<EncounterPanel>(p =>
        {
            p.Add(c => c.UserId, OwnerId);
            p.Add(c => c.PartyLevels, [5, 5, 5, 5]);
            p.Add(c => c.Edition, DndVersion.Edition2024);
        });

    private static void Build(IRenderedComponent<EncounterPanel> cut)
    {
        cut.Do(() => cut.Find("button.encounter-fill").Click());
        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster").Should().NotBeEmpty(), TimeSpan.FromSeconds(10));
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

        // The rating is the live one for the party shown (four level 5s in 2024: 150 XP is within the Low budget), not the saved one.
        cut.Find(".encounter-result").TextContent.Should().Contain("Total XP 150").And.Contain("Low");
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
        cut.WaitForAssertion(() => _ctx.JSInterop.VerifyFocusAsyncInvoke(), Wait); // the focus moves into the popup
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

        // The environment choices are the ones the data has.
        cut.WaitForAssertion(() =>
            cut.FindAll("select.encounter-environment option").Select(o => o.GetAttribute("value")).Should().Equal("", "desert", "forest"), Wait);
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
    public void Adding_removing_and_counting_monsters_updates_the_rating()
    {
        Setup();
        var cut = Render();
        cut.Find(".encounter-empty");

        PickByName(cut, "Mummy");

        // Four level 5 heroes, 2024: the budgets are Low 2000, Moderate 3000, High 4400. One mummy is 700.
        cut.Find(".encounter-rating-line").TextContent.Should().Contain("Low").And.Contain("Total XP 700").And.NotContain("Adjusted XP", "2024 has no multiplier");
        cut.Find(".encounter-thresholds").TextContent.Should().Contain("2000").And.Contain("3000").And.Contain("4400");
        cut.Find("button.enc-count-down").HasAttribute("disabled").Should().BeTrue("the count stops at 1; the cross removes");

        cut.Do(() => cut.Find("input.enc-count-input").Change("3"));
        cut.Find(".encounter-rating-line").TextContent.Should().Contain("Moderate").And.Contain("Total XP 2100");
        cut.Find(".encounter-room").TextContent.Should().Contain("900 XP");
        cut.Find(".enc-xp").TextContent.Should().Be("2100 XP");

        cut.Do(() => cut.Find("button.enc-count-up").Click());
        Count(cut).Should().Be("4");
        cut.Do(() => cut.Find("button.enc-count-down").Click());
        cut.Do(() => cut.Find("button.enc-count-down").Click());
        Count(cut).Should().Be("2");
        cut.Find(".encounter-room").TextContent.Should().Be("+601 XP to Moderate");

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

    [Fact]
    public void A_typed_count_is_kept_within_one_and_the_most()
    {
        Setup();
        var cut = Render();
        PickByName(cut, "Goblin");

        using var _ = new AssertionScope();
        foreach (var (typed, expected) in new[] { ("0", "1"), ("-4", "1"), ("abc", "1"), ("7", "7"), ("9999", "50") })
        {
            cut.Do(() => cut.Find("input.enc-count-input").Change(typed));

            Count(cut).Should().Be(expected, $"\"{typed}\" was typed");
        }
    }

    [Fact]
    public void A_panel_without_a_party_still_lists_and_totals()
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
    public void Suggest_aims_at_its_own_dropdown_not_the_target_select()
    {
        Setup();
        Chat.Answer = """{"proposals":[{"title":"Heavier","note":"More mummies.","changes":[{"op":"add","monster":"Mummy","count":1}]}]}""";
        var cut = Render();
        PickByName(cut, "Mummy");
        cut.Do(() => cut.Find("select.enc-aim-select").Change(Difficulty.Hard.ToString()));

        cut.Do(() => cut.Find("button.enc-suggest").Click());

        cut.WaitForAssertion(() => cut.Find(".enc-proposal").TextContent.Should().Contain("counts set by the app to reach High"), Wait);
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