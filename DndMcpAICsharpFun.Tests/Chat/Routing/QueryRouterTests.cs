using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Chat.Routing;
using DndMcpAICsharpFun.Features.Embedding;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Chat.Routing;

public sealed class QueryRouterTests
{
    // ── QuerySignals (pure) ──────────────────────────────────────────────────

    [Theory]
    [InlineData("what is my breath weapon", ToolGroups.CharacterResolution)]
    [InlineData("can I cast counterspell", ToolGroups.CharacterResolution)]
    [InlineData("what do I get at level 8", ToolGroups.CharacterResolution)]
    [InlineData("list all CR 5 flying monsters", ToolGroups.StructuredLookup)]
    [InlineData("how many legendary actions does a beholder have", ToolGroups.StructuredLookup)]
    [InlineData("generate an NPC innkeeper", ToolGroups.Generation)]
    [InlineData("prep a session for tonight", ToolGroups.Generation)]
    public void Signals_detect_unambiguous_intent(string query, string expected) =>
        QuerySignals.Detect(query).Should().Be(expected);

    [Fact]
    public void ToolGroups_maps_list_entities_to_structured_lookup() =>
        ToolGroups.Map["list_entities"].Should().Be(ToolGroups.StructuredLookup);

    [Theory]
    [InlineData("describe the city of Waterdeep")] // no signal → embedding backstop
    [InlineData("list all my spells")]             // ambiguous: structured + resolution → defer
    [InlineData("")]
    public void Signals_return_null_when_ambiguous_or_absent(string query) =>
        QuerySignals.Detect(query).Should().BeNull();

    // ── QueryRouter (fakes) ──────────────────────────────────────────────────

    private sealed class FakeEmbedding(Func<string, float[]> map) : IEmbeddingService
    {
        public Task<IList<float[]>> EmbedAsync(IList<string> texts, CancellationToken ct = default) =>
            Task.FromResult<IList<float[]>>(texts.Select(map).ToList());
    }

    private sealed class FakeIndex(string? group, double confidence) : IExemplarIndex
    {
        public Task<(string? Group, double Confidence)> ClassifyAsync(float[] q, CancellationToken ct) =>
            Task.FromResult((group, confidence));
    }

    private static AITool Tool(string name) => AIFunctionFactory.Create(() => "", name: name);

    private static readonly AITool[] AllTools =
    [
        Tool("search_dnd"), Tool("search_entities"), Tool("get_entity"), Tool("list_entities"),
        Tool("resolve_character_feature"), Tool("calculate_crafting"), Tool("generate_npc"),
        Tool("custom_tool"), // unmapped
    ];

    private static QueryRouter Build(IExemplarIndex index, QueryRouterOptions? opts = null) =>
        new(new FakeEmbedding(_ => [0f]), index,
            Options.Create(opts ?? new QueryRouterOptions()),
            NullLogger<QueryRouter>.Instance);

    private static IReadOnlyList<string> Names(IReadOnlyList<AITool> tools) =>
        tools.OfType<AIFunction>().Select(f => f.Name).ToList();

    [Fact]
    public async Task Signal_query_narrows_to_its_group_plus_safe_core()
    {
        var router = Build(new FakeIndex(null, 0)); // signal path — index unused
        var offered = await router.RouteAsync("what is my breath weapon", AllTools, CancellationToken.None);

        Names(offered).Should().Contain("resolve_character_feature")
            .And.Contain("search_dnd")    // always-safe core
            .And.Contain("search_entities")
            .And.Contain("get_entity")
            .And.Contain("calculate_crafting")
            .And.Contain("custom_tool")   // unmapped → always offered
            .And.NotContain("list_entities")
            .And.NotContain("generate_npc");
    }

    [Theory]
    [InlineData("My fighter is level 4. What should I take when I reach level 5?")]
    [InlineData("I play a level 2 rogue. What do I get at level 3?")]
    [InlineData("my wizard is about to level up, what should I pick?")]
    [InlineData("plan my next level")]
    [InlineData("what should I choose at level 4 for my paladin")]
    public void Level_up_signal_matches_level_up_questions(string query) =>
        QuerySignals.IsLevelUp(query).Should().BeTrue();

    [Theory]
    [InlineData("what is my spell save DC")]
    [InlineData("what are my class features")]
    [InlineData("which spells can a wizard learn at level 3")]
    [InlineData("build me an encounter for four level-5 heroes")]
    [InlineData("how many spell slots does a level 5 wizard have")]
    public void Level_up_signal_ignores_other_questions(string query) =>
        QuerySignals.IsLevelUp(query).Should().BeFalse();

    [Theory]
    [InlineData("Prep my next game session for campaign 3")]
    [InlineData("prep a session for tonight")]
    [InlineData("Can you prepare our session for Friday?")]
    [InlineData("help me prep the next session")]
    [InlineData("I need session prep for my campaign")]
    public void Session_prep_signal_matches_session_prep_requests(string query) =>
        QuerySignals.IsSessionPrep(query).Should().BeTrue();

    [Theory]
    [InlineData("what happened in our last session")]
    [InlineData("how do I prepare a spell as a cleric")]
    [InlineData("what is my spell save DC")]
    [InlineData("generate an NPC innkeeper")]
    public void Session_prep_signal_ignores_other_questions(string query) =>
        QuerySignals.IsSessionPrep(query).Should().BeFalse();

