using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Tests.Search;

using Microsoft.Extensions.AI;

using static DndMcpAICsharpFun.Tests.Cosmere.Search.CosmereShelf;

namespace DndMcpAICsharpFun.Tests.Cosmere.Search;

public sealed class CosmereAdventureTests
{
    private const string Handbook = "stormlight-handbook";
    private const string Plot = "made-plot";
    private const string Magazine = "chasmfiend-magazine-2";

    private readonly FakeCosmereVectors _vectors = new();
    private readonly FakeEmbeddings _embeddings = new();
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    private CosmereTools Tools(ICosmereCatalog catalog) => new(
        new CosmereSearch(
            catalog, _vectors, _embeddings,
            new RerankingService(Substitute.For<IReranker>(), Options.Create(new RerankerOptions())),
            NullLogger<CosmereSearch>.Instance),
        catalog);

    private async Task<string> CallAsync(CosmereTools tools, string tool, params (string Name, object? Value)[] arguments)
    {
        var function = tools.Create().Single(f => f.Name == tool);
        var given = new AIFunctionArguments(arguments.ToDictionary(a => a.Name, a => a.Value));
        return JsonSerializer.Serialize(await function.InvokeAsync(given, _ct));
    }

    private async Task FillAsync(ICosmereCatalog catalog, params string[] slugs)
    {
        var index = new CosmereIndex(catalog, _vectors, _embeddings);
        foreach (var slug in slugs) await index.FillAsync(slug, null, _ct);
    }

    [Fact]
    public async Task Only_an_admins_lookups_hold_anything_of_an_adventure()
    {
        using var shelf = new CosmereShelf("Stormlight Handbook", "Made Plot", "Chasmfiend Magazine 2");
        shelf.SetAdventure("Made Plot");
        await shelf.ReadAsync(Handbook, Made("Open Road", slug: Handbook));
        await shelf.ReadAsync(Plot, Made("Vorl Nack", "stat-block", "A secret one.", slug: Plot));
        var runsOn = Made("Long Ford", text: "Runs on.", page: 17, slug: Magazine)
            with
        { Marks = [new CosmereMark(17, [1, 2, 3, 4]), new CosmereMark(18, [1, 2, 3, 4])] };
        await shelf.ReadAsync(
            Magazine, Made("Tale Notes", page: 14, slug: Magazine),
            Made("Hidden Ford", text: "Behind.", page: 19, slug: Magazine), runsOn);
        _vectors.Closest.AddRange(
        [
            $"{Plot}.stat-block.vorl-nack", $"{Magazine}.rule.hidden-ford", $"{Magazine}.rule.long-ford",
            $"{Handbook}.rule.open-road",
        ]);
        var catalog = shelf.Catalog();
        await FillAsync(catalog, Handbook, Plot, Magazine);
        var tools = Tools(catalog);
        string[] secrets = ["Vorl Nack", "vorl-nack", "Made Plot", "Hidden Ford", "Long Ford", "stat-block", "A secret one.", "Behind.", "Runs on."];
        (string Tool, (string Name, object? Value)[] Arguments)[] calls =
        [
            (CosmereTools.SearchName, [("query", "who is vorl nack")]),
            (CosmereTools.SearchName, [("query", "something else")]),
            (CosmereTools.GetName, [("id", "Vorl Nack")]),
            (CosmereTools.GetName, [("id", $"{Plot}.stat-block.vorl-nack")]),
            (CosmereTools.GetName, [("id", "Hidden Ford")]),
            (CosmereTools.GetName, [("id", $"{Magazine}.rule.long-ford")]),
            (CosmereTools.ListName, [("kind", "stat-block")]),
            (CosmereTools.ListName, [("kind", "nothing")]),
            (CosmereTools.ListName, [("kind", "rule")]),
        ];

        using var rows = new AssertionScope();
        using (shelf.Session.RunAsUser(2))
        {
            foreach (var (tool, arguments) in calls)
            {
                var answer = await CallAsync(tools, tool, arguments);
                // What the caller typed may come back in a refusal; nothing else of a hidden entry may.
                foreach (var typed in arguments.Select(a => (string)a.Value!)) answer = answer.Replace(typed, "");
                answer.Should().NotContainAny(secrets, $"{tool} {string.Join(' ', arguments)}");
            }
            (await CallAsync(tools, CosmereTools.ListName, ("kind", "rule"))).Should().Contain("\"total\":2");
            _vectors.AskedSlugs.Should().NotContain(Plot);
            (await catalog.AllAsync(_ct)).Select(e => e.Record.Name).Should()
                .BeEquivalentTo(["Open Road", "Tale Notes"], "the chat links sources from this");
        }

        using (shelf.Session.RunAsUser(1, isAdmin: true))
        {
            (await CallAsync(tools, CosmereTools.SearchName, ("query", "something else")))
                .Should().Contain("A secret one.", "found by meaning").And.Contain("Behind.");
            (await CallAsync(tools, CosmereTools.GetName, ("id", $"{Plot}.stat-block.vorl-nack"))).Should().Contain("A secret one.");
            (await CallAsync(tools, CosmereTools.ListName, ("kind", "stat-block"))).Should().Contain("Vorl Nack");
            (await CallAsync(tools, CosmereTools.ListName, ("kind", "rule"))).Should().Contain("\"total\":4");
        }

        // Added again with the other answer, with the same files.
        shelf.SetAdventure("Made Plot", false);
        using (shelf.Session.RunAsUser(2))
            (await catalog.AllAsync(_ct)).Select(e => e.Slug).Should().Contain(Plot);
    }

