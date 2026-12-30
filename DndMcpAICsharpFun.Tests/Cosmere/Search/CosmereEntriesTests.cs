using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Search;

using static DndMcpAICsharpFun.Tests.Cosmere.Search.CosmereShelf;

namespace DndMcpAICsharpFun.Tests.Cosmere.Search;

public sealed class CosmereEntriesTests
{
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    [Fact]
    public void A_line_that_only_says_where_to_look_is_not_searched()
    {
        using var scope = new AssertionScope();
        CosmereText.IsSearchable(Made("Blob", "term", "", """{"pages":["4"]}""")).Should().BeFalse();
        CosmereText.IsSearchable(Made("Blob", "term", " ", """{"see":"Other"}""")).Should().BeFalse();
        CosmereText.IsSearchable(Made("Blob", "term", "", """{"note":"a word"}""")).Should().BeTrue();
        CosmereText.IsSearchable(Made("Blob", "rule", "Words.")).Should().BeTrue();
    }

    [Fact]
    public void No_field_is_left_out_of_the_text_whatever_its_shape()
    {
        var text = CosmereText.Of(Made("Blob", "table", "Words of it.", """
            {"purchasePrice":"2 mk","rows":[["a","b"],["c","d"]],"needs":{"skills":[{"rank":2,"skill":"Hum"}],"other":[]},
             "odd":["one",{"two":3}]}
            """));

        using var scope = new AssertionScope();
        foreach (var part in new[]
                 {
                     "Blob", "table", "Chapter", "Purchase price: 2 mk", "a | b", "c | d", "Rank: 2; Skill: Hum",
                     "Other: none", """Odd: ["one",{"two":3}]""", "Words of it.",
                 })
            text.Should().Contain(part);
    }

    [Fact]
    public void A_question_names_entries_by_their_whole_names()
    {
        CosmereEntry[] entries =
            [Entry("Stone"), Entry("Stone Hum"), Entry("Grand Stone Hum"), Entry("Blob"), Entry("Zed Wick")];
        var rows = new (string Question, string[] Found)[]
        {
            ("how does the grand stone hum work?", ["Grand Stone Hum"]),
            ("Is a ZED-WICK, or a stone hum, better", ["Stone Hum", "Zed Wick"]),
            ("zed wicks and blobs are here", ["Zed Wick"]),
            ("what is a blob?", ["Blob"]),
            ("tell me about blobs", ["Blob"]),
            ("I hit the blob with my stick", []),
            ("Blob hits me hard today", []),
            ("I hit the Blob with my stick", ["Blob"]),
            ("do I take the Blob or the zed wick", ["Zed Wick", "Blob"]),
            ("hum of the stone", []),
        };

        using var scope = new AssertionScope();
        foreach (var (question, found) in rows)
            CosmereNames.Find(question, entries, 12).Select(e => e.Record.Name).Should().Equal(found, question);
    }

    [Fact]
    public void Doing_it_names_it_too_but_never_a_one_word_name_nor_beside_the_exact_one()
    {
        CosmereEntry[] entries =
            [Entry("Fold Wick"), Entry("Carry Hum"), Entry("Carrying Hum"), Entry("Grom"), Entry("Ring Blob"), Entry("R Blob")];
        var rows = new (string Question, string[] Found)[]
        {
            ("what does folding wick give me", ["Fold Wick"]),
            ("what does carrying hum give me", ["Carrying Hum"]),
            ("what does carry hum give me", ["Carry Hum"]),
            ("what is a groming?", []),
            ("where is the ring blob", ["Ring Blob"]),
        };

        using var scope = new AssertionScope();
        foreach (var (question, found) in rows)
            CosmereNames.Find(question, entries, 12).Select(e => e.Record.Name).Should().Equal(found, question);
    }

    [Fact]
    public async Task An_unreadable_book_is_read_again_only_after_it_is_written()
    {
        using var shelf = new CosmereShelf("Some World");
        var log = new CountingLogger<CosmereCatalog>();
        var catalog = shelf.Catalog(log);
        var path = DndMcpAICsharpFun.Features.Ingestion.Programmatic.CosmereReading.RecordsPath(shelf.Folder, "some-world");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "not json");

        await catalog.AllAsync(_ct);
        await catalog.AllAsync(_ct);
        log.Count.Should().Be(1);

        await shelf.ReadAsync("some-world", Made("Blob"));
        File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddMinutes(1));
        (await catalog.AllAsync(_ct)).Select(e => e.Record.Name).Should().Equal("Blob");
    }

    [Fact]
    public async Task A_book_the_database_failed_on_is_read_again_at_the_next_question()
    {
        using var shelf = new CosmereShelf("Some World");
        await shelf.ReadAsync("some-world", Made("Blob"));
        var books = await shelf.Tracker.GetAllAsync(int.MaxValue, 0, _ct);
        // The first call lists the books, the second is the one the load makes.
        var calls = 0;
        shelf.Tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(_ => ++calls == 2 ? throw new TimeoutException() : books);
        var catalog = shelf.Catalog();

        (await catalog.AllAsync(_ct)).Should().BeEmpty();
        (await catalog.AllAsync(_ct)).Select(e => e.Record.Name).Should().Equal("Blob");
    }

    private sealed class CountingLogger<T> : Microsoft.Extensions.Logging.ILogger<T>
    {
        public int Count { get; private set; }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel) => true;

        public void Log<TState>(
            Microsoft.Extensions.Logging.LogLevel logLevel, Microsoft.Extensions.Logging.EventId eventId, TState state,
            Exception? exception, Func<TState, Exception?, string> formatter) => Count++;
    }

    [Fact]
    public async Task The_catalog_gives_a_correction_at_once_and_forgets_a_deleted_book()
    {
        using var shelf = new CosmereShelf("Stormlight Made", "Other Made");
        await shelf.ReadAsync("stormlight-made", Made("Blob", slug: "stormlight-made", fields: """{"cost":"2","era":1}"""));
        await shelf.ReadAsync("other-made", Made("Wick", slug: "other-made"));
        // The world is what the admin said, never the title's; a book of both gives entries of neither.
        shelf.SetWorld("Stormlight Made", CosmereWorld.Several);
        shelf.SetWorld("Other Made", CosmereWorld.Mistborn);
        var catalog = shelf.Catalog();

        var first = await catalog.AllAsync(_ct);
        first.Select(e => (e.Record.Name, e.World, e.Era)).Should().BeEquivalentTo(
            new[] { ("Blob", (string?)null, (int?)1), ("Wick", "Mistborn", null) });

        await shelf.CorrectAsync("stormlight-made", "stormlight-made.rule.blob", "fields.cost", "\"5\"");
        var corrected = (await catalog.AllAsync(_ct)).Single(e => e.Record.Name == "Blob");
        corrected.Text.Should().Contain("Cost: 5");
        corrected.Hash.Should().NotBe(first.Single(e => e.Record.Name == "Blob").Hash);

        shelf.Remove("Other Made");
        (await catalog.AllAsync(_ct)).Select(e => e.Record.Name).Should().Equal("Blob");
    }
}