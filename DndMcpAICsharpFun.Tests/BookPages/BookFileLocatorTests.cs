using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.BookPages;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

namespace DndMcpAICsharpFun.Tests.BookPages;

public sealed class BookFileLocatorTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "book-locator-" + Path.GetRandomFileName());

    public BookFileLocatorTests() => Directory.CreateDirectory(_dir);
    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private string File_(string name)
    {
        var p = Path.Combine(_dir, name);
        File.WriteAllText(p, "pdf");
        return p;
    }

    private static BookFileLocator Build(params IngestionRecord[] records)
    {
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(records.ToList());
        return new BookFileLocator(tracker);
    }

    private static IngestionRecord Rec(string path, string? key = null, string display = "x",
        IngestionStatus status = IngestionStatus.EntitiesIngested) => new()
        {
            FilePath = path,
            FileName = "a.pdf",
            FileHash = "h",
            Version = "5e",
            DisplayName = display,
            FivetoolsSourceKey = key,
            Status = status,
        };

    [Fact]
    public async Task Known_key_is_found_by_fivetools_key_or_display_name()
    {
        var f = File_("a.pdf");
        (await Build(Rec(f, key: "PHB")).FindPdfAsync("PHB", TestContext.Current.CancellationToken)).Should().Be(f);
        (await Build(Rec(f, display: "PlayerHandbook 2014")).FindPdfAsync("PHB", TestContext.Current.CancellationToken)).Should().Be(f);
    }

    [Fact]
    public async Task A_loaded_book_is_still_found_after_a_failed_reload()
    {
        var f = File_("a.pdf");
        var loaded = Rec(f, key: "PHB", status: IngestionStatus.Failed);
        loaded.IngestedAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        (await Build(loaded).FindPdfAsync("PHB", TestContext.Current.CancellationToken)).Should().Be(f);

        loaded.Status = IngestionStatus.Duplicate;
        (await Build(loaded).FindPdfAsync("PHB", TestContext.Current.CancellationToken)).Should().BeNull();
    }

    // The Library shows D&D books by catalog name; a Cosmere book of the same title is not one of them.
    [Fact]
    public async Task A_Cosmere_book_is_never_a_Library_book()
    {
        var book = Rec(File_("a.pdf"), display: "PlayerHandbook 2014");
        book.GameSystem = GameSystem.Cosmere;

        (await Build(book).FindPdfAsync("PHB", TestContext.Current.CancellationToken)).Should().BeNull();
    }

    [Fact]
    public async Task An_unknown_key_a_failed_record_or_a_missing_file_gives_null()
    {
        (await Build(Rec(File_("a.pdf"), key: "PHB")).FindPdfAsync("NOPE", TestContext.Current.CancellationToken)).Should().BeNull("the key is unknown");
        (await Build(Rec(File_("a.pdf"), key: "PHB", status: IngestionStatus.Failed)).FindPdfAsync("PHB", TestContext.Current.CancellationToken))
            .Should().BeNull("the record failed");
        (await Build(Rec(Path.Combine(_dir, "none.pdf"), key: "PHB")).FindPdfAsync("PHB", TestContext.Current.CancellationToken))
            .Should().BeNull("the file is missing");
    }
}