    [Fact]
    public async Task Hidden_entries_take_none_of_a_players_places_and_the_vectors_are_not_asked_for_nothing()
    {
        using var shelf = new CosmereShelf("Stormlight Handbook", "Made Plot", "Chasmfiend Magazine 2");
        shelf.SetAdventure("Made Plot");
        await shelf.ReadAsync(Handbook, Made("Open Road", slug: Handbook));
        CosmereRecord[] hidden = [.. Enumerable.Range(1, 60).Select(i => Made($"Blob {i}", slug: Plot))];
        await shelf.ReadAsync(Plot, hidden);
        // The magazine is everyone's, its adventure's pages are not.
        CosmereRecord[] pages = [.. Enumerable.Range(1, 60).Select(i => Made($"Zed {i}", page: 19, slug: Magazine))];
        await shelf.ReadAsync(Magazine, [Made("Tale Notes", page: 14, slug: Magazine), .. pages]);
        _vectors.Closest.AddRange([.. hidden.Select(r => r.Id), .. pages.Select(r => r.Id), $"{Handbook}.rule.open-road"]);
        var catalog = shelf.Catalog();
        await FillAsync(catalog, Handbook, Plot, Magazine);
        var tools = Tools(catalog);
        _embeddings.Texts.Clear();

        using var rows = new AssertionScope();
        using var player = shelf.Session.RunAsUser(2);
        (await CallAsync(tools, CosmereTools.SearchName, ("query", "something else"))).Should().Contain("Open Road");

        shelf.Remove("Stormlight Handbook");
        shelf.Remove("Chasmfiend Magazine 2");
        _vectors.Searches.Clear();
        _embeddings.Texts.Clear();
        (await CallAsync(tools, CosmereTools.SearchName, ("query", "something else"))).Should().Contain("Nothing was found");
        _vectors.Searches.Should().BeEmpty();
        _embeddings.Texts.Should().BeEmpty();
    }

    // An adventure repeats opponents and gear of the main books; its own rules texts share only their headings.
    [Fact]
    public void An_adventure_gives_only_what_the_main_books_of_its_world_lack()
    {
        static CosmereEntry Of(string slug, string name, string kind, bool adventure = false) =>
            Entry(name, kind, slug: slug) with { IsAdventure = adventure };
        CosmereEntry[] all =
        [
            Of(Handbook, "Stick", "weapon"), Of(Handbook, "Aftermath", "rule"), Of(Handbook, "Prices", "table"),
            Of("stormlight-world-guide", "Beast", "stat-block"), Of("mistborn-handbook", "Coin", "weapon"),
            Of("stormlight-plot", "Stick", "weapon", true), Of("stormlight-plot", "Beast", "stat-block", true),
            Of("stormlight-plot", "Aftermath", "rule", true), Of("stormlight-plot", "Prices", "table", true),
            Of("stormlight-plot", "Coin", "weapon", true), Of("stormlight-plot", "Beast", "weapon", true),
            // No adventure: a book that repeats the handbook stays.
            Of("stormlight-other", "Stick", "weapon"),
        ];

        var kept = CosmereCatalog.Searchable(all).Where(e => e.Slug == "stormlight-plot")
            .Select(e => $"{e.Record.Kind} {e.Record.Name}");

        using var rows = new AssertionScope();
        kept.Should().BeEquivalentTo("rule Aftermath", "table Prices", "weapon Coin", "weapon Beast");
        CosmereCatalog.Searchable(all).Should().Contain(e => e.Slug == "stormlight-other");
    }
}