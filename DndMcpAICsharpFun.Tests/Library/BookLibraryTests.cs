using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.BookPages;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Library;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Cosmere;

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
        Records(),
        new FusionCache(new FusionCacheOptions()),
        _session);

    private readonly DbSessionContext _session = new(NullLogger<DbSessionContext>.Instance);

    private IngestionRecord CosmereFile(string title, bool adventure)
    {
        var book = Rec(null, title);
        book.GameSystem = GameSystem.Cosmere;
        book.Status = IngestionStatus.Pending;
        book.IsAdventure = adventure;
        _records.Add(book);
        var slug = EntityIdSlug.BookSlug(book);
        _locator.FindCosmerePdfAsync(slug, Arg.Any<CancellationToken>()).Returns(Path.Combine(_books, slug + ".pdf"));
        return book;
    }

    [Fact]
    public async Task An_adventure_is_there_for_an_admin_only_from_one_cached_list_in_either_order()
    {
        var ct = TestContext.Current.CancellationToken;
        CosmereFile("Made Road", adventure: false);
        CosmereFile("Made Plot", adventure: true);
        _extractor.GetPageCountAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(30);

        foreach (var adminFirst in new[] { true, false })
        {
            var lib = Build();
            foreach (var admin in new[] { adminFirst, !adminFirst, adminFirst })
            {
                using var as_ = _session.RunAsUser(1, isAdmin: admin);
                using var row = new AssertionScope($"admin first {adminFirst}, asking as admin {admin}");
                (await lib.ListAsync(ct)).Select(b => b.Key).Should().BeEquivalentTo(
                    admin ? new[] { "made-road", "made-plot" } : ["made-road"]);
                (await lib.FindAsync("MADE-PLOT", ct) is not null).Should().Be(admin);
                (await lib.PageCountAsync("made-plot", ct)).Should().Be(admin ? 30 : null);
            }
        }

        // Nobody known: no request's user, background work, and a look-only view.
        var shared = Build();
        using var rows = new AssertionScope();
        (await shared.FindAsync("made-plot", ct)).Should().BeNull("no session");
        using (_session.EnterSystemMode("test"))
            (await shared.FindAsync("made-plot", ct)).Should().BeNull("system mode");
        using (_session.RunAsUser(1, readOnly: true))
            (await shared.FindAsync("made-plot", ct)).Should().BeNull("a look-only view");
    }

    [Fact]
    public async Task The_contents_and_names_of_an_adventure_and_of_a_magazines_adventure_pages_are_for_admins()
    {
        var ct = TestContext.Current.CancellationToken;
        CosmereFile("Made Plot", adventure: true);
        CosmereFile("Chasmfiend Magazine 2", adventure: false);
        foreach (var slug in new[] { "made-plot", "chasmfiend-magazine-2" })
        {
            var records = new CosmereRecordsFile("cosmere", slug, 0, [612, 792],
                [.. new[] { 17, 18, 21, 22 }.Select(p => new CosmereContent("Part " + p, 1, p))],
                [.. new[] { 17, 18, 21, 22 }.Select(p => CosmereSample.Record($"{slug}.weapon.p{p}", "Thing " + p, page: p))]);
            var path = CosmereReading.RecordsPath(_canonical, slug);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, System.Text.Json.JsonSerializer.Serialize(records, CosmereJson.Options), ct);
        }
        var lib = Build();

        using var rows = new AssertionScope();
        foreach (var admin in new[] { true, false })
        {
            using var as_ = _session.RunAsUser(1, isAdmin: admin);
            foreach (var (slug, pages) in new (string, int[])[]
            {
                ("made-plot", admin ? [17, 18, 21, 22] : []),
                ("chasmfiend-magazine-2", admin ? [17, 18, 21, 22] : [17, 22]),
            })
            {
                (await lib.ChaptersAsync(slug, ct)).Select(c => c.PdfPage).Should().Equal(pages, $"contents of {slug}, admin {admin}");
                (await lib.EntriesAsync(slug, ct)).Select(e => e.PdfPage).Should().Equal(pages, $"names of {slug}, admin {admin}");
            }
        }
    }

    private CosmereRecordStore Records() => new(
        Options.Create(new EntityIngestionOptions { CanonicalDirectory = _canonical }), _tracker, new CanonicalBookLocks(),
        new DbSessionContext(NullLogger<DbSessionContext>.Instance), TimeProvider.System,
        Substitute.For<DndMcpAICsharpFun.Features.Ingestion.IIngestionQueue>());

    private IngestionRecord CosmereBookAdded()
    {
        var book = Rec(null, "Some World");
        book.GameSystem = GameSystem.Cosmere;
        book.Status = IngestionStatus.Pending;
        _records.Add(book);
        _locator.FindCosmerePdfAsync(CosmereSample.Slug, Arg.Any<CancellationToken>())
            .Returns(Path.Combine(_books, "w.pdf"));
        return book;
    }

    [Fact]
    public async Task A_Cosmere_book_opens_with_its_pages_alone_and_then_with_what_was_read_and_corrected()
    {
        var ct = TestContext.Current.CancellationToken;
        CosmereBookAdded();
        _extractor.GetPageCountAsync("w.pdf", Arg.Any<CancellationToken>()).Returns(12);
        var lib = Build();

        // Only added: listed and readable, nothing to choose or search.
        (await lib.ListAsync(ct)).Should().Equal(new LibraryBook(CosmereSample.Slug, "Some World", LibraryGroup.Cosmere, 0));
        (await lib.PageCountAsync(CosmereSample.Slug, ct)).Should().Be(12);
        (await lib.ChaptersAsync(CosmereSample.Slug, ct)).Should().BeEmpty();
        (await lib.EntriesAsync(CosmereSample.Slug, ct)).Should().BeEmpty();

        // Read and corrected: the same open library shows it.
        await CosmereReading.WriteAsync(_canonical, CosmereSample.Slug, CosmereSample.Reading(CosmereSample.Record()), ct);
        var shown = (await Records().LoadAsync(CosmereSample.Slug, ct))!.Records.Single().Shown;
        await Records().CorrectAsync(CosmereSample.Slug, CosmereSample.Id, shown,
            new Dictionary<string, System.Text.Json.JsonElement> { ["name"] = CosmereSample.Json("\"Staff\"") }, "r", ct);

        (await lib.ChaptersAsync(CosmereSample.Slug, ct)).Should().Equal(new BookChapter("Chapter 1: Made Up", 5));
        (await lib.EntriesAsync(CosmereSample.Slug, ct)).Should().Equal(new BookEntry("Staff", "weapon", 7));
        (await Build().ListAsync(ct)).Single().PageOffset.Should().Be(4);

        // A file broken by hand leaves the list of all books working.
        var overrides = CosmereReading.OverridesPath(_canonical, CosmereSample.Slug);
        var approval = """{"recordId":"a","seen":"s","reason":"r","at":"2026-01-01T00:00:00Z"}""";
        await File.WriteAllTextAsync(overrides, $$"""{"corrections":[],"approvals":[{{approval}},{{approval}}]}""", ct);
        (await Build().ListAsync(ct)).Should().ContainSingle();
        File.Delete(overrides);

        // Deleted: gone with its record.
        _records.Clear();
        (await lib.EntriesAsync(CosmereSample.Slug, ct)).Should().BeEmpty();
        (await Build().ListAsync(ct)).Should().BeEmpty();
    }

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
        list[0].Title.Should().Be("Player's Handbook", "titles match citations");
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

    [Fact]
    public async Task Chapters_and_entries_are_empty_for_a_missing_or_malformed_file()
    {
        _records.Add(Rec("PHB", "PlayerHandbook 2014"));
        using var _ = new AssertionScope();
        foreach (var content in new[] { null, "not json", "{\"data\":5}" })
        {
            if (content is not null) File.WriteAllText(Path.Combine(_fivetools, "book", "book-mm.json"), content);
            (await Build().ChaptersAsync("MM", TestContext.Current.CancellationToken)).Should().BeEmpty($"chapters of '{content}'");
        }
        foreach (var content in new[] { null, "not json" })
        {
            if (content is not null) File.WriteAllText(Path.Combine(_canonical, "phb14.json"), content);
            (await Build().EntriesAsync("PHB", TestContext.Current.CancellationToken)).Should().BeEmpty($"entries of '{content}'");
        }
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

        entries.Should().Equal(new BookEntry("Wizard", "Class", 113));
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

    [Fact]
    public async Task PageCount_null_for_bad_extractor_result_then_recovers()
    {
        Stored("PHB");
        using var _ = new AssertionScope();
        foreach (var (failure, count) in new (Exception?, int)[]
        {
            (new HttpRequestException("down"), 0), (new InvalidOperationException("empty body"), 0),
            (new System.Text.Json.JsonException("bad body"), 0), (null, 0), (null, -3),
        })
            await PageCountRecoversAsync(failure, count);
    }

    private async Task PageCountRecoversAsync(Exception? failure, int count)
    {
        using var row = new AssertionScope($"{failure?.GetType().Name} {count}");
        var calls = 0;
        _extractor.GetPageCountAsync("PHB.pdf", Arg.Any<CancellationToken>()).Returns(_ =>
            ++calls == 1
                ? (failure is null ? Task.FromResult(count) : Task.FromException<int>(failure))
                : Task.FromResult(352));
        var lib = Build();

        (await lib.PageCountAsync("PHB", TestContext.Current.CancellationToken)).Should().BeNull();
        (await lib.PageCountAsync("PHB", TestContext.Current.CancellationToken)).Should().Be(352);
        (await lib.PageCountAsync("PHB", TestContext.Current.CancellationToken)).Should().Be(352);
        calls.Should().Be(2, "a good count is kept, a bad one is not");
    }

}