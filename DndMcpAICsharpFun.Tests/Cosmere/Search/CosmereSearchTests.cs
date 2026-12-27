using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Chat.Systems;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Retrieval;

using Microsoft.Extensions.AI;

using static DndMcpAICsharpFun.Tests.Cosmere.Search.CosmereShelf;

namespace DndMcpAICsharpFun.Tests.Cosmere.Search;

public sealed class CosmereSearchTests
{
    private readonly FakeCosmereVectors _vectors = new();
    private readonly ICosmereCatalog _catalog = Substitute.For<ICosmereCatalog>();
    private readonly IReranker _reranker = Substitute.For<IReranker>();
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    private void Books(params CosmereEntry[] entries) =>
        _catalog.AllAsync(Arg.Any<CancellationToken>()).Returns(entries);

    private CosmereSearch Search() => new(
        _catalog, _vectors, new FakeEmbeddings(),
        new RerankingService(_reranker, Options.Create(new RerankerOptions { Enabled = true })),
        NullLogger<CosmereSearch>.Instance);

    private void Meant(params CosmereEntry[] entries) => _vectors.Closest.AddRange(entries.Select(e => e.Record.Id));

    // Passages with "poor" come last; the rest keep their order.
    private void Rank()
    {
        _reranker.Enabled.Returns(true);
        _reranker.RerankAsync(Arg.Any<string>(), Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(call => Task.FromResult(
                call.ArgAt<IList<string>>(1).Select((p, i) => p.Contains("poor") ? -100f : -i).ToArray()));
    }

    [Fact]
    public async Task Names_and_meaning_are_put_together_and_the_same_entry_of_two_books_is_one()
    {
        var named = Entry("Stone Hum", slug: "stormlight-a");
        var twin = Entry("Stone Hum", slug: "stormlight-b");
        var meant = Entry("Wick", slug: "stormlight-a");
        Books(named, twin, meant);
        Meant(meant, named);
        _vectors.Closest.Add("gone.rule.blob");

        var hits = await Search().SearchAsync("what is a stone hum", null, null, _ct);

        hits.Select(h => h.Entry.Record.Name).Should().Equal("Stone Hum", "Wick");
        hits[0].AlsoIn.Should().Equal("stormlight-b book");
    }

    [Fact]
    public async Task A_rule_the_other_world_prints_differently_is_added_beside_unless_a_world_was_asked()
    {
        var own = Entry("Stone Hum", text: "One way.", slug: "stormlight-a");
        var other = Entry("Stone Hum", text: "Another way.", slug: "mistborn-a");
        Books(own, other);
        Meant(own);

        var both = await Search().SearchAsync("humming", null, null, _ct);
        var one = await Search().SearchAsync("humming", "rule", "Stormlight", _ct);

        both.Select(h => h.Entry.World).Should().Equal("Stormlight", "Mistborn");
        one.Select(h => h.Entry.World).Should().Equal("Stormlight");
        _vectors.Searches[^1].Should().Be(("rule", "Stormlight", 40));
    }

    [Fact]
    public async Task The_longest_name_in_the_question_stays_even_when_it_ranks_last()
    {
        var named = Entry("Grand Stone Hum", text: "poor", slug: "stormlight-a");
        CosmereEntry[] better = [.. Enumerable.Range(1, 8).Select(i => Entry($"Wick {i}", slug: "stormlight-a"))];
        Books([named, .. better]);
        Meant(better);
        Rank();

        var hits = await Search().SearchAsync("the grand stone hum", null, null, _ct);

        hits.Should().HaveCount(6);
        hits.Select(h => h.Entry.Record.Name).Should().Contain("Grand Stone Hum");
    }

    [Fact]
    public async Task A_long_entry_is_shown_by_the_part_that_fits_the_question()
    {
        var filler = string.Concat(Enumerable.Repeat("Other words here. ", 300));
        var entry = Entry("Wick", text: filler + "The zanzibar part. " + filler, slug: "stormlight-a");
        Books(entry);
        Meant(entry);
        _reranker.Enabled.Returns(true);
        _reranker.RerankAsync(Arg.Any<string>(), Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(call => Task.FromResult(
                call.ArgAt<IList<string>>(1).Select(p => p.Contains("zanzibar") ? 1f : 0f).ToArray()));

        var hit = (await Search().SearchAsync("zanzibar", null, null, _ct)).Single();

        hit.Shown.Should().Contain("zanzibar").And.Match(s => s.Length <= 2502);
    }

    [Fact]
    public async Task With_the_search_down_the_names_are_still_found()
    {
        Books(Entry("Stone Hum"), Entry("Wick"));
        _vectors.Down = true;

        var hits = await Search().SearchAsync("what is a stone hum", null, null, _ct);

        hits.Select(h => h.Entry.Record.Name).Should().Equal("Stone Hum");
    }

    private async Task<string> CallAsync(string tool, params (string Name, object? Value)[] arguments)
    {
        var function = new CosmereTools(Search(), _catalog).Create().Single(f => f.Name == tool);
        var result = await function.InvokeAsync(
            new AIFunctionArguments(arguments.ToDictionary(a => a.Name, a => a.Value)), _ct);
        return JsonSerializer.Serialize(result);
    }

    [Fact]
    public async Task An_entry_is_found_by_its_name_when_the_id_is_cut_or_wrong()
    {
        Books(Entry("Stone Hum", text: "Humming words."), Entry("Wick"));

        using var scope = new AssertionScope();
        foreach (var id in new[] { "stormlight-made.rule.stone-hum", "rule.stone-hum", "Stone Hum", "stone-hum-2" })
            (await CallAsync(CosmereTools.GetName, ("id", id))).Should().Contain("Humming words.", id);
        (await CallAsync(CosmereTools.GetName, ("id", "rule.zed"))).Should().Contain("not found").And.NotContain("Wick");
    }

    [Fact]
    public async Task A_list_counts_every_entry_once_and_says_what_it_does_not_know()
    {
        Books(
        [
            Entry("Hum", "talent", fields: """{"needs":{"skills":["Zed"]}}""", slug: "stormlight-a"),
            Entry("Hum", "talent", fields: """{"needs":{"skills":["Zed"]}}""", slug: "stormlight-b"),
            Entry("Wick", "talent", fields: """{"needs":{"skills":[]}}""", slug: "stormlight-a"),
            .. Enumerable.Range(1, 90).Select(i => Entry($"Blob {i}", slug: "stormlight-a")),
        ]);

        var skilled = await CallAsync(CosmereTools.ListName, ("kind", "talents"), ("field", "needs.skills"));
        var other = await CallAsync(CosmereTools.ListName, ("kind", "talent"), ("field", "needs"), ("value", "nothing"));
        var many = await CallAsync(CosmereTools.ListName, ("kind", "rule"));

        using var scope = new AssertionScope();
        skilled.Should().Contain("\"total\":1,").And.Contain("Hum").And.NotContain("Wick");
        other.Should().Contain("\"total\":0,");
        many.Should().Contain("\"total\":90,\"shown\":80,");
        (await CallAsync(CosmereTools.ListName, ("kind", "boats"))).Should().Contain("rule").And.Contain("talent");
        (await CallAsync(CosmereTools.ListName, ("kind", "talent"), ("field", "colour"))).Should().Contain("needs");
    }

    [Fact]
    public async Task A_Cosmere_turn_offers_only_the_Cosmere_lookups_and_cites_the_book_it_used()
    {
        Books(Entry("Stone Hum", page: 12));
        Meant(Entry("Stone Hum"));
        var web = AIFunctionFactory.Create(() => "", CosmereChatSystem.WebSearchName);
        var provider = Substitute.For<IMcpToolsProvider>();
        provider.GetToolsAsync(Arg.Any<CancellationToken>())
            .Returns([web, AIFunctionFactory.Create(() => "", "search_dnd")]);
        var system = new CosmereChatSystem(
            Substitute.For<IChatClient>(), new CosmereTools(Search(), _catalog), provider, _catalog);

        var plain = await system.PrepareAsync([new(ChatRole.User, "stone hum?")], 1, false, _ct);
        var withWeb = await system.PrepareAsync([new(ChatRole.User, "stone hum?")], 1, true, _ct);

        using var scope = new AssertionScope();
        string[] three = [CosmereTools.SearchName, CosmereTools.GetName, CosmereTools.ListName];
        system.TextMayBeTraced.Should().BeFalse();
        foreach (var tools in new[] { plain.Tools, plain.Offered, plain.Callable })
            tools.Select(t => t.Name).Should().Equal(three);
        withWeb.Offered.Select(t => t.Name).Should().Equal([.. three, CosmereChatSystem.WebSearchName]);
        plain.Lookups("stone hum?").Select(l => l.Name).Should().Equal(CosmereTools.SearchName);
        var found = await CallAsync(CosmereTools.SearchName, ("query", "stone hum?"));
        plain.Cite("The Stone Hum does it.", [new ToolCallTrace(CosmereTools.SearchName, "{}", found, null, false)])
            .Sources.Should().Equal(new ChatSource("stormlight-made", 12, "stormlight-made book"));
    }
}