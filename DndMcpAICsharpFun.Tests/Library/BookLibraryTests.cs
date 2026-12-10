using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.BookPages;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Library;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.Extensions.Options;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Library;

public sealed class BookLibraryTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "book-library-" + Path.GetRandomFileName());
    private readonly string _books;
    private readonly string _canonical;
    private readonly string _fivetools;
    private readonly IBookFileLocator _locator = Substitute.For<IBookFileLocator>();
    private readonly IBookExtractorClient _extractor = Substitute.For<IBookExtractorClient>();
    private readonly IIngestionTracker _tracker = Substitute.For<IIngestionTracker>();
    private readonly List<IngestionRecord> _records = [];
    private readonly Dictionary<string, string> _pdfs = [];

    public BookLibraryTests()
    {
        _books = Path.Combine(_dir, "books");
        _canonical = Path.Combine(_books, "canonical");
        _fivetools = Path.Combine(_dir, "5etools");
        Directory.CreateDirectory(_canonical);
        Directory.CreateDirectory(Path.Combine(_fivetools, "book"));
        _tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(_ => _records.ToList());
        _locator.FindPdfAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(c => _pdfs.GetValueOrDefault(c.Arg<string>()));
    }

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private BookLibrary Build() => new(
        _locator, _extractor, _tracker,
        Options.Create(new IngestionOptions { BooksPath = _books }),
        Options.Create(new EntityIngestionOptions { CanonicalDirectory = _canonical, FivetoolsDirectory = _fivetools }),
        new FusionCache(new FusionCacheOptions()));

    private void Stored(string key) => _pdfs[key] = Path.Combine(_books, key + ".pdf");

    private static IngestionRecord Rec(string? key, string display) => new()
    {
        FilePath = "x.pdf",
        FileName = "x.pdf",
        FileHash = "h",
        Version = "5e",
        DisplayName = display,
        FivetoolsSourceKey = key,
        Status = IngestionStatus.EntitiesIngested,
    };

    [Fact]
    public async Task List_groups_books()
    {
        foreach (var k in new[] { "PHB", "XPHB", "ERLW" }) Stored(k);

        var list = await Build().ListAsync(TestContext.Current.CancellationToken);

        list.Select(b => (b.Key, b.Group)).Should().Equal(
            ("PHB", LibraryGroup.Rules2014), ("ERLW", LibraryGroup.Worlds), ("XPHB", LibraryGroup.Rules2024));
    }

    [Fact]
    public async Task List_titles_match_citations()
    {
        Stored("PHB");
        var list = await Build().ListAsync(TestContext.Current.CancellationToken);
        list.Single().Title.Should().Be("Player's Handbook");
    }

    [Fact]
    public async Task Find_is_null_for_unknown_or_unstored_book()
    {
        Stored("PHB");
        var lib = Build();
        (await lib.FindAsync("PHB", TestContext.Current.CancellationToken)).Should().NotBeNull();
        (await lib.FindAsync("MM", TestContext.Current.CancellationToken)).Should().BeNull();
        (await lib.FindAsync("NOPE", TestContext.Current.CancellationToken)).Should().BeNull();
    }

    [Fact]
    public async Task Chapters_shift_to_pdf_pages()
    {
        File.WriteAllText(Path.Combine(_fivetools, "book", "book-mm.json"), """
            {"data":[{"name":"Bestiary","page":12},{"name":"No page"},{"name":"Roman","page":"xii"},{"name":"Intro","page":4}]}
            """);

        var chapters = await Build().ChaptersAsync("MM", TestContext.Current.CancellationToken);

        chapters.Should().Equal(new BookChapter("Bestiary", 13), new BookChapter("Intro", 5));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not json")]
    [InlineData("{\"data\":5}")]
    public async Task Chapters_empty_for_missing_or_malformed_file(string? content)
    {
        if (content is not null) File.WriteAllText(Path.Combine(_fivetools, "book", "book-mm.json"), content);
        (await Build().ChaptersAsync("MM", TestContext.Current.CancellationToken)).Should().BeEmpty();
    }

    private static string Canonical(params string[] entities) => "{\"entities\":[" + string.Join(",", entities) + "]}";

    [Fact]
    public async Task Entries_accepted_only()
    {
        _records.Add(Rec("PHB", "PlayerHandbook 2014"));
        File.WriteAllText(Path.Combine(_canonical, "phb14.json"), Canonical(
            """{"name":"Wizard","type":"Class","page":113,"disposition":"Accepted","canonicalText":"big"}""",
            """{"name":"Junk","type":"Spell","page":9,"disposition":"NeedsReview"}""",
            """{"name":"Odd","type":"Mystery","page":9,"disposition":"Accepted"}"""));

        var entries = await Build().EntriesAsync("PHB", TestContext.Current.CancellationToken);

        entries.Should().Equal(new BookEntry("Wizard", EntityType.Class, 113));
    }

    [Fact]
    public async Task Entries_for_book_without_source_key()
    {
        _records.Add(Rec(null, "Elemental Evil Player's Companion"));
        File.WriteAllText(Path.Combine(_canonical, "elemental-evil-player-s-companion.json"), Canonical(
            """{"name":"Aarakocra","type":"Race","page":5,"disposition":"Accepted"}"""));

        var entries = await Build().EntriesAsync("EEPC", TestContext.Current.CancellationToken);

        entries.Select(e => e.Name).Should().Equal("Aarakocra");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not json")]
    public async Task Entries_empty_for_missing_or_malformed_file(string? content)
    {
        _records.Add(Rec("PHB", "PlayerHandbook 2014"));
        if (content is not null) File.WriteAllText(Path.Combine(_canonical, "phb14.json"), content);
        (await Build().EntriesAsync("PHB", TestContext.Current.CancellationToken)).Should().BeEmpty();
    }

    [Fact]
    public async Task PageCount_null_when_extractor_fails_then_recovers()
    {
        Stored("PHB");
        var calls = 0;
        _extractor.GetPageCountAsync("PHB.pdf", Arg.Any<CancellationToken>()).Returns(_ =>
            ++calls == 1 ? Task.FromException<int>(new HttpRequestException("down")) : Task.FromResult(352));
        var lib = Build();

        (await lib.PageCountAsync("PHB", TestContext.Current.CancellationToken)).Should().BeNull();
        (await lib.PageCountAsync("PHB", TestContext.Current.CancellationToken)).Should().Be(352);
        (await lib.PageCountAsync("PHB", TestContext.Current.CancellationToken)).Should().Be(352);
        calls.Should().Be(2);
    }

    [Fact]
    public async Task Entries_skip_a_bad_entry_alone()
    {
        _records.Add(Rec("PHB", "PlayerHandbook 2014"));
        File.WriteAllText(Path.Combine(_canonical, "phb14.json"), Canonical(
            """{"name":"Wizard","type":"Class","page":113,"disposition":"Accepted"}""",
            """{"name":"RomanPage","type":"Spell","page":"xii","disposition":"Accepted"}""",
            """{"name":"HalfPage","type":"Spell","page":12.5,"disposition":"Accepted"}""",
            """{"name":5,"type":"Spell","page":7,"disposition":"Accepted"}""",
            """{"name":"TypeNumber","type":3,"page":7,"disposition":"Accepted"}""",
            "\"not an object\"",
            """{"name":"Fireball","type":"Spell","page":241,"disposition":"Accepted"}"""));

        var entries = await Build().EntriesAsync("PHB", TestContext.Current.CancellationToken);

        entries.Select(e => e.Name).Should().Equal("Fireball", "Wizard");
    }

    [Theory]
    [MemberData(nameof(BadExtractorResults))]
    public async Task PageCount_null_for_bad_extractor_result_then_recovers(Exception? failure, int count)
    {
        Stored("PHB");
        var calls = 0;
        _extractor.GetPageCountAsync("PHB.pdf", Arg.Any<CancellationToken>()).Returns(_ =>
            ++calls == 1
                ? (failure is null ? Task.FromResult(count) : Task.FromException<int>(failure))
                : Task.FromResult(352));
        var lib = Build();

        (await lib.PageCountAsync("PHB", TestContext.Current.CancellationToken)).Should().BeNull();
        (await lib.PageCountAsync("PHB", TestContext.Current.CancellationToken)).Should().Be(352);
        calls.Should().Be(2);
    }

    public static TheoryData<Exception?, int> BadExtractorResults => new()
    {
        { new InvalidOperationException("empty body"), 0 },
        { new System.Text.Json.JsonException("bad body"), 0 },
        { null, 0 },
        { null, -3 },
    };

    [Fact]
    public async Task PageCount_propagates_caller_cancellation()
    {
        Stored("PHB");
        using var cts = new CancellationTokenSource();
        _extractor.GetPageCountAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(_ =>
        {
            cts.Cancel();
            return Task.FromCanceled<int>(cts.Token);
        });

        var act = () => Build().PageCountAsync("PHB", cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}