    [Fact]
    public async Task Prep_session_is_offered_for_session_prep_even_when_my_routes_elsewhere()
    {
        var tools = AllTools.Append(Tool("prep_session")).ToArray();
        var router = Build(new FakeIndex(null, 0)); // "my" signal → character-resolution

        var prep = await router.RouteAsync("Prep my next game session for campaign 3", tools, CancellationToken.None);
        var other = await router.RouteAsync("what is my spell save DC", tools, CancellationToken.None);

        Names(prep).Should().Contain("prep_session");
        Names(other).Should().NotContain("prep_session");
    }

    [Fact]
    public async Task Plan_level_up_is_offered_only_for_level_up_questions()
    {
        var tools = AllTools.Append(Tool("plan_level_up")).ToArray();
        var router = Build(new FakeIndex(null, 0)); // "my" signal → character-resolution

        var levelUp = await router.RouteAsync(
            "My fighter is level 4. What should I take when I reach level 5?", tools, CancellationToken.None);
        var other = await router.RouteAsync("what is my spell save DC", tools, CancellationToken.None);

        Names(levelUp).Should().Contain("plan_level_up").And.Contain("resolve_character_feature");
        Names(other).Should().NotContain("plan_level_up").And.Contain("resolve_character_feature");
    }

    [Fact]
    public void ToolGroups_keeps_plan_level_up_in_generation() =>
        ToolGroups.Map["plan_level_up"].Should().Be(ToolGroups.Generation);

    [Fact]
    public async Task Embedding_verdict_narrows_to_its_group()
    {
        // No deterministic signal fires → embedding path; the fake index returns a confident group.
        var router = Build(new FakeIndex(ToolGroups.StructuredLookup, 0.9));
        var offered = await router.RouteAsync("tell me about the realms of faerun", AllTools, CancellationToken.None);

        Names(offered).Should().Contain("search_entities").And.Contain("get_entity")
            .And.Contain("search_dnd") // safe core
            .And.NotContain("resolve_character_feature");
    }

    [Theory]
    [InlineData("How much gold and how many workweeks does it take to craft a rare magic item?", "calculate_crafting")]
    [InlineData("Give me the stat block for the Gloomfang Vespertine monster, and generate an NPC", "search_entities")]
    public async Task A_tool_the_persona_names_is_offered_whatever_the_group(string query, string tool)
    {
        var router = Build(new FakeIndex(null, 0));
        Names(await router.RouteAsync(query, AllTools, CancellationToken.None)).Should().Contain(tool);
    }

    [Fact]
    public async Task Low_confidence_falls_back_to_the_full_tool_set()
    {
        var router = Build(new FakeIndex(ToolGroups.Generation, 0.2)); // below default 0.45
        var offered = await router.RouteAsync("some vague thing", AllTools, CancellationToken.None);

        Names(offered).Should().BeEquivalentTo(Names(AllTools));
    }

    [Fact]
    public async Task Disabled_router_is_a_no_op()
    {
        var router = Build(new FakeIndex(ToolGroups.Generation, 0.99),
            new QueryRouterOptions { Enabled = false });
        var offered = await router.RouteAsync("generate an NPC", AllTools, CancellationToken.None);

        Names(offered).Should().BeEquivalentTo(Names(AllTools));
    }

    [Fact]
    public async Task Every_narrowed_set_includes_the_always_safe_core_and_unmapped_tools()
    {
        var router = Build(new FakeIndex(null, 0));
        // A generation signal → offered set is generation group; safe core + unmapped must remain.
        var offered = await router.RouteAsync("generate an NPC villain", AllTools, CancellationToken.None);

        Names(offered).Should().Contain("generate_npc")
            .And.Contain("search_dnd")    // safe core even though it's a different group
            .And.Contain("custom_tool");
    }

    // ── ExemplarIndex (real, with a scoped fake embedding) ───────────────────

    [Fact]
    public async Task ExemplarIndex_picks_the_argmax_cosine_group()
    {
        static float[] Map(string t) =>
            t.Contains("lore", StringComparison.OrdinalIgnoreCase) ? [1f, 0f]
            : t.Contains("list", StringComparison.OrdinalIgnoreCase) ? [0f, 1f]
            : [0.5f, 0.5f];

        var services = new ServiceCollection();
        services.AddKeyedScoped<IEmbeddingService>(EmbeddingServiceKeys.Query, (_, _) => new FakeEmbedding(Map));
        using var sp = services.BuildServiceProvider();

        var opts = Options.Create(new QueryRouterOptions
        {
            Exemplars = new()
            {
                [ToolGroups.RetrievalLore] = ["lore"],
                [ToolGroups.StructuredLookup] = ["list"],
            },
        });
        var index = new ExemplarIndex(sp.GetRequiredService<IServiceScopeFactory>(), opts);

        var (loreGroup, loreCos) = await index.ClassifyAsync(Map("lore query"), CancellationToken.None);
        loreGroup.Should().Be(ToolGroups.RetrievalLore);
        loreCos.Should().BeApproximately(1.0, 1e-6);

        var (listGroup, _) = await index.ClassifyAsync(Map("list query"), CancellationToken.None);
        listGroup.Should().Be(ToolGroups.StructuredLookup);
    }
}