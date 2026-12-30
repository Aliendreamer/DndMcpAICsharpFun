using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Chat.Systems;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Search;
using DndMcpAICsharpFun.Tests.Search;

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

    private readonly FakeEmbeddings _embeddings = new();

    private CosmereSearch Search(ICosmereCatalog? catalog = null) => new(
        catalog ?? _catalog, _vectors, _embeddings,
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
        // The page lists differ between books and one book calls the price something else: still one rule.
        var named = Entry("Stone Hum", slug: "stormlight-a", fields: """{"price":"2","pages":["4"],"asides":["a"]}""");
        var twin = Entry("Stone Hum", slug: "stormlight-b", fields: """{"purchasePrice":"2","pages":["9"],"see":"Hum"}""");
        var meant = Entry("Wick", slug: "stormlight-a");
        Books(named, twin, meant);
        Meant(meant, named);
        _vectors.Closest.Add("gone.rule.blob");

        var hits = await Search().SearchAsync("what is a stone hum", null, null, "", _ct);
        // A wrong kind doesn't hide the entry the question names.
        _vectors.Closest.Clear();
        var guessed = await Search().SearchAsync("what is a stone hum", "action", null, "", _ct);

        hits.Select(h => h.Entry.Record.Name).Should().Equal("Stone Hum", "Wick");
        hits[0].AlsoIn.Should().Equal("stormlight-b book");
        guessed.Select(h => h.Entry.Record.Name).Should().Equal("Stone Hum");
    }

    [Fact]
    public async Task A_failing_reranker_keeps_the_order_and_never_runs_on_the_pages_thread()
    {
        CosmereEntry[] entries = [Entry("Wick"), Entry("Blob")];
        Books(entries);
        Meant(entries);
        var page = new SynchronizationContext();
        SynchronizationContext? ranOn = page;
        _reranker.Enabled.Returns(true);
        _reranker.RerankAsync(Arg.Any<string>(), Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns<Task<float[]>>(_ =>
            {
                ranOn = SynchronizationContext.Current;
                throw new InvalidOperationException("broken");
            });
        var search = Search();
        var before = SynchronizationContext.Current;
        Task<IReadOnlyList<CosmereHit>> asked;
        SynchronizationContext.SetSynchronizationContext(page);
        try { asked = search.SearchAsync("humming", null, null, "", _ct); }
        finally { SynchronizationContext.SetSynchronizationContext(before); }

        (await asked).Select(h => h.Entry.Record.Name).Should().Equal("Wick", "Blob");
        ranOn.Should().NotBeSameAs(page);
    }

    // The model's context is small: each of the three answers stays under one limit and says what it left out.
    [Fact]
    public async Task No_answer_is_longer_than_the_limit_and_what_is_left_out_is_said()
    {
        static string Long(int length) => string.Concat(Enumerable.Repeat("word ", length / 5));
        CosmereEntry[] listed =
        [
            .. Enumerable.Range(1, 90).Select(i => Entry(
                $"Blob {i}", "talent", fields: $$"""{"effect":"{{Long(600)}}zanzibar {{Long(600)}}"}""")),
        ];
        CosmereEntry[] shared =
        [
            .. Enumerable.Range(1, 12).Select(i => Entry("Hum", text: $"{i} {Long(3000)}", slug: $"stormlight-{i}")),
        ];
        var named = Entry("Grand Stone Hum", text: "poor " + Long(3000));
        CosmereEntry[] better = [.. Enumerable.Range(1, 8).Select(i => Entry($"Wick {i}", text: Long(3000)))];
        Books([.. listed, .. shared, named, .. better]);
        Meant(better);
        Rank();

        var list = await CallAsync(CosmereTools.ListName, ("kind", "talent"), ("field", "effect"), ("value", "zanzibar"));
        var got = await CallAsync(CosmereTools.GetName, ("id", "Hum"));
        var searched = await CallAsync(CosmereTools.SearchName, ("query", "the grand stone hum"));

        using var scope = new AssertionScope();
        var lines = JsonDocument.Parse(list).RootElement;
        TextIn(lines.GetProperty("entries")).Should().BeLessThanOrEqualTo(14000);
        lines.GetProperty("shown").GetInt32().Should().BeInRange(20, 79);
        lines.GetProperty("note").GetString().Should().Contain($"{90 - lines.GetProperty("shown").GetInt32()} more");
        foreach (var line in lines.GetProperty("entries").EnumerateArray())
            line.GetProperty("field").GetString().Should().Contain("zanzibar").And.Contain("…")
                .And.Match(f => f.Length <= 200);

        var all = JsonDocument.Parse(got).RootElement;
        TextIn(all).Should().BeLessThanOrEqualTo(14000);
        var items = all.EnumerateArray().Where(e => e.TryGetProperty("id", out _)).ToList();
        items.Should().HaveCount(12);
        items.Count(e => e.TryGetProperty("text", out _)).Should().BeInRange(1, 11);

        TextIn(JsonDocument.Parse(searched).RootElement).Should().BeLessThanOrEqualTo(14000);
        searched.Should().Contain("Grand Stone Hum").And.Contain("more");
    }

    private static int TextIn(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString()!.Length,
        JsonValueKind.Array => value.EnumerateArray().Sum(TextIn),
        JsonValueKind.Object => value.EnumerateObject().Sum(p => TextIn(p.Value)),
        _ => 0,
    };

    [Fact]
    public async Task A_rule_the_other_world_prints_differently_is_added_beside_unless_a_world_was_asked()
    {
        var own = Entry("Stone Hum", text: "One way.", slug: "stormlight-a");
        var other = Entry("Stone Hum", text: "Another way.", slug: "mistborn-a");
        Books(own, other);
        Meant(own);

        var both = await Search().SearchAsync("humming", null, null, "", _ct);
        var one = await Search().SearchAsync("humming", "rule", "Stormlight", "", _ct);

        both.Select(h => h.Entry.World).Should().Equal("Stormlight", "Mistborn");
        one.Select(h => h.Entry.World).Should().Equal("Stormlight");
        // Half of the search follows the guess, half does not.
        _vectors.Searches.Should().Equal((null, null, 40), ("rule", "Stormlight", 20), (null, null, 20));
    }

    // The model guesses the kind and the world; a wrong guess must not hide the entry that fits.
    [Fact]
    public async Task A_guessed_kind_and_world_prefer_and_never_hide()
    {
        CosmereEntry[] guessed =
            // Every second one is of a book of both worlds, which fits either.
            [.. Enumerable.Range(1, 6).Select(i => Entry($"Wick {i}", "talent", "poor", slug: i % 2 == 0 ? "some-a" : "stormlight-a"))];
        CosmereEntry[] others = [.. Enumerable.Range(1, 6).Select(i => Entry($"Blob {i}", slug: "mistborn-a"))];
        Books([.. guessed, .. others]);
        Meant([.. guessed, .. others]);
        Rank();

        var hits = await Search().SearchAsync("humming", "talent", "Stormlight", "", _ct);

        hits.Select(h => h.Entry.Record.Name).Should().Equal("Blob 1", "Blob 2", "Blob 3", "Wick 1", "Wick 2", "Wick 3");
    }

    [Fact]
    public async Task A_call_the_model_got_wrong_still_finds_the_entry()
    {
        Books(
            Entry("Zed", "stat-block", "Zed words.", """{"tier":"2"}"""),
            Entry("Stone Hum", "weapon", "Humming words.", """{"damage":"1d4"}"""));

        using var scope = new AssertionScope();
        foreach (var (tool, arguments, found) in new (string, (string, object?)[], string)[]
                 {
                     (CosmereTools.SearchName, [("query", "stone hum"), ("kind", "creature")], "Humming words."),
                     (CosmereTools.SearchName, [("query", "stone hum"), ("world", "Sel")], "Humming words."),
                     (CosmereTools.SearchName, [("kind", "weapon")], "Humming words."),
                     (CosmereTools.ListName, [("kind", "stat-block"), ("field", "name"), ("value", "zed")], "Zed words."),
                     (CosmereTools.ListName, [("kind", "weapon"), ("field", "damage"), ("value", "stone hum")], "Humming words."),
                     (CosmereTools.ListName, [("kind", "creature")], "Humming words."),
                 })
            (await CallAsync(tool, arguments)).Should().Contain(found, $"{tool} {string.Join(' ', arguments)}");
    }

    [Fact]
    public async Task The_longest_name_in_the_question_stays_even_when_it_ranks_last()
    {
        var named = Entry("Grand Stone Hum", text: "poor", slug: "stormlight-a");
        CosmereEntry[] better = [.. Enumerable.Range(1, 8).Select(i => Entry($"Wick {i}", slug: "stormlight-a"))];
        Books([named, .. better]);
        Meant(better);
        Rank();

        var hits = await Search().SearchAsync("the grand stone hum", null, null, "", _ct);

        hits.Should().HaveCount(6);
        hits.Select(h => h.Entry.Record.Name).Should().Contain("Grand Stone Hum");
    }

    private static CosmereEntry Plot(string name, string kind = "rule", string text = "Made up words.") =>
        Entry(name, kind, text, slug: "stormlight-plot") with { IsAdventure = true };

    private static IEnumerable<string> Names(IEnumerable<CosmereHit> hits) => hits.Select(h => h.Entry.Record.Name);

    // An admin asks about the main books with every adventure in the search: a player's answer may not become a worse one.
    [Fact]
    public async Task Adventures_push_no_main_entry_out_unless_one_is_asked_for()
    {
        CosmereEntry[] main = [.. Enumerable.Range(1, 45).Select(i => Entry($"Wick {i}", text: "poor"))];
        CosmereEntry[] plot = [.. Enumerable.Range(1, 60).Select(i => Plot($"Blob {i}"))];
        Books([.. plot, .. main]);
        Meant([.. plot, .. main]);
        _vectors.Adventures.UnionWith(plot.Select(e => e.Record.Id));
        Rank();
        string[] six = ["Wick 1", "Wick 2", "Wick 3", "Wick 4", "Wick 5", "Wick 6"];

        using var rows = new AssertionScope();
        Names(await Search().SearchAsync("humming", null, null, "Who hums?", _ct)).Should().Equal([.. six, "Blob 1", "Blob 2"]);
        foreach (var (words, asked) in new[]
                 {
                     ("humming in the Stormlight Plot Book", ""),
                     ("humming", "Who hums in the Stormlight Plot Book?"),
                     ("blob 1 humming", ""),
                 })
            Names(await Search().SearchAsync(words, null, null, asked, _ct)).Should()
                .Equal(["Blob 1", "Blob 2", "Blob 3", "Blob 4", "Blob 5", "Blob 6"], words + asked);
    }

    [Fact]
    public async Task Whoever_a_search_names_comes_with_the_whole_stat_block()
    {
        var values = Entry("Vorl", "stat-block", string.Concat(Enumerable.Repeat("A poor bite. ", 330)).Trim());
        CosmereEntry[] better = [.. Enumerable.Range(1, 8).Select(i => Entry($"Wick {i}"))];
        Books([Entry("Vorl", text: "poor"), values, .. better]);
        Meant(better);
        Rank();

        var hits = await Search().SearchAsync("Vorl", null, null, "", _ct);

        hits.Should().HaveCount(7, "it takes no one's place");
        hits.Should().ContainSingle(h => h.Entry == values).Which.Shown.Should().Be(values.Text);
    }

    [Theory]
    [InlineData("hero")]
    [InlineData("summary")]
    public async Task A_named_hero_or_summary_is_shown_whole(string kind)
    {
        var named = Entry("Vorl", kind, string.Concat(Enumerable.Repeat("A poor day. ", 330)).Trim());
        var other = Entry("Wick 1", kind, string.Concat(Enumerable.Repeat("A better day. ", 330)).Trim());
        Books(named, other);
        Meant(other);
        Rank();

        var hits = await Search().SearchAsync("Vorl", null, null, "", _ct);

        hits.Should().ContainSingle(h => h.Entry == named).Which.Shown.Should().Be(named.Text);
        hits.Should().ContainSingle(h => h.Entry == other).Which.Shown.Length.Should().BeLessThan(other.Text.Length);
    }

    [Fact]
    public async Task A_named_hero_comes_along_when_a_longer_name_is_said_too()
    {
        var hero = Entry("Vorl", "hero", string.Concat(Enumerable.Repeat("A poor day. ", 330)).Trim());
        CosmereEntry[] better = [.. Enumerable.Range(1, 8).Select(i => Entry($"Wick {i}"))];
        Books([Entry("Grand Hum"), hero, .. better]);
        Meant(better);
        Rank();

        var hits = await Search().SearchAsync("Which Grand Hum does Vorl have?", null, null, "", _ct);

        hits.Should().HaveCount(7, "it takes no one's place");
        hits[0].Entry.Record.Name.Should().Be("Grand Hum");
        hits[1].Should().Match<CosmereHit>(h => h.Entry == hero && h.Shown == hero.Text);
    }

    [Fact]
    public async Task A_named_section_comes_with_the_parts_right_under_it()
    {
        static CosmereEntry Under(CosmereEntry entry, params string[] place) =>
            entry with { Record = entry.Record with { Place = place } };
        CosmereEntry[] better = [.. Enumerable.Range(1, 8).Select(i => Entry($"Wick {i}"))];
        Books(
        [
            Entry("Grand Stone Hum", text: "poor"),
            Under(Entry("Deeper", text: "poor"), "Chapter", "Grand Stone Hum", "Ending"),
            Under(Entry("Elsewhere", text: "poor", slug: "stormlight-b"), "Chapter", "Grand Stone Hum"),
            .. new[] { "Start", "Ending", "Later" }.Select(n => Under(Entry(n, text: "poor"), "Chapter", "Grand Stone Hum")),
            .. better,
        ]);
        Meant(better);
        Rank();

        var hits = await Search().SearchAsync("the grand stone hum", null, null, "", _ct);

        Names(hits).Should().Equal(
            "Grand Stone Hum", "Start", "Ending", "Wick 1", "Wick 2", "Wick 3", "Wick 4", "Wick 5");
    }

    // The model shortens a question to a name or two, and drops what is wanted of it.
    [Fact]
    public async Task What_the_player_asked_is_always_searched_with_the_models_words()
    {
        const string Asked = "How many tents are there?";
        Books(Entry("Wick", text: "The zanzibar part."), Entry("Blob", text: "Ropes and tents."));
        Meant(Entry("Wick"), Entry("Blob"));
        _reranker.Enabled.Returns(true);
        _reranker.RerankAsync(Arg.Any<string>(), Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(call => Task.FromResult(call.ArgAt<IList<string>>(1)
                .Select(p => call.ArgAt<string>(0).Contains("tents") && p.Contains("tents") ? 1f : 0f).ToArray()));

        var hits = await Search().SearchAsync("camp", null, null, Asked, _ct);
        await Search().SearchAsync(Asked, null, null, Asked, _ct);
        // A pasted page would leave the reranker no room for an entry.
        await Search().SearchAsync("camp", null, null, string.Concat(Enumerable.Repeat("tents ", 1000)), _ct);

        using var rows = new AssertionScope();
        Names(hits).Should().Equal("Blob", "Wick");
        _embeddings.Texts[0].Should().Contain("camp").And.Contain("tents");
        _embeddings.Texts[1].Should().Be(Asked);
        _embeddings.Texts[2].Should().Contain("camp").And.Match(t => t.Length < 500);
    }

    // A one-word name can be any word; that both the model and the player say it makes it the name.
    [Fact]
    public async Task A_one_word_name_that_both_say_stays_and_stands_first()
    {
        CosmereEntry[] better = [.. Enumerable.Range(1, 8).Select(i => Entry($"Wick {i}"))];
        Books([Entry("Vorl", "talent", "poor"), Entry("Zed", "talent", "poor"), .. better]);
        Meant(better);
        Rank();

        var named = await Search().SearchAsync("Vorl zed talent", null, null, "What does the Vorl talent give?", _ct);
        var onlyTheModel = await Search().SearchAsync("Vorl talent", null, null, "What does it give?", _ct);

        using var rows = new AssertionScope();
        Names(named).Should().Equal("Vorl", "Wick 1", "Wick 2", "Wick 3", "Wick 4", "Wick 5");
        Names(onlyTheModel).Should().NotContain("Vorl");
    }

    // Two books have a chapter that is called what an adventure is called.
    [Fact]
    public async Task The_title_of_an_adventure_names_no_section_of_another_book()
    {
        CosmereEntry[] better = [.. Enumerable.Range(1, 8).Select(i => Entry($"Wick {i}"))];
        Books([Entry("Stormlight Plot Book", text: "poor"), Entry("Plot Book", text: "poor"), Plot("Night Hum", text: "poor"), .. better]);
        Meant(better);
        Rank();

        var hits = await Search().SearchAsync("night hum in the Stormlight Plot Book", null, null, "", _ct);
        var title = await Search().SearchAsync("the Stormlight Plot Book", null, null, "", _ct);

        using var rows = new AssertionScope();
        Names(hits).Should().StartWith("Night Hum").And.NotContain(["Stormlight Plot Book", "Plot Book"]);
        Names(title).Should().Contain("Stormlight Plot Book", "nothing else was asked for");
    }

    [Fact]
    public async Task An_adventures_opening_section_that_is_called_like_it_gives_way_to_what_is_asked()
    {
        const string Opening = "Stormlight Plot Book: Long Way";
        var opening = Plot(Opening, text: "poor");
        Books([opening with { Record = opening.Record with { Place = [] } }, Plot("Night Hum", text: "poor"), Plot("Wick")]);
        Meant(Plot("Wick"));
        Rank();

        var hits = await Search().SearchAsync("Stormlight Plot Book long way night hum", null, null, "", _ct);
        var title = await Search().SearchAsync("the Stormlight Plot Book: Long Way", null, null, "", _ct);

        using var rows = new AssertionScope();
        Names(hits).Should().StartWith("Night Hum").And.NotContain(Opening);
        Names(title).Should().StartWith(Opening, "nothing else was asked for");
    }

    [Fact]
    public async Task A_named_table_comes_with_the_section_it_stands_in()
    {
        static CosmereEntry Under(CosmereEntry entry, params string[] place) =>
            entry with { Record = entry.Record with { Place = place } };
        CosmereEntry[] better = [.. Enumerable.Range(1, 8).Select(i => Entry($"Wick {i}"))];
        Books(
        [
            Under(Entry("Hum Prices", "table", "poor"), "Chapter", "Camp"),
            Under(Entry("Camp", text: "poor", slug: "stormlight-b"), "Chapter"),
            Under(Entry("Camp", text: "poor roll twice"), "Chapter"),
            .. better,
        ]);
        Meant(better);
        Rank();

        var hits = await Search().SearchAsync("the hum prices", null, null, "", _ct);

        Names(hits).Should().Equal("Hum Prices", "Camp", "Wick 1", "Wick 2", "Wick 3", "Wick 4", "Wick 5");
        hits[1].Shown.Should().Contain("roll twice");
    }


    [Fact]
    public async Task A_group_without_an_entry_of_its_own_comes_with_its_members()
    {
        var plan = Entry("Night Plan", text: "The Tin Pair waits.");
        CosmereEntry[] others = [.. Enumerable.Range(1, 8).Select(i => Entry($"Blob {i}"))];
        var ada = Entry("Ada Wick", text: "Ada Wick (she/her) is one of the Tin Pair, and rich.");
        var again = Entry("Ada Wick", "culture", text: "Ada is a member of the Tin Pair.");
        var bo = Entry("Bo Zed", text: "He is old. A smith, Bo is a sly member of\nthe Tin Pair.");
        // Another one's membership, and one said of nobody.
        var told = Entry("Cara Hum", text: "Cara is tall. She once met one of the Tin Pair.");
        var powers = Entry("Loose Powers", text: "It takes the powers of one of the Tin Pair.");
        // This group has its own entry, which says who is in it.
        var league = Entry("Red League", text: "Who is in it.");
        var dov = Entry("Dov Nim", text: "Dov is a member of the Red League.");
        Books([plan, ada, again, bo, told, powers, league, dov, .. others]);
        Meant([plan, .. others]);

        var pair = await Search().SearchAsync("Tin Pair", "talent", null, "Who are the two of the Tin Pair?", _ct);
        var known = await Search().SearchAsync("Red League", null, null, "", _ct);

        using var scope = new AssertionScope();
        Names(pair).Should().Equal(
            "Night Plan", "Ada Wick", "Bo Zed", "Blob 1", "Blob 2", "Blob 3", "Blob 4", "Blob 5");
        Names(known).Should().StartWith("Red League").And.NotContain("Dov Nim");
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

        var hit = (await Search().SearchAsync("zanzibar", null, null, "", _ct)).Single();

        hit.Shown.Should().Contain("zanzibar").And.Match(s => s.Length <= 2502);
    }

    [Fact]
    public async Task With_the_search_down_the_names_are_still_found()
    {
        Books(Entry("Stone Hum"), Entry("Wick"));
        _vectors.Down = true;

        var hits = await Search().SearchAsync("what is a stone hum", null, null, "", _ct);

        hits.Select(h => h.Entry.Record.Name).Should().Equal("Stone Hum");
    }

    private async Task<string> CallAsync(string tool, params (string Name, object? Value)[] arguments)
    {
        var function = new CosmereTools(Search(), _catalog).Create("What about the stone hum?").Single(f => f.Name == tool);
        var result = await function.InvokeAsync(
            new AIFunctionArguments(arguments.ToDictionary(a => a.Name, a => a.Value)), _ct);
        return JsonSerializer.Serialize(result);
    }

    // The full book may come, change or go after the short one was put into the search: nothing is filled anew for it.
    [Theory]
    [InlineData("stormlight-starter-rules", "Stormlight Starter Rules")]
    [InlineData("gm-rules-overview", "GM Rules Overview")]
    public async Task A_short_book_gives_only_what_its_full_one_lacks(string Short, string title)
    {
        const string Full = "stormlight-handbook";
        using var shelf = new CosmereShelf(title, "Stormlight Handbook");
        var catalog = shelf.Catalog();
        var index = new CosmereIndex(catalog, _vectors, new FakeEmbeddings());
        var tools = new CosmereTools(Search(catalog), catalog).Create();
        await shelf.ReadAsync(Short,
            Made("Blob", text: "Short blob.", slug: Short),
            Made("Zed", "term", "Short zed.", slug: Short),
            Made("Line", text: "Short line.", slug: Short),
            Made("Wick", text: "Short wick.", slug: Short));
        (await index.FillAsync(Short, null, _ct)).Should().Be(new CosmereFill(4, 4, 0));
        _vectors.Closest.AddRange([$"{Short}.rule.blob", $"{Full}.rule.blob"]);

        // The same kind and name, whatever the case. Another kind, or a line that only says where to look, hides nothing.
        await shelf.ReadAsync(Full,
            Made("BLOB", text: "Full blob.", slug: Full),
            Made("Zed", text: "Full zed.", slug: Full),
            Made("Line", text: "", fields: """{"pages":["4"]}""", slug: Full));

        async Task<string> Asked(string tool, params (string Name, object? Value)[] arguments) =>
            JsonSerializer.Serialize(await tools.Single(f => f.Name == tool).InvokeAsync(
                new AIFunctionArguments(arguments.ToDictionary(a => a.Name, a => a.Value)), _ct));

        async Task<IEnumerable<string>> FoundAsync() =>
            (await Search(catalog).SearchAsync("what is a blob?", null, null, "", _ct)).Select(h => h.Entry.Text.Split('\n')[^1]);

        using (new AssertionScope())
        {
            (await FoundAsync()).Should().Equal("Full blob.");
            (await Asked(CosmereTools.GetName, ("id", $"{Short}.rule.blob"))).Should().Contain("Full blob.")
                .And.NotContain("Short blob.");
            (await Asked(CosmereTools.ListName, ("kind", "rule"))).Should().Contain("\"total\":4,");
            (await index.FillAsync(Short, null, _ct)).Should().Be(new CosmereFill(3, 0, 1));
        }

        // The full book gone: the short one answers by name at once, by meaning after it is put into the search again.
        shelf.Remove("Stormlight Handbook");
        (await FoundAsync()).Should().Equal("Short blob.");
        (await index.FillAsync(Short, null, _ct)).Should().Be(new CosmereFill(4, 1, 0));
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
            // A line of an index says only where to look.
            Entry("Zed Line", text: "", fields: """{"pages":["4"]}""", slug: "stormlight-a"),
            Entry("Both Blob", "term", slug: "some-a"),
        ]);

        var skilled = await CallAsync(CosmereTools.ListName, ("kind", "talents"), ("field", "needs.skills"));
        var other = await CallAsync(CosmereTools.ListName, ("kind", "talent"), ("field", "needs"), ("value", "nothing"));
        var many = await CallAsync(CosmereTools.ListName, ("kind", "rule"));

        using var scope = new AssertionScope();
        skilled.Should().Contain("\"total\":1,").And.Contain("Hum").And.NotContain("Wick");
        // Nothing holds the value: the few values the field has are named.
        other.Should().Contain("\"total\":0,").And.Contain("Zed");
        many.Should().Contain("\"total\":90,\"shown\":80,");
        // An entry of a book of both worlds is in either world's list.
        (await CallAsync(CosmereTools.ListName, ("kind", "term"), ("world", "Mistborn"))).Should().Contain("Both Blob");
        (await CallAsync(CosmereTools.GetName, ("id", "Zed Line"))).Should().Contain("not found");
        (await CallAsync(CosmereTools.ListName, ("kind", "boats"))).Should().Contain("rule").And.Contain("talent");
        (await CallAsync(CosmereTools.ListName, ("kind", "talent"), ("field", "colour"))).Should().Contain("needs");
    }

    [Fact]
    public async Task A_Cosmere_turn_offers_only_the_Cosmere_lookups_and_links_the_printed_page()
    {
        // A records file with its own page offset (4): the record's page is the PDF's, the link's the printed one.
        using var shelf = new CosmereShelf("Stormlight Made");
        await shelf.ReadAsync("stormlight-made", Made("Stone Hum", page: 12, slug: "stormlight-made"));
        var catalog = shelf.Catalog();
        Meant(Entry("Stone Hum"));
        var web = new SearXNGClient(
            new HttpClient(new FakeMessageHandler(
                """{"results":[{"title":"Made up page","url":"https://coppermind.net/x","content":"c"}]}"""))
            { BaseAddress = new Uri("http://searxng:8080") },
            Options.Create(new SearXNGOptions()), NullLogger<SearXNGClient>.Instance);
        var system = new CosmereChatSystem(
            Substitute.For<IChatClient>(), new CosmereTools(Search(catalog), catalog), web, catalog);

        var plain = await system.PrepareAsync([new(ChatRole.User, "stone hum?")], 1, false, _ct);
        var withWeb = await system.PrepareAsync([new(ChatRole.User, "stone hum?")], 1, true, _ct);

        using var scope = new AssertionScope();
        string[] three = [CosmereTools.SearchName, CosmereTools.GetName, CosmereTools.ListName];
        system.TextMayBeTraced.Should().BeFalse();
        foreach (var tools in new[] { plain.Tools, plain.Offered, plain.Callable })
            tools.Select(t => t.Name).Should().Equal(three);
        withWeb.Offered.Select(t => t.Name).Should().Equal([.. three, CosmereChatSystem.WebSearchName]);
        var fromWeb = await withWeb.Offered.OfType<AIFunction>().Single(t => t.Name == CosmereChatSystem.WebSearchName)
            .InvokeAsync(new AIFunctionArguments { ["query"] = "hum" }, _ct);
        JsonSerializer.Serialize(fromWeb).Should().Contain("Made up page");
        plain.Lookups("stone hum?").Select(l => l.Name).Should().Equal(CosmereTools.SearchName);
        foreach (var (tool, arguments) in new (string, (string, object?)[])[]
                 {
                     (CosmereTools.SearchName, [("query", "stone hum?")]),
                     (CosmereTools.ListName, [("kind", "rule")]),
                 })
        {
            var function = new CosmereTools(Search(catalog), catalog).Create().Single(f => f.Name == tool);
            var found = JsonSerializer.Serialize(await function.InvokeAsync(
                new AIFunctionArguments(arguments.ToDictionary(a => a.Item1, a => a.Item2)), _ct));
            plain.Cite("The Stone Hum does it.", [new ToolCallTrace(tool, "{}", found, null, false)])
                .Sources.Should().Equal([new ChatSource("stormlight-made", 8, "Stormlight Made")], tool);
        }
    }
}