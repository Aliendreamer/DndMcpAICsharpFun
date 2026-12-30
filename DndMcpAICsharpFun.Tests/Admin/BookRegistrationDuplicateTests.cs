using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class BookRegistrationMagazineTitleTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    // The magazine's adventure pages are found by its short name, so another title would show them to everyone.
    [Fact]
    public async Task A_magazine_under_an_unknown_title_is_refused_unless_all_of_it_is_hidden()
    {
        var dir = Directory.CreateTempSubdirectory("register-magazine-").FullName;
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns([]);
        tracker.CreateAsync(Arg.Any<IngestionRecord>(), Arg.Any<CancellationToken>()).Returns(c => c.Arg<IngestionRecord>());
        var registration = new BookRegistrationService(tracker, new BookSourceRegistry(Path.Combine(dir, "none.json")),
            Options.Create(new IngestionOptions { BooksPath = dir }), NullLogger<BookRegistrationService>.Instance);
        Task<BookRegistrationResult> Add(string title, string adventure = "false") => registration.RegisterFileAsync(
            new MemoryStream(System.Text.Encoding.UTF8.GetBytes(title)), "a.pdf", title, GameSystem.Cosmere, null, null, null,
            "Stormlight", adventure, Ct);

        (await Add("Chasmfiend Magazine Issue 2")).Should().BeOfType<BookRegistrationResult.BadRequest>()
            .Which.Message.Should().Contain("Chasmfiend Magazine 2");
        (await Add("Chasmfiend Magazine 2")).Should().BeOfType<BookRegistrationResult.Success>();
        (await Add("A Chasmfiend Hunt", adventure: "true")).Should().BeOfType<BookRegistrationResult.Success>();

        Directory.Delete(dir, recursive: true);
    }
}

[Collection("postgres")]
public sealed class BookRegistrationDuplicateTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly string _dir = Directory.CreateTempSubdirectory("register-twice-").FullName;
    private IngestionTracker _tracker = null!;
    private BookRegistrationService _registration = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _tracker = new IngestionTracker(new TestDb(pg), TimeProvider.System);
        _registration = new BookRegistrationService(_tracker, new BookSourceRegistry(Path.Combine(_dir, "none.json")),
            Options.Create(new IngestionOptions { BooksPath = _dir }), NullLogger<BookRegistrationService>.Instance);
    }

    public ValueTask DisposeAsync()
    {
        Directory.Delete(_dir, recursive: true);
        return ValueTask.CompletedTask;
    }

    private Task<BookRegistrationResult> RegisterAsync(string content, string name) =>
        _registration.RegisterFileAsync(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content)), name + ".pdf",
            name, GameSystem.Dnd, "Edition2014", null, null, null, null, Ct);

    // A row from before hashes were kept.
    private Task OldRowAsync(string name, string path) =>
        _tracker.CreateAsync(new IngestionRecord
        {
            DisplayName = name,
            FileName = name + ".pdf",
            FilePath = path,
            Version = "Edition2014",
        }, Ct);

    [Fact]
    public async Task The_same_bytes_under_another_name_are_refused_and_leave_no_file()
    {
        (await RegisterAsync("book one", "First")).Should().BeOfType<BookRegistrationResult.Success>();

        var again = await RegisterAsync("book one", "Second");

        again.Should().BeOfType<BookRegistrationResult.Duplicate>().Which.Message.Should().Contain("First");
        (await _tracker.GetAllAsync(ct: Ct)).Should().ContainSingle();
        Directory.GetFiles(_dir, "*.pdf").Should().ContainSingle();
    }

    // The slug names the files of a Cosmere book, so two books of one slug would share them.
    [Fact]
    public async Task A_second_Cosmere_book_of_the_same_slug_is_refused()
    {
        Task<BookRegistrationResult> Cosmere(string content, string name) =>
            _registration.RegisterFileAsync(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content)), "a.pdf",
                name, GameSystem.Cosmere, null, null, null, "Several", "false", Ct);

        // A D&D book of that slug keeps its files elsewhere, so it stops nothing.
        (await RegisterAsync("dnd", "Some World")).Should().BeOfType<BookRegistrationResult.Success>();
        (await Cosmere("one", "Some World")).Should().BeOfType<BookRegistrationResult.Success>();

        (await Cosmere("two", "  some   WORLD! ")).Should().BeOfType<BookRegistrationResult.Duplicate>()
            .Which.Message.Should().Contain("Some World");

        (await _tracker.GetAllAsync(ct: Ct)).Should().HaveCount(2);
        Directory.GetFiles(_dir, "*.pdf").Should().HaveCount(2);

        // Uploads that end at the same moment see each other too.
        var together = await Task.WhenAll(Enumerable.Range(0, 6).Select(i => Cosmere($"together {i}", "Other World")));
        together.OfType<BookRegistrationResult.Success>().Should().ContainSingle();
    }

    [Fact]
    public async Task A_row_without_a_hash_is_compared_by_its_file_and_a_missing_file_stops_nothing()
    {
        var path = Path.Combine(_dir, "old.pdf");
        await File.WriteAllTextAsync(path, "book one", Ct);
        await OldRowAsync("Gone", Path.Combine(_dir, "gone.pdf"));
        await OldRowAsync("Old", path);

        (await RegisterAsync("book one", "Copy")).Should().BeOfType<BookRegistrationResult.Duplicate>()
            .Which.Message.Should().Contain("Old");
        (await RegisterAsync("book two", "New")).Should().BeOfType<BookRegistrationResult.Success>();
    }
}