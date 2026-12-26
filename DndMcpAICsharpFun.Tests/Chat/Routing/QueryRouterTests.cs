using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Chat.Routing;
using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.LevelUp.Advice;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Chat.Routing;

public sealed class QueryRouterTests
{
    // ── QuerySignals (pure) ──────────────────────────────────────────────────

    [Fact]
    public void Signals_detect_unambiguous_intent()
    {
        using var _ = new AssertionScope();
        foreach (var (query, expected) in new (string, string?)[]
        {
            ("what is my breath weapon", ToolGroups.CharacterResolution),
            ("can I cast counterspell", ToolGroups.CharacterResolution),
            ("what do I get at level 8", ToolGroups.CharacterResolution),
            ("list all CR 5 flying monsters", ToolGroups.StructuredLookup),
            ("how many legendary actions does a beholder have", ToolGroups.StructuredLookup),
            ("generate an NPC innkeeper", ToolGroups.Generation),
            ("prep a session for tonight", ToolGroups.Generation),
            ("describe the city of Waterdeep", null), // no signal → embedding backstop
            ("list all my spells", null),             // ambiguous: structured + resolution → defer
            ("", null),
        })
            QuerySignals.Detect(query).Should().Be(expected, $"query '{query}'");
    }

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

    [Fact]
    public void Level_up_signal_matches_only_level_up_questions()
    {
        using var _ = new AssertionScope();
        foreach (var (query, expected) in new[]
        {
            ("My fighter is level 4. What should I take when I reach level 5?", true),
            ("I play a level 2 rogue. What do I get at level 3?", true),
            ("my wizard is about to level up, what should I pick?", true),
            ("plan my next level", true),
            // The app's own opening of "Talk it over in the chat": without the planner the model never reads the hero.
            (LevelChatOpening.For("Torvin", 3, 6, 138, ["level 4 (Fighter 4): Ability Score Improvement or a feat"]), true),
            ("what should I choose at level 4 for my paladin", true),
            ("what is my spell save DC", false),
            ("what are my class features", false),
            ("which spells can a wizard learn at level 3", false),
            ("build me an encounter for four level-5 heroes", false),
            ("how many spell slots does a level 5 wizard have", false),
        })
            QuerySignals.IsLevelUp(query).Should().Be(expected, $"query '{query}'");
    }

    [Fact]
    public void Session_prep_signal_matches_only_session_prep_requests()
    {
        using var _ = new AssertionScope();
        foreach (var (query, expected) in new[]
        {
            ("Prep my next game session for campaign 3", true),
            ("prep a session for tonight", true),
            ("Can you prepare our session for Friday?", true),
            ("help me prep the next session", true),
            ("I need session prep for my campaign", true),
            ("what happened in our last session", false),
            ("how do I prepare a spell as a cleric", false),
            ("what is my spell save DC", false),
            ("generate an NPC innkeeper", false),
        })
            QuerySignals.IsSessionPrep(query).Should().Be(expected, $"query '{query}'");
    }

    [Fact]
    public async Task Prep_session_and_plan_level_up_are_offered_only_when_asked_for()
    {
        var tools = AllTools.Append(Tool("prep_session")).Append(Tool("plan_level_up")).ToArray();
        var router = Build(new FakeIndex(null, 0)); // "my" signal → character-resolution

        var prep = await router.RouteAsync("Prep my next game session for campaign 3", tools, CancellationToken.None);
        var levelUp = await router.RouteAsync(
            "My fighter is level 4. What should I take when I reach level 5?", tools, CancellationToken.None);
        var other = await router.RouteAsync("what is my spell save DC", tools, CancellationToken.None);

        Names(prep).Should().Contain("prep_session");
        Names(levelUp).Should().Contain("plan_level_up").And.Contain("resolve_character_feature");
        Names(other).Should().NotContain("prep_session").And.NotContain("plan_level_up")
            .And.Contain("resolve_character_feature");
    }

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

    [Fact]
    public async Task A_tool_the_persona_names_is_offered_whatever_the_group()
    {
        var router = Build(new FakeIndex(null, 0));

        using var _ = new AssertionScope();
        foreach (var (query, tool) in new[]
        {
            ("How much gold and how many workweeks does it take to craft a rare magic item?", "calculate_crafting"),
            ("Give me the stat block for the Gloomfang Vespertine monster, and generate an NPC", "search_entities"),
        })
        {
            Names(await router.RouteAsync(query, AllTools, CancellationToken.None)).Should().Contain(tool, query);
        }
    }

    [Fact]
    public async Task Low_confidence_or_a_disabled_router_offers_the_full_tool_set()
    {
        // 0.2 is below the default 0.45.
        var unsure = await Build(new FakeIndex(ToolGroups.Generation, 0.2))
            .RouteAsync("some vague thing", AllTools, CancellationToken.None);
        var disabled = await Build(new FakeIndex(ToolGroups.Generation, 0.99), new QueryRouterOptions { Enabled = false })
            .RouteAsync("generate an NPC", AllTools, CancellationToken.None);

        Names(unsure).Should().BeEquivalentTo(Names(AllTools));
        Names(disabled).Should().BeEquivalentTo(Names(AllTools));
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